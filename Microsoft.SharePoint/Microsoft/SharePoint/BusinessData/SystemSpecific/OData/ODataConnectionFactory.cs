using System;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.Infrastructure.Throttle;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003772 RID: 14194
	internal sealed class ODataConnectionFactory
	{
		// Token: 0x06020E12 RID: 134674 RVA: 0x00B63470 File Offset: 0x00B61670
		public static ODataConnection CreateODataServiceConnection(ILobSystemInstance lobSystemInstance, ILoadController loadController, ISecureStoreDetails secureStoreDetails)
		{
			ILobSystem lobSystem = lobSystemInstance.GetLobSystem();
			INamedPropertyDictionary properties = lobSystem.GetProperties();
			INamedPropertyDictionary properties2 = lobSystemInstance.GetProperties();
			string connectionSettingsId = ODataSystemPropertyParser.GetConnectionSettingsId(properties2);
			ODataConnectionSettings connectionSettings = ODataConnectionFactory.GetConnectionSettings(properties2, "ODataServiceUrl", "ODataProxyServerConfiguration", "ODataServiceAuthenticationMode", connectionSettingsId, properties, secureStoreDetails);
			ODataConnectionFactory.CheckAuthenticationMode(connectionSettings.AuthenticationMode);
			Uri uri = ODataConnectionFactory.GetUri(properties, "ODataServiceMetadataUrl");
			string odataServiceVersion = ODataSystemPropertyParser.GetODataServiceVersion(properties);
			ODataConnection odataConnection;
			if (connectionSettings.ConnectThroughHybridProxy)
			{
				ULS.SendTraceTag(1442335U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Creating Hybrid ODataConnection for ProxyUri : {0} and TargetUri : {1}", new object[]
				{
					connectionSettings.ProxyUri.OriginalString,
					connectionSettings.TargetUri.OriginalString
				});
				odataConnection = new ODataHybridConnection(loadController, connectionSettings, lobSystem, lobSystemInstance, uri, odataServiceVersion);
				ODataConnectionFactory.SetTestDigestInfo(odataConnection as ODataHybridConnection, properties);
			}
			else
			{
				ULS.SendTraceTag(1442336U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Creating Direct ODataConnection for TargetUri : {0}", new object[] { connectionSettings.TargetUri.OriginalString });
				odataConnection = new ODataDirectConnection(loadController, connectionSettings, lobSystem, lobSystemInstance, uri, odataServiceVersion);
			}
			return odataConnection;
		}

		// Token: 0x06020E13 RID: 134675 RVA: 0x00B63584 File Offset: 0x00B61784
		public static ODataConnection CreateODataMetadataConnection(ILoadController loadController, ILobSystemStruct lobSystem, INamedPropertyDictionary lobSystemProperties)
		{
			string connectionSettingsId = ODataSystemPropertyParser.GetConnectionSettingsId(lobSystemProperties);
			ODataConnectionSettings metadataConnectionSettings = ODataConnectionFactory.GetMetadataConnectionSettings(lobSystemProperties, "ODataServiceMetadataUrl", "ODataProxyServerConfiguration", "ODataServiceMetadataAuthenticationMode", connectionSettingsId, lobSystemProperties, null);
			ODataConnectionFactory.CheckAuthenticationMode(metadataConnectionSettings.AuthenticationMode);
			ODataConnection odataConnection;
			if (metadataConnectionSettings.ConnectThroughHybridProxy)
			{
				ULS.SendTraceTag(1442337U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Creating Hybrid OData Metaadata Connection for ProxyUri : {0} and TargetUri : {1}", new object[]
				{
					metadataConnectionSettings.ProxyUri.OriginalString,
					metadataConnectionSettings.TargetUri.OriginalString
				});
				odataConnection = new ODataHybridConnection(metadataConnectionSettings, lobSystem, lobSystemProperties, loadController);
				ODataConnectionFactory.SetTestDigestInfo(odataConnection as ODataHybridConnection, lobSystemProperties);
			}
			else
			{
				ULS.SendTraceTag(1442338U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Creating Direct OData Metadata Connection for TargetUri : {0}", new object[] { metadataConnectionSettings.TargetUri.OriginalString });
				odataConnection = new ODataDirectConnection(metadataConnectionSettings, lobSystem, lobSystemProperties, loadController);
			}
			return odataConnection;
		}

		// Token: 0x06020E14 RID: 134676 RVA: 0x00B63654 File Offset: 0x00B61854
		public static Uri GetODataUriForIntranetCheck(ILobSystemInstance lobSystemInstance)
		{
			INamedPropertyDictionary properties = lobSystemInstance.GetProperties();
			Uri uri;
			if (properties.ContainsKey("ODataConnectionSettingsId"))
			{
				string text = (string)properties["ODataConnectionSettingsId"];
				ODataConnectionSettings odataConnectionSettings = ODataConnectionSettingsUtil.GetODataConnectionSettings(text);
				if (odataConnectionSettings.ConnectThroughHybridProxy)
				{
					uri = odataConnectionSettings.ProxyUri;
				}
				else
				{
					uri = odataConnectionSettings.TargetUri;
				}
			}
			else
			{
				string uri2 = ODataSystemPropertyParser.GetUri(properties, "ODataServiceUrl");
				uri = new Uri(uri2);
			}
			return uri;
		}

		// Token: 0x06020E15 RID: 134677 RVA: 0x00B636BF File Offset: 0x00B618BF
		public static Uri GetODataMetadataUri(ILobSystem lobSystem)
		{
			return ODataConnectionFactory.GetUri(lobSystem.GetProperties(), "ODataServiceMetadataUrl");
		}

		// Token: 0x06020E16 RID: 134678 RVA: 0x00B636D4 File Offset: 0x00B618D4
		private static Uri GetUri(INamedPropertyDictionary namedProperties, string uriProperty)
		{
			Uri uri;
			if (namedProperties.ContainsKey("ODataConnectionSettingsId"))
			{
				string text = (string)namedProperties["ODataConnectionSettingsId"];
				ODataConnectionSettings odataConnectionSettings = ODataConnectionSettingsUtil.GetODataConnectionSettings(text);
				uri = odataConnectionSettings.TargetUri;
			}
			else
			{
				string uri2 = ODataSystemPropertyParser.GetUri(namedProperties, uriProperty);
				uri = new Uri(uri2);
			}
			return uri;
		}

		// Token: 0x06020E17 RID: 134679 RVA: 0x00B63724 File Offset: 0x00B61924
		private static ODataConnectionSettings GetConnectionSettings(INamedPropertyDictionary namedProperties, string uriProperty, string webProxyProperty, string authenticationModeProperty, string connectionId, INamedPropertyDictionary lobProperties, ISecureStoreDetails ssDetails)
		{
			ODataConnectionSettings odataConnectionSettings = null;
			if (string.IsNullOrEmpty(connectionId))
			{
				ULS.SendTraceTag(1442339U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Creating instance of ODataConnectionSettings from the BDC Model Lob System Instance properties");
				odataConnectionSettings = new ODataConnectionSettings();
				string uri = ODataSystemPropertyParser.GetUri(namedProperties, uriProperty);
				odataConnectionSettings.TargetUri = new Uri(uri);
				ODataAuthenticationMode authenticationMode = ODataSystemPropertyParser.GetAuthenticationMode(namedProperties, authenticationModeProperty);
				odataConnectionSettings.AuthenticationMode = authenticationMode;
				if (ODataConnectionFactory.IsReadCredFromSSO(authenticationMode))
				{
					string ssoProviderTypeName = LobSystemInstancePropertyParser.GetSsoProviderTypeName(namedProperties, "SsoProviderImplementation");
					odataConnectionSettings.SsoProviderImplementationId = ssoProviderTypeName;
					string ssoApplicationId = LobSystemInstancePropertyParser.GetSsoApplicationId(namedProperties, "SsoApplicationId");
					odataConnectionSettings.SsoApplicationId = ssoApplicationId;
				}
				odataConnectionSettings.ExtensionProvider = ODataSystemPropertyParser.GetODataExtensionProviderProperty(lobProperties);
			}
			else
			{
				ULS.SendTraceTag(1442368U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Reaading ODataConnectionSettings with name : {0}", new object[] { connectionId });
				using (new SPMonitoredScope(true, "ODataConnectionFactory.GetConnectionSettings - Getting ODataConnectionSettings with Credentials from Secure Store", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(1000U)
				}))
				{
					try
					{
						odataConnectionSettings = ODataConnectionSettingsUtil.GetODataConnectionSettingsWithCredential(connectionId);
					}
					catch (SecureStoreConnectionSettingsNotFoundException ex)
					{
						ULS.SendTraceTag(1974616U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Connection Setting with Id : '{0}' is missing in Secure Store", new object[] { connectionId });
						string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataMissingConnectionSetting"), new object[] { connectionId });
						throw new CannotConnectException(text, ex);
					}
				}
			}
			if (!odataConnectionSettings.ConnectThroughHybridProxy && ODataConnectionFactory.IsReadCredFromSSO(odataConnectionSettings.AuthenticationMode) && odataConnectionSettings.ServiceCredentials == null && !string.IsNullOrEmpty(odataConnectionSettings.SsoApplicationId) && !string.IsNullOrEmpty(odataConnectionSettings.SsoProviderImplementationId))
			{
				ISecureStoreProvider ssoProvider = ODataSsoHelper.GetSsoProvider(odataConnectionSettings.SsoProviderImplementationId);
				if (ssDetails != null)
				{
					ssDetails.SecureStoreProvider = ssoProvider;
					ssDetails.TargetApplicationId = odataConnectionSettings.SsoApplicationId;
				}
				odataConnectionSettings.ServiceCredentials = ODataSsoHelper.GetSecureStoreCredentials(ssoProvider, odataConnectionSettings.SsoApplicationId);
			}
			ODataConnectionFactory.ValidateCredentials(odataConnectionSettings, ssDetails);
			odataConnectionSettings.WebProxy = ODataSystemPropertyParser.GetWebProxy(namedProperties, webProxyProperty);
			if (odataConnectionSettings.ConnectThroughHybridProxy)
			{
				ODataConnectionFactory.ValidateTokenExchange(namedProperties, odataConnectionSettings.ProxyUri);
			}
			else if (odataConnectionSettings.AuthenticationMode == ODataAuthenticationMode.Credentials)
			{
				ODataConnectionFactory.ValidateTokenExchange(namedProperties, odataConnectionSettings.TargetUri);
			}
			return odataConnectionSettings;
		}

		// Token: 0x06020E18 RID: 134680 RVA: 0x00B63954 File Offset: 0x00B61B54
		private static ODataConnectionSettings GetMetadataConnectionSettings(INamedPropertyDictionary namedProperties, string uriProperty, string webProxyProperty, string authenticationModeProperty, string connectionId, INamedPropertyDictionary lobProperties, ISecureStoreDetails ssDetails)
		{
			ODataConnectionSettings odataConnectionSettings;
			if (string.IsNullOrEmpty(connectionId))
			{
				odataConnectionSettings = ODataConnectionFactory.GetConnectionSettings(namedProperties, uriProperty, webProxyProperty, authenticationModeProperty, connectionId, lobProperties, ssDetails);
			}
			else
			{
				ODataConnectionSettings odataConnectionSettings2 = null;
				using (new SPMonitoredScope(true, "ODataConnectionFactory.GetMetadataConnectionSettings - Getting Metadata ConnectionSettings from Secure Store", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(1000U)
				}))
				{
					try
					{
						odataConnectionSettings2 = ODataConnectionSettingsUtil.GetMetadataConnectionSettings(connectionId);
					}
					catch (SecureStoreConnectionSettingsNotFoundException ex)
					{
						ULS.SendTraceTag(2183956U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Metadata Connection Settings for Id : '{0}' is missing in Secure Store", new object[] { connectionId });
						string text = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_ODataMissingConnectionSetting"), new object[] { connectionId });
						throw new CannotConnectException(text, ex);
					}
				}
				odataConnectionSettings = ODataConnectionFactory.GetConnectionSettings(namedProperties, uriProperty, webProxyProperty, authenticationModeProperty, odataConnectionSettings2.Name, lobProperties, ssDetails);
			}
			return odataConnectionSettings;
		}

		// Token: 0x06020E19 RID: 134681 RVA: 0x00B63A4C File Offset: 0x00B61C4C
		private static void ValidateCredentials(ODataConnectionSettings connectionSettings, ISecureStoreDetails ssDetails)
		{
			if (!connectionSettings.ConnectThroughHybridProxy)
			{
				bool flag = ODataConnectionFactory.IsReadCredFromSSO(connectionSettings.AuthenticationMode);
				if (flag && connectionSettings.ServiceCredentials == null)
				{
					if (ssDetails != null)
					{
						ssDetails.SecureStoreProvider = ODataSsoHelper.GetSsoProvider(connectionSettings.SsoProviderImplementationId);
						ssDetails.TargetApplicationId = connectionSettings.SsoApplicationId;
					}
					throw new SecureStoreCredentialsNotFoundException();
				}
			}
		}

		// Token: 0x06020E1A RID: 134682 RVA: 0x00B63AA0 File Offset: 0x00B61CA0
		private static bool IsReadCredFromSSO(ODataAuthenticationMode authenticationMode)
		{
			return authenticationMode.Equals(ODataAuthenticationMode.Credentials) || authenticationMode.Equals(ODataAuthenticationMode.WindowsCredentials) || authenticationMode.Equals(ODataAuthenticationMode.DigestCredentials) || authenticationMode.Equals(ODataAuthenticationMode.ClientCertificate);
		}

		// Token: 0x06020E1B RID: 134683 RVA: 0x00B63AFC File Offset: 0x00B61CFC
		private static void ValidateTokenExchange(INamedPropertyDictionary lobSystemInstanceProperties, Uri serviceUri)
		{
			if (!ODataSystemPropertyParser.GetBoolean(lobSystemInstanceProperties, "AllowInsecureTokenExchange", false) && serviceUri.Scheme != Uri.UriSchemeHttps)
			{
				ULS.SendTraceTag(1376912U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Endpoint '{0}' is not secure. Set property '{1}' value 'true' for the LobSystemInstance to allow insecure token exchange.", new object[]
				{
					serviceUri.ToString(),
					"AllowInsecureTokenExchange"
				});
				throw new CannotConnectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_InsecureTokenExchange"), new object[]
				{
					serviceUri.ToString(),
					"AllowInsecureTokenExchange"
				}));
			}
		}

		// Token: 0x06020E1C RID: 134684 RVA: 0x00B63B92 File Offset: 0x00B61D92
		private static void SetTestDigestInfo(ODataHybridConnection newConnection, INamedPropertyDictionary properties)
		{
		}

		// Token: 0x06020E1D RID: 134685 RVA: 0x00B63B94 File Offset: 0x00B61D94
		private static void CheckAuthenticationMode(ODataAuthenticationMode authMode)
		{
			if (authMode == ODataAuthenticationMode.ClientCertificate)
			{
				ULS.SendTraceTag(2433359U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "OData Connector does not support Client Certificate authentication mode.");
				throw new NotSupportedException();
			}
		}
	}
}
