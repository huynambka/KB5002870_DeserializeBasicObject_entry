using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020003A8 RID: 936
	internal static class SPSecurityTokenServiceDiscoveryManager
	{
		// Token: 0x06002CEC RID: 11500 RVA: 0x001F1554 File Offset: 0x001EF754
		internal static SPSecurityTokenServiceConnectionInformation DiscoverApplicationSecurityTokenService(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			SPSecurityTokenServiceConnectionInformation spsecurityTokenServiceConnectionInformation = null;
			if (!SPSecurityTokenServiceDiscoveryManager.TryDiscoverApplicationSecurityTokenService(serviceContext, out spsecurityTokenServiceConnectionInformation))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "AzureAccessControlServiceIsUnavailable", new object[0]));
			}
			return spsecurityTokenServiceConnectionInformation;
		}

		// Token: 0x06002CED RID: 11501 RVA: 0x001F159D File Offset: 0x001EF79D
		internal static bool TryDiscoverApplicationSecurityTokenService(SPServiceContext serviceContext, out SPSecurityTokenServiceConnectionInformation connectionInformation)
		{
			return SPSecurityTokenServiceDiscoveryManager.TryDiscoverApplicationSecurityTokenService(serviceContext, null, out connectionInformation);
		}

		// Token: 0x06002CEE RID: 11502 RVA: 0x001F15A8 File Offset: 0x001EF7A8
		internal static bool TryDiscoverApplicationSecurityTokenService(SPServiceContext serviceContext, SPIdentityContext identityContext, out SPSecurityTokenServiceConnectionInformation connectionInformation)
		{
			if (null == serviceContext)
			{
				ULS.SendTraceTag(7628559U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "The serviceContext is null.");
				throw new ArgumentNullException("serviceContext");
			}
			string text;
			if (identityContext != null && identityContext.IsSystemTenant)
			{
				ULS.SendTraceTag(7628560U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Current SPIdentity is system tenant. Identity: '{0}'.", new object[] { identityContext.IsSystemTenant });
				text = SPFarm.LocalOrThrow.SystemTenantRealm;
				ULS.SendTraceTag(7628561U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Retrieved system tenant realm for context. HomeRealm: '{0}', Value: '{1}'.", new object[]
				{
					null != text,
					text
				});
			}
			else
			{
				text = SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext);
			}
			connectionInformation = null;
			ISecurityTokenServiceDiscoveryProvider discoveryProvider = SPAzureAccessControlServiceApplicationProxy.GetDiscoveryProvider(serviceContext);
			if (discoveryProvider == null)
			{
				ULS.SendTraceTag(21516367U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Application security token service discovery provider not found.");
			}
			else
			{
				connectionInformation = discoveryProvider.DiscoverSecurityTokenService(text);
			}
			if (connectionInformation == null)
			{
				ULS.SendTraceTag(19798226U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "The security token service endpoint not found.");
			}
			return null != connectionInformation;
		}

		// Token: 0x06002CEF RID: 11503 RVA: 0x001F16B8 File Offset: 0x001EF8B8
		internal static string AuthenticationRealmForContext(SPServiceContext serviceContext)
		{
			bool flag = false;
			return SPSecurityTokenServiceDiscoveryManager.AuthenticationRealmForContext(serviceContext, out flag);
		}

		// Token: 0x06002CF0 RID: 11504 RVA: 0x001F16D4 File Offset: 0x001EF8D4
		internal static string AuthenticationRealmForContext(SPServiceContext serviceContext, out bool realmIsAsumedValue)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			ULS.SendTraceTag(840154U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Retrieving the authentication realm for context '{0}'.", new object[] { serviceContext.SiteSubscriptionId.ToString() });
			realmIsAsumedValue = false;
			string text;
			if (SPSiteSubscriptionIdentifier.Default != serviceContext.SiteSubscriptionId)
			{
				text = SPSecurityTokenServiceDiscoveryManager.GetAuthenticationRealmForSiteSubscription(serviceContext, out realmIsAsumedValue);
			}
			else
			{
				text = SPFarm.LocalOrThrow.AuthenticationRealm;
			}
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(840155U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Retrieved the authentication realm for context '{0}' as '{1}'.", new object[]
				{
					serviceContext.SiteSubscriptionId.ToString(),
					text
				});
			}
			else
			{
				ULS.SendTraceTag(902735U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "The authentication realm for '{0}' could not be retrieved.", new object[] { serviceContext.SiteSubscriptionId.ToString() });
			}
			return text;
		}

		// Token: 0x06002CF1 RID: 11505 RVA: 0x001F17B4 File Offset: 0x001EF9B4
		internal static void SetAuthenticationRealmForContext(SPServiceContext serviceContext, string realm)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			if (SPSiteSubscriptionIdentifier.Default != serviceContext.SiteSubscriptionId)
			{
				SPSecurityTokenServiceDiscoveryManager.SetAuthenticationRealmForSiteSubscription(serviceContext.SiteSubscriptionId, realm);
				return;
			}
			SPFarm localOrThrow = SPFarm.LocalOrThrow;
			localOrThrow.AuthenticationRealm = realm;
			localOrThrow.Update();
		}

		// Token: 0x06002CF2 RID: 11506 RVA: 0x001F1808 File Offset: 0x001EFA08
		private static string GetAuthenticationRealmForSiteSubscription(SPServiceContext serviceContext, out bool realmIsAsumedValue)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			realmIsAsumedValue = false;
			SPSiteSubscriptionSettings spsiteSubscriptionSettings;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenUseSssCache))
			{
				spsiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(serviceContext);
			}
			else
			{
				spsiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(serviceContext);
			}
			string text = SPSecurityTokenServiceDiscoveryManager.ExtractAuthenticationRealmFromSiteSubscriptionSettings(spsiteSubscriptionSettings);
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(17400145U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "GetAuthenticationRealmForSiteSubscription: Failed to get auth realm for subscriptionId: '{0}'.", new object[] { serviceContext.SiteSubscriptionId });
				realmIsAsumedValue = true;
				text = serviceContext.SiteSubscriptionId.ToString();
			}
			else
			{
				ULS.SendTraceTag(18905027U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "GetAuthenticationRealmForSiteSubscription: Got auth realm value for subscriptionId. Value: '{0}', Subscription: '{1}'.", new object[] { text, serviceContext.SiteSubscriptionId });
				realmIsAsumedValue = false;
			}
			return text;
		}

		// Token: 0x06002CF3 RID: 11507 RVA: 0x001F18C4 File Offset: 0x001EFAC4
		internal static bool TryGetAuthenticationRealmForSiteSubscription(SPSiteSubscription siteSubscription, out string realm)
		{
			bool flag = false;
			realm = null;
			return SPSecurityTokenServiceDiscoveryManager.TryGetAuthenticationRealmForSiteSubscription(siteSubscription, out realm, out flag);
		}

		// Token: 0x06002CF4 RID: 11508 RVA: 0x001F18E4 File Offset: 0x001EFAE4
		internal static bool TryGetAuthenticationRealmForSiteSubscription(SPSiteSubscription siteSubscription, out string realm, out bool realmIsAsumedValue)
		{
			bool flag = false;
			realm = null;
			realmIsAsumedValue = false;
			if (siteSubscription == null || null == siteSubscription.Id || Guid.Empty == siteSubscription.Id.Id)
			{
				ULS.SendTraceTag(17400146U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "TryGetAuthenticationRealmForSiteSubscription: Invalid site subscription.");
				return flag;
			}
			return SPSecurityTokenServiceDiscoveryManager.TryGetAuthenticationRealmForSiteSubscription(siteSubscription.Id, out realm, out realmIsAsumedValue);
		}

		// Token: 0x06002CF5 RID: 11509 RVA: 0x001F1948 File Offset: 0x001EFB48
		internal static bool TryGetAuthenticationRealmForSiteSubscription(SPSiteSubscriptionIdentifier siteSubscriptionId, out string realm, out bool realmIsAsumedValue)
		{
			bool flag = false;
			realm = null;
			realmIsAsumedValue = false;
			if (null == siteSubscriptionId || Guid.Empty == siteSubscriptionId.Id)
			{
				ULS.SendTraceTag(22141149U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "TryGetAuthenticationRealmForSiteSubscription: Invalid site subscription identifier.");
				return flag;
			}
			try
			{
				SPSiteSubscriptionSettings spsiteSubscriptionSettings;
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenUseSssCache))
				{
					spsiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscriptionId);
				}
				else
				{
					spsiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscriptionId);
				}
				string text = SPSecurityTokenServiceDiscoveryManager.ExtractAuthenticationRealmFromSiteSubscriptionSettings(spsiteSubscriptionSettings);
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(22141150U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "TryGetAuthenticationRealmForSiteSubscription: Failed to get auth realm. Returning subscriptionId instead: '{0}'.", new object[] { siteSubscriptionId.Id });
					realm = siteSubscriptionId.Id.ToString();
					realmIsAsumedValue = true;
					flag = true;
				}
				else
				{
					realm = text;
					realmIsAsumedValue = false;
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22141151U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "TryGetAuthenticationRealmForSiteSubscription: Exception encountered '{0}'. SubscriptionId: '{1}'.", new object[]
				{
					ex.ToString(),
					siteSubscriptionId.Id
				});
			}
			return flag;
		}

		// Token: 0x06002CF6 RID: 11510 RVA: 0x001F1A64 File Offset: 0x001EFC64
		private static string ExtractAuthenticationRealmFromSiteSubscriptionSettings(SPSiteSubscriptionSettings siteSubscriptionSettings)
		{
			if (siteSubscriptionSettings == null)
			{
				throw new InvalidOperationException();
			}
			string empty = string.Empty;
			siteSubscriptionSettings.TryGetAdminProperty("MS.SP.AuthRealm", out empty);
			return empty;
		}

		// Token: 0x06002CF7 RID: 11511 RVA: 0x001F1A90 File Offset: 0x001EFC90
		private static void SetAuthenticationRealmForSiteSubscription(SPSiteSubscriptionIdentifier siteSubscriptionIdentifier, string realm)
		{
			if (SPSiteSubscriptionIdentifier.Default == siteSubscriptionIdentifier)
			{
				throw new ArgumentOutOfRangeException("siteSubscriptionIdentifier");
			}
			SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
			SPSiteSubscription spsiteSubscription = SPFarm.LocalOrThrow.SiteSubscriptions[siteSubscriptionIdentifier];
			if (spsiteSubscription == null)
			{
				throw new ArgumentOutOfRangeException("siteSubscriptionIdentifier");
			}
			SPSiteSubscriptionPropertyCollection adminProperties = localOrThrow.GetAdminProperties(spsiteSubscription);
			if (adminProperties == null)
			{
				throw new InvalidOperationException();
			}
			realm = SPUtility.ConvertToLowercasePrintableASCII(CultureInfo.CurrentUICulture, realm);
			adminProperties.SetValue("MS.SP.AuthRealm", realm);
			adminProperties.Update();
		}

		// Token: 0x04002099 RID: 8345
		private const string AuthenticationRealmKey = "MS.SP.AuthRealm";

		// Token: 0x0400209A RID: 8346
		private static Guid GenevaLogSwitch = new Guid("448451f6-7984-416a-adbe-5fb3f8c38190");
	}
}
