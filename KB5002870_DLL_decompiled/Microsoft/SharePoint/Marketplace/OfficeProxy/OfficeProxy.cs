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

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class OfficeProxy
{
	internal const string OfficePrefix = "o";

	internal const int OfficeMaxPageSize = 240;

	internal const int OfficeMaxPromotedSize = 3;

	internal const string SharePoint15ApplicationVersionCode = "OSU150";

	internal const string SharePoint15ApplicationOrigin = "EC101785291";

	internal static XNamespace OfficeNamespace = XNamespace.Get("urn:schemas-microsoft-com:office:office");

	internal static string OfficeSPRootCategory = string.Empty;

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

	internal static Version ContractVersion
	{
		get
		{
			Version serviceVersion = OfficeServiceUrls.ServiceVersion;
			Version proxyVersion = OfficeProxySettings.ProxyVersion;
			if (null != serviceVersion)
			{
				if (serviceVersion.CompareTo(proxyVersion) >= 0)
				{
					return proxyVersion;
				}
				return serviceVersion;
			}
			return proxyVersion;
		}
	}

	private OfficeProxy()
	{
	}

	public static void GetCategories(string billingMarket, string contentMarket, out List<OfficeCategory> categories)
	{
		categories = new List<OfficeCategory>();
		XDocument responseDoc = null;
		HttpWebResponse response = MakeRequestCategories(billingMarket, contentMarket, OfficeSPRootCategory);
		if (!TryGetResponseDocument(response, out responseDoc))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError"));
		}
		IEnumerable<CategoryAssetInfo> source = from categoryElement in responseDoc.Descendants(OfficeNamespace + "tag")
			select new CategoryAssetInfo(categoryElement);
		List<CategoryAssetInfo> list = new List<CategoryAssetInfo>(source.Cast<CategoryAssetInfo>());
		foreach (CategoryAssetInfo item2 in list)
		{
			try
			{
				OfficeCategory item = OfficeCategory.Create(item2);
				categories.Add(item);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1112099u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An error occurred while processing category {0} from Office.com. Skipping the item. Exception: {1}", item2.Title, ex.ToString());
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
			}
		}
	}

	public static void GetApps(string billingMarket, string contentMarket, string categoryID, bool free, string sort, string query, bool promoted, SPAppSubtype subtype, out List<SPAppMetadata> apps, out int totalApps)
	{
		GetApps(billingMarket, contentMarket, categoryID, free, sort, query, promoted, subtype, null, out apps, out totalApps);
	}

	public static void GetApps(string billingMarket, string contentMarket, string categoryID, bool free, string sort, string query, bool promoted, SPAppSubtype subtype, string uniqueCatalogId, out List<SPAppMetadata> apps, out int totalApps)
	{
		apps = new List<SPAppMetadata>();
		totalApps = 0;
		QueryType queryType = QueryType.Search;
		if (promoted)
		{
			queryType = QueryType.Recommended;
		}
		XDocument responseDoc = null;
		HttpWebResponse response = MakeRequestAppsOrCategories(billingMarket, contentMarket, queryType, TrustLevel.CommunityTrusted, categoryID, free, sort, query, subtype, uniqueCatalogId);
		if (!TryGetResponseDocument(response, out responseDoc))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError"));
		}
		XElement xElement = responseDoc.Root.Element(OfficeNamespace + "hdr");
		if (xElement != null)
		{
			string s = (string)xElement.Attribute(OfficeNamespace + "tot");
			int result = 0;
			totalApps = (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out result) ? result : 0);
		}
		IEnumerable<TemplateAssetInfo> source = (from categoryElement in responseDoc.Descendants(OfficeNamespace + "wa")
			select new TemplateAssetInfo(categoryElement)).Take(240);
		List<TemplateAssetInfo> list = new List<TemplateAssetInfo>(source.Cast<TemplateAssetInfo>());
		foreach (TemplateAssetInfo item2 in list)
		{
			try
			{
				SPAppMetadata item = SPAppMetadata.Create(item2);
				apps.Add(item);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1112128u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An error occurred while processing app {0} from Office.com. Skipping the item. Exception: {1}", item2.Title, ex.ToString());
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
			}
		}
	}

	public static void GetAppDetails(string billingMarket, string contentMarket, string appId, out SPAppMetadataDetail appDetails)
	{
		GetAppDetails(SPContext.Current.Web, billingMarket, contentMarket, appId, out appDetails);
	}

	public static void GetAppDetails(SPWeb web, string billingMarket, string contentMarket, string appId, out SPAppMetadataDetail appDetails)
	{
		GetAppDetails(web, billingMarket, contentMarket, appId, detailsPageRender: false, out appDetails);
	}

	public static void GetAppDetails(SPWeb web, string billingMarket, string contentMarket, string appId, bool detailsPageRender, out SPAppMetadataDetail appDetails)
	{
		appDetails = new SPAppMetadataDetail(new Dictionary<string, object>());
		XDocument responseDoc = null;
		HttpStatusCode statusCode = HttpStatusCode.InternalServerError;
		HttpWebResponse response = MakeRequestAppDetails(billingMarket, contentMarket, appId, detailsPageRender);
		if (!TryGetResponseDocument(response, out responseDoc, out statusCode))
		{
			if (statusCode == HttpStatusCode.NoContent)
			{
				ULS.SendTraceTag(2762241u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, "App with asset id:'{0}' was not found in Office.com content market:'{1}'", appId, contentMarket);
			}
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, (statusCode == HttpStatusCode.NoContent) ? "OfficeProxyAppRequestNoContentError" : "OfficeProxyConnectionError"));
		}
		XElement xElement = responseDoc.Root.Element(OfficeNamespace + "wadetail");
		if (xElement == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError"));
		}
		TemplateAssetInfo templateAssetInfo = new TemplateAssetInfo(xElement);
		try
		{
			appDetails = SPAppMetadataDetail.Create(web, templateAssetInfo);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1112129u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An error occurred while processing item {0} from Office.com. Skipping the item. Exception: {1}", templateAssetInfo.Title, ex.ToString());
			if (MarketplaceUtilities.IsCriticalException(ex))
			{
				throw;
			}
		}
	}

	public static void GetAppDownloadStream(string billingMarket, string contentMarket, string rawXMLEntitlementToken, out Stream appDownloadStream, out long appStreamLength, out string responseUrl)
	{
		HttpWebResponse httpWebResponse = MakeRequestAppDownload(billingMarket, contentMarket, rawXMLEntitlementToken);
		if (httpWebResponse == null || httpWebResponse.StatusCode != HttpStatusCode.OK)
		{
			appDownloadStream = null;
			appStreamLength = 0L;
			responseUrl = string.Empty;
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError"));
		}
		appDownloadStream = httpWebResponse.GetResponseStream();
		appStreamLength = httpWebResponse.ContentLength;
		responseUrl = httpWebResponse.ResponseUri.AbsolutePath;
	}

	public static void GetPriceForApp(string billingMarket, string contentMarket, string appId, int seats, bool forSiteLicense, out string formattedPrice, out string originalPrice, out string percentOff, out bool isSiteLicensePrice)
	{
		formattedPrice = string.Empty;
		XDocument responseDoc = null;
		HttpWebResponse response = MakeRequestAppPrice(billingMarket, contentMarket, appId, seats, forSiteLicense);
		if (!TryGetResponseDocument(response, out responseDoc))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError"));
		}
		XElement xElement = responseDoc.Root.Element(OfficeNamespace + "price");
		if (xElement == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError"));
		}
		formattedPrice = (string)xElement.Attribute(OfficeNamespace + "fcur");
		originalPrice = (string)xElement.Attribute(OfficeNamespace + "forig");
		percentOff = (string)xElement.Attribute(OfficeNamespace + "foff");
		string s = (string)xElement.Attribute(OfficeNamespace + "sl");
		int num = (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out num) ? num : 0);
		isSiteLicensePrice = num == 1;
	}

	public static void GetRevokedAssetsAndPrincipal(out IEnumerable<AppStateAssetInfo> revokedAssets, out IEnumerable<Guid> revokedClientIds)
	{
		using (new SPSimpleUsageMonitoredScope("Apps.OfficeProxy.GetRevokedAssetsAndPrincipal"))
		{
			XDocument responseDoc = null;
			revokedAssets = null;
			revokedClientIds = null;
			ULS.SendTraceTag(3253386u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Querying office marketplace to get revoked assets and client ids.");
			HttpWebResponse httpWebResponse = MakeRevokedAppsQuery();
			if (TryGetResponseDocument(httpWebResponse, out responseDoc))
			{
				revokedAssets = from assetElement in responseDoc.Descendants(OfficeNamespace + "asset")
					select AppStateAssetInfo.CreateWithState(assetElement, AppState.Killed) into assetObject
					where assetObject != null
					select assetObject;
				List<Guid> list = new List<Guid>();
				foreach (string item in from clientIdAttribute in responseDoc.Descendants(OfficeNamespace + "clientid").Attributes(OfficeNamespace + "clid")
					select clientIdAttribute.Value)
				{
					if (Guid.TryParse(item, out var result))
					{
						list.Add(result);
						continue;
					}
					ULS.SendTraceTag(3253387u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Invalid client id received from OMEX: {0}", item);
				}
				revokedClientIds = list;
			}
			else
			{
				ULS.SendTraceTag(3253388u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Failed to connect to office online web service. Response = '{0} ", httpWebResponse);
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium) && revokedAssets != null && revokedClientIds != null)
			{
				string text = string.Join(" ,", revokedAssets.Select((AppStateAssetInfo assetInfo) => assetInfo.Id));
				string text2 = string.Join(" ,", revokedClientIds.Select((Guid clientId) => clientId.ToString()));
				ULS.SendTraceTag(3253389u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Office marketplace responded with the following revoked assets: {0} and the following client Ids: {1}", text, text2);
			}
		}
	}

	public static List<AppStateAssetInfo> GetRevokedAppAssetIds()
	{
		using (new SPSimpleUsageMonitoredScope("Apps.OfficeProxy.GetRevokedAppAssetIds"))
		{
			List<AppStateAssetInfo> list = null;
			XDocument responseDoc = null;
			ULS.SendTraceTag(2127568u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Querying office marketplace to get revoked assets.");
			HttpWebResponse httpWebResponse = MakeRevokedAppsQuery();
			if (TryGetResponseDocument(httpWebResponse, out responseDoc))
			{
				IEnumerable<AppStateAssetInfo> source = from assetElement in responseDoc.Descendants(OfficeNamespace + "asset")
					let assetObject = AppStateAssetInfo.CreateWithState(assetElement, AppState.Killed)
					where assetObject != null
					select assetObject;
				list = new List<AppStateAssetInfo>(source.Cast<AppStateAssetInfo>());
			}
			else
			{
				ULS.SendTraceTag(1893326u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Failed to connect to office online web service. Response = '{0} ", httpWebResponse);
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium) && list != null)
			{
				IEnumerable<string> values = list.Select((AppStateAssetInfo asset) => asset.Id);
				string text = string.Join(" ,", values);
				ULS.SendTraceTag(2127569u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Office marketplace responded with the following revoked assets: {0} ", text);
			}
			return list;
		}
	}

	public static void GetAppState(List<MarketplaceAsset> assetsToGet, out List<AppStateAssetInfo> assets)
	{
		using (new SPSimpleUsageMonitoredScope("Apps.OfficeProxy.GetAppState"))
		{
			assets = null;
			XDocument responseDoc = null;
			HttpWebResponse httpWebResponse = MakeAppStateQuery(assetsToGet);
			if (!TryGetResponseDocument(httpWebResponse, out responseDoc))
			{
				ULS.SendTraceTag(905304u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Failed to connect to office online web service. Response = '{0} ", httpWebResponse);
				return;
			}
			IEnumerable<AppStateAssetInfo> source = from assetElement in responseDoc.Descendants(OfficeNamespace + "asset")
				let assetObject = AppStateAssetInfo.Create(assetElement)
				where assetObject != null
				select assetObject;
			assets = new List<AppStateAssetInfo>(source.Cast<AppStateAssetInfo>());
			if (assets == null || assets.Count <= 0)
			{
				ULS.SendTraceTag(905305u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "No assets received from OMEX app state query.");
			}
		}
	}

	internal static void RenewEntitlements(SPAppLicenseCollection entitlements, out List<SPAppLicense> renewedEntitlements, out List<SPAppLicenseKey> entitlementsToBeDeleted, out List<SPAppLicenseKey> entitlementsToBePreserved, out List<SPAppLicenseKey> entitlementsToBeRetried, string jobRunIdLogPrefix, ref int renewalServiceSubsequentFailureCount, ref bool renewalServiceHasSucceededOnce)
	{
		List<SPAppLicense> remainingEntitlements = new List<SPAppLicense>();
		remainingEntitlements.AddRange(entitlements);
		renewedEntitlements = new List<SPAppLicense>();
		entitlementsToBeDeleted = new List<SPAppLicenseKey>();
		entitlementsToBePreserved = new List<SPAppLicenseKey>();
		entitlementsToBeRetried = new List<SPAppLicenseKey>();
		int num = 0;
		while (remainingEntitlements.Count > 0)
		{
			XDocument responseDoc = null;
			SPAppLicenseCollection sPAppLicenseCollection = new SPAppLicenseCollection(new List<SPAppLicense>(remainingEntitlements.Take(100)));
			int num2 = sPAppLicenseCollection.Count();
			ULS.SendTraceTag(1622742u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "Batch number {0}, including {1} licenses, is being sent to the Office Marketplace renewal web service to be renewed.", new object[2]
			{
				++num,
				num2
			}));
			HttpWebResponse httpWebResponse = MakeBatchEntitlementRenewalQuery(sPAppLicenseCollection, jobRunIdLogPrefix);
			if (httpWebResponse == null)
			{
				HandleRenewalWebServiceResponseFailure(entitlementsToBeRetried, jobRunIdLogPrefix, ref renewalServiceSubsequentFailureCount, ref remainingEntitlements, num, sPAppLicenseCollection, num2, "SendWebRequestUnsuccessful");
				continue;
			}
			if (httpWebResponse.StatusCode == HttpStatusCode.BadRequest)
			{
				ULS.SendTraceTag(1868436u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, jobRunIdLogPrefix + "The response of the Office batch license renewal web service has BadRequest status code");
				HandleRenewalWebServiceResponseFailure(entitlementsToBeRetried, jobRunIdLogPrefix, ref renewalServiceSubsequentFailureCount, ref remainingEntitlements, num, sPAppLicenseCollection, num2, "BatchLicenseRenewalServiceReceivedBadRequest");
				continue;
			}
			if (!TryGetResponseDocument(httpWebResponse, out responseDoc, jobRunIdLogPrefix))
			{
				ULS.SendTraceTag(1414156u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "Office batch license renewal web service returned an error or an unparsable response. Response = '{0}' ", new object[1] { httpWebResponse }));
				HandleRenewalWebServiceResponseFailure(entitlementsToBeRetried, jobRunIdLogPrefix, ref renewalServiceSubsequentFailureCount, ref remainingEntitlements, num, sPAppLicenseCollection, num2, "BatchLicenseRenewalServiceResponseUnavailable");
				continue;
			}
			ULS.SendTraceTag(1622743u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "The whole POST response returned from Office Marketplace renewal web service for batch number {0}: {1}.", new object[2]
			{
				num,
				responseDoc.ToString(SaveOptions.DisableFormatting)
			}));
			IEnumerable<XElement> enumerable = responseDoc.Descendants(OfficeNamespace + "asset");
			if (enumerable == null)
			{
				ULS.SendTraceTag(1414157u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, jobRunIdLogPrefix + "Office marketplace renewal web service returned an invalid response:\n{0}", responseDoc.ToString(SaveOptions.DisableFormatting));
				HandleRenewalWebServiceResponseFailure(entitlementsToBeRetried, jobRunIdLogPrefix, ref renewalServiceSubsequentFailureCount, ref remainingEntitlements, num, sPAppLicenseCollection, num2, "BatchLicenseRenewalServiceResponseMalformed");
				continue;
			}
			if (enumerable.Count() != num2)
			{
				ULS.SendTraceTag(1414158u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "Number of responses returned by Office batch license renewal web service, which is {0}, is not equal to the number of tokens sent for renewal, which was. {1}", new object[2]
				{
					enumerable.Elements().Count(),
					num2
				}));
			}
			renewalServiceSubsequentFailureCount = 0;
			renewalServiceHasSucceededOnce = true;
			SPAppLicense sPAppLicense = null;
			Dictionary<SPAppLicenseKey, SPAppLicense> dictionary = sPAppLicenseCollection.ToDictionary((SPAppLicense lic) => lic.UniqueKey);
			foreach (XElement item in enumerable)
			{
				string text = "None";
				LicenseValidityInfo licenseValidityInfo;
				if ((licenseValidityInfo = LicenseValidityInfo.TryGetLicenseValidityInfo(item, jobRunIdLogPrefix)) == null)
				{
					continue;
				}
				sPAppLicense = licenseValidityInfo.LicenseResponse;
				int statusCode = licenseValidityInfo.StatusCode;
				if (statusCode == 1)
				{
					text = "Renew";
					if (dictionary.TryGetValue(sPAppLicense.UniqueKey, out var value))
					{
						renewedEntitlements.Add(value.UpdateTokenOrientedProperties(sPAppLicense, skipBillingMarketIfNullOrEmpty: true));
					}
					else
					{
						ULS.SendTraceTag(1414159u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "The license with product ID {0}, deployment ID {1} and purchaser ID {2} is not requested for renewal, but nevertheless returned by the Office batch license renewal web service", new object[3] { sPAppLicense.ProductId, sPAppLicense.DeploymentId, sPAppLicense.PurchaserIdentity }));
					}
				}
				else if (LicenseRenewalServiceProtocolConstants.StatusCodesForDeleteAction.Contains(statusCode))
				{
					text = "Delete";
					entitlementsToBeDeleted.Add(sPAppLicense.UniqueKey);
				}
				else if (LicenseRenewalServiceProtocolConstants.StatusCodesForPreserveAction.Contains(statusCode))
				{
					text = "Preserve";
					entitlementsToBePreserved.Add(sPAppLicense.UniqueKey);
				}
				else if (LicenseRenewalServiceProtocolConstants.StatusCodesForRetryAction.Contains(statusCode))
				{
					text = "Retry";
					entitlementsToBeRetried.Add(sPAppLicense.UniqueKey);
				}
				string output = string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "License Status Code {0} - {1}, action: {2}. Asset ID: {3}, Product ID: {4}, Deployment ID: {5}, Purchaser ID: {6}, License Type: {7}, Subscription Status: {8}.", statusCode, Enum.GetName(typeof(RequestStatus), statusCode), text, sPAppLicense.AssetId, sPAppLicense.ProductId, sPAppLicense.DeploymentId, sPAppLicense.PurchaserIdentity, sPAppLicense.OmexLicenseType, sPAppLicense.SubscriptionStatus);
				switch ((RequestStatus)statusCode)
				{
				case RequestStatus.AssetUnknown:
					ULS.SendTraceTag(6296032u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, output);
					break;
				case RequestStatus.BadRequest:
					ULS.SendTraceTag(6296033u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, output);
					break;
				case RequestStatus.DownloadsExceeded:
					ULS.SendTraceTag(6296034u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, output);
					break;
				case RequestStatus.EntitlementDeactivated:
					ULS.SendTraceTag(6296035u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, output);
					break;
				case RequestStatus.ExpiredToken:
					ULS.SendTraceTag(6296064u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, output);
					break;
				case RequestStatus.LimitedTrial:
					ULS.SendTraceTag(6296065u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, output);
					break;
				case RequestStatus.Malformed:
					ULS.SendTraceTag(6296066u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, output);
					break;
				case RequestStatus.WrongClientVersion:
					ULS.SendTraceTag(6296067u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, output);
					break;
				case RequestStatus.NoEntitlement:
					ULS.SendTraceTag(6296068u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, output);
					break;
				case RequestStatus.None:
					ULS.SendTraceTag(6296069u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, output);
					break;
				case RequestStatus.OK:
					ULS.SendTraceTag(6296070u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, output);
					break;
				case RequestStatus.Removed:
					ULS.SendTraceTag(6296071u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, output);
					break;
				case RequestStatus.Revoked:
					ULS.SendTraceTag(6296072u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, output);
					break;
				case RequestStatus.ServerError:
					ULS.SendTraceTag(6296073u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, output);
					break;
				default:
					ULS.SendTraceTag(6296074u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Monitorable, output);
					break;
				}
			}
			remainingEntitlements = new List<SPAppLicense>(remainingEntitlements.Skip(100));
		}
	}

	private static void HandleRenewalWebServiceResponseFailure(List<SPAppLicenseKey> entitlementsToBeRetried, string jobRunIdLogPrefix, ref int renewalServiceSubsequentFailureCount, ref List<SPAppLicense> remainingEntitlements, int batchNumber, SPAppLicenseCollection batchForRenewal, int renewalBatchSize, string exceptionMessage)
	{
		ULS.SendTraceTag(1710170u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "Office Marketplace renewal web service failed to respond successfully for batch number {0}, including {1} licenses.", new object[2] { batchNumber, renewalBatchSize }));
		renewalServiceSubsequentFailureCount++;
		if (renewalServiceSubsequentFailureCount >= 2)
		{
			ULS.SendTraceTag(1710171u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "Office Marketplace renewal web service failed to respond successfully {0} times consecutively.", new object[1] { renewalServiceSubsequentFailureCount }));
		}
		if (renewalServiceSubsequentFailureCount == 5)
		{
			renewalServiceSubsequentFailureCount = 0;
			throw new EntitlementRenewalJobException(SPResource.GetString(CultureInfo.CurrentUICulture, exceptionMessage), 0);
		}
		ULS.SendTraceTag(1710172u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "Marking the whole batch with batch number {0}, including {1} licenses, as ToBeRetried and moving on to the next batch", new object[2] { batchNumber, renewalBatchSize }));
		entitlementsToBeRetried.AddRange(batchForRenewal.Select((SPAppLicense lic) => lic.UniqueKey));
		remainingEntitlements = new List<SPAppLicense>(remainingEntitlements.Skip(renewalBatchSize));
	}

	public static void GetReviewsForApp(string contentMarket, string appId, string sort, string filter, out List<OfficeReview> reviews)
	{
		reviews = new List<OfficeReview>();
		XDocument responseDoc = null;
		HttpWebResponse response = MakeRequestAppReviews(contentMarket, appId, sort, filter);
		if (!TryGetResponseDocument(response, out responseDoc))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError"));
		}
		IEnumerable<ReviewAssetInfo> source = from reviewElement in responseDoc.Descendants(OfficeNamespace + "review")
			select new ReviewAssetInfo(reviewElement);
		List<ReviewAssetInfo> list = new List<ReviewAssetInfo>(source.Cast<ReviewAssetInfo>());
		foreach (ReviewAssetInfo item2 in list)
		{
			try
			{
				OfficeReview item = OfficeReview.Create(item2);
				reviews.Add(item);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1112130u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "An error occurred while processing review {0} from Office.com. Skipping the item. Exception: {1}", item2.Title, ex.ToString());
				if (MarketplaceUtilities.IsCriticalException(ex))
				{
					throw;
				}
			}
		}
	}

	public static void GetMarkets(string userDefaultBillingMarket, string userDefaultContentMarket, string userIP, out List<OfficeMarket> markets, out bool validDefault)
	{
		markets = new List<OfficeMarket>();
		XDocument responseDoc = null;
		HttpWebResponse response = MakeRequestMarkets(userIP);
		if (!TryGetResponseDocument(response, out responseDoc))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError"));
		}
		IEnumerable<MarketAssetInfo> source = from marketElement in responseDoc.Descendants(OfficeNamespace + "lang")
			select new MarketAssetInfo(marketElement, isBillingMarket: false);
		List<MarketAssetInfo> list = new List<MarketAssetInfo>(source.Cast<MarketAssetInfo>());
		source = from marketElement in responseDoc.Descendants(OfficeNamespace + "market")
			select new MarketAssetInfo(marketElement, isBillingMarket: true);
		list.AddRange(source.Cast<MarketAssetInfo>());
		string text = string.Empty;
		string defaultMarket = string.Empty;
		XElement xElement = responseDoc.Root.Element(OfficeNamespace + "hdr");
		if (xElement != null)
		{
			text = (string)xElement.Attribute(OfficeNamespace + "cm");
			defaultMarket = (string)xElement.Attribute(OfficeNamespace + "pm");
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		int num = -1;
		int num2 = -1;
		foreach (MarketAssetInfo item in list)
		{
			try
			{
				OfficeMarket officeMarket = OfficeMarket.Create(item);
				if (officeMarket.IsBillingMarket)
				{
					if (MarketIsUserDefault(officeMarket.CountryRegion, userDefaultBillingMarket))
					{
						flag2 = (officeMarket.IsDefault = true);
						ULS.SendTraceTag(2762242u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "User's cookie was used for the Office.com billing market.");
					}
					else
					{
						if (MarketIsDefault(officeMarket.CountryRegion, defaultMarket))
						{
							num = markets.Count;
						}
						officeMarket.IsDefault = false;
					}
					flag4 = true;
				}
				else
				{
					if (MarketIsUserDefault(officeMarket.Culture, userDefaultContentMarket))
					{
						flag = (officeMarket.IsDefault = true);
						ULS.SendTraceTag(2762243u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "User's cookie was used for the Office.com content market.");
					}
					else
					{
						if (MarketIsDefault(officeMarket.Culture, text))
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
				ULS.SendTraceTag(1112131u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "An error occurred while processing market {0} from Office.com. Skipping the item. Exception: {1}", item.Title, ex.ToString());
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
				ULS.SendTraceTag(2762244u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Office.com was not able to default user to a billing market.");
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
				ULS.SendTraceTag(2762245u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Office.com was not able to default user to a content market. Request MUI:{0}, Response Default:{1}", CultureInfo.CurrentUICulture.Name, text);
			}
		}
		if (!flag3 || !flag4)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError"));
		}
		validDefault = flag && flag2;
	}

	public static void GetConfigProperties(out Dictionary<string, string> configProperties, out Version serviceVersion)
	{
		configProperties = new Dictionary<string, string>();
		XDocument responseDoc = null;
		HttpWebResponse response = MakeRequestConfig();
		if (!TryGetResponseDocument(response, out responseDoc))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError"));
		}
		IEnumerable<ConfigServiceAssetInfo> source = from serviceElement in responseDoc.Descendants(OfficeNamespace + "service")
			select new ConfigServiceAssetInfo(serviceElement);
		List<ConfigServiceAssetInfo> list = new List<ConfigServiceAssetInfo>(source.Cast<ConfigServiceAssetInfo>());
		IEnumerable<ConfigTokenAssetInfo> source2 = from tokenElement in responseDoc.Descendants(OfficeNamespace + "token")
			select new ConfigTokenAssetInfo(tokenElement);
		List<ConfigTokenAssetInfo> list2 = new List<ConfigTokenAssetInfo>(source2.Cast<ConfigTokenAssetInfo>());
		List<string> values = list2.ConvertAll((ConfigTokenAssetInfo token) => token.Name + ":" + token.Value);
		ULS.SendTraceTag(4798417u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Tokens from config web service: {0}", new object[1] { string.Join(", ", values) }));
		List<string> list3 = new List<string>();
		list3.Add("AppInstallInfoQuery15");
		list3.Add("AppQuery15");
		list3.Add("AppStateQuery15");
		list3.Add("AppInfoQuery15");
		list3.Add("CommerceQuery15");
		list3.Add("ORedir");
		list3.Add("ReviewQuery15");
		List<string> list4 = list3;
		foreach (ConfigServiceAssetInfo item in list)
		{
			if (list4.Contains(item.Name))
			{
				configProperties.Add(item.Name, ResolveConfigTokens(item.Url, list2));
			}
		}
		XElement element = responseDoc.Root.Element(OfficeNamespace + "versions");
		if (!AssetInfo.TryParseVersion(element, "latest", out serviceVersion, out var _))
		{
			serviceVersion = null;
		}
	}

	public static void VerifyEntitlement(string contentMarket, string rawXMLEntitlementToken, out SPAppLicense licenseResponse, out RequestStatus entitlementStatus)
	{
		entitlementStatus = RequestStatus.Malformed;
		licenseResponse = null;
		XDocument responseDoc = null;
		HttpWebResponse response = MakeRequestVerifyEntitlement(contentMarket, rawXMLEntitlementToken);
		if (!TryGetResponseDocument(response, out responseDoc))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError"));
		}
		XElement xElement = responseDoc.Root.Element(OfficeNamespace + "asset");
		if (xElement == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyConnectionError"));
		}
		LicenseValidityInfo licenseValidityInfo = LicenseValidityInfo.TryGetLicenseValidityInfo(xElement, "<License Verification for Import License> ");
		if (licenseValidityInfo != null)
		{
			entitlementStatus = (RequestStatus)licenseValidityInfo.StatusCode;
			licenseResponse = licenseValidityInfo.LicenseResponse;
		}
	}

	public static HttpWebResponse MakeRequestCategories(string billingMarket, string contentMarket, string category)
	{
		return MakeRequestAppsOrCategories(billingMarket, contentMarket, QueryType.Tags, TrustLevel.None, category, free: false, string.Empty, string.Empty, SPAppSubtype.None);
	}

	public static HttpWebResponse MakeRequestAppsOrCategories(string billingMarket, string contentMarket, QueryType queryType, TrustLevel trustLevel, string category, bool free, string sort, string query, SPAppSubtype subtype)
	{
		return MakeRequestAppsOrCategories(billingMarket, contentMarket, queryType, trustLevel, category, free, sort, query, subtype, null);
	}

	public static HttpWebResponse MakeRequestAppsOrCategories(string billingMarket, string contentMarket, QueryType queryType, TrustLevel trustLevel, string category, bool free, string sort, string query, SPAppSubtype subtype, string uniqueCatalogId)
	{
		StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.AppQueryUrl);
		AppendQueryMarketParams(stringBuilder, billingMarket, contentMarket);
		int num = (int)queryType;
		AppendQueryStringParam(stringBuilder, "type", num.ToString(CultureInfo.InvariantCulture));
		AppendQueryStringParam(stringBuilder, "appt", 1.ToString(CultureInfo.InvariantCulture));
		if (trustLevel != TrustLevel.None)
		{
			int num2 = (int)trustLevel;
			AppendQueryStringParam(stringBuilder, "tl", num2.ToString(CultureInfo.InvariantCulture));
		}
		AppendQueryStringParam(stringBuilder, "tags", category);
		AppendQueryStringParam(stringBuilder, "max", 240.ToString(CultureInfo.InvariantCulture));
		if (free)
		{
			AppendQueryStringParam(stringBuilder, "free", "1");
		}
		AppendQueryStringParam(stringBuilder, "ss", sort);
		AppendQueryStringParam(stringBuilder, "qs", query);
		AppendQueryStringParam(stringBuilder, "spid", uniqueCatalogId);
		AppendQueryStringClientInfo(stringBuilder);
		if (!subtype.Equals(SPAppSubtype.None))
		{
			AppendQueryStringParam(stringBuilder, "appst", SPAppSubtypeHelper.CommaDelimitedAppSubtypeDescription(subtype));
		}
		string url = stringBuilder.ToString();
		string text = "Marketplace Web Service Request - ";
		uint startTag = 0u;
		uint successTag = 0u;
		uint unexpectedFailureTag = 0u;
		switch (queryType)
		{
		case QueryType.Tags:
			text += "GetCategories";
			startTag = TaggingUtilities.ReserveTag(6854545u);
			successTag = TaggingUtilities.ReserveTag(6854546u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(6854547u);
			break;
		case QueryType.Recommended:
			text += "GetRecommendedApps";
			startTag = TaggingUtilities.ReserveTag(6854548u);
			successTag = TaggingUtilities.ReserveTag(6854549u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(6854550u);
			break;
		case QueryType.Search:
			text += "GetApps";
			startTag = TaggingUtilities.ReserveTag(6854551u);
			successTag = TaggingUtilities.ReserveTag(6854552u);
			unexpectedFailureTag = TaggingUtilities.ReserveTag(6854553u);
			break;
		}
		return SendWebRequest(url, text, startTag, successTag, unexpectedFailureTag);
	}

	public static HttpWebResponse MakeRequestAppDetails(string billingMarket, string contentMarket, string appId)
	{
		return MakeRequestAppDetails(billingMarket, contentMarket, appId, detailsPageRender: false);
	}

	public static HttpWebResponse MakeRequestAppDetails(string billingMarket, string contentMarket, string appId, bool detailsPageRender)
	{
		StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.AppQueryUrl);
		AppendQueryMarketParams(stringBuilder, billingMarket, contentMarket);
		AppendQueryStringParam(stringBuilder, "type", 4.ToString(CultureInfo.InvariantCulture));
		AppendQueryStringParam(stringBuilder, "assetid", appId);
		AppendQueryStringClientInfo(stringBuilder);
		if (detailsPageRender)
		{
			AppendQueryStringParam(stringBuilder, "uirequest", "1");
		}
		string url = stringBuilder.ToString();
		return SendWebRequest(url, "Marketplace Web Service Request - GetAppDetails", TaggingUtilities.ReserveTag(6854554u), TaggingUtilities.ReserveTag(6854555u), TaggingUtilities.ReserveTag(6854556u));
	}

	public static HttpWebResponse MakeRequestAppDownload(string billingMarket, string contentMarket, string rawXMLEntitlementToken)
	{
		StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.AppInstallInfoQueryUrl);
		AppendQueryMarketParams(stringBuilder, billingMarket, "pmo", contentMarket, "cmu");
		AppendQueryStringParam(stringBuilder, "clienttoken", rawXMLEntitlementToken);
		AppendQueryStringParam(stringBuilder, "ret", 0.ToString(CultureInfo.InvariantCulture));
		AppendQueryStringClientInfo(stringBuilder);
		string url = stringBuilder.ToString();
		return SendWebRequest(url, "Marketplace Web Service Request - GetAppDownloadStream", TaggingUtilities.ReserveTag(6854557u), TaggingUtilities.ReserveTag(6854558u), TaggingUtilities.ReserveTag(6854559u), autoRedirect: true);
	}

	public static HttpWebResponse MakeRequestAppPrice(string billingMarket, string contentMarket, string appId, int seats, bool forSiteLicense)
	{
		StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.PriceServiceUrl);
		AppendQueryMarketParams(stringBuilder, billingMarket, contentMarket);
		AppendQueryStringParam(stringBuilder, "type", 2.ToString(CultureInfo.InvariantCulture));
		AppendQueryStringParam(stringBuilder, "assetid", appId);
		if (forSiteLicense)
		{
			AppendQueryStringParam(stringBuilder, "sl", "1");
		}
		else
		{
			AppendQueryStringParam(stringBuilder, "ps", seats.ToString(CultureInfo.InvariantCulture));
		}
		AppendQueryStringClientInfo(stringBuilder);
		string url = stringBuilder.ToString();
		return SendWebRequest(url, "Marketplace Web Service Request - GetPriceForApp", TaggingUtilities.ReserveTag(6854560u), TaggingUtilities.ReserveTag(6854561u), TaggingUtilities.ReserveTag(6854562u));
	}

	public static HttpWebResponse MakeRevokedAppsQuery()
	{
		StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.AppInfoQueryUrl);
		AppendQueryStringParam(stringBuilder, "rt", "XML");
		AppendQueryStringClientInfo(stringBuilder);
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(905306u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Query String parameters to OMEX revoked apps web service. RequestUrl = '{0}' ", text);
		return SendWebRequest(text, "Marketplace Web Service Request - GetRevokedAppAssetIds", TaggingUtilities.ReserveTag(6854563u), TaggingUtilities.ReserveTag(6854592u), TaggingUtilities.ReserveTag(6854593u));
	}

	public static HttpWebResponse MakeAppStateQuery(List<MarketplaceAsset> assets)
	{
		if (assets == null || assets.Count == 0)
		{
			return null;
		}
		assets.Sort((MarketplaceAsset asset1, MarketplaceAsset asset2) => string.Compare(asset1.ContentMarket, asset2.ContentMarket, StringComparison.OrdinalIgnoreCase));
		StringBuilder stringBuilder = new StringBuilder();
		string text = null;
		bool flag = false;
		foreach (MarketplaceAsset asset in assets)
		{
			if (text != asset.ContentMarket)
			{
				if (text != null)
				{
					stringBuilder.Append(";");
				}
				stringBuilder.Append(asset.ContentMarket);
				stringBuilder.Append(":");
				text = asset.ContentMarket;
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
			stringBuilder.Append(asset.AssetId);
		}
		StringBuilder stringBuilder2 = new StringBuilder(OfficeServiceUrls.AppStateQueryUrl);
		AppendQueryStringParam(stringBuilder2, "ma", stringBuilder.ToString());
		AppendQueryStringClientInfo(stringBuilder2);
		string text2 = stringBuilder2.ToString();
		ULS.SendTraceTag(1893328u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Query String parameters to OMEX app state web service. RequestUrl = '{0}' ", text2);
		return SendWebRequest(text2, "Marketplace Web Service Request - GetAppStates", TaggingUtilities.ReserveTag(6854594u), TaggingUtilities.ReserveTag(6854595u), TaggingUtilities.ReserveTag(6854596u));
	}

	internal static HttpWebResponse MakeBatchEntitlementRenewalQuery(SPAppLicenseCollection entitlements, string jobRunIdLogPrefix)
	{
		if (entitlements.Count > 100)
		{
			entitlements = new SPAppLicenseCollection(new List<SPAppLicense>(entitlements.Take(100)));
		}
		StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.AppInstallInfoQueryUrl);
		AppendQueryStringParam(stringBuilder, "ret", 1.ToString(CultureInfo.InvariantCulture));
		AppendQueryStringClientInfo(stringBuilder);
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(1414161u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, jobRunIdLogPrefix + "Sending a batch of {0} licenses to OMEX renew licenses web service at '{1}', out of which {2} are Free, {3} are Paid and {4} are Trial.", entitlements.Count, text, entitlements.Where((SPAppLicense lic) => lic.OmexLicenseType == OfficeMarketplaceLicenseType.Free).Count(), entitlements.Where((SPAppLicense lic) => lic.OmexLicenseType == OfficeMarketplaceLicenseType.Paid).Count(), entitlements.Where((SPAppLicense lic) => lic.OmexLicenseType == OfficeMarketplaceLicenseType.Trial).Count()));
		XElement xElement = new XElement(OfficeNamespace + "etokens", new XAttribute(XNamespace.Xmlns + "o", OfficeNamespace.ToString()), entitlements.Select((SPAppLicense license) => new XElement(OfficeNamespace + "etoken", new XAttribute(OfficeNamespace + "cm", license.ContentMarket), new XAttribute(OfficeNamespace + "token", license.RawXMLLicenseToken))));
		ULS.SendTraceTag(1622745u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, jobRunIdLogPrefix + "The body of the POST request to be sent to the Office Marketplace renewal web service: " + xElement.ToString(SaveOptions.DisableFormatting));
		return SendWebRequest(text, "Marketplace Web Service Request - RenewEntitlements", TaggingUtilities.ReserveTag(6854597u), TaggingUtilities.ReserveTag(6854598u), TaggingUtilities.ReserveTag(6854599u), autoRedirect: false, null, xElement.ToString(), "text/xml; charset=\"utf-8\"", Encoding.UTF8, jobRunIdLogPrefix);
	}

	public static HttpWebResponse MakeRequestAppReviews(string contentMarket, string appId, string sort, string filter)
	{
		StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.ReviewsServiceUrl);
		AppendQueryStringParam(stringBuilder, "cmo", contentMarket);
		AppendQueryStringParam(stringBuilder, "assetid", appId);
		AppendQueryStringParam(stringBuilder, "ss", sort);
		AppendQueryStringParam(stringBuilder, "rf", filter);
		AppendQueryStringClientInfo(stringBuilder);
		string url = stringBuilder.ToString();
		return SendWebRequest(url, "Marketplace Web Service Request - GetReviewsForApp", TaggingUtilities.ReserveTag(6854600u), TaggingUtilities.ReserveTag(6854601u), TaggingUtilities.ReserveTag(6854602u));
	}

	public static HttpWebResponse MakeRequestMarkets(string userIp)
	{
		StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.PriceServiceUrl);
		AppendQueryStringParam(stringBuilder, "lc", CultureInfo.CurrentUICulture.Name);
		AppendQueryStringParam(stringBuilder, "type", 3.ToString(CultureInfo.InvariantCulture));
		AppendQueryStringClientInfo(stringBuilder);
		string url = stringBuilder.ToString();
		return SendWebRequest(url, "Marketplace Web Service Request - GetMarkets", TaggingUtilities.ReserveTag(6854603u), TaggingUtilities.ReserveTag(6854604u), TaggingUtilities.ReserveTag(6854605u), autoRedirect: false, userIp);
	}

	public static HttpWebResponse MakeRequestConfig()
	{
		StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.ConfigUrl);
		AppendQueryStringParam(stringBuilder, "client", ClientId);
		AppendQueryStringParam(stringBuilder, "cv", OfficeProxySettings.ProxyVersion.ToString());
		OfficeProxySettings officeProxySettings = OfficeProxySettings.GetOfficeProxySettings();
		if (officeProxySettings != null && !string.IsNullOrWhiteSpace(officeProxySettings.FederationProvider))
		{
			AppendQueryStringParam(stringBuilder, "fp", officeProxySettings.FederationProvider);
		}
		string url = stringBuilder.ToString();
		return SendWebRequest(url, "Marketplace Web Service Request - GetCofig", TaggingUtilities.ReserveTag(6854606u), TaggingUtilities.ReserveTag(6854607u), TaggingUtilities.ReserveTag(6854608u));
	}

	public static HttpWebResponse MakeRequestVerifyEntitlement(string contentMarket, string rawXMLEntitlementToken)
	{
		StringBuilder stringBuilder = new StringBuilder(OfficeServiceUrls.AppInstallInfoQueryUrl);
		AppendQueryMarketParams(stringBuilder, string.Empty, "pmo", contentMarket, "cmu");
		AppendQueryStringParam(stringBuilder, "clienttoken", rawXMLEntitlementToken);
		AppendQueryStringParam(stringBuilder, "ret", 3.ToString(CultureInfo.InvariantCulture));
		AppendQueryStringClientInfo(stringBuilder);
		string url = stringBuilder.ToString();
		return SendWebRequest(url, "Marketplace Web Service Request - VerifyEntitlement", TaggingUtilities.ReserveTag(6854609u), TaggingUtilities.ReserveTag(6854610u), TaggingUtilities.ReserveTag(6854611u));
	}

	private static string ResolveConfigTokens(string value, List<ConfigTokenAssetInfo> tokens, int level = 0)
	{
		ULS.SendTraceTag(4798418u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Resolving tokens for config web service property '{0}'. Recursive level: {1}", new object[2] { value, level }));
		if (tokens == null)
		{
			return value;
		}
		if (level >= 5)
		{
			return value;
		}
		int num = value.IndexOf("[", StringComparison.OrdinalIgnoreCase);
		while (num != -1)
		{
			int num2 = value.IndexOf("]", num, StringComparison.OrdinalIgnoreCase);
			if (num2 == -1)
			{
				break;
			}
			string text = value.Substring(num + 1, num2 - num - 1);
			if (text.Length > 0)
			{
				foreach (ConfigTokenAssetInfo token in tokens)
				{
					if (text.Equals(token.Name, StringComparison.OrdinalIgnoreCase))
					{
						string text2 = ResolveConfigTokens(token.Value, tokens, level + 1);
						value = value.Replace("[" + text + "]", text2);
						num2 = num + text2.Length;
					}
				}
			}
			num = value.IndexOf("[", num2, StringComparison.OrdinalIgnoreCase);
		}
		ULS.SendTraceTag(4798421u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Final value with resolved tokens for config web service property '{0}'.", new object[1] { value }));
		return value;
	}

	private static bool TryGetResponseDocument(HttpWebResponse response, out XDocument responseDoc, string jobRunIdLogPrefix = null)
	{
		HttpStatusCode statusCode;
		return TryGetResponseDocument(response, out responseDoc, out statusCode, jobRunIdLogPrefix);
	}

	private static bool TryGetResponseDocument(HttpWebResponse response, out XDocument responseDoc, out HttpStatusCode statusCode, string jobRunIdLogPrefix = null)
	{
		responseDoc = null;
		statusCode = HttpStatusCode.InternalServerError;
		if (response == null || (statusCode = response.StatusCode) != HttpStatusCode.OK)
		{
			ULS.SendTraceTag(1585625u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, jobRunIdLogPrefix + "Response from office.com was null or its HTTP status code was not 'OK'. Actual status code: '{0}'", statusCode);
			return false;
		}
		string s;
		using (StreamReader streamReader = new StreamReader(response.GetResponseStream()))
		{
			s = streamReader.ReadToEnd();
		}
		try
		{
			TextReader textReader = new StringReader(s);
			responseDoc = XDocument.Load(textReader);
			return true;
		}
		catch (ArgumentException)
		{
		}
		catch (XmlException)
		{
		}
		string output = jobRunIdLogPrefix + "Response from office.com at the following URL:{0} returned an invalid XML.";
		ULS.SendTraceTag(1112132u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, output, response.ResponseUri.ToString());
		return false;
	}

	private static bool MarketIsUserDefault(string market, string userDefaultMarket)
	{
		bool result = false;
		if (!string.IsNullOrEmpty(userDefaultMarket))
		{
			result = string.Equals(market, userDefaultMarket, StringComparison.OrdinalIgnoreCase);
		}
		return result;
	}

	private static bool MarketIsDefault(string market, string defaultMarket)
	{
		return string.Equals(market, defaultMarket, StringComparison.OrdinalIgnoreCase);
	}

	private static void AppendQueryMarketParams(StringBuilder builder, string billingMarket, string contentMarket)
	{
		AppendQueryMarketParams(builder, billingMarket, "pmo", contentMarket, "cmo");
	}

	private static void AppendQueryMarketParams(StringBuilder builder, string billingMarket, string billingMarketKey, string contentMarket, string contentMarketKey)
	{
		if (string.IsNullOrEmpty(contentMarket))
		{
			AppendQueryStringParam(builder, contentMarketKey, CultureInfo.CurrentUICulture.Name);
		}
		else
		{
			AppendQueryStringParam(builder, contentMarketKey, contentMarket);
		}
		AppendQueryStringParam(builder, billingMarketKey, billingMarket);
	}

	private static void AppendQueryStringClientInfo(StringBuilder builder)
	{
		AppendQueryStringParam(builder, "build", SPVersion.FullBuildVersion);
		AppendQueryStringParam(builder, "av", "OSU150");
		AppendQueryStringParam(builder, "origin", "EC101785291");
		AppendQueryStringParam(builder, "client", ClientId);
		AppendQueryStringParam(builder, "cv", ContractVersion.ToString());
		SPMonitoredScope current = SPMonitoredScope.Current;
		if (current != null)
		{
			AppendQueryStringParam(builder, "corr", current.Id.ToString("B", CultureInfo.InvariantCulture));
		}
	}

	private static void AppendQueryStringParam(StringBuilder builder, string name, string value)
	{
		if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(value))
		{
			if (builder.ToString().Contains("?"))
			{
				builder.Append('&');
			}
			else
			{
				builder.Append('?');
			}
			string value2 = SPHttpUtility.UrlKeyValueEncode(name, value);
			builder.Append(value2);
		}
	}

	private static HttpWebResponse SendWebRequest(string url, string reliabilityName, uint startTag, uint successTag, uint unexpectedFailureTag, bool autoRedirect = false, string userIP = null, string postBody = null, string contentType = null, Encoding encoding = null, string jobRunIdLogPrefix = null)
	{
		using (new SPSimpleUsageMonitoredScope("Apps.OfficeProxy.SendWebRequest"))
		{
			SPMarketplaceSettings.CheckMarketplaceConnection();
			ULS.SendTraceTag(1888711u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Sending Request to Office.com with the following URL:{0}", new object[1] { url }));
			if (!string.IsNullOrEmpty(userIP))
			{
				url += (url.Contains("?") ? "&" : "?");
				url += string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2] { "clientip", userIP });
			}
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(reliabilityName, startTag, successTag, unexpectedFailureTag);
			using SPReliabilityMonitor sPReliabilityMonitor2 = new SPReliabilityMonitor("Marketplace Web Service Request", TaggingUtilities.ReserveTag(6341266u), TaggingUtilities.ReserveTag(6341267u), TaggingUtilities.ReserveTag(6341268u));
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
						sPReliabilityMonitor.UnexpectedFailure(ex);
						sPReliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(6341269u), ex);
						return null;
					}
					httpWebRequest.ContentLength = bytes.Length;
					Stream requestStream = httpWebRequest.GetRequestStream();
					requestStream.Write(bytes, 0, (int)httpWebRequest.ContentLength);
					requestStream.Close();
				}
				httpWebRequest.AllowAutoRedirect = autoRedirect;
				httpWebRequest.Timeout = 90000;
				HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				if (httpWebResponse != null)
				{
					ULS.SendTraceTag(2762246u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Received response from Office.com X-Machine:{0}", new object[1] { httpWebResponse.Headers["X-Machine"] }));
				}
				sPReliabilityMonitor.Success();
				sPReliabilityMonitor2.Success();
				return httpWebResponse;
			}
			catch (WebException ex2)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex2);
				sPReliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(6341270u), ex2);
				string format = jobRunIdLogPrefix + "Request to office.com with the following URL:{0} caused an exception. {1}";
				ULS.SendTraceTag(1112133u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, format, new object[2]
				{
					url,
					ex2.ToString()
				}));
				return null;
			}
			catch (UriFormatException ex3)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex3);
				sPReliabilityMonitor2.ExpectedFailure(TaggingUtilities.ReserveTag(6341271u), ex3);
				string format2 = jobRunIdLogPrefix + "Request to office.com with the following URL:{0} caused a URL exception. Maybe marketplace settings are not setup. Exception details: {1}";
				ULS.SendTraceTag(2213726u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, format2, new object[2]
				{
					url,
					ex3.ToString()
				}));
				return null;
			}
		}
	}
}
