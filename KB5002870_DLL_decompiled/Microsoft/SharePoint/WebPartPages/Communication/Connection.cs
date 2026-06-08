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

namespace Microsoft.SharePoint.WebPartPages.Communication;

internal class Connection
{
	private SPWebPartManager _manager;

	private IConnector _provider;

	private IConnector _consumer;

	private string _providerInterfaceName = string.Empty;

	private string _consumerInterfaceName = string.Empty;

	private string _xformInfo = string.Empty;

	private bool _isProviderXform;

	private Connection _xformConnection;

	private ConnectionRunAt _willRunAt;

	private ConnectionRunAt _runAtOptions;

	private ConnectionRunAt _designRunAt;

	private InterfaceProperties _providerProps;

	private InterfaceProperties _consumerProps;

	private bool _isConnected;

	private ArrayList _connectionChain;

	private bool _connectionFailed;

	private string _crossPageConnectionID = string.Empty;

	private string _crossPageUrl = string.Empty;

	private string _crossPageInitArgs = string.Empty;

	private string _providerInterfaceGroupName = string.Empty;

	private string _consumerID = string.Empty;

	private string _providerID = string.Empty;

	private string _consumerInterfaceGroupName = string.Empty;

	private bool _inFrontPage;

	private bool _isProviderSideConnection;

	private ConnectionRuntime _connectionRuntime;

	private bool _isProviderCrossPageDesign;

	private bool _isConsumerCrossPageDesign;

	private System.Web.UI.WebControls.WebParts.WebPart _storageWebPart;

	private SPWebPartConnectionCollection _spConnections;

	private ConnectionAgent _connectionAgent;

	private bool _isConnectionAgentProvider;

	public string ReplaceProviderInterfaceGroupName
	{
		get
		{
			if (XformConnection != null && IsProviderXform)
			{
				return XformConnection.ProviderInterfaceGroupName;
			}
			return _providerInterfaceGroupName;
		}
	}

	public string ReplaceConsumerInterfaceGroupName
	{
		get
		{
			if (XformConnection != null && !IsProviderXform)
			{
				return XformConnection.ConsumerInterfaceGroupName;
			}
			return _consumerInterfaceGroupName;
		}
	}

	public string ProviderInterfaceGroupName => _providerInterfaceGroupName;

	public string ConsumerInterfaceGroupName => _consumerInterfaceGroupName;

	public string CrossPageConnectionID => _crossPageConnectionID;

	public bool IsProviderSideConnection => _isProviderSideConnection;

	public string CrossPageUrl => _crossPageUrl;

	public string CrossPageInitArgs => _crossPageInitArgs;

	public bool IsCrossPageConnection
	{
		get
		{
			if (!IsProviderCrossPage)
			{
				return IsConsumerCrossPage;
			}
			return true;
		}
	}

	public ArrayList ConnectionChain
	{
		get
		{
			return _connectionChain;
		}
		set
		{
			_connectionChain = value;
			_connectionChain.Add(this);
		}
	}

	public bool IsConnected
	{
		get
		{
			if (!_connectionFailed)
			{
				return _isConnected;
			}
			return false;
		}
		set
		{
			_isConnected = value;
		}
	}

	public IConnector Provider => _provider;

	public Control ReplaceProvider
	{
		get
		{
			if (_provider is ConnectionAgent)
			{
				return null;
			}
			if (XformConnection != null && IsProviderXform)
			{
				return (Control)XformConnection.Provider;
			}
			return (Control)_provider;
		}
	}

	public IConnector Consumer => _consumer;

	public Control ReplaceConsumer
	{
		get
		{
			if (_consumer is ConnectionAgent)
			{
				return null;
			}
			if (XformConnection != null && !IsProviderXform)
			{
				return (Control)XformConnection.Consumer;
			}
			return (Control)_consumer;
		}
	}

	public string ConsumerInterfaceName => _consumerInterfaceName;

	public string ReplaceConsumerInterfaceName
	{
		get
		{
			if (_consumer is ConnectionAgent)
			{
				return null;
			}
			if (XformConnection != null && !IsProviderXform)
			{
				return XformConnection.ConsumerInterfaceName;
			}
			return _consumerInterfaceName;
		}
	}

