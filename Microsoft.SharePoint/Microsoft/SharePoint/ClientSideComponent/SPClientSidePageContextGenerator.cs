using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal.SitePages;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010A3 RID: 4259
	public class SPClientSidePageContextGenerator : IClientSidePageContextGenerator
	{
		// Token: 0x0600ABFE RID: 44030 RVA: 0x0045359E File Offset: 0x0045179E
		public void Initialize(SPList list, SPListItem listItem)
		{
			this.list = list;
			this.listItem = listItem;
		}

		// Token: 0x0600ABFF RID: 44031 RVA: 0x004535AE File Offset: 0x004517AE
		public void Initialize(SPList list, SPListItem listItem, IDictionary<string, SPClientSideComponentManifest> webPartsManifests)
		{
			this.Initialize(list, listItem);
			this.webPartsManifests = webPartsManifests;
		}

		// Token: 0x0600AC00 RID: 44032 RVA: 0x004535C0 File Offset: 0x004517C0
		public string GeneratePageContextJson(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, bool noRedirectionFlag = false, CultureInfo culture = null, string listItemSerializationOption = null, bool useDebugScript = false, SPClientSideComponentQueryResultCollection additionalManifests = null)
		{
			Dictionary<string, string> dictionary = this.GeneratePageContext(applicationManifest, manifests, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript, additionalManifests);
			return this.PageContextToJson(dictionary);
		}

		// Token: 0x0600AC01 RID: 44033 RVA: 0x004535E8 File Offset: 0x004517E8
		private Dictionary<string, string> GeneratePageContext(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, bool noRedirectionFlag, CultureInfo culture, string listItemSerializationOption, bool useDebugScript, SPClientSideComponentQueryResultCollection additionalManifests = null)
		{
			if (applicationManifest != null && applicationManifest.PreloadOptions != null)
			{
				bool shouldPreloadQuickLaunch = applicationManifest.PreloadOptions.ShouldPreloadQuickLaunch;
			}
			if (applicationManifest != null && applicationManifest.PreloadOptions != null)
			{
				bool shouldPreloadPerfData = applicationManifest.PreloadOptions.ShouldPreloadPerfData;
			}
			bool flag = true;
			Dictionary<string, string> dictionary = this.GeneratePageContext(applicationManifest, listItemSerializationOption);
			string componentManifestsString = SPClientSideJavaScriptGenerator.GetComponentManifestsString(applicationManifest, manifests, culture, useDebugScript, this.listItem, this.webPartsManifests, additionalManifests);
			dictionary.Add("manifests", componentManifestsString);
			if (flag)
			{
				SPRequestUsageEntry sprequestUsageEntry = SPClientSideComponentMetricCollector.CollectPerformanceMonitorInfo();
				if (sprequestUsageEntry != null)
				{
					dictionary.Add("perf", JsonUtility.SerializeToJson(new Dictionary<string, string>
					{
						{
							"IisLatency",
							sprequestUsageEntry.IisLatency.ToString()
						},
						{
							"spRequestDuration",
							sprequestUsageEntry.Duration.ToString(CultureInfo.InvariantCulture)
						},
						{
							"QueryCount",
							sprequestUsageEntry.QueryCount.ToString(CultureInfo.InvariantCulture)
						},
						{
							"QueryDuration",
							sprequestUsageEntry.QueryDurationSum.ToString(CultureInfo.InvariantCulture)
						},
						{
							"CPUDuration",
							sprequestUsageEntry.CPUDuration.ToString(CultureInfo.InvariantCulture)
						},
						{
							"ClaimsAuthenticationTime",
							sprequestUsageEntry.ClaimsAuthenticationTime.ToString(CultureInfo.InvariantCulture)
						},
						{
							"ClaimsAuthenticationTimeType",
							sprequestUsageEntry.ClaimsAuthenticationTimeType.ToString()
						},
						{
							"Network-WindowScaleOption",
							sprequestUsageEntry.WindowScaleOption.ToString(CultureInfo.InvariantCulture)
						},
						{
							"Network-PacketRetransmitCount",
							sprequestUsageEntry.PacketRetransmitCount.ToString(CultureInfo.InvariantCulture)
						},
						{
							"Network-SmoothedRoundTripTime",
							sprequestUsageEntry.SmoothedRoundTripTime.ToString(CultureInfo.InvariantCulture)
						}
					}));
				}
			}
			return dictionary;
		}

		// Token: 0x0600AC02 RID: 44034 RVA: 0x004537BC File Offset: 0x004519BC
		private Dictionary<string, string> GeneratePageContext(SPClientSideApplicationManifest pageManifest, string listItemSerializationOption)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			SPClientSideApplicationPreloadOptions preloadOptions = pageManifest.PreloadOptions;
			this.AddPreloadPropertiesInContextDict(dictionary, preloadOptions, listItemSerializationOption);
			dictionary.Add("clientSideApplicationId", "\"" + pageManifest.Id.ToString() + "\"");
			dictionary.Add("contextWebInfo", JsonUtility.SerializeToJson(SPWeb.GetContextWebInformation()));
			if (SPClientSideFrameworkFlights.IsCustomActionsInModernPageEnabled())
			{
				dictionary.Add("customActions", SPClientSideCustomActions.GetPageCustomActionsAsJson());
			}
			bool flag = pageManifest != null && pageManifest.PreloadOptions != null && pageManifest.PreloadOptions.ShouldPreloadQuickLaunch;
			StringBuilder stringBuilder = new StringBuilder(6857);
			SPPageContextInfo.GetPageContextInfoJson(stringBuilder, false, flag, -1);
			dictionary.Add("spPageContextInfo", stringBuilder.ToString());
			return dictionary;
		}

		// Token: 0x0600AC03 RID: 44035 RVA: 0x004538C8 File Offset: 0x00451AC8
		private void AddPreloadPropertiesInContextDict(Dictionary<string, string> pageContext, SPClientSideApplicationPreloadOptions preloadOptions, string listItemSerializationOption)
		{
			SPWeb spweb = ((this.listItem != null) ? this.listItem.Web : ((SPContext.Current != null) ? SPContext.Current.Web : null));
			if (spweb == null)
			{
				return;
			}
			using (new SPMonitoredScope("SPClientSidePageManager.PreloadPropertiesInContextDict", 10U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter()
			}))
			{
				SPUser currentUser = spweb.CurrentUser;
				if (preloadOptions.ShouldPreloadUser && currentUser != null)
				{
					pageContext.Add("user", SPClientSidePageContextGenerator.SerializeToODataJson(currentUser, spweb.Url, null));
				}
				if (preloadOptions.ShouldPreloadWeb)
				{
					pageContext.Add("web", SPClientSidePageContextGenerator.SerializeToODataJson(spweb, spweb.Url, null));
				}
				if (preloadOptions.ShouldPreloadList && this.list != null)
				{
					pageContext.Add("list", SPClientSidePageContextGenerator.SerializeToODataJson(this.list, spweb.Url, null));
				}
				if (preloadOptions.ShouldPreloadItem && this.listItem != null)
				{
					if (SPClientSideFrameworkFlights.IsClientSideAllFlightsEnabled() || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatListItemSerializationOption))
					{
						string text = ((!string.IsNullOrEmpty(listItemSerializationOption)) ? listItemSerializationOption : preloadOptions.PreloadListItemQueryOption);
						pageContext.Add("item", SPClientSidePageContextGenerator.SerializeToODataJson(this.listItem, spweb.Url, text));
					}
					else
					{
						pageContext.Add("item", SPClientSidePageContextGenerator.SerializeToODataJson(this.listItem, spweb.Url, null));
					}
					if (preloadOptions.PreloadListItemProperties != null)
					{
						Dictionary<string, string> properties = new Dictionary<string, string>();
						Array.ForEach<string>(preloadOptions.PreloadListItemProperties, delegate(string propertyName)
						{
							if (this.listItem.Properties.ContainsKey(propertyName))
							{
								properties.Add(propertyName, this.listItem.Properties[propertyName].ToString());
							}
						});
						pageContext.Add("itemProperties", JsonUtility.SerializeToJson(properties));
					}
					SitePageContent sitePageContent = null;
					SitePageContentBuilder.TryBuildSitePageContent(this.listItem, out sitePageContent);
					string text2 = JsonConvert.SerializeObject(sitePageContent);
					text2 = (string.IsNullOrEmpty(text2) ? "undefined" : text2.Replace("<", "\\u003c").Replace(">", "\\u003e"));
					pageContext.Add("page", string.Format(CultureInfo.InvariantCulture, "{{\r\n                \"DoesUserHaveEditPermission\" : {0},\r\n                \"Content\" : {1}\r\n            }}", new object[]
					{
						JsonUtility.SerializeToJson(this.listItem.DoesUserHavePermissions(SPBasePermissions.EditListItems)),
						text2
					}));
				}
			}
		}

		// Token: 0x0600AC04 RID: 44036 RVA: 0x00453B24 File Offset: 0x00451D24
		private static string SerializeToODataJson(object value, string currentWebUrl, string options = null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (TextWriter textWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
			{
				Uri uri = new Uri(SPUrlUtility.CombineUrl(currentWebUrl, "_api"));
				if (options != null)
				{
					JsonUtility.SerializeToODataJson(value, ODataProtocolVersion.V4, uri, textWriter, new ODataSerializationOptions
					{
						Query = options
					});
				}
				else
				{
					JsonUtility.SerializeToODataJson(value, ODataProtocolVersion.V4, uri, textWriter);
				}
			}
			if (stringBuilder.Length != 0)
			{
				return stringBuilder.ToString().Replace("<", "\\u003c").Replace(">", "\\u003e");
			}
			return "undefined";
		}

		// Token: 0x0600AC05 RID: 44037 RVA: 0x00453C00 File Offset: 0x00451E00
		private string PageContextToJson(Dictionary<string, string> pageContext)
		{
			IEnumerable<string> enumerable = pageContext.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> d) => string.Format(CultureInfo.InvariantCulture, "\"{0}\" : {1}", new object[] { d.Key, d.Value }));
			return "{ \r\n\r\n" + string.Join(",\r\n\r\n", enumerable) + "\r\n}";
		}

		// Token: 0x0600AC06 RID: 44038 RVA: 0x00453C4C File Offset: 0x00451E4C
		private string GetMicroServiceEndpointUrl()
		{
			string text;
			try
			{
				List<string> serviceEndpointUrl = Microsoft.SharePoint.MicroService.MicroServiceUtilities.GetServiceEndpointUrl("completeness");
				if (serviceEndpointUrl == null || serviceEndpointUrl.Count <= 0)
				{
					text = string.Empty;
				}
				else
				{
					text = serviceEndpointUrl[0];
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(25216658U, ULSCat.msoulscat_WSS_General, ex, "Failed to retrieve the Data Completeness Micorservice URL.", new object[0]);
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x040062B6 RID: 25270
		private const string ClientSideApplicationIdKey = "clientSideApplicationId";

		// Token: 0x040062B7 RID: 25271
		private const string ContextWebInfoKey = "contextWebInfo";

		// Token: 0x040062B8 RID: 25272
		private const string ComponentManifestsKey = "manifests";

		// Token: 0x040062B9 RID: 25273
		private const string LegacyPageContextKey = "spPageContextInfo";

		// Token: 0x040062BA RID: 25274
		private const string ListKey = "list";

		// Token: 0x040062BB RID: 25275
		private const string ListItemKey = "item";

		// Token: 0x040062BC RID: 25276
		private const string PageKey = "page";

		// Token: 0x040062BD RID: 25277
		private const string UserKey = "user";

		// Token: 0x040062BE RID: 25278
		private const string WebKey = "web";

		// Token: 0x040062BF RID: 25279
		private const string MonitoringServiceUrlKey = "mgmserviceurl";

		// Token: 0x040062C0 RID: 25280
		private const string ListItemPropertiesKey = "itemProperties";

		// Token: 0x040062C1 RID: 25281
		private const string TelemetryVolumeMonitoringServiceName = "completeness";

		// Token: 0x040062C2 RID: 25282
		private const string sitePageContentContext = "{{\r\n                \"DoesUserHaveEditPermission\" : {0},\r\n                \"Content\" : {1}\r\n            }}";

		// Token: 0x040062C3 RID: 25283
		private SPList list;

		// Token: 0x040062C4 RID: 25284
		private SPListItem listItem;

		// Token: 0x040062C5 RID: 25285
		private IDictionary<string, SPClientSideComponentManifest> webPartsManifests;
	}
}
