using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages.Communication;

internal class InterfaceProperties
{
	private string interfaceName;

	private string interfaceTypeName;

	private Type baseType;

	private bool m_isV2Type;

	private bool isProvider;

	private bool isVisible = true;

	private int maxConnections = 1;

	private ConnectionRunAt runAtOptions;

	private object interfaceObject;

	private string menuLabel;

	private string description;

	private int connectionCount;

	private bool propertiesValidated;

	private string interfaceClientReference;

	private bool m_allowCrossPageConnection;

	private bool m_isCrossPageCompatibleType;

	private ConnectionPoint m_connectionPoint;

	public string InterfaceName
	{
		get
		{
			return interfaceName;
		}
		set
		{
			interfaceName = value;
		}
	}

	public string InterfaceTypeName
	{
		get
		{
			return interfaceTypeName;
		}
		set
		{
			interfaceTypeName = value;
		}
	}

	internal bool IsV2Type
	{
		get
		{
			return m_isV2Type;
		}
		set
		{
			m_isV2Type = value;
		}
	}

	internal Type BaseType
	{
		get
		{
			return baseType;
		}
		set
		{
			baseType = value;
		}
	}

	internal bool IsProvider
	{
		get
		{
			return isProvider;
		}
		set
		{
			isProvider = value;
		}
	}

	public bool IsVisible
	{
		get
		{
			return isVisible;
		}
		set
		{
			isVisible = value;
		}
	}

	public int MaxConnections
	{
		get
		{
			return maxConnections;
		}
		set
		{
			maxConnections = value;
		}
	}

	public ConnectionRunAt RunAtOptions
	{
		get
		{
			return runAtOptions;
		}
		set
		{
			runAtOptions = value;
		}
	}

	public object InterfaceObject
	{
		get
		{
			return interfaceObject;
		}
		set
		{
			interfaceObject = value;
		}
	}

	public string MenuLabel
	{
		get
		{
			return menuLabel;
		}
		set
		{
			menuLabel = value;
		}
	}

	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	public string InterfaceClientReference
	{
		get
		{
			return interfaceClientReference;
		}
		set
		{
			interfaceClientReference = value;
		}
	}

	internal int ConnectionCount
	{
		get
		{
			return connectionCount;
		}
		set
		{
			connectionCount = value;
		}
	}

	public bool AllowCrossPageConnection
	{
		get
		{
			return m_allowCrossPageConnection;
		}
		set
		{
			if (IsCrossPageCompatibleType && (runAtOptions == ConnectionRunAt.Server || runAtOptions == ConnectionRunAt.ServerAndClient))
			{
				m_allowCrossPageConnection = value;
			}
			else
			{
				m_allowCrossPageConnection = false;
			}
		}
	}

	public bool IsCrossPageCompatibleType => m_isCrossPageCompatibleType;

	internal ConnectionPoint ConnectionPoint => m_connectionPoint;

	internal static bool ContainsInvalidConnectionChars(string interfaceName)
	{
		char[] anyOf = new char[16]
		{
			'<', '>', '&', '"', '\'', '\\', ',', ';', '\0', '\n',
			'\a', '\b', '\r', '\t', '\f', '\v'
		};
		return interfaceName.IndexOfAny(anyOf) != -1;
	}

	internal InterfaceProperties(string interfaceName, string interfaceTypeName, int maxConnections, ConnectionRunAt runAtOptions, object interfaceObject, string interfaceClientReference, string label, string description)
		: this(interfaceName, interfaceTypeName, maxConnections, runAtOptions, interfaceObject, interfaceClientReference, label, description, allowCrossPageConnection: false)
	{
	}

	internal InterfaceProperties(string interfaceName, string interfaceTypeName, int maxConnections, ConnectionRunAt runAtOptions, object interfaceObject, string interfaceClientReference, string label, string description, bool allowCrossPageConnection)
	{
		m_isV2Type = true;
		InterfaceName = interfaceName;
		InterfaceTypeName = interfaceTypeName;
		MaxConnections = maxConnections;
		RunAtOptions = runAtOptions;
		InterfaceObject = interfaceObject;
		InterfaceClientReference = interfaceClientReference;
		MenuLabel = label;
		Description = description;
		switch (interfaceTypeName)
		{
		case "IRowConsumer":
			IsProvider = false;
			BaseType = typeof(IV2Row);
			break;
		case "IRowProvider":
			IsProvider = true;
			BaseType = typeof(IV2Row);
			m_isCrossPageCompatibleType = true;
			break;
		case "ICellConsumer":
			IsProvider = false;
			BaseType = typeof(IV2Cell);
			break;
		case "ICellProvider":
			IsProvider = true;
			BaseType = typeof(IV2Cell);
			break;
		case "IFilterConsumer":
			IsProvider = false;
			BaseType = typeof(IV2Filter);
			m_isCrossPageCompatibleType = true;
			break;
		case "IFilterProvider":
			IsProvider = true;
			BaseType = typeof(IV2Filter);
			m_isCrossPageCompatibleType = true;
			break;
		case "IListConsumer":
			IsProvider = false;
			BaseType = typeof(IV2List);
			break;
		case "IListProvider":
			IsProvider = true;
			BaseType = typeof(IV2List);
			break;
		case "IParametersInConsumer":
			IsProvider = false;
			BaseType = typeof(IV2ParametersIn);
			m_isCrossPageCompatibleType = true;
			break;
		case "IParametersInProvider":
			IsProvider = true;
			BaseType = typeof(IV2ParametersIn);
			m_isCrossPageCompatibleType = true;
			break;
		case "IParametersOutConsumer":
			IsProvider = false;
			BaseType = typeof(IV2ParametersOut);
			break;
		case "IParametersOutProvider":
			IsProvider = true;
			BaseType = typeof(IV2ParametersOut);
			m_isCrossPageCompatibleType = true;
			break;
		default:
			BaseType = null;
			break;
		}
		AllowCrossPageConnection = allowCrossPageConnection;
	}

