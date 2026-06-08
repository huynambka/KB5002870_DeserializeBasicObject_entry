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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FC5 RID: 8133
	internal static class MarketplaceUtilities
	{
		// Token: 0x060140F3 RID: 82163 RVA: 0x007C5180 File Offset: 0x007C3380
		public static bool IsCriticalException(Exception exception)
		{
			Type type = exception.GetType();
			return type.Equals(typeof(StackOverflowException)) || type.Equals(typeof(OutOfMemoryException)) || type.Equals(typeof(InvalidProgramException)) || type.Equals(typeof(ThreadAbortException));
		}

		// Token: 0x060140F4 RID: 82164 RVA: 0x007C51DC File Offset: 0x007C33DC
		public static void DemandCorpGallerySite(SPWeb web)
		{
			if (!SPCorporateCuratedGallerySettingsFactory.IsSPCorporateCuratedGallery(web.Site) && web.ParentWeb == null)
			{
				throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppApproval_CorpGallerySiteOnly", new object[0]));
			}
		}

		// Token: 0x060140F5 RID: 82165 RVA: 0x007C520E File Offset: 0x007C340E
		public static void DemandSiteAdmin(SPWeb web)
		{
			if (!web.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppApproval_CorpGallerySiteAdminsOnly", new object[0]));
			}
		}

		// Token: 0x060140F6 RID: 82166 RVA: 0x007C5238 File Offset: 0x007C3438
		public static void DemandAppPermissionFlowEnabled()
		{
			if (!SPAppApprovalUtility.IsAppPermissionRequestFlowEnabled(SPContext.Current))
			{
				ULS.SendTraceTag(3540826U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "A UI entry point was encountered by the user for the app permission request flow but this feature is currently dark.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppApproval_AppPermissionRequestFlowNotTurnedOn", new object[0]));
			}
		}

		// Token: 0x060140F7 RID: 82167 RVA: 0x007C5278 File Offset: 0x007C3478
		internal static void AutoInstallApp(string webUrl, string appCatalogId, string productId, SPAppMetadataCatalogType appCatalog, string oauthAppId, SPTenantAppInstanceData tenantDeployData)
		{
			ULS.SendTraceTag(3674336U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Starting to auto-install app to web at url '{0}' with appCatalogId:{1}, productId:{2}, appCatalog:{3}, oauthAppId:{4}, tenantDeploy:{5}", new object[]
			{
				webUrl,
				appCatalogId,
				productId,
				appCatalog.ToString(),
				oauthAppId,
				(null != tenantDeployData).ToString()
			});
			if (SPAppMetadataCatalogType.SharePoint == appCatalog)
			{
				throw new SPException("Cannot auto-install SP OOB apps like list/libraries and appified features.");
			}
			Guid guid;
			if (!Guid.TryParse(productId, out guid))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_InvalidProductID", new object[] { productId }));
			}
			using (SPSite spsite = new SPSite(webUrl))
			{
				using (SPWeb spweb = spsite.OpenWeb())
				{
					if ((SPAppMetadataCatalogType.Corporate == appCatalog || tenantDeployData != null) && !SPTenantCorporateCatalogAccessor.IsCorporateCatalogOn(spweb))
					{
						throw new SPException("Cannot tenant deploy or install from app catalog when the app catalog is not available.");
					}
					if (tenantDeployData != null && SPCorporateCuratedGallerySettingsFactory.GetSettings(spsite).HostSiteId != spsite.ID)
					{
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "TenantScopedAppNotCorporateGallerySite", new object[0]));
					}
					SPAppInstance spappInstance = null;
					if (!MarketplaceUtilities.TryGetAppInstance(spweb, guid, out spappInstance) || spappInstance == null)
					{
						if (appCatalog == SPAppMetadataCatalogType.OfficeOnline)
						{
							if (string.IsNullOrEmpty(appCatalogId))
							{
								throw new SPException("A non-empty app Catalog Id (asset ID) needs to be provided to auto-install from Office.com.");
							}
							string fakeAutoInstallLicenseToken = MarketplaceUtilities.GetFakeAutoInstallLicenseToken(appCatalogId, productId, MarketplaceUtilities.GetDeploymentId(spweb).ToString("B", CultureInfo.InvariantCulture));
							string text = spweb.LanguageCulture.ToString();
							string twoLetterISORegionName = new RegionInfo(spweb.LanguageCulture.ToString()).TwoLetterISORegionName;
							SPAppLicense spappLicense = SPAppLicense.CreateAppLicenseFromEntitlementToken(fakeAutoInstallLicenseToken, text, twoLetterISORegionName, null);
							SPAppMetadataDetail spappMetadataDetail = null;
							OfficeProxy.GetAppDetails(spweb, twoLetterISORegionName, text, appCatalogId, out spappMetadataDetail);
							if (!MarketplaceUtilities.TryImportLicense(spweb, spappLicense, text, twoLetterISORegionName, spappMetadataDetail.BasicDetails.Title, spappMetadataDetail.BasicDetails.ThumbnailUrl, spappMetadataDetail.BasicDetails.Publisher, spappMetadataDetail.SubType))
							{
								throw new SPException(string.Format(CultureInfo.InvariantCulture, "Unable to import the fake auto-install license token for asset id '{0}'", new object[] { appCatalogId }));
							}
						}
						else if (SPAppMetadataCatalogType.Corporate == appCatalog && string.IsNullOrEmpty(appCatalogId))
						{
							using (SPTenantCorporateCatalogAccessor sptenantCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(spweb))
							{
								appCatalogId = sptenantCorporateCatalogAccessor.GetAppIdWithProductID(productId, null);
								if (string.IsNullOrEmpty(appCatalogId))
								{
									throw new SPException(string.Format(CultureInfo.InvariantCulture, "Cannot find app with product id '{0}' in app catalog.", new object[] { productId }));
								}
							}
						}
						MarketplaceUtilities.TriggerAppInstall(spweb, productId, appCatalog, oauthAppId, false, CultureInfo.InvariantCulture);
					}
					if (tenantDeployData != null)
					{
						if (spappInstance == null && (!MarketplaceUtilities.TryGetAppInstance(spweb, guid, out spappInstance) || spappInstance == null))
						{
							throw new SPException("Cannot find the app instance in order to tenant deploy it.");
						}
						tenantDeployData.SetWebPermission(spweb, spappInstance);
						string dataContractObjectAsXmlString = SPUtilityInternal.GetDataContractObjectAsXmlString(tenantDeployData);
						SprocWrappers.SetTenantAppDataOnAppInstance(spweb.Site.SqlSession, spweb.Site.ID, spappInstance.Id, dataContractObjectAsXmlString);
						AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(spweb);
						appRegistrationAdmin.UpdateAppDeploymentData(spappInstance.AppPrincipalId, new Guid?(spappInstance.Id), dataContractObjectAsXmlString);
					}
				}
			}
		}

		// Token: 0x060140F8 RID: 82168 RVA: 0x007C55AC File Offset: 0x007C37AC
		internal static void TriggerAppInstall(SPWeb web, string appCatalogId, SPAppMetadataCatalogType appCatalog, string oauthAppId, bool isUpgrade, CultureInfo installationCulture)
		{
			switch (appCatalog)
			{
			case SPAppMetadataCatalogType.OfficeOnline:
			{
				Guid guid = Guid.Parse(appCatalogId);
				MarketplaceUtilities.StartAppDownload(web, guid, oauthAppId, isUpgrade, installationCulture);
				return;
			}
			case SPAppMetadataCatalogType.Corporate:
				break;
			case SPAppMetadataCatalogType.SharePoint:
				goto IL_00A8;
			case SPAppMetadataCatalogType.SiteCollectionCorporate:
			{
				using (SPSiteCollectionCorporateCatalogAccessor spsiteCollectionCorporateCatalogAccessor = new SPSiteCollectionCorporateCatalogAccessor(web))
				{
					Stream appPackage = spsiteCollectionCorporateCatalogAccessor.GetAppPackage(appCatalogId);
					SPAppMetadataDetail appDetails = spsiteCollectionCorporateCatalogAccessor.GetAppDetails(appCatalogId);
					MarketplaceUtilities.InstallAppSynchronously(web, appPackage, oauthAppId, appDetails.ProductId, isUpgrade, installationCulture, SPAppSource.SiteCollectionCorporateCatalog);
					return;
				}
				break;
			}
			default:
				goto IL_00A8;
			}
			using (SPTenantCorporateCatalogAccessor sptenantCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(web))
			{
				Stream appPackage2 = sptenantCorporateCatalogAccessor.GetAppPackage(appCatalogId);
				SPAppMetadataDetail appDetails2 = sptenantCorporateCatalogAccessor.GetAppDetails(appCatalogId);
				MarketplaceUtilities.InstallAppSynchronously(web, appPackage2, oauthAppId, appDetails2.ProductId, isUpgrade, installationCulture, SPAppSource.CorporateCatalog);
				return;
			}
			IL_00A8:
			throw new NotSupportedException();
		}

		// Token: 0x060140F9 RID: 82169 RVA: 0x007C5684 File Offset: 0x007C3884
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
				ULS.SendTraceTag(3674337U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An exception was thrown while trying to verify the app license. token:{0}; Exception:{1}", new object[]
				{
					rawXMLEntitlementToken,
					ex.ToString()
				});
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
				return false;
			}
			return true;
		}

		// Token: 0x060140FA RID: 82170 RVA: 0x007C56F0 File Offset: 0x007C38F0
		internal static bool TryImportLicense(SPWeb web, SPAppLicense license, string contentMarket, string billingMarket, string appName, string iconUrl, string providerName, int subtype)
		{
			try
			{
				SPAppLicenseManager spappLicenseManager = new SPAppLicenseManager(web);
				spappLicenseManager.ImportLicense(license, contentMarket, billingMarket, appName, new Uri(iconUrl), providerName, subtype);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3674338U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An exception was thrown while trying to import the app license. AppName:{0}; Exception:{1}", new object[]
				{
					appName,
					ex.ToString()
				});
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
				return false;
			}
			return true;
		}

		// Token: 0x060140FB RID: 82171 RVA: 0x007C576C File Offset: 0x007C396C
		internal static bool TryGetAppLicense(SPWeb web, bool forCurrentUser, Guid productId, bool manageable, out SPAppLicense license)
		{
			try
			{
				SPAppLicenseManager spappLicenseManager = new SPAppLicenseManager(web);
				if (manageable)
				{
					license = SPUtility.GetTopEntitlement(spappLicenseManager.GetManageableAppLicensesForApp(forCurrentUser, productId, 100), true);
				}
				else
				{
					license = SPUtility.GetTopEntitlement(spappLicenseManager.CheckLicense(productId), true);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3674339U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An exception was thrown while trying to get the {0} app license. Product Id:{1}; Exception:{2}", new object[]
				{
					manageable ? "manageable" : "entitled",
					productId,
					ex.ToString()
				});
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
				license = null;
				return false;
			}
			return true;
		}

		// Token: 0x060140FC RID: 82172 RVA: 0x007C5814 File Offset: 0x007C3A14
		internal static bool TryGetAppInstance(SPWeb web, Guid productId, out SPAppInstance instance)
		{
			try
			{
				IList<SPAppInstance> appInstancesByProductId = SPAppCatalog.GetAppInstancesByProductId(web, productId);
				if (appInstancesByProductId.Count > 0)
				{
					if (appInstancesByProductId.Count > 1)
					{
						ULS.SendTraceTag(3674368U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "There is more than one app instance for product id '{0}' in the web with URL '{1}'.", new object[] { productId, web.Url });
					}
					instance = appInstancesByProductId[0];
				}
				else
				{
					instance = null;
				}
			}
			catch (Exception ex)
			{
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
				instance = null;
				return false;
			}
			return true;
		}

		// Token: 0x060140FD RID: 82173 RVA: 0x007C58A0 File Offset: 0x007C3AA0
		internal static void CheckPrerequisites(List<SPAppMetadata> appMetadataList, SPWeb web)
		{
			if (appMetadataList == null)
			{
				return;
			}
			SPAppPrerequisitesChecker spappPrerequisitesChecker = new SPAppPrerequisitesChecker(web);
			spappPrerequisitesChecker.Check(appMetadataList);
		}

		// Token: 0x060140FE RID: 82174 RVA: 0x007C58C0 File Offset: 0x007C3AC0
		internal static void CheckPrerequisites(SPAppMetadataDetail appMetadataDetails, SPWeb web)
		{
			if (appMetadataDetails == null)
			{
				return;
			}
			string appPermissionRequiredRightsResult = MarketplaceUtilities.GetAppPermissionRequiredRightsResult(appMetadataDetails, web);
			if (!string.IsNullOrEmpty(appPermissionRequiredRightsResult))
			{
				appMetadataDetails.BasicDetails.PrerequisitesMet = false;
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_RequestApproval", new object[0]);
				string text = (appMetadataDetails.BasicDetails.NeedsTenantAdminInstallationApproval ? string.Format(CultureInfo.InvariantCulture, "<div><span>{0}</span>&nbsp;<a id='requesttenantpermission' class='ms-storefront-requesttenantpermission' onclick='javascript:SP.Storefront.StorefrontPublic.startPermissionsRequest();'><span></span>{1}</a></div>", new object[]
				{
					SPHttpUtility.HtmlEncode(appPermissionRequiredRightsResult),
					SPHttpUtility.HtmlEncode(@string)
				}) : appPermissionRequiredRightsResult);
				appMetadataDetails.BasicDetails.PrerequisitesCheckingMessage = text;
				return;
			}
			SPAppPrerequisitesChecker spappPrerequisitesChecker = new SPAppPrerequisitesChecker(web);
			List<SPCapability> list = null;
			List<SPCapability> list2 = null;
			List<SPCapability> list3 = null;
			List<SPCapability> list4 = null;
			appMetadataDetails.BasicDetails.PrerequisitesMet = spappPrerequisitesChecker.Check(appMetadataDetails.BasicDetails, out list, out list2, out list3, out list4);
			if (list2 != null && list2.Count > 0)
			{
				if (list2.Count == 1 && list2[0].Type == SPCapabilityType.Language)
				{
					appMetadataDetails.BasicDetails.PrerequisitesCheckingMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_MissingLanguagePacks", new object[0]);
					return;
				}
				appMetadataDetails.BasicDetails.PrerequisitesCheckingMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_AppNotSupported", new object[0]);
				return;
			}
			else
			{
				if (list3 != null && list3.Count > 0)
				{
					appMetadataDetails.BasicDetails.PrerequisitesCheckingMessage = MarketplaceUtilities.FormatErrorMessageForPrerequisitesChecking(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_AppNotAvailableToTenant", new object[0]), list3, true);
					return;
				}
				if (list4 != null && list4.Count > 0)
				{
					appMetadataDetails.BasicDetails.PrerequisitesCheckingMessage = MarketplaceUtilities.FormatErrorMessageForPrerequisitesChecking(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_AppNotAvailableToUser", new object[0]), list4, true);
					return;
				}
				if (list != null && list.Count > 0)
				{
					appMetadataDetails.BasicDetails.PrerequisitesCheckingMessage = MarketplaceUtilities.FormatErrorMessageForPrerequisitesChecking(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_FeaturesNotActivated", new object[0]), list, false);
				}
				return;
			}
		}

		// Token: 0x060140FF RID: 82175 RVA: 0x007C5A90 File Offset: 0x007C3C90
		internal static void AddAppInstances(SPWeb web, List<SPAppMetadata> appMetadataList)
		{
			Dictionary<Guid, SPAppInstance> dictionary = new Dictionary<Guid, SPAppInstance>();
			IList<SPAppInstance> appInstances = SPAppCatalog.GetAppInstances(web);
			foreach (SPAppInstance spappInstance in appInstances)
			{
				dictionary.Add(spappInstance.App.ProductId, spappInstance);
			}
			if (appMetadataList != null)
			{
				foreach (SPAppMetadata spappMetadata in appMetadataList)
				{
					SPAppInstance spappInstance2 = null;
					if (dictionary.TryGetValue(spappMetadata.ProductId, out spappInstance2))
					{
						spappMetadata.Instance = SPAppInstanceMetadata.Create(spappInstance2);
					}
				}
			}
		}

		// Token: 0x06014100 RID: 82176 RVA: 0x007C5B50 File Offset: 0x007C3D50
		internal static Guid GetDeploymentId(SPWeb web)
		{
			Guid guid = Guid.Empty;
			try
			{
				SPAppLicenseManager spappLicenseManager = new SPAppLicenseManager(web);
				guid = spappLicenseManager.GetDeploymentId();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3674369U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An exception was thrown while getting the deployment id. {0}", new object[] { ex.ToString() });
				throw;
			}
			return guid;
		}

		// Token: 0x06014101 RID: 82177 RVA: 0x007C5BB0 File Offset: 0x007C3DB0
		private static void StartAppDownload(SPWeb web, Guid productId, string oauthAppId, bool isUpgrade, CultureInfo installationCulture)
		{
			SPAppLicense spappLicense = null;
			MarketplaceUtilities.TryGetAppLicense(web, true, productId, false, out spappLicense);
			if (spappLicense == null)
			{
				ULS.SendTraceTag(3674370U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Cannot download app with product Id {0} because user does not have a license for it.", new object[] { productId });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "GenericUnexpectedError", new object[0]));
			}
			string assetId = spappLicense.AssetId;
			string rawXMLLicenseToken = spappLicense.RawXMLLicenseToken;
			string billingMarket = spappLicense.BillingMarket;
			string contentMarket = spappLicense.ContentMarket;
			SPAppMetadataDetail spappMetadataDetail = null;
			OfficeProxy.GetAppDetails(web, billingMarket, contentMarket, assetId, out spappMetadataDetail);
			long num = 0L;
			Stream stream;
			string text;
			OfficeProxy.GetAppDownloadStream(billingMarket, contentMarket, rawXMLLicenseToken, out stream, out num, out text);
			MarketplaceUtilities.InstallApp(web, spappMetadataDetail.Fingerprint, stream, oauthAppId, spappMetadataDetail.ProductId, spappMetadataDetail.BasicDetails.VersionObject, spappMetadataDetail.BasicDetails.AssetId, spappMetadataDetail.BasicDetails.Title, num, isUpgrade, contentMarket, spappMetadataDetail.BasicDetails.ThumbnailUrl, installationCulture);
		}

		// Token: 0x06014102 RID: 82178 RVA: 0x007C5CA0 File Offset: 0x007C3EA0
		private static void InstallApp(SPWeb web, byte[] fingerprint, Stream appStream, string oauthAppId, Guid productId, Version version, string assetId, string title, long expectedSize, bool isUpgrade, string contentMarket, string iconUrl, CultureInfo installationCulture)
		{
			try
			{
				if (isUpgrade)
				{
					SPAppInstance spappInstance;
					if (MarketplaceUtilities.TryGetAppInstance(web, productId, out spappInstance) && spappInstance != null)
					{
						SPApp.AsyncLoadAndUpgrade(spappInstance.Id, fingerprint, appStream, web, productId, version, title, expectedSize, SPAppSource.Marketplace, contentMarket, assetId, iconUrl, oauthAppId);
					}
					else
					{
						ULS.SendTraceTag(3674371U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "An upgrade for App with product id {0} was triggered but that app was not found in web with URL {1}.", new object[]
						{
							productId.ToString(),
							web.Url
						});
					}
				}
				else
				{
					SPApp.AsyncLoadAndInstall(fingerprint, appStream, web, productId, version, title, expectedSize, SPAppSource.Marketplace, contentMarket, assetId, iconUrl, oauthAppId, installationCulture);
				}
			}
			catch (UnauthorizedAccessException ex)
			{
				SPGlobal.HandleUnauthorizedAccessException(ex, false);
			}
		}

		// Token: 0x06014103 RID: 82179 RVA: 0x007C5D50 File Offset: 0x007C3F50
		private static void InstallAppSynchronously(SPWeb web, Stream appStream, string oauthAppId, Guid productId, bool isUpgrade, CultureInfo installationCulture, SPAppSource source)
		{
			try
			{
				if (isUpgrade)
				{
					SPAppInstance spappInstance;
					if (MarketplaceUtilities.TryGetAppInstance(web, productId, out spappInstance) && spappInstance != null)
					{
						SPApp spapp = MarketplaceUtilities.CreateAppUsingPackageMetadata(appStream, web, source, false, null, null);
						spappInstance.Upgrade(spapp);
					}
					else
					{
						ULS.SendTraceTag(3674372U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "An upgrade for App with product id {0} was triggered but that app was not found in web with URL {1}.", new object[]
						{
							productId.ToString(),
							web.Url
						});
					}
				}
				else
				{
					SPApp spapp2 = MarketplaceUtilities.CreateAppUsingPackageMetadata(appStream, web, source, false, null, null);
					Guid guid = spapp2.CreateAppInstance(web, installationCulture);
					SPAppInstance appInstance = SPAppCatalog.GetAppInstance(web, guid);
					appInstance.SetOAuthAppId(web, oauthAppId);
					appInstance.Install();
				}
			}
			catch (UnauthorizedAccessException ex)
			{
				SPGlobal.HandleUnauthorizedAccessException(ex, false);
			}
		}

		// Token: 0x06014104 RID: 82180 RVA: 0x007C5E14 File Offset: 0x007C4014
		private static string FormatErrorMessageForPrerequisitesChecking(string messageTitle, List<SPCapability> missingCapabilities, bool useName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<div><div class=\"{0}\">{1}</div><div class=\"{2} {3}\">", new object[] { "ms-textXSmall", messageTitle, "ms-storefront-notificationlist", "ms-textSmall" });
			foreach (SPCapability spcapability in missingCapabilities)
			{
				string text = (useName ? spcapability.Name : spcapability.Message);
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<div class=\"{0}\">{1}</div>", new object[]
				{
					"ms-storefront-notificationlistitem",
					SPHttpUtility.HtmlEncode(text)
				});
			}
			stringBuilder.Append("</div></div>");
			return stringBuilder.ToString();
		}

		// Token: 0x06014105 RID: 82181 RVA: 0x007C5EEC File Offset: 0x007C40EC
		private static string GetAppPermissionRequiredRightsResult(SPAppMetadataDetail appMetadataDetails, SPWeb web)
		{
			string text2;
			try
			{
				bool flag = false;
				string text;
				if (!SPAppPermissionProvider.GetCheckRequiredRightsResult(web, SPAppPermissionProvider.CreatePermissionsXElement(appMetadataDetails.BasicDetails.PermissionsXML), appMetadataDetails.ProductId, appMetadataDetails.BasicDetails.PermissionsXML, out flag, out text))
				{
					if (flag)
					{
						appMetadataDetails.BasicDetails.NeedsTenantAdminInstallationApproval = true;
					}
					text2 = text;
				}
				else
				{
					text2 = string.Empty;
				}
			}
			catch (Exception ex)
			{
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
				text2 = SPResource.GetString(CultureInfo.CurrentUICulture, "StorefrontUserDoesNotHaveEnoughPermissionToGrantAppPermission", new object[0]);
			}
			return text2;
		}

		// Token: 0x06014106 RID: 82182 RVA: 0x007C5F78 File Offset: 0x007C4178
		private static string GetFakeAutoInstallLicenseToken(string assetId, string productId, string deploymentId)
		{
			DateTime now = DateTime.Now;
			DateTime dateTime = DateTime.Now.AddYears(100);
			return string.Format(CultureInfo.InvariantCulture, "<r><t aid=\"{0}\" pid=\"{1}\" cid=\"0000000000000000\" did=\"{2}\" ts=\"0\" sl=\"true\" et=\"Free\" ad=\"{3}\" sd=\"{4}\" te=\"{5}\" /><d>0000000000000000000000000000000000000000000000000</d></r>", new object[]
			{
				assetId,
				productId,
				deploymentId,
				now.ToString("o", CultureInfo.InvariantCulture),
				now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
				dateTime.ToString("o", CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x06014107 RID: 82183 RVA: 0x007C5FFC File Offset: 0x007C41FC
		private static SPApp CreateAppUsingPackageMetadata(Stream appStream, SPWeb web, SPAppSource source, bool isCabStream, string assetId, string contentMarket)
		{
			SPApp spapp;
			try
			{
				spapp = SPApp.CreateAppUsingPackageMetadata(appStream, web, source, isCabStream, assetId, contentMarket);
			}
			catch (InvalidOperationException ex)
			{
				throw new SPException(ex.Message, ex);
			}
			return spapp;
		}
	}
}
