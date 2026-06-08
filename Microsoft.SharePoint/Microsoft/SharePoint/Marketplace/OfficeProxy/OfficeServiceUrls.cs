using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CCC RID: 7372
	internal class OfficeServiceUrls
	{
		// Token: 0x170058D8 RID: 22744
		// (get) Token: 0x0601244B RID: 74827 RVA: 0x00703783 File Offset: 0x00701983
		public static string BaseUrl
		{
			get
			{
				return OfficeServiceUrls.GetWebserviceUrl(OfficeServiceUrlType.Base);
			}
		}

		// Token: 0x170058D9 RID: 22745
		// (get) Token: 0x0601244C RID: 74828 RVA: 0x0070378B File Offset: 0x0070198B
		public static string AppQueryUrl
		{
			get
			{
				return OfficeServiceUrls.GetWebserviceUrl(OfficeServiceUrlType.AppQuery);
			}
		}

		// Token: 0x170058DA RID: 22746
		// (get) Token: 0x0601244D RID: 74829 RVA: 0x00703793 File Offset: 0x00701993
		public static string PurchasePageUrl
		{
			get
			{
				return OfficeServiceUrls.GetWebserviceUrl(OfficeServiceUrlType.Purchase);
			}
		}

		// Token: 0x170058DB RID: 22747
		// (get) Token: 0x0601244E RID: 74830 RVA: 0x0070379B File Offset: 0x0070199B
		public static string PriceServiceUrl
		{
			get
			{
				return OfficeServiceUrls.GetWebserviceUrl(OfficeServiceUrlType.PriceService);
			}
		}

		// Token: 0x170058DC RID: 22748
		// (get) Token: 0x0601244F RID: 74831 RVA: 0x007037A3 File Offset: 0x007019A3
		public static string AppStateQueryUrl
		{
			get
			{
				return OfficeServiceUrls.GetWebserviceUrl(OfficeServiceUrlType.AppState);
			}
		}

		// Token: 0x170058DD RID: 22749
		// (get) Token: 0x06012450 RID: 74832 RVA: 0x007037AB File Offset: 0x007019AB
		public static string AppInfoQueryUrl
		{
			get
			{
				return OfficeServiceUrls.GetWebserviceUrl(OfficeServiceUrlType.AppInfo);
			}
		}

		// Token: 0x170058DE RID: 22750
		// (get) Token: 0x06012451 RID: 74833 RVA: 0x007037B3 File Offset: 0x007019B3
		public static string ReviewsServiceUrl
		{
			get
			{
				return OfficeServiceUrls.GetWebserviceUrl(OfficeServiceUrlType.Reviews);
			}
		}

		// Token: 0x170058DF RID: 22751
		// (get) Token: 0x06012452 RID: 74834 RVA: 0x007037BB File Offset: 0x007019BB
		public static string WriteReviewPageUrl
		{
			get
			{
				return OfficeServiceUrls.GetWebserviceUrl(OfficeServiceUrlType.WriteReview);
			}
		}

		// Token: 0x170058E0 RID: 22752
		// (get) Token: 0x06012453 RID: 74835 RVA: 0x007037C3 File Offset: 0x007019C3
		public static string ShowReviewPageUrl
		{
			get
			{
				return OfficeServiceUrls.GetWebserviceUrl(OfficeServiceUrlType.ShowReview);
			}
		}

		// Token: 0x170058E1 RID: 22753
		// (get) Token: 0x06012454 RID: 74836 RVA: 0x007037CB File Offset: 0x007019CB
		public static string AppInstallInfoQueryUrl
		{
			get
			{
				return OfficeServiceUrls.GetWebserviceUrl(OfficeServiceUrlType.AppInstallInfo);
			}
		}

		// Token: 0x170058E2 RID: 22754
		// (get) Token: 0x06012455 RID: 74837 RVA: 0x007037D4 File Offset: 0x007019D4
		public static string TakedownUrl
		{
			get
			{
				return OfficeServiceUrls.GetWebserviceUrl(OfficeServiceUrlType.Takedown);
			}
		}

		// Token: 0x170058E3 RID: 22755
		// (get) Token: 0x06012456 RID: 74838 RVA: 0x007037DD File Offset: 0x007019DD
		public static string ReportAbuseUrl
		{
			get
			{
				return OfficeServiceUrls.GetWebserviceUrl(OfficeServiceUrlType.ReportAbuse);
			}
		}

		// Token: 0x170058E4 RID: 22756
		// (get) Token: 0x06012457 RID: 74839 RVA: 0x007037E6 File Offset: 0x007019E6
		public static string FailedPaymentUrl
		{
			get
			{
				return OfficeServiceUrls.GetWebserviceUrl(OfficeServiceUrlType.FailedPayment);
			}
		}

		// Token: 0x170058E5 RID: 22757
		// (get) Token: 0x06012458 RID: 74840 RVA: 0x007037EF File Offset: 0x007019EF
		public static string CancelSubscriptionUrl
		{
			get
			{
				return OfficeServiceUrls.GetWebserviceUrl(OfficeServiceUrlType.CancelSubscription);
			}
		}

		// Token: 0x170058E6 RID: 22758
		// (get) Token: 0x06012459 RID: 74841 RVA: 0x007037F8 File Offset: 0x007019F8
		public static string ConfigUrl
		{
			get
			{
				return OfficeServiceUrls.GetWebserviceUrl(OfficeServiceUrlType.Config);
			}
		}

		// Token: 0x170058E7 RID: 22759
		// (get) Token: 0x0601245A RID: 74842 RVA: 0x00703801 File Offset: 0x00701A01
		public static Version ServiceVersion
		{
			get
			{
				OfficeServiceUrls.Init();
				return OfficeServiceUrls.serviceVersion;
			}
		}

		// Token: 0x170058E8 RID: 22760
		// (get) Token: 0x0601245B RID: 74843 RVA: 0x0070380D File Offset: 0x00701A0D
		private static Dictionary<string, string> ConfigWebserviceProperties
		{
			get
			{
				OfficeServiceUrls.Init();
				return OfficeServiceUrls.configWebserviceProperties;
			}
		}

		// Token: 0x0601245C RID: 74844 RVA: 0x00703819 File Offset: 0x00701A19
		private OfficeServiceUrls()
		{
		}

		// Token: 0x0601245D RID: 74845 RVA: 0x00703821 File Offset: 0x00701A21
		public static string GetRlidUrl(string rlid)
		{
			return OfficeServiceUrls.GetWebserviceProperty("ORedir") + "/" + SPHttpUtility.UrlKeyValueEncode(rlid);
		}

		// Token: 0x0601245E RID: 74846 RVA: 0x00703840 File Offset: 0x00701A40
		public static string GetWebserviceUrl(OfficeServiceUrlType type)
		{
			switch (type)
			{
			case OfficeServiceUrlType.AppQuery:
				return OfficeServiceUrls.GetUrlFromProperty("AppQuery15");
			case OfficeServiceUrlType.ShowReview:
				return OfficeServiceUrls.GetRlidUrl("rlidMktplcShowReviews15");
			case OfficeServiceUrlType.Purchase:
				return OfficeServiceUrls.GetRlidUrl("rlidMktplcPurchaseUXSecure15");
			case OfficeServiceUrlType.PriceService:
				return OfficeServiceUrls.GetUrlFromProperty("CommerceQuery15");
			case OfficeServiceUrlType.Reviews:
				return OfficeServiceUrls.GetUrlFromProperty("ReviewQuery15");
			case OfficeServiceUrlType.AppState:
				return OfficeServiceUrls.GetUrlFromProperty("AppStateQuery15");
			case OfficeServiceUrlType.AppInfo:
				return OfficeServiceUrls.GetUrlFromProperty("AppInfoQuery15");
			case OfficeServiceUrlType.WriteReview:
				return OfficeServiceUrls.GetRlidUrl("rlidMktplcWriteReview15");
			case OfficeServiceUrlType.AppInstallInfo:
				return OfficeServiceUrls.GetUrlFromProperty("AppInstallInfoQuery15");
			case OfficeServiceUrlType.Config:
				OfficeServiceUrls.CheckForBaseUrlOverride();
				return SPUrlUtility.CombineUrl(OfficeServiceUrls.serviceUrl, OfficeServiceUrls.config15ServerRelativeUrl);
			case OfficeServiceUrlType.Takedown:
				return OfficeServiceUrls.GetRlidUrl("rlidMktplcTakedown");
			case OfficeServiceUrlType.ReportAbuse:
				return OfficeServiceUrls.GetRlidUrl("rlidMktplcReportSPApp");
			case OfficeServiceUrlType.FailedPayment:
				return OfficeServiceUrls.GetRlidUrl("rlidMktplcAppSubsDunning");
			case OfficeServiceUrlType.CancelSubscription:
				return OfficeServiceUrls.GetRlidUrl("rlidMktplcCancelAppSubs");
			}
			OfficeServiceUrls.CheckForBaseUrlOverride();
			return OfficeServiceUrls.serviceUrl;
		}

		// Token: 0x0601245F RID: 74847 RVA: 0x00703944 File Offset: 0x00701B44
		private static void CheckForBaseUrlOverride()
		{
			string text = "https://officeclient.microsoft.com";
			OfficeProxySettings officeProxySettings = OfficeProxySettings.GetOfficeProxySettings();
			if (null != officeProxySettings && !string.IsNullOrWhiteSpace(officeProxySettings.serviceUrl))
			{
				text = officeProxySettings.serviceUrl;
			}
			if (string.Compare(OfficeServiceUrls.serviceUrl, text, StringComparison.OrdinalIgnoreCase) != 0)
			{
				OfficeServiceUrls.serviceUrl = text;
				OfficeServiceUrls.serviceUrlChanged = true;
			}
		}

		// Token: 0x06012460 RID: 74848 RVA: 0x00703994 File Offset: 0x00701B94
		private static void Init()
		{
			OfficeServiceUrls.CheckForBaseUrlOverride();
			if (OfficeServiceUrls.IsConfigRefreshNecessary())
			{
				using (OfficeServiceUrls.cacheLock.AcquireWriterLock())
				{
					if (OfficeServiceUrls.IsConfigRefreshNecessary())
					{
						Dictionary<string, string> dictionary = null;
						Version version = null;
						bool flag = false;
						try
						{
							OfficeProxy.GetConfigProperties(out dictionary, out version);
							flag = true;
						}
						catch (Exception ex)
						{
							if (MarketplaceUtilities.IsCriticalException(ex) || OfficeServiceUrls.configWebserviceProperties == null)
							{
								throw;
							}
							ULS.SendTraceTag(7354068U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "OfficeProxy config properties failed to refresh. The previously cached values will continue to be used. {0}", new object[] { ex.ToString() });
						}
						if (flag)
						{
							OfficeServiceUrls.configWebserviceProperties = dictionary;
							OfficeServiceUrls.serviceVersion = version;
							OfficeServiceUrls.lastConfigCheck = DateTime.Now;
						}
						else
						{
							OfficeServiceUrls.lastConfigCheck = DateTime.Now.AddHours(-2.0).AddMinutes(-50.0);
						}
						OfficeServiceUrls.serviceUrlChanged = false;
						OfficeProxySettings.Clean();
					}
				}
			}
		}

		// Token: 0x06012461 RID: 74849 RVA: 0x00703A98 File Offset: 0x00701C98
		private static bool IsConfigRefreshNecessary()
		{
			return OfficeServiceUrls.configWebserviceProperties == null || OfficeServiceUrls.serviceUrlChanged || OfficeProxySettings.IsDirty || DateTime.Now >= OfficeServiceUrls.lastConfigCheck.AddHours(3.0);
		}

		// Token: 0x06012462 RID: 74850 RVA: 0x00703ACE File Offset: 0x00701CCE
		private static string GetUrlFromProperty(string key)
		{
			return OfficeServiceUrls.GetWebserviceProperty(key);
		}

		// Token: 0x06012463 RID: 74851 RVA: 0x00703AD8 File Offset: 0x00701CD8
		private static string GetWebserviceProperty(string key)
		{
			string text = null;
			if (OfficeServiceUrls.ConfigWebserviceProperties.TryGetValue(key, out text))
			{
				return text;
			}
			return string.Empty;
		}

		// Token: 0x0400BDD0 RID: 48592
		private const string PurchaseRlid = "rlidMktplcPurchaseUXSecure15";

		// Token: 0x0400BDD1 RID: 48593
		private const string WriteReviewRlid = "rlidMktplcWriteReview15";

		// Token: 0x0400BDD2 RID: 48594
		private const string ShowReviewRlid = "rlidMktplcShowReviews15";

		// Token: 0x0400BDD3 RID: 48595
		private const string TakedownRlid = "rlidMktplcTakedown";

		// Token: 0x0400BDD4 RID: 48596
		private const string ReportAbuseRlid = "rlidMktplcReportSPApp";

		// Token: 0x0400BDD5 RID: 48597
		private const string FailedPaymentRlid = "rlidMktplcAppSubsDunning";

		// Token: 0x0400BDD6 RID: 48598
		private const string CancelSubscriptionRlid = "rlidMktplcCancelAppSubs";

		// Token: 0x0400BDD7 RID: 48599
		private const string OfficeDefaultServiceUrl = "https://officeclient.microsoft.com";

		// Token: 0x0400BDD8 RID: 48600
		private static Version serviceVersion;

		// Token: 0x0400BDD9 RID: 48601
		private static string serviceUrl = "https://officeclient.microsoft.com";

		// Token: 0x0400BDDA RID: 48602
		private static string config15ServerRelativeUrl = "configsp";

		// Token: 0x0400BDDB RID: 48603
		private static Dictionary<string, string> configWebserviceProperties;

		// Token: 0x0400BDDC RID: 48604
		private static ISPReaderWriterLock cacheLock = SPReaderWriterLock.Create("OfficeServiceUrlsCacheLock", ULSCat.msoulscat_WSS_AppMarketplace, 90000, LockRecursionPolicy.NoRecursion, -1);

		// Token: 0x0400BDDD RID: 48605
		private static DateTime lastConfigCheck = DateTime.Now;

		// Token: 0x0400BDDE RID: 48606
		private static bool serviceUrlChanged = false;
	}
}
