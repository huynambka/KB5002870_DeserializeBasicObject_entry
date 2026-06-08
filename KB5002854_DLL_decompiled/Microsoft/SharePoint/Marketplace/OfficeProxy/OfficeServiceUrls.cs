using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy;

internal class OfficeServiceUrls
{
	private const string PurchaseRlid = "rlidMktplcPurchaseUXSecure15";

	private const string WriteReviewRlid = "rlidMktplcWriteReview15";

	private const string ShowReviewRlid = "rlidMktplcShowReviews15";

	private const string TakedownRlid = "rlidMktplcTakedown";

	private const string ReportAbuseRlid = "rlidMktplcReportSPApp";

	private const string FailedPaymentRlid = "rlidMktplcAppSubsDunning";

	private const string CancelSubscriptionRlid = "rlidMktplcCancelAppSubs";

	private const string OfficeDefaultServiceUrl = "https://officeclient.microsoft.com";

	private static Version serviceVersion;

	private static string serviceUrl = "https://officeclient.microsoft.com";

	private static string config15ServerRelativeUrl = "configsp";

	private static Dictionary<string, string> configWebserviceProperties;

	private static ISPReaderWriterLock cacheLock = SPReaderWriterLock.Create("OfficeServiceUrlsCacheLock", ULSCat.msoulscat_WSS_AppMarketplace, 90000, LockRecursionPolicy.NoRecursion, -1);

	private static DateTime lastConfigCheck = DateTime.Now;

	private static bool serviceUrlChanged = false;

	public static string BaseUrl => GetWebserviceUrl(OfficeServiceUrlType.Base);

	public static string AppQueryUrl => GetWebserviceUrl(OfficeServiceUrlType.AppQuery);

	public static string PurchasePageUrl => GetWebserviceUrl(OfficeServiceUrlType.Purchase);

	public static string PriceServiceUrl => GetWebserviceUrl(OfficeServiceUrlType.PriceService);

	public static string AppStateQueryUrl => GetWebserviceUrl(OfficeServiceUrlType.AppState);

	public static string AppInfoQueryUrl => GetWebserviceUrl(OfficeServiceUrlType.AppInfo);

	public static string ReviewsServiceUrl => GetWebserviceUrl(OfficeServiceUrlType.Reviews);

	public static string WriteReviewPageUrl => GetWebserviceUrl(OfficeServiceUrlType.WriteReview);

	public static string ShowReviewPageUrl => GetWebserviceUrl(OfficeServiceUrlType.ShowReview);

	public static string AppInstallInfoQueryUrl => GetWebserviceUrl(OfficeServiceUrlType.AppInstallInfo);

	public static string TakedownUrl => GetWebserviceUrl(OfficeServiceUrlType.Takedown);

	public static string ReportAbuseUrl => GetWebserviceUrl(OfficeServiceUrlType.ReportAbuse);

	public static string FailedPaymentUrl => GetWebserviceUrl(OfficeServiceUrlType.FailedPayment);

	public static string CancelSubscriptionUrl => GetWebserviceUrl(OfficeServiceUrlType.CancelSubscription);

	public static string ConfigUrl => GetWebserviceUrl(OfficeServiceUrlType.Config);

	public static Version ServiceVersion
	{
		get
		{
			Init();
			return serviceVersion;
		}
	}

	private static Dictionary<string, string> ConfigWebserviceProperties
	{
		get
		{
			Init();
			return configWebserviceProperties;
		}
	}

	private OfficeServiceUrls()
	{
	}

	public static string GetRlidUrl(string rlid)
	{
		return GetWebserviceProperty("ORedir") + "/" + SPHttpUtility.UrlKeyValueEncode(rlid);
	}

