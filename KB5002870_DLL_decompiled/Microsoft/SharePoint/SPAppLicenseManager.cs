using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPAppLicenseManager
{
	private const int LicenseCacheCleanUpTimerInterval = 300000;

	private const int OAuthAppIdLength = 256;

	private const int PurchaserIdLength = 16;

	private const int AssetIdMinLength = 10;

	private const int AssetIdMaxLength = 14;

	private SPWeb web;

	private SPServiceContext serviceContext;

	private Regex purchaserIdValidator = new Regex(string.Format(CultureInfo.InvariantCulture, "^[A-Fa-f0-9]{{{0}}}$", new object[1] { 16.ToString(CultureInfo.InvariantCulture) }), RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.CultureInvariant);

	private Regex assetIdValidator = new Regex(string.Format(CultureInfo.InvariantCulture, "^[A-Za-z]{{2}}\\d{{" + 8.ToString(CultureInfo.InvariantCulture) + "," + 12.ToString(CultureInfo.InvariantCulture) + "}}$"), RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.CultureInvariant);

	public SPAppLicenseManager(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		this.web = web;
		serviceContext = SPServiceContext.GetContext(web.Site);
		if (serviceContext == null)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(1955616u, ULSCat.msoulscat_WSS_AppMarketplace, "AppManagementServiceApplicationProxyNotAvailable");
		}
	}

	public SPAppLicense ImportLicense(SPAppLicense licenseToBeSaved, string contentMarket, string billingMarket, string appName, Uri iconUrl, string providerName, int appSubtype = 5)
	{
		if (appName == null)
		{
			throw new ArgumentNullException("appName");
		}
		if (string.IsNullOrEmpty(licenseToBeSaved.AssetId))
		{
			throw new ArgumentException("rawXMLEntitlementToken", SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementMissingEntitlementField", "EntitlementTokenFieldAssetId"));
		}
		if (!assetIdValidator.IsMatch(licenseToBeSaved.AssetId))
		{
			throw new ArgumentOutOfRangeException("rawXMLEntitlementToken", SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementMalformedEntitlementField", "EntitlementTokenFieldAssetId"));
		}
		if (string.IsNullOrEmpty(licenseToBeSaved.PurchaserIdentity))
		{
			throw new ArgumentNullException("rawXMLEntitlementToken", SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementMissingEntitlementField", "EntitlementTokenPurchaserId"));
		}
		if (!purchaserIdValidator.IsMatch(licenseToBeSaved.PurchaserIdentity))
		{
			throw new ArgumentException("rawXMLEntitlementToken", SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementMalformedEntitlementField", "EntitlementTokenPurchaserId"));
		}
		if (licenseToBeSaved.MaxUserCount < -1)
		{
			throw new ArgumentOutOfRangeException("rawXMLEntitlementToken", SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementEntitlementFieldOutOfBounds", "EntitlementTokenFieldTotalSeats"));
		}
		if (string.IsNullOrEmpty(contentMarket))
		{
			throw new ArgumentNullException("contentMarket");
		}
		try
		{
			contentMarket = new CultureInfo(contentMarket).Name;
		}
		catch (CultureNotFoundException innerException)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementInvalidContentMarket"), "contentMarket", innerException);
		}
		if (string.IsNullOrEmpty(billingMarket))
		{
			throw new ArgumentNullException("billingMarket");
		}
		try
		{
			billingMarket = new RegionInfo(billingMarket).Name;
		}
		catch (ArgumentException innerException2)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementInvalidBillingMarket"), "billingMarket", innerException2);
		}
		if (iconUrl.OriginalString.Length > 255)
		{
			throw new ArgumentOutOfRangeException("iconUrl");
		}
		try
		{
			new Uri(iconUrl.OriginalString);
		}
		catch (UriFormatException innerException3)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementInvalidIconUrl"), "iconUrl", innerException3);
		}
		if (string.IsNullOrEmpty(providerName))
		{
			throw new ArgumentOutOfRangeException("providerName");
		}
		if (providerName.Length > 255)
		{
			throw new ArgumentOutOfRangeException("providerName");
		}
		if (!Enum.IsDefined(typeof(AppSubType), appSubtype))
		{
			throw new ArgumentOutOfRangeException("appSubtype");
		}
		if (!CheckForImportLicenseRights(web))
		{
			ULS.SendTraceTag(295443u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "An unauthorized request to import license has been done to the SharePoint app licensing service.");
			throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseNoRightsError"));
		}
		if (GetCurrentSPUserOrThrow(web).ID == 1073741823)
		{
			ULS.SendTraceTag(295444u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "System account is trying to import license");
			throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseNoRightsError"));
		}
		AppManagementServiceApplicationProxy proxy = GetProxy();
		string userIdentity = null;
		string userKey = null;
		GetCurrentUserIdentityAndKey(out userIdentity, out userKey);
		using (new SPServiceContextScope(serviceContext))
		{
			if (!licenseToBeSaved.IsTestLicense && proxy.GetDeploymentId() != licenseToBeSaved.DeploymentId)
			{
				ULS.SendTraceTag(853201u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Request to import license with an invalid deployment ID");
				throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseInvalidDeploymentIdError"));
			}
			return proxy.ImportLicense(licenseToBeSaved.ProductId, appName, licenseToBeSaved.LicenseType, omexLicenseType: licenseToBeSaved.OmexLicenseType, expirationDate: licenseToBeSaved.ExpirationDate, assetId: licenseToBeSaved.AssetId, deploymentId: licenseToBeSaved.DeploymentId, user: new SPAppLicenseUser(userIdentity, userKey), purchaserIdentity: licenseToBeSaved.PurchaserIdentity, maxUserCount: licenseToBeSaved.MaxUserCount, licenseAcquisitionDate: licenseToBeSaved.LicenseAcquisitionDate, tokenExpiryDate: licenseToBeSaved.TokenExpiryDate, contentMarket: contentMarket, billingMarket: billingMarket, iconUrl: iconUrl, providerName: providerName, rawXMLEntitlementToken: licenseToBeSaved.RawXMLLicenseToken, isTestLicense: licenseToBeSaved.IsTestLicense, appSubType: (AppSubType)appSubtype);
		}
	}

	internal void DeleteLicense(Guid productId, Guid licenseId)
	{
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(serviceContext))
		{
			proxy.DeleteLicense(GetCurrentUserKeyIfNotAdminScope(), productId, licenseId);
		}
	}

	public SPAppLicenseCollection CheckLicense(Guid productId, string appId)
	{
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		appId = SPAppPrincipalInfo.NormalizeAppIdentifier(serviceContext, appId);
		if (appId.Length > 256)
		{
			throw new ArgumentOutOfRangeException("appId");
		}
		string currentUserKey = GetCurrentUserKey();
		AppManagementServiceApplicationProxy proxy = GetProxy();
		SPAppLicense[] array;
		bool appAuthenticationFailed;
		using (new SPServiceContextScope(serviceContext))
		{
			array = proxy.CheckLicense(productId, appId, currentUserKey, isExternalCall: true, out appAuthenticationFailed);
		}
		if (appAuthenticationFailed)
		{
			bool flag = false;
			IList<SPAppInstance> instancesOfThisApp = null;
			Guid calledSiteId = web.Site.ID;
			Guid calledWebId = web.ID;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using SPSite sPSite = new SPSite(calledSiteId);
				using SPWeb sPWeb = sPSite.OpenWeb(calledWebId);
				instancesOfThisApp = SPAppCatalog.GetAppInstancesByProductId(sPWeb.IsAppWeb ? sPWeb.ParentWeb : sPWeb, productId);
			});
			foreach (SPAppInstance item in instancesOfThisApp)
			{
				if (item.AppPrincipalId == appId)
				{
					switch (item.Status)
					{
					case SPAppInstanceStatus.Installing:
					case SPAppInstanceStatus.Installed:
					case SPAppInstanceStatus.Upgrading:
					case SPAppInstanceStatus.UpgradeCanceling:
					case SPAppInstanceStatus.Disabling:
					case SPAppInstanceStatus.Disabled:
					case SPAppInstanceStatus.SecretRolling:
						RegisterAppIdForProductId(productId, appId, item.Id);
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				bool appAuthenticationFailed2;
				using (new SPServiceContextScope(serviceContext))
				{
					array = proxy.CheckLicense(productId, appId, currentUserKey, isExternalCall: true, out appAuthenticationFailed2);
				}
				if (!appAuthenticationFailed2)
				{
					return new SPAppLicenseCollection(array);
				}
			}
			throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentCulture, "AppManagementAppIdProductIdMismatchOnTenantError"));
		}
		Array.Sort(array, new SPAppLicenseComparerForMarketplaceVerification());
		return new SPAppLicenseCollection(array);
	}

	internal SPAppLicenseCollection CheckLicense(Guid productId)
	{
		string currentUserKey = GetCurrentUserKey();
		AppManagementServiceApplicationProxy proxy = GetProxy();
		SPAppLicense[] collection;
		bool appAuthenticationFailed;
		using (new SPServiceContextScope(serviceContext))
		{
			collection = proxy.CheckLicense(productId, null, currentUserKey, isExternalCall: false, out appAuthenticationFailed);
		}
		if (appAuthenticationFailed)
		{
			throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentCulture, "AppManagementAppIdProductIdMismatchOnTenantError"));
		}
		return new SPAppLicenseCollection(new List<SPAppLicense>(collection));
	}

	internal SPAppLicenseCollection GetManageableAppLicenses(bool forCurrentUser, string searchPhrase, int pageSize, int startingLicenseNumber, ManageableAppLicensesSortOrder sortOrder, out int licenseCount)
	{
		if (!forCurrentUser)
		{
			CheckActOnAllUsersPermission();
		}
		AppManagementServiceApplicationProxy proxy = GetProxy();
		IEnumerable<SPAppLicense> manageableAppLicenses;
		using (new SPServiceContextScope(serviceContext))
		{
			manageableAppLicenses = proxy.GetManageableAppLicenses(GetCurrentUserKeyIfNeeded(forCurrentUser));
		}
		if (manageableAppLicenses.Count() > 2000)
		{
			licenseCount = manageableAppLicenses.Count();
			return null;
		}
		manageableAppLicenses = FilterSortAndPageManageableAppLicenses(searchPhrase, pageSize, startingLicenseNumber, sortOrder, manageableAppLicenses, out licenseCount);
		return new SPAppLicenseCollection(manageableAppLicenses as List<SPAppLicense>);
	}

	internal SPManageableAppLicense GetManageableLicenseById(Guid licenseId, Guid productId)
	{
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(serviceContext))
		{
			return proxy.GetManageableLicenseById(GetCurrentUserKeyIfNotAdminScope(), licenseId, productId);
		}
	}

	internal IEnumerable<SPAppLicenseUser> GetUserAssignmentsForLicenseById(Guid licenseId, Guid productId, SPAppLicenseUser[] searchedUsers, int pageSize, int startingUserNumber, out int userAssignmentCount)
	{
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(serviceContext))
		{
			return proxy.GetUserAssignmentsForLicenseById(GetCurrentUserKeyIfNotAdminScope(), licenseId, productId, searchedUsers, pageSize, startingUserNumber, out userAssignmentCount);
		}
	}

	public IEnumerable<SPManageableAppLicense> GetManageableAppLicensesForProductIds(Guid siteSubscriptionId, Guid[] productIds)
	{
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(serviceContext))
		{
			return proxy.GetManageableAppLicensesForProductIds(siteSubscriptionId, productIds);
		}
	}

	internal IEnumerable<SPAppLicenseUser> AddUserLicenseAssignments(Guid licenseId, Guid productId, SPAppLicenseUser[] users)
	{
		if (users == null)
		{
			throw new ArgumentNullException("users");
		}
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(serviceContext))
		{
			return proxy.AddUserLicenseAssignments(GetCurrentUserKeyIfNotAdminScope(), licenseId, productId, users);
		}
	}

	internal IEnumerable<SPAppLicenseUser> RemoveUserLicenseAssignments(Guid licenseId, Guid productId, SPAppLicenseUser[] users)
	{
		if (users == null)
		{
			throw new ArgumentNullException("users");
		}
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(serviceContext))
		{
			return proxy.RemoveUserLicenseAssignments(GetCurrentUserKeyIfNotAdminScope(), licenseId, productId, users);
		}
	}

	public Guid GetDeploymentId()
	{
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(serviceContext))
		{
			return proxy.GetDeploymentId();
		}
	}

	internal IEnumerable<SPQueryableBasicAppInfo> GetEntitledApps(SPAppSubtype appSubTypeFilter = SPAppSubtype.All)
	{
		AppManagementServiceApplicationProxy proxy = GetProxy();
		string currentUserKey = GetCurrentUserKey();
		using (new SPServiceContextScope(serviceContext))
		{
			return proxy.GetEntitledApps(currentUserKey, appSubTypeFilter);
		}
	}

	internal SPQueryableManageableAppInfo[] GetManageableApps()
	{
		AppManagementServiceApplicationProxy proxy = GetProxy();
		string currentUserKey = GetCurrentUserKey();
		IEnumerable<SPQueryableManageableAppInfo> manageableApps;
		using (new SPServiceContextScope(serviceContext))
		{
			manageableApps = proxy.GetManageableApps(currentUserKey);
		}
		return (manageableApps as List<SPQueryableManageableAppInfo>).ToArray();
	}

	internal IEnumerable<Guid> GetManageableSubsetForProductIds(Guid[] productIds)
	{
		AppManagementServiceApplicationProxy proxy = GetProxy();
		string currentUserKey = GetCurrentUserKey();
		IEnumerable<Guid> enumerable = null;
		using (new SPServiceContextScope(serviceContext))
		{
			return proxy.GetManageableSubsetForProductIds(currentUserKey, productIds);
		}
	}

	internal IEnumerable<SPDisplayableEntitledAppInfo> BulkGetEntitledAppInfos(Dictionary<Guid, SPQueryableBasicAppInfo> basicInfoFromGetEntitledApps)
	{
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(serviceContext))
		{
			return proxy.BulkGetEntitledAppInfos(basicInfoFromGetEntitledApps);
		}
	}

	internal IEnumerable<SPDisplayableManageableAppInfo> BulkGetManageableAppInfos(Dictionary<Guid, SPQueryableManageableAppInfo> basicInfoFromGetManageableApps)
	{
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(serviceContext))
		{
			return proxy.BulkGetManageableAppInfos(basicInfoFromGetManageableApps);
		}
	}

	internal IEnumerable<SPAppLicenseUser> GetLicenseDirectorsForLicenseById(Guid licenseId, Guid productId)
	{
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(serviceContext))
		{
			return proxy.GetLicenseDirectorsForLicenseById(GetCurrentUserKeyIfNotAdminScope(), licenseId, productId, 30, 0);
		}
	}

	internal IEnumerable<SPAppLicenseUser> AddLicenseDirectors(Guid licenseId, Guid productId, SPAppLicenseUser[] users)
	{
		if (users == null)
		{
			throw new ArgumentNullException("users");
		}
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(serviceContext))
		{
			return proxy.AddLicenseDirectors(GetCurrentUserKeyIfNotAdminScope(), licenseId, productId, users);
		}
	}

	internal IEnumerable<SPAppLicenseUser> RemoveLicenseDirectors(Guid licenseId, Guid productId, SPAppLicenseUser[] users)
	{
		if (users == null)
		{
			throw new ArgumentNullException("users");
		}
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(serviceContext))
		{
			return proxy.RemoveLicenseDirectors(GetCurrentUserKeyIfNotAdminScope(), licenseId, productId, users);
		}
	}

	public SPAppLicenseCollection GetManageableAppLicensesForApp(bool forCurrentUser, Guid productId, int limitCount)
	{
		if (!forCurrentUser)
		{
			CheckActOnAllUsersPermission();
		}
		AppManagementServiceApplicationProxy proxy = GetProxy();
		using (new SPServiceContextScope(serviceContext))
		{
			return new SPAppLicenseCollection(proxy.GetManageableAppLicensesForApp(GetCurrentUserKeyIfNeeded(forCurrentUser), productId, limitCount));
		}
	}

	private AppManagementServiceApplicationProxy GetProxy()
	{
		return GetProxy(serviceContext);
	}

	private string GetCurrentUserKeyIfNotAdminScope()
	{
		string result = null;
		if (!IsAdminScope())
		{
			result = GetCurrentUserKey();
		}
		return result;
	}

	private string GetCurrentUserKeyIfNeeded(bool forCurrentUser)
	{
		string result = null;
		if (forCurrentUser)
		{
			result = GetCurrentUserKey();
		}
		return result;
	}

	private string GetCurrentUserKey()
	{
		return GetCurrentUserKey(web);
	}

	private void GetCurrentUserIdentityAndKey(out string userIdentity, out string userKey)
	{
		GetCurrentUserIdentityAndKey(web, out userIdentity, out userKey);
	}

	private bool IsAdminScope()
	{
		return IsAdminScope(web);
	}

	private void CheckActOnAllUsersPermission()
	{
		if (!IsAdminScope())
		{
			ULS.SendTraceTag(295446u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "An unauthorized request to get all users data has been done to the sharepoint app licensing service.");
			throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseNoRightsError"));
		}
	}

	private IEnumerable<SPAppLicense> FilterSortAndPageManageableAppLicenses(string searchPhrase, int pageSize, int startingLicenseNumber, ManageableAppLicensesSortOrder sortOrder, IEnumerable<SPAppLicense> manageableAppLicenses, out int licenseCount)
	{
		if (!string.IsNullOrEmpty(searchPhrase))
		{
			manageableAppLicenses = manageableAppLicenses.Where((SPAppLicense lic) => (lic as SPManageableAppLicense).LicensedAppInfo.AppName.IndexOf(searchPhrase, StringComparison.CurrentCultureIgnoreCase) != -1);
		}
		licenseCount = manageableAppLicenses.Count();
		switch (sortOrder)
		{
		case ManageableAppLicensesSortOrder.AscendingAppName:
			manageableAppLicenses = manageableAppLicenses.OrderBy((SPAppLicense lic) => (lic as SPManageableAppLicense).LicensedAppInfo.AppName, StringComparer.CurrentCultureIgnoreCase);
			break;
		case ManageableAppLicensesSortOrder.DescendingAppName:
			manageableAppLicenses = manageableAppLicenses.OrderByDescending((SPAppLicense lic) => (lic as SPManageableAppLicense).LicensedAppInfo.AppName, StringComparer.CurrentCultureIgnoreCase);
			break;
		}
		if (startingLicenseNumber > licenseCount)
		{
			startingLicenseNumber = 0;
			pageSize = 0;
		}
		else if (startingLicenseNumber + pageSize > licenseCount)
		{
			pageSize = licenseCount - startingLicenseNumber;
		}
		manageableAppLicenses = new List<SPAppLicense>(manageableAppLicenses).GetRange(startingLicenseNumber, pageSize);
		return manageableAppLicenses;
	}

	internal static string GetCurrentUserKey(SPWeb web)
	{
		string userIdentity = null;
		string userKey = null;
		GetCurrentUserIdentityAndKey(web, out userIdentity, out userKey);
		return userKey;
	}

	internal static void RegisterAppIdForProductId(Guid productId, string appId, Guid appInstanceId)
	{
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		SPServiceContext current = SPServiceContext.Current;
		if (current == null)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(1955617u, ULSCat.msoulscat_WSS_AppMarketplace, "AppManagementServiceApplicationProxyNotAvailable");
		}
		appId = SPAppPrincipalInfo.NormalizeAppIdentifier(current, appId);
		if (appId.Length > 256)
		{
			throw new ArgumentOutOfRangeException("appId");
		}
		AppManagementServiceApplicationProxy proxy = GetProxy(current);
		proxy.RegisterAppIdForProductId(productId, appId, appInstanceId);
	}

	internal static void UnregisterAppIdForProductId(Guid productId, string appId, Guid appInstanceId)
	{
		if (string.IsNullOrEmpty(appId))
		{
			throw new ArgumentNullException("appId");
		}
		SPServiceContext current = SPServiceContext.Current;
		if (current == null)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(1955618u, ULSCat.msoulscat_WSS_AppMarketplace, "AppManagementServiceApplicationProxyNotAvailable");
		}
		appId = SPAppPrincipalInfo.NormalizeAppIdentifier(current, appId);
		if (appId.Length > 256)
		{
			throw new ArgumentOutOfRangeException("appId");
		}
		AppManagementServiceApplicationProxy proxy = GetProxy(current);
		proxy.UnregisterAppIdForProductId(productId, appId, appInstanceId);
	}

	internal static SPAppLicenseUser[] GetLicenseUsersFromUserIdentities(IEnumerable<string> userIdentities)
	{
		List<SPAppLicenseUser> list = null;
		SPAppLicenseUser[] result = null;
		if (userIdentities != null)
		{
			list = new List<SPAppLicenseUser>();
			foreach (string userIdentity in userIdentities)
			{
				string fullUserKeyFromFullName = SPUtility.GetFullUserKeyFromFullName(userIdentity);
				list.Add(new SPAppLicenseUser(userIdentity, fullUserKeyFromFullName));
			}
			result = list.ToArray();
		}
		return result;
	}

	internal static bool CheckForImportLicenseRights(SPWeb web)
	{
		if (!IsAdminScope(web))
		{
			return SPAppAdministrationSecurityContext.IsUserWebAdminIgnoreAcp(web);
		}
		return true;
	}

	private static string GetCurrentUserIdentifier(SPWeb web, out int userId)
	{
		SPUser currentSPUserOrThrow = GetCurrentSPUserOrThrow(web);
		userId = currentSPUserOrThrow.ID;
		SPClaim claim = SPClaimProviderManager.Local.ConvertSPUserToClaim(currentSPUserOrThrow);
		return SPClaimProviderManager.Local.EncodeClaim(claim);
	}

	private static void GetCurrentUserIdentityAndKey(SPWeb web, out string userIdentity, out string userKey)
	{
		int userId = -1;
		userIdentity = GetCurrentUserIdentifier(web, out userId);
		if (userId == 1073741823)
		{
			userKey = userIdentity;
		}
		else
		{
			userKey = SPUtility.GetFullUserKeyFromFullName(userIdentity);
		}
	}

	private static SPUser GetCurrentSPUserOrThrow(SPWeb web)
	{
		SPUser currentUser = web.CurrentUser;
		if (currentUser == null)
		{
			ULS.SendTraceTag(295445u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Non-site user is trying to access licensing data.");
			throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseNoRightsError"));
		}
		return currentUser;
	}

	private static AppManagementServiceApplicationProxy GetProxy(SPServiceContext context)
	{
		AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(context);
		if (proxy == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable"));
		}
		return proxy;
	}

	private static bool IsTenantAdmin(SPWeb web)
	{
		return web.Site.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration;
	}

	private static bool IsAdminScope(SPWeb web)
	{
		if (!SPFarm.Local.CurrentUserIsAdministrator())
		{
			return IsTenantAdmin(web);
		}
		return true;
	}
}
