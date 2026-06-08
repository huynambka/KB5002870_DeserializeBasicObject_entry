using System;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal sealed class ODataConnectionFactory
{
	public static ODataConnection CreateODataServiceConnection(ILobSystemInstance lobSystemInstance, ILoadController loadController, ISecureStoreDetails secureStoreDetails)
	{
		ILobSystem lobSystem = lobSystemInstance.GetLobSystem();
		INamedPropertyDictionary properties = ((IMetadataObject)lobSystem).GetProperties();
		INamedPropertyDictionary properties2 = ((IMetadataObject)lobSystemInstance).GetProperties();
		string connectionSettingsId = ODataSystemPropertyParser.GetConnectionSettingsId(properties2);
		ODataConnectionSettings connectionSettings = GetConnectionSettings(properties2, "ODataServiceUrl", "ODataProxyServerConfiguration", "ODataServiceAuthenticationMode", connectionSettingsId, properties, secureStoreDetails);
		CheckAuthenticationMode(connectionSettings.AuthenticationMode);
		Uri uri = GetUri(properties, "ODataServiceMetadataUrl");
		string oDataServiceVersion = ODataSystemPropertyParser.GetODataServiceVersion(properties);
		ODataConnection oDataConnection = null;
		if (connectionSettings.ConnectThroughHybridProxy)
		{
			ULS.SendTraceTag(1442335u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Creating Hybrid ODataConnection for ProxyUri : {0} and TargetUri : {1}", connectionSettings.ProxyUri.OriginalString, connectionSettings.TargetUri.OriginalString);
			oDataConnection = new ODataHybridConnection(loadController, connectionSettings, lobSystem, lobSystemInstance, uri, oDataServiceVersion);
			SetTestDigestInfo(oDataConnection as ODataHybridConnection, properties);
		}
		else
		{
			ULS.SendTraceTag(1442336u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Creating Direct ODataConnection for TargetUri : {0}", connectionSettings.TargetUri.OriginalString);
			oDataConnection = new ODataDirectConnection(loadController, connectionSettings, lobSystem, lobSystemInstance, uri, oDataServiceVersion);
		}
		return oDataConnection;
	}

	public static ODataConnection CreateODataMetadataConnection(ILoadController loadController, ILobSystemStruct lobSystem, INamedPropertyDictionary lobSystemProperties)
	{
		string connectionSettingsId = ODataSystemPropertyParser.GetConnectionSettingsId(lobSystemProperties);
		ODataConnectionSettings metadataConnectionSettings = GetMetadataConnectionSettings(lobSystemProperties, "ODataServiceMetadataUrl", "ODataProxyServerConfiguration", "ODataServiceMetadataAuthenticationMode", connectionSettingsId, lobSystemProperties, null);
		CheckAuthenticationMode(metadataConnectionSettings.AuthenticationMode);
		ODataConnection oDataConnection = null;
		if (metadataConnectionSettings.ConnectThroughHybridProxy)
		{
			ULS.SendTraceTag(1442337u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Creating Hybrid OData Metaadata Connection for ProxyUri : {0} and TargetUri : {1}", metadataConnectionSettings.ProxyUri.OriginalString, metadataConnectionSettings.TargetUri.OriginalString);
			oDataConnection = new ODataHybridConnection(metadataConnectionSettings, lobSystem, lobSystemProperties, loadController);
			SetTestDigestInfo(oDataConnection as ODataHybridConnection, lobSystemProperties);
		}
		else
		{
			ULS.SendTraceTag(1442338u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Creating Direct OData Metadata Connection for TargetUri : {0}", metadataConnectionSettings.TargetUri.OriginalString);
			oDataConnection = new ODataDirectConnection(metadataConnectionSettings, lobSystem, lobSystemProperties, loadController);
		}
		return oDataConnection;
	}

	public static Uri GetODataUriForIntranetCheck(ILobSystemInstance lobSystemInstance)
	{
		INamedPropertyDictionary properties = ((IMetadataObject)lobSystemInstance).GetProperties();
		Uri uri = null;
		if (((IReadOnlyDictionary<string, object>)(object)properties).ContainsKey("ODataConnectionSettingsId"))
		{
			string name = (string)((IReadOnlyDictionary<string, object>)(object)properties)["ODataConnectionSettingsId"];
			ODataConnectionSettings oDataConnectionSettings = ODataConnectionSettingsUtil.GetODataConnectionSettings(name);
			if (oDataConnectionSettings.ConnectThroughHybridProxy)
			{
				return oDataConnectionSettings.ProxyUri;
			}
			return oDataConnectionSettings.TargetUri;
		}
		string uri2 = ODataSystemPropertyParser.GetUri(properties, "ODataServiceUrl");
		return new Uri(uri2);
	}

	public static Uri GetODataMetadataUri(ILobSystem lobSystem)
	{
		return GetUri(((IMetadataObject)lobSystem).GetProperties(), "ODataServiceMetadataUrl");
	}

	private static Uri GetUri(INamedPropertyDictionary namedProperties, string uriProperty)
	{
		Uri uri = null;
		if (((IReadOnlyDictionary<string, object>)(object)namedProperties).ContainsKey("ODataConnectionSettingsId"))
		{
			string name = (string)((IReadOnlyDictionary<string, object>)(object)namedProperties)["ODataConnectionSettingsId"];
			ODataConnectionSettings oDataConnectionSettings = ODataConnectionSettingsUtil.GetODataConnectionSettings(name);
			return oDataConnectionSettings.TargetUri;
		}
		string uri2 = ODataSystemPropertyParser.GetUri(namedProperties, uriProperty);
		return new Uri(uri2);
	}

	private static ODataConnectionSettings GetConnectionSettings(INamedPropertyDictionary namedProperties, string uriProperty, string webProxyProperty, string authenticationModeProperty, string connectionId, INamedPropertyDictionary lobProperties, ISecureStoreDetails ssDetails)
	{
		//IL_00ec: Expected O, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		ODataConnectionSettings oDataConnectionSettings = null;
		if (string.IsNullOrEmpty(connectionId))
		{
			ULS.SendTraceTag(1442339u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Creating instance of ODataConnectionSettings from the BDC Model Lob System Instance properties");
			oDataConnectionSettings = new ODataConnectionSettings();
			string uri = ODataSystemPropertyParser.GetUri(namedProperties, uriProperty);
			oDataConnectionSettings.TargetUri = new Uri(uri);
			ODataAuthenticationMode authenticationMode = (oDataConnectionSettings.AuthenticationMode = ODataSystemPropertyParser.GetAuthenticationMode(namedProperties, authenticationModeProperty));
			if (IsReadCredFromSSO(authenticationMode))
			{
				string ssoProviderTypeName = LobSystemInstancePropertyParser.GetSsoProviderTypeName(namedProperties, "SsoProviderImplementation");
				oDataConnectionSettings.SsoProviderImplementationId = ssoProviderTypeName;
				string ssoApplicationId = LobSystemInstancePropertyParser.GetSsoApplicationId(namedProperties, "SsoApplicationId");
				oDataConnectionSettings.SsoApplicationId = ssoApplicationId;
			}
			oDataConnectionSettings.ExtensionProvider = ODataSystemPropertyParser.GetODataExtensionProviderProperty(lobProperties);
		}
		else
		{
			ULS.SendTraceTag(1442368u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Reaading ODataConnectionSettings with name : {0}", connectionId);
			using (new SPMonitoredScope(true, "ODataConnectionFactory.GetConnectionSettings - Getting ODataConnectionSettings with Credentials from Secure Store", TraceSeverity.Verbose, new SPExecutionTimeCounter(1000u)))
			{
				try
				{
					oDataConnectionSettings = ODataConnectionSettingsUtil.GetODataConnectionSettingsWithCredential(connectionId);
				}
				catch (SecureStoreConnectionSettingsNotFoundException ex)
				{
					SecureStoreConnectionSettingsNotFoundException ex2 = ex;
					ULS.SendTraceTag(1974616u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Connection Setting with Id : '{0}' is missing in Secure Store", connectionId);
					string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataMissingConnectionSetting"), new object[1] { connectionId });
					throw new CannotConnectException(text, (Exception)(object)ex2);
				}
			}
		}
		if (!oDataConnectionSettings.ConnectThroughHybridProxy && IsReadCredFromSSO(oDataConnectionSettings.AuthenticationMode) && oDataConnectionSettings.ServiceCredentials == null && !string.IsNullOrEmpty(oDataConnectionSettings.SsoApplicationId) && !string.IsNullOrEmpty(oDataConnectionSettings.SsoProviderImplementationId))
		{
			ISecureStoreProvider ssoProvider = ODataSsoHelper.GetSsoProvider(oDataConnectionSettings.SsoProviderImplementationId);
			if (ssDetails != null)
			{
				ssDetails.SecureStoreProvider = ssoProvider;
				ssDetails.TargetApplicationId = oDataConnectionSettings.SsoApplicationId;
			}
			oDataConnectionSettings.ServiceCredentials = ODataSsoHelper.GetSecureStoreCredentials(ssoProvider, oDataConnectionSettings.SsoApplicationId);
		}
		ValidateCredentials(oDataConnectionSettings, ssDetails);
		oDataConnectionSettings.WebProxy = ODataSystemPropertyParser.GetWebProxy(namedProperties, webProxyProperty);
		if (oDataConnectionSettings.ConnectThroughHybridProxy)
		{
			ValidateTokenExchange(namedProperties, oDataConnectionSettings.ProxyUri);
		}
		else if (oDataConnectionSettings.AuthenticationMode == ODataAuthenticationMode.Credentials)
		{
			ValidateTokenExchange(namedProperties, oDataConnectionSettings.TargetUri);
		}
		return oDataConnectionSettings;
	}

	private static ODataConnectionSettings GetMetadataConnectionSettings(INamedPropertyDictionary namedProperties, string uriProperty, string webProxyProperty, string authenticationModeProperty, string connectionId, INamedPropertyDictionary lobProperties, ISecureStoreDetails ssDetails)
	{
		//IL_0053: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		ODataConnectionSettings oDataConnectionSettings = null;
		if (string.IsNullOrEmpty(connectionId))
		{
			return GetConnectionSettings(namedProperties, uriProperty, webProxyProperty, authenticationModeProperty, connectionId, lobProperties, ssDetails);
		}
		ODataConnectionSettings oDataConnectionSettings2 = null;
		using (new SPMonitoredScope(true, "ODataConnectionFactory.GetMetadataConnectionSettings - Getting Metadata ConnectionSettings from Secure Store", TraceSeverity.Verbose, new SPExecutionTimeCounter(1000u)))
		{
			try
			{
				oDataConnectionSettings2 = ODataConnectionSettingsUtil.GetMetadataConnectionSettings(connectionId);
			}
			catch (SecureStoreConnectionSettingsNotFoundException ex)
			{
				SecureStoreConnectionSettingsNotFoundException ex2 = ex;
				ULS.SendTraceTag(2183956u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Metadata Connection Settings for Id : '{0}' is missing in Secure Store", connectionId);
				string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataMissingConnectionSetting"), new object[1] { connectionId });
				throw new CannotConnectException(text, (Exception)(object)ex2);
			}
		}
		return GetConnectionSettings(namedProperties, uriProperty, webProxyProperty, authenticationModeProperty, oDataConnectionSettings2.Name, lobProperties, ssDetails);
	}

	private static void ValidateCredentials(ODataConnectionSettings connectionSettings, ISecureStoreDetails ssDetails)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (!connectionSettings.ConnectThroughHybridProxy && IsReadCredFromSSO(connectionSettings.AuthenticationMode) && connectionSettings.ServiceCredentials == null)
		{
			if (ssDetails != null)
			{
				ssDetails.SecureStoreProvider = ODataSsoHelper.GetSsoProvider(connectionSettings.SsoProviderImplementationId);
				ssDetails.TargetApplicationId = connectionSettings.SsoApplicationId;
			}
			throw new SecureStoreCredentialsNotFoundException();
		}
	}

	private static bool IsReadCredFromSSO(ODataAuthenticationMode authenticationMode)
	{
		return authenticationMode.Equals(ODataAuthenticationMode.Credentials) || authenticationMode.Equals(ODataAuthenticationMode.WindowsCredentials) || authenticationMode.Equals(ODataAuthenticationMode.DigestCredentials) || authenticationMode.Equals(ODataAuthenticationMode.ClientCertificate);
	}

	private static void ValidateTokenExchange(INamedPropertyDictionary lobSystemInstanceProperties, Uri serviceUri)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (!ODataSystemPropertyParser.GetBoolean(lobSystemInstanceProperties, "AllowInsecureTokenExchange", defaultValue: false) && serviceUri.Scheme != Uri.UriSchemeHttps)
		{
			ULS.SendTraceTag(1376912u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Endpoint '{0}' is not secure. Set property '{1}' value 'true' for the LobSystemInstance to allow insecure token exchange.", serviceUri.ToString(), "AllowInsecureTokenExchange");
			throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_InsecureTokenExchange"), new object[2]
			{
				serviceUri.ToString(),
				"AllowInsecureTokenExchange"
			}));
		}
	}

	private static void SetTestDigestInfo(ODataHybridConnection newConnection, INamedPropertyDictionary properties)
	{
	}

	private static void CheckAuthenticationMode(ODataAuthenticationMode authMode)
	{
		if (authMode == ODataAuthenticationMode.ClientCertificate)
		{
			ULS.SendTraceTag(2433359u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "OData Connector does not support Client Certificate authentication mode.");
			throw new NotSupportedException();
		}
	}
}
