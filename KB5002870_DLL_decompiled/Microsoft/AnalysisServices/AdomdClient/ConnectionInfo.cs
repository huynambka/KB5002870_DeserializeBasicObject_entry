#define ADOMD
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.Common;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Security.Principal;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.AnalysisServices.AdomdClient.Internal.SPClient.Interfaces;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class ConnectionInfo
{
	private class XmlaPropsKnownByIXMLA
	{
		private Dictionary<string, int> hash;

		private static string[] knownWritableProperties = new string[24]
		{
			"Content", "Format", "AxisFormat", "BeginRange", "EndRange", "Cube", "DataSourceInfo", "Timeout", "UserName", "Password",
			"LocaleIdentifier", "CachePolicy", "CompareCaseSensitiveStringFlags", "CompareCaseNotSensitiveStringFlags", "ReadOnlySession", "SecuredCellValue", "MDXCompatibility", "MDXUniqueNameStyle", "DbpropMsmdMDXCompatibility", "DbpropMsmdMDXUniqueNameStyle",
			"CacheRatio", "NonEmptyThreshold", "Roles", "Catalog"
		};

		internal Dictionary<string, int> Known => hash;

		internal XmlaPropsKnownByIXMLA()
		{
			hash = new Dictionary<string, int>(knownWritableProperties.Length, StringComparer.OrdinalIgnoreCase);
			string[] array = knownWritableProperties;
			foreach (string key in array)
			{
				hash[key] = 1;
			}
		}
	}

	private delegate void KeyValueCallback(string key, string value);

	private class RestrictedConnectionStringBuilder
	{
		private string original;

		private StringBuilder builder;

		internal RestrictedConnectionStringBuilder(string connectionString)
		{
			original = connectionString;
			builder = new StringBuilder(connectionString.Length);
		}

		internal string GetRestricted()
		{
			ParseStringKeyValue(original, HandleKeyValue);
			return builder.ToString();
		}

		private void HandleKeyValue(string key, string value)
		{
			if (IsPassword(key))
			{
				return;
			}
			if (IsExtendedProperties(key))
			{
				RestrictedConnectionStringBuilder restrictedConnectionStringBuilder = new RestrictedConnectionStringBuilder(value);
				string restricted = restrictedConnectionStringBuilder.GetRestricted();
				if (!string.IsNullOrEmpty(restricted))
				{
					builder.AppendFormat(CultureInfo.InvariantCulture, "{0}='{1}';", key, restricted.Replace("'", "''"));
				}
			}
			else if (!string.IsNullOrEmpty(value))
			{
				builder.AppendFormat(CultureInfo.InvariantCulture, "{0}='{1}';", key, value.Replace("'", "''"));
			}
		}
	}

	private const string LogicalActivityContextClient = "AnalysisServices.ClientActivityId";

	private const string LogicalActivityContextCurrent = "AnalysisServices.CurrentActivityId";

	private const string HttpPrefix = "http://";

	private const string HttpsPrefix = "https://";

	private const string AsAzurePrefix = "asazure://";

	internal const int DefaultInstancePort = 2383;

	private const int SqlBrowserPort = 2382;

	internal const string Localhost = "localhost";

	internal const string Embedded = "$Embedded$";

	internal const int TimeoutDefault = 0;

	internal const int ConnectTimeoutDefault = 60;

	internal const uint AutoSyncPeriodDefault = 10000u;

	private const ProtectionLevel ProtectionLevelDefault = ProtectionLevel.Privacy;

	private const int CompressionLevelDefault = 0;

	private const SafetyOptions SafetyOptionDefault = SafetyOptions.Default;

	private const IntegratedSecurity IntegratedSecurityDefault = IntegratedSecurity.Unspecified;

	private const ImpersonationLevel ImpersonationLevelDefault = ImpersonationLevel.Impersonate;

	private const string SspiDefault = "Negotiate";

	private const string SspiSchannel = "Schannel";

	private const string SspiUni = "Microsoft Unified Security Protocol Provider";

	private const bool UseExistingFileDefault = false;

	private const int PacketSizeDefault = 4096;

	private const int PacketSizeMinValue = 512;

	private const int PacketSizeMaxValue = 32767;

	private const string ProviderPropertyDefaultValue = "MSOLAP.2";

	private const bool RestrictedClientDefault = false;

	private const bool PersistSecurityInfoDefault = false;

	private const int MaxCharsInLinkFile = 4096;

	private const string LinkFileExtension = ".bism";

	private const string LinkFileXmlNamespace = "http://schemas.microsoft.com/analysisservices/linkfile";

	private const string LinkFileMainElement = "ASLinkFile";

	private const string LinkFileServerElement = "Server";

	private const string LinkFileDatabaseElement = "Database";

	private const string LinkFileDelegationAttribute = "allowDelegation";

	private const string LinkFileSchema = "<?xml version='1.0' encoding='utf-8'?> \r\n<xs:schema xmlns:xs='http://www.w3.org/2001/XMLSchema' targetNamespace='http://schemas.microsoft.com/analysisservices/linkfile' elementFormDefault='qualified'>\r\n\t<xs:element name='ASLinkFile'>\r\n\t\t\t\t\t<xs:complexType>\r\n\t\t\t\t\t\t<xs:all>\r\n\t\t\t\t\t\t    <xs:element name='Server' type='xs:string'/> \r\n\t\t\t\t\t\t    <xs:element name='Database' type='xs:string' />\r\n\t\t\t\t\t\t    <xs:element name='Description' type='xs:string' minOccurs='0'/>\r\n\t\t\t\t\t\t</xs:all>\r\n                        <xs:attribute name='allowDelegation' type='xs:boolean' default='false'/>\r\n\t\t\t\t\t</xs:complexType>\r\n\t</xs:element>\r\n</xs:schema>";

	private const char EQUAL_SIGN = '=';

	private const char SEMI_COLON = ';';

	private const char SINGLE_QUOTE = '\'';

	private const char DOUBLE_QUOTE = '"';

	private const char SPACE = ' ';

	private const char TAB = '\t';

	private const string TimeoutPropertyName = "Timeout";

	private const string DataSourcePropertyName = "Data Source";

	private const string UserIDPropertyName = "User ID";

	private const string PasswordPropertyName = "Password";

	private const string ProtectionLevelPropertyName = "Protection Level";

	private const string ConnectTimeoutPropertyName = "Connect Timeout";

	private const string AutoSyncPeriodPropertyName = "Auto Synch Period";

	private const string ProviderPropertyName = "Provider";

	private const string DataSourceInfoPropertyName = "DataSourceInfo";

	private const string CatalogPropertyName = "Catalog";

	private const string IntegratedSecurityPropertyName = "Integrated Security";

	private const string ConnectToPropertyName = "ConnectTo";

	private const string SafetyOptionsPropertyName = "Safety Options";

	private const string ProtocolFormatPropertyName = "Protocol Format";

	private const string TransportCompressionPropertyName = "Transport Compression";

	private const string CompressionLevelPropertyName = "Compression Level";

	private const string EncryptionPasswordPropertyName = "Encryption Password";

	private const string ImpersonationLevelPropertyName = "Impersonation Level";

	private const string SspiPropertyName = "SSPI";

	private const string UseExistingFilePropertyName = "UseExistingFile";

	private const string CharacterEncodingPropertyName = "Character Encoding";

	private const string UseEncryptionForDataPropertyName = "Use Encryption for Data";

	private const string PacketSizePropertyName = "Packet Size";

	private const string ExtendedPropertiesPropertyName = "Extended Properties";

	private const string LcidPropertyName = "LocaleIdentifier";

	private const string LocationPropertyName = "Location";

	private const string RestrictedClientPropertyName = "Restricted Client";

	private const string PersistSecurityInfoName = "Persist Security Info";

	private const string SessionIDPropertyName = "SessionID";

	private const string ClientProcessIDPropertyName = "ClientProcessID";

	private const string ApplicationNameXmlaPropertyName = "SspropInitAppName";

	private const string ClientCertificateThumbprintPropertyName = "Client Certificate Thumbprint";

	private const string UserIdentityPropertyName = "User Identity";

	private const string DataSourceVersionPropertyName = "Data Source Version";

	private const string CertificatePropertyName = "Certificate";

	private const string ExternalTenantIdPropertyName = "External Tenant Id";

	private const string ExternalUserIdPropertyName = "External User Id";

	private const string ExternalServiceDomainNamePropertyName = "External Service Domain Name";

	private const string ExternalCertificateThumbprintPropertyName = "External Certificate Thumbprint";

	private const string AuthenticationSchemePropertyName = "Authentication Scheme";

	private const string ExtAuthInfoPropertyName = "Ext Auth Info";

	private const string IdentityProviderPropertyName = "Identity Provider";

	private const string BypassAuthorizationPropertyName = "Bypass Authorization";

	private const string RestrictCatalogPropertyName = "Restrict Catalog";

	private const string AccessModePropertyName = "Access Mode";

	private const string UseAdalCachePropertyName = "UseADALCache";

	private const string IsInternalASAzurePropertyName = "IsInternalASAzure";

	private const string RestrictRolesPropertyName = "Restrict Roles";

	internal const string EffectiveUserNamePropertyName = "EffectiveUserName";

	private const string AuthorizedUserNamePropertyName = "Authorized User Name";

	private const string AuthorizedUserIDPropertyName = "Authorized User Id";

	private const string AuthorizedUserTenantPropertyName = "Authorized User Tenant";

	private const string ASDatabaseAccessTokenPropertyName = "ASDatabaseAccessToken";

	private const string TestConnectionPropertyName = "Test Connection";

	private const string ProtectionLevelNone = "NONE";

	private const string ProtectionLevelConnect = "CONNECT";

	private const string ProtectionLevelIntegrity = "PKT INTEGRITY";

	private const string ProtectionLevelPrivacy = "PKT PRIVACY";

	private const string IntegratedSecuritySspi = "SSPI";

	private const string IntegratedSecurityBasic = "Basic";

	private const string IntegratedSecurityFederated = "Federated";

	private const string IntegratedSecurityClaimsToken = "ClaimsToken";

	private const string IdentityProviderMsoID = "MsoID";

	private const string UserIdentityDefault = "DEFAULT";

	private const string UserIdentityWindows = "Windows Identity";

	private const string UserIdentitySharePointPrincipal = "SharePoint Principal";

	private const string ConnectToDefault = "DEFAULT";

	private const string ConnectToShiloh = "8.0";

	private const string ConnectToYukon = "9.0";

	private const string ConnectToKatmai = "10.0";

	private const string ConnectToDenali = "11.0";

	private const string ConnectToSQL14 = "12.0";

	private const string ConnectToSQL15 = "13.0";

	private const string AutoSyncPeriodNull = "NULL";

	private const string ProtocolFormatDefault = "Default";

	private const string ProtocolFormatXml = "XML";

	private const string ProtocolFormatBinary = "Binary";

	private const string TransportCompressionDefault = "Default";

	private const string TransportCompressionNone = "None";

	private const string TransportCompressionCompressed = "Compressed";

	private const string TransportCompressionGzip = "Gzip";

	private const string ImpersonationLevelAnonymous = "Anonymous";

	private const string ImpersonationLevelIdentify = "Identify";

	private const string ImpersonationLevelImpersonate = "Impersonate";

	private const string ImpersonationLevelDelegate = "Delegate";

	private const string CharacterEncodingDefault = "Default";

	private static MDXMLAPropInfo PropInfo = new MDXMLAPropInfo();

	private string connectionString;

	private ConnectionType connectionType;

	private bool isOnPremFromCloudAccess;

	private AsInstanceType asInstanceType;

	private string dataSource;

	private string location;

	private string server;

	private string instanceName;

	private string port;

	private string userID;

	private string password;

	private string bearerAuthToken;

	private int timeout;

	private int connectTimeout;

	private uint autoSyncPeriod;

	private string catalog;

	private ProtectionLevel protectionLevel;

	private bool protectionLevelWasSet;

	private ConnectTo connectTo;

	private SafetyOptions safetyOptions;

	private bool restrictedClient;

	private ProtocolFormat protocolFormat;

	private TransportCompression transportCompression;

	private int compressionLevel;

	private IntegratedSecurity integratedSecurity;

	private string encryptionPassword;

	private ImpersonationLevel impersonationLevel;

	private string sspi;

	private bool useExistingFile;

	private Encoding characterEncoding;

	private int packetSize;

	private string useEncryptionForData;

	private string innerConnectionString;

	private ListDictionary extendedProperties = new ListDictionary();

	private bool isForSqlBrowser;

	private bool persistSecurityInfo;

	private bool restrictConnectionString;

	private string restrictedConnectionString;

	private bool pwdPresent;

	private string sessionID;

	private bool revertToProcessAccountForConnection;

	private bool allowDelegation;

	private bool useEU;

	private string clientCertificateThumbprint;

	private bool isLightweightConnection;

	private Guid autoGeneratedActivityID = Guid.NewGuid();

	private UserIdentityType userIdentity;

	private string excelSessionId;

	private string certificate;

	private string authenticationScheme;

	private string extAuthInfo;

	private string identityProvider;

	private string bypassAuthorization;

	private string restrictCatalog;

	private string accessMode;

	private string restrictRoles;

	private string externalTenantId;

	private string externalUserId;

	private string externalServiceDomainName;

	private string externalCertificateThumbprint;

	private ListDictionary ixmlaProperties;

	private ListDictionary originalConnStringProps = new ListDictionary();

	private bool iXMLAMode;

	private string authorizedUserName;

	private string authorizedUserID;

	private string authorizedUserTenant;

	private string asdbAccessToken;

	private bool isForTestConnection;

	private string dataSourceVersion;

	private string redirectorAddress;

	private string sandboxPath;

	private bool allowAutoRedirect = true;

	private bool allowPrompt;

	private bool useAdalCache = true;

	private bool isInternalASAzure;

	private string asAzureServerName;

	private static string[] DatasourcePropertyNames = new string[3] { "Data Source", "DataSource", "DSN" };

	private static string[] UserIDPropertyNames = new string[2] { "User ID", "UID" };

	private static string[] PasswordPropertyNames = new string[2] { "Password", "PWD" };

	private static string[] CatalogPropertyNames = new string[3] { "Initial Catalog", "Catalog", "Database" };

	private static string[] PropertyNamesToIgnore = new string[4] { "Provider", "ConnectTo", "DataSourceInfo", "Test Connection" };

	private static readonly XmlaPropsKnownByIXMLA XMLAPropertiesKnownByIXMLA = new XmlaPropsKnownByIXMLA();

	internal string ConnectionString
	{
		get
		{
			if (restrictConnectionString && !persistSecurityInfo && pwdPresent)
			{
				if (string.IsNullOrEmpty(restrictedConnectionString))
				{
					RestrictedConnectionStringBuilder restrictedConnectionStringBuilder = new RestrictedConnectionStringBuilder(connectionString);
					restrictedConnectionString = restrictedConnectionStringBuilder.GetRestricted();
				}
				return restrictedConnectionString;
			}
			return connectionString;
		}
		set
		{
			SetConnectionString(value);
		}
	}

	internal bool RestrictConnectionString
	{
		set
		{
			restrictConnectionString = value;
		}
	}

	internal bool IsForRedirector => redirectorAddress != null;

	internal bool IsEmbedded => string.Compare(server, "$Embedded$", StringComparison.OrdinalIgnoreCase) == 0;

	internal bool IsForSqlBrowser => isForSqlBrowser;

	public ConnectionType ConnectionType => connectionType;

	public string Server => server;

	public string InstanceName => instanceName;

	public string Port => port;

	public string Location => location;

	public int Timeout => timeout;

	public int ConnectTimeout
	{
		get
		{
			return connectTimeout;
		}
		set
		{
			connectTimeout = value;
		}
	}

	public string Catalog => catalog;

	internal bool RevertToProcessAccountForConnection
	{
		get
		{
			return revertToProcessAccountForConnection;
		}
		set
		{
			revertToProcessAccountForConnection = value;
		}
	}

	internal bool AllowDelegation
	{
		get
		{
			return allowDelegation;
		}
		set
		{
			allowDelegation = value;
		}
	}

	internal bool UseEU
	{
		get
		{
			return useEU;
		}
		set
		{
			useEU = value;
		}
	}

	internal bool IsLightweightConnection
	{
		get
		{
			return isLightweightConnection;
		}
		set
		{
			isLightweightConnection = value;
		}
	}

	public bool AllowPrompt => allowPrompt;

	public string UserID => userID;

	public string Password => password;

	public string BearerAuthToken
	{
		get
		{
			return bearerAuthToken;
		}
		set
		{
			bearerAuthToken = value;
		}
	}

	public ProtectionLevel ProtectionLevel => protectionLevel;

	public ProtocolFormat ProtocolFormat => protocolFormat;

	public TransportCompression TransportCompression => transportCompression;

	public int CompressionLevel => compressionLevel;

	public IntegratedSecurity IntegratedSecurity => integratedSecurity;

	internal uint AutoSyncPeriod => autoSyncPeriod;

	internal ConnectTo ConnectTo => connectTo;

	internal SafetyOptions SafetyOptions
	{
		get
		{
			if (safetyOptions != SafetyOptions.Default)
			{
				return safetyOptions;
			}
			return SafetyOptions.Safe;
		}
	}

	internal string AuthorizedUserName => authorizedUserName;

	internal string AuthorizedUserID => authorizedUserID;

	internal string AuthorizedUserTenant => authorizedUserTenant;

	internal string ASDatabaseAccessToken => asdbAccessToken;

	internal bool IsForTestConnection => isForTestConnection;

	internal string RoutingToken { get; set; }

	internal string SessionID => sessionID;

	public string EncryptionPassword => encryptionPassword;

	public ImpersonationLevel ImpersonationLevel => impersonationLevel;

	internal bool RestrictedClient => restrictedClient;

	internal bool IsOnPremFromCloudAccess => isOnPremFromCloudAccess;

	public string Sspi => sspi;

	public bool UseExistingFile => useExistingFile;

	public Encoding CharacterEncoding => characterEncoding;

	public int PacketSize => packetSize;

	internal string ApplicationName => (string)ExtendedProperties["SspropInitAppName"];

	public string ClientCertificateThumbprint => clientCertificateThumbprint;

	internal Guid ClientActivityID
	{
		get
		{
			Guid clientActivityIDInThreadContext = ClientActivityIDInThreadContext;
			if (clientActivityIDInThreadContext != Guid.Empty)
			{
				return clientActivityIDInThreadContext;
			}
			return CurrentActivityID;
		}
	}

	internal Guid CurrentActivityID
	{
		get
		{
			Guid currentActivityIDInThreadContext = CurrentActivityIDInThreadContext;
			if (currentActivityIDInThreadContext != Guid.Empty)
			{
				return currentActivityIDInThreadContext;
			}
			return ActivityIDInThreadContext;
		}
	}

	public string Certificate => certificate;

	public string AuthenticationScheme => authenticationScheme;

	public string ExtAuthInfo => extAuthInfo;

	public string IdentityProvider => identityProvider;

	public string BypassAuthorization => bypassAuthorization;

	public string RestrictCatalog => restrictCatalog;

	public string AccessMode => accessMode;

	public string RestrictRoles => restrictRoles;

	public ListDictionary ExtendedProperties
	{
		get
		{
			if (iXMLAMode)
			{
				return IXMLAProperties;
			}
			return extendedProperties;
		}
	}

	internal string DataSource => dataSource;

	internal string DataSourceVersion
	{
		get
		{
			return dataSourceVersion;
		}
		set
		{
			dataSourceVersion = value;
		}
	}

	internal bool AllowAutoRedirect
	{
		get
		{
			return allowAutoRedirect;
		}
		set
		{
			allowAutoRedirect = value;
		}
	}

	internal string AsAzureServerName
	{
		get
		{
			return asAzureServerName;
		}
		set
		{
			asAzureServerName = value;
		}
	}

	internal bool UseAdalCache
	{
		get
		{
			return useAdalCache;
		}
		set
		{
			useAdalCache = value;
		}
	}

	internal bool IsInternalASAzure
	{
		get
		{
			return isInternalASAzure;
		}
		set
		{
			isInternalASAzure = value;
		}
	}

	internal UserIdentityType UserIdentity => userIdentity;

	internal string ExcelSessionId => excelSessionId;

	internal bool IsSspiAnonymous => string.Compare(sspi, "Anonymous", StringComparison.OrdinalIgnoreCase) == 0;

	internal bool IsServerLocal => server == ".";

	internal bool IsAsAzure
	{
		get
		{
			return asInstanceType == AsInstanceType.AsAzure;
		}
		set
		{
			asInstanceType = (value ? AsInstanceType.AsAzure : AsInstanceType.Other);
		}
	}

	internal bool IXMLAMode
	{
		get
		{
			return iXMLAMode;
		}
		set
		{
			iXMLAMode = value;
		}
	}

	private ListDictionary IXMLAProperties
	{
		get
		{
			if (ixmlaProperties == null)
			{
				FillIXMLAProperties();
			}
			return ixmlaProperties;
		}
	}

	private Guid ClientActivityIDInThreadContext
	{
		get
		{
			try
			{
				object obj = CallContext.LogicalGetData("AnalysisServices.ClientActivityId");
				if (obj != null)
				{
					return (Guid)obj;
				}
			}
			catch
			{
			}
			return Guid.Empty;
		}
	}

	private Guid CurrentActivityIDInThreadContext
	{
		get
		{
			try
			{
				object obj = CallContext.LogicalGetData("AnalysisServices.CurrentActivityId");
				if (obj != null)
				{
					return (Guid)obj;
				}
			}
			catch
			{
			}
			return Guid.Empty;
		}
	}

	private Guid ActivityIDInThreadContext
	{
		get
		{
			if (Trace.CorrelationManager.ActivityId != Guid.Empty)
			{
				return Trace.CorrelationManager.ActivityId;
			}
			return autoGeneratedActivityID;
		}
	}

	private static string Trim(string str)
	{
		if (str == null)
		{
			return null;
		}
		str = str.Trim();
		if (str.Length == 0)
		{
			return null;
		}
		return str;
	}

	internal ConnectionInfo()
	{
		ResetFields();
	}

	public ConnectionInfo(string connectionString)
	{
		SetConnectionString(connectionString);
	}

	internal ConnectionInfo(ConnectionInfo connectionInfo)
		: this(connectionInfo, noTimeout: false)
	{
	}

	internal ConnectionInfo(ConnectionInfo connectionInfo, bool noTimeout)
	{
		CopyConnectionInfo(connectionInfo, this);
		if (noTimeout)
		{
			timeout = 0;
		}
	}

	internal static void ValidateSpecifiedEffectiveUserName(string effectiveUserName)
	{
		SecurityIdentifier user = WindowsIdentity.GetCurrent().User;
		NTAccount nTAccount = new NTAccount(effectiveUserName);
		SecurityIdentifier sid = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
		if (user.CompareTo(sid) != 0)
		{
			throw new AdomdConnectionException(XmlaSR.ConnectionString_LinkFileDupEffectiveUsername);
		}
	}

	private static void CopyConnectionInfo(ConnectionInfo sourceInfo, ConnectionInfo destinationInfo)
	{
		destinationInfo.connectionString = sourceInfo.connectionString;
		destinationInfo.connectionType = sourceInfo.connectionType;
		destinationInfo.asInstanceType = sourceInfo.asInstanceType;
		destinationInfo.dataSource = sourceInfo.dataSource;
		destinationInfo.location = sourceInfo.location;
		destinationInfo.server = sourceInfo.server;
		destinationInfo.instanceName = sourceInfo.instanceName;
		destinationInfo.port = sourceInfo.port;
		destinationInfo.userID = sourceInfo.userID;
		destinationInfo.password = sourceInfo.password;
		destinationInfo.timeout = sourceInfo.timeout;
		destinationInfo.connectTimeout = sourceInfo.connectTimeout;
		destinationInfo.autoSyncPeriod = sourceInfo.autoSyncPeriod;
		destinationInfo.catalog = sourceInfo.catalog;
		destinationInfo.protectionLevel = sourceInfo.protectionLevel;
		destinationInfo.protectionLevelWasSet = sourceInfo.protectionLevelWasSet;
		destinationInfo.connectTo = sourceInfo.connectTo;
		destinationInfo.safetyOptions = sourceInfo.safetyOptions;
		destinationInfo.protocolFormat = sourceInfo.protocolFormat;
		destinationInfo.transportCompression = sourceInfo.transportCompression;
		destinationInfo.compressionLevel = sourceInfo.compressionLevel;
		destinationInfo.integratedSecurity = sourceInfo.integratedSecurity;
		destinationInfo.identityProvider = sourceInfo.identityProvider;
		destinationInfo.encryptionPassword = sourceInfo.encryptionPassword;
		destinationInfo.impersonationLevel = sourceInfo.ImpersonationLevel;
		destinationInfo.sspi = sourceInfo.sspi;
		destinationInfo.useExistingFile = sourceInfo.useExistingFile;
		destinationInfo.characterEncoding = sourceInfo.characterEncoding;
		destinationInfo.packetSize = sourceInfo.packetSize;
		destinationInfo.useEncryptionForData = sourceInfo.useEncryptionForData;
		destinationInfo.innerConnectionString = sourceInfo.innerConnectionString;
		destinationInfo.extendedProperties = CloneListDictionary(sourceInfo.extendedProperties);
		destinationInfo.isForSqlBrowser = sourceInfo.isForSqlBrowser;
		destinationInfo.restrictedClient = sourceInfo.restrictedClient;
		destinationInfo.persistSecurityInfo = sourceInfo.persistSecurityInfo;
		destinationInfo.restrictedConnectionString = sourceInfo.restrictedConnectionString;
		destinationInfo.restrictConnectionString = sourceInfo.restrictConnectionString;
		destinationInfo.pwdPresent = sourceInfo.pwdPresent;
		destinationInfo.sessionID = sourceInfo.sessionID;
		destinationInfo.dataSourceVersion = sourceInfo.dataSourceVersion;
		destinationInfo.redirectorAddress = sourceInfo.redirectorAddress;
		destinationInfo.sandboxPath = sourceInfo.sandboxPath;
		destinationInfo.revertToProcessAccountForConnection = sourceInfo.revertToProcessAccountForConnection;
		destinationInfo.allowDelegation = sourceInfo.allowDelegation;
		destinationInfo.useEU = sourceInfo.useEU;
		destinationInfo.isLightweightConnection = sourceInfo.isLightweightConnection;
		destinationInfo.clientCertificateThumbprint = sourceInfo.clientCertificateThumbprint;
		destinationInfo.userIdentity = sourceInfo.userIdentity;
		destinationInfo.clientCertificateThumbprint = sourceInfo.clientCertificateThumbprint;
		destinationInfo.certificate = sourceInfo.certificate;
		destinationInfo.authenticationScheme = sourceInfo.authenticationScheme;
		destinationInfo.extAuthInfo = sourceInfo.extAuthInfo;
		destinationInfo.identityProvider = sourceInfo.identityProvider;
		destinationInfo.bypassAuthorization = sourceInfo.bypassAuthorization;
		destinationInfo.restrictCatalog = sourceInfo.restrictCatalog;
		destinationInfo.accessMode = sourceInfo.accessMode;
		destinationInfo.restrictRoles = sourceInfo.restrictRoles;
		destinationInfo.RoutingToken = sourceInfo.RoutingToken;
		destinationInfo.allowAutoRedirect = sourceInfo.allowAutoRedirect;
		destinationInfo.allowPrompt = sourceInfo.allowPrompt;
		destinationInfo.useAdalCache = sourceInfo.useAdalCache;
		destinationInfo.isInternalASAzure = sourceInfo.isInternalASAzure;
		destinationInfo.asAzureServerName = sourceInfo.asAzureServerName;
		destinationInfo.ixmlaProperties = CloneListDictionary(sourceInfo.ixmlaProperties);
		destinationInfo.originalConnStringProps = CloneListDictionary(sourceInfo.originalConnStringProps);
		destinationInfo.iXMLAMode = sourceInfo.iXMLAMode;
		destinationInfo.authorizedUserName = sourceInfo.authorizedUserName;
		destinationInfo.authorizedUserID = sourceInfo.authorizedUserID;
		destinationInfo.authorizedUserTenant = sourceInfo.authorizedUserTenant;
		destinationInfo.asdbAccessToken = sourceInfo.asdbAccessToken;
		destinationInfo.isForTestConnection = sourceInfo.isForTestConnection;
	}

	private static ListDictionary CloneListDictionary(ListDictionary original)
	{
		ListDictionary listDictionary = null;
		if (original != null)
		{
			listDictionary = new ListDictionary();
			foreach (object key in original.Keys)
			{
				listDictionary[key] = original[key];
			}
		}
		return listDictionary;
	}

	private void ResetFields()
	{
		asInstanceType = AsInstanceType.Other;
		dataSource = null;
		location = null;
		server = null;
		instanceName = null;
		port = null;
		userID = null;
		password = null;
		timeout = 0;
		connectTimeout = 60;
		autoSyncPeriod = 10000u;
		catalog = null;
		protectionLevel = ProtectionLevel.Privacy;
		protectionLevelWasSet = false;
		connectTo = ConnectTo.Default;
		safetyOptions = SafetyOptions.Default;
		protocolFormat = ProtocolFormat.Default;
		transportCompression = TransportCompression.Default;
		compressionLevel = 0;
		integratedSecurity = IntegratedSecurity.Unspecified;
		encryptionPassword = null;
		impersonationLevel = ImpersonationLevel.Impersonate;
		sspi = "Negotiate";
		useExistingFile = false;
		characterEncoding = Encoding.UTF8;
		packetSize = 4096;
		useEncryptionForData = null;
		innerConnectionString = null;
		isForSqlBrowser = false;
		isLightweightConnection = false;
		restrictedClient = false;
		persistSecurityInfo = false;
		sessionID = null;
		restrictedConnectionString = null;
		restrictConnectionString = false;
		pwdPresent = false;
		dataSourceVersion = null;
		redirectorAddress = null;
		sandboxPath = null;
		clientCertificateThumbprint = null;
		userIdentity = UserIdentityType.WindowsIdentity;
		certificate = null;
		authenticationScheme = null;
		extAuthInfo = null;
		identityProvider = null;
		bypassAuthorization = null;
		restrictCatalog = null;
		accessMode = null;
		restrictRoles = null;
		RoutingToken = null;
		isOnPremFromCloudAccess = false;
		allowAutoRedirect = true;
		allowPrompt = false;
		useAdalCache = true;
		isInternalASAzure = false;
		asAzureServerName = null;
		extendedProperties.Clear();
		ixmlaProperties = null;
		originalConnStringProps.Clear();
		iXMLAMode = false;
		authorizedUserName = null;
		authorizedUserID = null;
		authorizedUserTenant = null;
		asdbAccessToken = null;
		isForTestConnection = false;
	}

	private void SetConnectionString(string cs)
	{
		if (cs == null)
		{
			throw new ArgumentNullException("cs");
		}
		cs = cs.Trim();
		if (cs.Length == 0)
		{
			throw new ArgumentException(XmlaSR.ConnectionString_Invalid);
		}
		ConnectionInfo sourceInfo = new ConnectionInfo(this);
		try
		{
			ResetFields();
			connectionString = cs;
			if (!ParseShortcutForm())
			{
				ParseStringKeyValue(connectionString, HandleKeyValueDuringConnectionStringParsing);
				if (innerConnectionString != null)
				{
					string text = connectionString;
					do
					{
						connectionString = innerConnectionString;
						innerConnectionString = null;
						ParseStringKeyValue(connectionString, HandleKeyValueDuringConnectionStringParsing);
					}
					while (innerConnectionString != null);
					connectionString = text;
				}
				if (dataSource == null)
				{
					dataSource = location;
				}
				if (dataSource == null)
				{
					throw new ArgumentException(XmlaSR.ConnectionString_DataSourceNotSpecified);
				}
				ExtractDataSourceParts(dataSource, location);
			}
			if (string.Compare(server, "(local)", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(server, "local", StringComparison.OrdinalIgnoreCase) == 0)
			{
				server = ".";
			}
			if (useEncryptionForData == bool.TrueString)
			{
				protectionLevel = ProtectionLevel.Privacy;
			}
			else if (!protectionLevelWasSet)
			{
				if (useEncryptionForData == bool.FalseString)
				{
					protectionLevel = ProtectionLevel.Connection;
				}
				else if (connectionType == ConnectionType.Http && !IsHttpsAddress(server) && !IsAsAzureAddress(server))
				{
					protectionLevel = ProtectionLevel.Connection;
				}
			}
			if (connectionType == ConnectionType.Http)
			{
				Uri uri = new Uri(dataSource);
				if (Uri.UriSchemeHttp.Equals(uri.Scheme, StringComparison.OrdinalIgnoreCase) || Uri.UriSchemeHttps.Equals(uri.Scheme, StringComparison.OrdinalIgnoreCase))
				{
					string text2 = uri.Query.Trim();
					if (text2.Length > 1 && text2[0] == '?')
					{
						text2 = text2.Remove(0, 1);
						string[] array = text2.Split('&', ';');
						if (array != null)
						{
							string[] array2 = array;
							foreach (string text3 in array2)
							{
								string[] array3 = text3.Trim().Split(new char[1] { '=' }, StringSplitOptions.RemoveEmptyEntries);
								if (array3.Length != 2)
								{
									continue;
								}
								string value = array3[0].Trim();
								string value2 = array3[1].Trim();
								if ("integratedsecurity".Equals(value, StringComparison.OrdinalIgnoreCase) && "federated".Equals(value2, StringComparison.OrdinalIgnoreCase))
								{
									integratedSecurity = IntegratedSecurity.Federated;
								}
								else if ("identityprovider".Equals(value, StringComparison.OrdinalIgnoreCase))
								{
									if (!"msoid".Equals(value2, StringComparison.OrdinalIgnoreCase))
									{
										throw new ArgumentException(XmlaSR.ConnectionString_InvalidIdentityProviderForIntegratedSecurityFederated);
									}
									identityProvider = value2;
								}
								else if ("userid".Equals(value, StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(userID))
								{
									userID = value2;
								}
								else if ("password".Equals(value, StringComparison.OrdinalIgnoreCase) && string.IsNullOrEmpty(password))
								{
									password = value2;
								}
							}
						}
					}
				}
				if (ASAzureUtility.IsAsAzureInstance(server))
				{
					integratedSecurity = IntegratedSecurity.ClaimsToken;
				}
			}
			if (connectionType == ConnectionType.Native)
			{
				if (integratedSecurity != IntegratedSecurity.Unspecified && integratedSecurity != IntegratedSecurity.Sspi)
				{
					throw new ArgumentException(XmlaSR.ConnectionString_InvalidIntegratedSecurityForNative(integratedSecurity.ToString()));
				}
			}
			else if (connectionType == ConnectionType.Http)
			{
				if (integratedSecurity != IntegratedSecurity.Unspecified && integratedSecurity != IntegratedSecurity.Federated && integratedSecurity != IntegratedSecurity.ClaimsToken && (integratedSecurity != IntegratedSecurity.Sspi || userID != null || password != null))
				{
					throw new ArgumentException(XmlaSR.ConnectionString_InvalidIntegratedSecurityForHttpOrHttps(integratedSecurity.ToString()));
				}
				if (integratedSecurity == IntegratedSecurity.Federated && string.IsNullOrEmpty(identityProvider))
				{
					throw new ArgumentException(XmlaSR.ConnectionString_MissingIdentityProviderForIntegratedSecurityFederated);
				}
				IsAsAzure = ASAzureUtility.IsAsAzureInstance(server);
				if (IsAsAzure)
				{
					if (integratedSecurity != IntegratedSecurity.ClaimsToken && integratedSecurity != IntegratedSecurity.Unspecified)
					{
						throw new ArgumentException(XmlaSR.Authentication_AsAzure_OnlyClaimsTokenSupported);
					}
					if (!ASAzureUtility.DataSourceUriWithOnlyServerName(server, out var serverName))
					{
						throw new NotSupportedException(XmlaSR.ConnectionString_AsAzure_DataSourcePathMoreThanOneSegment);
					}
					integratedSecurity = IntegratedSecurity.ClaimsToken;
					server = ASAzureUtility.ConstructAsAzureSecureServerConnUri(server);
					asAzureServerName = serverName;
					allowAutoRedirect = false;
					bool flag;
					if (IsProcessWithUserInterface())
					{
						allowPrompt = true;
						flag = true;
					}
					else
					{
						allowPrompt = false;
						flag = false;
					}
					useAdalCache = useAdalCache && flag;
					if (!allowPrompt && password == null)
					{
						throw new ArgumentException(XmlaSR.Authentication_ClaimsToken_UserIdAndPasswordRequired);
					}
				}
				if (IsHttpsAddress(server))
				{
					switch (protectionLevel)
					{
					case ProtectionLevel.None:
					case ProtectionLevel.Connection:
					case ProtectionLevel.Integrity:
						throw new ArgumentException(XmlaSR.ConnectionString_InvalidProtectionLevelForHttps(protectionLevel.ToString()));
					}
					if (impersonationLevel == ImpersonationLevel.Anonymous)
					{
						throw new ArgumentException(XmlaSR.ConnectionString_InvalidImpersonationLevelForHttps(ImpersonationLevel.Anonymous.ToString()));
					}
				}
				else
				{
					switch (protectionLevel)
					{
					case ProtectionLevel.None:
					case ProtectionLevel.Integrity:
					case ProtectionLevel.Privacy:
						throw new ArgumentException(XmlaSR.ConnectionString_InvalidProtectionLevelForHttp(protectionLevel.ToString()));
					}
					if (impersonationLevel == ImpersonationLevel.Anonymous || impersonationLevel == ImpersonationLevel.Identify)
					{
						throw new ArgumentException(XmlaSR.ConnectionString_InvalidImpersonationLevelForHttp(impersonationLevel.ToString()));
					}
				}
			}
			if (redirectorAddress == null && dataSourceVersion != null)
			{
				throw new ArgumentException(XmlaSR.ConnectionString_PropertyNotApplicableWithTheDataSourceType("Data Source Version"));
			}
			if (userIdentity == UserIdentityType.SharePointPrincipal && !IsRunningInO15CompatibleFarm())
			{
				throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("User Identity", "SharePoint Principal"));
			}
			if (!extendedProperties.Contains("LocaleIdentifier"))
			{
				extendedProperties["LocaleIdentifier"] = FormattersHelpers.ConvertToXml(CultureInfo.CurrentCulture.LCID);
				SetOriginalConnectionStringValue("LocaleIdentifier", FormattersHelpers.ConvertToXml(CultureInfo.CurrentCulture.LCID));
			}
			if (!extendedProperties.Contains("ClientProcessID") && extendedProperties.Contains("SspropInitAppName"))
			{
				int id = Process.GetCurrentProcess().Id;
				extendedProperties["ClientProcessID"] = FormattersHelpers.ConvertToXml(id);
				SetOriginalConnectionStringValue("ClientProcessID", FormattersHelpers.ConvertToXml(id));
			}
		}
		catch
		{
			CopyConnectionInfo(sourceInfo, this);
			throw;
		}
	}

	private ASLinkFile GetRemoteLinkFile(string dataSource)
	{
		try
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(dataSource);
			httpWebRequest.Credentials = ((userID == null) ? CredentialCache.DefaultCredentials : new NetworkCredential(userID, password));
			httpWebRequest.UserAgent = "ADOMD.NET";
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			using Stream stream = httpWebResponse.GetResponseStream();
			return ASLinkFile.LoadFromStream(stream, throwOnValidationError: true);
		}
		catch (WebException innerException)
		{
			throw new AdomdConnectionException(XmlaSR.ConnectionString_LinkFileDownloadError(dataSource), innerException);
		}
		catch (XmlException innerException2)
		{
			throw new AdomdConnectionException(XmlaSR.ConnectionString_LinkFileParseError(4096), innerException2);
		}
		catch (XmlSchemaException innerException3)
		{
			throw new AdomdConnectionException(XmlaSR.ConnectionString_LinkFileParseError(4096), innerException3);
		}
	}

	internal bool SupportsSharePointAuth()
	{
		if (connectionType == ConnectionType.LocalFarm)
		{
			return true;
		}
		if (IsLinkFile() && IsInO15CompatibleFarm(server))
		{
			return true;
		}
		return false;
	}

	internal bool IsLinkFile()
	{
		bool result = false;
		if (IsHttpAddress(server))
		{
			Uri uri = new Uri(server);
			if (uri.AbsolutePath.EndsWith(".bism", StringComparison.OrdinalIgnoreCase))
			{
				result = true;
			}
		}
		return result;
	}

	internal void ResolveLinkFileDataSource()
	{
		if (!IsLinkFile())
		{
			return;
		}
		AllowDelegation = false;
		revertToProcessAccountForConnection = false;
		ASLinkFile aSLinkFile = GetLocalLinkFile(server);
		if (aSLinkFile.IsFileMalformed)
		{
			throw new AdomdConnectionException(XmlaSR.ConnectionString_LinkFileParseError(4096));
		}
		if (!aSLinkFile.IsInFarm)
		{
			aSLinkFile = GetRemoteLinkFile(server);
		}
		allowDelegation = aSLinkFile.IsDelegationAllowed;
		if (!string.IsNullOrEmpty(aSLinkFile.Server) && IsHttpAddress(aSLinkFile.Server))
		{
			Uri uri = new Uri(aSLinkFile.Server);
			if (uri.AbsolutePath.EndsWith(".bism", StringComparison.OrdinalIgnoreCase))
			{
				throw new AdomdConnectionException(XmlaSR.ConnectionString_LinkFileInvalidServer);
			}
		}
		if (!string.IsNullOrEmpty(aSLinkFile.Database))
		{
			SetCatalog(aSLinkFile.Database);
		}
		ExtractDataSourceParts(aSLinkFile.Server, null);
	}

	internal void TryAddEffectiveUserName()
	{
		if (AllowDelegation && ConnectionType != ConnectionType.Wcf)
		{
			if (!ExtendedProperties.Contains("EffectiveUserName"))
			{
				ExtendedProperties.Add("EffectiveUserName", WindowsIdentity.GetCurrent().Name);
				revertToProcessAccountForConnection = true;
			}
			else
			{
				ValidateSpecifiedEffectiveUserName(ExtendedProperties["EffectiveUserName"].ToString());
				revertToProcessAccountForConnection = true;
			}
		}
	}

	private void XmlWarningValidationCallback(object sender, ValidationEventArgs args)
	{
		throw args.Exception;
	}

	private static void ExtractDataSourceStringParts(string dataSource, out string theServer, out string thePort, out string theInstance)
	{
		theServer = string.Empty;
		thePort = string.Empty;
		theInstance = string.Empty;
		string[] array = dataSource.Split('\\');
		if (array.Length > 2)
		{
			throw new ArgumentException(XmlaSR.ConnectionString_Invalid);
		}
		if (array.Length == 2)
		{
			theInstance = array[1].Trim();
			if (theInstance.Length == 0)
			{
				throw new ArgumentException(XmlaSR.ConnectionString_Invalid);
			}
		}
		dataSource = array[0].Trim();
		array = dataSource.Split(':');
		if (array.Length == 2 || array.Length == 9)
		{
			thePort = array[array.Length - 1].Trim();
			if (string.IsNullOrEmpty(thePort))
			{
				throw new ArgumentException(XmlaSR.ConnectionString_Invalid);
			}
			int length = dataSource.LastIndexOf(':');
			theServer = dataSource.Substring(0, length).Trim();
		}
		else
		{
			if (array.Length > 9)
			{
				throw new ArgumentException(XmlaSR.ConnectionString_Invalid);
			}
			thePort = string.Empty;
			theServer = dataSource;
		}
	}

	internal void ExtractDataSourceParts(string dataSource, string location)
	{
		_ = string.Empty;
		if (dataSource == "*")
		{
			SetServer("*");
			connectionType = ConnectionType.LocalServer;
			return;
		}
		if (IsEmbeddedPath(dataSource))
		{
			if (string.IsNullOrEmpty(Location))
			{
				throw new ArgumentException(XmlaSR.ConnectionString_DataSourceNotSpecified);
			}
			SetServer("$Embedded$");
			connectionType = ConnectionType.LocalCube;
			return;
		}
		if (IsLocalCubeFile(dataSource))
		{
			SetServer(dataSource);
			connectionType = ConnectionType.LocalCube;
			return;
		}
		if (isOnPremFromCloudAccess)
		{
			SetServer(dataSource);
			connectionType = ConnectionType.OnPremFromCloudAccess;
			return;
		}
		if (IsHttpAddress(dataSource))
		{
			Uri uri = new Uri(dataSource);
			if (!uri.AbsolutePath.EndsWith(".bism", StringComparison.OrdinalIgnoreCase))
			{
				connectionType = ConnectionType.Http;
				if (uri.AbsolutePath.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) || uri.AbsolutePath.EndsWith(".xlsb", StringComparison.OrdinalIgnoreCase) || uri.AbsolutePath.EndsWith(".xlsm", StringComparison.OrdinalIgnoreCase))
				{
					string uriString = XmlaHttpUtility.ExtractSessionFromUrl(dataSource, out excelSessionId);
					uri = new Uri(uriString);
					if (!string.IsNullOrEmpty(uri.Query))
					{
						throw new ArgumentException(XmlaSR.ConnectionString_DataSourceTypeDoesntSupportQuery);
					}
					dataSource = uri.GetLeftPart(UriPartial.Path);
					if (IsInO15CompatibleFarm(dataSource))
					{
						connectionType = ConnectionType.LocalFarm;
					}
					else if (IsInLegacyFarm(dataSource))
					{
						connectionType = ConnectionType.Wcf;
					}
					SetCatalog(null);
					sandboxPath = uri.AbsolutePath;
					if (string.Compare(dataSource, 0, "https://", 0, "https://".Length, StringComparison.OrdinalIgnoreCase) == 0)
					{
						redirectorAddress = uri.GetLeftPart(UriPartial.Authority) + "/_vti_bin/PowerPivot/secureredirector.svc";
					}
					else
					{
						redirectorAddress = uri.GetLeftPart(UriPartial.Authority) + "/_vti_bin/PowerPivot/redirector.svc";
					}
				}
			}
			SetServer(dataSource);
			return;
		}
		ExtractDataSourceStringParts(dataSource, out var theServer, out var thePort, out var theInstance);
		if (!string.IsNullOrEmpty(location) && !location.Equals(dataSource))
		{
			ExtractDataSourceStringParts(location, out var theServer2, out var thePort2, out var theInstance2);
			this.location = theServer2.Trim();
			if (string.IsNullOrEmpty(theInstance))
			{
				theInstance = theInstance2;
			}
			if (string.IsNullOrEmpty(thePort))
			{
				thePort = thePort2;
			}
		}
		SetServer(theServer);
		SetPort(thePort);
		SetInstanceName(theInstance);
		connectionType = ConnectionType.Native;
		if (!string.IsNullOrEmpty(server))
		{
			return;
		}
		throw new ArgumentException(XmlaSR.ConnectionString_Invalid);
	}

	internal string GetOnPremConnectionString(out string externalServiceConfiguration)
	{
		if (!IsOnPremFromCloudAccess)
		{
			SetConnectionString(connectionString);
		}
		if (string.IsNullOrEmpty(externalTenantId))
		{
			throw new AdomdConnectionException(XmlaSR.ConnectionString_ExternalConnectionIsIncomplete("External Tenant Id"));
		}
		if (string.IsNullOrEmpty(externalUserId))
		{
			throw new AdomdConnectionException(XmlaSR.ConnectionString_ExternalConnectionIsIncomplete("External User Id"));
		}
		if (string.IsNullOrEmpty(externalServiceDomainName))
		{
			throw new AdomdConnectionException(XmlaSR.ConnectionString_ExternalConnectionIsIncomplete("External Service Domain Name"));
		}
		if (string.IsNullOrEmpty(externalCertificateThumbprint))
		{
			throw new AdomdConnectionException(XmlaSR.ConnectionString_ExternalConnectionIsIncomplete("External Certificate Thumbprint"));
		}
		externalServiceConfiguration = string.Format("{0}={1};{2}={3}", "External Service Domain Name", externalServiceDomainName, "External Certificate Thumbprint", externalCertificateThumbprint);
		DbConnectionStringBuilder dbConnectionStringBuilder = new DbConnectionStringBuilder();
		dbConnectionStringBuilder.ConnectionString = ConnectionString;
		dbConnectionStringBuilder.Remove("External Service Domain Name");
		dbConnectionStringBuilder.Remove("External Certificate Thumbprint");
		return dbConnectionStringBuilder.ConnectionString;
	}

	internal ConnectionInfo CloneForInstanceLookup()
	{
		ConnectionInfo connectionInfo = new ConnectionInfo();
		connectionInfo.server = server;
		if (IsSchannelSspi() && location != null)
		{
			connectionInfo.server = location;
		}
		connectionInfo.instanceName = null;
		connectionInfo.port = ((Port == null) ? 2382.ToString(CultureInfo.InvariantCulture) : Port);
		connectionInfo.location = location;
		connectionInfo.userID = userID;
		connectionInfo.password = password;
		connectionInfo.timeout = timeout;
		connectionInfo.connectTimeout = connectTimeout;
		connectionInfo.autoSyncPeriod = autoSyncPeriod;
		connectionInfo.catalog = null;
		connectionInfo.protectionLevel = protectionLevel;
		connectionInfo.protectionLevelWasSet = protectionLevelWasSet;
		connectionInfo.connectTo = connectTo;
		connectionInfo.safetyOptions = safetyOptions;
		connectionInfo.protocolFormat = protocolFormat;
		connectionInfo.transportCompression = transportCompression;
		connectionInfo.compressionLevel = compressionLevel;
		connectionInfo.integratedSecurity = integratedSecurity;
		connectionInfo.encryptionPassword = encryptionPassword;
		connectionInfo.impersonationLevel = impersonationLevel;
		connectionInfo.sspi = "Negotiate";
		connectionInfo.useExistingFile = useExistingFile;
		connectionInfo.characterEncoding = characterEncoding;
		connectionInfo.packetSize = packetSize;
		connectionInfo.useEncryptionForData = useEncryptionForData;
		connectionInfo.innerConnectionString = null;
		connectionInfo.isForSqlBrowser = true;
		connectionInfo.isLightweightConnection = false;
		connectionInfo.restrictedClient = restrictedClient;
		connectionInfo.authorizedUserName = authorizedUserName;
		connectionInfo.authorizedUserID = authorizedUserID;
		connectionInfo.authorizedUserTenant = authorizedUserTenant;
		connectionInfo.asdbAccessToken = asdbAccessToken;
		connectionInfo.isForTestConnection = isForTestConnection;
		return connectionInfo;
	}

	internal void SetServer(string value)
	{
		server = Trim(value);
	}

	internal void SetInstanceName(string value)
	{
		instanceName = Trim(value);
	}

	internal void SetPort(string value)
	{
		port = Trim(value);
	}

	internal void SetCatalog(string value)
	{
		catalog = value;
		InsertKeyValueIntoHash("Catalog", value);
	}

	internal bool IsSchannelSspi()
	{
		if (string.Compare(sspi, "Schannel", StringComparison.OrdinalIgnoreCase) != 0)
		{
			return string.Compare(sspi, "Microsoft Unified Security Protocol Provider", StringComparison.OrdinalIgnoreCase) == 0;
		}
		return true;
	}

	internal string GetRedirectorUrlForDatabase()
	{
		StringBuilder stringBuilder = new StringBuilder(512);
		stringBuilder.Append(redirectorAddress);
		stringBuilder.Append("/?DataSource=");
		stringBuilder.Append(Uri.EscapeDataString(sandboxPath));
		if (!string.IsNullOrEmpty(dataSourceVersion))
		{
			stringBuilder.Append("&DataSourceVersion=");
			stringBuilder.Append(Uri.EscapeDataString(dataSourceVersion));
		}
		return stringBuilder.ToString();
	}

	internal string GetRedirectorUrlForRedirect(string databaseId, bool specificVersion)
	{
		if (specificVersion)
		{
			return redirectorAddress + "/?DatabaseId=" + databaseId + "&SpecificVersion=true";
		}
		return redirectorAddress + "/?DatabaseId=" + databaseId;
	}

	private static void ParseStringKeyValue(string stringToParse, KeyValueCallback keyValueHandler)
	{
		string text = null;
		string value = null;
		int index = 0;
		int delimiterIndex = 0;
		int valueIndex = 0;
		SkipWhiteSpace(stringToParse, ref index);
		int length = stringToParse.Length;
		char[] array = new char[length - index];
		while (index < length)
		{
			if (stringToParse[index] == ';')
			{
				index++;
				SkipWhiteSpace(stringToParse, ref index);
				continue;
			}
			int bufferOffset = 0;
			DecodeFragment(stringToParse, array, ref bufferOffset, index, '=', ref delimiterIndex);
			if (delimiterIndex == -1)
			{
				throw new ArgumentException(XmlaSR.ConnectionString_ExpectedEqualSignNotFound(index));
			}
			if (bufferOffset == 0)
			{
				throw new ArgumentException(XmlaSR.ConnectionString_PropertyNameNotDefined(delimiterIndex));
			}
			text = new string(array, 0, bufferOffset).TrimEnd(null);
			if (delimiterIndex + 1 == length)
			{
				value = null;
				index = length;
			}
			else
			{
				index = delimiterIndex + 1;
				SkipWhiteSpace(stringToParse, ref index);
				if (index == length)
				{
					value = null;
				}
				else
				{
					ParseValue(stringToParse, ref value, ref index, ref valueIndex);
				}
			}
			keyValueHandler(text, value);
		}
	}

	private void HandleKeyValueDuringConnectionStringParsing(string key, string value)
	{
		if (CheckAndSetDataSource(key, value))
		{
			SetOriginalConnectionStringValue("Data Source", value);
			return;
		}
		if (CheckAndSetLocation(key, value))
		{
			SetOriginalConnectionStringValue("Location", value);
			return;
		}
		if (CheckAndSetUserID(key, value))
		{
			SetOriginalConnectionStringValue("User ID", value);
			return;
		}
		if (CheckAndSetPassword(key, value))
		{
			SetOriginalConnectionStringValue("Password", value);
			return;
		}
		if (CheckAndSetProtectionLevel(key, value))
		{
			SetOriginalConnectionStringValue("Protection Level", value);
			return;
		}
		if (CheckAndSetIntegratedSecurity(key, value))
		{
			SetOriginalConnectionStringValue("Integrated Security", value);
			return;
		}
		if (CheckAndSetConnectTimeout(key, value))
		{
			SetOriginalConnectionStringValue("Connect Timeout", value);
			return;
		}
		if (CheckAndSetAutoSyncPeriod(key, value))
		{
			SetOriginalConnectionStringValue("Auto Synch Period", value);
			return;
		}
		if (CheckAndSetConnectTo(key, value))
		{
			SetOriginalConnectionStringValue("ConnectTo", value);
			return;
		}
		if (CheckAndSetProtocolFormat(key, value))
		{
			SetOriginalConnectionStringValue("Protocol Format", value);
			return;
		}
		if (CheckAndSetTransportCompression(key, value))
		{
			SetOriginalConnectionStringValue("Transport Compression", value);
			return;
		}
		if (CheckAndSetCompressionLevel(key, value))
		{
			SetOriginalConnectionStringValue("Compression Level", value);
			return;
		}
		if (CheckAndSetEncryptionPassword(key, value))
		{
			SetOriginalConnectionStringValue("Encryption Password", value);
			return;
		}
		if (CheckAndSetImpersonationLevel(key, value))
		{
			SetOriginalConnectionStringValue("Impersonation Level", value);
			return;
		}
		if (CheckAndSetRestrictedClient(key, value))
		{
			SetOriginalConnectionStringValue("Restricted Client", value);
			return;
		}
		if (CheckAndSetSspi(key, value))
		{
			SetOriginalConnectionStringValue("SSPI", value);
			return;
		}
		if (CheckAndSetUseExistingFile(key, value))
		{
			SetOriginalConnectionStringValue("UseExistingFile", value);
			return;
		}
		if (CheckAndSetCharacterEncoding(key, value))
		{
			SetOriginalConnectionStringValue("Character Encoding", value);
			return;
		}
		if (CheckAndSetUseEncryptionForData(key, value))
		{
			SetOriginalConnectionStringValue("Use Encryption for Data", value);
			return;
		}
		if (CheckAndSetPacketSize(key, value))
		{
			SetOriginalConnectionStringValue("Packet Size", value);
			return;
		}
		if (CheckAndSetPersistSecurityInfo(key, value))
		{
			SetOriginalConnectionStringValue("Persist Security Info", value);
			return;
		}
		if (CheckAndSetSessionID(key, value))
		{
			SetOriginalConnectionStringValue("SessionID", value);
			return;
		}
		if (CheckAndSetDataSourceVersion(key, value))
		{
			SetOriginalConnectionStringValue("Data Source Version", value);
			return;
		}
		if (CheckAndSetClientCertificateThumbprint(key, value))
		{
			SetOriginalConnectionStringValue("Client Certificate Thumbprint", value);
			return;
		}
		if (CheckAndSetUserIdentity(key, value))
		{
			SetOriginalConnectionStringValue("User Identity", value);
			return;
		}
		if (CheckAndSetExtendedProperties(key, value))
		{
			SetOriginalConnectionStringValue("Extended Properties", value);
			return;
		}
		if (CheckAndSetCertificate(key, value))
		{
			SetOriginalConnectionStringValue("Certificate", value);
			return;
		}
		if (CheckAndSetExternalTenantId(key, value))
		{
			SetOriginalConnectionStringValue("External Tenant Id", value);
			isOnPremFromCloudAccess = true;
			return;
		}
		if (CheckAndSetExternalUserId(key, value))
		{
			SetOriginalConnectionStringValue("External User Id", value);
			isOnPremFromCloudAccess = true;
			return;
		}
		if (CheckAndSetExternalServiceDomainName(key, value))
		{
			SetOriginalConnectionStringValue("External Service Domain Name", value);
			return;
		}
		if (CheckAndSetExternalCertificateThumbprint(key, value))
		{
			SetOriginalConnectionStringValue("External Certificate Thumbprint", value);
			return;
		}
		if (CheckAndSetUseAdalCache(key, value))
		{
			SetOriginalConnectionStringValue("UseADALCache", value);
			return;
		}
		if (CheckAndSetIsInternalASAzure(key, value))
		{
			SetOriginalConnectionStringValue("IsInternalASAzure", value);
			return;
		}
		if (CheckAndSetAuthorizedUserName(key, value))
		{
			SetOriginalConnectionStringValue("Authorized User Name", value);
			return;
		}
		if (CheckAndSetAuthorizedUserID(key, value))
		{
			SetOriginalConnectionStringValue("Authorized User Id", value);
			return;
		}
		if (CheckAndSetAuthorizedUserTenant(key, value))
		{
			SetOriginalConnectionStringValue("Authorized User Tenant", value);
			return;
		}
		if (CheckAndSetASDatabaseAccessToken(key, value))
		{
			SetOriginalConnectionStringValue("ASDatabaseAccessToken", value);
			return;
		}
		if (CheckAndSetIsTestConnectionFlag(key, value))
		{
			SetOriginalConnectionStringValue("Test Connection", value);
			return;
		}
		if (CheckAndSetAuthenticationScheme(key, value))
		{
			SetOriginalConnectionStringValue("Authentication Scheme", value);
			return;
		}
		if (CheckAndSetExtAuthInfo(key, value))
		{
			SetOriginalConnectionStringValue("Ext Auth Info", value);
			return;
		}
		if (CheckAndSetIdentityProvider(key, value))
		{
			SetOriginalConnectionStringValue("Identity Provider", value);
			return;
		}
		if (CheckAndSetBypassAuthorization(key, value))
		{
			SetOriginalConnectionStringValue("Bypass Authorization", value);
			return;
		}
		if (CheckAndSetRestrictCatalog(key, value))
		{
			SetOriginalConnectionStringValue("Restrict Catalog", value);
			return;
		}
		if (CheckAndSetAccessMode(key, value))
		{
			SetOriginalConnectionStringValue("Access Mode", value);
			return;
		}
		if (CheckAndSetRestrictRoles(key, value))
		{
			SetOriginalConnectionStringValue("Restrict Roles", value);
			return;
		}
		if (CheckAndSetSafetyOptions(key, value))
		{
			key = "Safety Options";
		}
		else if (CheckAndSetCatalog(key, value))
		{
			key = "Catalog";
		}
		else
		{
			CheckAndSetTimeout(key, value);
		}
		SetOriginalConnectionStringValue(key, value);
		InsertKeyValueIntoHash(key, value);
	}

	private static void DecodeFragment(string stringToParse, char[] buffer, ref int bufferOffset, int startIndex, char delimiter, ref int delimiterIndex)
	{
		delimiterIndex = -1;
		int i = startIndex;
		for (int length = stringToParse.Length; i < length; i++)
		{
			char c = stringToParse[i];
			if (c == delimiter)
			{
				i++;
				if (i == length || stringToParse[i] != delimiter)
				{
					delimiterIndex = i - 1;
					break;
				}
			}
			buffer[bufferOffset++] = c;
		}
	}

	private static void SkipWhiteSpace(string conString, ref int index)
	{
		while (index < conString.Length)
		{
			char c = conString[index];
			if (c != ' ' && c != '\t')
			{
				break;
			}
			index++;
		}
	}

	private static void ParseValue(string stringToParse, ref string value, ref int index, ref int valueIndex)
	{
		int delimiterIndex = -1;
		char c = stringToParse[index];
		switch (c)
		{
		case ';':
			value = null;
			index++;
			SkipWhiteSpace(stringToParse, ref index);
			return;
		case '"':
		case '\'':
		{
			char[] array = new char[stringToParse.Length - index - 1];
			int bufferOffset = 0;
			DecodeFragment(stringToParse, array, ref bufferOffset, index + 1, c, ref delimiterIndex);
			if (delimiterIndex == -1)
			{
				throw new ArgumentException(XmlaSR.ConnectionString_OpenedQuoteIsNotClosed(c, index));
			}
			value = new string(array, 0, bufferOffset);
			valueIndex = index + 1;
			index = delimiterIndex + 1;
			SkipWhiteSpace(stringToParse, ref index);
			if (index < stringToParse.Length)
			{
				if (stringToParse[index] != ';')
				{
					throw new ArgumentException(XmlaSR.ConnectionString_ExpectedSemicolonNotFound(index));
				}
				index++;
				SkipWhiteSpace(stringToParse, ref index);
			}
			return;
		}
		}
		delimiterIndex = stringToParse.IndexOf(';', index + 1);
		int num = ((delimiterIndex != -1) ? delimiterIndex : stringToParse.Length);
		for (int i = index; i < num; i++)
		{
			char c2 = stringToParse[i];
			if (c2 == '\'' || c2 == '"')
			{
				throw new ArgumentException(XmlaSR.ConnectionString_InvalidCharInUnquotedPropertyValue(c2, i));
			}
		}
		if (delimiterIndex == -1)
		{
			value = stringToParse.Substring(index).TrimEnd(null);
			valueIndex = index;
			index = stringToParse.Length;
		}
		else
		{
			value = stringToParse.Substring(index, delimiterIndex - index).TrimEnd(null);
			valueIndex = index;
			index = delimiterIndex + 1;
			SkipWhiteSpace(stringToParse, ref index);
		}
	}

	private void InsertKeyValueIntoHash(string propName, string propValue)
	{
		string text = null;
		if (PropInfo.Properties.ContainsKey(propName))
		{
			if (!(string.Empty != PropInfo.Properties[propName].ToString()))
			{
				return;
			}
			text = PropInfo.Properties[propName].ToString();
		}
		else
		{
			if (!XmlReader.IsName(propName))
			{
				throw new ArgumentException(XmlaSR.ConnectionString_InvalidPropertyNameFormat(propName));
			}
			text = propName;
		}
		extendedProperties[text] = propValue;
	}

	private bool CheckAndSetDataSource(string key, string value)
	{
		int i = 0;
		for (int num = DatasourcePropertyNames.Length; i < num; i++)
		{
			if (string.Compare(key, DatasourcePropertyNames[i], StringComparison.OrdinalIgnoreCase) == 0)
			{
				dataSource = Trim(value);
				return true;
			}
		}
		return false;
	}

	private bool CheckAndSetLocation(string key, string value)
	{
		if (string.Compare(key, "Location", StringComparison.OrdinalIgnoreCase) == 0)
		{
			location = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetUserID(string key, string value)
	{
		int i = 0;
		for (int num = UserIDPropertyNames.Length; i < num; i++)
		{
			if (string.Compare(key, UserIDPropertyNames[i], StringComparison.OrdinalIgnoreCase) == 0)
			{
				userID = value;
				return true;
			}
		}
		return false;
	}

	private bool CheckAndSetPassword(string key, string value)
	{
		if (IsPassword(key))
		{
			pwdPresent = true;
			password = value;
			return true;
		}
		return false;
	}

	private static bool IsPassword(string key)
	{
		int i = 0;
		for (int num = PasswordPropertyNames.Length; i < num; i++)
		{
			if (string.Compare(key, PasswordPropertyNames[i], StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckAndSetCatalog(string key, string value)
	{
		int i = 0;
		for (int num = CatalogPropertyNames.Length; i < num; i++)
		{
			if (string.Compare(key, CatalogPropertyNames[i], StringComparison.OrdinalIgnoreCase) == 0)
			{
				catalog = value;
				return true;
			}
		}
		return false;
	}

	private bool CheckAndSetProtectionLevel(string key, string value)
	{
		if (string.Compare(key, "Protection Level", StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (string.Compare(value, "NONE", StringComparison.OrdinalIgnoreCase) == 0)
			{
				protectionLevel = ProtectionLevel.None;
			}
			else if (string.Compare(value, "CONNECT", StringComparison.OrdinalIgnoreCase) == 0)
			{
				protectionLevel = ProtectionLevel.Connection;
			}
			else if (string.Compare(value, "PKT INTEGRITY", StringComparison.OrdinalIgnoreCase) == 0)
			{
				protectionLevel = ProtectionLevel.Integrity;
			}
			else
			{
				if (string.Compare(value, "PKT PRIVACY", StringComparison.OrdinalIgnoreCase) != 0)
				{
					throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Protection Level", value));
				}
				protectionLevel = ProtectionLevel.Privacy;
			}
			protectionLevelWasSet = true;
			return true;
		}
		return false;
	}

	private bool CheckAndSetIntegratedSecurity(string key, string value)
	{
		if (string.Compare(key, "Integrated Security", StringComparison.OrdinalIgnoreCase) == 0)
		{
			value = Trim(value);
			if (value == null)
			{
				integratedSecurity = IntegratedSecurity.Unspecified;
			}
			else if (string.Compare(value, "SSPI", StringComparison.OrdinalIgnoreCase) == 0)
			{
				integratedSecurity = IntegratedSecurity.Sspi;
			}
			else if (string.Compare(value, "Basic", StringComparison.OrdinalIgnoreCase) == 0)
			{
				integratedSecurity = IntegratedSecurity.Basic;
			}
			else if (string.Compare(value, "Federated", StringComparison.OrdinalIgnoreCase) == 0)
			{
				integratedSecurity = IntegratedSecurity.Federated;
			}
			else
			{
				if (string.Compare(value, "ClaimsToken", StringComparison.OrdinalIgnoreCase) != 0)
				{
					throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Integrated Security", value));
				}
				integratedSecurity = IntegratedSecurity.ClaimsToken;
			}
			return true;
		}
		return false;
	}

	private bool CheckAndSetConnectTo(string key, string value)
	{
		if (string.Compare(key, "ConnectTo", StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (value == null || value.Length == 0)
			{
				connectTo = ConnectTo.Default;
			}
			else
			{
				value = Trim(value);
				if (string.Compare(value, "DEFAULT", StringComparison.OrdinalIgnoreCase) == 0)
				{
					connectTo = ConnectTo.Default;
				}
				else if (string.Compare(value, "8.0", StringComparison.OrdinalIgnoreCase) == 0)
				{
					connectTo = ConnectTo.Shiloh;
				}
				else if (string.Compare(value, "9.0", StringComparison.OrdinalIgnoreCase) == 0)
				{
					connectTo = ConnectTo.Yukon;
				}
				else if (string.Compare(value, "10.0", StringComparison.OrdinalIgnoreCase) == 0)
				{
					connectTo = ConnectTo.Katmai;
				}
				else if (string.Compare(value, "11.0", StringComparison.OrdinalIgnoreCase) == 0)
				{
					connectTo = ConnectTo.Denali;
				}
				else if (string.Compare(value, "12.0", StringComparison.OrdinalIgnoreCase) == 0)
				{
					connectTo = ConnectTo.SQL14;
				}
				else
				{
					if (string.Compare(value, "13.0", StringComparison.OrdinalIgnoreCase) != 0)
					{
						throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("ConnectTo", value));
					}
					connectTo = ConnectTo.SQL15;
				}
			}
			return true;
		}
		return false;
	}

	private bool CheckAndSetTimeout(string key, string value)
	{
		if (string.Compare(key, "Timeout", StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (value == null || value.Length == 0)
			{
				timeout = 0;
				return true;
			}
			try
			{
				timeout = int.Parse(value, CultureInfo.InvariantCulture);
				return true;
			}
			catch (FormatException innerException)
			{
				throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Timeout", value), innerException);
			}
			catch (OverflowException innerException2)
			{
				throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Timeout", value), innerException2);
			}
		}
		return false;
	}

	private bool CheckAndSetConnectTimeout(string key, string value)
	{
		if (string.Compare(key, "Connect Timeout", StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (value == null || value.Length == 0)
			{
				connectTimeout = 60;
			}
			else
			{
				try
				{
					connectTimeout = int.Parse(value, CultureInfo.InvariantCulture);
				}
				catch (FormatException innerException)
				{
					throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Connect Timeout", value), innerException);
				}
				catch (OverflowException innerException2)
				{
					throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Connect Timeout", value), innerException2);
				}
			}
			return true;
		}
		return false;
	}

	private bool CheckAndSetAutoSyncPeriod(string key, string value)
	{
		if (string.Compare(key, "Auto Synch Period", StringComparison.OrdinalIgnoreCase) == 0)
		{
			try
			{
				if (string.Compare(value, "NULL", StringComparison.OrdinalIgnoreCase) == 0)
				{
					autoSyncPeriod = 0u;
				}
				else
				{
					autoSyncPeriod = uint.Parse(value, CultureInfo.InvariantCulture);
				}
				return true;
			}
			catch (FormatException innerException)
			{
				throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Auto Synch Period", value), innerException);
			}
			catch (OverflowException innerException2)
			{
				throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Auto Synch Period", value), innerException2);
			}
		}
		return false;
	}

	private bool CheckAndSetSafetyOptions(string key, string value)
	{
		if (string.Compare(key, "Safety Options", StringComparison.OrdinalIgnoreCase) == 0)
		{
			uint num = 3u;
			try
			{
				num = uint.Parse(value, CultureInfo.InvariantCulture);
			}
			catch (FormatException innerException)
			{
				throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Safety Options", value), innerException);
			}
			catch (OverflowException innerException2)
			{
				throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Safety Options", value), innerException2);
			}
			switch (num)
			{
			case 1u:
				safetyOptions = SafetyOptions.All;
				break;
			case 0u:
				safetyOptions = SafetyOptions.Default;
				break;
			case 3u:
				safetyOptions = SafetyOptions.None;
				break;
			case 2u:
				safetyOptions = SafetyOptions.Safe;
				break;
			default:
				throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Safety Options", value));
			}
			return true;
		}
		return false;
	}

	private bool CheckAndSetProtocolFormat(string key, string value)
	{
		if (string.Compare(key, "Protocol Format", StringComparison.OrdinalIgnoreCase) == 0)
		{
			value = Trim(value);
			if (string.Compare(value, "Default", StringComparison.OrdinalIgnoreCase) == 0)
			{
				protocolFormat = ProtocolFormat.Default;
			}
			else if (string.Compare(value, "XML", StringComparison.OrdinalIgnoreCase) == 0)
			{
				protocolFormat = ProtocolFormat.Xml;
			}
			else
			{
				if (string.Compare(value, "Binary", StringComparison.OrdinalIgnoreCase) != 0)
				{
					throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue(key, value));
				}
				protocolFormat = ProtocolFormat.Binary;
			}
			return true;
		}
		return false;
	}

	private bool CheckAndSetTransportCompression(string key, string value)
	{
		if (string.Compare(key, "Transport Compression", StringComparison.OrdinalIgnoreCase) == 0)
		{
			value = Trim(value);
			if (string.Compare(value, "Default", StringComparison.OrdinalIgnoreCase) == 0)
			{
				transportCompression = TransportCompression.Default;
			}
			else if (string.Compare(value, "None", StringComparison.OrdinalIgnoreCase) == 0)
			{
				transportCompression = TransportCompression.None;
			}
			else if (string.Compare(value, "Compressed", StringComparison.OrdinalIgnoreCase) == 0)
			{
				transportCompression = TransportCompression.Compressed;
			}
			else
			{
				if (string.Compare(value, "Gzip", StringComparison.OrdinalIgnoreCase) != 0)
				{
					throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue(key, value));
				}
				transportCompression = TransportCompression.Gzip;
			}
			return true;
		}
		return false;
	}

	private bool CheckAndSetCompressionLevel(string key, string value)
	{
		if (string.Compare(key, "Compression Level", StringComparison.OrdinalIgnoreCase) == 0)
		{
			int num;
			try
			{
				num = int.Parse(value, CultureInfo.InvariantCulture);
			}
			catch (FormatException innerException)
			{
				throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue(key, value), innerException);
			}
			catch (OverflowException innerException2)
			{
				throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue(key, value), innerException2);
			}
			if (num < 0 || num > 9)
			{
				throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue(key, value));
			}
			compressionLevel = num;
			return true;
		}
		return false;
	}

	private bool CheckAndSetEncryptionPassword(string key, string value)
	{
		if (string.Compare(key, "Encryption Password", StringComparison.OrdinalIgnoreCase) == 0)
		{
			encryptionPassword = value;
			return true;
		}
		return false;
	}

	private bool CheckAndSetImpersonationLevel(string key, string value)
	{
		if (string.Compare(key, "Impersonation Level", StringComparison.OrdinalIgnoreCase) == 0)
		{
			value = Trim(value);
			if (string.Compare(value, "Anonymous", StringComparison.OrdinalIgnoreCase) == 0)
			{
				impersonationLevel = ImpersonationLevel.Anonymous;
			}
			else if (string.Compare(value, "Identify", StringComparison.OrdinalIgnoreCase) == 0)
			{
				impersonationLevel = ImpersonationLevel.Identify;
			}
			else if (string.Compare(value, "Impersonate", StringComparison.OrdinalIgnoreCase) == 0)
			{
				impersonationLevel = ImpersonationLevel.Impersonate;
			}
			else
			{
				if (string.Compare(value, "Delegate", StringComparison.OrdinalIgnoreCase) != 0)
				{
					throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Impersonation Level", value));
				}
				impersonationLevel = ImpersonationLevel.Delegate;
			}
			return true;
		}
		return false;
	}

	private bool CheckAndSetRestrictedClient(string key, string value)
	{
		if (string.Compare(key, "Restricted Client", StringComparison.OrdinalIgnoreCase) == 0)
		{
			restrictedClient = ParseBool(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetSspi(string key, string value)
	{
		if (string.Compare(key, "SSPI", StringComparison.OrdinalIgnoreCase) == 0)
		{
			value = Trim(value);
			sspi = ((value == null) ? "Negotiate" : value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetUseExistingFile(string key, string value)
	{
		if (string.Compare(key, "UseExistingFile", StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (value == null || value.Length == 0)
			{
				useExistingFile = false;
			}
			else if (string.Compare(value, bool.TrueString, StringComparison.OrdinalIgnoreCase) == 0)
			{
				useExistingFile = true;
			}
			else
			{
				if (string.Compare(value, bool.FalseString, StringComparison.OrdinalIgnoreCase) != 0)
				{
					throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("UseExistingFile", value));
				}
				useExistingFile = false;
			}
			return true;
		}
		return false;
	}

	private bool CheckAndSetCharacterEncoding(string key, string value)
	{
		if (string.Compare(key, "Character Encoding", StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (value == null || value.Length == 0)
			{
				characterEncoding = Encoding.UTF8;
			}
			else if (string.Compare(value, "Default", StringComparison.OrdinalIgnoreCase) == 0)
			{
				characterEncoding = Encoding.UTF8;
			}
			else
			{
				try
				{
					characterEncoding = Encoding.GetEncoding(value);
				}
				catch (NotSupportedException innerException)
				{
					throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Character Encoding", value), innerException);
				}
				catch (ArgumentException innerException2)
				{
					throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Character Encoding", value), innerException2);
				}
			}
			return true;
		}
		return false;
	}

	private bool CheckAndSetUseEncryptionForData(string key, string value)
	{
		if (string.Compare(key, "Use Encryption for Data", StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (value != null && value.Length > 0)
			{
				value = Trim(value);
				if (string.Compare(value, bool.TrueString, StringComparison.OrdinalIgnoreCase) == 0)
				{
					useEncryptionForData = bool.TrueString;
				}
				else
				{
					if (string.Compare(value, bool.FalseString, StringComparison.OrdinalIgnoreCase) != 0)
					{
						throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Use Encryption for Data", value));
					}
					useEncryptionForData = bool.FalseString;
				}
			}
			else
			{
				useEncryptionForData = null;
			}
			return true;
		}
		return false;
	}

	private bool CheckAndSetPacketSize(string key, string value)
	{
		if (string.Compare(key, "Packet Size", StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (value != null && value.Length > 0)
			{
				int num;
				try
				{
					num = int.Parse(value, CultureInfo.InvariantCulture);
				}
				catch (FormatException innerException)
				{
					throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Packet Size", value), innerException);
				}
				catch (OverflowException innerException2)
				{
					throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Packet Size", value), innerException2);
				}
				if (num < 512 || num > 32767)
				{
					throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Packet Size", value));
				}
				packetSize = num;
			}
			else
			{
				packetSize = 4096;
			}
			return true;
		}
		return false;
	}

	private bool CheckAndSetDataSourceVersion(string key, string value)
	{
		if ("Data Source Version".Equals(key, StringComparison.OrdinalIgnoreCase))
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Data Source Version", value));
			}
			dataSourceVersion = value;
			return true;
		}
		return false;
	}

	private bool CheckAndSetUserIdentity(string key, string value)
	{
		if (string.Compare(key, "User Identity", StringComparison.OrdinalIgnoreCase) == 0)
		{
			if (value == null)
			{
				userIdentity = UserIdentityType.WindowsIdentity;
			}
			else if (string.Compare(value, "DEFAULT", StringComparison.OrdinalIgnoreCase) == 0)
			{
				userIdentity = UserIdentityType.WindowsIdentity;
			}
			else if (string.Compare(value, "Windows Identity", StringComparison.OrdinalIgnoreCase) == 0)
			{
				userIdentity = UserIdentityType.WindowsIdentity;
			}
			else
			{
				if (string.Compare(value, "SharePoint Principal", StringComparison.OrdinalIgnoreCase) != 0)
				{
					throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("User Identity", value));
				}
				userIdentity = UserIdentityType.SharePointPrincipal;
			}
			return true;
		}
		return false;
	}

	private bool CheckAndSetUseAdalCache(string key, string value)
	{
		if (string.Compare(key, "UseADALCache", StringComparison.OrdinalIgnoreCase) == 0)
		{
			useAdalCache = ParseBool(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetIsInternalASAzure(string key, string value)
	{
		if (string.Compare(key, "IsInternalASAzure", StringComparison.OrdinalIgnoreCase) == 0)
		{
			isInternalASAzure = ParseBool(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetAuthorizedUserName(string key, string value)
	{
		if (string.Compare(key, "Authorized User Name", StringComparison.OrdinalIgnoreCase) == 0)
		{
			authorizedUserName = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetAuthorizedUserID(string key, string value)
	{
		if (string.Compare(key, "Authorized User Id", StringComparison.OrdinalIgnoreCase) == 0)
		{
			authorizedUserID = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetAuthorizedUserTenant(string key, string value)
	{
		if (string.Compare(key, "Authorized User Tenant", StringComparison.OrdinalIgnoreCase) == 0)
		{
			authorizedUserTenant = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetASDatabaseAccessToken(string key, string value)
	{
		if (string.Compare(key, "ASDatabaseAccessToken", StringComparison.OrdinalIgnoreCase) == 0)
		{
			asdbAccessToken = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetIsTestConnectionFlag(string key, string value)
	{
		if (string.Compare(key, "Test Connection", StringComparison.OrdinalIgnoreCase) == 0)
		{
			isForTestConnection = string.Compare(value, bool.TrueString, StringComparison.OrdinalIgnoreCase) == 0;
			return true;
		}
		return false;
	}

	private bool CheckAndSetClientCertificateThumbprint(string key, string value)
	{
		if (string.Compare(key, "Client Certificate Thumbprint", StringComparison.OrdinalIgnoreCase) == 0)
		{
			clientCertificateThumbprint = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetExtendedProperties(string key, string value)
	{
		if (IsExtendedProperties(key))
		{
			innerConnectionString = value;
			return true;
		}
		return false;
	}

	private static bool IsExtendedProperties(string key)
	{
		if (string.Compare(key, "Extended Properties", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return true;
		}
		return false;
	}

	private bool CheckAndSetPersistSecurityInfo(string key, string value)
	{
		if (string.Compare(key, "Persist Security Info", StringComparison.OrdinalIgnoreCase) == 0)
		{
			value = Trim(value);
			try
			{
				persistSecurityInfo = bool.Parse(value);
			}
			catch (ArgumentNullException)
			{
				throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Persist Security Info", value));
			}
			catch (FormatException)
			{
				throw new ArgumentException(XmlaSR.ConnectionString_UnsupportedPropertyValue("Persist Security Info", value));
			}
			return true;
		}
		return false;
	}

	private bool CheckAndSetSessionID(string key, string value)
	{
		if (string.Compare(key, "SessionID", StringComparison.OrdinalIgnoreCase) == 0)
		{
			sessionID = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetCertificate(string key, string value)
	{
		if (string.Compare(key, "Certificate", StringComparison.OrdinalIgnoreCase) == 0)
		{
			certificate = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetExternalTenantId(string key, string value)
	{
		if (string.Compare(key, "External Tenant Id", StringComparison.OrdinalIgnoreCase) == 0)
		{
			externalTenantId = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetExternalUserId(string key, string value)
	{
		if (string.Compare(key, "External User Id", StringComparison.OrdinalIgnoreCase) == 0)
		{
			externalUserId = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetExternalServiceDomainName(string key, string value)
	{
		if (string.Compare(key, "External Service Domain Name", StringComparison.OrdinalIgnoreCase) == 0)
		{
			externalServiceDomainName = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetExternalCertificateThumbprint(string key, string value)
	{
		if (string.Compare(key, "External Certificate Thumbprint", StringComparison.OrdinalIgnoreCase) == 0)
		{
			externalCertificateThumbprint = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetAuthenticationScheme(string key, string value)
	{
		if (string.Compare(key, "Authentication Scheme", StringComparison.OrdinalIgnoreCase) == 0)
		{
			authenticationScheme = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetExtAuthInfo(string key, string value)
	{
		if (string.Compare(key, "Ext Auth Info", StringComparison.OrdinalIgnoreCase) == 0)
		{
			extAuthInfo = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetIdentityProvider(string key, string value)
	{
		if (string.Compare(key, "Identity Provider", StringComparison.OrdinalIgnoreCase) == 0)
		{
			identityProvider = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetBypassAuthorization(string key, string value)
	{
		if (string.Compare(key, "Bypass Authorization", StringComparison.OrdinalIgnoreCase) == 0)
		{
			bypassAuthorization = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetRestrictCatalog(string key, string value)
	{
		if (string.Compare(key, "Restrict Catalog", StringComparison.OrdinalIgnoreCase) == 0)
		{
			restrictCatalog = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetAccessMode(string key, string value)
	{
		if (string.Compare(key, "Access Mode", StringComparison.OrdinalIgnoreCase) == 0)
		{
			accessMode = Trim(value);
			return true;
		}
		return false;
	}

	private bool CheckAndSetRestrictRoles(string key, string value)
	{
		if (!key.Equals("Restrict Roles", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		restrictRoles = Trim(value);
		return true;
	}

	internal static bool IsHttpAddress(string address)
	{
		if (address == null)
		{
			return false;
		}
		if (string.Compare(address, 0, "http://", 0, "http://".Length, StringComparison.OrdinalIgnoreCase) != 0 && string.Compare(address, 0, "https://", 0, "https://".Length, StringComparison.OrdinalIgnoreCase) != 0)
		{
			return string.Compare(address, 0, "asazure://", 0, "asazure://".Length, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return true;
	}

	internal static bool IsBism(string address)
	{
		if (IsHttpAddress(address) || IsHttpsAddress(address))
		{
			Uri uri = new Uri(address);
			if (uri.AbsolutePath.EndsWith(".bism", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsHttpsAddress(string address)
	{
		if (address != null)
		{
			return string.Compare(address, 0, "https://", 0, "https://".Length, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return false;
	}

	private static bool IsAsAzureAddress(string address)
	{
		if (address != null)
		{
			return string.Compare(address, 0, "asazure://", 0, "asazure://".Length, StringComparison.OrdinalIgnoreCase) == 0;
		}
		return false;
	}

	private bool IsLocalCubeFile(string path)
	{
		if (-1 == path.IndexOfAny(Path.GetInvalidPathChars()))
		{
			return 0 == string.Compare(".cub", Path.GetExtension(path), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private bool IsEmbeddedPath(string path)
	{
		return string.Compare(path, "$Embedded$", StringComparison.OrdinalIgnoreCase) == 0;
	}

	internal static bool IsInO15CompatibleFarm(string path)
	{
		try
		{
			return XmlaClient.SPProxy.IsWorkbookInFarm(path);
		}
		catch
		{
			return false;
		}
	}

	internal bool IsInO15CompatibleFarm()
	{
		try
		{
			return XmlaClient.SPProxy.IsWorkbookInFarm(dataSource);
		}
		catch
		{
			return false;
		}
	}

	internal bool IsRunningInO15CompatibleFarm()
	{
		try
		{
			return XmlaClient.SPProxy.IsRunningInFarm(15);
		}
		catch
		{
			return false;
		}
	}

	private bool IsInLegacyFarm(string path)
	{
		try
		{
			object[] invokeArgs = new object[1] { path };
			return (bool)XmlaClient.InvokeMemberFromWCFXmlaClientClass("IsInFarmHelper", invokeArgs);
		}
		catch
		{
			return false;
		}
	}

	private ASLinkFile GetLocalLinkFile(string filepath)
	{
		ASLinkFile aSLinkFile = ASLinkFile.NotInFarm;
		if (!aSLinkFile.IsInFarm)
		{
			aSLinkFile = GetLocalO15CompatibleLinkFile(filepath);
		}
		if (!aSLinkFile.IsInFarm)
		{
			aSLinkFile = GetLocalLegacyLinkFile(filepath);
		}
		return aSLinkFile;
	}

	private ASLinkFile GetLocalO15CompatibleLinkFile(string filepath)
	{
		try
		{
			ILinkFile linkFile = XmlaClient.SPProxy.GetLinkFile(filepath);
			return new ASLinkFile(linkFile);
		}
		catch
		{
			return ASLinkFile.NotInFarm;
		}
	}

	private ASLinkFile GetLocalLegacyLinkFile(string filepath)
	{
		if (!IsInLegacyFarm(filepath))
		{
			return ASLinkFile.NotInFarm;
		}
		Assembly assembly;
		try
		{
			assembly = Assembly.Load("Microsoft.AnalysisServices.SharePoint.Integration, PublicKeyToken=89845dcd8080cc91, Culture=neutral, Version=13.0.0.0");
		}
		catch (Exception)
		{
			return ASLinkFile.NotInFarm;
		}
		bool flag = false;
		string text = null;
		bool flag2 = false;
		bool flag3 = false;
		Type type = assembly.GetType("Microsoft.AnalysisServices.SharePoint.Integration.ASLinkFile", throwOnError: true, ignoreCase: true);
		object[] array = new object[6] { filepath, flag, server, text, flag2, flag3 };
		type.InvokeMember("ExtractProperties", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, array, CultureInfo.InvariantCulture);
		flag = (bool)array[1];
		server = (string)array[2];
		text = (string)array[3];
		flag2 = (bool)array[4];
		flag3 = (bool)array[5];
		if (!flag)
		{
			return ASLinkFile.NotInFarm;
		}
		if (flag3)
		{
			return ASLinkFile.CreateMalformed(new XmlSchemaException());
		}
		ASLinkFile aSLinkFile = new ASLinkFile();
		aSLinkFile.Server = server;
		aSLinkFile.Database = text;
		aSLinkFile.IsDelegationAllowed = flag2;
		return aSLinkFile;
	}

	private void FillIXMLAProperties()
	{
		StringBuilder stringBuilder = new StringBuilder(string.Empty);
		ixmlaProperties = new ListDictionary();
		foreach (string key in originalConnStringProps.Keys)
		{
			if (ShouldIgnoreProperty(key))
			{
				continue;
			}
			string value = null;
			PropInfo.Properties.TryGetValue(key, out value);
			if (!string.IsNullOrEmpty(value) && !ShouldUseConnectionStringProptrty(value))
			{
				ixmlaProperties[value] = originalConnStringProps[key];
				continue;
			}
			string text2 = originalConnStringProps[key] as string;
			if (text2 == null)
			{
				text2 = string.Empty;
			}
			if (text2.LastIndexOfAny(new char[5] { '=', ';', '\'', '"', ' ' }) > -1)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}='{1}';", key, text2.Replace("'", "''"));
			}
			else
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}={1};", key, text2);
			}
		}
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}='{1}';", "Provider", "MSOLAP.2");
		ixmlaProperties["DataSourceInfo"] = stringBuilder.ToString();
	}

	private bool ShouldIgnoreProperty(string propertyName)
	{
		int i = 0;
		for (int num = PropertyNamesToIgnore.Length; i < num; i++)
		{
			if (string.Compare(PropertyNamesToIgnore[i], propertyName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private bool ShouldUseConnectionStringProptrty(string xmlaProperty)
	{
		return !XMLAPropertiesKnownByIXMLA.Known.ContainsKey(xmlaProperty);
	}

	internal static ConnectionInfo GetModifiedConnectionInfo(ConnectionInfo info, string dataSource)
	{
		ConnectionInfo connectionInfo = new ConnectionInfo(info);
		connectionInfo.SetServer(dataSource);
		connectionInfo.SetInstanceName(null);
		connectionInfo.SetPort(null);
		connectionInfo.connectionType = ConnectionType.LocalCube;
		connectionInfo.connectTo = ConnectTo.SQL15;
		connectionInfo.IXMLAMode = false;
		connectionInfo.dataSource = dataSource;
		connectionInfo.catalog = string.Empty;
		if (connectionInfo.ExtendedProperties.Contains("Catalog"))
		{
			connectionInfo.ExtendedProperties.Remove("Catalog");
		}
		return connectionInfo;
	}

	private static bool TryParseGuid(string strGuid, out Guid guid)
	{
		try
		{
			guid = new Guid(strGuid);
			return true;
		}
		catch
		{
			guid = Guid.Empty;
			return false;
		}
	}

	private bool ParseShortcutForm()
	{
		return false;
	}

	[Conditional("ADOMD")]
	private void SetOriginalConnectionStringValue(string key, string value)
	{
		originalConnStringProps[key] = value;
	}

	private static bool ParseBool(string value)
	{
		value = Trim(value);
		if (value.StartsWith("y", StringComparison.OrdinalIgnoreCase) || value.StartsWith("t", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (int.TryParse(value, out var result))
		{
			return result != 0;
		}
		return false;
	}

	private static bool IsProcessWithUserInterface()
	{
		Process currentProcess = Process.GetCurrentProcess();
		return currentProcess.MainWindowHandle != IntPtr.Zero;
	}
}
