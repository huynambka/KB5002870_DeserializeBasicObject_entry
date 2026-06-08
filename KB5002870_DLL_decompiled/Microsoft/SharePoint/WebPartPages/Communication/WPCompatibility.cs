using System;
using System.Collections;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages.Communication;

internal sealed class WPCompatibility
{
	private SPWebPartManager _manager;

	private System.Web.UI.WebControls.WebParts.WebPart _sourcewebpart;

	private ArrayList _sourceinterfacegroups;

	private Hashtable _compatibleGroups;

	private ConnectionDesigner _designer;

	private ConnectionRuntime _connectionRuntime;

	private ConnectionRunAt _willRunAt;

	private Hashtable _connectedWebParts;

	internal System.Web.UI.WebControls.WebParts.WebPart SourceWebPart => _sourcewebpart;

	internal Hashtable CompatibleGroupHash => _compatibleGroups;

	internal ConnectionRunAt WillRunAt
	{
		get
		{
			return _willRunAt;
		}
		set
		{
			_willRunAt = value;
		}
	}

	internal Hashtable ConnectedWebParts => _connectedWebParts;

	public WPCompatibility(System.Web.UI.WebControls.WebParts.WebPart wp, ConnectionDesigner designer, SPWebPartManager manager, ConnectionRuntime connectionRuntime)
	{
		_manager = manager;
		_sourcewebpart = wp;
		_designer = designer;
		_connectionRuntime = connectionRuntime;
		_sourceinterfacegroups = manager.GetInterfaceGroups(wp);
		_compatibleGroups = new Hashtable();
		_connectedWebParts = new Hashtable();
	}

	internal void DetermineGroupCompatibilities()
	{
		foreach (InterfaceGroup sourceinterfacegroup in _sourceinterfacegroups)
		{
			GroupCompatibility groupCompatibility;
			if (!_compatibleGroups.Contains(sourceinterfacegroup.InterfaceGroupName))
			{
				groupCompatibility = new GroupCompatibility(sourceinterfacegroup, this, _manager);
				_compatibleGroups.Add(sourceinterfacegroup.InterfaceGroupName, groupCompatibility);
			}
			else
			{
				groupCompatibility = _compatibleGroups[sourceinterfacegroup.InterfaceGroupName] as GroupCompatibility;
			}
			if (!_designer.IsCrossPage || sourceinterfacegroup.AllowCrossPageConnection)
			{
				QueryPartsForCompatibility(sourceinterfacegroup, groupCompatibility);
			}
		}
	}

	private bool IsProviderIncompatibleWithConsumer(System.Web.UI.WebControls.WebParts.WebPart sourceWebPart, InterfaceProperties srcInterfaceProperties, System.Web.UI.WebControls.WebParts.WebPart targetWebPart, InterfaceProperties tgtInterfaceProperties)
	{
		IWebPartConnectionCompatibility webPartConnectionCompatibility = sourceWebPart as IWebPartConnectionCompatibility;
		IWebPartConnectionCompatibility webPartConnectionCompatibility2 = targetWebPart as IWebPartConnectionCompatibility;
		if (webPartConnectionCompatibility == null || webPartConnectionCompatibility.IsCompatibleWith(targetWebPart, srcInterfaceProperties.ConnectionPoint, tgtInterfaceProperties.ConnectionPoint))
		{
			if (webPartConnectionCompatibility2 != null)
			{
				return !webPartConnectionCompatibility2.IsCompatibleWith(sourceWebPart, tgtInterfaceProperties.ConnectionPoint, srcInterfaceProperties.ConnectionPoint);
			}
			return false;
		}
		return true;
	}

