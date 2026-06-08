using System;
using System.Collections;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002D8A RID: 11658
	internal class Connection
	{
		// Token: 0x1700932E RID: 37678
		// (get) Token: 0x0601C45A RID: 115802 RVA: 0x009A0E6B File Offset: 0x0099F06B
		public string ReplaceProviderInterfaceGroupName
		{
			get
			{
				if (this.XformConnection != null && this.IsProviderXform)
				{
					return this.XformConnection.ProviderInterfaceGroupName;
				}
				return this._providerInterfaceGroupName;
			}
		}

		// Token: 0x1700932F RID: 37679
		// (get) Token: 0x0601C45B RID: 115803 RVA: 0x009A0E8F File Offset: 0x0099F08F
		public string ReplaceConsumerInterfaceGroupName
		{
			get
			{
				if (this.XformConnection != null && !this.IsProviderXform)
				{
					return this.XformConnection.ConsumerInterfaceGroupName;
				}
				return this._consumerInterfaceGroupName;
			}
		}

		// Token: 0x17009330 RID: 37680
		// (get) Token: 0x0601C45C RID: 115804 RVA: 0x009A0EB3 File Offset: 0x0099F0B3
		public string ProviderInterfaceGroupName
		{
			get
			{
				return this._providerInterfaceGroupName;
			}
		}

		// Token: 0x17009331 RID: 37681
		// (get) Token: 0x0601C45D RID: 115805 RVA: 0x009A0EBB File Offset: 0x0099F0BB
		public string ConsumerInterfaceGroupName
		{
			get
			{
				return this._consumerInterfaceGroupName;
			}
		}

		// Token: 0x17009332 RID: 37682
		// (get) Token: 0x0601C45E RID: 115806 RVA: 0x009A0EC3 File Offset: 0x0099F0C3
		public string CrossPageConnectionID
		{
			get
			{
				return this._crossPageConnectionID;
			}
		}

		// Token: 0x17009333 RID: 37683
		// (get) Token: 0x0601C45F RID: 115807 RVA: 0x009A0ECB File Offset: 0x0099F0CB
		public bool IsProviderSideConnection
		{
			get
			{
				return this._isProviderSideConnection;
			}
		}

		// Token: 0x17009334 RID: 37684
		// (get) Token: 0x0601C460 RID: 115808 RVA: 0x009A0ED3 File Offset: 0x0099F0D3
		public string CrossPageUrl
		{
			get
			{
				return this._crossPageUrl;
			}
		}

		// Token: 0x17009335 RID: 37685
		// (get) Token: 0x0601C461 RID: 115809 RVA: 0x009A0EDB File Offset: 0x0099F0DB
		public string CrossPageInitArgs
		{
			get
			{
				return this._crossPageInitArgs;
			}
		}

		// Token: 0x17009336 RID: 37686
		// (get) Token: 0x0601C462 RID: 115810 RVA: 0x009A0EE3 File Offset: 0x0099F0E3
		public bool IsCrossPageConnection
		{
			get
			{
				return this.IsProviderCrossPage || this.IsConsumerCrossPage;
			}
		}

		// Token: 0x17009337 RID: 37687
		// (get) Token: 0x0601C463 RID: 115811 RVA: 0x009A0EF5 File Offset: 0x0099F0F5
		// (set) Token: 0x0601C464 RID: 115812 RVA: 0x009A0EFD File Offset: 0x0099F0FD
		public ArrayList ConnectionChain
		{
			get
			{
				return this._connectionChain;
			}
			set
			{
				this._connectionChain = value;
				this._connectionChain.Add(this);
			}
		}

		// Token: 0x17009338 RID: 37688
		// (get) Token: 0x0601C465 RID: 115813 RVA: 0x009A0F13 File Offset: 0x0099F113
		// (set) Token: 0x0601C466 RID: 115814 RVA: 0x009A0F25 File Offset: 0x0099F125
		public bool IsConnected
		{
			get
			{
				return !this._connectionFailed && this._isConnected;
			}
			set
			{
				this._isConnected = value;
			}
		}

		// Token: 0x17009339 RID: 37689
		// (get) Token: 0x0601C467 RID: 115815 RVA: 0x009A0F2E File Offset: 0x0099F12E
		public IConnector Provider
		{
			get
			{
				return this._provider;
			}
		}

		// Token: 0x1700933A RID: 37690
		// (get) Token: 0x0601C468 RID: 115816 RVA: 0x009A0F36 File Offset: 0x0099F136
		public Control ReplaceProvider
		{
			get
			{
				if (this._provider is ConnectionAgent)
				{
					return null;
				}
				if (this.XformConnection != null && this.IsProviderXform)
				{
					return (Control)this.XformConnection.Provider;
				}
				return (Control)this._provider;
			}
		}

		// Token: 0x1700933B RID: 37691
		// (get) Token: 0x0601C469 RID: 115817 RVA: 0x009A0F73 File Offset: 0x0099F173
		public IConnector Consumer
		{
			get
			{
				return this._consumer;
			}
		}

		// Token: 0x1700933C RID: 37692
		// (get) Token: 0x0601C46A RID: 115818 RVA: 0x009A0F7B File Offset: 0x0099F17B
		public Control ReplaceConsumer
		{
			get
			{
				if (this._consumer is ConnectionAgent)
				{
					return null;
				}
				if (this.XformConnection != null && !this.IsProviderXform)
				{
					return (Control)this.XformConnection.Consumer;
				}
				return (Control)this._consumer;
			}
		}

		// Token: 0x1700933D RID: 37693
		// (get) Token: 0x0601C46B RID: 115819 RVA: 0x009A0FB8 File Offset: 0x0099F1B8
		public string ConsumerInterfaceName
		{
			get
			{
				return this._consumerInterfaceName;
			}
		}

		// Token: 0x1700933E RID: 37694
		// (get) Token: 0x0601C46C RID: 115820 RVA: 0x009A0FC0 File Offset: 0x0099F1C0
		public string ReplaceConsumerInterfaceName
		{
			get
			{
				if (this._consumer is ConnectionAgent)
				{
					return null;
				}
				if (this.XformConnection != null && !this.IsProviderXform)
				{
					return this.XformConnection.ConsumerInterfaceName;
				}
				return this._consumerInterfaceName;
			}
		}

		// Token: 0x1700933F RID: 37695
		// (get) Token: 0x0601C46D RID: 115821 RVA: 0x009A0FF3 File Offset: 0x0099F1F3
		public string ProviderInterfaceName
		{
			get
			{
				return this._providerInterfaceName;
			}
		}

		// Token: 0x17009340 RID: 37696
		// (get) Token: 0x0601C46E RID: 115822 RVA: 0x009A0FFB File Offset: 0x0099F1FB
		public string ReplaceProviderInterfaceName
		{
			get
			{
				if (this._provider is ConnectionAgent)
				{
					return null;
				}
				if (this.XformConnection != null && this.IsProviderXform)
				{
					return this.XformConnection.ProviderInterfaceName;
				}
				return this._providerInterfaceName;
			}
		}

		// Token: 0x17009341 RID: 37697
		// (get) Token: 0x0601C46F RID: 115823 RVA: 0x009A102E File Offset: 0x0099F22E
		public InterfaceProperties ProviderProps
		{
			get
			{
				return this._providerProps;
			}
		}

		// Token: 0x17009342 RID: 37698
		// (get) Token: 0x0601C470 RID: 115824 RVA: 0x009A1036 File Offset: 0x0099F236
		public InterfaceProperties ConsumerProps
		{
			get
			{
				return this._consumerProps;
			}
		}

		// Token: 0x17009343 RID: 37699
		// (get) Token: 0x0601C471 RID: 115825 RVA: 0x009A103E File Offset: 0x0099F23E
		public string ConsumerID
		{
			get
			{
				return this._consumerID;
			}
		}

		// Token: 0x17009344 RID: 37700
		// (get) Token: 0x0601C472 RID: 115826 RVA: 0x009A1046 File Offset: 0x0099F246
		public string ProviderID
		{
			get
			{
				return this._providerID;
			}
		}

		// Token: 0x17009345 RID: 37701
		// (get) Token: 0x0601C473 RID: 115827 RVA: 0x009A104E File Offset: 0x0099F24E
		public string XformInfo
		{
			get
			{
				return this._xformInfo;
			}
		}

		// Token: 0x17009346 RID: 37702
		// (get) Token: 0x0601C474 RID: 115828 RVA: 0x009A1056 File Offset: 0x0099F256
		// (set) Token: 0x0601C475 RID: 115829 RVA: 0x009A105E File Offset: 0x0099F25E
		public Connection XformConnection
		{
			get
			{
				return this._xformConnection;
			}
			set
			{
				this._xformConnection = value;
			}
		}

		// Token: 0x17009347 RID: 37703
		// (get) Token: 0x0601C476 RID: 115830 RVA: 0x009A1067 File Offset: 0x0099F267
		public bool IsProviderXform
		{
			get
			{
				return this._isProviderXform;
			}
		}

		// Token: 0x17009348 RID: 37704
		// (get) Token: 0x0601C477 RID: 115831 RVA: 0x009A106F File Offset: 0x0099F26F
		public ConnectionRunAt RunAtOptions
		{
			get
			{
				return this._runAtOptions;
			}
		}

		// Token: 0x17009349 RID: 37705
		// (get) Token: 0x0601C478 RID: 115832 RVA: 0x009A1078 File Offset: 0x0099F278
		public string ProviderTitle
		{
			get
			{
				string text = string.Empty;
				if (this._provider is WebPartConnector)
				{
					text = ((WebPartConnector)this._provider).WebPart.Title;
				}
				else if (this._xformConnection != null && this._xformConnection.Provider is WebPartConnector)
				{
					text = WebPart.GetEffectiveTitleUnencoded(((WebPartConnector)this._xformConnection.Provider).WebPart);
				}
				return text;
			}
		}

		// Token: 0x1700934A RID: 37706
		// (get) Token: 0x0601C479 RID: 115833 RVA: 0x009A10E8 File Offset: 0x0099F2E8
		public string ConsumerTitle
		{
			get
			{
				string text = string.Empty;
				if (this._consumer is WebPartConnector)
				{
					text = ((WebPartConnector)this._consumer).WebPart.Title;
				}
				else if (this._xformConnection != null && this._xformConnection.Consumer is WebPartConnector)
				{
					text = WebPart.GetEffectiveTitleUnencoded(((WebPartConnector)this._xformConnection.Consumer).WebPart);
				}
				return text;
			}
		}

		// Token: 0x1700934B RID: 37707
		// (get) Token: 0x0601C47A RID: 115834 RVA: 0x009A1156 File Offset: 0x0099F356
		internal bool IsConsumerCrossPage
		{
			get
			{
				return this.Consumer is ICrossPageConnector;
			}
		}

		// Token: 0x1700934C RID: 37708
		// (get) Token: 0x0601C47B RID: 115835 RVA: 0x009A1166 File Offset: 0x0099F366
		internal bool IsProviderCrossPage
		{
			get
			{
				return this.Provider is ICrossPageConnector;
			}
		}

		// Token: 0x1700934D RID: 37709
		// (get) Token: 0x0601C47C RID: 115836 RVA: 0x009A1176 File Offset: 0x0099F376
		internal bool IsConsumerCrossPageDesign
		{
			get
			{
				return this._isConsumerCrossPageDesign;
			}
		}

		// Token: 0x1700934E RID: 37710
		// (get) Token: 0x0601C47D RID: 115837 RVA: 0x009A117E File Offset: 0x0099F37E
		internal bool IsProviderCrossPageDesign
		{
			get
			{
				return this._isProviderCrossPageDesign;
			}
		}

		// Token: 0x1700934F RID: 37711
		// (get) Token: 0x0601C47E RID: 115838 RVA: 0x009A1186 File Offset: 0x0099F386
		// (set) Token: 0x0601C47F RID: 115839 RVA: 0x009A118E File Offset: 0x0099F38E
		public ConnectionRunAt DesignTimeWillRunAt
		{
			get
			{
				return this._designRunAt;
			}
			set
			{
				this._designRunAt = value;
			}
		}

		// Token: 0x17009350 RID: 37712
		// (get) Token: 0x0601C480 RID: 115840 RVA: 0x009A1197 File Offset: 0x0099F397
		// (set) Token: 0x0601C481 RID: 115841 RVA: 0x009A11AC File Offset: 0x0099F3AC
		public ConnectionRunAt WillRunAt
		{
			get
			{
				if (!this._connectionFailed)
				{
					return this._willRunAt;
				}
				return ConnectionRunAt.None;
			}
			set
			{
				if (value == ConnectionRunAt.ServerAndClient || this._connectionFailed)
				{
					ULS.ShipAssertTag(943273836U, ULSCat.msoulscat_WSS_WebParts, value != ConnectionRunAt.ServerAndClient || (this._connectionFailed && ConnectionRunAt.None == value), "trying to set a connection to runat invalid location", new object[0]);
					this._willRunAt = ConnectionRunAt.None;
					return;
				}
				this._willRunAt = value;
			}
		}

		// Token: 0x17009351 RID: 37713
		// (get) Token: 0x0601C482 RID: 115842 RVA: 0x009A1204 File Offset: 0x0099F404
		public bool ConnectionFailed
		{
			get
			{
				return this._connectionFailed;
			}
		}

		// Token: 0x17009352 RID: 37714
		// (get) Token: 0x0601C483 RID: 115843 RVA: 0x009A120C File Offset: 0x0099F40C
		public WebPart StorageWebPart
		{
			get
			{
				return this._storageWebPart;
			}
		}

		// Token: 0x17009353 RID: 37715
		// (get) Token: 0x0601C484 RID: 115844 RVA: 0x009A1214 File Offset: 0x0099F414
		public SPWebPartConnectionCollection SPWebPartConnections
		{
			get
			{
				if (this._spConnections == null)
				{
					this._spConnections = new SPWebPartConnectionCollection(this._manager);
				}
				return this._spConnections;
			}
		}

		// Token: 0x17009354 RID: 37716
		// (get) Token: 0x0601C486 RID: 115846 RVA: 0x009A123E File Offset: 0x0099F43E
		// (set) Token: 0x0601C485 RID: 115845 RVA: 0x009A1235 File Offset: 0x0099F435
		public ConnectionAgent ConnectionAgent
		{
			get
			{
				return this._connectionAgent;
			}
			set
			{
				this._connectionAgent = value;
			}
		}

		// Token: 0x17009355 RID: 37717
		// (get) Token: 0x0601C488 RID: 115848 RVA: 0x009A124F File Offset: 0x0099F44F
		// (set) Token: 0x0601C487 RID: 115847 RVA: 0x009A1246 File Offset: 0x0099F446
		public bool IsConnectionAgentProvider
		{
			get
			{
				return this._isConnectionAgentProvider;
			}
			set
			{
				this._isConnectionAgentProvider = value;
			}
		}

		// Token: 0x0601C489 RID: 115849 RVA: 0x009A1258 File Offset: 0x0099F458
		public Connection(SPWebPartManager manager)
		{
			this._manager = manager;
		}

		// Token: 0x0601C48A RID: 115850 RVA: 0x009A12E0 File Offset: 0x0099F4E0
		public Connection(string connectionString, SPWebPartManager manager, bool inFrontPage, ConnectionRuntime connectionRuntime, WebPart crossPageWebPart, WebPart storageWebPart, bool inWebServiceCrossPage)
		{
			this._inFrontPage = inFrontPage;
			this._manager = manager;
			this._connectionRuntime = connectionRuntime;
			this._storageWebPart = storageWebPart;
			string[] array = null;
			if (connectionString == null || connectionString.Length <= 0)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInvalidConnectionError", new object[] { WebPart.GetEffectiveTitleUnencoded(storageWebPart) }));
			}
			array = connectionString.Split(new char[] { ',' }, 10);
			if (array.Length >= 5 && array.Length <= 10)
			{
				this._consumerID = array[0];
				this._providerID = array[1];
				ArrayList arrayList = null;
				if (inFrontPage && this._connectionRuntime != null)
				{
					arrayList = this._connectionRuntime.ConnectionWebParts;
				}
				else if (this._manager != null)
				{
					arrayList = this._manager.ConnectionWebParts;
				}
				Control control = ConnectionRuntime.FindWebPartByConnectionID(arrayList, array[0]);
				Control control2 = ConnectionRuntime.FindWebPartByConnectionID(arrayList, array[1]);
				WebPart webPart = control as WebPart;
				WebPart webPart2 = control2 as WebPart;
				if (webPart2 != null && webPart != null && (webPart2 is XsltListViewWebPart || webPart is XsltListViewWebPart))
				{
					string text = array[6];
					string[] array2 = ((text == null) ? null : text.Split(new char[] { '=' }));
					if (array2 != null && array2.Length == 2)
					{
						SPRowToParametersTransformer sprowToParametersTransformer = new SPRowToParametersTransformer();
						sprowToParametersTransformer.ProviderFieldNames = new string[] { array2[1] };
						sprowToParametersTransformer.ConsumerFieldNames = new string[] { array2[0] };
						try
						{
							manager.SPDynamicConnections.IsReadOnly = false;
							manager.SPStaticConnections.IsReadOnly = false;
							ProviderConnectionPoint providerConnectionPoint = null;
							if (webPart2 is XsltListViewWebPart)
							{
								providerConnectionPoint = SPRelatedWebPartAdder.GetProviderPartConnectionPoint(manager, webPart2);
							}
							else
							{
								foreach (object obj in manager.GetProviderConnectionPoints(webPart2))
								{
									ProviderConnectionPoint providerConnectionPoint2 = (ProviderConnectionPoint)obj;
									if (providerConnectionPoint2.InterfaceType == typeof(IWebPartRow))
									{
										providerConnectionPoint = providerConnectionPoint2;
									}
								}
							}
							ConsumerConnectionPoint consumerConnectionPoint = null;
							if (webPart is XsltListViewWebPart)
							{
								consumerConnectionPoint = SPRelatedWebPartAdder.GetRelatedPartConsumerConnectionPoint(manager, webPart);
							}
							else
							{
								foreach (object obj2 in manager.GetConsumerConnectionPoints(webPart))
								{
									ConsumerConnectionPoint consumerConnectionPoint2 = (ConsumerConnectionPoint)obj2;
									if (consumerConnectionPoint2.InterfaceType == typeof(IWebPartParameters))
									{
										consumerConnectionPoint = consumerConnectionPoint2;
										break;
									}
								}
							}
							manager.SPConnectWebParts(webPart2, providerConnectionPoint, webPart, consumerConnectionPoint, sprowToParametersTransformer, false);
							WebPart webPart3 = webPart as WebPart;
							if (webPart3 != null)
							{
								webPart3.Connections = string.Empty;
								webPart3.ConnectionID = Guid.Empty;
								manager.SaveChanges(webPart3.StorageKey);
							}
							WebPart webPart4 = webPart2 as WebPart;
							if (webPart4 != null)
							{
								webPart4.Connections = string.Empty;
								webPart4.ConnectionID = Guid.Empty;
								manager.SaveChanges(webPart4.StorageKey);
							}
							XsltListViewWebPart xsltListViewWebPart = webPart4 as XsltListViewWebPart;
							if (xsltListViewWebPart != null)
							{
								xsltListViewWebPart.EnsureNecessaryFields();
								xsltListViewWebPart.InvalidateView();
							}
							this._connectionFailed = true;
						}
						catch
						{
							ULS.SendTraceTag(964114736U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", new object[] { "Error while converting v2 to v3 connection from web part for connection " + connectionString });
						}
						finally
						{
							manager.SPDynamicConnections.IsReadOnly = true;
							manager.SPStaticConnections.IsReadOnly = true;
						}
						return;
					}
				}
				else
				{
					if (control2 is XsltListViewWebPart || control is XsltListViewWebPart)
					{
						WebPart webPart5 = ((control2 != null) ? control2 : control) as WebPart;
						webPart5.Connections = string.Empty;
						webPart5.ConnectionID = Guid.Empty;
						manager.SaveChanges(webPart5.StorageKey);
						this._connectionFailed = true;
						return;
					}
					this._consumer = this.ConnectorFromWebPart(control);
					this._provider = this.ConnectorFromWebPart(control2);
				}
				if (this._consumer == null && this._manager != null && this._manager.PersonalizationMode)
				{
					array[0] = Connection.Decode(array[0], ConnectionEncoding.ConnectionEncode);
					this._consumer = this.ConnectorFromWebPart(ConnectionRuntime.FindWebPartByID(arrayList, array[0]));
				}
				if (this._provider == null && this._manager != null && this._manager.PersonalizationMode)
				{
					array[1] = Connection.Decode(array[1], ConnectionEncoding.ConnectionEncode);
					this._provider = this.ConnectorFromWebPart(ConnectionRuntime.FindWebPartByID(arrayList, array[1]));
				}
				if (this._provider != null && this._provider is WebPartConnector)
				{
					this._isProviderSideConnection = ((WebPartConnector)this._provider).WebPart == storageWebPart;
				}
				if (array.Length > 7)
				{
					this._crossPageConnectionID = array[7];
					if (inWebServiceCrossPage && crossPageWebPart != null)
					{
						if (this._provider == ((WebPart)crossPageWebPart).Connector)
						{
							this._consumer = null;
						}
						else if (this._consumer == ((WebPart)crossPageWebPart).Connector)
						{
							this._provider = null;
						}
					}
					if (this._consumer == null && this._provider != null)
					{
						this._isConsumerCrossPageDesign = true;
						this.CreateCrossPageSource(array);
					}
					else
					{
						if (this._provider != null || this._consumer == null)
						{
							throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
						}
						this._isProviderCrossPageDesign = true;
						this.CreateCrossPageTarget(array);
					}
				}
				else
				{
					this._consumerInterfaceName = array[2];
					this._providerInterfaceName = array[3];
					this._consumerInterfaceGroupName = array[4];
					this._providerInterfaceGroupName = array[5];
				}
				if (this._provider != null && this._consumer != null)
				{
					try
					{
						this._consumerProps = this._consumer.GetInterfacePropertiesByName(this._consumerInterfaceName);
					}
					catch (ConnectionFailedException ex)
					{
						this._connectionFailed = true;
						ULS.SendTraceTag(1681028919U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "%s", new object[] { "CONNECTIONS: Cannot find Consumer Interface in Consumer Web Part. Exception Message=" + ex.Message });
						return;
					}
					try
					{
						this._providerProps = this._provider.GetInterfacePropertiesByName(this._providerInterfaceName);
						goto IL_0676;
					}
					catch (ConnectionFailedException ex2)
					{
						this._connectionFailed = true;
						ULS.SendTraceTag(1681028920U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "%s", new object[] { "CONNECTIONS: Cannot find provider interface in Provider Web Part. Exception Message=" + ex2.Message });
						return;
					}
					goto IL_066E;
					IL_0676:
					if (this._consumerProps == null)
					{
						throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInterfaceNotFoundError", new object[] { this.ConsumerTitle, this._consumerInterfaceName }));
					}
					if (this._providerProps == null)
					{
						throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInterfaceNotFoundError", new object[] { this.ProviderTitle, this._providerInterfaceName }));
					}
					if ((this.IsConsumerCrossPage && !this._providerProps.AllowCrossPageConnection) || (this.IsProviderCrossPage && !this._consumerProps.AllowCrossPageConnection))
					{
						throw new IgnoreCrossPageConnectionException();
					}
					if (array.Length > 6)
					{
						this._xformInfo = array[6];
						goto IL_0721;
					}
					goto IL_0721;
				}
				IL_066E:
				this._connectionFailed = true;
				return;
			}
			IL_0721:
			if (this._consumer == null || this._provider == null || string.IsNullOrEmpty(this._consumerInterfaceName) || string.IsNullOrEmpty(this._providerInterfaceName) || string.IsNullOrEmpty(this._consumerInterfaceGroupName) || string.IsNullOrEmpty(this._providerInterfaceGroupName))
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInvalidConnectionError", new object[] { WebPart.GetEffectiveTitleUnencoded(storageWebPart) }));
			}
			if (this._consumer is WebPartConnector)
			{
				this.ValidateInterfaceInGroup(((WebPartConnector)this._consumer).WebPart, this._consumerProps, this._consumerInterfaceGroupName);
			}
			if (this._provider is WebPartConnector)
			{
				this.ValidateInterfaceInGroup(((WebPartConnector)this._provider).WebPart, this._providerProps, this._providerInterfaceGroupName);
			}
		}

		// Token: 0x0601C48B RID: 115851 RVA: 0x009A1B6C File Offset: 0x0099FD6C
		public Connection(string connectionString, SPWebPartManager manager, WebPart storageWebPart)
		{
			this._manager = manager;
			this._storageWebPart = storageWebPart;
			if (connectionString == null || connectionString.Length <= 0)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInvalidConnectionError", new object[] { WebPart.GetEffectiveTitleUnencoded(storageWebPart) }));
			}
			string[] array = connectionString.Split(new char[] { ',' }, 10);
			if (array.Length < 5 || array.Length > 10)
			{
				throw new ConnectionFailedException();
			}
			this._consumerID = array[0];
			this._providerID = array[1];
			ArrayList connectionWebParts = this._manager.ConnectionWebParts;
			this._consumer = this.ConnectorFromWebPart(ConnectionRuntime.FindWebPartByConnectionID(connectionWebParts, array[0]));
			this._provider = this.ConnectorFromWebPart(ConnectionRuntime.FindWebPartByConnectionID(connectionWebParts, array[1]));
			if ((this._consumer == null || this._provider == null) && this._manager != null && this._manager.PersonalizationMode)
			{
				if (this._consumer == null)
				{
					array[0] = Connection.Decode(array[0], ConnectionEncoding.ConnectionEncode);
					this._consumer = this.ConnectorFromWebPart(ConnectionRuntime.FindWebPartByID(connectionWebParts, array[0]));
				}
				if (this._provider == null)
				{
					array[1] = Connection.Decode(array[1], ConnectionEncoding.ConnectionEncode);
					this._provider = this.ConnectorFromWebPart(ConnectionRuntime.FindWebPartByID(connectionWebParts, array[1]));
				}
			}
			if (array.Length > 7)
			{
				string text = array[7];
				if (this._consumer == null && this._provider != null)
				{
					this._isConsumerCrossPageDesign = true;
				}
				else
				{
					if (this._provider != null || this._consumer == null)
					{
						throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
					}
					this._isProviderCrossPageDesign = true;
				}
			}
			if (this._consumer == null && this._provider == null)
			{
				throw new ConnectionFailedException();
			}
		}

		// Token: 0x0601C48C RID: 115852 RVA: 0x009A1D7C File Offset: 0x0099FF7C
		public Connection(ConnectionRuntime connectionRuntime, IConnector consumer, IConnector provider, string consumerInterfaceName, string providerInterfaceName, string consumerInterfaceGroupName, string providerInterfaceGroupName, string xformInfo, string crossPageConnectionID, string crossPageUrl, string crossPageInitArgs, Connection xformConnection, bool providerXform, bool isProviderSideConnection, SPWebPartManager manager, WebPart storageWebPart)
			: this(manager)
		{
			if (connectionRuntime == null || consumer == null || provider == null || string.IsNullOrEmpty(consumerInterfaceName) || string.IsNullOrEmpty(providerInterfaceName) || string.IsNullOrEmpty(consumerInterfaceGroupName) || string.IsNullOrEmpty(providerInterfaceGroupName))
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInvalidConnectionError", new object[] { WebPart.GetEffectiveTitleUnencoded(storageWebPart) }));
			}
			this._connectionRuntime = connectionRuntime;
			this._consumer = consumer;
			this._provider = provider;
			this._consumerInterfaceName = consumerInterfaceName;
			this._providerInterfaceName = providerInterfaceName;
			this._consumerInterfaceGroupName = consumerInterfaceGroupName;
			this._providerInterfaceGroupName = providerInterfaceGroupName;
			this._xformInfo = xformInfo;
			this._crossPageConnectionID = crossPageConnectionID;
			this._crossPageUrl = crossPageUrl;
			this._crossPageInitArgs = crossPageInitArgs;
			this._xformConnection = xformConnection;
			this._isProviderXform = providerXform;
			this._isProviderSideConnection = isProviderSideConnection;
			this._consumerProps = consumer.GetInterfacePropertiesByName(consumerInterfaceName);
			this._providerProps = provider.GetInterfacePropertiesByName(providerInterfaceName);
			this._storageWebPart = storageWebPart;
			if (this._consumerProps == null || this._providerProps == null)
			{
				string text;
				string text2;
				if (this._consumerProps == null)
				{
					text = this._consumerInterfaceName;
					text2 = this.ConsumerTitle;
				}
				else
				{
					text = this._providerInterfaceName;
					text2 = this.ProviderTitle;
				}
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInterfaceNotFoundError", new object[] { text2, text }));
			}
		}

		// Token: 0x0601C48D RID: 115853 RVA: 0x009A1EDC File Offset: 0x009A00DC
		internal IConnector ConnectorFromWebPart(Control webPart)
		{
			if (webPart == null)
			{
				return null;
			}
			if (webPart is WebPart)
			{
				return ((WebPart)webPart).Connector;
			}
			if (webPart is ConnectionAgent)
			{
				return (IConnector)webPart;
			}
			return null;
		}

		// Token: 0x0601C48E RID: 115854 RVA: 0x009A1F08 File Offset: 0x009A0108
		internal void ValidateCrossPageConnectionID(bool isProviderPart)
		{
			try
			{
				new Guid(this._crossPageConnectionID);
			}
			catch (Exception)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInvalidCrossPageConnectionID", new object[] { isProviderPart ? this.ProviderTitle : this.ConsumerTitle }));
			}
		}

		// Token: 0x0601C48F RID: 115855 RVA: 0x009A1F60 File Offset: 0x009A0160
		internal void ValidateInterfaceInGroup(WebPart wp, InterfaceProperties interfaceProps, string interfaceGroupName)
		{
			if (interfaceProps.InterfaceName != interfaceGroupName)
			{
				this._connectionFailed = true;
			}
		}

		// Token: 0x0601C490 RID: 115856 RVA: 0x009A1F78 File Offset: 0x009A0178
		internal static string Encode(string connectionParam, ConnectionEncoding encoding)
		{
			string text = null;
			if (connectionParam != null)
			{
				text = connectionParam;
				switch (encoding)
				{
				case ConnectionEncoding.HtmlEncode:
					text = SPHttpUtility.HtmlEncode(text);
					break;
				case ConnectionEncoding.ConnectionEncode:
					if (text != null)
					{
						text = text.Replace("%", Uri.HexEscape('%'));
						text = text.Replace(",", Uri.HexEscape(','));
						text = text.Replace(";", Uri.HexEscape(';'));
					}
					break;
				case ConnectionEncoding.XFormEncode:
					text = SPHttpUtility.UrlKeyValueEncode(text);
					break;
				}
			}
			return text;
		}

		// Token: 0x0601C491 RID: 115857 RVA: 0x009A1FF4 File Offset: 0x009A01F4
		internal static string Decode(string connectionParam, ConnectionEncoding decoding)
		{
			string text = null;
			if (connectionParam != null)
			{
				text = connectionParam;
				switch (decoding)
				{
				case ConnectionEncoding.HtmlEncode:
					text = SPHttpUtility.HtmlDecode(text);
					break;
				case ConnectionEncoding.ConnectionEncode:
					if (text != null)
					{
						text = text.Replace(Uri.HexEscape(';'), ";");
						text = text.Replace(Uri.HexEscape(','), ",");
						text = text.Replace(Uri.HexEscape('%'), "%");
					}
					break;
				case ConnectionEncoding.XFormEncode:
					text = text.Replace("+", Uri.HexEscape('+'));
					text = HttpUtility.UrlDecode(text);
					break;
				}
			}
			return text;
		}

		// Token: 0x0601C492 RID: 115858 RVA: 0x009A2080 File Offset: 0x009A0280
		private void CreateCrossPageSource(string[] connectionParams)
		{
			int num = 0;
			if (this._connectionRuntime != null)
			{
				num = this._connectionRuntime.CrossPageQualifier;
			}
			if (connectionParams.Length <= 9)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
			}
			this.ValidateCrossPageConnectionID(true);
			if (((WebPartConnector)this._provider).WebPart == null || SPWebPartManager.GetSPWebPartType(((WebPartConnector)this._provider).WebPart) == WebPartType.OnlyForMe)
			{
				throw new IgnoreCrossPageConnectionException();
			}
			this._crossPageInitArgs = connectionParams[9];
			this._crossPageUrl = connectionParams[8];
			if (this._manager != null)
			{
				SPWeb web = this._manager.Web;
				SPSite site = web.Site;
				Uri uri = new Uri(SPAlternateUrl.ContextUri, this._crossPageUrl);
				if (!SPUtility.RedirectValidate(uri.OriginalString, HttpContext.Current))
				{
					throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageSameSite"));
				}
			}
			this._consumer = new CrossPageSource(this._crossPageInitArgs, this._crossPageUrl, this._crossPageConnectionID, connectionParams[0], connectionParams[2], num, this._manager);
			this._consumerInterfaceName = ((ICrossPageConnector)this._consumer).InterfaceName;
			this._providerInterfaceName = connectionParams[3];
			this._consumerInterfaceGroupName = connectionParams[4];
			this._providerInterfaceGroupName = connectionParams[5];
		}

		// Token: 0x0601C493 RID: 115859 RVA: 0x009A21B0 File Offset: 0x009A03B0
		private void CreateCrossPageTarget(string[] connectionParams)
		{
			int num = 0;
			if (this._connectionRuntime != null)
			{
				num = this._connectionRuntime.CrossPageQualifier;
			}
			string text = string.Empty;
			InterfaceProperties interfaceProperties = null;
			this._crossPageConnectionID = connectionParams[7];
			this._consumerInterfaceName = connectionParams[2];
			this._consumerInterfaceGroupName = connectionParams[4];
			this.ValidateCrossPageConnectionID(false);
			if (!this._inFrontPage)
			{
				if (((WebPartConnector)this._consumer).WebPart == null || SPWebPartManager.GetSPWebPartType(((WebPartConnector)this._consumer).WebPart) == WebPartType.OnlyForMe)
				{
					throw new IgnoreCrossPageConnectionException();
				}
				string crossPageQueryString = this._manager.CrossPageQueryString;
				string[] array = null;
				if (crossPageQueryString == null || !(crossPageQueryString != string.Empty))
				{
					throw new IgnoreCrossPageConnectionException();
				}
				array = crossPageQueryString.Split(new char[] { ':' }, 3);
				if (array.Length != 3)
				{
					throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
				}
				if (!(array[0] == this._crossPageConnectionID))
				{
					throw new IgnoreCrossPageConnectionException();
				}
				try
				{
					interfaceProperties = this._consumer.GetInterfacePropertiesByName(this._consumerInterfaceName);
				}
				catch (ConnectionFailedException ex)
				{
					ULS.SendTraceTag(1681028921U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "%s", new object[] { "CONNECTIONS: Cannot find Consumer Interface in Consumer Web Part. Exception Message=" + ex.Message });
					throw new IgnoreCrossPageConnectionException();
				}
				if (interfaceProperties != null)
				{
					if (interfaceProperties.BaseType == typeof(IV2Filter))
					{
						text = "IFilterProvider";
					}
					else
					{
						if (!(interfaceProperties.BaseType == typeof(IV2ParametersIn)))
						{
							throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
						}
						text = "IParametersInProvider";
					}
					this._provider = new CrossPageTarget(array[1], array[2], this._crossPageConnectionID, text, connectionParams[1], connectionParams[3], num, this._manager);
					this._providerInterfaceName = ((ICrossPageConnector)this._provider).InterfaceName;
					this._providerInterfaceGroupName = connectionParams[5];
					if (connectionParams.Length > 8)
					{
						this._crossPageUrl = connectionParams[8];
					}
				}
				if (this._provider == null)
				{
					throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
				}
			}
			else
			{
				interfaceProperties = this._consumer.GetInterfacePropertiesByName(this._consumerInterfaceName);
				if (interfaceProperties != null)
				{
					if (interfaceProperties.BaseType == typeof(IV2Filter))
					{
						text = "IFilterProvider";
					}
					else
					{
						if (!(interfaceProperties.BaseType == typeof(IV2ParametersIn)))
						{
							throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
						}
						text = "IParametersInProvider";
					}
					this._provider = new CrossPageTarget(this._crossPageConnectionID, text, connectionParams[1], connectionParams[3]);
					this._providerInterfaceName = ((ICrossPageConnector)this._provider).InterfaceName;
					this._providerInterfaceGroupName = connectionParams[5];
				}
			}
		}

		// Token: 0x0601C494 RID: 115860 RVA: 0x009A2474 File Offset: 0x009A0674
		public void DisableConnection(string errorString, bool disableConsumerOnly)
		{
			this._manager.ConnectionError = errorString;
			if (this.WillRunAt == ConnectionRunAt.Server && this.IsConnected)
			{
				ConnectionRuntime.DisconnectEvents(this);
			}
			if (!disableConsumerOnly && this._provider is WebPartConnector)
			{
				((WebPartConnector)this._provider).WebPart.ConnectionFailed = true;
				this._manager.SetConnectErrorMessageInternal(((WebPartConnector)this._provider).WebPart, errorString);
			}
			if (this._consumer is WebPartConnector)
			{
				((WebPartConnector)this._consumer).WebPart.ConnectionFailed = true;
				this._manager.SetConnectErrorMessageInternal(((WebPartConnector)this._consumer).WebPart, errorString);
			}
			this._connectionFailed = true;
			this.WillRunAt = ConnectionRunAt.None;
		}

		// Token: 0x0601C495 RID: 115861 RVA: 0x009A2534 File Offset: 0x009A0734
		internal static string CreateConnectionString(string consumerID, string providerID, string cInterfaceName, string pInterfaceName, string cGroupName, string pGroupName, string xForm, string crossPageConnectionID, string crossPageUrl, string crossPageInitArgs)
		{
			if (crossPageConnectionID != null && crossPageConnectionID.Length != 0 && crossPageUrl != null && crossPageUrl.Length != 0 && crossPageInitArgs != null && crossPageInitArgs.Length != 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4},{5},{6},{7},{8},{9}", new object[] { consumerID, providerID, cInterfaceName, pInterfaceName, cGroupName, pGroupName, xForm, crossPageConnectionID, crossPageUrl, crossPageInitArgs });
			}
			if (xForm != null && xForm.Length != 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4},{5},{6}", new object[] { consumerID, providerID, cInterfaceName, pInterfaceName, cGroupName, pGroupName, xForm });
			}
			return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4},{5}", new object[] { consumerID, providerID, cInterfaceName, pInterfaceName, cGroupName, pGroupName });
		}

		// Token: 0x0401788B RID: 96395
		private SPWebPartManager _manager;

		// Token: 0x0401788C RID: 96396
		private IConnector _provider;

		// Token: 0x0401788D RID: 96397
		private IConnector _consumer;

		// Token: 0x0401788E RID: 96398
		private string _providerInterfaceName = string.Empty;

		// Token: 0x0401788F RID: 96399
		private string _consumerInterfaceName = string.Empty;

		// Token: 0x04017890 RID: 96400
		private string _xformInfo = string.Empty;

		// Token: 0x04017891 RID: 96401
		private bool _isProviderXform;

		// Token: 0x04017892 RID: 96402
		private Connection _xformConnection;

		// Token: 0x04017893 RID: 96403
		private ConnectionRunAt _willRunAt;

		// Token: 0x04017894 RID: 96404
		private ConnectionRunAt _runAtOptions;

		// Token: 0x04017895 RID: 96405
		private ConnectionRunAt _designRunAt;

		// Token: 0x04017896 RID: 96406
		private InterfaceProperties _providerProps;

		// Token: 0x04017897 RID: 96407
		private InterfaceProperties _consumerProps;

		// Token: 0x04017898 RID: 96408
		private bool _isConnected;

		// Token: 0x04017899 RID: 96409
		private ArrayList _connectionChain;

		// Token: 0x0401789A RID: 96410
		private bool _connectionFailed;

		// Token: 0x0401789B RID: 96411
		private string _crossPageConnectionID = string.Empty;

		// Token: 0x0401789C RID: 96412
		private string _crossPageUrl = string.Empty;

		// Token: 0x0401789D RID: 96413
		private string _crossPageInitArgs = string.Empty;

		// Token: 0x0401789E RID: 96414
		private string _providerInterfaceGroupName = string.Empty;

		// Token: 0x0401789F RID: 96415
		private string _consumerID = string.Empty;

		// Token: 0x040178A0 RID: 96416
		private string _providerID = string.Empty;

		// Token: 0x040178A1 RID: 96417
		private string _consumerInterfaceGroupName = string.Empty;

		// Token: 0x040178A2 RID: 96418
		private bool _inFrontPage;

		// Token: 0x040178A3 RID: 96419
		private bool _isProviderSideConnection;

		// Token: 0x040178A4 RID: 96420
		private ConnectionRuntime _connectionRuntime;

		// Token: 0x040178A5 RID: 96421
		private bool _isProviderCrossPageDesign;

		// Token: 0x040178A6 RID: 96422
		private bool _isConsumerCrossPageDesign;

		// Token: 0x040178A7 RID: 96423
		private WebPart _storageWebPart;

		// Token: 0x040178A8 RID: 96424
		private SPWebPartConnectionCollection _spConnections;

		// Token: 0x040178A9 RID: 96425
		private ConnectionAgent _connectionAgent;

		// Token: 0x040178AA RID: 96426
		private bool _isConnectionAgentProvider;
	}
}
