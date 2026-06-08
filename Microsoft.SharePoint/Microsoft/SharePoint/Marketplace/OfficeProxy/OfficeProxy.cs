using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CCD RID: 7373
	internal class OfficeProxy
	{
		// Token: 0x170058E9 RID: 22761
		// (get) Token: 0x06012465 RID: 74853 RVA: 0x00703B4C File Offset: 0x00701D4C
		internal static string ClientId
		{
			get
			{
				OfficeProxySettings officeProxySettings = OfficeProxySettings.GetOfficeProxySettings();
				if (officeProxySettings != null && !string.IsNullOrWhiteSpace(officeProxySettings.ClientId))
				{
					return officeProxySettings.ClientId;
				}
				return "SP";
			}
		}

		// Token: 0x170058EA RID: 22762
		// (get) Token: 0x06012466 RID: 74854 RVA: 0x00703B84 File Offset: 0x00701D84
		internal static Version ContractVersion
		{
			get
			{
				Version serviceVersion = OfficeServiceUrls.ServiceVersion;
				Version proxyVersion = OfficeProxySettings.ProxyVersion;
				if (!(null != serviceVersion))
				{
					return proxyVersion;
				}
				if (serviceVersion.CompareTo(proxyVersion) >= 0)
				{
					return proxyVersion;
				}
				return serviceVersion;
			}
		}

		// Token: 0x06012467 RID: 74855 RVA: 0x00703BB5 File Offset: 0x00701DB5
		private OfficeProxy()
		{
		}

		// Token: 0x06012468 RID: 74856 RVA: 0x00703BC8 File Offset: 0x00701DC8
		public static void GetCategories(string billingMarket, string contentMarket, out List<OfficeCategory> categories)
		{
			categories = new List<OfficeCategory>();
			XDocument xdocument = null;
			HttpWebResponse httpWebResponse = OfficeProxy.MakeRequestCategories(billingMarket, contentMarket, OfficeProxy.OfficeSPRootCategory);
			if (!OfficeProxy.TryGetResponseDocument(httpWebResponse, out xdocument, null))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError", new object[0]));
			}
			IEnumerable<CategoryAssetInfo> enumerable = from categoryElement in xdocument.Descendants(OfficeProxy.OfficeNamespace + "tag")
				select new CategoryAssetInfo(categoryElement);
			List<CategoryAssetInfo> list = new List<CategoryAssetInfo>(enumerable.Cast<CategoryAssetInfo>());
			foreach (CategoryAssetInfo categoryAssetInfo in list)
			{
				try
				{
					OfficeCategory officeCategory = OfficeCategory.Create(categoryAssetInfo);
					categories.Add(officeCategory);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1112099U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An error occurred while processing category {0} from Office.com. Skipping the item. Exception: {1}", new object[]
					{
						categoryAssetInfo.Title,
						ex.ToString()
					});
					if (MarketplaceUtilities.IsCriticalException(ex))
					{
						throw;
					}
				}
			}
		}

		// Token: 0x06012469 RID: 74857 RVA: 0x00703CF8 File Offset: 0x00701EF8
		public static void GetApps(string billingMarket, string contentMarket, string categoryID, bool free, string sort, string query, bool promoted, SPAppSubtype subtype, out List<SPAppMetadata> apps, out int totalApps)
		{
			OfficeProxy.GetApps(billingMarket, contentMarket, categoryID, free, sort, query, promoted, subtype, null, out apps, out totalApps);
		}

		// Token: 0x0601246A RID: 74858 RVA: 0x00703D24 File Offset: 0x00701F24
		public static void GetApps(string billingMarket, string contentMarket, string categoryID, bool free, string sort, string query, bool promoted, SPAppSubtype subtype, string uniqueCatalogId, out List<SPAppMetadata> apps, out int totalApps)
		{
			apps = new List<SPAppMetadata>();
			totalApps = 0;
			QueryType queryType = QueryType.Search;
			if (promoted)
			{
				queryType = QueryType.Recommended;
			}
			XDocument xdocument = null;
			HttpWebResponse httpWebResponse = OfficeProxy.MakeRequestAppsOrCategories(billingMarket, contentMarket, queryType, TrustLevel.CommunityTrusted, categoryID, free, sort, query, subtype, uniqueCatalogId);
			if (!OfficeProxy.TryGetResponseDocument(httpWebResponse, out xdocument, null))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError", new object[0]));
			}
			XElement xelement = xdocument.Root.Element(OfficeProxy.OfficeNamespace + "hdr");
			if (xelement != null)
			{
				string text = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "tot");
				int num = 0;
				totalApps = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num) ? num : 0);
			}
			IEnumerable<TemplateAssetInfo> enumerable = (from categoryElement in xdocument.Descendants(OfficeProxy.OfficeNamespace + "wa")
				select new TemplateAssetInfo(categoryElement)).Take<TemplateAssetInfo>(240);
			List<TemplateAssetInfo> list = new List<TemplateAssetInfo>(enumerable.Cast<TemplateAssetInfo>());
			foreach (TemplateAssetInfo templateAssetInfo in list)
			{
				try
				{
					SPAppMetadata spappMetadata = SPAppMetadata.Create(templateAssetInfo);
					apps.Add(spappMetadata);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1112128U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An error occurred while processing app {0} from Office.com. Skipping the item. Exception: {1}", new object[]
					{
						templateAssetInfo.Title,
						ex.ToString()
					});
					if (MarketplaceUtilities.IsCriticalException(ex))
					{
						throw;
					}
				}
			}
		}

		// Token: 0x0601246B RID: 74859 RVA: 0x00703ECC File Offset: 0x007020CC
		public static void GetAppDetails(string billingMarket, string contentMarket, string appId, out SPAppMetadataDetail appDetails)
		{
			OfficeProxy.GetAppDetails(SPContext.Current.Web, billingMarket, contentMarket, appId, out appDetails);
		}

		// Token: 0x0601246C RID: 74860 RVA: 0x00703EE1 File Offset: 0x007020E1
		public static void GetAppDetails(SPWeb web, string billingMarket, string contentMarket, string appId, out SPAppMetadataDetail appDetails)
		{
			OfficeProxy.GetAppDetails(web, billingMarket, contentMarket, appId, false, out appDetails);
		}

		// Token: 0x0601246D RID: 74861 RVA: 0x00703EF0 File Offset: 0x007020F0
		public static void GetAppDetails(SPWeb web, string billingMarket, string contentMarket, string appId, bool detailsPageRender, out SPAppMetadataDetail appDetails)
		{
			appDetails = new SPAppMetadataDetail(new Dictionary<string, object>());
			XDocument xdocument = null;
			HttpStatusCode httpStatusCode = HttpStatusCode.InternalServerError;
			HttpWebResponse httpWebResponse = OfficeProxy.MakeRequestAppDetails(billingMarket, contentMarket, appId, detailsPageRender);
			if (!OfficeProxy.TryGetResponseDocument(httpWebResponse, out xdocument, out httpStatusCode, null))
			{
				if (httpStatusCode == HttpStatusCode.NoContent)
				{
					ULS.SendTraceTag(2762241U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, "App with asset id:'{0}' was not found in Office.com content market:'{1}'", new object[] { appId, contentMarket });
				}
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, (httpStatusCode == HttpStatusCode.NoContent) ? "OfficeProxyAppRequestNoContentError" : "OfficeProxyConnectionError", new object[0]));
			}
			XElement xelement = xdocument.Root.Element(OfficeProxy.OfficeNamespace + "wadetail");
			if (xelement == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError", new object[0]));
			}
			TemplateAssetInfo templateAssetInfo = new TemplateAssetInfo(xelement);
			try
			{
				appDetails = SPAppMetadataDetail.Create(web, templateAssetInfo);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1112129U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An error occurred while processing item {0} from Office.com. Skipping the item. Exception: {1}", new object[]
				{
					templateAssetInfo.Title,
					ex.ToString()
				});
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x0601246E RID: 74862 RVA: 0x0070402C File Offset: 0x0070222C
		public static void GetAppDownloadStream(string billingMarket, string contentMarket, string rawXMLEntitlementToken, out Stream appDownloadStream, out long appStreamLength, out string responseUrl)
		{
			HttpWebResponse httpWebResponse = OfficeProxy.MakeRequestAppDownload(billingMarket, contentMarket, rawXMLEntitlementToken);
			if (httpWebResponse == null || httpWebResponse.StatusCode != HttpStatusCode.OK)
			{
				appDownloadStream = null;
				appStreamLength = 0L;
				responseUrl = string.Empty;
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError", new object[0]));
			}
			appDownloadStream = httpWebResponse.GetResponseStream();
			appStreamLength = httpWebResponse.ContentLength;
			responseUrl = httpWebResponse.ResponseUri.AbsolutePath;
		}

		// Token: 0x0601246F RID: 74863 RVA: 0x0070409C File Offset: 0x0070229C
		public static void GetPriceForApp(string billingMarket, string contentMarket, string appId, int seats, bool forSiteLicense, out string formattedPrice, out string originalPrice, out string percentOff, out bool isSiteLicensePrice)
		{
			formattedPrice = string.Empty;
			XDocument xdocument = null;
			HttpWebResponse httpWebResponse = OfficeProxy.MakeRequestAppPrice(billingMarket, contentMarket, appId, seats, forSiteLicense);
			if (!OfficeProxy.TryGetResponseDocument(httpWebResponse, out xdocument, null))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError", new object[0]));
			}
			XElement xelement = xdocument.Root.Element(OfficeProxy.OfficeNamespace + "price");
			if (xelement == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError", new object[0]));
			}
			formattedPrice = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "fcur");
			originalPrice = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "forig");
			percentOff = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "foff");
			string text = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "sl");
			int num = (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out num) ? num : 0);
			isSiteLicensePrice = num == 1;
		}

		// Token: 0x06012470 RID: 74864 RVA: 0x007041E0 File Offset: 0x007023E0
		public static void GetRevokedAssetsAndPrincipal(out IEnumerable<AppStateAssetInfo> revokedAssets, out IEnumerable<Guid> revokedClientIds)
		{
			using (new SPSimpleUsageMonitoredScope("Apps.OfficeProxy.GetRevokedAssetsAndPrincipal"))
			{
				XDocument xdocument = null;
				revokedAssets = null;
				revokedClientIds = null;
				ULS.SendTraceTag(3253386U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Querying office marketplace to get revoked assets and client ids.");
				HttpWebResponse httpWebResponse = OfficeProxy.MakeRevokedAppsQuery();
				if (OfficeProxy.TryGetResponseDocument(httpWebResponse, out xdocument, null))
				{
					revokedAssets = from assetElement in xdocument.Descendants(OfficeProxy.OfficeNamespace + "asset")
						select AppStateAssetInfo.CreateWithState(assetElement, AppState.Killed) into assetObject
						where assetObject != null
						select assetObject;
					List<Guid> list = new List<Guid>();
					foreach (string text in from clientIdAttribute in xdocument.Descendants(OfficeProxy.OfficeNamespace + "clientid").Attributes(OfficeProxy.OfficeNamespace + "clid")
						select clientIdAttribute.Value)
					{
						Guid guid;
						if (Guid.TryParse(text, out guid))
						{
							list.Add(guid);
						}
						else
						{
							ULS.SendTraceTag(3253387U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Invalid client id received from OMEX: {0}", new object[] { text });
						}
					}
					revokedClientIds = list;
				}
				else
				{
					ULS.SendTraceTag(3253388U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Failed to connect to office online web service. Response = '{0} ", new object[] { httpWebResponse });
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium) && revokedAssets != null && revokedClientIds != null)
				{
					string text2 = string.Join(" ,", revokedAssets.Select<AppStateAssetInfo, string>((AppStateAssetInfo assetInfo) => assetInfo.Id));
					string text3 = string.Join(" ,", revokedClientIds.Select<Guid, string>((Guid clientId) => clientId.ToString()));
					ULS.SendTraceTag(3253389U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Office marketplace responded with the following revoked assets: {0} and the following client Ids: {1}", new object[] { text2, text3 });
				}
			}
		}

		// Token: 0x06012471 RID: 74865 RVA: 0x00704598 File Offset: 0x00702798
		public static List<AppStateAssetInfo> GetRevokedAppAssetIds()
		{
			List<AppStateAssetInfo> list2;
			using (new SPSimpleUsageMonitoredScope("Apps.OfficeProxy.GetRevokedAppAssetIds"))
			{
				List<AppStateAssetInfo> list = null;
				XDocument xdocument = null;
				ULS.SendTraceTag(2127568U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Querying office marketplace to get revoked assets.");
				HttpWebResponse httpWebResponse = OfficeProxy.MakeRevokedAppsQuery();
				if (OfficeProxy.TryGetResponseDocument(httpWebResponse, out xdocument, null))
				{
					IEnumerable<AppStateAssetInfo> enumerable = from assetElement in xdocument.Descendants(OfficeProxy.OfficeNamespace + "asset")
						let assetObject = AppStateAssetInfo.CreateWithState(assetElement, AppState.Killed)
						where assetObject != null
						select assetObject;
					list = new List<AppStateAssetInfo>(enumerable.Cast<AppStateAssetInfo>());
				}
				else
				{
					ULS.SendTraceTag(1893326U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Failed to connect to office online web service. Response = '{0} ", new object[] { httpWebResponse });
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium) && list != null)
				{
					IEnumerable<string> enumerable2 = list.Select<AppStateAssetInfo, string>((AppStateAssetInfo asset) => asset.Id);
					string text = string.Join(" ,", enumerable2);
					ULS.SendTraceTag(2127569U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Office marketplace responded with the following revoked assets: {0} ", new object[] { text });
				}
				list2 = list;
			}
			return list2;
		}

		// Token: 0x06012472 RID: 74866 RVA: 0x0070474C File Offset: 0x0070294C
		public static void GetAppState(List<MarketplaceAsset> assetsToGet, out List<AppStateAssetInfo> assets)
		{
			using (new SPSimpleUsageMonitoredScope("Apps.OfficeProxy.GetAppState"))
			{
				assets = null;
				XDocument xdocument = null;
				HttpWebResponse httpWebResponse = OfficeProxy.MakeAppStateQuery(assetsToGet);
				if (!OfficeProxy.TryGetResponseDocument(httpWebResponse, out xdocument, null))
				{
					ULS.SendTraceTag(905304U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Failed to connect to office online web service. Response = '{0} ", new object[] { httpWebResponse });
				}
				else
				{
					IEnumerable<AppStateAssetInfo> enumerable = from assetElement in xdocument.Descendants(OfficeProxy.OfficeNamespace + "asset")
						let assetObject = AppStateAssetInfo.Create(assetElement)
						where assetObject != null
						select assetObject;
					assets = new List<AppStateAssetInfo>(enumerable.Cast<AppStateAssetInfo>());
					if (assets == null || assets.Count <= 0)
					{
						ULS.SendTraceTag(905305U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "No assets received from OMEX app state query.");
					}
				}
			}
		}

		// Token: 0x06012473 RID: 74867 RVA: 0x00704878 File Offset: 0x00702A78
		internal static void RenewEntitlements(SPAppLicenseCollection entitlements, out List<SPAppLicense> renewedEntitlements, out List<SPAppLicenseKey> entitlementsToBeDeleted, out List<SPAppLicenseKey> entitlementsToBePreserved, out List<SPAppLicenseKey> entitlementsToBeRetried, string jobRunIdLogPrefix, ref int renewalServiceSubsequentFailureCount, ref bool renewalServiceHasSucceededOnce)
		{
			List<SPAppLicense> list = new List<SPAppLicense>();
			list.AddRange(entitlements);
			renewedEntitlements = new List<SPAppLicense>();
			entitlementsToBeDeleted = new List<SPAppLicenseKey>();
			entitlementsToBePreserved = new List<SPAppLicenseKey>();
			entitlementsToBeRetried = new List<SPAppLicenseKey>();
			int num = 0;
			while (list.Count > 0)
			{
				XDocument xdocument = null;
				SPAppLicenseCollection spappLicenseCollection = new SPAppLicenseCollection(new List<SPAppLicense>(list.Take<SPAppLicense>(100)));
				int num2 = spappLicenseCollection.Count<SPAppLicense>();
				ULS.SendTraceTag(1622742U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "Batch number {0}, including {1} licenses, is being sent to the Office Marketplace renewal web service to be renewed.", new object[]
				{
					++num,
					num2
				}));
				HttpWebResponse httpWebResponse = OfficeProxy.MakeBatchEntitlementRenewalQuery(spappLicenseCollection, jobRunIdLogPrefix);
				if (httpWebResponse == null)
				{
					OfficeProxy.HandleRenewalWebServiceResponseFailure(entitlementsToBeRetried, jobRunIdLogPrefix, ref renewalServiceSubsequentFailureCount, ref list, num, spappLicenseCollection, num2, "SendWebRequestUnsuccessful");
				}
				else if (httpWebResponse.StatusCode == HttpStatusCode.BadRequest)
				{
					ULS.SendTraceTag(1868436U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, jobRunIdLogPrefix + "The response of the Office batch license renewal web service has BadRequest status code");
					OfficeProxy.HandleRenewalWebServiceResponseFailure(entitlementsToBeRetried, jobRunIdLogPrefix, ref renewalServiceSubsequentFailureCount, ref list, num, spappLicenseCollection, num2, "BatchLicenseRenewalServiceReceivedBadRequest");
				}
				else if (!OfficeProxy.TryGetResponseDocument(httpWebResponse, out xdocument, jobRunIdLogPrefix))
				{
					ULS.SendTraceTag(1414156U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "Office batch license renewal web service returned an error or an unparsable response. Response = '{0}' ", new object[] { httpWebResponse }));
					OfficeProxy.HandleRenewalWebServiceResponseFailure(entitlementsToBeRetried, jobRunIdLogPrefix, ref renewalServiceSubsequentFailureCount, ref list, num, spappLicenseCollection, num2, "BatchLicenseRenewalServiceResponseUnavailable");
				}
				else
				{
					ULS.SendTraceTag(1622743U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "The whole POST response returned from Office Marketplace renewal web service for batch number {0}: {1}.", new object[]
					{
						num,
						xdocument.ToString(SaveOptions.DisableFormatting)
					}));
					IEnumerable<XElement> enumerable = xdocument.Descendants(OfficeProxy.OfficeNamespace + "asset");
					if (enumerable == null)
					{
						ULS.SendTraceTag(1414157U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, jobRunIdLogPrefix + "Office marketplace renewal web service returned an invalid response:\n{0}", new object[] { xdocument.ToString(SaveOptions.DisableFormatting) });
						OfficeProxy.HandleRenewalWebServiceResponseFailure(entitlementsToBeRetried, jobRunIdLogPrefix, ref renewalServiceSubsequentFailureCount, ref list, num, spappLicenseCollection, num2, "BatchLicenseRenewalServiceResponseMalformed");
					}
					else
					{
						if (enumerable.Count<XElement>() != num2)
						{
							ULS.SendTraceTag(1414158U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "Number of responses returned by Office batch license renewal web service, which is {0}, is not equal to the number of tokens sent for renewal, which was. {1}", new object[]
							{
								enumerable.Elements<XElement>().Count<XElement>(),
								num2
							}));
						}
						renewalServiceSubsequentFailureCount = 0;
						renewalServiceHasSucceededOnce = true;
						Dictionary<SPAppLicenseKey, SPAppLicense> dictionary = spappLicenseCollection.ToDictionary<SPAppLicense, SPAppLicenseKey>((SPAppLicense lic) => lic.UniqueKey);
						foreach (XElement xelement in enumerable)
						{
							string text = "None";
							LicenseValidityInfo licenseValidityInfo;
							if ((licenseValidityInfo = LicenseValidityInfo.TryGetLicenseValidityInfo(xelement, jobRunIdLogPrefix)) != null)
							{
								SPAppLicense licenseResponse = licenseValidityInfo.LicenseResponse;
								int statusCode = licenseValidityInfo.StatusCode;
								if (statusCode == 1)
								{
									text = "Renew";
									SPAppLicense spappLicense;
									if (dictionary.TryGetValue(licenseResponse.UniqueKey, out spappLicense))
									{
										renewedEntitlements.Add(spappLicense.UpdateTokenOrientedProperties(licenseResponse, true));
									}
									else
									{
										ULS.SendTraceTag(1414159U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "The license with product ID {0}, deployment ID {1} and purchaser ID {2} is not requested for renewal, but nevertheless returned by the Office batch license renewal web service", new object[] { licenseResponse.ProductId, licenseResponse.DeploymentId, licenseResponse.PurchaserIdentity }));
									}
								}
								else if (LicenseRenewalServiceProtocolConstants.StatusCodesForDeleteAction.Contains(statusCode))
								{
									text = "Delete";
									entitlementsToBeDeleted.Add(licenseResponse.UniqueKey);
								}
								else if (LicenseRenewalServiceProtocolConstants.StatusCodesForPreserveAction.Contains(statusCode))
								{
									text = "Preserve";
									entitlementsToBePreserved.Add(licenseResponse.UniqueKey);
								}
								else if (LicenseRenewalServiceProtocolConstants.StatusCodesForRetryAction.Contains(statusCode))
								{
									text = "Retry";
									entitlementsToBeRetried.Add(licenseResponse.UniqueKey);
								}
								string text2 = string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "License Status Code {0} - {1}, action: {2}. Asset ID: {3}, Product ID: {4}, Deployment ID: {5}, Purchaser ID: {6}, License Type: {7}, Subscription Status: {8}.", new object[]
								{
									statusCode,
									Enum.GetName(typeof(RequestStatus), statusCode),
									text,
									licenseResponse.AssetId,
									licenseResponse.ProductId,
									licenseResponse.DeploymentId,
									licenseResponse.PurchaserIdentity,
									licenseResponse.OmexLicenseType,
									licenseResponse.SubscriptionStatus
								});
								switch (statusCode)
								{
								case 0:
									ULS.SendTraceTag(6296069U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, text2);
									continue;
								case 1:
									ULS.SendTraceTag(6296070U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, text2);
									continue;
								case 2:
									ULS.SendTraceTag(6296032U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, text2);
									continue;
								case 3:
									ULS.SendTraceTag(6296071U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, text2);
									continue;
								case 4:
									ULS.SendTraceTag(6296068U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, text2);
									continue;
								case 5:
									ULS.SendTraceTag(6296034U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, text2);
									continue;
								case 6:
									ULS.SendTraceTag(6296064U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, text2);
									continue;
								case 7:
									ULS.SendTraceTag(6296066U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, text2);
									continue;
								case 8:
									ULS.SendTraceTag(6296072U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, text2);
									continue;
								case 9:
									ULS.SendTraceTag(6296073U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, text2);
									continue;
								case 10:
									ULS.SendTraceTag(6296033U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, text2);
									continue;
								case 11:
									ULS.SendTraceTag(6296065U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, text2);
									continue;
								case 13:
									ULS.SendTraceTag(6296035U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, text2);
									continue;
								case 15:
									ULS.SendTraceTag(6296067U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, text2);
									continue;
								}
								ULS.SendTraceTag(6296074U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, text2);
							}
						}
						list = new List<SPAppLicense>(list.Skip<SPAppLicense>(100));
					}
				}
			}
		}

		// Token: 0x06012474 RID: 74868 RVA: 0x00704F14 File Offset: 0x00703114
		private static void HandleRenewalWebServiceResponseFailure(List<SPAppLicenseKey> entitlementsToBeRetried, string jobRunIdLogPrefix, ref int renewalServiceSubsequentFailureCount, ref List<SPAppLicense> remainingEntitlements, int batchNumber, SPAppLicenseCollection batchForRenewal, int renewalBatchSize, string exceptionMessage)
		{
			ULS.SendTraceTag(1710170U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "Office Marketplace renewal web service failed to respond successfully for batch number {0}, including {1} licenses.", new object[] { batchNumber, renewalBatchSize }));
			renewalServiceSubsequentFailureCount++;
			if (renewalServiceSubsequentFailureCount >= 2)
			{
				ULS.SendTraceTag(1710171U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "Office Marketplace renewal web service failed to respond successfully {0} times consecutively.", new object[] { renewalServiceSubsequentFailureCount }));
			}
			if (renewalServiceSubsequentFailureCount == 5)
			{
				renewalServiceSubsequentFailureCount = 0;
				throw new EntitlementRenewalJobException(SPResource.GetString(CultureInfo.CurrentUICulture, exceptionMessage, new object[0]), 0);
			}
			ULS.SendTraceTag(1710172U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "Marking the whole batch with batch number {0}, including {1} licenses, as ToBeRetried and moving on to the next batch", new object[] { batchNumber, renewalBatchSize }));
			entitlementsToBeRetried.AddRange(batchForRenewal.Select<SPAppLicense, SPAppLicenseKey>((SPAppLicense lic) => lic.UniqueKey));
			remainingEntitlements = new List<SPAppLicense>(remainingEntitlements.Skip<SPAppLicense>(renewalBatchSize));
		}

		// Token: 0x06012475 RID: 74869 RVA: 0x0070504C File Offset: 0x0070324C
		public static void GetReviewsForApp(string contentMarket, string appId, string sort, string filter, out List<OfficeReview> reviews)
		{
			reviews = new List<OfficeReview>();
			XDocument xdocument = null;
			HttpWebResponse httpWebResponse = OfficeProxy.MakeRequestAppReviews(contentMarket, appId, sort, filter);
			if (!OfficeProxy.TryGetResponseDocument(httpWebResponse, out xdocument, null))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError", new object[0]));
			}
			IEnumerable<ReviewAssetInfo> enumerable = from reviewElement in xdocument.Descendants(OfficeProxy.OfficeNamespace + "review")
				select new ReviewAssetInfo(reviewElement);
			List<ReviewAssetInfo> list = new List<ReviewAssetInfo>(enumerable.Cast<ReviewAssetInfo>());
			foreach (ReviewAssetInfo reviewAssetInfo in list)
			{
				try
				{
					OfficeReview officeReview = OfficeReview.Create(reviewAssetInfo);
					reviews.Add(officeReview);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1112130U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An error occurred while processing review {0} from Office.com. Skipping the item. Exception: {1}", new object[]
					{
						reviewAssetInfo.Title,
						ex.ToString()
					});
					if (MarketplaceUtilities.IsCriticalException(ex))
					{
						throw;
					}
				}
			}
		}

		// Token: 0x06012476 RID: 74870 RVA: 0x00705190 File Offset: 0x00703390
		public static void GetMarkets(string userDefaultBillingMarket, string userDefaultContentMarket, string userIP, out List<OfficeMarket> markets, out bool validDefault)
		{
			markets = new List<OfficeMarket>();
			XDocument xdocument = null;
			HttpWebResponse httpWebResponse = OfficeProxy.MakeRequestMarkets(userIP);
			if (!OfficeProxy.TryGetResponseDocument(httpWebResponse, out xdocument, null))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError", new object[0]));
			}
			IEnumerable<MarketAssetInfo> enumerable = from marketElement in xdocument.Descendants(OfficeProxy.OfficeNamespace + "lang")
				select new MarketAssetInfo(marketElement, false);
			List<MarketAssetInfo> list = new List<MarketAssetInfo>(enumerable.Cast<MarketAssetInfo>());
			enumerable = from marketElement in xdocument.Descendants(OfficeProxy.OfficeNamespace + "market")
				select new MarketAssetInfo(marketElement, true);
			list.AddRange(enumerable.Cast<MarketAssetInfo>());
			string text = string.Empty;
			string text2 = string.Empty;
			XElement xelement = xdocument.Root.Element(OfficeProxy.OfficeNamespace + "hdr");
			if (xelement != null)
			{
				text = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "cm");
				text2 = (string)xelement.Attribute(OfficeProxy.OfficeNamespace + "pm");
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			int num = -1;
			int num2 = -1;
			foreach (MarketAssetInfo marketAssetInfo in list)
			{
				try
				{
					OfficeMarket officeMarket = OfficeMarket.Create(marketAssetInfo);
					if (officeMarket.IsBillingMarket)
					{
						if (OfficeProxy.MarketIsUserDefault(officeMarket.CountryRegion, userDefaultBillingMarket))
						{
							flag2 = (officeMarket.IsDefault = true);
							ULS.SendTraceTag(2762242U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "User's cookie was used for the Office.com billing market.");
						}
						else
						{
							if (OfficeProxy.MarketIsDefault(officeMarket.CountryRegion, text2))
							{
								num = markets.Count;
							}
							officeMarket.IsDefault = false;
						}
						flag4 = true;
					}
					else
					{
						if (OfficeProxy.MarketIsUserDefault(officeMarket.Culture, userDefaultContentMarket))
						{
							flag = (officeMarket.IsDefault = true);
							ULS.SendTraceTag(2762243U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "User's cookie was used for the Office.com content market.");
						}
						else
						{
							if (OfficeProxy.MarketIsDefault(officeMarket.Culture, text))
							{
								num2 = markets.Count;
							}
							officeMarket.IsDefault = false;
						}
						flag3 = true;
					}
					markets.Add(officeMarket);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1112131U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "An error occurred while processing market {0} from Office.com. Skipping the item. Exception: {1}", new object[]
					{
						marketAssetInfo.Title,
						ex.ToString()
					});
					if (MarketplaceUtilities.IsCriticalException(ex))
					{
						throw;
					}
				}
			}
			if (!flag2)
			{
				if (markets.Count > num && num >= 0)
				{
					flag2 = (markets[num].IsDefault = true);
				}
				else
				{
					ULS.SendTraceTag(2762244U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Office.com was not able to default user to a billing market.");
				}
			}
			if (!flag)
			{
				if (markets.Count > num2 && num2 >= 0)
				{
					flag = (markets[num2].IsDefault = true);
				}
				else
				{
					ULS.SendTraceTag(2762245U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Office.com was not able to default user to a content market. Request MUI:{0}, Response Default:{1}", new object[]
					{
						CultureInfo.CurrentUICulture.Name,
						text
					});
				}
			}
			if (!flag3 || !flag4)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError", new object[0]));
			}
			validDefault = flag && flag2;
		}

		// Token: 0x06012477 RID: 74871 RVA: 0x0070553C File Offset: 0x0070373C
		public static void GetConfigProperties(out Dictionary<string, string> configProperties, out Version serviceVersion)
		{
			configProperties = new Dictionary<string, string>();
			XDocument xdocument = null;
			HttpWebResponse httpWebResponse = OfficeProxy.MakeRequestConfig();
			if (!OfficeProxy.TryGetResponseDocument(httpWebResponse, out xdocument, null))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError", new object[0]));
			}
			IEnumerable<ConfigServiceAssetInfo> enumerable = from serviceElement in xdocument.Descendants(OfficeProxy.OfficeNamespace + "service")
				select new ConfigServiceAssetInfo(serviceElement);
			List<ConfigServiceAssetInfo> list = new List<ConfigServiceAssetInfo>(enumerable.Cast<ConfigServiceAssetInfo>());
			IEnumerable<ConfigTokenAssetInfo> enumerable2 = from tokenElement in xdocument.Descendants(OfficeProxy.OfficeNamespace + "token")
				select new ConfigTokenAssetInfo(tokenElement);
			List<ConfigTokenAssetInfo> list2 = new List<ConfigTokenAssetInfo>(enumerable2.Cast<ConfigTokenAssetInfo>());
			List<string> list3 = list2.ConvertAll<string>((ConfigTokenAssetInfo token) => token.Name + ":" + token.Value);
			ULS.SendTraceTag(4798417U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Tokens from config web service: {0}", new object[] { string.Join(", ", list3) }));
			List<string> list4 = new List<string> { "AppInstallInfoQuery15", "AppQuery15", "AppStateQuery15", "AppInfoQuery15", "CommerceQuery15", "ORedir", "ReviewQuery15" };
			foreach (ConfigServiceAssetInfo configServiceAssetInfo in list)
			{
				if (list4.Contains(configServiceAssetInfo.Name))
				{
					configProperties.Add(configServiceAssetInfo.Name, OfficeProxy.ResolveConfigTokens(configServiceAssetInfo.Url, list2, 0));
				}
			}
			XElement xelement = xdocument.Root.Element(OfficeProxy.OfficeNamespace + "versions");
			string text;
			if (!AssetInfo.TryParseVersion(xelement, "latest", out serviceVersion, out text))
			{
				serviceVersion = null;
			}
		}

		// Token: 0x06012478 RID: 74872 RVA: 0x00705764 File Offset: 0x00703964
		public static void VerifyEntitlement(string contentMarket, string rawXMLEntitlementToken, out SPAppLicense licenseResponse, out RequestStatus entitlementStatus)
		{
			entitlementStatus = RequestStatus.Malformed;
			licenseResponse = null;
			XDocument xdocument = null;
			HttpWebResponse httpWebResponse = OfficeProxy.MakeRequestVerifyEntitlement(contentMarket, rawXMLEntitlementToken);
			if (!OfficeProxy.TryGetResponseDocument(httpWebResponse, out xdocument, null))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError", new object[0]));
			}
			XElement xelement = xdocument.Root.Element(OfficeProxy.OfficeNamespace + "asset");
			if (xelement == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError", new object[0]));
			}
			LicenseValidityInfo licenseValidityInfo = LicenseValidityInfo.TryGetLicenseValidityInfo(xelement, "<License Verification for Import License> ");
			if (licenseValidityInfo != null)
			{
				entitlementStatus = (RequestStatus)licenseValidityInfo.StatusCode;
				licenseResponse = licenseValidityInfo.LicenseResponse;
			}
		}

		// Token: 0x06012479 RID: 74873 RVA: 0x00705800 File Offset: 0x00703A00
		public static HttpWebResponse MakeRequestCategories(string billingMarket, string contentMarket, string category)
		{
			return OfficeProxy.MakeRequestAppsOrCategories(billingMarket, contentMarket, QueryType.Tags, TrustLevel.None, category, false, string.Empty, string.Empty, SPAppSubtype.None);
		}

		// Token: 0x0601247A RID: 74874 RVA: 0x00705824 File Offset: 0x00703A24
		public static HttpWebResponse MakeRequestAppsOrCategories(string billingMarket, string contentMarket, QueryType queryType, TrustLevel trustLevel, string category, bool free, string sort, string query, SPAppSubtype subtype)
		{
			return OfficeProxy.MakeRequestAppsOrCategories(billingMarket, contentMarket, queryType, trustLevel, category, free, sort, query, subtype, null);
		}

		// Token: 0x0601247B RID: 74875 RVA: 0x00705848 File Offset: 0x00703A48
		public static HttpWebResponse MakeRequestAppsOrCategories(string billingMarket, string contentMarket, QueryType queryType, TrustLevel trustLevel, string category, bool free, string sort, string query, SPAppSubtype subtype, string uniqueCatalogId)
		{
			StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.AppQueryUrl);
			OfficeProxy.AppendQueryMarketParams(stringBuilder, billingMarket, contentMarket);
			StringBuilder stringBuilder2 = stringBuilder;
			string text = "type";
			int num = (int)queryType;
			OfficeProxy.AppendQueryStringParam(stringBuilder2, text, num.ToString(CultureInfo.InvariantCulture));
			OfficeProxy.AppendQueryStringParam(stringBuilder, "appt", 1.ToString(CultureInfo.InvariantCulture));
			if (trustLevel != TrustLevel.None)
			{
				StringBuilder stringBuilder3 = stringBuilder;
				string text2 = "tl";
				int num2 = (int)trustLevel;
				OfficeProxy.AppendQueryStringParam(stringBuilder3, text2, num2.ToString(CultureInfo.InvariantCulture));
			}
			OfficeProxy.AppendQueryStringParam(stringBuilder, "tags", category);
			OfficeProxy.AppendQueryStringParam(stringBuilder, "max", 240.ToString(CultureInfo.InvariantCulture));
			if (free)
			{
				OfficeProxy.AppendQueryStringParam(stringBuilder, "free", "1");
			}
			OfficeProxy.AppendQueryStringParam(stringBuilder, "ss", sort);
			OfficeProxy.AppendQueryStringParam(stringBuilder, "qs", query);
			OfficeProxy.AppendQueryStringParam(stringBuilder, "spid", uniqueCatalogId);
			OfficeProxy.AppendQueryStringClientInfo(stringBuilder);
			if (!subtype.Equals(SPAppSubtype.None))
			{
				OfficeProxy.AppendQueryStringParam(stringBuilder, "appst", SPAppSubtypeHelper.CommaDelimitedAppSubtypeDescription(subtype));
			}
			string text3 = stringBuilder.ToString();
			string text4 = "Marketplace Web Service Request - ";
			uint num3 = 0U;
			uint num4 = 0U;
			uint num5 = 0U;
			switch (queryType)
			{
			case QueryType.Tags:
				text4 += "GetCategories";
				num3 = TaggingUtilities.ReserveTag(6854545U);
				num4 = TaggingUtilities.ReserveTag(6854546U);
				num5 = TaggingUtilities.ReserveTag(6854547U);
				break;
			case QueryType.Recommended:
				text4 += "GetRecommendedApps";
				num3 = TaggingUtilities.ReserveTag(6854548U);
				num4 = TaggingUtilities.ReserveTag(6854549U);
				num5 = TaggingUtilities.ReserveTag(6854550U);
				break;
			case QueryType.Search:
				text4 += "GetApps";
				num3 = TaggingUtilities.ReserveTag(6854551U);
				num4 = TaggingUtilities.ReserveTag(6854552U);
				num5 = TaggingUtilities.ReserveTag(6854553U);
				break;
			}
			return OfficeProxy.SendWebRequest(text3, text4, num3, num4, num5, false, null, null, null, null, null);
		}

		// Token: 0x0601247C RID: 74876 RVA: 0x00705A20 File Offset: 0x00703C20
		public static HttpWebResponse MakeRequestAppDetails(string billingMarket, string contentMarket, string appId)
		{
			return OfficeProxy.MakeRequestAppDetails(billingMarket, contentMarket, appId, false);
		}

		// Token: 0x0601247D RID: 74877 RVA: 0x00705A2C File Offset: 0x00703C2C
		public static HttpWebResponse MakeRequestAppDetails(string billingMarket, string contentMarket, string appId, bool detailsPageRender)
		{
			StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.AppQueryUrl);
			OfficeProxy.AppendQueryMarketParams(stringBuilder, billingMarket, contentMarket);
			OfficeProxy.AppendQueryStringParam(stringBuilder, "type", 4.ToString(CultureInfo.InvariantCulture));
			OfficeProxy.AppendQueryStringParam(stringBuilder, "assetid", appId);
			OfficeProxy.AppendQueryStringClientInfo(stringBuilder);
			if (detailsPageRender)
			{
				OfficeProxy.AppendQueryStringParam(stringBuilder, "uirequest", "1");
			}
			string text = stringBuilder.ToString();
			return OfficeProxy.SendWebRequest(text, "Marketplace Web Service Request - GetAppDetails", TaggingUtilities.ReserveTag(6854554U), TaggingUtilities.ReserveTag(6854555U), TaggingUtilities.ReserveTag(6854556U), false, null, null, null, null, null);
		}

		// Token: 0x0601247E RID: 74878 RVA: 0x00705AC0 File Offset: 0x00703CC0
		public static HttpWebResponse MakeRequestAppDownload(string billingMarket, string contentMarket, string rawXMLEntitlementToken)
		{
			StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.AppInstallInfoQueryUrl);
			OfficeProxy.AppendQueryMarketParams(stringBuilder, billingMarket, "pmo", contentMarket, "cmu");
			OfficeProxy.AppendQueryStringParam(stringBuilder, "clienttoken", rawXMLEntitlementToken);
			OfficeProxy.AppendQueryStringParam(stringBuilder, "ret", 0.ToString(CultureInfo.InvariantCulture));
			OfficeProxy.AppendQueryStringClientInfo(stringBuilder);
			string text = stringBuilder.ToString();
			return OfficeProxy.SendWebRequest(text, "Marketplace Web Service Request - GetAppDownloadStream", TaggingUtilities.ReserveTag(6854557U), TaggingUtilities.ReserveTag(6854558U), TaggingUtilities.ReserveTag(6854559U), true, null, null, null, null, null);
		}

		// Token: 0x0601247F RID: 74879 RVA: 0x00705B4C File Offset: 0x00703D4C
		public static HttpWebResponse MakeRequestAppPrice(string billingMarket, string contentMarket, string appId, int seats, bool forSiteLicense)
		{
			StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.PriceServiceUrl);
			OfficeProxy.AppendQueryMarketParams(stringBuilder, billingMarket, contentMarket);
			OfficeProxy.AppendQueryStringParam(stringBuilder, "type", 2.ToString(CultureInfo.InvariantCulture));
			OfficeProxy.AppendQueryStringParam(stringBuilder, "assetid", appId);
			if (forSiteLicense)
			{
				OfficeProxy.AppendQueryStringParam(stringBuilder, "sl", "1");
			}
			else
			{
				OfficeProxy.AppendQueryStringParam(stringBuilder, "ps", seats.ToString(CultureInfo.InvariantCulture));
			}
			OfficeProxy.AppendQueryStringClientInfo(stringBuilder);
			string text = stringBuilder.ToString();
			return OfficeProxy.SendWebRequest(text, "Marketplace Web Service Request - GetPriceForApp", TaggingUtilities.ReserveTag(6854560U), TaggingUtilities.ReserveTag(6854561U), TaggingUtilities.ReserveTag(6854562U), false, null, null, null, null, null);
		}

		// Token: 0x06012480 RID: 74880 RVA: 0x00705BFC File Offset: 0x00703DFC
		public static HttpWebResponse MakeRevokedAppsQuery()
		{
			StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.AppInfoQueryUrl);
			OfficeProxy.AppendQueryStringParam(stringBuilder, "rt", "XML");
			OfficeProxy.AppendQueryStringClientInfo(stringBuilder);
			string text = stringBuilder.ToString();
			ULS.SendTraceTag(905306U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Query String parameters to OMEX revoked apps web service. RequestUrl = '{0}' ", new object[] { text });
			return OfficeProxy.SendWebRequest(text, "Marketplace Web Service Request - GetRevokedAppAssetIds", TaggingUtilities.ReserveTag(6854563U), TaggingUtilities.ReserveTag(6854592U), TaggingUtilities.ReserveTag(6854593U), false, null, null, null, null, null);
		}

		// Token: 0x06012481 RID: 74881 RVA: 0x00705C98 File Offset: 0x00703E98
		public static HttpWebResponse MakeAppStateQuery(List<MarketplaceAsset> assets)
		{
			if (assets == null || assets.Count == 0)
			{
				return null;
			}
			assets.Sort((MarketplaceAsset asset1, MarketplaceAsset asset2) => string.Compare(asset1.ContentMarket, asset2.ContentMarket, StringComparison.OrdinalIgnoreCase));
			StringBuilder stringBuilder = new StringBuilder();
			string text = null;
			foreach (MarketplaceAsset marketplaceAsset in assets)
			{
				bool flag;
				if (text != marketplaceAsset.ContentMarket)
				{
					if (text != null)
					{
						stringBuilder.Append(";");
					}
					stringBuilder.Append(marketplaceAsset.ContentMarket);
					stringBuilder.Append(":");
					text = marketplaceAsset.ContentMarket;
					flag = true;
				}
				else
				{
					flag = false;
				}
				if (!flag)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(marketplaceAsset.AssetId);
			}
			StringBuilder stringBuilder2 = new StringBuilder(OfficeServiceUrls.AppStateQueryUrl);
			OfficeProxy.AppendQueryStringParam(stringBuilder2, "ma", stringBuilder.ToString());
			OfficeProxy.AppendQueryStringClientInfo(stringBuilder2);
			string text2 = stringBuilder2.ToString();
			ULS.SendTraceTag(1893328U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Query String parameters to OMEX app state web service. RequestUrl = '{0}' ", new object[] { text2 });
			return OfficeProxy.SendWebRequest(text2, "Marketplace Web Service Request - GetAppStates", TaggingUtilities.ReserveTag(6854594U), TaggingUtilities.ReserveTag(6854595U), TaggingUtilities.ReserveTag(6854596U), false, null, null, null, null, null);
		}

		// Token: 0x06012482 RID: 74882 RVA: 0x00705E88 File Offset: 0x00704088
		internal static HttpWebResponse MakeBatchEntitlementRenewalQuery(SPAppLicenseCollection entitlements, string jobRunIdLogPrefix)
		{
			if (entitlements.Count > 100)
			{
				entitlements = new SPAppLicenseCollection(new List<SPAppLicense>(entitlements.Take<SPAppLicense>(100)));
			}
			StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.AppInstallInfoQueryUrl);
			OfficeProxy.AppendQueryStringParam(stringBuilder, "ret", 1.ToString(CultureInfo.InvariantCulture));
			OfficeProxy.AppendQueryStringClientInfo(stringBuilder);
			string text = stringBuilder.ToString();
			uint num = 1414161U;
			ULSCatBase msoulscat_WSS_AppMarketplace = ULSCat.msoulscat_WSS_AppMarketplace;
			ULSTraceLevel ulstraceLevel = ULSTraceLevel.Medium;
			IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
			string text2 = jobRunIdLogPrefix + "Sending a batch of {0} licenses to OMEX renew licenses web service at '{1}', out of which {2} are Free, {3} are Paid and {4} are Trial.";
			object[] array = new object[5];
			array[0] = entitlements.Count;
			array[1] = text;
			array[2] = entitlements.Where<SPAppLicense>((SPAppLicense lic) => lic.OmexLicenseType == OfficeMarketplaceLicenseType.Free).Count<SPAppLicense>();
			array[3] = entitlements.Where<SPAppLicense>((SPAppLicense lic) => lic.OmexLicenseType == OfficeMarketplaceLicenseType.Paid).Count<SPAppLicense>();
			array[4] = entitlements.Where<SPAppLicense>((SPAppLicense lic) => lic.OmexLicenseType == OfficeMarketplaceLicenseType.Trial).Count<SPAppLicense>();
			ULS.SendTraceTag(num, msoulscat_WSS_AppMarketplace, ulstraceLevel, string.Format(invariantCulture, text2, array));
			XName xname = OfficeProxy.OfficeNamespace + "etokens";
			object[] array2 = new object[2];
			array2[0] = new XAttribute(XNamespace.Xmlns + "o", OfficeProxy.OfficeNamespace.ToString());
			array2[1] = entitlements.Select<SPAppLicense, XElement>((SPAppLicense license) => new XElement(OfficeProxy.OfficeNamespace + "etoken", new object[]
			{
				new XAttribute(OfficeProxy.OfficeNamespace + "cm", license.ContentMarket),
				new XAttribute(OfficeProxy.OfficeNamespace + "token", license.RawXMLLicenseToken)
			}));
			XElement xelement = new XElement(xname, array2);
			ULS.SendTraceTag(1622745U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, jobRunIdLogPrefix + "The body of the POST request to be sent to the Office Marketplace renewal web service: " + xelement.ToString(SaveOptions.DisableFormatting));
			return OfficeProxy.SendWebRequest(text, "Marketplace Web Service Request - RenewEntitlements", TaggingUtilities.ReserveTag(6854597U), TaggingUtilities.ReserveTag(6854598U), TaggingUtilities.ReserveTag(6854599U), false, null, xelement.ToString(), "text/xml; charset=\"utf-8\"", Encoding.UTF8, jobRunIdLogPrefix);
		}

		// Token: 0x06012483 RID: 74883 RVA: 0x00706084 File Offset: 0x00704284
		public static HttpWebResponse MakeRequestAppReviews(string contentMarket, string appId, string sort, string filter)
		{
			StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.ReviewsServiceUrl);
			OfficeProxy.AppendQueryStringParam(stringBuilder, "cmo", contentMarket);
			OfficeProxy.AppendQueryStringParam(stringBuilder, "assetid", appId);
			OfficeProxy.AppendQueryStringParam(stringBuilder, "ss", sort);
			OfficeProxy.AppendQueryStringParam(stringBuilder, "rf", filter);
			OfficeProxy.AppendQueryStringClientInfo(stringBuilder);
			string text = stringBuilder.ToString();
			return OfficeProxy.SendWebRequest(text, "Marketplace Web Service Request - GetReviewsForApp", TaggingUtilities.ReserveTag(6854600U), TaggingUtilities.ReserveTag(6854601U), TaggingUtilities.ReserveTag(6854602U), false, null, null, null, null, null);
		}

		// Token: 0x06012484 RID: 74884 RVA: 0x00706108 File Offset: 0x00704308
		public static HttpWebResponse MakeRequestMarkets(string userIp)
		{
			StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.PriceServiceUrl);
			OfficeProxy.AppendQueryStringParam(stringBuilder, "lc", CultureInfo.CurrentUICulture.Name);
			OfficeProxy.AppendQueryStringParam(stringBuilder, "type", 3.ToString(CultureInfo.InvariantCulture));
			OfficeProxy.AppendQueryStringClientInfo(stringBuilder);
			string text = stringBuilder.ToString();
			return OfficeProxy.SendWebRequest(text, "Marketplace Web Service Request - GetMarkets", TaggingUtilities.ReserveTag(6854603U), TaggingUtilities.ReserveTag(6854604U), TaggingUtilities.ReserveTag(6854605U), false, userIp, null, null, null, null);
		}

		// Token: 0x06012485 RID: 74885 RVA: 0x0070618C File Offset: 0x0070438C
		public static HttpWebResponse MakeRequestConfig()
		{
			StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.ConfigUrl);
			OfficeProxy.AppendQueryStringParam(stringBuilder, "client", OfficeProxy.ClientId);
			OfficeProxy.AppendQueryStringParam(stringBuilder, "cv", OfficeProxySettings.ProxyVersion.ToString());
			OfficeProxySettings officeProxySettings = OfficeProxySettings.GetOfficeProxySettings();
			if (officeProxySettings != null && !string.IsNullOrWhiteSpace(officeProxySettings.FederationProvider))
			{
				OfficeProxy.AppendQueryStringParam(stringBuilder, "fp", officeProxySettings.FederationProvider);
			}
			string text = stringBuilder.ToString();
			return OfficeProxy.SendWebRequest(text, "Marketplace Web Service Request - GetCofig", TaggingUtilities.ReserveTag(6854606U), TaggingUtilities.ReserveTag(6854607U), TaggingUtilities.ReserveTag(6854608U), false, null, null, null, null, null);
		}

		// Token: 0x06012486 RID: 74886 RVA: 0x0070622C File Offset: 0x0070442C
		public static HttpWebResponse MakeRequestVerifyEntitlement(string contentMarket, string rawXMLEntitlementToken)
		{
			StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.AppInstallInfoQueryUrl);
			OfficeProxy.AppendQueryMarketParams(stringBuilder, string.Empty, "pmo", contentMarket, "cmu");
			OfficeProxy.AppendQueryStringParam(stringBuilder, "clienttoken", rawXMLEntitlementToken);
			OfficeProxy.AppendQueryStringParam(stringBuilder, "ret", 3.ToString(CultureInfo.InvariantCulture));
			OfficeProxy.AppendQueryStringClientInfo(stringBuilder);
			string text = stringBuilder.ToString();
			return OfficeProxy.SendWebRequest(text, "Marketplace Web Service Request - VerifyEntitlement", TaggingUtilities.ReserveTag(6854609U), TaggingUtilities.ReserveTag(6854610U), TaggingUtilities.ReserveTag(6854611U), false, null, null, null, null, null);
		}

		// Token: 0x06012487 RID: 74887 RVA: 0x007062BC File Offset: 0x007044BC
		private static string ResolveConfigTokens(string value, List<ConfigTokenAssetInfo> tokens, int level = 0)
		{
			ULS.SendTraceTag(4798418U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Resolving tokens for config web service property '{0}'. Recursive level: {1}", new object[] { value, level }));
			if (tokens == null)
			{
				return value;
			}
			if (level >= 5)
			{
				return value;
			}
			int num2;
			for (int num = value.IndexOf("[", StringComparison.OrdinalIgnoreCase); num != -1; num = value.IndexOf("[", num2, StringComparison.OrdinalIgnoreCase))
			{
				num2 = value.IndexOf("]", num, StringComparison.OrdinalIgnoreCase);
				if (num2 == -1)
				{
					break;
				}
				string text = value.Substring(num + 1, num2 - num - 1);
				if (text.Length > 0)
				{
					foreach (ConfigTokenAssetInfo configTokenAssetInfo in tokens)
					{
						if (text.Equals(configTokenAssetInfo.Name, StringComparison.OrdinalIgnoreCase))
						{
							string text2 = OfficeProxy.ResolveConfigTokens(configTokenAssetInfo.Value, tokens, level + 1);
							value = value.Replace("[" + text + "]", text2);
							num2 = num + text2.Length;
						}
					}
				}
			}
			ULS.SendTraceTag(4798421U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Final value with resolved tokens for config web service property '{0}'.", new object[] { value }));
			return value;
		}

		// Token: 0x06012488 RID: 74888 RVA: 0x00706410 File Offset: 0x00704610
		private static bool TryGetResponseDocument(HttpWebResponse response, out XDocument responseDoc, string jobRunIdLogPrefix = null)
		{
			HttpStatusCode httpStatusCode;
			return OfficeProxy.TryGetResponseDocument(response, out responseDoc, out httpStatusCode, jobRunIdLogPrefix);
		}

		// Token: 0x06012489 RID: 74889 RVA: 0x00706428 File Offset: 0x00704628
		private static bool TryGetResponseDocument(HttpWebResponse response, out XDocument responseDoc, out HttpStatusCode statusCode, string jobRunIdLogPrefix = null)
		{
			responseDoc = null;
			statusCode = HttpStatusCode.InternalServerError;
			if (response == null || (statusCode = response.StatusCode) != HttpStatusCode.OK)
			{
				ULS.SendTraceTag(1585625U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, jobRunIdLogPrefix + "Response from office.com was null or its HTTP status code was not 'OK'. Actual status code: '{0}'", new object[] { statusCode });
				return false;
			}
			string text;
			using (StreamReader streamReader = new StreamReader(response.GetResponseStream()))
			{
				text = streamReader.ReadToEnd();
			}
			try
			{
				TextReader textReader = new StringReader(text);
				responseDoc = XDocument.Load(textReader);
				return true;
			}
			catch (ArgumentException)
			{
			}
			catch (XmlException)
			{
			}
			string text2 = jobRunIdLogPrefix + "Response from office.com at the following URL:{0} returned an invalid XML.";
			ULS.SendTraceTag(1112132U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, text2, new object[] { response.ResponseUri.ToString() });
			return false;
		}

		// Token: 0x0601248A RID: 74890 RVA: 0x00706528 File Offset: 0x00704728
		private static bool MarketIsUserDefault(string market, string userDefaultMarket)
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(userDefaultMarket))
			{
				flag = string.Equals(market, userDefaultMarket, StringComparison.OrdinalIgnoreCase);
			}
			return flag;
		}

		// Token: 0x0601248B RID: 74891 RVA: 0x00706549 File Offset: 0x00704749
		private static bool MarketIsDefault(string market, string defaultMarket)
		{
			return string.Equals(market, defaultMarket, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0601248C RID: 74892 RVA: 0x00706553 File Offset: 0x00704753
		private static void AppendQueryMarketParams(StringBuilder builder, string billingMarket, string contentMarket)
		{
			OfficeProxy.AppendQueryMarketParams(builder, billingMarket, "pmo", contentMarket, "cmo");
		}

		// Token: 0x0601248D RID: 74893 RVA: 0x00706567 File Offset: 0x00704767
		private static void AppendQueryMarketParams(StringBuilder builder, string billingMarket, string billingMarketKey, string contentMarket, string contentMarketKey)
		{
			if (string.IsNullOrEmpty(contentMarket))
			{
				OfficeProxy.AppendQueryStringParam(builder, contentMarketKey, CultureInfo.CurrentUICulture.Name);
			}
			else
			{
				OfficeProxy.AppendQueryStringParam(builder, contentMarketKey, contentMarket);
			}
			OfficeProxy.AppendQueryStringParam(builder, billingMarketKey, billingMarket);
		}

		// Token: 0x0601248E RID: 74894 RVA: 0x00706598 File Offset: 0x00704798
		private static void AppendQueryStringClientInfo(StringBuilder builder)
		{
			OfficeProxy.AppendQueryStringParam(builder, "build", SPVersion.FullBuildVersion);
			OfficeProxy.AppendQueryStringParam(builder, "av", "OSU150");
			OfficeProxy.AppendQueryStringParam(builder, "origin", "EC101785291");
			OfficeProxy.AppendQueryStringParam(builder, "client", OfficeProxy.ClientId);
			OfficeProxy.AppendQueryStringParam(builder, "cv", OfficeProxy.ContractVersion.ToString());
			SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
			if (spmonitoredScope != null)
			{
				OfficeProxy.AppendQueryStringParam(builder, "corr", spmonitoredScope.Id.ToString("B", CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x0601248F RID: 74895 RVA: 0x00706628 File Offset: 0x00704828
		private static void AppendQueryStringParam(StringBuilder builder, string name, string value)
		{
			if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(value))
			{
				return;
			}
			if (builder.ToString().Contains("?"))
			{
				builder.Append('&');
			}
			else
			{
				builder.Append('?');
			}
			string text = SPHttpUtility.UrlKeyValueEncode(name, value);
			builder.Append(text);
		}

		// Token: 0x06012490 RID: 74896 RVA: 0x0070667C File Offset: 0x0070487C
		private static HttpWebResponse SendWebRequest(string url, string reliabilityName, uint startTag, uint successTag, uint unexpectedFailureTag, bool autoRedirect = false, string userIP = null, string postBody = null, string contentType = null, Encoding encoding = null, string jobRunIdLogPrefix = null)
		{
			HttpWebResponse httpWebResponse2;
			using (new SPSimpleUsageMonitoredScope("Apps.OfficeProxy.SendWebRequest"))
			{
				SPMarketplaceSettings.CheckMarketplaceConnection();
				ULS.SendTraceTag(1888711U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Sending Request to Office.com with the following URL:{0}", new object[] { url }));
				if (!string.IsNullOrEmpty(userIP))
				{
					url += (url.Contains("?") ? "&" : "?");
					url += string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[] { "clientip", userIP });
				}
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor(reliabilityName, startTag, successTag, unexpectedFailureTag, SPLogType.Engagement, null))
				{
					using (SPReliabilityMonitor spreliabilityMonitor2 = new SPReliabilityMonitor("Marketplace Web Service Request", TaggingUtilities.ReserveTag(6341266U), TaggingUtilities.ReserveTag(6341267U), TaggingUtilities.ReserveTag(6341268U), SPLogType.Engagement, null))
					{
						try
						{
							HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
							httpWebRequest.Credentials = CredentialCache.DefaultCredentials;
							if (postBody == null)
							{
								httpWebRequest.Method = "GET";
							}
							else
							{
								httpWebRequest.Method = "POST";
								httpWebRequest.ContentType = contentType;
								byte[] bytes;
								try
								{
									bytes = encoding.GetBytes(postBody);
								}
								catch (EncoderFallbackException ex)
								{
									spreliabilityMonitor.UnexpectedFailure(ex, null);
									spreliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(6341269U), ex, null);
									return null;
								}
								httpWebRequest.ContentLength = (long)bytes.Length;
								Stream requestStream = httpWebRequest.GetRequestStream();
								requestStream.Write(bytes, 0, (int)httpWebRequest.ContentLength);
								requestStream.Close();
							}
							httpWebRequest.AllowAutoRedirect = autoRedirect;
							httpWebRequest.Timeout = 90000;
							HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
							if (httpWebResponse != null)
							{
								ULS.SendTraceTag(2762246U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Received response from Office.com X-Machine:{0}", new object[] { httpWebResponse.Headers["X-Machine"] }));
							}
							spreliabilityMonitor.Success(null);
							spreliabilityMonitor2.Success(null);
							httpWebResponse2 = httpWebResponse;
						}
						catch (WebException ex2)
						{
							spreliabilityMonitor.UnexpectedFailure(ex2, null);
							spreliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(6341270U), ex2, null);
							string text = jobRunIdLogPrefix + "Request to office.com with the following URL:{0} caused an exception. {1}";
							ULS.SendTraceTag(1112133U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text, new object[]
							{
								url,
								ex2.ToString()
							}));
							httpWebResponse2 = null;
						}
						catch (UriFormatException ex3)
						{
							spreliabilityMonitor.UnexpectedFailure(ex3, null);
							spreliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(6341271U), ex3, null);
							string text2 = jobRunIdLogPrefix + "Request to office.com with the following URL:{0} caused a URL exception. Maybe marketplace settings are not setup. Exception details: {1}";
							ULS.SendTraceTag(2213726U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, text2, new object[]
							{
								url,
								ex3.ToString()
							}));
							httpWebResponse2 = null;
						}
					}
				}
			}
			return httpWebResponse2;
		}

		// Token: 0x0400BDDF RID: 48607
		internal const string OfficePrefix = "o";

		// Token: 0x0400BDE0 RID: 48608
		internal const int OfficeMaxPageSize = 240;

		// Token: 0x0400BDE1 RID: 48609
		internal const int OfficeMaxPromotedSize = 3;

		// Token: 0x0400BDE2 RID: 48610
		internal const string SharePoint15ApplicationVersionCode = "OSU150";

		// Token: 0x0400BDE3 RID: 48611
		internal const string SharePoint15ApplicationOrigin = "EC101785291";

		// Token: 0x0400BDE4 RID: 48612
		internal static XNamespace OfficeNamespace = XNamespace.Get("urn:schemas-microsoft-com:office:office");

		// Token: 0x0400BDE5 RID: 48613
		internal static string OfficeSPRootCategory = string.Empty;
	}
}