	private void QueryPartsForCompatibility(InterfaceGroup sourceGroup, GroupCompatibility currentGroupCompatibility)
	{
		int num = _designer.ConnectionDesignerWebParts.IndexOf(_sourcewebpart) + 1;
		for (int i = num; i < _designer.ConnectionDesignerWebParts.Count; i++)
		{
			System.Web.UI.WebControls.WebParts.WebPart webPart = (System.Web.UI.WebControls.WebParts.WebPart)_designer.ConnectionDesignerWebParts[i];
			if (webPart.IsClosed || ((_designer.InWebServiceMode || (_manager.GetPermissions(webPart) == Permissions.None && webPart.Zone != null)) && !_designer.InWebServiceMode) || _manager.GetInterfaceGroups(webPart) == null || webPart == _sourcewebpart)
			{
				continue;
			}
			ArrayList interfaceGroups = _manager.GetInterfaceGroups(webPart);
			if (interfaceGroups == null)
			{
				continue;
			}
			WPCompatibility wPCompatibility = null;
			if (_designer.SPConnectionsHash.Contains(webPart))
			{
				wPCompatibility = _designer.SPConnectionsHash[webPart] as WPCompatibility;
			}
			else
			{
				wPCompatibility = new WPCompatibility(webPart, _designer, _manager, _connectionRuntime);
				_designer.SPConnectionsHash.Add(webPart, wPCompatibility);
			}
			foreach (InterfaceGroup item in interfaceGroups)
			{
				if ((!_designer.IsCrossPage || item.AllowCrossPageConnection) && !IsProviderIncompatibleWithConsumer(_sourcewebpart, sourceGroup.InterfaceProperties, webPart, item.InterfaceProperties))
				{
					IsCompatibleGroup(item, wPCompatibility, currentGroupCompatibility);
				}
			}
		}
	}