	internal InterfaceProperties(System.Web.UI.WebControls.WebParts.WebPart webPart, ConnectionPoint connectionPoint)
	{
		m_connectionPoint = connectionPoint;
		InterfaceName = connectionPoint.ID;
		InterfaceTypeName = connectionPoint.InterfaceType.FullName.ToString();
		MaxConnections = ((!connectionPoint.AllowsMultipleConnections) ? 1 : (-1));
		RunAtOptions = ConnectionRunAt.Server;
		InterfaceObject = webPart;
		InterfaceClientReference = null;
		IsProvider = connectionPoint is ProviderConnectionPoint;
		if (IsProvider)
		{
			MenuLabel = WebPartPageResource.GetString("CommunicationMenuLabelSendDataTo", connectionPoint.DisplayName);
		}
		else
		{
			MenuLabel = WebPartPageResource.GetString("CommunicationMenuLabelReceiveDataFrom", connectionPoint.DisplayName);
		}
		Description = string.Empty;
		BaseType = connectionPoint.InterfaceType;
		if (connectionPoint.InterfaceType == typeof(IWebPartRow))
		{
			if (IsProvider)
			{
				m_isCrossPageCompatibleType = true;
			}
		}
		else if (connectionPoint.InterfaceType == typeof(IWebPartParameters))
		{
			m_isCrossPageCompatibleType = true;
		}
		AllowCrossPageConnection = true;
	}

	internal void ValidateV2InterfaceProperties(WebPart wp)
	{
		if (!propertiesValidated)
		{
			if (InterfaceName == null)
			{
				throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationNullInterfaceName", WebPart.GetEffectiveTitleUnencoded(wp)), disableMenus: true);
			}
			if (InterfaceName.Length == 0)
			{
				throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationEmptyInterfaceName", WebPart.GetEffectiveTitleUnencoded(wp)), disableMenus: true);
			}
			if (ContainsInvalidConnectionChars(InterfaceName))
			{
				throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationInvalidInterfaceName", WebPart.GetEffectiveTitleUnencoded(wp)), disableMenus: true);
			}
			if (!ConnectionRuntime.IsV2SupportedInterface(BaseType))
			{
				throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationUnsupportedInterface", WebPart.GetEffectiveTitleUnencoded(wp), InterfaceTypeName), disableMenus: true);
			}
			if (MenuLabel == null || MenuLabel.Length == 0)
			{
				throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationMissingInterfaceMenuLabel", InterfaceName, WebPart.GetEffectiveTitleUnencoded(wp)), disableMenus: true);
			}
			if (Description == null || Description.Length == 0)
			{
				throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationMissingInterfaceDescription", InterfaceName, WebPart.GetEffectiveTitleUnencoded(wp)), disableMenus: true);
			}
			if (RunAtOptions == ConnectionRunAt.None)
			{
				throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationInvalidConnectionRunAt", InterfaceName, WebPart.GetEffectiveTitleUnencoded(wp)), disableMenus: true);
			}
			if (MaxConnections != -1 && MaxConnections != 1)
			{
				throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationInvalidMaxConnectionProperty", InterfaceName, WebPart.GetEffectiveTitleUnencoded(wp)), disableMenus: true);
			}
			if ((InterfaceClientReference == null || InterfaceClientReference.Length == 0) && RunAtOptions != ConnectionRunAt.Server)
			{
				throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationInterfaceClientReferenceNullOrEmpty", WebPart.GetEffectiveTitleUnencoded(wp)), disableMenus: true);
			}
			if (InterfaceObject == null && RunAtOptions != ConnectionRunAt.Client)
			{
				throw new ConnectionValidationException(wp, WebPartPageResource.GetString("CommunicationCouldNotFindInterfaceObjectError", InterfaceName, WebPart.GetEffectiveTitleUnencoded(wp), InterfaceTypeName), disableMenus: true);
			}
			propertiesValidated = true;
		}
	}
}
