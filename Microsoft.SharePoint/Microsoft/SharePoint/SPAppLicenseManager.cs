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

namespace Microsoft.SharePoint
{
	// Token: 0x020038B6 RID: 14518
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPAppLicenseManager
	{
		// Token: 0x06021A3E RID: 137790 RVA: 0x00BBC318 File Offset: 0x00BBA518
		public SPAppLicenseManager(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			this.web = web;
			this.serviceContext = SPServiceContext.GetContext(web.Site);
			if (this.serviceContext == null)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1955616U, ULSCat.msoulscat_WSS_AppMarketplace, "AppManagementServiceApplicationProxyNotAvailable", new object[0]);
			}
		}

		// Token: 0x06021A3F RID: 137791 RVA: 0x00BBC41C File Offset: 0x00BBA61C
		public SPAppLicense ImportLicense(SPAppLicense licenseToBeSaved, string contentMarket, string billingMarket, string appName, Uri iconUrl, string providerName, int appSubtype = 5)
		{
			if (appName == null)
			{
				throw new ArgumentNullException("appName");
			}
			if (string.IsNullOrEmpty(licenseToBeSaved.AssetId))
			{
				throw new ArgumentException("rawXMLEntitlementToken", SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementMissingEntitlementField", new object[] { "EntitlementTokenFieldAssetId" }));
			}
			if (!this.assetIdValidator.IsMatch(licenseToBeSaved.AssetId))
			{
				throw new ArgumentOutOfRangeException("rawXMLEntitlementToken", SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementMalformedEntitlementField", new object[] { "EntitlementTokenFieldAssetId" }));
			}
			if (string.IsNullOrEmpty(licenseToBeSaved.PurchaserIdentity))
			{
				throw new ArgumentNullException("rawXMLEntitlementToken", SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementMissingEntitlementField", new object[] { "EntitlementTokenPurchaserId" }));
			}
			if (!this.purchaserIdValidator.IsMatch(licenseToBeSaved.PurchaserIdentity))
			{
				throw new ArgumentException("rawXMLEntitlementToken", SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementMalformedEntitlementField", new object[] { "EntitlementTokenPurchaserId" }));
			}
			if (licenseToBeSaved.MaxUserCount < -1)
			{
				throw new ArgumentOutOfRangeException("rawXMLEntitlementToken", SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementEntitlementFieldOutOfBounds", new object[] { "EntitlementTokenFieldTotalSeats" }));
			}
			if (string.IsNullOrEmpty(contentMarket))
			{
				throw new ArgumentNullException("contentMarket");
			}
			try
			{
				contentMarket = new CultureInfo(contentMarket).Name;
			}
			catch (CultureNotFoundException ex)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementInvalidContentMarket", new object[0]), "contentMarket", ex);
			}
			if (string.IsNullOrEmpty(billingMarket))
			{
				throw new ArgumentNullException("billingMarket");
			}
			try
			{
				billingMarket = new RegionInfo(billingMarket).Name;
			}
			catch (ArgumentException ex2)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementInvalidBillingMarket", new object[0]), "billingMarket", ex2);
			}
			if (iconUrl.OriginalString.Length > 255)
			{
				throw new ArgumentOutOfRangeException("iconUrl");
			}
			try
			{
				new Uri(iconUrl.OriginalString);
			}
			catch (UriFormatException ex3)
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementInvalidIconUrl", new object[0]), "iconUrl", ex3);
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
			if (!SPAppLicenseManager.CheckForImportLicenseRights(this.web))
			{
				ULS.SendTraceTag(295443U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "An unauthorized request to import license has been done to the SharePoint app licensing service.");
				throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseNoRightsError", new object[0]));
			}
			if (SPAppLicenseManager.GetCurrentSPUserOrThrow(this.web).ID == 1073741823)
			{
				ULS.SendTraceTag(295444U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "System account is trying to import license");
				throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseNoRightsError", new object[0]));
			}
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			string text = null;
			string text2 = null;
			this.GetCurrentUserIdentityAndKey(out text, out text2);
			SPAppLicense spappLicense;
			using (new SPServiceContextScope(this.serviceContext))
			{
				if (!licenseToBeSaved.IsTestLicense && proxy.GetDeploymentId() != licenseToBeSaved.DeploymentId)
				{
					ULS.SendTraceTag(853201U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Request to import license with an invalid deployment ID");
					throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseInvalidDeploymentIdError", new object[0]));
				}
				AppManagementServiceApplicationProxy appManagementServiceApplicationProxy = proxy;
				Guid productId = licenseToBeSaved.ProductId;
				SPAppLicenseType licenseType = licenseToBeSaved.LicenseType;
				OfficeMarketplaceLicenseType omexLicenseType = licenseToBeSaved.OmexLicenseType;
				spappLicense = appManagementServiceApplicationProxy.ImportLicense(productId, appName, licenseType, licenseToBeSaved.ExpirationDate, licenseToBeSaved.AssetId, licenseToBeSaved.DeploymentId, new SPAppLicenseUser(text, text2), licenseToBeSaved.PurchaserIdentity, licenseToBeSaved.MaxUserCount, licenseToBeSaved.LicenseAcquisitionDate, licenseToBeSaved.TokenExpiryDate, contentMarket, billingMarket, iconUrl, providerName, licenseToBeSaved.RawXMLLicenseToken, omexLicenseType, licenseToBeSaved.IsTestLicense, (AppSubType)appSubtype);
			}
			return spappLicense;
		}

		// Token: 0x06021A40 RID: 137792 RVA: 0x00BBC82C File Offset: 0x00BBAA2C
		internal void DeleteLicense(Guid productId, Guid licenseId)
		{
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			using (new SPServiceContextScope(this.serviceContext))
			{
				proxy.DeleteLicense(this.GetCurrentUserKeyIfNotAdminScope(), productId, licenseId);
			}
		}

		// Token: 0x06021A41 RID: 137793 RVA: 0x00BBC90C File Offset: 0x00BBAB0C
		public SPAppLicenseCollection CheckLicense(Guid productId, string appId)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentNullException("appId");
			}
			appId = SPAppPrincipalInfo.NormalizeAppIdentifier(this.serviceContext, appId);
			if (appId.Length > 256)
			{
				throw new ArgumentOutOfRangeException("appId");
			}
			string currentUserKey = this.GetCurrentUserKey();
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			bool flag;
			SPAppLicense[] array;
			using (new SPServiceContextScope(this.serviceContext))
			{
				array = proxy.CheckLicense(productId, appId, currentUserKey, true, out flag);
			}
			if (flag)
			{
				bool flag2 = false;
				IList<SPAppInstance> instancesOfThisApp = null;
				Guid calledSiteId = this.web.Site.ID;
				Guid calledWebId = this.web.ID;
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite spsite = new SPSite(calledSiteId))
					{
						using (SPWeb spweb = spsite.OpenWeb(calledWebId))
						{
							instancesOfThisApp = SPAppCatalog.GetAppInstancesByProductId(spweb.IsAppWeb ? spweb.ParentWeb : spweb, productId);
						}
					}
				});
				foreach (SPAppInstance spappInstance in instancesOfThisApp)
				{
					if (spappInstance.AppPrincipalId == appId)
					{
						switch (spappInstance.Status)
						{
						case SPAppInstanceStatus.Installing:
						case SPAppInstanceStatus.Installed:
						case SPAppInstanceStatus.Upgrading:
						case SPAppInstanceStatus.UpgradeCanceling:
						case SPAppInstanceStatus.Disabling:
						case SPAppInstanceStatus.Disabled:
						case SPAppInstanceStatus.SecretRolling:
							SPAppLicenseManager.RegisterAppIdForProductId(productId, appId, spappInstance.Id);
							flag2 = true;
							break;
						}
					}
				}
				if (flag2)
				{
					bool flag3;
					using (new SPServiceContextScope(this.serviceContext))
					{
						array = proxy.CheckLicense(productId, appId, currentUserKey, true, out flag3);
					}
					if (!flag3)
					{
						return new SPAppLicenseCollection(array);
					}
				}
				throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentCulture, "AppManagementAppIdProductIdMismatchOnTenantError", new object[0]));
			}
			Array.Sort<SPAppLicense>(array, new SPAppLicenseComparerForMarketplaceVerification());
			return new SPAppLicenseCollection(array);
		}

		// Token: 0x06021A42 RID: 137794 RVA: 0x00BBCB28 File Offset: 0x00BBAD28
		internal SPAppLicenseCollection CheckLicense(Guid productId)
		{
			string currentUserKey = this.GetCurrentUserKey();
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			bool flag;
			SPAppLicense[] array;
			using (new SPServiceContextScope(this.serviceContext))
			{
				array = proxy.CheckLicense(productId, null, currentUserKey, false, out flag);
			}
			if (flag)
			{
				throw new AppManagementServiceException(SPResource.GetString(CultureInfo.CurrentCulture, "AppManagementAppIdProductIdMismatchOnTenantError", new object[0]));
			}
			return new SPAppLicenseCollection(new List<SPAppLicense>(array));
		}

		// Token: 0x06021A43 RID: 137795 RVA: 0x00BBCBA4 File Offset: 0x00BBADA4
		internal SPAppLicenseCollection GetManageableAppLicenses(bool forCurrentUser, string searchPhrase, int pageSize, int startingLicenseNumber, ManageableAppLicensesSortOrder sortOrder, out int licenseCount)
		{
			if (!forCurrentUser)
			{
				this.CheckActOnAllUsersPermission();
			}
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			IEnumerable<SPAppLicense> enumerable;
			using (new SPServiceContextScope(this.serviceContext))
			{
				enumerable = proxy.GetManageableAppLicenses(this.GetCurrentUserKeyIfNeeded(forCurrentUser));
			}
			if (enumerable.Count<SPAppLicense>() > 2000)
			{
				licenseCount = enumerable.Count<SPAppLicense>();
				return null;
			}
			enumerable = this.FilterSortAndPageManageableAppLicenses(searchPhrase, pageSize, startingLicenseNumber, sortOrder, enumerable, out licenseCount);
			return new SPAppLicenseCollection(enumerable as List<SPAppLicense>);
		}

		// Token: 0x06021A44 RID: 137796 RVA: 0x00BBCC2C File Offset: 0x00BBAE2C
		internal SPManageableAppLicense GetManageableLicenseById(Guid licenseId, Guid productId)
		{
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			SPManageableAppLicense manageableLicenseById;
			using (new SPServiceContextScope(this.serviceContext))
			{
				manageableLicenseById = proxy.GetManageableLicenseById(this.GetCurrentUserKeyIfNotAdminScope(), licenseId, productId);
			}
			return manageableLicenseById;
		}

		// Token: 0x06021A45 RID: 137797 RVA: 0x00BBCC78 File Offset: 0x00BBAE78
		internal IEnumerable<SPAppLicenseUser> GetUserAssignmentsForLicenseById(Guid licenseId, Guid productId, SPAppLicenseUser[] searchedUsers, int pageSize, int startingUserNumber, out int userAssignmentCount)
		{
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			IEnumerable<SPAppLicenseUser> userAssignmentsForLicenseById;
			using (new SPServiceContextScope(this.serviceContext))
			{
				userAssignmentsForLicenseById = proxy.GetUserAssignmentsForLicenseById(this.GetCurrentUserKeyIfNotAdminScope(), licenseId, productId, searchedUsers, pageSize, startingUserNumber, out userAssignmentCount);
			}
			return userAssignmentsForLicenseById;
		}

		// Token: 0x06021A46 RID: 137798 RVA: 0x00BBCCCC File Offset: 0x00BBAECC
		public IEnumerable<SPManageableAppLicense> GetManageableAppLicensesForProductIds(Guid siteSubscriptionId, Guid[] productIds)
		{
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			IEnumerable<SPManageableAppLicense> manageableAppLicensesForProductIds;
			using (new SPServiceContextScope(this.serviceContext))
			{
				manageableAppLicensesForProductIds = proxy.GetManageableAppLicensesForProductIds(siteSubscriptionId, productIds);
			}
			return manageableAppLicensesForProductIds;
		}

		// Token: 0x06021A47 RID: 137799 RVA: 0x00BBCD14 File Offset: 0x00BBAF14
		internal IEnumerable<SPAppLicenseUser> AddUserLicenseAssignments(Guid licenseId, Guid productId, SPAppLicenseUser[] users)
		{
			if (users == null)
			{
				throw new ArgumentNullException("users");
			}
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			IEnumerable<SPAppLicenseUser> enumerable;
			using (new SPServiceContextScope(this.serviceContext))
			{
				enumerable = proxy.AddUserLicenseAssignments(this.GetCurrentUserKeyIfNotAdminScope(), licenseId, productId, users);
			}
			return enumerable;
		}

		// Token: 0x06021A48 RID: 137800 RVA: 0x00BBCD70 File Offset: 0x00BBAF70
		internal IEnumerable<SPAppLicenseUser> RemoveUserLicenseAssignments(Guid licenseId, Guid productId, SPAppLicenseUser[] users)
		{
			if (users == null)
			{
				throw new ArgumentNullException("users");
			}
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			IEnumerable<SPAppLicenseUser> enumerable;
			using (new SPServiceContextScope(this.serviceContext))
			{
				enumerable = proxy.RemoveUserLicenseAssignments(this.GetCurrentUserKeyIfNotAdminScope(), licenseId, productId, users);
			}
			return enumerable;
		}

		// Token: 0x06021A49 RID: 137801 RVA: 0x00BBCDCC File Offset: 0x00BBAFCC
		public Guid GetDeploymentId()
		{
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			Guid deploymentId;
			using (new SPServiceContextScope(this.serviceContext))
			{
				deploymentId = proxy.GetDeploymentId();
			}
			return deploymentId;
		}

		// Token: 0x06021A4A RID: 137802 RVA: 0x00BBCE10 File Offset: 0x00BBB010
		internal IEnumerable<SPQueryableBasicAppInfo> GetEntitledApps(SPAppSubtype appSubTypeFilter = SPAppSubtype.All)
		{
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			string currentUserKey = this.GetCurrentUserKey();
			IEnumerable<SPQueryableBasicAppInfo> entitledApps;
			using (new SPServiceContextScope(this.serviceContext))
			{
				entitledApps = proxy.GetEntitledApps(currentUserKey, appSubTypeFilter);
			}
			return entitledApps;
		}

		// Token: 0x06021A4B RID: 137803 RVA: 0x00BBCE60 File Offset: 0x00BBB060
		internal SPQueryableManageableAppInfo[] GetManageableApps()
		{
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			string currentUserKey = this.GetCurrentUserKey();
			IEnumerable<SPQueryableManageableAppInfo> manageableApps;
			using (new SPServiceContextScope(this.serviceContext))
			{
				manageableApps = proxy.GetManageableApps(currentUserKey);
			}
			return (manageableApps as List<SPQueryableManageableAppInfo>).ToArray();
		}

		// Token: 0x06021A4C RID: 137804 RVA: 0x00BBCEB8 File Offset: 0x00BBB0B8
		internal IEnumerable<Guid> GetManageableSubsetForProductIds(Guid[] productIds)
		{
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			string currentUserKey = this.GetCurrentUserKey();
			IEnumerable<Guid> enumerable = null;
			using (new SPServiceContextScope(this.serviceContext))
			{
				enumerable = proxy.GetManageableSubsetForProductIds(currentUserKey, productIds);
			}
			return enumerable;
		}

		// Token: 0x06021A4D RID: 137805 RVA: 0x00BBCF08 File Offset: 0x00BBB108
		internal IEnumerable<SPDisplayableEntitledAppInfo> BulkGetEntitledAppInfos(Dictionary<Guid, SPQueryableBasicAppInfo> basicInfoFromGetEntitledApps)
		{
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			IEnumerable<SPDisplayableEntitledAppInfo> enumerable;
			using (new SPServiceContextScope(this.serviceContext))
			{
				enumerable = proxy.BulkGetEntitledAppInfos(basicInfoFromGetEntitledApps);
			}
			return enumerable;
		}

		// Token: 0x06021A4E RID: 137806 RVA: 0x00BBCF50 File Offset: 0x00BBB150
		internal IEnumerable<SPDisplayableManageableAppInfo> BulkGetManageableAppInfos(Dictionary<Guid, SPQueryableManageableAppInfo> basicInfoFromGetManageableApps)
		{
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			IEnumerable<SPDisplayableManageableAppInfo> enumerable;
			using (new SPServiceContextScope(this.serviceContext))
			{
				enumerable = proxy.BulkGetManageableAppInfos(basicInfoFromGetManageableApps);
			}
			return enumerable;
		}

		// Token: 0x06021A4F RID: 137807 RVA: 0x00BBCF98 File Offset: 0x00BBB198
		internal IEnumerable<SPAppLicenseUser> GetLicenseDirectorsForLicenseById(Guid licenseId, Guid productId)
		{
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			IEnumerable<SPAppLicenseUser> licenseDirectorsForLicenseById;
			using (new SPServiceContextScope(this.serviceContext))
			{
				licenseDirectorsForLicenseById = proxy.GetLicenseDirectorsForLicenseById(this.GetCurrentUserKeyIfNotAdminScope(), licenseId, productId, 30, 0);
			}
			return licenseDirectorsForLicenseById;
		}

		// Token: 0x06021A50 RID: 137808 RVA: 0x00BBCFE8 File Offset: 0x00BBB1E8
		internal IEnumerable<SPAppLicenseUser> AddLicenseDirectors(Guid licenseId, Guid productId, SPAppLicenseUser[] users)
		{
			if (users == null)
			{
				throw new ArgumentNullException("users");
			}
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			IEnumerable<SPAppLicenseUser> enumerable;
			using (new SPServiceContextScope(this.serviceContext))
			{
				enumerable = proxy.AddLicenseDirectors(this.GetCurrentUserKeyIfNotAdminScope(), licenseId, productId, users);
			}
			return enumerable;
		}

		// Token: 0x06021A51 RID: 137809 RVA: 0x00BBD044 File Offset: 0x00BBB244
		internal IEnumerable<SPAppLicenseUser> RemoveLicenseDirectors(Guid licenseId, Guid productId, SPAppLicenseUser[] users)
		{
			if (users == null)
			{
				throw new ArgumentNullException("users");
			}
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			IEnumerable<SPAppLicenseUser> enumerable;
			using (new SPServiceContextScope(this.serviceContext))
			{
				enumerable = proxy.RemoveLicenseDirectors(this.GetCurrentUserKeyIfNotAdminScope(), licenseId, productId, users);
			}
			return enumerable;
		}

		// Token: 0x06021A52 RID: 137810 RVA: 0x00BBD0A0 File Offset: 0x00BBB2A0
		public SPAppLicenseCollection GetManageableAppLicensesForApp(bool forCurrentUser, Guid productId, int limitCount)
		{
			if (!forCurrentUser)
			{
				this.CheckActOnAllUsersPermission();
			}
			AppManagementServiceApplicationProxy proxy = this.GetProxy();
			SPAppLicenseCollection spappLicenseCollection;
			using (new SPServiceContextScope(this.serviceContext))
			{
				spappLicenseCollection = new SPAppLicenseCollection(proxy.GetManageableAppLicensesForApp(this.GetCurrentUserKeyIfNeeded(forCurrentUser), productId, limitCount));
			}
			return spappLicenseCollection;
		}

		// Token: 0x06021A53 RID: 137811 RVA: 0x00BBD0FC File Offset: 0x00BBB2FC
		private AppManagementServiceApplicationProxy GetProxy()
		{
			return SPAppLicenseManager.GetProxy(this.serviceContext);
		}

		// Token: 0x06021A54 RID: 137812 RVA: 0x00BBD10C File Offset: 0x00BBB30C
		private string GetCurrentUserKeyIfNotAdminScope()
		{
			string text = null;
			if (!this.IsAdminScope())
			{
				text = this.GetCurrentUserKey();
			}
			return text;
		}

		// Token: 0x06021A55 RID: 137813 RVA: 0x00BBD12C File Offset: 0x00BBB32C
		private string GetCurrentUserKeyIfNeeded(bool forCurrentUser)
		{
			string text = null;
			if (forCurrentUser)
			{
				text = this.GetCurrentUserKey();
			}
			return text;
		}

		// Token: 0x06021A56 RID: 137814 RVA: 0x00BBD146 File Offset: 0x00BBB346
		private string GetCurrentUserKey()
		{
			return SPAppLicenseManager.GetCurrentUserKey(this.web);
		}

		// Token: 0x06021A57 RID: 137815 RVA: 0x00BBD153 File Offset: 0x00BBB353
		private void GetCurrentUserIdentityAndKey(out string userIdentity, out string userKey)
		{
			SPAppLicenseManager.GetCurrentUserIdentityAndKey(this.web, out userIdentity, out userKey);
		}

		// Token: 0x06021A58 RID: 137816 RVA: 0x00BBD162 File Offset: 0x00BBB362
		private bool IsAdminScope()
		{
			return SPAppLicenseManager.IsAdminScope(this.web);
		}

		// Token: 0x06021A59 RID: 137817 RVA: 0x00BBD16F File Offset: 0x00BBB36F
		private void CheckActOnAllUsersPermission()
		{
			if (!this.IsAdminScope())
			{
				ULS.SendTraceTag(295446U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "An unauthorized request to get all users data has been done to the sharepoint app licensing service.");
				throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseNoRightsError", new object[0]));
			}
		}

		// Token: 0x06021A5A RID: 137818 RVA: 0x00BBD1FC File Offset: 0x00BBB3FC
		private IEnumerable<SPAppLicense> FilterSortAndPageManageableAppLicenses(string searchPhrase, int pageSize, int startingLicenseNumber, ManageableAppLicensesSortOrder sortOrder, IEnumerable<SPAppLicense> manageableAppLicenses, out int licenseCount)
		{
			if (!string.IsNullOrEmpty(searchPhrase))
			{
				manageableAppLicenses = manageableAppLicenses.Where<SPAppLicense>((SPAppLicense lic) => (lic as SPManageableAppLicense).LicensedAppInfo.AppName.IndexOf(searchPhrase, StringComparison.CurrentCultureIgnoreCase) != -1);
			}
			licenseCount = manageableAppLicenses.Count<SPAppLicense>();
			switch (sortOrder)
			{
			case ManageableAppLicensesSortOrder.AscendingAppName:
				manageableAppLicenses = manageableAppLicenses.OrderBy<SPAppLicense, string>((SPAppLicense lic) => (lic as SPManageableAppLicense).LicensedAppInfo.AppName, StringComparer.CurrentCultureIgnoreCase);
				break;
			case ManageableAppLicensesSortOrder.DescendingAppName:
				manageableAppLicenses = manageableAppLicenses.OrderByDescending<SPAppLicense, string>((SPAppLicense lic) => (lic as SPManageableAppLicense).LicensedAppInfo.AppName, StringComparer.CurrentCultureIgnoreCase);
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

		// Token: 0x06021A5B RID: 137819 RVA: 0x00BBD2E8 File Offset: 0x00BBB4E8
		internal static string GetCurrentUserKey(SPWeb web)
		{
			string text = null;
			string text2 = null;
			SPAppLicenseManager.GetCurrentUserIdentityAndKey(web, out text, out text2);
			return text2;
		}

		// Token: 0x06021A5C RID: 137820 RVA: 0x00BBD304 File Offset: 0x00BBB504
		internal static void RegisterAppIdForProductId(Guid productId, string appId, Guid appInstanceId)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentNullException("appId");
			}
			SPServiceContext spserviceContext = SPServiceContext.Current;
			if (spserviceContext == null)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1955617U, ULSCat.msoulscat_WSS_AppMarketplace, "AppManagementServiceApplicationProxyNotAvailable", new object[0]);
			}
			appId = SPAppPrincipalInfo.NormalizeAppIdentifier(spserviceContext, appId);
			if (appId.Length > 256)
			{
				throw new ArgumentOutOfRangeException("appId");
			}
			AppManagementServiceApplicationProxy proxy = SPAppLicenseManager.GetProxy(spserviceContext);
			proxy.RegisterAppIdForProductId(productId, appId, appInstanceId);
		}

		// Token: 0x06021A5D RID: 137821 RVA: 0x00BBD380 File Offset: 0x00BBB580
		internal static void UnregisterAppIdForProductId(Guid productId, string appId, Guid appInstanceId)
		{
			if (string.IsNullOrEmpty(appId))
			{
				throw new ArgumentNullException("appId");
			}
			SPServiceContext spserviceContext = SPServiceContext.Current;
			if (spserviceContext == null)
			{
				SPUtility.ThrowSPExceptionWithTraceTag(1955618U, ULSCat.msoulscat_WSS_AppMarketplace, "AppManagementServiceApplicationProxyNotAvailable", new object[0]);
			}
			appId = SPAppPrincipalInfo.NormalizeAppIdentifier(spserviceContext, appId);
			if (appId.Length > 256)
			{
				throw new ArgumentOutOfRangeException("appId");
			}
			AppManagementServiceApplicationProxy proxy = SPAppLicenseManager.GetProxy(spserviceContext);
			proxy.UnregisterAppIdForProductId(productId, appId, appInstanceId);
		}

		// Token: 0x06021A5E RID: 137822 RVA: 0x00BBD3FC File Offset: 0x00BBB5FC
		internal static SPAppLicenseUser[] GetLicenseUsersFromUserIdentities(IEnumerable<string> userIdentities)
		{
			List<SPAppLicenseUser> list = null;
			SPAppLicenseUser[] array = null;
			if (userIdentities != null)
			{
				list = new List<SPAppLicenseUser>();
				foreach (string text in userIdentities)
				{
					string fullUserKeyFromFullName = SPUtility.GetFullUserKeyFromFullName(text);
					list.Add(new SPAppLicenseUser(text, fullUserKeyFromFullName));
				}
				array = list.ToArray();
			}
			return array;
		}

		// Token: 0x06021A5F RID: 137823 RVA: 0x00BBD46C File Offset: 0x00BBB66C
		internal static bool CheckForImportLicenseRights(SPWeb web)
		{
			return SPAppLicenseManager.IsAdminScope(web) || SPAppAdministrationSecurityContext.IsUserWebAdminIgnoreAcp(web);
		}

		// Token: 0x06021A60 RID: 137824 RVA: 0x00BBD480 File Offset: 0x00BBB680
		private static string GetCurrentUserIdentifier(SPWeb web, out int userId)
		{
			SPUser currentSPUserOrThrow = SPAppLicenseManager.GetCurrentSPUserOrThrow(web);
			userId = currentSPUserOrThrow.ID;
			SPClaim spclaim = SPClaimProviderManager.Local.ConvertSPUserToClaim(currentSPUserOrThrow);
			return SPClaimProviderManager.Local.EncodeClaim(spclaim);
		}

		// Token: 0x06021A61 RID: 137825 RVA: 0x00BBD4B8 File Offset: 0x00BBB6B8
		private static void GetCurrentUserIdentityAndKey(SPWeb web, out string userIdentity, out string userKey)
		{
			int num = -1;
			userIdentity = SPAppLicenseManager.GetCurrentUserIdentifier(web, out num);
			if (num == 1073741823)
			{
				userKey = userIdentity;
				return;
			}
			userKey = SPUtility.GetFullUserKeyFromFullName(userIdentity);
		}

		// Token: 0x06021A62 RID: 137826 RVA: 0x00BBD4E8 File Offset: 0x00BBB6E8
		private static SPUser GetCurrentSPUserOrThrow(SPWeb web)
		{
			SPUser currentUser = web.CurrentUser;
			if (currentUser == null)
			{
				ULS.SendTraceTag(295445U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Non-site user is trying to access licensing data.");
				throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementLicenseNoRightsError", new object[0]));
			}
			return currentUser;
		}

		// Token: 0x06021A63 RID: 137827 RVA: 0x00BBD534 File Offset: 0x00BBB734
		private static AppManagementServiceApplicationProxy GetProxy(SPServiceContext context)
		{
			AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(context);
			if (proxy == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceProxyNotAvailable", new object[0]));
			}
			return proxy;
		}

		// Token: 0x06021A64 RID: 137828 RVA: 0x00BBD56D File Offset: 0x00BBB76D
		private static bool IsTenantAdmin(SPWeb web)
		{
			return web.Site.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration;
		}

		// Token: 0x06021A65 RID: 137829 RVA: 0x00BBD57D File Offset: 0x00BBB77D
		private static bool IsAdminScope(SPWeb web)
		{
			return SPFarm.Local.CurrentUserIsAdministrator() || SPAppLicenseManager.IsTenantAdmin(web);
		}

		// Token: 0x0401B115 RID: 110869
		private const int LicenseCacheCleanUpTimerInterval = 300000;

		// Token: 0x0401B116 RID: 110870
		private const int OAuthAppIdLength = 256;

		// Token: 0x0401B117 RID: 110871
		private const int PurchaserIdLength = 16;

		// Token: 0x0401B118 RID: 110872
		private const int AssetIdMinLength = 10;

		// Token: 0x0401B119 RID: 110873
		private const int AssetIdMaxLength = 14;

		// Token: 0x0401B11A RID: 110874
		private SPWeb web;

		// Token: 0x0401B11B RID: 110875
		private SPServiceContext serviceContext;

		// Token: 0x0401B11C RID: 110876
		private Regex purchaserIdValidator = new Regex(string.Format(CultureInfo.InvariantCulture, "^[A-Fa-f0-9]{{{0}}}$", new object[] { 16.ToString(CultureInfo.InvariantCulture) }), RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.CultureInvariant);

		// Token: 0x0401B11D RID: 110877
		private Regex assetIdValidator = new Regex(string.Format(CultureInfo.InvariantCulture, string.Concat(new string[]
		{
			"^[A-Za-z]{{2}}\\d{{",
			8.ToString(CultureInfo.InvariantCulture),
			",",
			12.ToString(CultureInfo.InvariantCulture),
			"}}$"
		}), new object[0]), RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.CultureInvariant);
	}
}