	public string ProviderInterfaceName => _providerInterfaceName;

	public string ReplaceProviderInterfaceName
	{
		get
		{
			if (_provider is ConnectionAgent)
			{
				return null;
			}
			if (XformConnection != null && IsProviderXform)
			{
				return XformConnection.ProviderInterfaceName;
			}
			return _providerInterfaceName;
		}
	}

	public InterfaceProperties ProviderProps => _providerProps;

	public InterfaceProperties ConsumerProps => _consumerProps;

	public string ConsumerID => _consumerID;

	public string ProviderID => _providerID;

	public string XformInfo => _xformInfo;

	public Connection XformConnection
	{
		get
		{
			return _xformConnection;
		}
		set
		{
			_xformConnection = value;
		}
	}

	public bool IsProviderXform => _isProviderXform;

	public ConnectionRunAt RunAtOptions => _runAtOptions;

	public string ProviderTitle
	{
		get
		{
			string result = string.Empty;
			if (_provider is WebPartConnector)
			{
				result = ((WebPartConnector)_provider).WebPart.Title;
			}
			else if (_xformConnection != null && _xformConnection.Provider is WebPartConnector)
			{
				result = WebPart.GetEffectiveTitleUnencoded(((WebPartConnector)_xformConnection.Provider).WebPart);
			}
			return result;
		}
	}

	public string ConsumerTitle
	{
		get
		{
			string result = string.Empty;
			if (_consumer is WebPartConnector)
			{
				result = ((WebPartConnector)_consumer).WebPart.Title;
			}
			else if (_xformConnection != null && _xformConnection.Consumer is WebPartConnector)
			{
				result = WebPart.GetEffectiveTitleUnencoded(((WebPartConnector)_xformConnection.Consumer).WebPart);
			}
			return result;
		}
	}

	internal bool IsConsumerCrossPage => Consumer is ICrossPageConnector;

	internal bool IsProviderCrossPage => Provider is ICrossPageConnector;

	internal bool IsConsumerCrossPageDesign => _isConsumerCrossPageDesign;

	internal bool IsProviderCrossPageDesign => _isProviderCrossPageDesign;

	public ConnectionRunAt DesignTimeWillRunAt
	{
		get
		{
			return _designRunAt;
		}
		set
		{
			_designRunAt = value;
		}
	}

	public ConnectionRunAt WillRunAt
	{
		get
		{
			if (!_connectionFailed)
			{
				return _willRunAt;
			}
			return ConnectionRunAt.None;
		}
		set
		{
			if (value == ConnectionRunAt.ServerAndClient || _connectionFailed)
			{
				ULS.ShipAssertTag(943273836u, ULSCat.msoulscat_WSS_WebParts, value != ConnectionRunAt.ServerAndClient || (_connectionFailed && ConnectionRunAt.None == value), "trying to set a connection to runat invalid location");
				_willRunAt = ConnectionRunAt.None;
			}
			else
			{
				_willRunAt = value;
			}
		}
	}

	public bool ConnectionFailed => _connectionFailed;

	public System.Web.UI.WebControls.WebParts.WebPart StorageWebPart => _storageWebPart;

	public SPWebPartConnectionCollection SPWebPartConnections
	{
		get
		{
			if (_spConnections == null)
			{
				_spConnections = new SPWebPartConnectionCollection(_manager);
			}
			return _spConnections;
		}
	}

	public ConnectionAgent ConnectionAgent
	{
		get
		{
			return _connectionAgent;
		}
		set
		{
			_connectionAgent = value;
		}
	}

	public bool IsConnectionAgentProvider
	{
		get
		{
			return _isConnectionAgentProvider;
		}
		set
		{
			_isConnectionAgentProvider = value;
		}
	}

	public Connection(SPWebPartManager manager)
	{
		_manager = manager;
	}

