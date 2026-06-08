using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPSecurityTokenServiceDiscoveryManager
{
	private const string AuthenticationRealmKey = "MS.SP.AuthRealm";

	private static Guid GenevaLogSwitch = new Guid("448451f6-7984-416a-adbe-5fb3f8c38190");

	internal static SPSecurityTokenServiceConnectionInformation DiscoverApplicationSecurityTokenService(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		SPSecurityTokenServiceConnectionInformation connectionInformation = null;
		if (!TryDiscoverApplicationSecurityTokenService(serviceContext, out connectionInformation))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentCulture, "AzureAccessControlServiceIsUnavailable"));
		}
		return connectionInformation;
	}

	internal static bool TryDiscoverApplicationSecurityTokenService(SPServiceContext serviceContext, out SPSecurityTokenServiceConnectionInformation connectionInformation)
	{
		return TryDiscoverApplicationSecurityTokenService(serviceContext, null, out connectionInformation);
	}

	internal static bool TryDiscoverApplicationSecurityTokenService(SPServiceContext serviceContext, SPIdentityContext identityContext, out SPSecurityTokenServiceConnectionInformation connectionInformation)
	{
		if (null == serviceContext)
		{
			ULS.SendTraceTag(7628559u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "The serviceContext is null.");
			throw new ArgumentNullException("serviceContext");
		}
		string text = null;
		if (identityContext != null && identityContext.IsSystemTenant)
		{
			ULS.SendTraceTag(7628560u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Current SPIdentity is system tenant. Identity: '{0}'.", identityContext.IsSystemTenant);
			text = SPFarm.LocalOrThrow.SystemTenantRealm;
			ULS.SendTraceTag(7628561u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "Retrieved system tenant realm for context. HomeRealm: '{0}', Value: '{1}'.", null != text, text);
		}
		else
		{
			text = AuthenticationRealmForContext(serviceContext);
		}
		bool flag = false;
		connectionInformation = null;
		ISecurityTokenServiceDiscoveryProvider discoveryProvider = SPAzureAccessControlServiceApplicationProxy.GetDiscoveryProvider(serviceContext);
		if (discoveryProvider == null)
		{
			ULS.SendTraceTag(21516367u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "Application security token service discovery provider not found.");
		}
		else
		{
			connectionInformation = discoveryProvider.DiscoverSecurityTokenService(text);
		}
		if (connectionInformation == null)
		{
			ULS.SendTraceTag(19798226u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "The security token service endpoint not found.");
		}
		return null != connectionInformation;
	}

	internal static string AuthenticationRealmForContext(SPServiceContext serviceContext)
	{
		string text = null;
		bool realmIsAsumedValue = false;
		return AuthenticationRealmForContext(serviceContext, out realmIsAsumedValue);
	}

	internal static string AuthenticationRealmForContext(SPServiceContext serviceContext, out bool realmIsAsumedValue)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		ULS.SendTraceTag(840154u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Retrieving the authentication realm for context '{0}'.", serviceContext.SiteSubscriptionId.ToString());
		string text = null;
		realmIsAsumedValue = false;
		text = ((!(SPSiteSubscriptionIdentifier.Default != serviceContext.SiteSubscriptionId)) ? SPFarm.LocalOrThrow.AuthenticationRealm : GetAuthenticationRealmForSiteSubscription(serviceContext, out realmIsAsumedValue));
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(840155u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Retrieved the authentication realm for context '{0}' as '{1}'.", serviceContext.SiteSubscriptionId.ToString(), text);
		}
		else
		{
			ULS.SendTraceTag(902735u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "The authentication realm for '{0}' could not be retrieved.", serviceContext.SiteSubscriptionId.ToString());
		}
		return text;
	}

	internal static void SetAuthenticationRealmForContext(SPServiceContext serviceContext, string realm)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		if (SPSiteSubscriptionIdentifier.Default != serviceContext.SiteSubscriptionId)
		{
			SetAuthenticationRealmForSiteSubscription(serviceContext.SiteSubscriptionId, realm);
			return;
		}
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		localOrThrow.AuthenticationRealm = realm;
		localOrThrow.Update();
	}

	private static string GetAuthenticationRealmForSiteSubscription(SPServiceContext serviceContext, out bool realmIsAsumedValue)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		string text = null;
		realmIsAsumedValue = false;
		SPSiteSubscriptionSettings sPSiteSubscriptionSettings = null;
		sPSiteSubscriptionSettings = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenUseSssCache)) ? SPSiteSubscriptionSettings.GetSettings(serviceContext) : SPSiteSubscriptionSettings.GetSettings(serviceContext));
		text = ExtractAuthenticationRealmFromSiteSubscriptionSettings(sPSiteSubscriptionSettings);
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(17400145u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "GetAuthenticationRealmForSiteSubscription: Failed to get auth realm for subscriptionId: '{0}'.", serviceContext.SiteSubscriptionId);
			realmIsAsumedValue = true;
			text = serviceContext.SiteSubscriptionId.ToString();
		}
		else
		{
			ULS.SendTraceTag(18905027u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "GetAuthenticationRealmForSiteSubscription: Got auth realm value for subscriptionId. Value: '{0}', Subscription: '{1}'.", text, serviceContext.SiteSubscriptionId);
			realmIsAsumedValue = false;
		}
		return text;
	}

	internal static bool TryGetAuthenticationRealmForSiteSubscription(SPSiteSubscription siteSubscription, out string realm)
	{
		bool flag = false;
		bool realmIsAsumedValue = false;
		realm = null;
		return TryGetAuthenticationRealmForSiteSubscription(siteSubscription, out realm, out realmIsAsumedValue);
	}

	internal static bool TryGetAuthenticationRealmForSiteSubscription(SPSiteSubscription siteSubscription, out string realm, out bool realmIsAsumedValue)
	{
		bool result = false;
		realm = null;
		realmIsAsumedValue = false;
		if (siteSubscription == null || null == siteSubscription.Id || Guid.Empty == siteSubscription.Id.Id)
		{
			ULS.SendTraceTag(17400146u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "TryGetAuthenticationRealmForSiteSubscription: Invalid site subscription.");
			return result;
		}
		return TryGetAuthenticationRealmForSiteSubscription(siteSubscription.Id, out realm, out realmIsAsumedValue);
	}

	internal static bool TryGetAuthenticationRealmForSiteSubscription(SPSiteSubscriptionIdentifier siteSubscriptionId, out string realm, out bool realmIsAsumedValue)
	{
		bool result = false;
		realm = null;
		realmIsAsumedValue = false;
		if (null == siteSubscriptionId || Guid.Empty == siteSubscriptionId.Id)
		{
			ULS.SendTraceTag(22141149u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "TryGetAuthenticationRealmForSiteSubscription: Invalid site subscription identifier.");
			return result;
		}
		try
		{
			SPSiteSubscriptionSettings sPSiteSubscriptionSettings = null;
			sPSiteSubscriptionSettings = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenUseSssCache)) ? SPSiteSubscriptionSettings.GetSettings(siteSubscriptionId) : SPSiteSubscriptionSettings.GetSettings(siteSubscriptionId));
			string text = ExtractAuthenticationRealmFromSiteSubscriptionSettings(sPSiteSubscriptionSettings);
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(22141150u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "TryGetAuthenticationRealmForSiteSubscription: Failed to get auth realm. Returning subscriptionId instead: '{0}'.", siteSubscriptionId.Id);
				realm = siteSubscriptionId.Id.ToString();
				realmIsAsumedValue = true;
				result = true;
			}
			else
			{
				realm = text;
				realmIsAsumedValue = false;
				result = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22141151u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "TryGetAuthenticationRealmForSiteSubscription: Exception encountered '{0}'. SubscriptionId: '{1}'.", ex.ToString(), siteSubscriptionId.Id);
		}
		return result;
	}

	private static string ExtractAuthenticationRealmFromSiteSubscriptionSettings(SPSiteSubscriptionSettings siteSubscriptionSettings)
	{
		if (siteSubscriptionSettings == null)
		{
			throw new InvalidOperationException();
		}
		string value = string.Empty;
		siteSubscriptionSettings.TryGetAdminProperty("MS.SP.AuthRealm", out value);
		return value;
	}

	private static void SetAuthenticationRealmForSiteSubscription(SPSiteSubscriptionIdentifier siteSubscriptionIdentifier, string realm)
	{
		if (SPSiteSubscriptionIdentifier.Default == siteSubscriptionIdentifier)
		{
			throw new ArgumentOutOfRangeException("siteSubscriptionIdentifier");
		}
		SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
		SPSiteSubscription sPSiteSubscription = SPFarm.LocalOrThrow.SiteSubscriptions[siteSubscriptionIdentifier];
		if (sPSiteSubscription == null)
		{
			throw new ArgumentOutOfRangeException("siteSubscriptionIdentifier");
		}
		SPSiteSubscriptionPropertyCollection adminProperties = localOrThrow.GetAdminProperties(sPSiteSubscription);
		if (adminProperties == null)
		{
			throw new InvalidOperationException();
		}
		realm = SPUtility.ConvertToLowercasePrintableASCII(CultureInfo.CurrentUICulture, realm);
		adminProperties.SetValue("MS.SP.AuthRealm", realm);
		adminProperties.Update();
	}
}
