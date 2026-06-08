using System;
using System.Collections;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002FAD RID: 12205
	internal sealed class WPCompatibility
	{
		// Token: 0x17009829 RID: 38953
		// (get) Token: 0x0601D8E9 RID: 121065 RVA: 0x00A2CF8B File Offset: 0x00A2B18B
		internal WebPart SourceWebPart
		{
			get
			{
				return this._sourcewebpart;
			}
		}

		// Token: 0x1700982A RID: 38954
		// (get) Token: 0x0601D8EA RID: 121066 RVA: 0x00A2CF93 File Offset: 0x00A2B193
		internal Hashtable CompatibleGroupHash
		{
			get
			{
				return this._compatibleGroups;
			}
		}

		// Token: 0x1700982B RID: 38955
		// (get) Token: 0x0601D8EB RID: 121067 RVA: 0x00A2CF9B File Offset: 0x00A2B19B
		// (set) Token: 0x0601D8EC RID: 121068 RVA: 0x00A2CFA3 File Offset: 0x00A2B1A3
		internal ConnectionRunAt WillRunAt
		{
			get
			{
				return this._willRunAt;
			}
			set
			{
				this._willRunAt = value;
			}
		}

		// Token: 0x1700982C RID: 38956
		// (get) Token: 0x0601D8ED RID: 121069 RVA: 0x00A2CFAC File Offset: 0x00A2B1AC
		internal Hashtable ConnectedWebParts
		{
			get
			{
				return this._connectedWebParts;
			}
		}

		// Token: 0x0601D8EE RID: 121070 RVA: 0x00A2CFB4 File Offset: 0x00A2B1B4
		public WPCompatibility(WebPart wp, ConnectionDesigner designer, SPWebPartManager manager, ConnectionRuntime connectionRuntime)
		{
			this._manager = manager;
			this._sourcewebpart = wp;
			this._designer = designer;
			this._connectionRuntime = connectionRuntime;
			this._sourceinterfacegroups = manager.GetInterfaceGroups(wp);
			this._compatibleGroups = new Hashtable();
			this._connectedWebParts = new Hashtable();
		}

		// Token: 0x0601D8EF RID: 121071 RVA: 0x00A2D008 File Offset: 0x00A2B208
		internal void DetermineGroupCompatibilities()
		{
			foreach (object obj in this._sourceinterfacegroups)
			{
				InterfaceGroup interfaceGroup = (InterfaceGroup)obj;
				GroupCompatibility groupCompatibility;
				if (!this._compatibleGroups.Contains(interfaceGroup.InterfaceGroupName))
				{
					groupCompatibility = new GroupCompatibility(interfaceGroup, this, this._manager);
					this._compatibleGroups.Add(interfaceGroup.InterfaceGroupName, groupCompatibility);
				}
				else
				{
					groupCompatibility = this._compatibleGroups[interfaceGroup.InterfaceGroupName] as GroupCompatibility;
				}
				if (!this._designer.IsCrossPage || interfaceGroup.AllowCrossPageConnection)
				{
					this.QueryPartsForCompatibility(interfaceGroup, groupCompatibility);
				}
			}
		}

		// Token: 0x0601D8F0 RID: 121072 RVA: 0x00A2D0C4 File Offset: 0x00A2B2C4
		private bool IsProviderIncompatibleWithConsumer(WebPart sourceWebPart, InterfaceProperties srcInterfaceProperties, WebPart targetWebPart, InterfaceProperties tgtInterfaceProperties)
		{
			IWebPartConnectionCompatibility webPartConnectionCompatibility = sourceWebPart as IWebPartConnectionCompatibility;
			IWebPartConnectionCompatibility webPartConnectionCompatibility2 = targetWebPart as IWebPartConnectionCompatibility;
			return (webPartConnectionCompatibility != null && !webPartConnectionCompatibility.IsCompatibleWith(targetWebPart, srcInterfaceProperties.ConnectionPoint, tgtInterfaceProperties.ConnectionPoint)) || (webPartConnectionCompatibility2 != null && !webPartConnectionCompatibility2.IsCompatibleWith(sourceWebPart, tgtInterfaceProperties.ConnectionPoint, srcInterfaceProperties.ConnectionPoint));
		}

		// Token: 0x0601D8F1 RID: 121073 RVA: 0x00A2D118 File Offset: 0x00A2B318
		private void QueryPartsForCompatibility(InterfaceGroup sourceGroup, GroupCompatibility currentGroupCompatibility)
		{
			int num = this._designer.ConnectionDesignerWebParts.IndexOf(this._sourcewebpart) + 1;
			for (int i = num; i < this._designer.ConnectionDesignerWebParts.Count; i++)
			{
				WebPart webPart = (WebPart)this._designer.ConnectionDesignerWebParts[i];
				if (!webPart.IsClosed && ((!this._designer.InWebServiceMode && (this._manager.GetPermissions(webPart) != Permissions.None || webPart.Zone == null)) || this._designer.InWebServiceMode) && this._manager.GetInterfaceGroups(webPart) != null && webPart != this._sourcewebpart)
				{
					ArrayList interfaceGroups = this._manager.GetInterfaceGroups(webPart);
					if (interfaceGroups != null)
					{
						WPCompatibility wpcompatibility;
						if (this._designer.SPConnectionsHash.Contains(webPart))
						{
							wpcompatibility = this._designer.SPConnectionsHash[webPart] as WPCompatibility;
						}
						else
						{
							wpcompatibility = new WPCompatibility(webPart, this._designer, this._manager, this._connectionRuntime);
							this._designer.SPConnectionsHash.Add(webPart, wpcompatibility);
						}
						foreach (object obj in interfaceGroups)
						{
							InterfaceGroup interfaceGroup = (InterfaceGroup)obj;
							if ((!this._designer.IsCrossPage || interfaceGroup.AllowCrossPageConnection) && !this.IsProviderIncompatibleWithConsumer(this._sourcewebpart, sourceGroup.InterfaceProperties, webPart, interfaceGroup.InterfaceProperties))
							{
								this.IsCompatibleGroup(interfaceGroup, wpcompatibility, currentGroupCompatibility);
							}
						}
					}
				}
			}
		}

		// Token: 0x0601D8F2 RID: 121074 RVA: 0x00A2D2C8 File Offset: 0x00A2B4C8
		private void IsCompatibleGroup(InterfaceGroup igroupTarget, WPCompatibility targetConnectiblePart, GroupCompatibility currentSourceGroup)
		{
			bool flag = false;
			bool flag2 = true;
			InterfaceProperties interfaceProperties = null;
			InterfaceProperties interfaceProperties2 = null;
			string text = string.Empty;
			bool flag3 = false;
			MatchedInterface matchedInterface = null;
			WebPart webPart = null;
			WebPart webPart2 = null;
			MatchedInterface matchedInterface2 = null;
			string text2 = string.Empty;
			string text3 = string.Empty;
			InterfaceProperties interfaceProperties3 = currentSourceGroup.Group.InterfaceProperties;
			InterfaceProperties interfaceProperties4 = igroupTarget.InterfaceProperties;
			bool flag4 = this.IsDirectMatch(interfaceProperties3, interfaceProperties4, ref interfaceProperties, ref interfaceProperties2);
			if (interfaceProperties != null && interfaceProperties2 != null)
			{
				if (interfaceProperties == interfaceProperties4)
				{
					webPart = targetConnectiblePart.SourceWebPart;
					webPart2 = this._sourcewebpart;
					text2 = igroupTarget.InterfaceGroupName;
					text3 = currentSourceGroup.Group.InterfaceGroupName;
				}
				else
				{
					webPart = this._sourcewebpart;
					webPart2 = targetConnectiblePart.SourceWebPart;
					text2 = currentSourceGroup.Group.InterfaceGroupName;
					text3 = igroupTarget.InterfaceGroupName;
				}
			}
			text = string.Empty;
			if (!flag4 && interfaceProperties != null && interfaceProperties2 != null)
			{
				if (interfaceProperties2.IsV2Type && interfaceProperties.IsV2Type)
				{
					text = WPCompatibility.IsV2TransformerNeeded(interfaceProperties.BaseType, interfaceProperties2.BaseType, this._designer.IsCrossPage);
					if (!string.IsNullOrEmpty(text))
					{
						flag3 = true;
					}
				}
				else
				{
					text = this._manager.GetAspTransformerTypeName(webPart2, webPart, text3, text2, this._designer.IsCrossPage);
					WebPartTransformer transformer = this._manager.GetTransformer(text, null);
					if (transformer != null)
					{
						Control control = transformer.CreateConfigurationControl();
						if (control == null)
						{
							flag3 = false;
						}
						else if (control is ITransformerConfigurationControl)
						{
							flag3 = true;
						}
					}
				}
			}
			if (interfaceProperties != null && interfaceProperties2 != null && (flag4 || (!flag4 && !string.IsNullOrEmpty(text))))
			{
				if (!string.IsNullOrEmpty(text))
				{
					matchedInterface = new MatchedInterface(interfaceProperties4, interfaceProperties3, text, flag3);
				}
				else
				{
					matchedInterface = new MatchedInterface(interfaceProperties4, interfaceProperties3);
				}
				bool flag5 = this._connectionRuntime.IsConnected(text2, text3, webPart, webPart2);
				flag2 = flag5;
				if (text.Length != 0 && flag3 && flag5)
				{
					matchedInterface.XFormInfo = this._connectionRuntime.GetXformInfo(interfaceProperties, interfaceProperties2, webPart, webPart2);
				}
				matchedInterface2 = new MatchedInterface(interfaceProperties3, interfaceProperties4, matchedInterface.TxType, matchedInterface.XFormInfo, flag3);
				flag = true;
			}
			if (flag && matchedInterface != null && matchedInterface2 != null)
			{
				this.AddAsCompatible(igroupTarget, targetConnectiblePart, currentSourceGroup, matchedInterface, matchedInterface2, flag2);
			}
		}

		// Token: 0x0601D8F3 RID: 121075 RVA: 0x00A2D4EC File Offset: 0x00A2B6EC
		private void AddAsCompatible(InterfaceGroup igroupTarget, WPCompatibility targetConnectiblePart, GroupCompatibility currentSourceGroup, MatchedInterface sourceMatchInterface, MatchedInterface targetMatchInterface, bool connectionexists)
		{
			ConnectionRunAt groupRunAt = currentSourceGroup.Group.GroupRunAt;
			ConnectionRunAt groupRunAt2 = igroupTarget.GroupRunAt;
			if (connectionexists || ConnectionRuntime.IsRunAtMatch(groupRunAt, groupRunAt2))
			{
				GroupCompatibility groupCompatibility;
				if (targetConnectiblePart.CompatibleGroupHash.Contains(igroupTarget.InterfaceGroupName))
				{
					groupCompatibility = targetConnectiblePart.CompatibleGroupHash[igroupTarget.InterfaceGroupName] as GroupCompatibility;
				}
				else
				{
					groupCompatibility = new GroupCompatibility(igroupTarget, targetConnectiblePart, this._manager);
					targetConnectiblePart.CompatibleGroupHash.Add(igroupTarget.InterfaceGroupName, groupCompatibility);
				}
				currentSourceGroup.AddGroup(targetConnectiblePart, groupCompatibility, sourceMatchInterface, connectionexists);
				groupCompatibility.AddGroup(this, currentSourceGroup, targetMatchInterface, connectionexists);
				if (connectionexists)
				{
					if (targetConnectiblePart.ConnectedWebParts.Contains(this.SourceWebPart) || this._connectedWebParts.Contains(targetConnectiblePart.SourceWebPart))
					{
						if (targetConnectiblePart.SourceWebPart is WebPart)
						{
							((WebPart)targetConnectiblePart.SourceWebPart).ConnectionFailed = true;
						}
						throw new ConnectionValidationException(this.SourceWebPart, WebPartPageResource.GetString("CommunicationDuplicateError", new object[]
						{
							WebPart.GetEffectiveTitle(this.SourceWebPart),
							WebPart.GetEffectiveTitle(targetConnectiblePart.SourceWebPart)
						}), true);
					}
					targetConnectiblePart.ConnectedWebParts.Add(this.SourceWebPart, null);
					this._connectedWebParts.Add(targetConnectiblePart.SourceWebPart, null);
				}
			}
		}

		// Token: 0x0601D8F4 RID: 121076 RVA: 0x00A2D62C File Offset: 0x00A2B82C
		internal bool IsDirectMatch(InterfaceProperties sourceProperties, InterfaceProperties targetProperties, ref InterfaceProperties consumerProperties, ref InterfaceProperties providerProperties)
		{
			bool flag = !sourceProperties.IsProvider;
			bool flag2 = !targetProperties.IsProvider;
			if (flag && !flag2)
			{
				consumerProperties = sourceProperties;
				providerProperties = targetProperties;
			}
			else
			{
				if (flag || !flag2)
				{
					return false;
				}
				consumerProperties = targetProperties;
				providerProperties = sourceProperties;
			}
			if (this._designer.IsCrossPage)
			{
				return (consumerProperties.BaseType == typeof(IV2Filter) && providerProperties.BaseType == typeof(IV2Filter)) || (consumerProperties.BaseType == typeof(IV2ParametersIn) && providerProperties.BaseType == typeof(IV2ParametersIn)) || (consumerProperties.BaseType == typeof(IWebPartParameters) && providerProperties.BaseType == typeof(IWebPartParameters));
			}
			return ConnectionRuntime.IsMatchingInterfaces(consumerProperties.BaseType, providerProperties.BaseType);
		}

		// Token: 0x0601D8F5 RID: 121077 RVA: 0x00A2D728 File Offset: 0x00A2B928
		internal static string IsV2TransformerNeeded(Type consumerBaseType, Type providerBaseType, bool isCrossPage)
		{
			string text = string.Empty;
			if (providerBaseType == typeof(IV2Row))
			{
				if (consumerBaseType == typeof(IV2Cell))
				{
					if (!isCrossPage)
					{
						text = "RowCellTransform";
					}
				}
				else if (consumerBaseType == typeof(IV2Filter))
				{
					text = "RowFilterTransform";
				}
				else if (consumerBaseType == typeof(IV2ParametersIn))
				{
					text = "RowParametersInTransform";
				}
			}
			else if (providerBaseType == typeof(IV2ParametersOut) && consumerBaseType == typeof(IV2ParametersIn))
			{
				text = "ParametersOutParametersInTransform";
			}
			return text;
		}

		// Token: 0x0601D8F6 RID: 121078 RVA: 0x00A2D7C9 File Offset: 0x00A2B9C9
		internal bool HasCrossPageConnection(InterfaceProperties iProps, WebPart webPart, string groupName)
		{
			return this._connectionRuntime.HasCrossPageConnection(iProps, webPart, groupName);
		}

		// Token: 0x0601D8F7 RID: 121079 RVA: 0x00A2D7D9 File Offset: 0x00A2B9D9
		internal bool IsProviderSideConnection(WPCompatibility sourcePartCompatibility)
		{
			return this._connectionRuntime.IsProviderSideConnection(sourcePartCompatibility.SourceWebPart, this._sourcewebpart);
		}

		// Token: 0x0601D8F8 RID: 121080 RVA: 0x00A2D7F4 File Offset: 0x00A2B9F4
		internal bool IsFrontPageTypeConnection(GroupCompatibility sgroup)
		{
			bool flag = true;
			ArrayList arrayList = new ArrayList((sgroup.TargetGroupsHash[this] as Hashtable).Values);
			foreach (object obj in arrayList)
			{
				GroupCompatibility groupCompatibility = (GroupCompatibility)obj;
				flag = flag && sgroup.IsFrontPageSupportedXForm(groupCompatibility);
			}
			return flag;
		}

		// Token: 0x0601D8F9 RID: 121081 RVA: 0x00A2D874 File Offset: 0x00A2BA74
		private string ShouldDisableWpAsTarget(GroupCompatibility sGroup, bool isConnected, GroupCompatibility targetGp, bool allTargetGroupsMaxedOut)
		{
			string text = string.Empty;
			if (isConnected)
			{
				if (this.SourceWebPart.Zone == null)
				{
					text = WebPartPageResource.GetString("CommunicationToolTipStaticPart", new object[] { WebPart.GetEffectiveTitleUnencoded(this.SourceWebPart) });
				}
				if (sGroup.IsFrontPageSupportedXForm(targetGp))
				{
					text = WebPartPageResource.GetString("CommunicationToolTipUnSupportedTransformer");
				}
				if (sGroup.Group.InterfaceProperties.IsV2Type && targetGp.Group.InterfaceProperties.IsV2Type && this._manager.PersonalizationMode && SPWebPartManager.GetSPWebPartType(sGroup.Parent.SourceWebPart) != WebPartType.OnlyForMe && SPWebPartManager.GetSPWebPartType(this.SourceWebPart) != WebPartType.OnlyForMe)
				{
					text = WebPartPageResource.GetString("CommunicationToolTipAdminCreatedConnection");
				}
				if (this.IsProviderSideConnection(sGroup.Parent))
				{
					text = WebPartPageResource.GetString("CommunicationToolTipUnSupportedTransformer");
				}
			}
			else if (sGroup.MaxConnectionsReached)
			{
				text = WebPartPageResource.GetString("CommunicationToolTipSourceMaxConnectionsReached", new object[] { WebPart.GetEffectiveTitleUnencoded(sGroup.Parent.SourceWebPart) });
			}
			else if (allTargetGroupsMaxedOut)
			{
				text = WebPartPageResource.GetString("CommunicationToolTipAllTargetsMaxConnectionsReached", new object[] { WebPart.GetEffectiveTitleUnencoded(this.SourceWebPart) });
			}
			else if (sGroup.Parent.ConnectedWebParts.Contains(this.SourceWebPart))
			{
				text = WebPartPageResource.GetString("CommunicationToolTipAlreadyConnectedParts");
			}
			else if (!this.IsEnabledAsTargetOnDynamicPinning(sGroup))
			{
				if (sGroup.Parent.WillRunAt == ConnectionRunAt.None)
				{
					text = WebPartPageResource.GetString("CommunicationToolTipDynamicallyPinnedTo", new object[] { sGroup.Group.GroupRunAt.ToString() });
				}
				else
				{
					text = WebPartPageResource.GetString("CommunicationToolTipDynamicallyPinnedTo", new object[] { sGroup.Parent.WillRunAt.ToString() });
				}
			}
			else if (targetGp != null && sGroup.CycleCausingTargets.ContainsKey(targetGp))
			{
				text = WebPartPageResource.GetString("CommunicationToolTipCausesCycles");
			}
			return text;
		}

		// Token: 0x0601D8FA RID: 121082 RVA: 0x00A2DA68 File Offset: 0x00A2BC68
		internal bool ShouldShowWpAsTarget(GroupCompatibility sGroup, ref bool isConnected, ref string toolTip)
		{
			bool flag = true;
			bool flag2 = true;
			bool flag3 = true;
			bool flag4 = true;
			GroupCompatibility groupCompatibility = null;
			foreach (object obj in (sGroup.TargetGroupsHash[this] as Hashtable).Values)
			{
				GroupCompatibility groupCompatibility2 = (GroupCompatibility)obj;
				if (groupCompatibility2.ConnectedToList.Contains(sGroup))
				{
					isConnected = true;
				}
				groupCompatibility = groupCompatibility2;
				if (this._manager.PersonalizationMode)
				{
					flag = flag && groupCompatibility2.ConnectionType == ConnectionType.Consumer;
					flag2 = flag2 && groupCompatibility2.ConnectionType == ConnectionType.Provider;
					flag3 = flag3 && groupCompatibility2.Group.GroupMaxConnections == 1;
				}
				flag4 = flag4 && groupCompatibility2.MaxConnectionsReached;
			}
			bool flag5 = false;
			if (this._manager.CustomizationMode)
			{
				WebPartZone webPartZone = this.SourceWebPart.Zone as WebPartZone;
				flag5 = (isConnected || !this.IsFrontPageTypeConnection(sGroup)) && (isConnected || webPartZone != null) && ((webPartZone != null && webPartZone.AllowCustomization) || webPartZone == null);
			}
			else
			{
				WebPartZone webPartZone2 = (WebPartZone)this.SourceWebPart.Zone;
				flag5 = (isConnected || !this.IsFrontPageTypeConnection(sGroup)) && (isConnected || webPartZone2 != null) && ((webPartZone2 != null && webPartZone2.AllowPersonalization) || webPartZone2 == null);
				if (flag5)
				{
					flag5 = false;
					foreach (object obj2 in (sGroup.TargetGroupsHash[this] as Hashtable).Values)
					{
						GroupCompatibility groupCompatibility3 = (GroupCompatibility)obj2;
						if (!sGroup.Group.InterfaceProperties.IsV2Type || !groupCompatibility3.Group.InterfaceProperties.IsV2Type)
						{
							flag5 = true;
							break;
						}
						if ((SPWebPartManager.GetSPWebPartType(sGroup.Parent.SourceWebPart) != WebPartType.OnlyForMe && SPWebPartManager.GetSPWebPartType(this.SourceWebPart) == WebPartType.OnlyForMe && !flag2) || (SPWebPartManager.GetSPWebPartType(sGroup.Parent.SourceWebPart) == WebPartType.OnlyForMe && SPWebPartManager.GetSPWebPartType(this.SourceWebPart) != WebPartType.OnlyForMe && !flag && !flag3) || (SPWebPartManager.GetSPWebPartType(sGroup.Parent.SourceWebPart) == WebPartType.OnlyForMe && SPWebPartManager.GetSPWebPartType(this.SourceWebPart) == WebPartType.OnlyForMe) || (SPWebPartManager.GetSPWebPartType(sGroup.Parent.SourceWebPart) != WebPartType.OnlyForMe && SPWebPartManager.GetSPWebPartType(this.SourceWebPart) != WebPartType.OnlyForMe && isConnected))
						{
							flag5 = true;
							break;
						}
					}
				}
			}
			if (flag5)
			{
				toolTip = this.ShouldDisableWpAsTarget(sGroup, isConnected, groupCompatibility, flag4);
			}
			return flag5;
		}

		// Token: 0x0601D8FB RID: 121083 RVA: 0x00A2DD20 File Offset: 0x00A2BF20
		private bool IsCrossPageClientSideInitArgs(GroupCompatibility sGroupCompatibility, GroupCompatibility tGroupCompatibility)
		{
			bool flag = false;
			if (sGroupCompatibility.Parent.SourceWebPart is WebPart && tGroupCompatibility.Parent.SourceWebPart is WebPart)
			{
				InterfaceGroup group = sGroupCompatibility.Group;
				InterfaceGroup group2 = tGroupCompatibility.Group;
				InterfaceProperties interfaceProperties = sGroupCompatibility.Group.InterfaceProperties;
				InterfaceProperties interfaceProperties2 = tGroupCompatibility.Group.InterfaceProperties;
				if ((!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Filter)) || (!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2ParametersIn)) || (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Row)) || (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2ParametersOut)))
				{
					flag = flag || ((WebPart)sGroupCompatibility.Parent.SourceWebPart).GetInitEventArgs(group.InterfaceGroupName) == null;
				}
				if ((!interfaceProperties2.IsProvider && interfaceProperties.BaseType == typeof(IV2Filter)) || (!interfaceProperties2.IsProvider && interfaceProperties.BaseType == typeof(IV2ParametersIn)) || (interfaceProperties2.IsProvider && interfaceProperties.BaseType == typeof(IV2Row)) || (interfaceProperties2.IsProvider && interfaceProperties.BaseType == typeof(IV2ParametersOut)))
				{
					flag = flag || ((WebPart)tGroupCompatibility.Parent.SourceWebPart).GetInitEventArgs(group2.InterfaceGroupName) == null;
				}
			}
			return flag;
		}

		// Token: 0x0601D8FC RID: 121084 RVA: 0x00A2DEC8 File Offset: 0x00A2C0C8
		private bool IsEnabledAsTargetOnDynamicPinning(GroupCompatibility sGroup)
		{
			return (this.WillRunAt == ConnectionRunAt.None || sGroup.Parent.WillRunAt == ConnectionRunAt.None || ConnectionRuntime.IsRunAtMatch(this.WillRunAt, sGroup.Parent.WillRunAt)) && (this.WillRunAt == ConnectionRunAt.None || sGroup.Parent.WillRunAt != ConnectionRunAt.None || ConnectionRuntime.IsRunAtMatch(this.WillRunAt, sGroup.Group.GroupRunAt)) && (this.WillRunAt != ConnectionRunAt.None || sGroup.Parent.WillRunAt == ConnectionRunAt.None || this.HasAtleastOneRunAtMatchGroup(sGroup));
		}

		// Token: 0x0601D8FD RID: 121085 RVA: 0x00A2DF50 File Offset: 0x00A2C150
		private bool HasAtleastOneRunAtMatchGroup(GroupCompatibility srcGroupCompatibility)
		{
			foreach (object obj in (srcGroupCompatibility.TargetGroupsHash[this] as Hashtable).Values)
			{
				GroupCompatibility groupCompatibility = (GroupCompatibility)obj;
				if (ConnectionRuntime.IsRunAtMatch(groupCompatibility.Group.GroupRunAt, srcGroupCompatibility.Parent.WillRunAt))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601D8FE RID: 121086 RVA: 0x00A2DFD8 File Offset: 0x00A2C1D8
		internal bool ShouldSendXmlAsTarget(GroupCompatibility sGroup, WebPart SelectedTargetWebPart)
		{
			bool flag = false;
			string empty = string.Empty;
			bool flag2 = false;
			if (this._sourcewebpart == SelectedTargetWebPart)
			{
				bool flag3 = this.ShouldShowWpAsTarget(sGroup, ref flag, ref empty);
				if (flag3 && empty.Length == 0)
				{
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x0601D8FF RID: 121087 RVA: 0x00A2E014 File Offset: 0x00A2C214
		internal void CreateCompatibilityXml(StringWriter stringWriter, string selectedSourceGroupName, WebPart selectedTargetWebPart, string selectedTargetGroupName)
		{
			if (this._sourceinterfacegroups != null)
			{
				stringWriter.Write("<sWebPart ");
				stringWriter.Write("id='MSOConn_" + SPWebPartManager.GetDomObjectID(this._sourcewebpart) + "' ");
				stringWriter.Write("title='" + SPHttpUtility.HtmlEncode(Utility.FakeHTMLEllipsis(WebPart.GetEffectiveTitleUnencoded(this._sourcewebpart), 41)) + "' >");
				foreach (object obj in this._compatibleGroups.Values)
				{
					GroupCompatibility groupCompatibility = (GroupCompatibility)obj;
					if (groupCompatibility.Group.InterfaceGroupName == selectedSourceGroupName && groupCompatibility.ShouldEnableGpAsSource())
					{
						stringWriter.Write("<sg ");
						stringWriter.Write("id='" + SPHttpUtility.HtmlEncode(groupCompatibility.Group.InterfaceGroupName) + "' >");
						stringWriter.Write("<sInterfaces>");
						InterfaceProperties interfaceProperties = groupCompatibility.Group.InterfaceProperties;
						stringWriter.Write("<sInterface ");
						if (!this._manager.IsV2Interface(this._sourcewebpart, interfaceProperties.InterfaceName))
						{
							stringWriter.Write("IsASP='True' ");
						}
						stringWriter.Write("id='" + SPHttpUtility.HtmlEncode(interfaceProperties.InterfaceName) + "' >");
						if ((interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Row)) || (!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Cell)) || (!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Filter)) || (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IWebPartRow)) || (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IWebPartField)) || (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IWebPartParameters)))
						{
							this._designer.GetInitArgOrSchemaXml(interfaceProperties, this._sourcewebpart, stringWriter);
						}
						stringWriter.Write("</sInterface>");
						stringWriter.Write("</sInterfaces>");
						stringWriter.Write("<tParts>");
						foreach (object obj2 in groupCompatibility.TargetGroupsHash.Keys)
						{
							WPCompatibility wpcompatibility = (WPCompatibility)obj2;
							if (wpcompatibility.ShouldSendXmlAsTarget(groupCompatibility, selectedTargetWebPart))
							{
								this._designer.ConnectionStartUpScriptStep2 = ConnectionDesigner.GetConnectionsScriptFunctionStep2(this._sourcewebpart, groupCompatibility, wpcompatibility);
								stringWriter.Write("<tWebPart ");
								stringWriter.Write("id='MSOConn_" + SPWebPartManager.GetDomObjectID(wpcompatibility.SourceWebPart) + "' ");
								stringWriter.Write("title='" + SPHttpUtility.HtmlEncode(Utility.FakeHTMLEllipsis(WebPart.GetEffectiveTitleUnencoded(wpcompatibility.SourceWebPart), 41)) + "' >");
								foreach (object obj3 in (groupCompatibility.TargetGroupsHash[wpcompatibility] as Hashtable).Values)
								{
									GroupCompatibility groupCompatibility2 = (GroupCompatibility)obj3;
									if (groupCompatibility2.ShouldSendXmlAsTarget(groupCompatibility, selectedTargetGroupName))
									{
										stringWriter.Write("<tg ");
										stringWriter.Write("id='" + SPHttpUtility.HtmlEncode(groupCompatibility2.Group.InterfaceGroupName) + "' ");
										stringWriter.Write("gLabel='" + SPHttpUtility.HtmlEncode(Utility.FakeHTMLEllipsis(groupCompatibility2.Group.IGMenuLabel, 26)) + "' ");
										stringWriter.Write("des='" + SPHttpUtility.HtmlEncode(Utility.FakeHTMLEllipsis(groupCompatibility2.Group.Description, 101)) + "' ");
										stringWriter.Write("isMaxedOut='" + groupCompatibility2.MaxConnectionsReached.ToString() + "' ");
										stringWriter.Write("IsASP='" + groupCompatibility2.Group.IsASP.ToString() + "' ");
										stringWriter.Write("isConn='" + groupCompatibility.ConnectedToList.Contains(groupCompatibility2).ToString() + "' >");
										MatchedInterface matchedInterface = groupCompatibility.MatchingInterfacesHash[groupCompatibility2] as MatchedInterface;
										if (matchedInterface != null)
										{
											InterfaceProperties targetInterface = matchedInterface.TargetInterface;
											stringWriter.Write("<tInterface ");
											if (!this._manager.IsV2Interface(wpcompatibility.SourceWebPart, targetInterface.InterfaceName))
											{
												stringWriter.Write("IsASP='True' ");
											}
											stringWriter.Write("id='" + SPHttpUtility.HtmlEncode(targetInterface.InterfaceName) + "' >");
											if ((targetInterface.IsProvider && targetInterface.BaseType == typeof(IV2Row)) || (!targetInterface.IsProvider && targetInterface.BaseType == typeof(IV2Cell)) || (!targetInterface.IsProvider && targetInterface.BaseType == typeof(IV2Filter)))
											{
												this._designer.GetInitArgOrSchemaXml(targetInterface, wpcompatibility.SourceWebPart, stringWriter);
											}
											stringWriter.Write("<mi ");
											stringWriter.Write("id='" + SPHttpUtility.HtmlEncode(matchedInterface.SourceInterface.InterfaceName) + "' ");
											stringWriter.Write("xInfo='" + SPHttpUtility.HtmlEncode(Connection.Decode(matchedInterface.XFormInfo, ConnectionEncoding.XFormEncode)) + "' ");
											stringWriter.Write("isXFormUINeeded='" + SPHttpUtility.HtmlEncode(matchedInterface.IsXFormUINeeded.ToString()) + "'></mi>");
											if (matchedInterface.TxType.Length != 0)
											{
												stringWriter.Write("<xForm ");
												stringWriter.Write("type='" + SPHttpUtility.HtmlEncode(matchedInterface.TxType) + "' ");
												stringWriter.Write("isUINeeded='" + SPHttpUtility.HtmlEncode(matchedInterface.IsXFormUINeeded.ToString()) + "' ></xForm>");
											}
											stringWriter.Write("</tInterface>");
										}
										stringWriter.Write("</tg>");
									}
								}
								stringWriter.Write("</tWebPart>");
							}
						}
						stringWriter.Write("</tParts>");
						stringWriter.Write("</sg>");
					}
				}
				stringWriter.Write("</sWebPart>");
			}
		}

		// Token: 0x0601D900 RID: 121088 RVA: 0x00A2E6EC File Offset: 0x00A2C8EC
		internal void CreateCompatibilityXmlForFp(XmlTextWriter xmlWriter)
		{
			if (this._sourceinterfacegroups != null)
			{
				xmlWriter.WriteStartElement("sWebPart");
				xmlWriter.WriteAttributeString("ID", this._sourcewebpart.ID);
				if (this._sourcewebpart is WebPart)
				{
					xmlWriter.WriteAttributeString("WebPartID", ((WebPart)this._sourcewebpart).StorageKeyAsString);
					xmlWriter.WriteAttributeString("ConnectionID", ((WebPart)this._sourcewebpart).ConnectionID.ToString());
				}
				xmlWriter.WriteAttributeString("pinnedTo", this.WillRunAt.ToString());
				xmlWriter.WriteAttributeString("title", this._sourcewebpart.Title);
				xmlWriter.WriteStartElement("sInterfaces");
				ArrayList interfaceGroups = this._manager.GetInterfaceGroups(this._sourcewebpart);
				if (interfaceGroups != null && interfaceGroups.Count > 0)
				{
					foreach (object obj in interfaceGroups)
					{
						InterfaceGroup interfaceGroup = (InterfaceGroup)obj;
						InterfaceProperties interfaceProperties = interfaceGroup.InterfaceProperties;
						xmlWriter.WriteStartElement("int");
						if (!this._manager.IsV2Interface(this._sourcewebpart, interfaceProperties.InterfaceName))
						{
							xmlWriter.WriteAttributeString("IsASP", "True");
						}
						xmlWriter.WriteAttributeString("id", interfaceProperties.InterfaceName);
						this._designer.GetInitArgOrSchemaXml(interfaceProperties, this._sourcewebpart, xmlWriter);
						xmlWriter.WriteEndElement();
					}
				}
				xmlWriter.WriteEndElement();
				foreach (object obj2 in this._compatibleGroups.Values)
				{
					GroupCompatibility groupCompatibility = (GroupCompatibility)obj2;
					xmlWriter.WriteStartElement("sg");
					xmlWriter.WriteAttributeString("id", groupCompatibility.Group.InterfaceGroupName);
					xmlWriter.WriteAttributeString("gLabel", groupCompatibility.Group.IGMenuLabel);
					xmlWriter.WriteAttributeString("des", groupCompatibility.Group.Description);
					xmlWriter.WriteAttributeString("runAt", groupCompatibility.Group.GroupRunAt.ToString());
					xmlWriter.WriteAttributeString("isMaxedOut", groupCompatibility.MaxConnectionsReached.ToString());
					xmlWriter.WriteAttributeString("ConnectionType", groupCompatibility.Group.ConnectionType.ToString());
					xmlWriter.WriteAttributeString("IsASP", groupCompatibility.Group.IsASP.ToString());
					xmlWriter.WriteStartElement("tParts");
					foreach (object obj3 in groupCompatibility.TargetGroupsHash.Keys)
					{
						WPCompatibility wpcompatibility = (WPCompatibility)obj3;
						xmlWriter.WriteStartElement("tWebPart");
						xmlWriter.WriteAttributeString("ID", wpcompatibility.SourceWebPart.ID);
						if (wpcompatibility.SourceWebPart is WebPart)
						{
							xmlWriter.WriteAttributeString("WebPartID", ((WebPart)wpcompatibility.SourceWebPart).StorageKeyAsString);
							xmlWriter.WriteAttributeString("ConnectionID", ((WebPart)wpcompatibility.SourceWebPart).ConnectionID.ToString());
						}
						xmlWriter.WriteAttributeString("pinnedTo", wpcompatibility.WillRunAt.ToString());
						xmlWriter.WriteAttributeString("title", wpcompatibility.SourceWebPart.Title);
						foreach (object obj4 in (groupCompatibility.TargetGroupsHash[wpcompatibility] as Hashtable).Values)
						{
							GroupCompatibility groupCompatibility2 = (GroupCompatibility)obj4;
							if (!this._designer.IsCrossPage || !this.IsCrossPageClientSideInitArgs(groupCompatibility, groupCompatibility2))
							{
								xmlWriter.WriteStartElement("tg");
								xmlWriter.WriteAttributeString("id", groupCompatibility2.Group.InterfaceGroupName);
								xmlWriter.WriteAttributeString("gLabel", groupCompatibility2.Group.IGMenuLabel);
								xmlWriter.WriteAttributeString("des", groupCompatibility2.Group.Description);
								xmlWriter.WriteAttributeString("isMaxedOut", groupCompatibility2.MaxConnectionsReached.ToString());
								xmlWriter.WriteAttributeString("runAt", groupCompatibility2.Group.GroupRunAt.ToString());
								xmlWriter.WriteAttributeString("ConnectionType", groupCompatibility2.Group.ConnectionType.ToString());
								xmlWriter.WriteAttributeString("IsASP", groupCompatibility2.Group.IsASP.ToString());
								xmlWriter.WriteAttributeString("isConn", groupCompatibility.ConnectedToList.Contains(groupCompatibility2).ToString());
								MatchedInterface matchedInterface = groupCompatibility.MatchingInterfacesHash[groupCompatibility2] as MatchedInterface;
								if (matchedInterface != null)
								{
									InterfaceProperties targetInterface = matchedInterface.TargetInterface;
									xmlWriter.WriteStartElement("tInterface");
									if (!this._manager.IsV2Interface(wpcompatibility.SourceWebPart, targetInterface.InterfaceName))
									{
										xmlWriter.WriteAttributeString("IsASP", "True");
									}
									xmlWriter.WriteAttributeString("id", targetInterface.InterfaceName);
									this._designer.GetInitArgOrSchemaXml(targetInterface, wpcompatibility.SourceWebPart, xmlWriter);
									xmlWriter.WriteStartElement("mi");
									xmlWriter.WriteAttributeString("id", matchedInterface.SourceInterface.InterfaceName);
									xmlWriter.WriteAttributeString("xInfo", matchedInterface.XFormInfo);
									xmlWriter.WriteAttributeString("isXFormUINeeded", matchedInterface.IsXFormUINeeded.ToString());
									xmlWriter.WriteEndElement();
									if (matchedInterface.TxType.Length != 0)
									{
										xmlWriter.WriteStartElement("xForm");
										xmlWriter.WriteAttributeString("type", matchedInterface.TxType);
										xmlWriter.WriteEndElement();
									}
									xmlWriter.WriteEndElement();
								}
								xmlWriter.WriteEndElement();
							}
						}
						xmlWriter.WriteEndElement();
					}
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
			}
		}

		// Token: 0x04018BAC RID: 101292
		private SPWebPartManager _manager;

		// Token: 0x04018BAD RID: 101293
		private WebPart _sourcewebpart;

		// Token: 0x04018BAE RID: 101294
		private ArrayList _sourceinterfacegroups;

		// Token: 0x04018BAF RID: 101295
		private Hashtable _compatibleGroups;

		// Token: 0x04018BB0 RID: 101296
		private ConnectionDesigner _designer;

		// Token: 0x04018BB1 RID: 101297
		private ConnectionRuntime _connectionRuntime;

		// Token: 0x04018BB2 RID: 101298
		private ConnectionRunAt _willRunAt;

		// Token: 0x04018BB3 RID: 101299
		private Hashtable _connectedWebParts;
	}
}