	public static string GetWebserviceUrl(OfficeServiceUrlType type)
	{
		switch (type)
		{
		case OfficeServiceUrlType.AppQuery:
			return GetUrlFromProperty("AppQuery15");
		case OfficeServiceUrlType.Purchase:
			return GetRlidUrl("rlidMktplcPurchaseUXSecure15");
		case OfficeServiceUrlType.PriceService:
			return GetUrlFromProperty("CommerceQuery15");
		case OfficeServiceUrlType.Reviews:
			return GetUrlFromProperty("ReviewQuery15");
		case OfficeServiceUrlType.WriteReview:
			return GetRlidUrl("rlidMktplcWriteReview15");
		case OfficeServiceUrlType.ShowReview:
			return GetRlidUrl("rlidMktplcShowReviews15");
		case OfficeServiceUrlType.AppState:
			return GetUrlFromProperty("AppStateQuery15");
		case OfficeServiceUrlType.AppInfo:
			return GetUrlFromProperty("AppInfoQuery15");
		case OfficeServiceUrlType.AppInstallInfo:
			return GetUrlFromProperty("AppInstallInfoQuery15");
		case OfficeServiceUrlType.Config:
			CheckForBaseUrlOverride();
			return SPUrlUtility.CombineUrl(serviceUrl, config15ServerRelativeUrl);
		case OfficeServiceUrlType.Takedown:
			return GetRlidUrl("rlidMktplcTakedown");
		case OfficeServiceUrlType.ReportAbuse:
			return GetRlidUrl("rlidMktplcReportSPApp");
		case OfficeServiceUrlType.FailedPayment:
			return GetRlidUrl("rlidMktplcAppSubsDunning");
		case OfficeServiceUrlType.CancelSubscription:
			return GetRlidUrl("rlidMktplcCancelAppSubs");
		default:
			CheckForBaseUrlOverride();
			return serviceUrl;
		}
	}

	private static void CheckForBaseUrlOverride()
	{
		string strB = "https://officeclient.microsoft.com";
		OfficeProxySettings officeProxySettings = OfficeProxySettings.GetOfficeProxySettings();
		if (null != officeProxySettings && !string.IsNullOrWhiteSpace(officeProxySettings.serviceUrl))
		{
			strB = officeProxySettings.serviceUrl;
		}
		if (string.Compare(serviceUrl, strB, StringComparison.OrdinalIgnoreCase) != 0)
		{
			serviceUrl = strB;
			serviceUrlChanged = true;
		}
	}

	private static void Init()
	{
		CheckForBaseUrlOverride();
		if (!IsConfigRefreshNecessary())
		{
			return;
		}
		using (cacheLock.AcquireWriterLock())
		{
			if (!IsConfigRefreshNecessary())
			{
				return;
			}
			Dictionary<string, string> configProperties = null;
			Version version = null;
			bool flag = false;
			try
			{
				OfficeProxy.GetConfigProperties(out configProperties, out version);
				flag = true;
			}
			catch (Exception ex)
			{
				if (MarketplaceUtilities.IsCriticalException(ex) || configWebserviceProperties == null)
				{
					throw;
				}
				ULS.SendTraceTag(7354068u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "OfficeProxy config properties failed to refresh. The previously cached values will continue to be used. {0}", ex.ToString());
			}
			if (flag)
			{
				configWebserviceProperties = configProperties;
				serviceVersion = version;
				lastConfigCheck = DateTime.Now;
			}
			else
			{
				lastConfigCheck = DateTime.Now.AddHours(-2.0).AddMinutes(-50.0);
			}
			serviceUrlChanged = false;
			OfficeProxySettings.Clean();
		}
	}

	private static bool IsConfigRefreshNecessary()
	{
		if (configWebserviceProperties != null && !serviceUrlChanged && !OfficeProxySettings.IsDirty)
		{
			return DateTime.Now >= lastConfigCheck.AddHours(3.0);
		}
		return true;
	}

	private static string GetUrlFromProperty(string key)
	{
		return GetWebserviceProperty(key);
	}

	private static string GetWebserviceProperty(string key)
	{
		string value = null;
		if (ConfigWebserviceProperties.TryGetValue(key, out value))
		{
			return value;
		}
		return string.Empty;
	}
}
