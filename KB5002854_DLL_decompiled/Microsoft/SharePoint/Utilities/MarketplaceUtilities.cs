using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint.Utilities;

internal static class MarketplaceUtilities
{
	public static bool IsCriticalException(Exception exception)
	{
		Type type = exception.GetType();
		if (!type.Equals(typeof(StackOverflowException)) && !type.Equals(typeof(OutOfMemoryException)) && !type.Equals(typeof(InvalidProgramException)))
		{
			return type.Equals(typeof(ThreadAbortException));
		}
		return true;
	}

	public static void DemandCorpGallerySite(SPWeb web)
	{
		if (!SPCorporateCuratedGallerySettingsFactory.IsSPCorporateCuratedGallery(web.Site) && web.ParentWeb == null)
		{
			throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppApproval_CorpGallerySiteOnly"));
		}
	}

	public static void DemandSiteAdmin(SPWeb web)
	{
		if (!web.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppApproval_CorpGallerySiteAdminsOnly"));
		}
	}

	public static void DemandAppPermissionFlowEnabled()
	{
		if (!SPAppApprovalUtility.IsAppPermissionRequestFlowEnabled(SPContext.Current))
		{
			ULS.SendTraceTag(3540826u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "A UI entry point was encountered by the user for the app permission request flow but this feature is currently dark.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppApproval_AppPermissionRequestFlowNotTurnedOn"));
		}
	}

	internal static void AutoInstallApp(string webUrl, string appCatalogId, string productId, SPAppMetadataCatalogType appCatalog, string oauthAppId, SPTenantAppInstanceData tenantDeployData)
	{
		ULS.SendTraceTag(3674336u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Starting to auto-install app to web at url '{0}' with appCatalogId:{1}, productId:{2}, appCatalog:{3}, oauthAppId:{4}, tenantDeploy:{5}", webUrl, appCatalogId, productId, appCatalog.ToString(), oauthAppId, (null != tenantDeployData).ToString());
		if (SPAppMetadataCatalogType.SharePoint == appCatalog)
		{
			throw new SPException("Cannot auto-install SP OOB apps like list/libraries and appified features.");
		}
		if (!Guid.TryParse(productId, out var result))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_InvalidProductID", productId));
		}
		using SPSite sPSite = new SPSite(webUrl);
		using SPWeb sPWeb = sPSite.OpenWeb();
		if ((SPAppMetadataCatalogType.Corporate == appCatalog || tenantDeployData != null) && !SPTenantCorporateCatalogAccessor.IsCorporateCatalogOn(sPWeb))
		{
			throw new SPException("Cannot tenant deploy or install from app catalog when the app catalog is not available.");
		}
		if (tenantDeployData != null && SPCorporateCuratedGallerySettingsFactory.GetSettings(sPSite).HostSiteId != sPSite.ID)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "TenantScopedAppNotCorporateGallerySite"));
		}
		SPAppInstance instance = null;
		if (!TryGetAppInstance(sPWeb, result, out instance) || instance == null)
		{
			if (appCatalog == SPAppMetadataCatalogType.OfficeOnline)
			{
				if (string.IsNullOrEmpty(appCatalogId))
				{
					throw new SPException("A non-empty app Catalog Id (asset ID) needs to be provided to auto-install from Office.com.");
				}
				string fakeAutoInstallLicenseToken = GetFakeAutoInstallLicenseToken(appCatalogId, productId, GetDeploymentId(sPWeb).ToString("B", CultureInfo.InvariantCulture));
				string contentMarket = sPWeb.LanguageCulture.ToString();
				string twoLetterISORegionName = new RegionInfo(sPWeb.LanguageCulture.ToString()).TwoLetterISORegionName;
				SPAppLicense license = SPAppLicense.CreateAppLicenseFromEntitlementToken(fakeAutoInstallLicenseToken, contentMarket, twoLetterISORegionName);
				SPAppMetadataDetail appDetails = null;
				OfficeProxy.GetAppDetails(sPWeb, twoLetterISORegionName, contentMarket, appCatalogId, out appDetails);
				if (!TryImportLicense(sPWeb, license, contentMarket, twoLetterISORegionName, appDetails.BasicDetails.Title, appDetails.BasicDetails.ThumbnailUrl, appDetails.BasicDetails.Publisher, appDetails.SubType))
				{
					throw new SPException(string.Format(CultureInfo.InvariantCulture, "Unable to import the fake auto-install license token for asset id '{0}'", new object[1] { appCatalogId }));
				}
			}
			else if (SPAppMetadataCatalogType.Corporate == appCatalog && string.IsNullOrEmpty(appCatalogId))
			{
				using SPTenantCorporateCatalogAccessor sPTenantCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(sPWeb);
				appCatalogId = sPTenantCorporateCatalogAccessor.GetAppIdWithProductID(productId, null);
				if (string.IsNullOrEmpty(appCatalogId))
				{
					throw new SPException(string.Format(CultureInfo.InvariantCulture, "Cannot find app with product id '{0}' in app catalog.", new object[1] { productId }));
				}
			}
			TriggerAppInstall(sPWeb, productId, appCatalog, oauthAppId, isUpgrade: false, CultureInfo.InvariantCulture);
		}
		if (tenantDeployData != null)
		{
			if (instance == null && (!TryGetAppInstance(sPWeb, result, out instance) || instance == null))
			{
				throw new SPException("Cannot find the app instance in order to tenant deploy it.");
			}
			tenantDeployData.SetWebPermission(sPWeb, instance);
			string dataContractObjectAsXmlString = SPUtilityInternal.GetDataContractObjectAsXmlString(tenantDeployData);
			SprocWrappers.SetTenantAppDataOnAppInstance(sPWeb.Site.SqlSession, sPWeb.Site.ID, instance.Id, dataContractObjectAsXmlString);
			AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(sPWeb);
			appRegistrationAdmin.UpdateAppDeploymentData(instance.AppPrincipalId, instance.Id, dataContractObjectAsXmlString);
		}
	}

	internal static void TriggerAppInstall(SPWeb web, string appCatalogId, SPAppMetadataCatalogType appCatalog, string oauthAppId, bool isUpgrade, CultureInfo installationCulture)
	{
		switch (appCatalog)
		{
		case SPAppMetadataCatalogType.OfficeOnline:
		{
			Guid productId = Guid.Parse(appCatalogId);
			StartAppDownload(web, productId, oauthAppId, isUpgrade, installationCulture);
			break;
		}
		case SPAppMetadataCatalogType.SiteCollectionCorporate:
		{
			using SPSiteCollectionCorporateCatalogAccessor sPSiteCollectionCorporateCatalogAccessor = new SPSiteCollectionCorporateCatalogAccessor(web);
			Stream appPackage2 = sPSiteCollectionCorporateCatalogAccessor.GetAppPackage(appCatalogId);
			SPAppMetadataDetail appDetails2 = sPSiteCollectionCorporateCatalogAccessor.GetAppDetails(appCatalogId);
			InstallAppSynchronously(web, appPackage2, oauthAppId, appDetails2.ProductId, isUpgrade, installationCulture, SPAppSource.SiteCollectionCorporateCatalog);
			break;
		}
		case SPAppMetadataCatalogType.Corporate:
		{
			using SPTenantCorporateCatalogAccessor sPTenantCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(web);
			Stream appPackage = sPTenantCorporateCatalogAccessor.GetAppPackage(appCatalogId);
			SPAppMetadataDetail appDetails = sPTenantCorporateCatalogAccessor.GetAppDetails(appCatalogId);
			InstallAppSynchronously(web, appPackage, oauthAppId, appDetails.ProductId, isUpgrade, installationCulture, SPAppSource.CorporateCatalog);
			break;
		}
		default:
			throw new NotSupportedException();
		}
	}

	internal static bool TryVerifyEntitlement(string rawXMLEntitlementToken, string contentMarket, out SPAppLicense licenseResponse, out RequestStatus tokenStatus)
	{
		licenseResponse = null;
		tokenStatus = RequestStatus.Malformed;
		try
		{
			OfficeProxy.VerifyEntitlement(contentMarket, rawXMLEntitlementToken, out licenseResponse, out tokenStatus);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3674337u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An exception was thrown while trying to verify the app license. token:{0}; Exception:{1}", rawXMLEntitlementToken, ex.ToString());
			if (IsCriticalException(ex))
			{
				throw;
			}
			return false;
		}
		return true;
	}

	internal static bool TryImportLicense(SPWeb web, SPAppLicense license, string contentMarket, string billingMarket, string appName, string iconUrl, string providerName, int subtype)
	{
		try
		{
			SPAppLicenseManager sPAppLicenseManager = new SPAppLicenseManager(web);
			sPAppLicenseManager.ImportLicense(license, contentMarket, billingMarket, appName, new Uri(iconUrl), providerName, subtype);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3674338u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An exception was thrown while trying to import the app license. AppName:{0}; Exception:{1}", appName, ex.ToString());
			if (IsCriticalException(ex))
			{
				throw;
			}
			return false;
		}
		return true;
	}

	internal static bool TryGetAppLicense(SPWeb web, bool forCurrentUser, Guid productId, bool manageable, out SPAppLicense license)
	{
		try
		{
			SPAppLicenseManager sPAppLicenseManager = new SPAppLicenseManager(web);
			if (manageable)
			{
				license = SPUtility.GetTopEntitlement(sPAppLicenseManager.GetManageableAppLicensesForApp(forCurrentUser, productId, 100), ignoreTestLicense: true);
			}
			else
			{
				license = SPUtility.GetTopEntitlement(sPAppLicenseManager.CheckLicense(productId), ignoreTestLicense: true);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3674339u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An exception was thrown while trying to get the {0} app license. Product Id:{1}; Exception:{2}", manageable ? "manageable" : "entitled", productId, ex.ToString());
			if (IsCriticalException(ex))
			{
				throw;
			}
			license = null;
			return false;
		}
		return true;
	}

	internal static bool TryGetAppInstance(SPWeb web, Guid productId, out SPAppInstance instance)
	{
		try
		{
			IList<SPAppInstance> appInstancesByProductId = SPAppCatalog.GetAppInstancesByProductId(web, productId);
			if (appInstancesByProductId.Count > 0)
			{
				if (appInstancesByProductId.Count > 1)
				{
					ULS.SendTraceTag(3674368u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "There is more than one app instance for product id '{0}' in the web with URL '{1}'.", productId, web.Url);
				}
				instance = appInstancesByProductId[0];
			}
			else
			{
				instance = null;
			}
		}
		catch (Exception exception)
		{
			if (IsCriticalException(exception))
			{
				throw;
			}
			instance = null;
			return false;
		}
		return true;
	}

	internal static void CheckPrerequisites(List<SPAppMetadata> appMetadataList, SPWeb web)
	{
		if (appMetadataList != null)
		{
			SPAppPrerequisitesChecker sPAppPrerequisitesChecker = new SPAppPrerequisitesChecker(web);
			sPAppPrerequisitesChecker.Check(appMetadataList);
		}
	}

	internal static void CheckPrerequisites(SPAppMetadataDetail appMetadataDetails, SPWeb web)
	{
		if (appMetadataDetails == null)
		{
			return;
		}
		string appPermissionRequiredRightsResult = GetAppPermissionRequiredRightsResult(appMetadataDetails, web);
		if (!string.IsNullOrEmpty(appPermissionRequiredRightsResult))
		{
			appMetadataDetails.BasicDetails.PrerequisitesMet = false;
			string valueToEncode = SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_RequestApproval");
			string prerequisitesCheckingMessage = (appMetadataDetails.BasicDetails.NeedsTenantAdminInstallationApproval ? string.Format(CultureInfo.InvariantCulture, "<div><span>{0}</span>&nbsp;<a id='requesttenantpermission' class='ms-storefront-requesttenantpermission' onclick='javascript:SP.Storefront.StorefrontPublic.startPermissionsRequest();'><span></span>{1}</a></div>", new object[2]
			{
				SPHttpUtility.HtmlEncode(appPermissionRequiredRightsResult),
				SPHttpUtility.HtmlEncode(valueToEncode)
			}) : appPermissionRequiredRightsResult);
			appMetadataDetails.BasicDetails.PrerequisitesCheckingMessage = prerequisitesCheckingMessage;
			return;
		}
		SPAppPrerequisitesChecker sPAppPrerequisitesChecker = new SPAppPrerequisitesChecker(web);
		List<SPCapability> disabledCapabilities = null;
		List<SPCapability> unavailableCapabilities = null;
		List<SPCapability> capabilitiesWithoutTenantLicense = null;
		List<SPCapability> capabilitiesWithoutUserLicense = null;
		appMetadataDetails.BasicDetails.PrerequisitesMet = sPAppPrerequisitesChecker.Check(appMetadataDetails.BasicDetails, out disabledCapabilities, out unavailableCapabilities, out capabilitiesWithoutTenantLicense, out capabilitiesWithoutUserLicense);
		if (unavailableCapabilities != null && unavailableCapabilities.Count > 0)
		{
			if (unavailableCapabilities.Count == 1 && unavailableCapabilities[0].Type == SPCapabilityType.Language)
			{
				appMetadataDetails.BasicDetails.PrerequisitesCheckingMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_MissingLanguagePacks");
			}
			else
			{
				appMetadataDetails.BasicDetails.PrerequisitesCheckingMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_AppNotSupported");
			}
		}
		else if (capabilitiesWithoutTenantLicense != null && capabilitiesWithoutTenantLicense.Count > 0)
		{
			appMetadataDetails.BasicDetails.PrerequisitesCheckingMessage = FormatErrorMessageForPrerequisitesChecking(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_AppNotAvailableToTenant"), capabilitiesWithoutTenantLicense, useName: true);
		}
		else if (capabilitiesWithoutUserLicense != null && capabilitiesWithoutUserLicense.Count > 0)
		{
			appMetadataDetails.BasicDetails.PrerequisitesCheckingMessage = FormatErrorMessageForPrerequisitesChecking(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_AppNotAvailableToUser"), capabilitiesWithoutUserLicense, useName: true);
		}
		else if (disabledCapabilities != null && disabledCapabilities.Count > 0)
		{
			appMetadataDetails.BasicDetails.PrerequisitesCheckingMessage = FormatErrorMessageForPrerequisitesChecking(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_FeaturesNotActivated"), disabledCapabilities, useName: false);
		}
	}

	internal static void AddAppInstances(SPWeb web, List<SPAppMetadata> appMetadataList)
	{
		Dictionary<Guid, SPAppInstance> dictionary = new Dictionary<Guid, SPAppInstance>();
		IList<SPAppInstance> appInstances = SPAppCatalog.GetAppInstances(web);
		foreach (SPAppInstance item in appInstances)
		{
			dictionary.Add(item.App.ProductId, item);
		}
		if (appMetadataList == null)
		{
			return;
		}
		foreach (SPAppMetadata appMetadata in appMetadataList)
		{
			SPAppInstance value = null;
			if (dictionary.TryGetValue(appMetadata.ProductId, out value))
			{
				appMetadata.Instance = SPAppInstanceMetadata.Create(value);
			}
		}
	}

	internal static Guid GetDeploymentId(SPWeb web)
	{
		Guid empty = Guid.Empty;
		try
		{
			SPAppLicenseManager sPAppLicenseManager = new SPAppLicenseManager(web);
			return sPAppLicenseManager.GetDeploymentId();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3674369u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An exception was thrown while getting the deployment id. {0}", ex.ToString());
			throw;
		}
	}

	private static void StartAppDownload(SPWeb web, Guid productId, string oauthAppId, bool isUpgrade, CultureInfo installationCulture)
	{
		SPAppLicense license = null;
		TryGetAppLicense(web, forCurrentUser: true, productId, manageable: false, out license);
		if (license == null)
		{
			ULS.SendTraceTag(3674370u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Cannot download app with product Id {0} because user does not have a license for it.", productId);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "GenericUnexpectedError"));
		}
		string assetId = license.AssetId;
		string rawXMLLicenseToken = license.RawXMLLicenseToken;
		string billingMarket = license.BillingMarket;
		string contentMarket = license.ContentMarket;
		SPAppMetadataDetail appDetails = null;
		OfficeProxy.GetAppDetails(web, billingMarket, contentMarket, assetId, out appDetails);
		long appStreamLength = 0L;
		OfficeProxy.GetAppDownloadStream(billingMarket, contentMarket, rawXMLLicenseToken, out var appDownloadStream, out appStreamLength, out var _);
		InstallApp(web, appDetails.Fingerprint, appDownloadStream, oauthAppId, appDetails.ProductId, appDetails.BasicDetails.VersionObject, appDetails.BasicDetails.AssetId, appDetails.BasicDetails.Title, appStreamLength, isUpgrade, contentMarket, appDetails.BasicDetails.ThumbnailUrl, installationCulture);
	}

	private static void InstallApp(SPWeb web, byte[] fingerprint, Stream appStream, string oauthAppId, Guid productId, Version version, string assetId, string title, long expectedSize, bool isUpgrade, string contentMarket, string iconUrl, CultureInfo installationCulture)
	{
		try
		{
			if (isUpgrade)
			{
				if (TryGetAppInstance(web, productId, out var instance) && instance != null)
				{
					SPApp.AsyncLoadAndUpgrade(instance.Id, fingerprint, appStream, web, productId, version, title, expectedSize, SPAppSource.Marketplace, contentMarket, assetId, iconUrl, oauthAppId);
					return;
				}
				ULS.SendTraceTag(3674371u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "An upgrade for App with product id {0} was triggered but that app was not found in web with URL {1}.", productId.ToString(), web.Url);
			}
			else
			{
				SPApp.AsyncLoadAndInstall(fingerprint, appStream, web, productId, version, title, expectedSize, SPAppSource.Marketplace, contentMarket, assetId, iconUrl, oauthAppId, installationCulture);
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			SPGlobal.HandleUnauthorizedAccessException(ex);
		}
	}

	private static void InstallAppSynchronously(SPWeb web, Stream appStream, string oauthAppId, Guid productId, bool isUpgrade, CultureInfo installationCulture, SPAppSource source)
	{
		try
		{
			if (isUpgrade)
			{
				if (TryGetAppInstance(web, productId, out var instance) && instance != null)
				{
					SPApp appToUpgradeTo = CreateAppUsingPackageMetadata(appStream, web, source, isCabStream: false, null, null);
					instance.Upgrade(appToUpgradeTo);
				}
				else
				{
					ULS.SendTraceTag(3674372u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "An upgrade for App with product id {0} was triggered but that app was not found in web with URL {1}.", productId.ToString(), web.Url);
				}
			}
			else
			{
				SPApp sPApp = CreateAppUsingPackageMetadata(appStream, web, source, isCabStream: false, null, null);
				Guid appInstanceId = sPApp.CreateAppInstance(web, installationCulture);
				SPAppInstance appInstance = SPAppCatalog.GetAppInstance(web, appInstanceId);
				appInstance.SetOAuthAppId(web, oauthAppId);
				appInstance.Install();
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			SPGlobal.HandleUnauthorizedAccessException(ex);
		}
	}

	private static string FormatErrorMessageForPrerequisitesChecking(string messageTitle, List<SPCapability> missingCapabilities, bool useName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<div><div class=\"{0}\">{1}</div><div class=\"{2} {3}\">", "ms-textXSmall", messageTitle, "ms-storefront-notificationlist", "ms-textSmall");
		foreach (SPCapability missingCapability in missingCapabilities)
		{
			string valueToEncode = (useName ? missingCapability.Name : missingCapability.Message);
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<div class=\"{0}\">{1}</div>", new object[2]
			{
				"ms-storefront-notificationlistitem",
				SPHttpUtility.HtmlEncode(valueToEncode)
			});
		}
		stringBuilder.Append("</div></div>");
		return stringBuilder.ToString();
	}

	private static string GetAppPermissionRequiredRightsResult(SPAppMetadataDetail appMetadataDetails, SPWeb web)
	{
		try
		{
			bool needsTenantApproval = false;
			if (!SPAppPermissionProvider.GetCheckRequiredRightsResult(web, SPAppPermissionProvider.CreatePermissionsXElement(appMetadataDetails.BasicDetails.PermissionsXML), appMetadataDetails.ProductId, appMetadataDetails.BasicDetails.PermissionsXML, out needsTenantApproval, out var errorMessage))
			{
				if (needsTenantApproval)
				{
					appMetadataDetails.BasicDetails.NeedsTenantAdminInstallationApproval = true;
				}
				return errorMessage;
			}
			return string.Empty;
		}
		catch (Exception exception)
		{
			if (IsCriticalException(exception))
			{
				throw;
			}
			return SPResource.GetString(CultureInfo.CurrentUICulture, "StorefrontUserDoesNotHaveEnoughPermissionToGrantAppPermission");
		}
	}

	private static string GetFakeAutoInstallLicenseToken(string assetId, string productId, string deploymentId)
	{
		DateTime now = DateTime.Now;
		DateTime dateTime = DateTime.Now.AddYears(100);
		return string.Format(CultureInfo.InvariantCulture, "<r><t aid=\"{0}\" pid=\"{1}\" cid=\"0000000000000000\" did=\"{2}\" ts=\"0\" sl=\"true\" et=\"Free\" ad=\"{3}\" sd=\"{4}\" te=\"{5}\" /><d>0000000000000000000000000000000000000000000000000</d></r>", assetId, productId, deploymentId, now.ToString("o", CultureInfo.InvariantCulture), now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), dateTime.ToString("o", CultureInfo.InvariantCulture));
	}

	private static SPApp CreateAppUsingPackageMetadata(Stream appStream, SPWeb web, SPAppSource source, bool isCabStream, string assetId, string contentMarket)
	{
		try
		{
			return SPApp.CreateAppUsingPackageMetadata(appStream, web, source, isCabStream, assetId, contentMarket);
		}
		catch (InvalidOperationException ex)
		{
			throw new SPException(ex.Message, ex);
		}
	}
}