	private void IsCompatibleGroup(InterfaceGroup igroupTarget, WPCompatibility targetConnectiblePart, GroupCompatibility currentSourceGroup)
	{
		bool flag = false;
		bool connectionexists = true;
		InterfaceProperties consumerProperties = null;
		InterfaceProperties providerProperties = null;
		bool flag2 = false;
		string empty = string.Empty;
		bool flag3 = false;
		MatchedInterface matchedInterface = null;
		System.Web.UI.WebControls.WebParts.WebPart webPart = null;
		System.Web.UI.WebControls.WebParts.WebPart webPart2 = null;
		bool flag4 = false;
		MatchedInterface matchedInterface2 = null;
		string text = string.Empty;
		string text2 = string.Empty;
		InterfaceProperties interfaceProperties = currentSourceGroup.Group.InterfaceProperties;
		InterfaceProperties interfaceProperties2 = igroupTarget.InterfaceProperties;
		flag2 = IsDirectMatch(interfaceProperties, interfaceProperties2, ref consumerProperties, ref providerProperties);
		if (consumerProperties != null && providerProperties != null)
		{
			if (consumerProperties == interfaceProperties2)
			{
				webPart = targetConnectiblePart.SourceWebPart;
				webPart2 = _sourcewebpart;
				text = igroupTarget.InterfaceGroupName;
				text2 = currentSourceGroup.Group.InterfaceGroupName;
			}
			else
			{
				webPart = _sourcewebpart;
				webPart2 = targetConnectiblePart.SourceWebPart;
				text = currentSourceGroup.Group.InterfaceGroupName;
				text2 = igroupTarget.InterfaceGroupName;
			}
		}
		empty = string.Empty;
		if (!flag2 && consumerProperties != null && providerProperties != null)
		{
			if (providerProperties.IsV2Type && consumerProperties.IsV2Type)
			{
				empty = IsV2TransformerNeeded(consumerProperties.BaseType, providerProperties.BaseType, _designer.IsCrossPage);
				if (!string.IsNullOrEmpty(empty))
				{
					flag3 = true;
				}
			}
			else
			{
				empty = _manager.GetAspTransformerTypeName(webPart2, webPart, text2, text, _designer.IsCrossPage);
				WebPartTransformer transformer = _manager.GetTransformer(empty, null);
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
		if (consumerProperties != null && providerProperties != null && (flag2 || (!flag2 && !string.IsNullOrEmpty(empty))))
		{
			matchedInterface = (string.IsNullOrEmpty(empty) ? new MatchedInterface(interfaceProperties2, interfaceProperties) : new MatchedInterface(interfaceProperties2, interfaceProperties, empty, flag3));
			flag4 = _connectionRuntime.IsConnected(text, text2, webPart, webPart2);
			connectionexists = flag4;
			if (empty.Length != 0 && flag3 && flag4)
			{
				matchedInterface.XFormInfo = _connectionRuntime.GetXformInfo(consumerProperties, providerProperties, webPart, webPart2);
			}
			matchedInterface2 = new MatchedInterface(interfaceProperties, interfaceProperties2, matchedInterface.TxType, matchedInterface.XFormInfo, flag3);
			flag = true;
		}
		if (flag && matchedInterface != null && matchedInterface2 != null)
		{
			AddAsCompatible(igroupTarget, targetConnectiblePart, currentSourceGroup, matchedInterface, matchedInterface2, connectionexists);
		}
	}

	private void AddAsCompatible(InterfaceGroup igroupTarget, WPCompatibility targetConnectiblePart, GroupCompatibility currentSourceGroup, MatchedInterface sourceMatchInterface, MatchedInterface targetMatchInterface, bool connectionexists)
	{
		ConnectionRunAt groupRunAt = currentSourceGroup.Group.GroupRunAt;
		ConnectionRunAt groupRunAt2 = igroupTarget.GroupRunAt;
		if (!connectionexists && !ConnectionRuntime.IsRunAtMatch(groupRunAt, groupRunAt2))
		{
			return;
		}
		GroupCompatibility groupCompatibility;
		if (targetConnectiblePart.CompatibleGroupHash.Contains(igroupTarget.InterfaceGroupName))
		{
			groupCompatibility = targetConnectiblePart.CompatibleGroupHash[igroupTarget.InterfaceGroupName] as GroupCompatibility;
		}
		else
		{
			groupCompatibility = new GroupCompatibility(igroupTarget, targetConnectiblePart, _manager);
			targetConnectiblePart.CompatibleGroupHash.Add(igroupTarget.InterfaceGroupName, groupCompatibility);
		}
		currentSourceGroup.AddGroup(targetConnectiblePart, groupCompatibility, sourceMatchInterface, connectionexists);
		groupCompatibility.AddGroup(this, currentSourceGroup, targetMatchInterface, connectionexists);
		if (!connectionexists)
		{
			return;
		}
		if (targetConnectiblePart.ConnectedWebParts.Contains(SourceWebPart) || _connectedWebParts.Contains(targetConnectiblePart.SourceWebPart))
		{
			if (targetConnectiblePart.SourceWebPart is WebPart)
			{
				((WebPart)targetConnectiblePart.SourceWebPart).ConnectionFailed = true;
			}
			throw new ConnectionValidationException(SourceWebPart, WebPartPageResource.GetString("CommunicationDuplicateError", WebPart.GetEffectiveTitle(SourceWebPart), WebPart.GetEffectiveTitle(targetConnectiblePart.SourceWebPart)), disableMenus: true);
		}
		targetConnectiblePart.ConnectedWebParts.Add(SourceWebPart, null);
		_connectedWebParts.Add(targetConnectiblePart.SourceWebPart, null);
	}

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
		if (_designer.IsCrossPage)
		{
			if ((!(consumerProperties.BaseType == typeof(IV2Filter)) || !(providerProperties.BaseType == typeof(IV2Filter))) && (!(consumerProperties.BaseType == typeof(IV2ParametersIn)) || !(providerProperties.BaseType == typeof(IV2ParametersIn))))
			{
				if (consumerProperties.BaseType == typeof(IWebPartParameters))
				{
					return providerProperties.BaseType == typeof(IWebPartParameters);
				}
				return false;
			}
			return true;
		}
		return ConnectionRuntime.IsMatchingInterfaces(consumerProperties.BaseType, providerProperties.BaseType);
	}

	internal static string IsV2TransformerNeeded(Type consumerBaseType, Type providerBaseType, bool isCrossPage)
	{
		string result = string.Empty;
		if (providerBaseType == typeof(IV2Row))
		{
			if (consumerBaseType == typeof(IV2Cell))
			{
				if (!isCrossPage)
				{
					result = "RowCellTransform";
				}
			}
			else if (consumerBaseType == typeof(IV2Filter))
			{
				result = "RowFilterTransform";
			}
			else if (consumerBaseType == typeof(IV2ParametersIn))
			{
				result = "RowParametersInTransform";
			}
		}
		else if (providerBaseType == typeof(IV2ParametersOut) && consumerBaseType == typeof(IV2ParametersIn))
		{
			result = "ParametersOutParametersInTransform";
		}
		return result;
	}

	internal bool HasCrossPageConnection(InterfaceProperties iProps, System.Web.UI.WebControls.WebParts.WebPart webPart, string groupName)
	{
		return _connectionRuntime.HasCrossPageConnection(iProps, webPart, groupName);
	}

	internal bool IsProviderSideConnection(WPCompatibility sourcePartCompatibility)
	{
		return _connectionRuntime.IsProviderSideConnection(sourcePartCompatibility.SourceWebPart, _sourcewebpart);
	}

	internal bool IsFrontPageTypeConnection(GroupCompatibility sgroup)
	{
		bool flag = true;
		ArrayList arrayList = new ArrayList((sgroup.TargetGroupsHash[this] as Hashtable).Values);
		foreach (GroupCompatibility item in arrayList)
		{
			flag = flag && sgroup.IsFrontPageSupportedXForm(item);
		}
		return flag;
	}

	private string ShouldDisableWpAsTarget(GroupCompatibility sGroup, bool isConnected, GroupCompatibility targetGp, bool allTargetGroupsMaxedOut)
	{
		string result = string.Empty;
		if (isConnected)
		{
			if (SourceWebPart.Zone == null)
			{
				result = WebPartPageResource.GetString("CommunicationToolTipStaticPart", WebPart.GetEffectiveTitleUnencoded(SourceWebPart));
			}
			if (sGroup.IsFrontPageSupportedXForm(targetGp))
			{
				result = WebPartPageResource.GetString("CommunicationToolTipUnSupportedTransformer");
			}
			if (sGroup.Group.InterfaceProperties.IsV2Type && targetGp.Group.InterfaceProperties.IsV2Type && _manager.PersonalizationMode && SPWebPartManager.GetSPWebPartType(sGroup.Parent.SourceWebPart) != WebPartType.OnlyForMe && SPWebPartManager.GetSPWebPartType(SourceWebPart) != WebPartType.OnlyForMe)
			{
				result = WebPartPageResource.GetString("CommunicationToolTipAdminCreatedConnection");
			}
			if (IsProviderSideConnection(sGroup.Parent))
			{
				result = WebPartPageResource.GetString("CommunicationToolTipUnSupportedTransformer");
			}
		}
		else if (sGroup.MaxConnectionsReached)
		{
			result = WebPartPageResource.GetString("CommunicationToolTipSourceMaxConnectionsReached", WebPart.GetEffectiveTitleUnencoded(sGroup.Parent.SourceWebPart));
		}
		else if (allTargetGroupsMaxedOut)
		{
			result = WebPartPageResource.GetString("CommunicationToolTipAllTargetsMaxConnectionsReached", WebPart.GetEffectiveTitleUnencoded(SourceWebPart));
		}
		else if (sGroup.Parent.ConnectedWebParts.Contains(SourceWebPart))
		{
			result = WebPartPageResource.GetString("CommunicationToolTipAlreadyConnectedParts");
		}
		else if (!IsEnabledAsTargetOnDynamicPinning(sGroup))
		{
			result = ((sGroup.Parent.WillRunAt != ConnectionRunAt.None) ? WebPartPageResource.GetString("CommunicationToolTipDynamicallyPinnedTo", sGroup.Parent.WillRunAt.ToString()) : WebPartPageResource.GetString("CommunicationToolTipDynamicallyPinnedTo", sGroup.Group.GroupRunAt.ToString()));
		}
		else if (targetGp != null && sGroup.CycleCausingTargets.ContainsKey(targetGp))
		{
			result = WebPartPageResource.GetString("CommunicationToolTipCausesCycles");
		}
		return result;
	}

	internal bool ShouldShowWpAsTarget(GroupCompatibility sGroup, ref bool isConnected, ref string toolTip)
	{
		bool flag = true;
		bool flag2 = true;
		bool flag3 = true;
		bool flag4 = true;
		GroupCompatibility targetGp = null;
		foreach (GroupCompatibility value in (sGroup.TargetGroupsHash[this] as Hashtable).Values)
		{
			if (value.ConnectedToList.Contains(sGroup))
			{
				isConnected = true;
			}
			targetGp = value;
			if (_manager.PersonalizationMode)
			{
				flag = flag && value.ConnectionType == ConnectionType.Consumer;
				flag2 = flag2 && value.ConnectionType == ConnectionType.Provider;
				flag3 = flag3 && value.Group.GroupMaxConnections == 1;
			}
			flag4 = flag4 && value.MaxConnectionsReached;
		}
		bool flag5 = false;
		if (_manager.CustomizationMode)
		{
			WebPartZone webPartZone = SourceWebPart.Zone as WebPartZone;
			flag5 = (isConnected || !IsFrontPageTypeConnection(sGroup)) && (isConnected || webPartZone != null) && ((webPartZone != null && webPartZone.AllowCustomization) || webPartZone == null);
		}
		else
		{
			WebPartZone webPartZone2 = (WebPartZone)SourceWebPart.Zone;
			flag5 = (isConnected || !IsFrontPageTypeConnection(sGroup)) && (isConnected || webPartZone2 != null) && ((webPartZone2 != null && webPartZone2.AllowPersonalization) || webPartZone2 == null);
			if (flag5)
			{
				flag5 = false;
				foreach (GroupCompatibility value2 in (sGroup.TargetGroupsHash[this] as Hashtable).Values)
				{
					if (!sGroup.Group.InterfaceProperties.IsV2Type || !value2.Group.InterfaceProperties.IsV2Type)
					{
						flag5 = true;
						break;
					}
					if ((SPWebPartManager.GetSPWebPartType(sGroup.Parent.SourceWebPart) != WebPartType.OnlyForMe && SPWebPartManager.GetSPWebPartType(SourceWebPart) == WebPartType.OnlyForMe && !flag2) || (SPWebPartManager.GetSPWebPartType(sGroup.Parent.SourceWebPart) == WebPartType.OnlyForMe && SPWebPartManager.GetSPWebPartType(SourceWebPart) != WebPartType.OnlyForMe && !flag && !flag3) || (SPWebPartManager.GetSPWebPartType(sGroup.Parent.SourceWebPart) == WebPartType.OnlyForMe && SPWebPartManager.GetSPWebPartType(SourceWebPart) == WebPartType.OnlyForMe) || (SPWebPartManager.GetSPWebPartType(sGroup.Parent.SourceWebPart) != WebPartType.OnlyForMe && SPWebPartManager.GetSPWebPartType(SourceWebPart) != WebPartType.OnlyForMe && isConnected))
					{
						flag5 = true;
						break;
					}
				}
			}
		}
		if (flag5)
		{
			toolTip = ShouldDisableWpAsTarget(sGroup, isConnected, targetGp, flag4);
		}
		return flag5;
	}

	private bool IsCrossPageClientSideInitArgs(GroupCompatibility sGroupCompatibility, GroupCompatibility tGroupCompatibility)
	{
		bool flag = false;
		if (sGroupCompatibility.Parent.SourceWebPart is WebPart && tGroupCompatibility.Parent.SourceWebPart is WebPart)
		{
			InterfaceGroup interfaceGroup = sGroupCompatibility.Group;
			InterfaceGroup interfaceGroup2 = tGroupCompatibility.Group;
			InterfaceProperties interfaceProperties = sGroupCompatibility.Group.InterfaceProperties;
			InterfaceProperties interfaceProperties2 = tGroupCompatibility.Group.InterfaceProperties;
			if ((!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Filter)) || (!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2ParametersIn)) || (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Row)) || (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2ParametersOut)))
			{
				flag = ((flag || ((WebPart)sGroupCompatibility.Parent.SourceWebPart).GetInitEventArgs(interfaceGroup.InterfaceGroupName) == null) ? true : false);
			}
			if ((!interfaceProperties2.IsProvider && interfaceProperties.BaseType == typeof(IV2Filter)) || (!interfaceProperties2.IsProvider && interfaceProperties.BaseType == typeof(IV2ParametersIn)) || (interfaceProperties2.IsProvider && interfaceProperties.BaseType == typeof(IV2Row)) || (interfaceProperties2.IsProvider && interfaceProperties.BaseType == typeof(IV2ParametersOut)))
			{
				flag = ((flag || ((WebPart)tGroupCompatibility.Parent.SourceWebPart).GetInitEventArgs(interfaceGroup2.InterfaceGroupName) == null) ? true : false);
			}
		}
		return flag;
	}

	private bool IsEnabledAsTargetOnDynamicPinning(GroupCompatibility sGroup)
	{
		if ((WillRunAt == ConnectionRunAt.None || sGroup.Parent.WillRunAt == ConnectionRunAt.None || ConnectionRuntime.IsRunAtMatch(WillRunAt, sGroup.Parent.WillRunAt)) && (WillRunAt == ConnectionRunAt.None || sGroup.Parent.WillRunAt != ConnectionRunAt.None || ConnectionRuntime.IsRunAtMatch(WillRunAt, sGroup.Group.GroupRunAt)))
		{
			if (WillRunAt == ConnectionRunAt.None && sGroup.Parent.WillRunAt != ConnectionRunAt.None)
			{
				return HasAtleastOneRunAtMatchGroup(sGroup);
			}
			return true;
		}
		return false;
	}

	private bool HasAtleastOneRunAtMatchGroup(GroupCompatibility srcGroupCompatibility)
	{
		foreach (GroupCompatibility value in (srcGroupCompatibility.TargetGroupsHash[this] as Hashtable).Values)
		{
			if (ConnectionRuntime.IsRunAtMatch(value.Group.GroupRunAt, srcGroupCompatibility.Parent.WillRunAt))
			{
				return true;
			}
		}
		return false;
	}

	internal bool ShouldSendXmlAsTarget(GroupCompatibility sGroup, System.Web.UI.WebControls.WebParts.WebPart SelectedTargetWebPart)
	{
		bool isConnected = false;
		string toolTip = string.Empty;
		bool result = false;
		if (_sourcewebpart == SelectedTargetWebPart && ShouldShowWpAsTarget(sGroup, ref isConnected, ref toolTip) && toolTip.Length == 0)
		{
			result = true;
		}
		return result;
	}

	internal void CreateCompatibilityXml(StringWriter stringWriter, string selectedSourceGroupName, System.Web.UI.WebControls.WebParts.WebPart selectedTargetWebPart, string selectedTargetGroupName)
	{
		if (_sourceinterfacegroups == null)
		{
			return;
		}
		stringWriter.Write("<sWebPart ");
		stringWriter.Write("id='MSOConn_" + SPWebPartManager.GetDomObjectID(_sourcewebpart) + "' ");
		stringWriter.Write("title='" + SPHttpUtility.HtmlEncode(Utility.FakeHTMLEllipsis(WebPart.GetEffectiveTitleUnencoded(_sourcewebpart), 41)) + "' >");
		foreach (GroupCompatibility value in _compatibleGroups.Values)
		{
			if (!(value.Group.InterfaceGroupName == selectedSourceGroupName) || !value.ShouldEnableGpAsSource())
			{
				continue;
			}
			stringWriter.Write("<sg ");
			stringWriter.Write("id='" + SPHttpUtility.HtmlEncode(value.Group.InterfaceGroupName) + "' >");
			stringWriter.Write("<sInterfaces>");
			InterfaceProperties interfaceProperties = value.Group.InterfaceProperties;
			stringWriter.Write("<sInterface ");
			if (!_manager.IsV2Interface(_sourcewebpart, interfaceProperties.InterfaceName))
			{
				stringWriter.Write("IsASP='True' ");
			}
			stringWriter.Write("id='" + SPHttpUtility.HtmlEncode(interfaceProperties.InterfaceName) + "' >");
			if ((interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Row)) || (!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Cell)) || (!interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IV2Filter)) || (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IWebPartRow)) || (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IWebPartField)) || (interfaceProperties.IsProvider && interfaceProperties.BaseType == typeof(IWebPartParameters)))
			{
				_designer.GetInitArgOrSchemaXml(interfaceProperties, _sourcewebpart, stringWriter);
			}
			stringWriter.Write("</sInterface>");
			stringWriter.Write("</sInterfaces>");
			stringWriter.Write("<tParts>");
			foreach (WPCompatibility key in value.TargetGroupsHash.Keys)
			{
				if (!key.ShouldSendXmlAsTarget(value, selectedTargetWebPart))
				{
					continue;
				}
				_designer.ConnectionStartUpScriptStep2 = ConnectionDesigner.GetConnectionsScriptFunctionStep2(_sourcewebpart, value, key);
				stringWriter.Write("<tWebPart ");
				stringWriter.Write("id='MSOConn_" + SPWebPartManager.GetDomObjectID(key.SourceWebPart) + "' ");
				stringWriter.Write("title='" + SPHttpUtility.HtmlEncode(Utility.FakeHTMLEllipsis(WebPart.GetEffectiveTitleUnencoded(key.SourceWebPart), 41)) + "' >");
				foreach (GroupCompatibility value2 in (value.TargetGroupsHash[key] as Hashtable).Values)
				{
					if (!value2.ShouldSendXmlAsTarget(value, selectedTargetGroupName))
					{
						continue;
					}
					stringWriter.Write("<tg ");
					stringWriter.Write("id='" + SPHttpUtility.HtmlEncode(value2.Group.InterfaceGroupName) + "' ");
					stringWriter.Write("gLabel='" + SPHttpUtility.HtmlEncode(Utility.FakeHTMLEllipsis(value2.Group.IGMenuLabel, 26)) + "' ");
					stringWriter.Write("des='" + SPHttpUtility.HtmlEncode(Utility.FakeHTMLEllipsis(value2.Group.Description, 101)) + "' ");
					stringWriter.Write("isMaxedOut='" + value2.MaxConnectionsReached + "' ");
					stringWriter.Write("IsASP='" + value2.Group.IsASP + "' ");
					stringWriter.Write("isConn='" + value.ConnectedToList.Contains(value2) + "' >");
					if (value.MatchingInterfacesHash[value2] is MatchedInterface { TargetInterface: var targetInterface } matchedInterface)
					{
						stringWriter.Write("<tInterface ");
						if (!_manager.IsV2Interface(key.SourceWebPart, targetInterface.InterfaceName))
						{
							stringWriter.Write("IsASP='True' ");
						}
						stringWriter.Write("id='" + SPHttpUtility.HtmlEncode(targetInterface.InterfaceName) + "' >");
						if ((targetInterface.IsProvider && targetInterface.BaseType == typeof(IV2Row)) || (!targetInterface.IsProvider && targetInterface.BaseType == typeof(IV2Cell)) || (!targetInterface.IsProvider && targetInterface.BaseType == typeof(IV2Filter)))
						{
							_designer.GetInitArgOrSchemaXml(targetInterface, key.SourceWebPart, stringWriter);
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
				stringWriter.Write("</tWebPart>");
			}
			stringWriter.Write("</tParts>");
			stringWriter.Write("</sg>");
		}
		stringWriter.Write("</sWebPart>");
	}

	internal void CreateCompatibilityXmlForFp(XmlTextWriter xmlWriter)
	{
		if (_sourceinterfacegroups == null)
		{
			return;
		}
		xmlWriter.WriteStartElement("sWebPart");
		xmlWriter.WriteAttributeString("ID", _sourcewebpart.ID);
		if (_sourcewebpart is WebPart)
		{
			xmlWriter.WriteAttributeString("WebPartID", ((WebPart)_sourcewebpart).StorageKeyAsString);
			xmlWriter.WriteAttributeString("ConnectionID", ((WebPart)_sourcewebpart).ConnectionID.ToString());
		}
		xmlWriter.WriteAttributeString("pinnedTo", WillRunAt.ToString());
		xmlWriter.WriteAttributeString("title", _sourcewebpart.Title);
		xmlWriter.WriteStartElement("sInterfaces");
		ArrayList interfaceGroups = _manager.GetInterfaceGroups(_sourcewebpart);
		if (interfaceGroups != null && interfaceGroups.Count > 0)
		{
			foreach (InterfaceGroup item in interfaceGroups)
			{
				InterfaceProperties interfaceProperties = item.InterfaceProperties;
				xmlWriter.WriteStartElement("int");
				if (!_manager.IsV2Interface(_sourcewebpart, interfaceProperties.InterfaceName))
				{
					xmlWriter.WriteAttributeString("IsASP", "True");
				}
				xmlWriter.WriteAttributeString("id", interfaceProperties.InterfaceName);
				_designer.GetInitArgOrSchemaXml(interfaceProperties, _sourcewebpart, xmlWriter);
				xmlWriter.WriteEndElement();
			}
		}
		xmlWriter.WriteEndElement();
		foreach (GroupCompatibility value in _compatibleGroups.Values)
		{
			xmlWriter.WriteStartElement("sg");
			xmlWriter.WriteAttributeString("id", value.Group.InterfaceGroupName);
			xmlWriter.WriteAttributeString("gLabel", value.Group.IGMenuLabel);
			xmlWriter.WriteAttributeString("des", value.Group.Description);
			xmlWriter.WriteAttributeString("runAt", value.Group.GroupRunAt.ToString());
			xmlWriter.WriteAttributeString("isMaxedOut", value.MaxConnectionsReached.ToString());
			xmlWriter.WriteAttributeString("ConnectionType", value.Group.ConnectionType.ToString());
			xmlWriter.WriteAttributeString("IsASP", value.Group.IsASP.ToString());
			xmlWriter.WriteStartElement("tParts");
			foreach (WPCompatibility key in value.TargetGroupsHash.Keys)
			{
				xmlWriter.WriteStartElement("tWebPart");
				xmlWriter.WriteAttributeString("ID", key.SourceWebPart.ID);
				if (key.SourceWebPart is WebPart)
				{
					xmlWriter.WriteAttributeString("WebPartID", ((WebPart)key.SourceWebPart).StorageKeyAsString);
					xmlWriter.WriteAttributeString("ConnectionID", ((WebPart)key.SourceWebPart).ConnectionID.ToString());
				}
				xmlWriter.WriteAttributeString("pinnedTo", key.WillRunAt.ToString());
				xmlWriter.WriteAttributeString("title", key.SourceWebPart.Title);
				foreach (GroupCompatibility value2 in (value.TargetGroupsHash[key] as Hashtable).Values)
				{
					if (_designer.IsCrossPage && IsCrossPageClientSideInitArgs(value, value2))
					{
						continue;
					}
					xmlWriter.WriteStartElement("tg");
					xmlWriter.WriteAttributeString("id", value2.Group.InterfaceGroupName);
					xmlWriter.WriteAttributeString("gLabel", value2.Group.IGMenuLabel);
					xmlWriter.WriteAttributeString("des", value2.Group.Description);
					xmlWriter.WriteAttributeString("isMaxedOut", value2.MaxConnectionsReached.ToString());
					xmlWriter.WriteAttributeString("runAt", value2.Group.GroupRunAt.ToString());
					xmlWriter.WriteAttributeString("ConnectionType", value2.Group.ConnectionType.ToString());
					xmlWriter.WriteAttributeString("IsASP", value2.Group.IsASP.ToString());
					xmlWriter.WriteAttributeString("isConn", value.ConnectedToList.Contains(value2).ToString());
					if (value.MatchingInterfacesHash[value2] is MatchedInterface { TargetInterface: var targetInterface } matchedInterface)
					{
						xmlWriter.WriteStartElement("tInterface");
						if (!_manager.IsV2Interface(key.SourceWebPart, targetInterface.InterfaceName))
						{
							xmlWriter.WriteAttributeString("IsASP", "True");
						}
						xmlWriter.WriteAttributeString("id", targetInterface.InterfaceName);
						_designer.GetInitArgOrSchemaXml(targetInterface, key.SourceWebPart, xmlWriter);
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
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}
}
