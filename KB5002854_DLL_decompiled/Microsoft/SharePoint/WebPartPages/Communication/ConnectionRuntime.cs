using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages.Communication;

internal class ConnectionRuntime
{
	internal const string _ConnectionsXMLID = "MSOConnections";

	private SPWebPartManager _manager;

	private ArrayList _v2Connections;

	private ArrayList _spConnections;

	private HybridDictionary _addedConnectionsForConnectionAgent;

	private ArrayList _connectedParts;

	private Hashtable _webPartConnections;

	private Hashtable _webPartSPConnections;

	private Hashtable _ignoredCrossPageConnections;

	private ArrayList _connectionChains;

	private int _maxChainLength;

	private int _crossPageQualifier;

	private bool _disableAllParts = true;

	private ArrayList _connectionWebParts;

	private bool _inFrontPage;

	private bool _loadConnectionsCalled;

	private bool _inWebServiceCrossPage;

	public ArrayList V2Connections => _v2Connections;

	public int MaxChainLength => _maxChainLength;

	internal int CrossPageQualifier => _crossPageQualifier++;

	internal ArrayList ConnectionWebParts => _connectionWebParts;

	private event PartCommunicationPhase PartCommunicationInit;

	private event PartCommunicationPhase PartCommunicationMain;

	public ConnectionRuntime(SPWebPartManager manager)
	{
		ULS.ShipAssertTag(943274091u, ULSCat.msoulscat_WSS_WebParts, manager != null, "Connections object initialized with a null manager... why?");
		_manager = manager;
		_connectionWebParts = new ArrayList(_manager.ConnectionWebParts);
	}

	public ConnectionRuntime(SPWebPartManager targetManager, ArrayList targetWebParts, bool inFrontPage, bool inWebServiceCrossPage)
	{
		ULS.ShipAssertTag(943274093u, ULSCat.msoulscat_WSS_WebParts, targetWebParts != null, "Connections object initialized with a null web parts array... why?");
		_manager = targetManager;
		_connectionWebParts = targetWebParts;
		_inFrontPage = inFrontPage;
		_inWebServiceCrossPage = inWebServiceCrossPage;
	}

	public void LoadConnections()
	{
		_connectedParts = new ArrayList();
		_v2Connections = new ArrayList();
		_spConnections = new ArrayList();
		_connectionChains = new ArrayList();
		ReadConnections();
		_disableAllParts = false;
		DetermineConnectionRunAt();
		_loadConnectionsCalled = true;
	}

	public void StartPartCommunication(bool connectionsLoaded)
	{
		ULS.ShipAssertTag(943274094u, ULSCat.msoulscat_WSS_WebParts, _manager != null, "Connections object initialized with a null manager... why?");
		if (!connectionsLoaded || ConnectionDesigner.IsConnectionsButtonClicked(_manager.Page))
		{
			LoadConnections();
		}
		ConnectAllInterfaces();
	}

	public void FirePartCommunicationInit()
	{
		if (this.PartCommunicationInit != null)
		{
			this.PartCommunicationInit();
		}
	}

	public void FirePartCommunicationMain()
	{
		if (this.PartCommunicationMain != null)
		{
			this.PartCommunicationMain();
		}
	}

	public void EndPartCommunication()
	{
		foreach (Connection v2Connection in _v2Connections)
		{
			DisconnectEvents(v2Connection);
		}
	}

