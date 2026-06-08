using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002EA8 RID: 11944
	internal sealed class PersistConnection
	{
		// Token: 0x0601CE3F RID: 118335 RVA: 0x009DE294 File Offset: 0x009DC494
		public PersistConnection(ConnectionDesigner designer, SPWebPartManager manager)
		{
			this._designer = designer;
			this._manager = manager;
			Page page = this._manager.Page;
			if (this._designer.SelectedSourceWebPart == null || this._designer.SelectedTargetWebPart == null || this._designer.SelectedSourceGroupName.Length == 0)
			{
				return;
			}
			string empty = string.Empty;
			this._sourceWebPart = this._designer.SelectedSourceWebPart;
			this._targetWebPart = this._designer.SelectedTargetWebPart;
			this._sourceGroupName = this._designer.SelectedSourceGroupName;
			this._targetGroupName = this._designer.SelectedTargetGroupName;
			if (this._designer.SPConnectionsHash[this._sourceWebPart] != null && this._designer.SPConnectionsHash[this._targetWebPart] != null)
			{
				this._sCompatibility = this._designer.SPConnectionsHash[this._sourceWebPart] as WPCompatibility;
				this._tCompatibility = this._designer.SPConnectionsHash[this._targetWebPart] as WPCompatibility;
				if (this._sCompatibility.CompatibleGroupHash.Contains(this._sourceGroupName))
				{
					this._sourceGroupCompatibility = this._sCompatibility.CompatibleGroupHash[this._sourceGroupName] as GroupCompatibility;
					if (this._sourceGroupCompatibility.TargetGroupsHash.ContainsKey(this._tCompatibility))
					{
						bool flag = SPRequestParameterUtility.GetValue<string>(page.Request, "MSOConn_CreationStep", SPRequestParameterSource.Form) == "1";
						if (this._sourceGroupCompatibility.HasMutipleBrowserCompatibleGroups(this._tCompatibility) && flag)
						{
							this._designer.ShowConnectionDialogsOnPageLoad = true;
							return;
						}
						if ((this._sourceGroupCompatibility.TargetGroupsHash[this._tCompatibility] as Hashtable).Contains(this._targetGroupName))
						{
							this._targetGroupCompatibility = (this._sourceGroupCompatibility.TargetGroupsHash[this._tCompatibility] as Hashtable)[this._targetGroupName] as GroupCompatibility;
							if (this._sourceGroupCompatibility.IsTransformerUINeeded(this._targetGroupCompatibility) && flag)
							{
								this._designer.ShowConnectionDialogsOnPageLoad = true;
								return;
							}
							string txType = ((MatchedInterface)this._sourceGroupCompatibility.MatchingInterfacesHash[this._targetGroupCompatibility]).TxType;
							string text = SPRequestParameterUtility.GetValue<string>(page.Request, "MSOConn_AspXForm", SPRequestParameterSource.Form);
							if (!string.IsNullOrEmpty(text))
							{
								text = SPHttpUtility.HtmlDecode(text);
							}
							else
							{
								text = Connection.Encode(SPHttpUtility.HtmlDecode(SPRequestParameterUtility.GetValue<string>(page.Request, "MSOConn_XForm1", SPRequestParameterSource.Form)), ConnectionEncoding.XFormEncode);
								if ((this._sourceGroupCompatibility.MatchingInterfacesHash[this._targetGroupCompatibility] as MatchedInterface).TxType == "RowFilterTransform")
								{
									text = text + "=" + Connection.Encode(SPHttpUtility.HtmlDecode(SPRequestParameterUtility.GetValue<string>(page.Request, "MSOConn_XForm2", SPRequestParameterSource.Form)), ConnectionEncoding.XFormEncode);
								}
							}
							this._designer.UpdateRunAtOptions();
							if (this._designer.ShouldEnableWpAsSource(this._sourceWebPart) && this._tCompatibility.ShouldSendXmlAsTarget(this._sourceGroupCompatibility, this._designer.SelectedTargetWebPart) && this._sourceGroupCompatibility.ShouldEnableGpAsSource() && this._targetGroupCompatibility.ShouldSendXmlAsTarget(this._sourceGroupCompatibility, this._designer.SelectedTargetGroupName))
							{
								if (ConnectionDesigner.IsSaveButtonClicked(page))
								{
									this.CreateConnection(txType, text);
								}
								else if (ConnectionDesigner.IsRemoveButtonClicked(page))
								{
									this.RemoveConnection();
								}
								else if (ConnectionDesigner.IsEditButtonClicked(page))
								{
									this.EditConnection(txType, text);
								}
							}
						}
					}
				}
				this.SaveV2Connection();
				return;
			}
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationPartNotFoundError"));
		}

		// Token: 0x0601CE40 RID: 118336 RVA: 0x009DE63C File Offset: 0x009DC83C
		private void SaveV2Connection()
		{
			if (this._manager.IsV2Interface(this._sourceWebPart, this._sourceGroupName) && this._manager.IsV2Interface(this._targetWebPart, this._targetGroupName) && !this._malFormedConnection && this._sourceWebPart != null && this._targetWebPart != null && !this._designer.ShowConnectionDialogsOnPageLoad)
			{
				try
				{
					if (this._sourceWPConnectionsModified)
					{
						SPLayoutProperties splayoutProperties = new SPLayoutProperties(this._manager, this._sourceWebPart);
						this._manager.WPSavePropertiesInternal(splayoutProperties);
					}
					if (this._targetWPConnectionsModified)
					{
						SPLayoutProperties splayoutProperties = new SPLayoutProperties(this._manager, this._targetWebPart);
						this._manager.WPSavePropertiesInternal(splayoutProperties);
					}
				}
				catch
				{
					throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationSaveError"));
				}
			}
		}

		// Token: 0x0601CE41 RID: 118337 RVA: 0x009DE718 File Offset: 0x009DC918
		private bool IsConnected()
		{
			return this._sourceGroupCompatibility.ConnectedToList.Contains(this._targetGroupCompatibility) && this._sCompatibility.ConnectedWebParts.Contains(this._targetWebPart) && this._tCompatibility.ConnectedWebParts.Contains(this._sourceWebPart);
		}

		// Token: 0x0601CE42 RID: 118338 RVA: 0x009DE770 File Offset: 0x009DC970
		private void CreateConnection(string xFormTypeName, string xFormInfo)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = string.Empty;
			string empty = string.Empty;
			if (!this.IsConnected())
			{
				MatchedInterface matchingInterfaces = this._sourceGroupCompatibility.GetMatchingInterfaces(this._targetGroupCompatibility);
				if (matchingInterfaces != null)
				{
					InterfaceProperties sourceInterface = matchingInterfaces.SourceInterface;
					InterfaceProperties targetInterface = matchingInterfaces.TargetInterface;
					WebPart webPart;
					WebPart webPart2;
					if (sourceInterface.IsProvider)
					{
						text = targetInterface.InterfaceName;
						text2 = sourceInterface.InterfaceName;
						webPart = this._targetWebPart;
						webPart2 = this._sourceWebPart;
						text3 = this._targetGroupCompatibility.Group.InterfaceGroupName;
						text4 = this._sourceGroupCompatibility.Group.InterfaceGroupName;
						this._targetWPConnectionsModified = true;
					}
					else
					{
						text = sourceInterface.InterfaceName;
						text2 = targetInterface.InterfaceName;
						webPart = this._sourceWebPart;
						webPart2 = this._targetWebPart;
						text3 = this._sourceGroupCompatibility.Group.InterfaceGroupName;
						text4 = this._targetGroupCompatibility.Group.InterfaceGroupName;
						this._sourceWPConnectionsModified = true;
						this._isSourceConsumer = true;
					}
					if (this._manager.IsV2Interface(webPart2, text2) && this._manager.IsV2Interface(webPart, text))
					{
						string connectionString = this.GetConnectionString(webPart as WebPart, webPart2 as WebPart, text, text2, text3, text4, xFormInfo);
						this.AddToConnectionString(webPart, connectionString);
					}
					else
					{
						ProviderConnectionPoint providerConnectionPoint = this._manager.GetProviderConnectionPoints(webPart2)[text2];
						ConsumerConnectionPoint consumerConnectionPoint = this._manager.GetConsumerConnectionPoints(webPart)[text];
						WebPartTransformer webPartTransformer = null;
						if (!string.IsNullOrEmpty(xFormTypeName))
						{
							webPartTransformer = this._manager.GetTransformer(xFormTypeName, xFormInfo);
						}
						this._manager.SPConnectWebParts(webPart2, providerConnectionPoint, webPart, consumerConnectionPoint, webPartTransformer);
					}
					if (!string.IsNullOrEmpty(xFormInfo))
					{
						matchingInterfaces.XFormInfo = xFormInfo;
						this._targetGroupCompatibility.UpdateXFormInfo(sourceInterface, this._sourceGroupCompatibility, xFormInfo);
					}
					this._sourceGroupCompatibility.AddConnections(this._targetGroupCompatibility);
					this._targetGroupCompatibility.AddConnections(this._sourceGroupCompatibility);
					Dictionary<GroupCompatibility, Dictionary<GroupCompatibility, object>> dictionary = this.CalculateAffectedGroupsAndResetCycleDetectionHash(webPart2, webPart);
					ConnectionCycleDetection connectionCycleDetection = new ConnectionCycleDetection(this._designer);
					connectionCycleDetection.RemoveCyclesInSpecificGroups(dictionary);
					this._malFormedConnection = false;
					return;
				}
			}
			else
			{
				this._malFormedConnection = true;
			}
		}

		// Token: 0x0601CE43 RID: 118339 RVA: 0x009DE994 File Offset: 0x009DCB94
		private string GetConnectionString(WebPart consumerWp, WebPart providerWp, string cInterfaceName, string pInterfaceName, string cGroupName, string pGroupName, string connXForm)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			WebPart webPart = this._sourceWebPart as WebPart;
			WebPart webPart2 = this._targetWebPart as WebPart;
			if (this._manager.CustomizationMode)
			{
				if (webPart.ConnectionID == Guid.Empty)
				{
					webPart.ConnectionID = Guid.NewGuid();
					this._sourceWPConnectionsModified = true;
				}
				if (webPart2.ConnectionID == Guid.Empty)
				{
					webPart2.ConnectionID = Guid.NewGuid();
					this._targetWPConnectionsModified = true;
				}
				text = consumerWp.ConnectionID.ToString();
				text2 = providerWp.ConnectionID.ToString();
			}
			else if (this._manager.PersonalizationMode)
			{
				if (SPWebPartManager.GetSPWebPartType(webPart) == WebPartType.OnlyForMe && webPart.ConnectionID == Guid.Empty)
				{
					webPart.ConnectionID = Guid.NewGuid();
					this._sourceWPConnectionsModified = true;
				}
				else if (SPWebPartManager.GetSPWebPartType(webPart) != WebPartType.OnlyForMe && webPart.ConnectionID == Guid.Empty)
				{
					if (this._isSourceConsumer)
					{
						text = webPart.ID;
					}
					else
					{
						text2 = webPart.ID;
					}
				}
				if (SPWebPartManager.GetSPWebPartType(webPart2) == WebPartType.OnlyForMe && webPart2.ConnectionID == Guid.Empty)
				{
					webPart2.ConnectionID = Guid.NewGuid();
					this._targetWPConnectionsModified = true;
				}
				else if (SPWebPartManager.GetSPWebPartType(webPart2) != WebPartType.OnlyForMe && webPart2.ConnectionID == Guid.Empty)
				{
					if (this._isSourceConsumer)
					{
						text2 = webPart2.ID;
					}
					else
					{
						text = webPart2.ID;
					}
				}
				if (text.Length == 0)
				{
					text = consumerWp.ConnectionID.ToString();
				}
				if (text2.Length == 0)
				{
					text2 = providerWp.ConnectionID.ToString();
				}
			}
			return this.CreateConnectionString(text, text2, cInterfaceName, pInterfaceName, cGroupName, pGroupName, connXForm);
		}

		// Token: 0x0601CE44 RID: 118340 RVA: 0x009DEB70 File Offset: 0x009DCD70
		private void EditConnection(string xFormTypeName, string xFormInfo)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = string.Empty;
			string text5 = string.Empty;
			if (this.IsConnected())
			{
				MatchedInterface matchingInterfaces = this._sourceGroupCompatibility.GetMatchingInterfaces(this._targetGroupCompatibility);
				if (matchingInterfaces != null)
				{
					InterfaceProperties sourceInterface = matchingInterfaces.SourceInterface;
					InterfaceProperties targetInterface = matchingInterfaces.TargetInterface;
					WebPart webPart;
					WebPart webPart2;
					if (sourceInterface.IsProvider)
					{
						text = targetInterface.InterfaceName;
						text2 = sourceInterface.InterfaceName;
						webPart = this._targetWebPart;
						webPart2 = this._sourceWebPart;
						text3 = this._targetGroupCompatibility.Group.InterfaceGroupName;
						text4 = this._sourceGroupCompatibility.Group.InterfaceGroupName;
						this._targetWPConnectionsModified = true;
					}
					else
					{
						text = sourceInterface.InterfaceName;
						text2 = targetInterface.InterfaceName;
						webPart = this._sourceWebPart;
						webPart2 = this._targetWebPart;
						text3 = this._sourceGroupCompatibility.Group.InterfaceGroupName;
						text4 = this._targetGroupCompatibility.Group.InterfaceGroupName;
						this._sourceWPConnectionsModified = true;
					}
					if (xFormInfo.Length != 0)
					{
						text5 = xFormInfo;
					}
					if (this._manager.IsV2Interface(webPart2, text2) && this._manager.IsV2Interface(webPart, text))
					{
						this.RemoveFromConnectionString(webPart, webPart2);
						string text6 = this.CreateConnectionString(((WebPart)webPart).ConnectionID.ToString(), ((WebPart)webPart2).ConnectionID.ToString(), text, text2, text3, text4, text5);
						this.AddToConnectionString(webPart, text6);
					}
					else
					{
						ProviderConnectionPoint providerConnectionPoint = this._manager.GetProviderConnectionPoints(webPart2)[text2];
						ConsumerConnectionPoint consumerConnectionPoint = this._manager.GetConsumerConnectionPoints(webPart)[text];
						this._manager.SPDisconnectWebParts(webPart2, providerConnectionPoint, webPart, consumerConnectionPoint);
						WebPartTransformer webPartTransformer = null;
						if (!string.IsNullOrEmpty(xFormTypeName))
						{
							webPartTransformer = this._manager.GetTransformer(xFormTypeName, xFormInfo);
						}
						this._manager.SPConnectWebParts(webPart2, providerConnectionPoint, webPart, consumerConnectionPoint, webPartTransformer);
					}
					this._malFormedConnection = false;
					matchingInterfaces.XFormInfo = text5;
					this._targetGroupCompatibility.UpdateXFormInfo(sourceInterface, this._sourceGroupCompatibility, text5);
				}
			}
		}

		// Token: 0x0601CE45 RID: 118341 RVA: 0x009DED90 File Offset: 0x009DCF90
		private void AddToConnectionString(WebPart wp, string connectionString)
		{
			string text;
			if (((WebPart)wp).Connections.Length > 0)
			{
				text = ";" + connectionString;
			}
			else
			{
				text = connectionString;
			}
			WebPart webPart = (WebPart)wp;
			webPart.Connections += text;
		}

		// Token: 0x0601CE46 RID: 118342 RVA: 0x009DEDD8 File Offset: 0x009DCFD8
		private string CreateConnectionString(string consumerID, string providerID, string cInterfaceName, string pInterfaceName, string cGroupName, string pGroupName, string xForm)
		{
			if (xForm.Length != 0)
			{
				return string.Format("{0},{1},{2},{3},{4},{5},{6}", new object[] { consumerID, providerID, cInterfaceName, pInterfaceName, cGroupName, pGroupName, xForm });
			}
			return string.Format("{0},{1},{2},{3},{4},{5}", new object[] { consumerID, providerID, cInterfaceName, pInterfaceName, cGroupName, pGroupName });
		}

		// Token: 0x0601CE47 RID: 118343 RVA: 0x009DEE50 File Offset: 0x009DD050
		private void RemoveConnection()
		{
			string text = string.Empty;
			string text2 = string.Empty;
			string empty = string.Empty;
			string empty2 = string.Empty;
			if (this.IsConnected())
			{
				MatchedInterface matchingInterfaces = this._sourceGroupCompatibility.GetMatchingInterfaces(this._targetGroupCompatibility);
				if (matchingInterfaces != null)
				{
					InterfaceProperties sourceInterface = matchingInterfaces.SourceInterface;
					InterfaceProperties targetInterface = matchingInterfaces.TargetInterface;
					WebPart webPart;
					WebPart webPart2;
					if (sourceInterface.IsProvider)
					{
						text = targetInterface.InterfaceName;
						text2 = sourceInterface.InterfaceName;
						webPart = this._targetWebPart;
						webPart2 = this._sourceWebPart;
						string interfaceGroupName = this._targetGroupCompatibility.Group.InterfaceGroupName;
						string interfaceGroupName2 = this._sourceGroupCompatibility.Group.InterfaceGroupName;
						this._targetWPConnectionsModified = true;
					}
					else
					{
						text = sourceInterface.InterfaceName;
						text2 = targetInterface.InterfaceName;
						webPart = this._sourceWebPart;
						webPart2 = this._targetWebPart;
						string interfaceGroupName3 = this._sourceGroupCompatibility.Group.InterfaceGroupName;
						string interfaceGroupName4 = this._targetGroupCompatibility.Group.InterfaceGroupName;
						this._sourceWPConnectionsModified = true;
					}
					if (this._manager.IsV2Interface(webPart2, text2) && this._manager.IsV2Interface(webPart, text))
					{
						this.RemoveFromConnectionString(webPart, webPart2);
					}
					else
					{
						ProviderConnectionPoint providerConnectionPoint = this._manager.GetProviderConnectionPoints(webPart2)[text2];
						ConsumerConnectionPoint consumerConnectionPoint = this._manager.GetConsumerConnectionPoints(webPart)[text];
						this._manager.SPDisconnectWebParts(webPart2, providerConnectionPoint, webPart, consumerConnectionPoint);
					}
					this._sourceGroupCompatibility.RemoveConnections(this._targetGroupCompatibility);
					this._targetGroupCompatibility.RemoveConnections(this._sourceGroupCompatibility);
					Dictionary<GroupCompatibility, Dictionary<GroupCompatibility, object>> dictionary = this.CalculateAffectedGroupsAndResetCycleDetectionHash(webPart2, webPart);
					ConnectionCycleDetection connectionCycleDetection = new ConnectionCycleDetection(this._designer);
					connectionCycleDetection.RemoveCyclesInSpecificGroups(dictionary);
					this._malFormedConnection = false;
				}
			}
		}

		// Token: 0x0601CE48 RID: 118344 RVA: 0x009DEFF4 File Offset: 0x009DD1F4
		private Dictionary<GroupCompatibility, Dictionary<GroupCompatibility, object>> CalculateAffectedGroupsAndResetCycleDetectionHash(WebPart providerWebPart, WebPart consumerWebPart)
		{
			Dictionary<GroupCompatibility, Dictionary<GroupCompatibility, object>> dictionary = new Dictionary<GroupCompatibility, Dictionary<GroupCompatibility, object>>();
			WPCompatibility compatibilityForWp = this._designer.GetCompatibilityForWp(providerWebPart);
			foreach (object obj in compatibilityForWp.CompatibleGroupHash.Values)
			{
				GroupCompatibility groupCompatibility = (GroupCompatibility)obj;
				if (groupCompatibility.ConnectionType == ConnectionType.Consumer)
				{
					foreach (object obj2 in groupCompatibility.TargetGroupsHash.Values)
					{
						Hashtable hashtable = (Hashtable)obj2;
						foreach (object obj3 in hashtable.Values)
						{
							GroupCompatibility groupCompatibility2 = (GroupCompatibility)obj3;
							if (!groupCompatibility.ConnectedToList.Contains(groupCompatibility2))
							{
								GroupCompatibility groupCompatibility3 = groupCompatibility2;
								GroupCompatibility groupCompatibility4 = groupCompatibility;
								this.ResetCycleDetectionHashAndAddToDict(dictionary, groupCompatibility3, groupCompatibility4);
							}
						}
					}
				}
			}
			WPCompatibility compatibilityForWp2 = this._designer.GetCompatibilityForWp(consumerWebPart);
			foreach (object obj4 in compatibilityForWp2.CompatibleGroupHash.Values)
			{
				GroupCompatibility groupCompatibility5 = (GroupCompatibility)obj4;
				if (groupCompatibility5.ConnectionType == ConnectionType.Provider)
				{
					foreach (object obj5 in groupCompatibility5.TargetGroupsHash.Values)
					{
						Hashtable hashtable2 = (Hashtable)obj5;
						foreach (object obj6 in hashtable2.Values)
						{
							GroupCompatibility groupCompatibility6 = (GroupCompatibility)obj6;
							if (!groupCompatibility5.ConnectedToList.Contains(groupCompatibility6))
							{
								GroupCompatibility groupCompatibility7 = groupCompatibility5;
								GroupCompatibility groupCompatibility8 = groupCompatibility6;
								this.ResetCycleDetectionHashAndAddToDict(dictionary, groupCompatibility7, groupCompatibility8);
							}
						}
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0601CE49 RID: 118345 RVA: 0x009DF25C File Offset: 0x009DD45C
		private void ResetCycleDetectionHashAndAddToDict(Dictionary<GroupCompatibility, Dictionary<GroupCompatibility, object>> affectedGroupsDict, GroupCompatibility providerGroup, GroupCompatibility consumerGroup)
		{
			providerGroup.CycleCausingTargets.Remove(consumerGroup);
			consumerGroup.CycleCausingTargets.Remove(providerGroup);
			if (affectedGroupsDict.ContainsKey(providerGroup))
			{
				Dictionary<GroupCompatibility, object> dictionary = affectedGroupsDict[providerGroup];
				if (!dictionary.ContainsKey(consumerGroup))
				{
					dictionary.Add(consumerGroup, null);
					return;
				}
			}
			else
			{
				affectedGroupsDict.Add(providerGroup, new Dictionary<GroupCompatibility, object> { { consumerGroup, null } });
			}
		}

		// Token: 0x0601CE4A RID: 118346 RVA: 0x009DF2BC File Offset: 0x009DD4BC
		private void RemoveFromConnectionString(WebPart consumer, WebPart provider)
		{
			WebPart webPart = consumer as WebPart;
			WebPart webPart2 = provider as WebPart;
			string[] array = webPart.Connections.Split(new char[] { ';' });
			string text = string.Empty;
			foreach (string text2 in array)
			{
				string[] array3 = text2.Split(new char[] { ',' }, 10);
				if (!this.IsConnectionToBeRemoved(webPart, webPart2, array3))
				{
					if (text.Length == 0)
					{
						text = text2;
					}
					else
					{
						text = text + ";" + text2;
					}
				}
			}
			webPart.Connections = text;
		}

		// Token: 0x0601CE4B RID: 118347 RVA: 0x009DF360 File Offset: 0x009DD560
		private bool IsConnectionToBeRemoved(WebPart consumer, WebPart provider, string[] connectionParams)
		{
			Guid guid = Guid.Empty;
			Guid guid2 = Guid.Empty;
			bool flag = false;
			try
			{
				guid = new Guid(connectionParams[0]);
				guid2 = new Guid(connectionParams[1]);
			}
			catch (Exception)
			{
				flag = true;
			}
			if (this._manager.CustomizationMode && !flag)
			{
				return guid == consumer.ConnectionID && guid2 == provider.ConnectionID;
			}
			return this._manager.PersonalizationMode && (guid == consumer.ConnectionID || (SPWebPartManager.GetSPWebPartType(consumer) != WebPartType.OnlyForMe && connectionParams[0] == consumer.ID)) && (guid2 == provider.ConnectionID || (SPWebPartManager.GetSPWebPartType(provider) != WebPartType.OnlyForMe && connectionParams[1] == provider.ID));
		}

		// Token: 0x040180D8 RID: 98520
		private SPWebPartManager _manager;

		// Token: 0x040180D9 RID: 98521
		private WebPart _sourceWebPart;

		// Token: 0x040180DA RID: 98522
		private WebPart _targetWebPart;

		// Token: 0x040180DB RID: 98523
		private string _sourceGroupName;

		// Token: 0x040180DC RID: 98524
		private string _targetGroupName;

		// Token: 0x040180DD RID: 98525
		private GroupCompatibility _targetGroupCompatibility;

		// Token: 0x040180DE RID: 98526
		private GroupCompatibility _sourceGroupCompatibility;

		// Token: 0x040180DF RID: 98527
		private WPCompatibility _sCompatibility;

		// Token: 0x040180E0 RID: 98528
		private WPCompatibility _tCompatibility;

		// Token: 0x040180E1 RID: 98529
		private ConnectionDesigner _designer;

		// Token: 0x040180E2 RID: 98530
		private bool _malFormedConnection = true;

		// Token: 0x040180E3 RID: 98531
		private bool _sourceWPConnectionsModified;

		// Token: 0x040180E4 RID: 98532
		private bool _targetWPConnectionsModified;

		// Token: 0x040180E5 RID: 98533
		private bool _isSourceConsumer;
	}
}