	public Connection(string connectionString, SPWebPartManager manager, bool inFrontPage, ConnectionRuntime connectionRuntime, System.Web.UI.WebControls.WebParts.WebPart crossPageWebPart, System.Web.UI.WebControls.WebParts.WebPart storageWebPart, bool inWebServiceCrossPage)
	{
		_inFrontPage = inFrontPage;
		_manager = manager;
		_connectionRuntime = connectionRuntime;
		_storageWebPart = storageWebPart;
		string[] array = null;
		if (connectionString == null || connectionString.Length <= 0)
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInvalidConnectionError", WebPart.GetEffectiveTitleUnencoded(storageWebPart)));
		}
		array = connectionString.Split(new char[1] { ',' }, 10);
		if (array.Length >= 5 && array.Length <= 10)
		{
			_consumerID = array[0];
			_providerID = array[1];
			ArrayList webparts = null;
			if (inFrontPage && _connectionRuntime != null)
			{
				webparts = _connectionRuntime.ConnectionWebParts;
			}
			else if (_manager != null)
			{
				webparts = _manager.ConnectionWebParts;
			}
			Control control = ConnectionRuntime.FindWebPartByConnectionID(webparts, array[0]);
			Control control2 = ConnectionRuntime.FindWebPartByConnectionID(webparts, array[1]);
			System.Web.UI.WebControls.WebParts.WebPart webPart = control as System.Web.UI.WebControls.WebParts.WebPart;
			if (control2 is System.Web.UI.WebControls.WebParts.WebPart webPart2 && webPart != null && (webPart2 is XsltListViewWebPart || webPart is XsltListViewWebPart))
			{
				string[] array2 = array[6]?.Split('=');
				if (array2 != null && array2.Length == 2)
				{
					SPRowToParametersTransformer transformer = new SPRowToParametersTransformer
					{
						ProviderFieldNames = new string[1] { array2[1] },
						ConsumerFieldNames = new string[1] { array2[0] }
					};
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
							foreach (ProviderConnectionPoint providerConnectionPoint2 in manager.GetProviderConnectionPoints(webPart2))
							{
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
							foreach (ConsumerConnectionPoint consumerConnectionPoint2 in manager.GetConsumerConnectionPoints(webPart))
							{
								if (consumerConnectionPoint2.InterfaceType == typeof(IWebPartParameters))
								{
									consumerConnectionPoint = consumerConnectionPoint2;
									break;
								}
							}
						}
						manager.SPConnectWebParts(webPart2, providerConnectionPoint, webPart, consumerConnectionPoint, transformer, bCheck: false);
						if (webPart is WebPart webPart3)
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
						if (webPart4 is XsltListViewWebPart xsltListViewWebPart)
						{
							xsltListViewWebPart.EnsureNecessaryFields();
							xsltListViewWebPart.InvalidateView();
						}
						_connectionFailed = true;
						return;
					}
					catch
					{
						ULS.SendTraceTag(964114736u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", "Error while converting v2 to v3 connection from web part for connection " + connectionString);
						return;
					}
					finally
					{
						manager.SPDynamicConnections.IsReadOnly = true;
						manager.SPStaticConnections.IsReadOnly = true;
					}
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
					_connectionFailed = true;
					return;
				}
				_consumer = ConnectorFromWebPart(control);
				_provider = ConnectorFromWebPart(control2);
			}
			if (_consumer == null && _manager != null && _manager.PersonalizationMode)
			{
				array[0] = Decode(array[0], ConnectionEncoding.ConnectionEncode);
				_consumer = ConnectorFromWebPart(ConnectionRuntime.FindWebPartByID(webparts, array[0]));
			}
			if (_provider == null && _manager != null && _manager.PersonalizationMode)
			{
				array[1] = Decode(array[1], ConnectionEncoding.ConnectionEncode);
				_provider = ConnectorFromWebPart(ConnectionRuntime.FindWebPartByID(webparts, array[1]));
			}
			if (_provider != null && _provider is WebPartConnector)
			{
				_isProviderSideConnection = ((WebPartConnector)_provider).WebPart == storageWebPart;
			}
			if (array.Length > 7)
			{
				_crossPageConnectionID = array[7];
				if (inWebServiceCrossPage && crossPageWebPart != null)
				{
					if (_provider == ((WebPart)crossPageWebPart).Connector)
					{
						_consumer = null;
					}
					else if (_consumer == ((WebPart)crossPageWebPart).Connector)
					{
						_provider = null;
					}
				}
				if (_consumer == null && _provider != null)
				{
					_isConsumerCrossPageDesign = true;
					CreateCrossPageSource(array);
				}
				else
				{
					if (_provider != null || _consumer == null)
					{
						throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
					}
					_isProviderCrossPageDesign = true;
					CreateCrossPageTarget(array);
				}
			}
			else
			{
				_consumerInterfaceName = array[2];
				_providerInterfaceName = array[3];
				_consumerInterfaceGroupName = array[4];
				_providerInterfaceGroupName = array[5];
			}
			if (_provider == null || _consumer == null)
			{
				_connectionFailed = true;
				return;
			}
			try
			{
				_consumerProps = _consumer.GetInterfacePropertiesByName(_consumerInterfaceName);
			}
			catch (ConnectionFailedException ex)
			{
				_connectionFailed = true;
				ULS.SendTraceTag(1681028919u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "%s", "CONNECTIONS: Cannot find Consumer Interface in Consumer Web Part. Exception Message=" + ex.Message);
				return;
			}
			try
			{
				_providerProps = _provider.GetInterfacePropertiesByName(_providerInterfaceName);
			}
			catch (ConnectionFailedException ex2)
			{
				_connectionFailed = true;
				ULS.SendTraceTag(1681028920u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "%s", "CONNECTIONS: Cannot find provider interface in Provider Web Part. Exception Message=" + ex2.Message);
				return;
			}
			if (_consumerProps == null)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInterfaceNotFoundError", ConsumerTitle, _consumerInterfaceName));
			}
			if (_providerProps == null)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInterfaceNotFoundError", ProviderTitle, _providerInterfaceName));
			}
			if ((IsConsumerCrossPage && !_providerProps.AllowCrossPageConnection) || (IsProviderCrossPage && !_consumerProps.AllowCrossPageConnection))
			{
				throw new IgnoreCrossPageConnectionException();
			}
			if (array.Length > 6)
			{
				_xformInfo = array[6];
			}
		}
		if (_consumer == null || _provider == null || string.IsNullOrEmpty(_consumerInterfaceName) || string.IsNullOrEmpty(_providerInterfaceName) || string.IsNullOrEmpty(_consumerInterfaceGroupName) || string.IsNullOrEmpty(_providerInterfaceGroupName))
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInvalidConnectionError", WebPart.GetEffectiveTitleUnencoded(storageWebPart)));
		}
		if (_consumer is WebPartConnector)
		{
			ValidateInterfaceInGroup(((WebPartConnector)_consumer).WebPart, _consumerProps, _consumerInterfaceGroupName);
		}
		if (_provider is WebPartConnector)
		{
			ValidateInterfaceInGroup(((WebPartConnector)_provider).WebPart, _providerProps, _providerInterfaceGroupName);
		}
	}

	public Connection(string connectionString, SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart storageWebPart)
	{
		_manager = manager;
		_storageWebPart = storageWebPart;
		string[] array = null;
		if (connectionString == null || connectionString.Length <= 0)
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInvalidConnectionError", WebPart.GetEffectiveTitleUnencoded(storageWebPart)));
		}
		array = connectionString.Split(new char[1] { ',' }, 10);
		if (array.Length >= 5 && array.Length <= 10)
		{
			_consumerID = array[0];
			_providerID = array[1];
			ArrayList connectionWebParts = _manager.ConnectionWebParts;
			_consumer = ConnectorFromWebPart(ConnectionRuntime.FindWebPartByConnectionID(connectionWebParts, array[0]));
			_provider = ConnectorFromWebPart(ConnectionRuntime.FindWebPartByConnectionID(connectionWebParts, array[1]));
			if ((_consumer == null || _provider == null) && _manager != null && _manager.PersonalizationMode)
			{
				if (_consumer == null)
				{
					array[0] = Decode(array[0], ConnectionEncoding.ConnectionEncode);
					_consumer = ConnectorFromWebPart(ConnectionRuntime.FindWebPartByID(connectionWebParts, array[0]));
				}
				if (_provider == null)
				{
					array[1] = Decode(array[1], ConnectionEncoding.ConnectionEncode);
					_provider = ConnectorFromWebPart(ConnectionRuntime.FindWebPartByID(connectionWebParts, array[1]));
				}
			}
			if (array.Length > 7)
			{
				_ = array[7];
				if (_consumer == null && _provider != null)
				{
					_isConsumerCrossPageDesign = true;
				}
				else
				{
					if (_provider != null || _consumer == null)
					{
						throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
					}
					_isProviderCrossPageDesign = true;
				}
			}
			if (_consumer == null && _provider == null)
			{
				throw new ConnectionFailedException();
			}
			return;
		}
		throw new ConnectionFailedException();
	}

	public Connection(ConnectionRuntime connectionRuntime, IConnector consumer, IConnector provider, string consumerInterfaceName, string providerInterfaceName, string consumerInterfaceGroupName, string providerInterfaceGroupName, string xformInfo, string crossPageConnectionID, string crossPageUrl, string crossPageInitArgs, Connection xformConnection, bool providerXform, bool isProviderSideConnection, SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart storageWebPart)
		: this(manager)
	{
		if (connectionRuntime != null && consumer != null && provider != null && !string.IsNullOrEmpty(consumerInterfaceName) && !string.IsNullOrEmpty(providerInterfaceName) && !string.IsNullOrEmpty(consumerInterfaceGroupName) && !string.IsNullOrEmpty(providerInterfaceGroupName))
		{
			_connectionRuntime = connectionRuntime;
			_consumer = consumer;
			_provider = provider;
			_consumerInterfaceName = consumerInterfaceName;
			_providerInterfaceName = providerInterfaceName;
			_consumerInterfaceGroupName = consumerInterfaceGroupName;
			_providerInterfaceGroupName = providerInterfaceGroupName;
			_xformInfo = xformInfo;
			_crossPageConnectionID = crossPageConnectionID;
			_crossPageUrl = crossPageUrl;
			_crossPageInitArgs = crossPageInitArgs;
			_xformConnection = xformConnection;
			_isProviderXform = providerXform;
			_isProviderSideConnection = isProviderSideConnection;
			_consumerProps = consumer.GetInterfacePropertiesByName(consumerInterfaceName);
			_providerProps = provider.GetInterfacePropertiesByName(providerInterfaceName);
			_storageWebPart = storageWebPart;
			if (_consumerProps == null || _providerProps == null)
			{
				string text;
				string text2;
				if (_consumerProps == null)
				{
					text = _consumerInterfaceName;
					text2 = ConsumerTitle;
				}
				else
				{
					text = _providerInterfaceName;
					text2 = ProviderTitle;
				}
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInterfaceNotFoundError", text2, text));
			}
			return;
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInvalidConnectionError", WebPart.GetEffectiveTitleUnencoded(storageWebPart)));
	}

	internal IConnector ConnectorFromWebPart(Control webPart)
	{
		if (webPart != null)
		{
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
		return null;
	}

	internal void ValidateCrossPageConnectionID(bool isProviderPart)
	{
		try
		{
			new Guid(_crossPageConnectionID);
		}
		catch (Exception)
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationInvalidCrossPageConnectionID", isProviderPart ? ProviderTitle : ConsumerTitle));
		}
	}

	internal void ValidateInterfaceInGroup(System.Web.UI.WebControls.WebParts.WebPart wp, InterfaceProperties interfaceProps, string interfaceGroupName)
	{
		if (interfaceProps.InterfaceName != interfaceGroupName)
		{
			_connectionFailed = true;
		}
	}

	internal static string Encode(string connectionParam, ConnectionEncoding encoding)
	{
		string text = null;
		if (connectionParam != null)
		{
			text = connectionParam;
			switch (encoding)
			{
			case ConnectionEncoding.ConnectionEncode:
				if (text != null)
				{
					text = text.Replace("%", Uri.HexEscape('%'));
					text = text.Replace(",", Uri.HexEscape(','));
					text = text.Replace(";", Uri.HexEscape(';'));
				}
				break;
			case ConnectionEncoding.HtmlEncode:
				text = SPHttpUtility.HtmlEncode(text);
				break;
			case ConnectionEncoding.XFormEncode:
				text = SPHttpUtility.UrlKeyValueEncode(text);
				break;
			}
		}
		return text;
	}

	internal static string Decode(string connectionParam, ConnectionEncoding decoding)
	{
		string text = null;
		if (connectionParam != null)
		{
			text = connectionParam;
			switch (decoding)
			{
			case ConnectionEncoding.ConnectionEncode:
				if (text != null)
				{
					text = text.Replace(Uri.HexEscape(';'), ";");
					text = text.Replace(Uri.HexEscape(','), ",");
					text = text.Replace(Uri.HexEscape('%'), "%");
				}
				break;
			case ConnectionEncoding.HtmlEncode:
				text = SPHttpUtility.HtmlDecode(text);
				break;
			case ConnectionEncoding.XFormEncode:
				text = text.Replace("+", Uri.HexEscape('+'));
				text = HttpUtility.UrlDecode(text);
				break;
			}
		}
		return text;
	}

	private void CreateCrossPageSource(string[] connectionParams)
	{
		int qualifier = 0;
		if (_connectionRuntime != null)
		{
			qualifier = _connectionRuntime.CrossPageQualifier;
		}
		if (connectionParams.Length > 9)
		{
			ValidateCrossPageConnectionID(isProviderPart: true);
			if (((WebPartConnector)_provider).WebPart == null || SPWebPartManager.GetSPWebPartType(((WebPartConnector)_provider).WebPart) == WebPartType.OnlyForMe)
			{
				throw new IgnoreCrossPageConnectionException();
			}
			_crossPageInitArgs = connectionParams[9];
			_crossPageUrl = connectionParams[8];
			if (_manager != null)
			{
				SPWeb web = _manager.Web;
				_ = web.Site;
				Uri uri = new Uri(SPAlternateUrl.ContextUri, _crossPageUrl);
				if (!SPUtility.RedirectValidate(uri.OriginalString, HttpContext.Current))
				{
					throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageSameSite"));
				}
			}
			_consumer = new CrossPageSource(_crossPageInitArgs, _crossPageUrl, _crossPageConnectionID, connectionParams[0], connectionParams[2], qualifier, _manager);
			_consumerInterfaceName = ((ICrossPageConnector)_consumer).InterfaceName;
			_providerInterfaceName = connectionParams[3];
			_consumerInterfaceGroupName = connectionParams[4];
			_providerInterfaceGroupName = connectionParams[5];
			return;
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
	}

	private void CreateCrossPageTarget(string[] connectionParams)
	{
		int qualifier = 0;
		if (_connectionRuntime != null)
		{
			qualifier = _connectionRuntime.CrossPageQualifier;
		}
		string empty = string.Empty;
		InterfaceProperties interfaceProperties = null;
		_crossPageConnectionID = connectionParams[7];
		_consumerInterfaceName = connectionParams[2];
		_consumerInterfaceGroupName = connectionParams[4];
		ValidateCrossPageConnectionID(isProviderPart: false);
		if (!_inFrontPage)
		{
			if (((WebPartConnector)_consumer).WebPart == null || SPWebPartManager.GetSPWebPartType(((WebPartConnector)_consumer).WebPart) == WebPartType.OnlyForMe)
			{
				throw new IgnoreCrossPageConnectionException();
			}
			string crossPageQueryString = _manager.CrossPageQueryString;
			string[] array = null;
			if (crossPageQueryString != null && crossPageQueryString != string.Empty)
			{
				array = crossPageQueryString.Split(new char[1] { ':' }, 3);
				if (array.Length != 3)
				{
					throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
				}
				if (array[0] == _crossPageConnectionID)
				{
					try
					{
						interfaceProperties = _consumer.GetInterfacePropertiesByName(_consumerInterfaceName);
					}
					catch (ConnectionFailedException ex)
					{
						ULS.SendTraceTag(1681028921u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "%s", "CONNECTIONS: Cannot find Consumer Interface in Consumer Web Part. Exception Message=" + ex.Message);
						throw new IgnoreCrossPageConnectionException();
					}
					if (interfaceProperties != null)
					{
						if (interfaceProperties.BaseType == typeof(IV2Filter))
						{
							empty = "IFilterProvider";
						}
						else
						{
							if (!(interfaceProperties.BaseType == typeof(IV2ParametersIn)))
							{
								throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
							}
							empty = "IParametersInProvider";
						}
						_provider = new CrossPageTarget(array[1], array[2], _crossPageConnectionID, empty, connectionParams[1], connectionParams[3], qualifier, _manager);
						_providerInterfaceName = ((ICrossPageConnector)_provider).InterfaceName;
						_providerInterfaceGroupName = connectionParams[5];
						if (connectionParams.Length > 8)
						{
							_crossPageUrl = connectionParams[8];
						}
					}
					if (_provider == null)
					{
						throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
					}
					return;
				}
				throw new IgnoreCrossPageConnectionException();
			}
			throw new IgnoreCrossPageConnectionException();
		}
		interfaceProperties = _consumer.GetInterfacePropertiesByName(_consumerInterfaceName);
		if (interfaceProperties == null)
		{
			return;
		}
		if (interfaceProperties.BaseType == typeof(IV2Filter))
		{
			empty = "IFilterProvider";
		}
		else
		{
			if (!(interfaceProperties.BaseType == typeof(IV2ParametersIn)))
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationCrossPageError"));
			}
			empty = "IParametersInProvider";
		}
		_provider = new CrossPageTarget(_crossPageConnectionID, empty, connectionParams[1], connectionParams[3]);
		_providerInterfaceName = ((ICrossPageConnector)_provider).InterfaceName;
		_providerInterfaceGroupName = connectionParams[5];
	}

	public void DisableConnection(string errorString, bool disableConsumerOnly)
	{
		_manager.ConnectionError = errorString;
		if (WillRunAt == ConnectionRunAt.Server && IsConnected)
		{
			ConnectionRuntime.DisconnectEvents(this);
		}
		if (!disableConsumerOnly && _provider is WebPartConnector)
		{
			((WebPartConnector)_provider).WebPart.ConnectionFailed = true;
			_manager.SetConnectErrorMessageInternal(((WebPartConnector)_provider).WebPart, errorString);
		}
		if (_consumer is WebPartConnector)
		{
			((WebPartConnector)_consumer).WebPart.ConnectionFailed = true;
			_manager.SetConnectErrorMessageInternal(((WebPartConnector)_consumer).WebPart, errorString);
		}
		_connectionFailed = true;
		WillRunAt = ConnectionRunAt.None;
	}

	internal static string CreateConnectionString(string consumerID, string providerID, string cInterfaceName, string pInterfaceName, string cGroupName, string pGroupName, string xForm, string crossPageConnectionID, string crossPageUrl, string crossPageInitArgs)
	{
		if (crossPageConnectionID != null && crossPageConnectionID.Length != 0 && crossPageUrl != null && crossPageUrl.Length != 0 && crossPageInitArgs != null && crossPageInitArgs.Length != 0)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4},{5},{6},{7},{8},{9}", consumerID, providerID, cInterfaceName, pInterfaceName, cGroupName, pGroupName, xForm, crossPageConnectionID, crossPageUrl, crossPageInitArgs);
		}
		if (xForm != null && xForm.Length != 0)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4},{5},{6}", consumerID, providerID, cInterfaceName, pInterfaceName, cGroupName, pGroupName, xForm);
		}
		return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3},{4},{5}", consumerID, providerID, cInterfaceName, pInterfaceName, cGroupName, pGroupName);
	}
}