	internal static ITransformer GetV2NeededTransformer(Connection conn)
	{
		string interfaceTypeName = conn.ConsumerProps.InterfaceTypeName;
		string interfaceTypeName2 = conn.ProviderProps.InterfaceTypeName;
		Type baseType = conn.ConsumerProps.BaseType;
		Type baseType2 = conn.ProviderProps.BaseType;
		string xformInfo = conn.XformInfo;
		ITransformer result = null;
		bool flag = false;
		if (!IsV2SupportedInterface(baseType))
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationUnsupportedInterface", conn.ConsumerTitle, interfaceTypeName));
		}
		if (!IsV2SupportedInterface(baseType2))
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationUnsupportedInterface", conn.ProviderTitle, interfaceTypeName2));
		}
		if (!string.IsNullOrEmpty(xformInfo) || !IsMatchingInterfaces(baseType, baseType2))
		{
			if (baseType2 == typeof(IV2Row) && !string.IsNullOrEmpty(xformInfo))
			{
				if (baseType == typeof(IV2Cell))
				{
					result = new RowCellTransform(xformInfo);
				}
				else if (baseType == typeof(IV2Filter))
				{
					result = new RowFilterTransform(xformInfo);
				}
				else if (baseType == typeof(IV2ParametersIn))
				{
					result = new RowParametersInTransform(xformInfo);
				}
				else
				{
					flag = true;
				}
			}
			else if (baseType2 == typeof(IV2ParametersOut) && baseType == typeof(IV2ParametersIn) && !string.IsNullOrEmpty(xformInfo))
			{
				result = new ParametersOutParametersInTransform(xformInfo);
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				if (conn.IsCrossPageConnection)
				{
					throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationTransformerNotFoundCrossPageEror", conn.IsConsumerCrossPage ? conn.ProviderTitle : conn.ConsumerTitle));
				}
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationTransformerNotFoundError", conn.ConsumerTitle, conn.ProviderTitle));
			}
		}
		return result;
	}

	internal static bool IsMatchingInterfaces(Type consumerInterfaceType, Type providerInterfaceType)
	{
		if (consumerInterfaceType == providerInterfaceType)
		{
			return true;
		}
		if (providerInterfaceType == typeof(IV2Cell) && consumerInterfaceType == typeof(IWebPartField))
		{
			return true;
		}
		if (providerInterfaceType == typeof(IV2Row) && consumerInterfaceType == typeof(IWebPartRow))
		{
			return true;
		}
		if (providerInterfaceType == typeof(IV2List) && consumerInterfaceType == typeof(IWebPartTable))
		{
			return true;
		}
		if ((providerInterfaceType == typeof(IV2Filter) || providerInterfaceType == typeof(IV2ParametersIn) || providerInterfaceType == typeof(IV2ParametersOut)) && consumerInterfaceType == typeof(IWebPartParameters))
		{
			return true;
		}
		if (providerInterfaceType == typeof(IWebPartField) && consumerInterfaceType == typeof(IV2Cell))
		{
			return true;
		}
		if (providerInterfaceType == typeof(IWebPartRow) && consumerInterfaceType == typeof(IV2Row))
		{
			return true;
		}
		if (providerInterfaceType == typeof(IWebPartTable) && consumerInterfaceType == typeof(IV2List))
		{
			return true;
		}
		if (providerInterfaceType == typeof(IWebPartParameters) && (consumerInterfaceType == typeof(IV2Filter) || consumerInterfaceType == typeof(IV2ParametersIn) || consumerInterfaceType == typeof(IV2ParametersOut)))
		{
			return true;
		}
		return false;
	}

	public bool IsConnected(string consumerInterfaceName, string providerInterfaceName, System.Web.UI.WebControls.WebParts.WebPart consumer, System.Web.UI.WebControls.WebParts.WebPart provider)
	{
		if (string.IsNullOrEmpty(consumerInterfaceName) || string.IsNullOrEmpty(providerInterfaceName) || consumer == null || provider == null)
		{
			return false;
		}
		WebPart webPart = consumer as WebPart;
		WebPart webPart2 = provider as WebPart;
		if (webPart != null && webPart2 != null && _webPartConnections.Contains(webPart.Connector))
		{
			foreach (Connection item in (ArrayList)_webPartConnections[webPart.Connector])
			{
				if (item.ReplaceProviderInterfaceName != null && item.ReplaceConsumerInterfaceName != null && item.ReplaceProviderInterfaceGroupName != null && item.ReplaceConsumerInterfaceGroupName != null && item.ReplaceProvider != null && item.ReplaceConsumer != null && item.ReplaceProviderInterfaceName.Equals(providerInterfaceName) && item.ReplaceConsumerInterfaceName.Equals(consumerInterfaceName) && item.ReplaceProviderInterfaceGroupName.Equals(providerInterfaceName) && item.ReplaceConsumerInterfaceGroupName.Equals(consumerInterfaceName) && item.ReplaceProvider.Equals(webPart2.Connector) && item.ReplaceConsumer.Equals(webPart.Connector))
				{
					return true;
				}
			}
		}
		SPWebPartConnection sPConnection = _manager.GetSPConnection(provider.ID, providerInterfaceName, consumer.ID, consumerInterfaceName);
		if (sPConnection != null && !_manager.SPConnectionDeleted(sPConnection))
		{
			return true;
		}
		return false;
	}

	public bool IsProviderSideConnection(System.Web.UI.WebControls.WebParts.WebPart source, System.Web.UI.WebControls.WebParts.WebPart target)
	{
		WebPart webPart = source as WebPart;
		WebPart webPart2 = target as WebPart;
		if (webPart != null && webPart2 != null && _webPartConnections.Contains(webPart.Connector))
		{
			ArrayList arrayList = _webPartConnections[webPart.Connector] as ArrayList;
			foreach (Connection item in arrayList)
			{
				if (item.ReplaceProvider != null && item.ReplaceConsumer != null && ((item.ReplaceProvider.Equals(webPart.Connector) && item.ReplaceConsumer.Equals(webPart2.Connector)) || (item.ReplaceProvider.Equals(webPart2.Connector) && item.ReplaceConsumer.Equals(webPart.Connector))))
				{
					return item.IsProviderSideConnection;
				}
			}
		}
		foreach (SPWebPartConnection sPWebPartConnection in _manager.SPWebPartConnections)
		{
			if (sPWebPartConnection.Provider != null && sPWebPartConnection.Consumer != null && ((sPWebPartConnection.Provider.Equals(source) && sPWebPartConnection.Consumer.Equals(target)) || (sPWebPartConnection.Provider.Equals(target) && sPWebPartConnection.Consumer.Equals(source))))
			{
				return sPWebPartConnection.IsConsumerCrossPageProxy;
			}
		}
		return false;
	}

	public string GetXformInfo(InterfaceProperties cProps, InterfaceProperties pProps, System.Web.UI.WebControls.WebParts.WebPart consumer, System.Web.UI.WebControls.WebParts.WebPart provider)
	{
		if (_manager.IsV2Interface(provider, pProps.InterfaceName) && _manager.IsV2Interface(consumer, cProps.InterfaceName))
		{
			WebPart webPart = consumer as WebPart;
			WebPart webPart2 = provider as WebPart;
			if (_webPartConnections.Contains(webPart.Connector))
			{
				foreach (Connection item in (ArrayList)_webPartConnections[webPart.Connector])
				{
					if (item.ReplaceProviderInterfaceName != null && item.ReplaceConsumerInterfaceName != null && item.ReplaceProvider != null && item.ReplaceConsumer != null && item.ReplaceProviderInterfaceName.Equals(pProps.InterfaceName) && item.ReplaceConsumerInterfaceName.Equals(cProps.InterfaceName) && item.ReplaceProvider.Equals(webPart2.Connector) && item.ReplaceConsumer.Equals(webPart.Connector))
					{
						return item.XformInfo;
					}
				}
			}
		}
		else
		{
			SPWebPartConnection sPConnection = _manager.GetSPConnection(provider.ID, pProps.InterfaceName, consumer.ID, cProps.InterfaceName);
			if (sPConnection != null && !_manager.SPConnectionDeleted(sPConnection))
			{
				return _manager.GetSerializedConfig(sPConnection.Transformer);
			}
		}
		return string.Empty;
	}

	internal ConnectionRunAt GetChainRunAt(System.Web.UI.WebControls.WebParts.WebPart part)
	{
		ConnectionRunAt connectionRunAt = ConnectionRunAt.None;
		if (!(part is WebPart webPart))
		{
			return ConnectionRunAt.Server;
		}
		foreach (ArrayList connectionChain in _connectionChains)
		{
			foreach (Connection item in connectionChain)
			{
				if (item.ReplaceConsumer != null && item.ReplaceProvider != null && (item.ReplaceConsumer.Equals(webPart.Connector) || item.ReplaceProvider.Equals(webPart.Connector)))
				{
					if (connectionRunAt == ConnectionRunAt.None)
					{
						connectionRunAt = item.DesignTimeWillRunAt;
					}
					else if (connectionRunAt != item.DesignTimeWillRunAt)
					{
						return ConnectionRunAt.None;
					}
				}
			}
		}
		return connectionRunAt;
	}

	public bool HasCrossPageConnection(InterfaceProperties iProps, System.Web.UI.WebControls.WebParts.WebPart part, string groupName)
	{
		if (part is WebPart webPart)
		{
			if (_webPartConnections.Contains(webPart.Connector))
			{
				foreach (Connection item in (ArrayList)_webPartConnections[webPart.Connector])
				{
					if (item.ReplaceProvider != null && item.ReplaceConsumer != null && (((item.ReplaceProvider is CrossPageSource || item.ReplaceProvider is CrossPageTarget || item.IsProviderCrossPageDesign) && item.ConsumerInterfaceName == iProps.InterfaceName && item.ConsumerInterfaceGroupName == groupName) || ((item.ReplaceConsumer is CrossPageTarget || item.ReplaceConsumer is CrossPageSource || item.IsConsumerCrossPageDesign) && item.ProviderInterfaceName == iProps.InterfaceName && item.ProviderInterfaceGroupName == groupName)))
					{
						return true;
					}
				}
			}
			if (_ignoredCrossPageConnections.Contains(webPart))
			{
				foreach (string item2 in (ArrayList)_ignoredCrossPageConnections[webPart])
				{
					string[] array = null;
					if (item2 != null || item2.Length > 0)
					{
						array = item2.Split(new char[1] { ',' }, 10);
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
		foreach (SPWebPartConnection sPWebPartConnection3 in _manager.SPWebPartConnections)
		{
			if (sPWebPartConnection3.IsCrossPage && !sPWebPartConnection3.IsCrossPageDisabled && !_manager.SPConnectionDeleted(sPWebPartConnection3) && ((sPWebPartConnection3.ProviderID == part.ID && sPWebPartConnection3.ProviderConnectionPointID == iProps.InterfaceName && sPWebPartConnection3.ProviderConnectionPointID == groupName) || (sPWebPartConnection3.ConsumerID == part.ID && sPWebPartConnection3.ConsumerConnectionPointID == iProps.InterfaceName && sPWebPartConnection3.ConsumerConnectionPointID == groupName)))
			{
				return true;
			}
		}
		foreach (SPWebPartConnection sPIgnoredCrossPageConnection in _manager.SPIgnoredCrossPageConnections)
		{
			if (sPIgnoredCrossPageConnection.IsCrossPage && sPIgnoredCrossPageConnection.IsCrossPageDisabled && !_manager.SPConnectionDeleted(sPIgnoredCrossPageConnection) && ((sPIgnoredCrossPageConnection.ProviderID == part.ID && sPIgnoredCrossPageConnection.ProviderConnectionPointID == iProps.InterfaceName && sPIgnoredCrossPageConnection.ProviderConnectionPointID == groupName) || (sPIgnoredCrossPageConnection.ConsumerID == part.ID && sPIgnoredCrossPageConnection.ConsumerConnectionPointID == iProps.InterfaceName && sPIgnoredCrossPageConnection.ConsumerConnectionPointID == groupName)))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsRunAtMatch(ConnectionRunAt aRunAt, ConnectionRunAt bRunAt)
	{
		if (aRunAt != ConnectionRunAt.None && bRunAt != ConnectionRunAt.None && (aRunAt != ConnectionRunAt.Client || bRunAt != ConnectionRunAt.Server) && (aRunAt != ConnectionRunAt.Server || bRunAt != ConnectionRunAt.Client))
		{
			return true;
		}
		return false;
	}

	public static bool IsV2SupportedInterface(Type baseInterfaceType)
	{
		if (!(baseInterfaceType == typeof(IV2Row)) && !(baseInterfaceType == typeof(IV2Cell)) && !(baseInterfaceType == typeof(IV2List)) && !(baseInterfaceType == typeof(IV2Filter)) && !(baseInterfaceType == typeof(IV2ParametersIn)))
		{
			return baseInterfaceType == typeof(IV2ParametersOut);
		}
		return true;
	}

	private void AddConnection(Connection conn)
	{
		IConnector provider = conn.Provider;
		IConnector consumer = conn.Consumer;
		ITransformer v2NeededTransformer = GetV2NeededTransformer(conn);
		if (v2NeededTransformer != null)
		{
			Connection connection = new Connection(this, v2NeededTransformer, provider, v2NeededTransformer.ConsumerInterfaceName, conn.ProviderProps.InterfaceName, v2NeededTransformer.ConsumerInterfaceName, conn.ProviderInterfaceGroupName, conn.XformInfo, conn.CrossPageConnectionID, conn.CrossPageUrl, conn.CrossPageInitArgs, null, providerXform: false, conn.IsProviderSideConnection, _manager, conn.StorageWebPart);
			Connection connection2 = (connection.XformConnection = new Connection(this, consumer, v2NeededTransformer, conn.ConsumerProps.InterfaceName, v2NeededTransformer.ProviderInterfaceName, conn.ConsumerInterfaceGroupName, v2NeededTransformer.ProviderInterfaceName, conn.XformInfo, conn.CrossPageConnectionID, conn.CrossPageUrl, conn.CrossPageInitArgs, connection, providerXform: true, conn.IsProviderSideConnection, _manager, conn.StorageWebPart));
			if (!connection2.ConnectionFailed && !connection.ConnectionFailed)
			{
				_v2Connections.Add(connection2);
				_v2Connections.Add(connection);
				AddWebPartConnections(connection.Consumer, connection);
				AddWebPartConnections(connection.Provider, connection);
				AddWebPartConnections(connection2.Consumer, connection2);
				AddWebPartConnections(connection2.Provider, connection2);
			}
		}
		else
		{
			_v2Connections.Add(conn);
			AddWebPartConnections(conn.Consumer, conn);
			AddWebPartConnections(conn.Provider, conn);
		}
	}

	private void AddSPConnection(SPWebPartConnection spConnection)
	{
		Connection connection = null;
		IConnector connector = null;
		IConnector connector2 = null;
		ConnectionAgent connectionAgent = null;
		bool flag = false;
		if (spConnection.IsProviderV2Interface && spConnection.IsConsumerV2Interface)
		{
			connector = ((WebPart)spConnection.Provider).Connector;
			connector2 = ((WebPart)spConnection.Consumer).Connector;
			connection = new Connection(this, connector2, connector, spConnection.ConsumerConnectionPointID, spConnection.ProviderConnectionPointID, spConnection.ConsumerConnectionPointID, spConnection.ProviderConnectionPointID, null, spConnection.CrossPageConnectionID, (spConnection.TargetPageUrl.Length > 0) ? spConnection.TargetPageUrl : spConnection.SourcePageUrl, spConnection.CrossPageSchema, null, providerXform: false, isProviderSideConnection: false, _manager, null);
			AddConnection(connection);
			return;
		}
		if (spConnection.IsProviderV2Interface && spConnection.IsConsumerAspInterface)
		{
			connectionAgent = spConnection.ConnectionAgent;
			flag = true;
			connector = ((WebPart)spConnection.Provider).Connector;
			connector2 = (IConnector)connectionAgent;
			if (_addedConnectionsForConnectionAgent.Contains(connectionAgent))
			{
				_spConnections.Add(spConnection);
				AddWebPartSPConnections(connector2, spConnection);
				AddWebPartSPConnections(connector, spConnection);
				return;
			}
			_addedConnectionsForConnectionAgent[connectionAgent] = true;
		}
		else
		{
			if (!spConnection.IsProviderAspInterface || !spConnection.IsConsumerV2Interface)
			{
				if (spConnection.IsProviderAspInterface)
				{
					_ = spConnection.IsConsumerAspInterface;
				}
				return;
			}
			connectionAgent = spConnection.ConnectionAgent;
			flag = false;
			connector = (IConnector)spConnection.ConnectionAgent;
			connector2 = ((WebPart)spConnection.Consumer).Connector;
			if (_addedConnectionsForConnectionAgent.Contains(connectionAgent))
			{
				_spConnections.Add(spConnection);
				AddWebPartSPConnections(connector2, spConnection);
				AddWebPartSPConnections(connector, spConnection);
				return;
			}
			_addedConnectionsForConnectionAgent[connectionAgent] = true;
		}
		connection = new Connection(this, connector2, connector, spConnection.ConsumerConnectionPointID, spConnection.ProviderConnectionPointID, spConnection.ConsumerConnectionPointID, spConnection.ProviderConnectionPointID, null, spConnection.CrossPageConnectionID, (spConnection.TargetPageUrl.Length > 0) ? spConnection.TargetPageUrl : spConnection.SourcePageUrl, spConnection.CrossPageSchema, null, providerXform: false, isProviderSideConnection: false, _manager, null);
		connection.ConnectionAgent = connectionAgent;
		connection.IsConnectionAgentProvider = flag;
		connection.SPWebPartConnections.Add(spConnection);
		spConnection.V2Connection = connection;
		_v2Connections.Add(connection);
		AddWebPartConnections(connector2, connection);
		AddWebPartConnections(connector, connection);
		_spConnections.Add(spConnection);
		AddWebPartSPConnections(connector2, spConnection);
		AddWebPartSPConnections(connector, spConnection);
	}

	private void AddWebPartConnections(IConnector connector, Connection conn)
	{
		ArrayList arrayList = null;
		if (!_webPartConnections.Contains(connector))
		{
			arrayList = new ArrayList();
			_webPartConnections.Add(connector, arrayList);
		}
		else
		{
			arrayList = (ArrayList)_webPartConnections[connector];
		}
		arrayList.Add(conn);
	}

	private void AddWebPartSPConnections(IConnector connector, SPWebPartConnection spConnection)
	{
		ArrayList arrayList = null;
		if (!_webPartSPConnections.Contains(connector))
		{
			arrayList = new ArrayList();
			_webPartSPConnections.Add(connector, arrayList);
		}
		else
		{
			arrayList = (ArrayList)_webPartSPConnections[connector];
		}
		arrayList.Add(spConnection);
	}

	private void AddIgnoredCrossPageConnections(System.Web.UI.WebControls.WebParts.WebPart wp, string conn)
	{
		ArrayList arrayList = null;
		if (!_ignoredCrossPageConnections.Contains(wp))
		{
			arrayList = new ArrayList();
			_ignoredCrossPageConnections.Add(wp, arrayList);
		}
		else
		{
			arrayList = (ArrayList)_ignoredCrossPageConnections[wp];
		}
		arrayList.Add(conn);
	}

	private void ReadConnections()
	{
		_webPartConnections = new Hashtable();
		_webPartSPConnections = new Hashtable();
		_ignoredCrossPageConnections = new Hashtable();
		_connectionChains = new ArrayList();
		Hashtable hashtable = null;
		ArrayList arrayList = null;
		foreach (System.Web.UI.WebControls.WebParts.WebPart connectionWebPart in _connectionWebParts)
		{
			if (!(connectionWebPart is WebPart webPart2) || connectionWebPart.IsClosed || webPart2.Connections == null || webPart2.Connections.Length <= 0)
			{
				continue;
			}
			string[] array = webPart2.Connections.Split(';');
			string[] array2 = array;
			foreach (string text in array2)
			{
				Connection connection = null;
				try
				{
					connection = new Connection(text, _manager, _inFrontPage, this, connectionWebPart, connectionWebPart, _inWebServiceCrossPage);
					if (connection.ConnectionFailed)
					{
						continue;
					}
				}
				catch (IgnoreCrossPageConnectionException)
				{
					if ((_manager != null && _manager.ConnectionDesigner != null) || _inFrontPage)
					{
						AddIgnoredCrossPageConnections(connectionWebPart, text);
					}
					continue;
				}
				AddConnection(connection);
			}
		}
		if (_manager != null)
		{
			SPWebPartConnectionCollection sPWebPartConnections = _manager.SPWebPartConnections;
			if (sPWebPartConnections != null && sPWebPartConnections.Count > 0)
			{
				_addedConnectionsForConnectionAgent = new HybridDictionary();
				foreach (SPWebPartConnection sPWebPartConnection in _manager.SPWebPartConnections)
				{
					if (sPWebPartConnection.IsProviderV2Interface || sPWebPartConnection.IsConsumerV2Interface)
					{
						AddSPConnection(sPWebPartConnection);
					}
				}
			}
		}
		hashtable = new Hashtable();
		foreach (System.Web.UI.WebControls.WebParts.WebPart connectionWebPart2 in _connectionWebParts)
		{
			if (connectionWebPart2 is WebPart webPart4 && !connectionWebPart2.IsClosed && !hashtable.Contains(webPart4.Connector))
			{
				arrayList = new ArrayList();
				FormConnectionChainRecursive(webPart4.Connector, arrayList, hashtable);
				if (arrayList.Count > 0)
				{
					_connectionChains.Add(arrayList);
				}
			}
		}
	}

	private void FormConnectionChainRecursive(IConnector connector, ArrayList chain, Hashtable visited)
	{
		if (visited.Contains(connector))
		{
			return;
		}
		visited.Add(connector, connector);
		if (!_webPartConnections.Contains(connector) || !(_webPartConnections[connector] is ArrayList arrayList))
		{
			return;
		}
		foreach (Connection item in arrayList)
		{
			if (item.Consumer == connector)
			{
				item.ConnectionChain = chain;
				FormConnectionChainRecursive(item.Provider, chain, visited);
			}
			else
			{
				FormConnectionChainRecursive(item.Consumer, chain, visited);
			}
		}
	}

	private void DetermineConnectionRunAt()
	{
		bool flag = true;
		bool flag2 = true;
		bool flag3 = true;
		_maxChainLength = 0;
		ULS.ShipAssertTag(943274098u, ULSCat.msoulscat_WSS_WebParts, _connectionChains != null, "why is our list of connection chains not initialized?");
		foreach (ArrayList connectionChain in _connectionChains)
		{
			ArrayList arrayList2 = new ArrayList();
			flag = _inFrontPage || _manager.IE50UpRender;
			flag2 = true;
			flag3 = true;
			foreach (Connection item in connectionChain)
			{
				flag = flag && CanRunOnClient(item);
				flag2 = flag2 && CanRunOnServer(item);
				flag3 = flag3 && CanRunOnServerAndClient(item);
				if (!(item.Provider is ITransformer) && !arrayList2.Contains(item.Provider))
				{
					arrayList2.Add(item.Provider);
				}
				if (!(item.Consumer is ITransformer) && !arrayList2.Contains(item.Consumer))
				{
					arrayList2.Add(item.Consumer);
				}
			}
			if (flag)
			{
				SetConnectionChainRunAt(ConnectionRunAt.Client, connectionChain);
			}
			else if (flag2)
			{
				SetConnectionChainRunAt(ConnectionRunAt.Server, connectionChain);
			}
			if (((_manager != null && _manager.InDesignMode) || _inFrontPage) && flag3)
			{
				SetConnectionChainDesignTimeRunAt(ConnectionRunAt.ServerAndClient, connectionChain);
			}
			if (flag || flag2)
			{
				if (arrayList2.Count > _maxChainLength)
				{
					_maxChainLength = arrayList2.Count;
				}
			}
			else if (!_inFrontPage && (!ConnectionDesigner.IsConnectionsButtonClicked(_manager.Page) || (ConnectionDesigner.IsConnectionsButtonClicked(_manager.Page) && _loadConnectionsCalled)))
			{
				DisableConnectionChain(connectionChain, WebPartPageResource.GetString("CommunicationCannotRunAt"));
			}
		}
	}

	private void SetConnectionChainRunAt(ConnectionRunAt runAt, ArrayList chain)
	{
		foreach (Connection item in chain)
		{
			item.WillRunAt = runAt;
			item.DesignTimeWillRunAt = runAt;
			if (item.XformConnection != null)
			{
				if (item.IsProviderXform)
				{
					((ITransformer)item.Provider).RunAt = runAt;
				}
				else
				{
					((ITransformer)item.Consumer).RunAt = runAt;
				}
			}
		}
	}

	private void SetConnectionChainDesignTimeRunAt(ConnectionRunAt runAt, ArrayList chain)
	{
		foreach (Connection item in chain)
		{
			item.DesignTimeWillRunAt = runAt;
		}
	}

	internal void DisableAllConnections(string errorString)
	{
		if (_v2Connections != null)
		{
			foreach (Connection v2Connection in _v2Connections)
			{
				v2Connection.DisableConnection(errorString, disableConsumerOnly: false);
			}
		}
		if (!_disableAllParts)
		{
			return;
		}
		foreach (System.Web.UI.WebControls.WebParts.WebPart connectionWebPart in _manager.ConnectionWebParts)
		{
			if (connectionWebPart is WebPart)
			{
				((WebPart)connectionWebPart).ConnectionFailed = true;
			}
			_manager.SetConnectErrorMessageInternal(connectionWebPart, errorString);
		}
		if (_v2Connections == null || _v2Connections.Count == 0)
		{
			_manager.ConnectionError = errorString;
		}
	}

	private void DisableConnectionChain(ArrayList chain, string errorString)
	{
		foreach (Connection item in chain)
		{
			item.DisableConnection(errorString, disableConsumerOnly: true);
		}
	}

	private bool CanRunOnClient(Connection conn)
	{
		if (conn.ProviderProps.RunAtOptions == ConnectionRunAt.None || conn.ProviderProps.RunAtOptions == ConnectionRunAt.Server || conn.ConsumerProps.RunAtOptions == ConnectionRunAt.None || conn.ConsumerProps.RunAtOptions == ConnectionRunAt.Server)
		{
			return false;
		}
		ConnectionRunAt connectionRunAt = conn.Provider.CanRunAt();
		ConnectionRunAt connectionRunAt2 = conn.Consumer.CanRunAt();
		if ((connectionRunAt == ConnectionRunAt.Client || connectionRunAt == ConnectionRunAt.ServerAndClient) && (connectionRunAt2 == ConnectionRunAt.Client || connectionRunAt2 == ConnectionRunAt.ServerAndClient))
		{
			return true;
		}
		return false;
	}

	private bool CanRunOnServer(Connection conn)
	{
		if (conn.ProviderProps.RunAtOptions == ConnectionRunAt.None || conn.ProviderProps.RunAtOptions == ConnectionRunAt.Client || conn.ConsumerProps.RunAtOptions == ConnectionRunAt.None || conn.ConsumerProps.RunAtOptions == ConnectionRunAt.Client)
		{
			return false;
		}
		ConnectionRunAt connectionRunAt = conn.Provider.CanRunAt();
		ConnectionRunAt connectionRunAt2 = conn.Consumer.CanRunAt();
		if ((connectionRunAt == ConnectionRunAt.Server || connectionRunAt == ConnectionRunAt.ServerAndClient) && (connectionRunAt2 == ConnectionRunAt.Server || connectionRunAt2 == ConnectionRunAt.ServerAndClient))
		{
			return true;
		}
		return false;
	}

	private bool CanRunOnServerAndClient(Connection conn)
	{
		if (conn.ProviderProps.RunAtOptions == ConnectionRunAt.None || conn.ProviderProps.RunAtOptions == ConnectionRunAt.Client || conn.ConsumerProps.RunAtOptions == ConnectionRunAt.None || conn.ConsumerProps.RunAtOptions == ConnectionRunAt.Client || conn.ProviderProps.RunAtOptions == ConnectionRunAt.Server || conn.ConsumerProps.RunAtOptions == ConnectionRunAt.Server)
		{
			return false;
		}
		ConnectionRunAt connectionRunAt = conn.Provider.CanRunAt();
		ConnectionRunAt connectionRunAt2 = conn.Consumer.CanRunAt();
		if (connectionRunAt == ConnectionRunAt.ServerAndClient && connectionRunAt2 == ConnectionRunAt.ServerAndClient)
		{
			return true;
		}
		return false;
	}

	private void ConnectAllInterfaces()
	{
		object obj = null;
		object obj2 = null;
		IConnector connector = null;
		IConnector connector2 = null;
		InterfaceProperties interfaceProperties = null;
		InterfaceProperties interfaceProperties2 = null;
		foreach (Connection v2Connection in _v2Connections)
		{
			connector = v2Connection.Provider;
			connector2 = v2Connection.Consumer;
			ULS.ShipAssertTag(943274102u, ULSCat.msoulscat_WSS_WebParts, connector != null && connector2 != null, "How did we get a connection without IConnectors on both sides?");
			interfaceProperties = v2Connection.ProviderProps;
			interfaceProperties2 = v2Connection.ConsumerProps;
			if (!CheckMaxConnections(interfaceProperties, interfaceProperties2, v2Connection))
			{
				continue;
			}
			if (v2Connection.WillRunAt == ConnectionRunAt.Server)
			{
				obj = interfaceProperties.InterfaceObject;
				obj2 = interfaceProperties2.InterfaceObject;
				if (obj == null)
				{
					DisableConnectionChain(v2Connection.ConnectionChain, WebPartPageResource.GetString("CommunicationCouldNotFindInterfaceObjectError", interfaceProperties.InterfaceName, v2Connection.ProviderTitle, interfaceProperties.InterfaceTypeName));
				}
				else if (obj2 == null)
				{
					DisableConnectionChain(v2Connection.ConnectionChain, WebPartPageResource.GetString("CommunicationCouldNotFindInterfaceObjectError", interfaceProperties2.InterfaceName, v2Connection.ConsumerTitle, interfaceProperties2.InterfaceTypeName));
				}
				else
				{
					ConnectEvents(v2Connection, interfaceProperties.BaseType, obj2, obj);
				}
			}
			else if (v2Connection.WillRunAt == ConnectionRunAt.Client)
			{
				if (interfaceProperties.InterfaceClientReference == null || interfaceProperties.InterfaceClientReference.Length == 0)
				{
					DisableConnectionChain(v2Connection.ConnectionChain, WebPartPageResource.GetString("CommunicationInterfaceClientReferenceNullOrEmpty", v2Connection.ProviderTitle));
				}
				if (interfaceProperties2.InterfaceClientReference == null || interfaceProperties2.InterfaceClientReference.Length == 0)
				{
					DisableConnectionChain(v2Connection.ConnectionChain, WebPartPageResource.GetString("CommunicationInterfaceClientReferenceNullOrEmpty", v2Connection.ConsumerTitle));
				}
				if (v2Connection.Provider is WebPartConnector && interfaceProperties.InterfaceName.IndexOf(ReplacementTokens.MakeTokenString("WPQ")) == -1)
				{
					DisableConnectionChain(v2Connection.ConnectionChain, WebPartPageResource.GetString("CommunicationNoWPQInterfaceName", interfaceProperties.InterfaceName, v2Connection.ProviderTitle));
				}
				if (v2Connection.Consumer is WebPartConnector && interfaceProperties2.InterfaceName.IndexOf(ReplacementTokens.MakeTokenString("WPQ")) == -1)
				{
					DisableConnectionChain(v2Connection.ConnectionChain, WebPartPageResource.GetString("CommunicationNoWPQInterfaceName", interfaceProperties2.InterfaceName, v2Connection.ConsumerTitle));
				}
			}
		}
		foreach (Connection v2Connection2 in _v2Connections)
		{
			if (v2Connection2.WillRunAt == ConnectionRunAt.Server || v2Connection2.WillRunAt == ConnectionRunAt.Client)
			{
				v2Connection2.IsConnected = true;
				if (v2Connection2.XformConnection == null || v2Connection2.XformConnection.IsConnected)
				{
					FirePartCommunicationConnect(v2Connection2);
					HookUpPartCommunicationPhases(v2Connection2);
				}
			}
		}
	}

	private bool CheckMaxConnections(InterfaceProperties providerProps, InterfaceProperties consumerProps, Connection conn)
	{
		providerProps.ConnectionCount++;
		consumerProps.ConnectionCount++;
		if (providerProps.MaxConnections != -1 && providerProps.MaxConnections != 1)
		{
			DisableConnectionChain(conn.ConnectionChain, WebPartPageResource.GetString("CommunicationInvalidMaxConnectionProperty", providerProps.InterfaceName, conn.ProviderTitle));
			return false;
		}
		if (consumerProps.MaxConnections != -1 && consumerProps.MaxConnections != 1)
		{
			DisableConnectionChain(conn.ConnectionChain, WebPartPageResource.GetString("CommunicationInvalidMaxConnectionProperty", consumerProps.InterfaceName, conn.ConsumerTitle));
			return false;
		}
		if (providerProps.ConnectionCount > 1 && providerProps.MaxConnections != -1)
		{
			DisableConnectionChain(conn.ConnectionChain, WebPartPageResource.GetString("CommunicationMaxConnectionsExceeded", providerProps.InterfaceName, conn.ProviderTitle));
			return false;
		}
		if (consumerProps.ConnectionCount > 1 && consumerProps.MaxConnections != -1)
		{
			DisableConnectionChain(conn.ConnectionChain, WebPartPageResource.GetString("CommunicationMaxConnectionsExceeded", consumerProps.InterfaceName, conn.ConsumerTitle));
			return false;
		}
		return true;
	}

	private void HookUpPartCommunicationPhases(Connection conn)
	{
		if (conn.WillRunAt == ConnectionRunAt.Server)
		{
			IConnector connector = ((!(conn.Provider is ConnectionAgent)) ? ((IConnector)conn.ReplaceProvider) : conn.Provider);
			IConnector connector2 = ((!(conn.Consumer is ConnectionAgent)) ? ((IConnector)conn.ReplaceConsumer) : conn.Consumer);
			if (!_connectedParts.Contains(connector))
			{
				_connectedParts.Add(connector);
				PartCommunicationInit += connector.PartCommunicationInit;
				PartCommunicationMain += connector.PartCommunicationMain;
			}
			if (!_connectedParts.Contains(connector2))
			{
				_connectedParts.Add(connector2);
				PartCommunicationInit += connector2.PartCommunicationInit;
				PartCommunicationMain += connector2.PartCommunicationMain;
			}
		}
	}

	private void FirePartCommunicationConnect(Connection conn)
	{
		IConnector connector = (IConnector)conn.ReplaceProvider;
		string replaceProviderInterfaceName = conn.ReplaceProviderInterfaceName;
		WebPart connectedPart = null;
		if (connector != null && !(connector is ICrossPageConnector))
		{
			connectedPart = ((WebPartConnector)connector).WebPart;
		}
		IConnector connector2 = (IConnector)conn.ReplaceConsumer;
		string replaceConsumerInterfaceName = conn.ReplaceConsumerInterfaceName;
		WebPart connectedPart2 = null;
		if (connector2 != null && !(connector2 is ICrossPageConnector))
		{
			connectedPart2 = ((WebPartConnector)connector2).WebPart;
		}
		connector?.PartCommunicationConnect(replaceProviderInterfaceName, connectedPart2, replaceConsumerInterfaceName, conn.WillRunAt);
		connector2?.PartCommunicationConnect(replaceConsumerInterfaceName, connectedPart, replaceProviderInterfaceName, conn.WillRunAt);
	}

	internal static void DisconnectEvents(Connection conn)
	{
		if (conn == null || conn.ProviderProps == null || conn.ConsumerProps == null || !conn.IsConnected || conn.WillRunAt != ConnectionRunAt.Server || conn.ProviderProps.InterfaceObject == null || conn.ConsumerProps.InterfaceObject == null)
		{
			return;
		}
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
		DisableConnectionChain(conn.ConnectionChain, WebPartPageResource.GetString("CommunicationInvalidConnectionError", WebPart.GetEffectiveTitleUnencoded(conn.StorageWebPart)));
	}

	internal static System.Web.UI.WebControls.WebParts.WebPart FindWebPartByConnectionID(ArrayList webparts, string ID)
	{
		if (!string.IsNullOrEmpty(ID))
		{
			try
			{
				Guid guid = new Guid(ID);
				foreach (System.Web.UI.WebControls.WebParts.WebPart webpart in webparts)
				{
					if (webpart is WebPart && ((WebPart)webpart).ConnectionID == guid)
					{
						return webpart;
					}
				}
			}
			catch
			{
			}
		}
		return null;
	}

	internal static System.Web.UI.WebControls.WebParts.WebPart FindWebPartByID(ArrayList webparts, string ID)
	{
		foreach (System.Web.UI.WebControls.WebParts.WebPart webpart in webparts)
		{
			if (webpart.ID == ID)
			{
				return webpart;
			}
		}
		return null;
	}

	internal static System.Web.UI.WebControls.WebParts.WebPart FindWebPartByEitherID(ArrayList webparts, string ID)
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
		foreach (System.Web.UI.WebControls.WebParts.WebPart webpart in webparts)
		{
			if (webpart.ID == ID)
			{
				return webpart;
			}
			if (!flag && WSSProps.GetStorageKey(webpart, null) == guid)
			{
				return webpart;
			}
		}
		return null;
	}

	public string GetConnectionXML()
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
		string text = "<XML id='MSOConnections'>";
		string text2 = "</XML>";
		bool flag = false;
		xmlTextWriter.WriteStartElement("Connections");
		foreach (Connection v2Connection in _v2Connections)
		{
			if (v2Connection.WillRunAt == ConnectionRunAt.Client)
			{
				xmlTextWriter.WriteStartElement("Connection");
				xmlTextWriter.WriteAttributeString("ProviderIntName", GetClientName(v2Connection.Provider, v2Connection.ProviderProps.InterfaceName));
				xmlTextWriter.WriteAttributeString("ProviderObject", GetClientName(v2Connection.Provider, v2Connection.ProviderProps.InterfaceClientReference));
				xmlTextWriter.WriteAttributeString("ConsumerIntName", GetClientName(v2Connection.Consumer, v2Connection.ConsumerProps.InterfaceName));
				xmlTextWriter.WriteAttributeString("ConsumerObject", GetClientName(v2Connection.Consumer, v2Connection.ConsumerProps.InterfaceClientReference));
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

	public void RegisterClientTransformScript(ref ScriptBuilder scriptBuilder)
	{
		ITransformer transformer = null;
		string empty = string.Empty;
		int num = 0;
		foreach (Connection v2Connection in _v2Connections)
		{
			if (v2Connection.WillRunAt == ConnectionRunAt.Client && v2Connection.XformConnection != null && v2Connection.IsProviderXform)
			{
				transformer = (ITransformer)v2Connection.Provider;
				transformer.Qualifier = num;
				num++;
				empty = transformer.GetClientSideRegisterScript();
				if (!string.IsNullOrEmpty(empty))
				{
					empty = ReplaceTransformTokens(empty, transformer.Qualifier);
					scriptBuilder.AddStatement(empty);
				}
			}
		}
		if (scriptBuilder.IncludeScriptTags)
		{
			_manager.Page.ClientScript.RegisterStartupScript(typeof(ConnectionRuntime), "MSOTransformScriptBlock", scriptBuilder.ScriptText);
		}
		else
		{
			ScriptManager.RegisterStartupScript(_manager.Page, typeof(ConnectionRuntime), "MSOTransformScriptBlock", scriptBuilder.ScriptText, addScriptTags: true);
		}
	}

	private string ReplaceTransformTokens(string inputString, int qualifier)
	{
		return inputString.Replace("_TQ_", "TQ" + qualifier);
	}

	private string GetClientName(IConnector connector, string interfaceName)
	{
		if (connector is WebPartConnector)
		{
			System.Web.UI.WebControls.WebParts.WebPart webPart = ((WebPartConnector)connector).WebPart;
			string text = ((_manager != null) ? SPWebPartManager.ReplaceTokens(_manager.GetHttpContext(), _manager.Web, webPart, interfaceName) : interfaceName);
			if (text == null)
			{
				return string.Empty;
			}
			return text;
		}
		if (connector is ITransformer)
		{
			return ReplaceTransformTokens(interfaceName, ((ITransformer)connector).Qualifier);
		}
		if (connector is ICrossPageConnector)
		{
			return interfaceName;
		}
		return interfaceName;
	}
}
