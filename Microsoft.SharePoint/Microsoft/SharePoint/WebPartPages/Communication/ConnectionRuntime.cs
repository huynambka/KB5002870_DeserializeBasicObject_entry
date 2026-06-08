using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002D9E RID: 11678
	internal class ConnectionRuntime
	{
		// Token: 0x1700936D RID: 37741
		// (get) Token: 0x0601C4F6 RID: 115958 RVA: 0x009A4A9A File Offset: 0x009A2C9A
		public ArrayList V2Connections
		{
			get
			{
				return this._v2Connections;
			}
		}

		// Token: 0x14000090 RID: 144
		// (add) Token: 0x0601C4F7 RID: 115959 RVA: 0x009A4AA4 File Offset: 0x009A2CA4
		// (remove) Token: 0x0601C4F8 RID: 115960 RVA: 0x009A4ADC File Offset: 0x009A2CDC
		private event PartCommunicationPhase PartCommunicationInit;

		// Token: 0x14000091 RID: 145
		// (add) Token: 0x0601C4F9 RID: 115961 RVA: 0x009A4B14 File Offset: 0x009A2D14
		// (remove) Token: 0x0601C4FA RID: 115962 RVA: 0x009A4B4C File Offset: 0x009A2D4C
		private event PartCommunicationPhase PartCommunicationMain;

		// Token: 0x1700936E RID: 37742
		// (get) Token: 0x0601C4FB RID: 115963 RVA: 0x009A4B81 File Offset: 0x009A2D81
		public int MaxChainLength
		{
			get
			{
				return this._maxChainLength;
			}
		}

		// Token: 0x1700936F RID: 37743
		// (get) Token: 0x0601C4FC RID: 115964 RVA: 0x009A4B8C File Offset: 0x009A2D8C
		internal int CrossPageQualifier
		{
			get
			{
				return this._crossPageQualifier++;
			}
		}

		// Token: 0x17009370 RID: 37744
		// (get) Token: 0x0601C4FD RID: 115965 RVA: 0x009A4BAA File Offset: 0x009A2DAA
		internal ArrayList ConnectionWebParts
		{
			get
			{
				return this._connectionWebParts;
			}
		}

		// Token: 0x0601C4FE RID: 115966 RVA: 0x009A4BB4 File Offset: 0x009A2DB4
		public ConnectionRuntime(SPWebPartManager manager)
		{
			ULS.ShipAssertTag(943274091U, ULSCat.msoulscat_WSS_WebParts, manager != null, "Connections object initialized with a null manager... why?", new object[0]);
			this._manager = manager;
			this._connectionWebParts = new ArrayList(this._manager.ConnectionWebParts);
		}

		// Token: 0x0601C4FF RID: 115967 RVA: 0x009A4C0C File Offset: 0x009A2E0C
		public ConnectionRuntime(SPWebPartManager targetManager, ArrayList targetWebParts, bool inFrontPage, bool inWebServiceCrossPage)
		{
			ULS.ShipAssertTag(943274093U, ULSCat.msoulscat_WSS_WebParts, targetWebParts != null, "Connections object initialized with a null web parts array... why?", new object[0]);
			this._manager = targetManager;
			this._connectionWebParts = targetWebParts;
			this._inFrontPage = inFrontPage;
			this._inWebServiceCrossPage = inWebServiceCrossPage;
		}

		// Token: 0x0601C500 RID: 115968 RVA: 0x009A4C64 File Offset: 0x009A2E64
		public void LoadConnections()
		{
			this._connectedParts = new ArrayList();
			this._v2Connections = new ArrayList();
			this._spConnections = new ArrayList();
			this._connectionChains = new ArrayList();
			this.ReadConnections();
			this._disableAllParts = false;
			this.DetermineConnectionRunAt();
			this._loadConnectionsCalled = true;
		}

		// Token: 0x0601C501 RID: 115969 RVA: 0x009A4CB8 File Offset: 0x009A2EB8
		public void StartPartCommunication(bool connectionsLoaded)
		{
			ULS.ShipAssertTag(943274094U, ULSCat.msoulscat_WSS_WebParts, this._manager != null, "Connections object initialized with a null manager... why?", new object[0]);
			if (!connectionsLoaded || ConnectionDesigner.IsConnectionsButtonClicked(this._manager.Page))
			{
				this.LoadConnections();
			}
			this.ConnectAllInterfaces();
		}

		// Token: 0x0601C502 RID: 115970 RVA: 0x009A4D0C File Offset: 0x009A2F0C
		public void FirePartCommunicationInit()
		{
			if (this.PartCommunicationInit != null)
			{
				this.PartCommunicationInit();
			}
		}

		// Token: 0x0601C503 RID: 115971 RVA: 0x009A4D21 File Offset: 0x009A2F21
		public void FirePartCommunicationMain()
		{
			if (this.PartCommunicationMain != null)
			{
				this.PartCommunicationMain();
			}
		}

		// Token: 0x0601C504 RID: 115972 RVA: 0x009A4D38 File Offset: 0x009A2F38
		public void EndPartCommunication()
		{
			foreach (object obj in this._v2Connections)
			{
				Connection connection = (Connection)obj;
				ConnectionRuntime.DisconnectEvents(connection);
			}
		}

		// Token: 0x0601C505 RID: 115973 RVA: 0x009A4D90 File Offset: 0x009A2F90
		internal static ITransformer GetV2NeededTransformer(Connection conn)
		{
			string interfaceTypeName = conn.ConsumerProps.InterfaceTypeName;
			string interfaceTypeName2 = conn.ProviderProps.InterfaceTypeName;
			Type baseType = conn.ConsumerProps.BaseType;
			Type baseType2 = conn.ProviderProps.BaseType;
			string xformInfo = conn.XformInfo;
			ITransformer transformer = null;
			bool flag = false;
			if (!ConnectionRuntime.IsV2SupportedInterface(baseType))
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationUnsupportedInterface", new object[] { conn.ConsumerTitle, interfaceTypeName }));
			}
			if (!ConnectionRuntime.IsV2SupportedInterface(baseType2))
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationUnsupportedInterface", new object[] { conn.ProviderTitle, interfaceTypeName2 }));
			}
			if (!string.IsNullOrEmpty(xformInfo) || !ConnectionRuntime.IsMatchingInterfaces(baseType, baseType2))
			{
				if (baseType2 == typeof(IV2Row) && !string.IsNullOrEmpty(xformInfo))
				{
					if (baseType == typeof(IV2Cell))
					{
						transformer = new RowCellTransform(xformInfo);
					}
					else if (baseType == typeof(IV2Filter))
					{
						transformer = new RowFilterTransform(xformInfo);
					}
					else if (baseType == typeof(IV2ParametersIn))
					{
						transformer = new RowParametersInTransform(xformInfo);
					}
					else
					{
						flag = true;
					}
				}
				else if (baseType2 == typeof(IV2ParametersOut) && baseType == typeof(IV2ParametersIn) && !string.IsNullOrEmpty(xformInfo))
				{
					transformer = new ParametersOutParametersInTransform(xformInfo);
				}
				else
				{
					flag = true;
				}
				if (flag)
				{
					if (conn.IsCrossPageConnection)
					{
						throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationTransformerNotFoundCrossPageEror", new object[] { conn.IsConsumerCrossPage ? conn.ProviderTitle : conn.ConsumerTitle }));
					}
					throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationTransformerNotFoundError", new object[] { conn.ConsumerTitle, conn.ProviderTitle }));
				}
			}
			return transformer;
		}

		// Token: 0x0601C506 RID: 115974 RVA: 0x009A4F74 File Offset: 0x009A3174
		internal static bool IsMatchingInterfaces(Type consumerInterfaceType, Type providerInterfaceType)
		{
			return consumerInterfaceType == providerInterfaceType || (providerInterfaceType == typeof(IV2Cell) && consumerInterfaceType == typeof(IWebPartField)) || (providerInterfaceType == typeof(IV2Row) && consumerInterfaceType == typeof(IWebPartRow)) || (providerInterfaceType == typeof(IV2List) && consumerInterfaceType == typeof(IWebPartTable)) || ((providerInterfaceType == typeof(IV2Filter) || providerInterfaceType == typeof(IV2ParametersIn) || providerInterfaceType == typeof(IV2ParametersOut)) && consumerInterfaceType == typeof(IWebPartParameters)) || (providerInterfaceType == typeof(IWebPartField) && consumerInterfaceType == typeof(IV2Cell)) || (providerInterfaceType == typeof(IWebPartRow) && consumerInterfaceType == typeof(IV2Row)) || (providerInterfaceType == typeof(IWebPartTable) && consumerInterfaceType == typeof(IV2List)) || (providerInterfaceType == typeof(IWebPartParameters) && (consumerInterfaceType == typeof(IV2Filter) || consumerInterfaceType == typeof(IV2ParametersIn) || consumerInterfaceType == typeof(IV2ParametersOut)));
		}

		// Token: 0x0601C507 RID: 115975 RVA: 0x009A5108 File Offset: 0x009A3308
		public bool IsConnected(string consumerInterfaceName, string providerInterfaceName, WebPart consumer, WebPart provider)
		{
			if (string.IsNullOrEmpty(consumerInterfaceName) || string.IsNullOrEmpty(providerInterfaceName) || consumer == null || provider == null)
			{
				return false;
			}
			WebPart webPart = consumer as WebPart;
			WebPart webPart2 = provider as WebPart;
			if (webPart != null && webPart2 != null && this._webPartConnections.Contains(webPart.Connector))
			{
				foreach (object obj in ((ArrayList)this._webPartConnections[webPart.Connector]))
				{
					Connection connection = (Connection)obj;
					if (connection.ReplaceProviderInterfaceName != null && connection.ReplaceConsumerInterfaceName != null && connection.ReplaceProviderInterfaceGroupName != null && connection.ReplaceConsumerInterfaceGroupName != null && connection.ReplaceProvider != null && connection.ReplaceConsumer != null && connection.ReplaceProviderInterfaceName.Equals(providerInterfaceName) && connection.ReplaceConsumerInterfaceName.Equals(consumerInterfaceName) && connection.ReplaceProviderInterfaceGroupName.Equals(providerInterfaceName) && connection.ReplaceConsumerInterfaceGroupName.Equals(consumerInterfaceName) && connection.ReplaceProvider.Equals(webPart2.Connector) && connection.ReplaceConsumer.Equals(webPart.Connector))
					{
						return true;
					}
				}
			}
			SPWebPartConnection spconnection = this._manager.GetSPConnection(provider.ID, providerInterfaceName, consumer.ID, consumerInterfaceName);
			return spconnection != null && !this._manager.SPConnectionDeleted(spconnection);
		}

		// Token: 0x0601C508 RID: 115976 RVA: 0x009A528C File Offset: 0x009A348C
		public bool IsProviderSideConnection(WebPart source, WebPart target)
		{
			WebPart webPart = source as WebPart;
			WebPart webPart2 = target as WebPart;
			if (webPart != null && webPart2 != null && this._webPartConnections.Contains(webPart.Connector))
			{
				ArrayList arrayList = this._webPartConnections[webPart.Connector] as ArrayList;
				foreach (object obj in arrayList)
				{
					Connection connection = (Connection)obj;
					if (connection.ReplaceProvider != null && connection.ReplaceConsumer != null && ((connection.ReplaceProvider.Equals(webPart.Connector) && connection.ReplaceConsumer.Equals(webPart2.Connector)) || (connection.ReplaceProvider.Equals(webPart2.Connector) && connection.ReplaceConsumer.Equals(webPart.Connector))))
					{
						return connection.IsProviderSideConnection;
					}
				}
			}
			foreach (object obj2 in this._manager.SPWebPartConnections)
			{
				SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj2;
				if (spwebPartConnection.Provider != null && spwebPartConnection.Consumer != null && ((spwebPartConnection.Provider.Equals(source) && spwebPartConnection.Consumer.Equals(target)) || (spwebPartConnection.Provider.Equals(target) && spwebPartConnection.Consumer.Equals(source))))
				{
					return spwebPartConnection.IsConsumerCrossPageProxy;
				}
			}
			return false;
		}

		// Token: 0x0601C509 RID: 115977 RVA: 0x009A543C File Offset: 0x009A363C
		public string GetXformInfo(InterfaceProperties cProps, InterfaceProperties pProps, WebPart consumer, WebPart provider)
		{
			if (this._manager.IsV2Interface(provider, pProps.InterfaceName) && this._manager.IsV2Interface(consumer, cProps.InterfaceName))
			{
				WebPart webPart = consumer as WebPart;
				WebPart webPart2 = provider as WebPart;
				if (!this._webPartConnections.Contains(webPart.Connector))
				{
					goto IL_0164;
				}
				using (IEnumerator enumerator = ((ArrayList)this._webPartConnections[webPart.Connector]).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						Connection connection = (Connection)obj;
						if (connection.ReplaceProviderInterfaceName != null && connection.ReplaceConsumerInterfaceName != null && connection.ReplaceProvider != null && connection.ReplaceConsumer != null && connection.ReplaceProviderInterfaceName.Equals(pProps.InterfaceName) && connection.ReplaceConsumerInterfaceName.Equals(cProps.InterfaceName) && connection.ReplaceProvider.Equals(webPart2.Connector) && connection.ReplaceConsumer.Equals(webPart.Connector))
						{
							return connection.XformInfo;
						}
					}
					goto IL_0164;
				}
			}
			SPWebPartConnection spconnection = this._manager.GetSPConnection(provider.ID, pProps.InterfaceName, consumer.ID, cProps.InterfaceName);
			if (spconnection != null && !this._manager.SPConnectionDeleted(spconnection))
			{
				return this._manager.GetSerializedConfig(spconnection.Transformer);
			}
			IL_0164:
			return string.Empty;
		}

		// Token: 0x0601C50A RID: 115978 RVA: 0x009A55C8 File Offset: 0x009A37C8
		internal ConnectionRunAt GetChainRunAt(WebPart part)
		{
			ConnectionRunAt connectionRunAt = ConnectionRunAt.None;
			WebPart webPart = part as WebPart;
			if (webPart == null)
			{
				return ConnectionRunAt.Server;
			}
			foreach (object obj in this._connectionChains)
			{
				ArrayList arrayList = (ArrayList)obj;
				foreach (object obj2 in arrayList)
				{
					Connection connection = (Connection)obj2;
					if (connection.ReplaceConsumer != null && connection.ReplaceProvider != null && (connection.ReplaceConsumer.Equals(webPart.Connector) || connection.ReplaceProvider.Equals(webPart.Connector)))
					{
						if (connectionRunAt == ConnectionRunAt.None)
						{
							connectionRunAt = connection.DesignTimeWillRunAt;
						}
						else if (connectionRunAt != connection.DesignTimeWillRunAt)
						{
							return ConnectionRunAt.None;
						}
					}
				}
			}
			return connectionRunAt;
		}

		// Token: 0x0601C50B RID: 115979 RVA: 0x009A56CC File Offset: 0x009A38CC
		public bool HasCrossPageConnection(InterfaceProperties iProps, WebPart part, string groupName)
		{
			WebPart webPart = part as WebPart;
			if (webPart != null)
			{
				if (this._webPartConnections.Contains(webPart.Connector))
				{
					foreach (object obj in ((ArrayList)this._webPartConnections[webPart.Connector]))
					{
						Connection connection = (Connection)obj;
						if (connection.ReplaceProvider != null && connection.ReplaceConsumer != null && (((connection.ReplaceProvider is CrossPageSource || connection.ReplaceProvider is CrossPageTarget || connection.IsProviderCrossPageDesign) && connection.ConsumerInterfaceName == iProps.InterfaceName && connection.ConsumerInterfaceGroupName == groupName) || ((connection.ReplaceConsumer is CrossPageTarget || connection.ReplaceConsumer is CrossPageSource || connection.IsConsumerCrossPageDesign) && connection.ProviderInterfaceName == iProps.InterfaceName && connection.ProviderInterfaceGroupName == groupName)))
						{
							return true;
						}
					}
				}
				if (this._ignoredCrossPageConnections.Contains(webPart))
				{
					foreach (object obj2 in ((ArrayList)this._ignoredCrossPageConnections[webPart]))
					{
						string text = (string)obj2;
						if (text != null || text.Length > 0)
						{
							string[] array = text.Split(new char[] { ',' }, 10);
							Guid guid = new Guid(array[0]);
							Guid guid2 = new Guid(array[1]);
							if ((guid == webPart.ConnectionID && array[4] == iProps.InterfaceName && array[4] == groupName) || (guid2 == webPart.ConnectionID && array[5] == iProps.InterfaceName && array[5] == groupName))
							{
								return true;
							}
						}
					}
				}
			}
			foreach (object obj3 in this._manager.SPWebPartConnections)
			{
				SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj3;
				if (spwebPartConnection.IsCrossPage && !spwebPartConnection.IsCrossPageDisabled && !this._manager.SPConnectionDeleted(spwebPartConnection) && ((spwebPartConnection.ProviderID == part.ID && spwebPartConnection.ProviderConnectionPointID == iProps.InterfaceName && spwebPartConnection.ProviderConnectionPointID == groupName) || (spwebPartConnection.ConsumerID == part.ID && spwebPartConnection.ConsumerConnectionPointID == iProps.InterfaceName && spwebPartConnection.ConsumerConnectionPointID == groupName)))
				{
					return true;
				}
			}
			foreach (object obj4 in this._manager.SPIgnoredCrossPageConnections)
			{
				SPWebPartConnection spwebPartConnection2 = (SPWebPartConnection)obj4;
				if (spwebPartConnection2.IsCrossPage && spwebPartConnection2.IsCrossPageDisabled && !this._manager.SPConnectionDeleted(spwebPartConnection2) && ((spwebPartConnection2.ProviderID == part.ID && spwebPartConnection2.ProviderConnectionPointID == iProps.InterfaceName && spwebPartConnection2.ProviderConnectionPointID == groupName) || (spwebPartConnection2.ConsumerID == part.ID && spwebPartConnection2.ConsumerConnectionPointID == iProps.InterfaceName && spwebPartConnection2.ConsumerConnectionPointID == groupName)))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601C50C RID: 115980 RVA: 0x009A5AEC File Offset: 0x009A3CEC
		internal static bool IsRunAtMatch(ConnectionRunAt aRunAt, ConnectionRunAt bRunAt)
		{
			return aRunAt != ConnectionRunAt.None && bRunAt != ConnectionRunAt.None && (aRunAt != ConnectionRunAt.Client || bRunAt != ConnectionRunAt.Server) && (aRunAt != ConnectionRunAt.Server || bRunAt != ConnectionRunAt.Client);
		}

		// Token: 0x0601C50D RID: 115981 RVA: 0x009A5B08 File Offset: 0x009A3D08
		public static bool IsV2SupportedInterface(Type baseInterfaceType)
		{
			return baseInterfaceType == typeof(IV2Row) || baseInterfaceType == typeof(IV2Cell) || baseInterfaceType == typeof(IV2List) || baseInterfaceType == typeof(IV2Filter) || baseInterfaceType == typeof(IV2ParametersIn) || baseInterfaceType == typeof(IV2ParametersOut);
		}

		// Token: 0x0601C50E RID: 115982 RVA: 0x009A5B84 File Offset: 0x009A3D84
		private void AddConnection(Connection conn)
		{
			IConnector provider = conn.Provider;
			IConnector consumer = conn.Consumer;
			ITransformer v2NeededTransformer = ConnectionRuntime.GetV2NeededTransformer(conn);
			if (v2NeededTransformer != null)
			{
				Connection connection = new Connection(this, v2NeededTransformer, provider, v2NeededTransformer.ConsumerInterfaceName, conn.ProviderProps.InterfaceName, v2NeededTransformer.ConsumerInterfaceName, conn.ProviderInterfaceGroupName, conn.XformInfo, conn.CrossPageConnectionID, conn.CrossPageUrl, conn.CrossPageInitArgs, null, false, conn.IsProviderSideConnection, this._manager, conn.StorageWebPart);
				Connection connection2 = new Connection(this, consumer, v2NeededTransformer, conn.ConsumerProps.InterfaceName, v2NeededTransformer.ProviderInterfaceName, conn.ConsumerInterfaceGroupName, v2NeededTransformer.ProviderInterfaceName, conn.XformInfo, conn.CrossPageConnectionID, conn.CrossPageUrl, conn.CrossPageInitArgs, connection, true, conn.IsProviderSideConnection, this._manager, conn.StorageWebPart);
				connection.XformConnection = connection2;
				if (!connection2.ConnectionFailed && !connection.ConnectionFailed)
				{
					this._v2Connections.Add(connection2);
					this._v2Connections.Add(connection);
					this.AddWebPartConnections(connection.Consumer, connection);
					this.AddWebPartConnections(connection.Provider, connection);
					this.AddWebPartConnections(connection2.Consumer, connection2);
					this.AddWebPartConnections(connection2.Provider, connection2);
					return;
				}
			}
			else
			{
				this._v2Connections.Add(conn);
				this.AddWebPartConnections(conn.Consumer, conn);
				this.AddWebPartConnections(conn.Provider, conn);
			}
		}

		// Token: 0x0601C50F RID: 115983 RVA: 0x009A5CE8 File Offset: 0x009A3EE8
		private void AddSPConnection(SPWebPartConnection spConnection)
		{
			IConnector connector;
			IConnector connector2;
			Connection connection;
			if (spConnection.IsProviderV2Interface && spConnection.IsConsumerV2Interface)
			{
				connector = ((WebPart)spConnection.Provider).Connector;
				connector2 = ((WebPart)spConnection.Consumer).Connector;
				connection = new Connection(this, connector2, connector, spConnection.ConsumerConnectionPointID, spConnection.ProviderConnectionPointID, spConnection.ConsumerConnectionPointID, spConnection.ProviderConnectionPointID, null, spConnection.CrossPageConnectionID, (spConnection.TargetPageUrl.Length > 0) ? spConnection.TargetPageUrl : spConnection.SourcePageUrl, spConnection.CrossPageSchema, null, false, false, this._manager, null);
				this.AddConnection(connection);
				return;
			}
			ConnectionAgent connectionAgent;
			bool flag;
			if (spConnection.IsProviderV2Interface && spConnection.IsConsumerAspInterface)
			{
				connectionAgent = spConnection.ConnectionAgent;
				flag = true;
				connector = ((WebPart)spConnection.Provider).Connector;
				connector2 = (IConnector)connectionAgent;
				if (this._addedConnectionsForConnectionAgent.Contains(connectionAgent))
				{
					this._spConnections.Add(spConnection);
					this.AddWebPartSPConnections(connector2, spConnection);
					this.AddWebPartSPConnections(connector, spConnection);
					return;
				}
				this._addedConnectionsForConnectionAgent[connectionAgent] = true;
			}
			else
			{
				if (!spConnection.IsProviderAspInterface || !spConnection.IsConsumerV2Interface)
				{
					if (spConnection.IsProviderAspInterface)
					{
						bool isConsumerAspInterface = spConnection.IsConsumerAspInterface;
					}
					return;
				}
				connectionAgent = spConnection.ConnectionAgent;
				flag = false;
				connector = (IConnector)spConnection.ConnectionAgent;
				connector2 = ((WebPart)spConnection.Consumer).Connector;
				if (this._addedConnectionsForConnectionAgent.Contains(connectionAgent))
				{
					this._spConnections.Add(spConnection);
					this.AddWebPartSPConnections(connector2, spConnection);
					this.AddWebPartSPConnections(connector, spConnection);
					return;
				}
				this._addedConnectionsForConnectionAgent[connectionAgent] = true;
			}
			connection = new Connection(this, connector2, connector, spConnection.ConsumerConnectionPointID, spConnection.ProviderConnectionPointID, spConnection.ConsumerConnectionPointID, spConnection.ProviderConnectionPointID, null, spConnection.CrossPageConnectionID, (spConnection.TargetPageUrl.Length > 0) ? spConnection.TargetPageUrl : spConnection.SourcePageUrl, spConnection.CrossPageSchema, null, false, false, this._manager, null);
			connection.ConnectionAgent = connectionAgent;
			connection.IsConnectionAgentProvider = flag;
			connection.SPWebPartConnections.Add(spConnection);
			spConnection.V2Connection = connection;
			this._v2Connections.Add(connection);
			this.AddWebPartConnections(connector2, connection);
			this.AddWebPartConnections(connector, connection);
			this._spConnections.Add(spConnection);
			this.AddWebPartSPConnections(connector2, spConnection);
			this.AddWebPartSPConnections(connector, spConnection);
		}

		// Token: 0x0601C510 RID: 115984 RVA: 0x009A5F40 File Offset: 0x009A4140
		private void AddWebPartConnections(IConnector connector, Connection conn)
		{
			ArrayList arrayList;
			if (!this._webPartConnections.Contains(connector))
			{
				arrayList = new ArrayList();
				this._webPartConnections.Add(connector, arrayList);
			}
			else
			{
				arrayList = (ArrayList)this._webPartConnections[connector];
			}
			arrayList.Add(conn);
		}

		// Token: 0x0601C511 RID: 115985 RVA: 0x009A5F8C File Offset: 0x009A418C
		private void AddWebPartSPConnections(IConnector connector, SPWebPartConnection spConnection)
		{
			ArrayList arrayList;
			if (!this._webPartSPConnections.Contains(connector))
			{
				arrayList = new ArrayList();
				this._webPartSPConnections.Add(connector, arrayList);
			}
			else
			{
				arrayList = (ArrayList)this._webPartSPConnections[connector];
			}
			arrayList.Add(spConnection);
		}

		// Token: 0x0601C512 RID: 115986 RVA: 0x009A5FD8 File Offset: 0x009A41D8
		private void AddIgnoredCrossPageConnections(WebPart wp, string conn)
		{
			ArrayList arrayList;
			if (!this._ignoredCrossPageConnections.Contains(wp))
			{
				arrayList = new ArrayList();
				this._ignoredCrossPageConnections.Add(wp, arrayList);
			}
			else
			{
				arrayList = (ArrayList)this._ignoredCrossPageConnections[wp];
			}
			arrayList.Add(conn);
		}

		// Token: 0x0601C513 RID: 115987 RVA: 0x009A6024 File Offset: 0x009A4224
		private void ReadConnections()
		{
			this._webPartConnections = new Hashtable();
			this._webPartSPConnections = new Hashtable();
			this._ignoredCrossPageConnections = new Hashtable();
			this._connectionChains = new ArrayList();
			foreach (object obj in this._connectionWebParts)
			{
				WebPart webPart = (WebPart)obj;
				WebPart webPart2 = webPart as WebPart;
				if (webPart2 != null && !webPart.IsClosed && webPart2.Connections != null && webPart2.Connections.Length > 0)
				{
					string[] array = webPart2.Connections.Split(new char[] { ';' });
					string[] array2 = array;
					int i = 0;
					while (i < array2.Length)
					{
						string text = array2[i];
						Connection connection = null;
						try
						{
							connection = new Connection(text, this._manager, this._inFrontPage, this, webPart, webPart, this._inWebServiceCrossPage);
							if (connection.ConnectionFailed)
							{
								goto IL_010F;
							}
						}
						catch (IgnoreCrossPageConnectionException)
						{
							if ((this._manager != null && this._manager.ConnectionDesigner != null) || this._inFrontPage)
							{
								this.AddIgnoredCrossPageConnections(webPart, text);
							}
							goto IL_010F;
						}
						goto IL_0107;
						IL_010F:
						i++;
						continue;
						IL_0107:
						this.AddConnection(connection);
						goto IL_010F;
					}
				}
			}
			if (this._manager != null)
			{
				SPWebPartConnectionCollection spwebPartConnections = this._manager.SPWebPartConnections;
				if (spwebPartConnections != null && spwebPartConnections.Count > 0)
				{
					this._addedConnectionsForConnectionAgent = new HybridDictionary();
					foreach (object obj2 in this._manager.SPWebPartConnections)
					{
						SPWebPartConnection spwebPartConnection = (SPWebPartConnection)obj2;
						if (spwebPartConnection.IsProviderV2Interface || spwebPartConnection.IsConsumerV2Interface)
						{
							this.AddSPConnection(spwebPartConnection);
						}
					}
				}
			}
			Hashtable hashtable = new Hashtable();
			foreach (object obj3 in this._connectionWebParts)
			{
				WebPart webPart3 = (WebPart)obj3;
				WebPart webPart4 = webPart3 as WebPart;
				if (webPart4 != null && !webPart3.IsClosed && !hashtable.Contains(webPart4.Connector))
				{
					ArrayList arrayList = new ArrayList();
					this.FormConnectionChainRecursive(webPart4.Connector, arrayList, hashtable);
					if (arrayList.Count > 0)
					{
						this._connectionChains.Add(arrayList);
					}
				}
			}
		}

		// Token: 0x0601C514 RID: 115988 RVA: 0x009A62C8 File Offset: 0x009A44C8
		private void FormConnectionChainRecursive(IConnector connector, ArrayList chain, Hashtable visited)
		{
			if (!visited.Contains(connector))
			{
				visited.Add(connector, connector);
				if (this._webPartConnections.Contains(connector))
				{
					ArrayList arrayList = this._webPartConnections[connector] as ArrayList;
					if (arrayList != null)
					{
						foreach (object obj in arrayList)
						{
							Connection connection = (Connection)obj;
							if (connection.Consumer == connector)
							{
								connection.ConnectionChain = chain;
								this.FormConnectionChainRecursive(connection.Provider, chain, visited);
							}
							else
							{
								this.FormConnectionChainRecursive(connection.Consumer, chain, visited);
							}
						}
					}
				}
			}
		}

		// Token: 0x0601C515 RID: 115989 RVA: 0x009A637C File Offset: 0x009A457C
		private void DetermineConnectionRunAt()
		{
			bool flag = true;
			bool flag2 = true;
			bool flag3 = true;
			this._maxChainLength = 0;
			ULS.ShipAssertTag(943274098U, ULSCat.msoulscat_WSS_WebParts, this._connectionChains != null, "why is our list of connection chains not initialized?", new object[0]);
			foreach (object obj in this._connectionChains)
			{
				ArrayList arrayList = (ArrayList)obj;
				ArrayList arrayList2 = new ArrayList();
				flag = this._inFrontPage || this._manager.IE50UpRender;
				flag2 = true;
				flag3 = true;
				foreach (object obj2 in arrayList)
				{
					Connection connection = (Connection)obj2;
					flag = flag && this.CanRunOnClient(connection);
					flag2 = flag2 && this.CanRunOnServer(connection);
					flag3 = flag3 && this.CanRunOnServerAndClient(connection);
					if (!(connection.Provider is ITransformer) && !arrayList2.Contains(connection.Provider))
					{
						arrayList2.Add(connection.Provider);
					}
					if (!(connection.Consumer is ITransformer) && !arrayList2.Contains(connection.Consumer))
					{
						arrayList2.Add(connection.Consumer);
					}
				}
				if (flag)
				{
					this.SetConnectionChainRunAt(ConnectionRunAt.Client, arrayList);
				}
				else if (flag2)
				{
					this.SetConnectionChainRunAt(ConnectionRunAt.Server, arrayList);
				}
				if (((this._manager != null && this._manager.InDesignMode) || this._inFrontPage) && flag3)
				{
					this.SetConnectionChainDesignTimeRunAt(ConnectionRunAt.ServerAndClient, arrayList);
				}
				if (flag || flag2)
				{
					if (arrayList2.Count > this._maxChainLength)
					{
						this._maxChainLength = arrayList2.Count;
					}
				}
				else if (!this._inFrontPage && (!ConnectionDesigner.IsConnectionsButtonClicked(this._manager.Page) || (ConnectionDesigner.IsConnectionsButtonClicked(this._manager.Page) && this._loadConnectionsCalled)))
				{
					this.DisableConnectionChain(arrayList, WebPartPageResource.GetString("CommunicationCannotRunAt"));
				}
			}
		}

		// Token: 0x0601C516 RID: 115990 RVA: 0x009A65C4 File Offset: 0x009A47C4
		private void SetConnectionChainRunAt(ConnectionRunAt runAt, ArrayList chain)
		{
			foreach (object obj in chain)
			{
				Connection connection = (Connection)obj;
				connection.WillRunAt = runAt;
				connection.DesignTimeWillRunAt = runAt;
				if (connection.XformConnection != null)
				{
					if (connection.IsProviderXform)
					{
						((ITransformer)connection.Provider).RunAt = runAt;
					}
					else
					{
						((ITransformer)connection.Consumer).RunAt = runAt;
					}
				}
			}
		}

		// Token: 0x0601C517 RID: 115991 RVA: 0x009A6654 File Offset: 0x009A4854
		private void SetConnectionChainDesignTimeRunAt(ConnectionRunAt runAt, ArrayList chain)
		{
			foreach (object obj in chain)
			{
				Connection connection = (Connection)obj;
				connection.DesignTimeWillRunAt = runAt;
			}
		}

		// Token: 0x0601C518 RID: 115992 RVA: 0x009A66A8 File Offset: 0x009A48A8
		internal void DisableAllConnections(string errorString)
		{
			if (this._v2Connections != null)
			{
				foreach (object obj in this._v2Connections)
				{
					Connection connection = (Connection)obj;
					connection.DisableConnection(errorString, false);
				}
			}
			if (this._disableAllParts)
			{
				foreach (object obj2 in this._manager.ConnectionWebParts)
				{
					WebPart webPart = (WebPart)obj2;
					if (webPart is WebPart)
					{
						((WebPart)webPart).ConnectionFailed = true;
					}
					this._manager.SetConnectErrorMessageInternal(webPart, errorString);
				}
				if (this._v2Connections == null || this._v2Connections.Count == 0)
				{
					this._manager.ConnectionError = errorString;
				}
			}
		}

		// Token: 0x0601C519 RID: 115993 RVA: 0x009A67A4 File Offset: 0x009A49A4
		private void DisableConnectionChain(ArrayList chain, string errorString)
		{
			foreach (object obj in chain)
			{
				Connection connection = (Connection)obj;
				connection.DisableConnection(errorString, true);
			}
		}

		// Token: 0x0601C51A RID: 115994 RVA: 0x009A67FC File Offset: 0x009A49FC
		private bool CanRunOnClient(Connection conn)
		{
			if (conn.ProviderProps.RunAtOptions == ConnectionRunAt.None || conn.ProviderProps.RunAtOptions == ConnectionRunAt.Server || conn.ConsumerProps.RunAtOptions == ConnectionRunAt.None || conn.ConsumerProps.RunAtOptions == ConnectionRunAt.Server)
			{
				return false;
			}
			ConnectionRunAt connectionRunAt = conn.Provider.CanRunAt();
			ConnectionRunAt connectionRunAt2 = conn.Consumer.CanRunAt();
			return (connectionRunAt == ConnectionRunAt.Client || connectionRunAt == ConnectionRunAt.ServerAndClient) && (connectionRunAt2 == ConnectionRunAt.Client || connectionRunAt2 == ConnectionRunAt.ServerAndClient);
		}

		// Token: 0x0601C51B RID: 115995 RVA: 0x009A686C File Offset: 0x009A4A6C
		private bool CanRunOnServer(Connection conn)
		{
			if (conn.ProviderProps.RunAtOptions == ConnectionRunAt.None || conn.ProviderProps.RunAtOptions == ConnectionRunAt.Client || conn.ConsumerProps.RunAtOptions == ConnectionRunAt.None || conn.ConsumerProps.RunAtOptions == ConnectionRunAt.Client)
			{
				return false;
			}
			ConnectionRunAt connectionRunAt = conn.Provider.CanRunAt();
			ConnectionRunAt connectionRunAt2 = conn.Consumer.CanRunAt();
			return (connectionRunAt == ConnectionRunAt.Server || connectionRunAt == ConnectionRunAt.ServerAndClient) && (connectionRunAt2 == ConnectionRunAt.Server || connectionRunAt2 == ConnectionRunAt.ServerAndClient);
		}

		// Token: 0x0601C51C RID: 115996 RVA: 0x009A68DC File Offset: 0x009A4ADC
		private bool CanRunOnServerAndClient(Connection conn)
		{
			if (conn.ProviderProps.RunAtOptions == ConnectionRunAt.None || conn.ProviderProps.RunAtOptions == ConnectionRunAt.Client || conn.ConsumerProps.RunAtOptions == ConnectionRunAt.None || conn.ConsumerProps.RunAtOptions == ConnectionRunAt.Client || conn.ProviderProps.RunAtOptions == ConnectionRunAt.Server || conn.ConsumerProps.RunAtOptions == ConnectionRunAt.Server)
			{
				return false;
			}
			ConnectionRunAt connectionRunAt = conn.Provider.CanRunAt();
			ConnectionRunAt connectionRunAt2 = conn.Consumer.CanRunAt();
			return connectionRunAt == ConnectionRunAt.ServerAndClient && connectionRunAt2 == ConnectionRunAt.ServerAndClient;
		}

		// Token: 0x0601C51D RID: 115997 RVA: 0x009A6960 File Offset: 0x009A4B60
		private void ConnectAllInterfaces()
		{
			foreach (object obj in this._v2Connections)
			{
				Connection connection = (Connection)obj;
				IConnector provider = connection.Provider;
				IConnector consumer = connection.Consumer;
				ULS.ShipAssertTag(943274102U, ULSCat.msoulscat_WSS_WebParts, provider != null && consumer != null, "How did we get a connection without IConnectors on both sides?", new object[0]);
				InterfaceProperties providerProps = connection.ProviderProps;
				InterfaceProperties consumerProps = connection.ConsumerProps;
				if (this.CheckMaxConnections(providerProps, consumerProps, connection))
				{
					if (connection.WillRunAt == ConnectionRunAt.Server)
					{
						object interfaceObject = providerProps.InterfaceObject;
						object interfaceObject2 = consumerProps.InterfaceObject;
						if (interfaceObject == null)
						{
							this.DisableConnectionChain(connection.ConnectionChain, WebPartPageResource.GetString("CommunicationCouldNotFindInterfaceObjectError", new object[] { providerProps.InterfaceName, connection.ProviderTitle, providerProps.InterfaceTypeName }));
						}
						else if (interfaceObject2 == null)
						{
							this.DisableConnectionChain(connection.ConnectionChain, WebPartPageResource.GetString("CommunicationCouldNotFindInterfaceObjectError", new object[] { consumerProps.InterfaceName, connection.ConsumerTitle, consumerProps.InterfaceTypeName }));
						}
						else
						{
							this.ConnectEvents(connection, providerProps.BaseType, interfaceObject2, interfaceObject);
						}
					}
					else if (connection.WillRunAt == ConnectionRunAt.Client)
					{
						if (providerProps.InterfaceClientReference == null || providerProps.InterfaceClientReference.Length == 0)
						{
							this.DisableConnectionChain(connection.ConnectionChain, WebPartPageResource.GetString("CommunicationInterfaceClientReferenceNullOrEmpty", new object[] { connection.ProviderTitle }));
						}
						if (consumerProps.InterfaceClientReference == null || consumerProps.InterfaceClientReference.Length == 0)
						{
							this.DisableConnectionChain(connection.ConnectionChain, WebPartPageResource.GetString("CommunicationInterfaceClientReferenceNullOrEmpty", new object[] { connection.ConsumerTitle }));
						}
						if (connection.Provider is WebPartConnector && providerProps.InterfaceName.IndexOf(ReplacementTokens.MakeTokenString("WPQ")) == -1)
						{
							this.DisableConnectionChain(connection.ConnectionChain, WebPartPageResource.GetString("CommunicationNoWPQInterfaceName", new object[] { providerProps.InterfaceName, connection.ProviderTitle }));
						}
						if (connection.Consumer is WebPartConnector && consumerProps.InterfaceName.IndexOf(ReplacementTokens.MakeTokenString("WPQ")) == -1)
						{
							this.DisableConnectionChain(connection.ConnectionChain, WebPartPageResource.GetString("CommunicationNoWPQInterfaceName", new object[] { consumerProps.InterfaceName, connection.ConsumerTitle }));
						}
					}
				}
			}
			foreach (object obj2 in this._v2Connections)
			{
				Connection connection2 = (Connection)obj2;
				if (connection2.WillRunAt == ConnectionRunAt.Server || connection2.WillRunAt == ConnectionRunAt.Client)
				{
					connection2.IsConnected = true;
					if (connection2.XformConnection == null || connection2.XformConnection.IsConnected)
					{
						this.FirePartCommunicationConnect(connection2);
						this.HookUpPartCommunicationPhases(connection2);
					}
				}
			}
		}

		// Token: 0x0601C51E RID: 115998 RVA: 0x009A6CE4 File Offset: 0x009A4EE4
		private bool CheckMaxConnections(InterfaceProperties providerProps, InterfaceProperties consumerProps, Connection conn)
		{
			providerProps.ConnectionCount++;
			consumerProps.ConnectionCount++;
			if (providerProps.MaxConnections != -1 && providerProps.MaxConnections != 1)
			{
				this.DisableConnectionChain(conn.ConnectionChain, WebPartPageResource.GetString("CommunicationInvalidMaxConnectionProperty", new object[] { providerProps.InterfaceName, conn.ProviderTitle }));
				return false;
			}
			if (consumerProps.MaxConnections != -1 && consumerProps.MaxConnections != 1)
			{
				this.DisableConnectionChain(conn.ConnectionChain, WebPartPageResource.GetString("CommunicationInvalidMaxConnectionProperty", new object[] { consumerProps.InterfaceName, conn.ConsumerTitle }));
				return false;
			}
			if (providerProps.ConnectionCount > 1 && providerProps.MaxConnections != -1)
			{
				this.DisableConnectionChain(conn.ConnectionChain, WebPartPageResource.GetString("CommunicationMaxConnectionsExceeded", new object[] { providerProps.InterfaceName, conn.ProviderTitle }));
				return false;
			}
			if (consumerProps.ConnectionCount > 1 && consumerProps.MaxConnections != -1)
			{
				this.DisableConnectionChain(conn.ConnectionChain, WebPartPageResource.GetString("CommunicationMaxConnectionsExceeded", new object[] { consumerProps.InterfaceName, conn.ConsumerTitle }));
				return false;
			}
			return true;
		}

		// Token: 0x0601C51F RID: 115999 RVA: 0x009A6E20 File Offset: 0x009A5020
		private void HookUpPartCommunicationPhases(Connection conn)
		{
			if (conn.WillRunAt == ConnectionRunAt.Server)
			{
				IConnector connector;
				if (conn.Provider is ConnectionAgent)
				{
					connector = conn.Provider;
				}
				else
				{
					connector = (IConnector)conn.ReplaceProvider;
				}
				IConnector connector2;
				if (conn.Consumer is ConnectionAgent)
				{
					connector2 = conn.Consumer;
				}
				else
				{
					connector2 = (IConnector)conn.ReplaceConsumer;
				}
				if (!this._connectedParts.Contains(connector))
				{
					this._connectedParts.Add(connector);
					this.PartCommunicationInit += connector.PartCommunicationInit;
					this.PartCommunicationMain += connector.PartCommunicationMain;
				}
				if (!this._connectedParts.Contains(connector2))
				{
					this._connectedParts.Add(connector2);
					this.PartCommunicationInit += connector2.PartCommunicationInit;
					this.PartCommunicationMain += connector2.PartCommunicationMain;
				}
			}
		}

		// Token: 0x0601C520 RID: 116000 RVA: 0x009A6F00 File Offset: 0x009A5100
		private void FirePartCommunicationConnect(Connection conn)
		{
			IConnector connector = (IConnector)conn.ReplaceProvider;
			string replaceProviderInterfaceName = conn.ReplaceProviderInterfaceName;
			WebPart webPart = null;
			if (connector != null && !(connector is ICrossPageConnector))
			{
				webPart = ((WebPartConnector)connector).WebPart;
			}
			IConnector connector2 = (IConnector)conn.ReplaceConsumer;
			string replaceConsumerInterfaceName = conn.ReplaceConsumerInterfaceName;
			WebPart webPart2 = null;
			if (connector2 != null && !(connector2 is ICrossPageConnector))
			{
				webPart2 = ((WebPartConnector)connector2).WebPart;
			}
			if (connector != null)
			{
				connector.PartCommunicationConnect(replaceProviderInterfaceName, webPart2, replaceConsumerInterfaceName, conn.WillRunAt);
			}
			if (connector2 != null)
			{
				connector2.PartCommunicationConnect(replaceConsumerInterfaceName, webPart, replaceProviderInterfaceName, conn.WillRunAt);
			}
		}

		// Token: 0x0601C521 RID: 116001 RVA: 0x009A6F90 File Offset: 0x009A5190
		internal static void DisconnectEvents(Connection conn)
		{
			if (conn != null && conn.ProviderProps != null && conn.ConsumerProps != null && conn.IsConnected && conn.WillRunAt == ConnectionRunAt.Server && conn.ProviderProps.InterfaceObject != null && conn.ConsumerProps.InterfaceObject != null)
			{
				object interfaceObject = conn.ConsumerProps.InterfaceObject;
				object interfaceObject2 = conn.ProviderProps.InterfaceObject;
				conn.IsConnected = false;
				if (conn.ProviderProps.BaseType == typeof(IV2Row))
				{
					IRowConsumer rowConsumer = interfaceObject as IRowConsumer;
					IRowProvider rowProvider = interfaceObject2 as IRowProvider;
					if (rowConsumer != null && rowProvider != null)
					{
						rowProvider.RowProviderInit -= rowConsumer.RowProviderInit;
						rowProvider.RowReady -= rowConsumer.RowReady;
						return;
					}
				}
				else if (conn.ProviderProps.BaseType == typeof(IV2Cell))
				{
					ICellConsumer cellConsumer = interfaceObject as ICellConsumer;
					ICellProvider cellProvider = interfaceObject2 as ICellProvider;
					if (cellConsumer != null && cellProvider != null)
					{
						cellProvider.CellProviderInit -= cellConsumer.CellProviderInit;
						cellProvider.CellReady -= cellConsumer.CellReady;
						cellConsumer.CellConsumerInit -= cellProvider.CellConsumerInit;
						return;
					}
				}
				else if (conn.ProviderProps.BaseType == typeof(IV2Filter))
				{
					IFilterConsumer filterConsumer = interfaceObject as IFilterConsumer;
					IFilterProvider filterProvider = interfaceObject2 as IFilterProvider;
					if (filterConsumer != null && filterProvider != null)
					{
						filterProvider.SetFilter -= filterConsumer.SetFilter;
						filterProvider.ClearFilter -= filterConsumer.ClearFilter;
						filterProvider.NoFilter -= filterConsumer.NoFilter;
						filterConsumer.FilterConsumerInit -= filterProvider.FilterConsumerInit;
						return;
					}
				}
				else if (conn.ProviderProps.BaseType == typeof(IV2List))
				{
					IListConsumer listConsumer = interfaceObject as IListConsumer;
					IListProvider listProvider = interfaceObject2 as IListProvider;
					if (listConsumer != null && listProvider != null)
					{
						listProvider.ListProviderInit -= listConsumer.ListProviderInit;
						listProvider.ListReady -= listConsumer.ListReady;
						listProvider.PartialListReady -= listConsumer.PartialListReady;
						return;
					}
				}
				else if (conn.ProviderProps.BaseType == typeof(IV2ParametersIn))
				{
					IParametersInConsumer parametersInConsumer = interfaceObject as IParametersInConsumer;
					IParametersInProvider parametersInProvider = interfaceObject2 as IParametersInProvider;
					if (parametersInConsumer != null && parametersInProvider != null)
					{
						parametersInProvider.ParametersInReady -= parametersInConsumer.ParametersInReady;
						parametersInConsumer.ParametersInConsumerInit -= parametersInProvider.ParametersInConsumerInit;
						parametersInProvider.NoParametersIn -= parametersInConsumer.NoParametersIn;
						return;
					}
				}
				else if (conn.ProviderProps.BaseType == typeof(IV2ParametersOut))
				{
					IParametersOutConsumer parametersOutConsumer = interfaceObject as IParametersOutConsumer;
					IParametersOutProvider parametersOutProvider = interfaceObject2 as IParametersOutProvider;
					if (parametersOutConsumer != null && parametersOutProvider != null)
					{
						parametersOutProvider.ParametersOutProviderInit -= parametersOutConsumer.ParametersOutProviderInit;
						parametersOutProvider.ParametersOutReady -= parametersOutConsumer.ParametersOutReady;
						parametersOutProvider.NoParametersOut -= parametersOutConsumer.NoParametersOut;
					}
				}
			}
		}

		// Token: 0x0601C522 RID: 116002 RVA: 0x009A72DC File Offset: 0x009A54DC
		private void ConnectEvents(Connection conn, Type baseType, object consumerInterface, object providerInterface)
		{
			if (baseType == typeof(IV2Row))
			{
				IRowConsumer rowConsumer = consumerInterface as IRowConsumer;
				IRowProvider rowProvider = providerInterface as IRowProvider;
				if (rowConsumer != null && rowProvider != null)
				{
					rowProvider.RowProviderInit += rowConsumer.RowProviderInit;
					rowProvider.RowReady += rowConsumer.RowReady;
					return;
				}
			}
			else if (baseType == typeof(IV2Cell))
			{
				ICellConsumer cellConsumer = consumerInterface as ICellConsumer;
				ICellProvider cellProvider = providerInterface as ICellProvider;
				if (cellConsumer != null && cellProvider != null)
				{
					cellProvider.CellProviderInit += cellConsumer.CellProviderInit;
					cellProvider.CellReady += cellConsumer.CellReady;
					cellConsumer.CellConsumerInit += cellProvider.CellConsumerInit;
					return;
				}
			}
			else if (baseType == typeof(IV2Filter))
			{
				IFilterConsumer filterConsumer = consumerInterface as IFilterConsumer;
				IFilterProvider filterProvider = providerInterface as IFilterProvider;
				if (filterConsumer != null && filterProvider != null)
				{
					filterProvider.SetFilter += filterConsumer.SetFilter;
					filterProvider.ClearFilter += filterConsumer.ClearFilter;
					filterProvider.NoFilter += filterConsumer.NoFilter;
					filterConsumer.FilterConsumerInit += filterProvider.FilterConsumerInit;
					return;
				}
			}
			else if (baseType == typeof(IV2List))
			{
				IListConsumer listConsumer = consumerInterface as IListConsumer;
				IListProvider listProvider = providerInterface as IListProvider;
				if (listConsumer != null && listProvider != null)
				{
					listProvider.ListProviderInit += listConsumer.ListProviderInit;
					listProvider.ListReady += listConsumer.ListReady;
					listProvider.PartialListReady += listConsumer.PartialListReady;
					return;
				}
			}
			else if (baseType == typeof(IV2ParametersIn))
			{
				IParametersInConsumer parametersInConsumer = consumerInterface as IParametersInConsumer;
				IParametersInProvider parametersInProvider = providerInterface as IParametersInProvider;
				if (parametersInConsumer != null && parametersInProvider != null)
				{
					parametersInProvider.ParametersInReady += parametersInConsumer.ParametersInReady;
					parametersInConsumer.ParametersInConsumerInit += parametersInProvider.ParametersInConsumerInit;
					parametersInProvider.NoParametersIn += parametersInConsumer.NoParametersIn;
					return;
				}
			}
			else if (baseType == typeof(IV2ParametersOut))
			{
				IParametersOutConsumer parametersOutConsumer = consumerInterface as IParametersOutConsumer;
				IParametersOutProvider parametersOutProvider = providerInterface as IParametersOutProvider;
				if (parametersOutConsumer != null && parametersOutProvider != null)
				{
					parametersOutProvider.ParametersOutProviderInit += parametersOutConsumer.ParametersOutProviderInit;
					parametersOutProvider.ParametersOutReady += parametersOutConsumer.ParametersOutReady;
					parametersOutProvider.NoParametersOut += parametersOutConsumer.NoParametersOut;
					return;
				}
			}
			this.DisableConnectionChain(conn.ConnectionChain, WebPartPageResource.GetString("CommunicationInvalidConnectionError", new object[] { WebPart.GetEffectiveTitleUnencoded(conn.StorageWebPart) }));
		}

		// Token: 0x0601C523 RID: 116003 RVA: 0x009A75A8 File Offset: 0x009A57A8
		internal static WebPart FindWebPartByConnectionID(ArrayList webparts, string ID)
		{
			if (!string.IsNullOrEmpty(ID))
			{
				try
				{
					Guid guid = new Guid(ID);
					foreach (object obj in webparts)
					{
						WebPart webPart = (WebPart)obj;
						if (webPart is WebPart && ((WebPart)webPart).ConnectionID == guid)
						{
							return webPart;
						}
					}
				}
				catch
				{
				}
			}
			return null;
		}

		// Token: 0x0601C524 RID: 116004 RVA: 0x009A763C File Offset: 0x009A583C
		internal static WebPart FindWebPartByID(ArrayList webparts, string ID)
		{
			foreach (object obj in webparts)
			{
				WebPart webPart = (WebPart)obj;
				if (webPart.ID == ID)
				{
					return webPart;
				}
			}
			return null;
		}

		// Token: 0x0601C525 RID: 116005 RVA: 0x009A76A0 File Offset: 0x009A58A0
		internal static WebPart FindWebPartByEitherID(ArrayList webparts, string ID)
		{
			bool flag = false;
			Guid guid = Guid.Empty;
			if (string.IsNullOrEmpty(ID))
			{
				flag = true;
			}
			else
			{
				try
				{
					guid = new Guid(ID);
				}
				catch
				{
					flag = true;
				}
			}
			foreach (object obj in webparts)
			{
				WebPart webPart = (WebPart)obj;
				if (webPart.ID == ID)
				{
					return webPart;
				}
				if (!flag && WSSProps.GetStorageKey(webPart, null) == guid)
				{
					return webPart;
				}
			}
			return null;
		}

		// Token: 0x0601C526 RID: 116006 RVA: 0x009A7750 File Offset: 0x009A5950
		public string GetConnectionXML()
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			string text = "<XML id='MSOConnections'>";
			string text2 = "</XML>";
			bool flag = false;
			xmlTextWriter.WriteStartElement("Connections");
			foreach (object obj in this._v2Connections)
			{
				Connection connection = (Connection)obj;
				if (connection.WillRunAt == ConnectionRunAt.Client)
				{
					xmlTextWriter.WriteStartElement("Connection");
					xmlTextWriter.WriteAttributeString("ProviderIntName", this.GetClientName(connection.Provider, connection.ProviderProps.InterfaceName));
					xmlTextWriter.WriteAttributeString("ProviderObject", this.GetClientName(connection.Provider, connection.ProviderProps.InterfaceClientReference));
					xmlTextWriter.WriteAttributeString("ConsumerIntName", this.GetClientName(connection.Consumer, connection.ConsumerProps.InterfaceName));
					xmlTextWriter.WriteAttributeString("ConsumerObject", this.GetClientName(connection.Consumer, connection.ConsumerProps.InterfaceClientReference));
					xmlTextWriter.WriteFullEndElement();
					flag = true;
				}
			}
			xmlTextWriter.WriteFullEndElement();
			if (!flag)
			{
				return string.Empty;
			}
			return text + stringWriter.ToString() + text2;
		}

		// Token: 0x0601C527 RID: 116007 RVA: 0x009A78AC File Offset: 0x009A5AAC
		public void RegisterClientTransformScript(ref ScriptBuilder scriptBuilder)
		{
			string text = string.Empty;
			int num = 0;
			foreach (object obj in this._v2Connections)
			{
				Connection connection = (Connection)obj;
				if (connection.WillRunAt == ConnectionRunAt.Client && connection.XformConnection != null && connection.IsProviderXform)
				{
					ITransformer transformer = (ITransformer)connection.Provider;
					transformer.Qualifier = num;
					num++;
					text = transformer.GetClientSideRegisterScript();
					if (!string.IsNullOrEmpty(text))
					{
						text = this.ReplaceTransformTokens(text, transformer.Qualifier);
						scriptBuilder.AddStatement(text);
					}
				}
			}
			if (scriptBuilder.IncludeScriptTags)
			{
				this._manager.Page.ClientScript.RegisterStartupScript(typeof(ConnectionRuntime), "MSOTransformScriptBlock", scriptBuilder.ScriptText);
				return;
			}
			ScriptManager.RegisterStartupScript(this._manager.Page, typeof(ConnectionRuntime), "MSOTransformScriptBlock", scriptBuilder.ScriptText, true);
		}

		// Token: 0x0601C528 RID: 116008 RVA: 0x009A79C0 File Offset: 0x009A5BC0
		private string ReplaceTransformTokens(string inputString, int qualifier)
		{
			return inputString.Replace("_TQ_", "TQ" + qualifier);
		}

		// Token: 0x0601C529 RID: 116009 RVA: 0x009A79EC File Offset: 0x009A5BEC
		private string GetClientName(IConnector connector, string interfaceName)
		{
			if (connector is WebPartConnector)
			{
				WebPart webPart = ((WebPartConnector)connector).WebPart;
				string text = ((this._manager != null) ? SPWebPartManager.ReplaceTokens(this._manager.GetHttpContext(), this._manager.Web, webPart, interfaceName) : interfaceName);
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			else
			{
				if (connector is ITransformer)
				{
					return this.ReplaceTransformTokens(interfaceName, ((ITransformer)connector).Qualifier);
				}
				if (connector is ICrossPageConnector)
				{
					return interfaceName;
				}
				return interfaceName;
			}
		}

		// Token: 0x040178FE RID: 96510
		internal const string _ConnectionsXMLID = "MSOConnections";

		// Token: 0x040178FF RID: 96511
		private SPWebPartManager _manager;

		// Token: 0x04017900 RID: 96512
		private ArrayList _v2Connections;

		// Token: 0x04017901 RID: 96513
		private ArrayList _spConnections;

		// Token: 0x04017902 RID: 96514
		private HybridDictionary _addedConnectionsForConnectionAgent;

		// Token: 0x04017903 RID: 96515
		private ArrayList _connectedParts;

		// Token: 0x04017904 RID: 96516
		private Hashtable _webPartConnections;

		// Token: 0x04017905 RID: 96517
		private Hashtable _webPartSPConnections;

		// Token: 0x04017906 RID: 96518
		private Hashtable _ignoredCrossPageConnections;

		// Token: 0x04017907 RID: 96519
		private ArrayList _connectionChains;

		// Token: 0x0401790A RID: 96522
		private int _maxChainLength;

		// Token: 0x0401790B RID: 96523
		private int _crossPageQualifier;

		// Token: 0x0401790C RID: 96524
		private bool _disableAllParts = true;

		// Token: 0x0401790D RID: 96525
		private ArrayList _connectionWebParts;

		// Token: 0x0401790E RID: 96526
		private bool _inFrontPage;

		// Token: 0x0401790F RID: 96527
		private bool _loadConnectionsCalled;

		// Token: 0x04017910 RID: 96528
		private bool _inWebServiceCrossPage;
	}
}
