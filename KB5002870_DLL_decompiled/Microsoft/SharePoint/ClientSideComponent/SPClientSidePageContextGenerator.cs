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

namespace Microsoft.SharePoint.ClientSideComponent;

public class SPClientSidePageContextGenerator : IClientSidePageContextGenerator
{
	private const string ClientSideApplicationIdKey = "clientSideApplicationId";

	private const string ContextWebInfoKey = "contextWebInfo";

	private const string ComponentManifestsKey = "manifests";

	private const string LegacyPageContextKey = "spPageContextInfo";

	private const string ListKey = "list";

	private const string ListItemKey = "item";

	private const string PageKey = "page";

	private const string UserKey = "user";

	private const string WebKey = "web";

	private const string MonitoringServiceUrlKey = "mgmserviceurl";

	private const string ListItemPropertiesKey = "itemProperties";

	private const string TelemetryVolumeMonitoringServiceName = "completeness";

	private const string sitePageContentContext = "{{\r\n                \"DoesUserHaveEditPermission\" : {0},\r\n                \"Content\" : {1}\r\n            }}";

	private SPList list;

	private SPListItem listItem;

	private IDictionary<string, SPClientSideComponentManifest> webPartsManifests;

	public void Initialize(SPList list, SPListItem listItem)
	{
		this.list = list;
		this.listItem = listItem;
	}

	public void Initialize(SPList list, SPListItem listItem, IDictionary<string, SPClientSideComponentManifest> webPartsManifests)
	{
		Initialize(list, listItem);
		this.webPartsManifests = webPartsManifests;
	}

	public string GeneratePageContextJson(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, bool noRedirectionFlag = false, CultureInfo culture = null, string listItemSerializationOption = null, bool useDebugScript = false, SPClientSideComponentQueryResultCollection additionalManifests = null)
	{
		Dictionary<string, string> pageContext = GeneratePageContext(applicationManifest, manifests, noRedirectionFlag, culture, listItemSerializationOption, useDebugScript, additionalManifests);
		return PageContextToJson(pageContext);
	}

	private Dictionary<string, string> GeneratePageContext(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, bool noRedirectionFlag, CultureInfo culture, string listItemSerializationOption, bool useDebugScript, SPClientSideComponentQueryResultCollection additionalManifests = null)
	{
		if (applicationManifest != null && applicationManifest.PreloadOptions != null)
		{
			_ = applicationManifest.PreloadOptions.ShouldPreloadQuickLaunch;
		}
		if (applicationManifest != null && applicationManifest.PreloadOptions != null)
		{
			_ = applicationManifest.PreloadOptions.ShouldPreloadPerfData;
		}
		bool flag = true;
		Dictionary<string, string> dictionary = GeneratePageContext(applicationManifest, listItemSerializationOption);
		string componentManifestsString = SPClientSideJavaScriptGenerator.GetComponentManifestsString(applicationManifest, manifests, culture, useDebugScript, listItem, webPartsManifests, additionalManifests);
		dictionary.Add("manifests", componentManifestsString);
		if (flag)
		{
			SPRequestUsageEntry sPRequestUsageEntry = SPClientSideComponentMetricCollector.CollectPerformanceMonitorInfo();
			if (sPRequestUsageEntry != null)
			{
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				dictionary2.Add("IisLatency", sPRequestUsageEntry.IisLatency.ToString());
				dictionary2.Add("spRequestDuration", sPRequestUsageEntry.Duration.ToString(CultureInfo.InvariantCulture));
				dictionary2.Add("QueryCount", sPRequestUsageEntry.QueryCount.ToString(CultureInfo.InvariantCulture));
				dictionary2.Add("QueryDuration", sPRequestUsageEntry.QueryDurationSum.ToString(CultureInfo.InvariantCulture));
				dictionary2.Add("CPUDuration", sPRequestUsageEntry.CPUDuration.ToString(CultureInfo.InvariantCulture));
				dictionary2.Add("ClaimsAuthenticationTime", sPRequestUsageEntry.ClaimsAuthenticationTime.ToString(CultureInfo.InvariantCulture));
				dictionary2.Add("ClaimsAuthenticationTimeType", sPRequestUsageEntry.ClaimsAuthenticationTimeType.ToString());
				dictionary2.Add("Network-WindowScaleOption", sPRequestUsageEntry.WindowScaleOption.ToString(CultureInfo.InvariantCulture));
				dictionary2.Add("Network-PacketRetransmitCount", sPRequestUsageEntry.PacketRetransmitCount.ToString(CultureInfo.InvariantCulture));
				dictionary2.Add("Network-SmoothedRoundTripTime", sPRequestUsageEntry.SmoothedRoundTripTime.ToString(CultureInfo.InvariantCulture));
				dictionary.Add("perf", JsonUtility.SerializeToJson(dictionary2));
			}
		}
		return dictionary;
	}

	private Dictionary<string, string> GeneratePageContext(SPClientSideApplicationManifest pageManifest, string listItemSerializationOption)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		SPClientSideApplicationPreloadOptions preloadOptions = pageManifest.PreloadOptions;
		AddPreloadPropertiesInContextDict(dictionary, preloadOptions, listItemSerializationOption);
		dictionary.Add("clientSideApplicationId", "\"" + pageManifest.Id.ToString() + "\"");
		dictionary.Add("contextWebInfo", JsonUtility.SerializeToJson(SPWeb.GetContextWebInformation()));
		if (SPClientSideFrameworkFlights.IsCustomActionsInModernPageEnabled())
		{
			dictionary.Add("customActions", SPClientSideCustomActions.GetPageCustomActionsAsJson());
		}
		bool emitNavigationInfo = pageManifest != null && pageManifest.PreloadOptions != null && pageManifest.PreloadOptions.ShouldPreloadQuickLaunch;
		StringBuilder stringBuilder = new StringBuilder(6857);
		SPPageContextInfo.GetPageContextInfoJson(stringBuilder, includeODBSettings: false, emitNavigationInfo, -1);
		dictionary.Add("spPageContextInfo", stringBuilder.ToString());
		return dictionary;
	}

	private void AddPreloadPropertiesInContextDict(Dictionary<string, string> pageContext, SPClientSideApplicationPreloadOptions preloadOptions, string listItemSerializationOption)
	{
		SPWeb sPWeb = ((listItem != null) ? listItem.Web : ((SPContext.Current != null) ? SPContext.Current.Web : null));
		if (sPWeb == null)
		{
			return;
		}
		using (new SPMonitoredScope("SPClientSidePageManager.PreloadPropertiesInContextDict", 10u, new SPSqlQueryCounter()))
		{
			SPUser currentUser = sPWeb.CurrentUser;
			if (preloadOptions.ShouldPreloadUser && currentUser != null)
			{
				pageContext.Add("user", SerializeToODataJson(currentUser, sPWeb.Url));
			}
			if (preloadOptions.ShouldPreloadWeb)
			{
				pageContext.Add("web", SerializeToODataJson(sPWeb, sPWeb.Url));
			}
			if (preloadOptions.ShouldPreloadList && list != null)
			{
				pageContext.Add("list", SerializeToODataJson(list, sPWeb.Url));
			}
			if (!preloadOptions.ShouldPreloadItem || listItem == null)
			{
				return;
			}
			if (SPClientSideFrameworkFlights.IsClientSideAllFlightsEnabled() || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatListItemSerializationOption))
			{
				string options = ((!string.IsNullOrEmpty(listItemSerializationOption)) ? listItemSerializationOption : preloadOptions.PreloadListItemQueryOption);
				pageContext.Add("item", SerializeToODataJson(listItem, sPWeb.Url, options));
			}
			else
			{
				pageContext.Add("item", SerializeToODataJson(listItem, sPWeb.Url));
			}
			if (preloadOptions.PreloadListItemProperties != null)
			{
				Dictionary<string, string> properties = new Dictionary<string, string>();
				Array.ForEach(preloadOptions.PreloadListItemProperties, delegate(string propertyName)
				{
					if (listItem.Properties.ContainsKey(propertyName))
					{
						properties.Add(propertyName, listItem.Properties[propertyName].ToString());
					}
				});
				pageContext.Add("itemProperties", JsonUtility.SerializeToJson(properties));
			}
			SitePageContent sitePageContent = null;
			SitePageContentBuilder.TryBuildSitePageContent(listItem, out sitePageContent);
			string text = JsonConvert.SerializeObject((object)sitePageContent);
			text = (string.IsNullOrEmpty(text) ? "undefined" : text.Replace("<", "\\u003c").Replace(">", "\\u003e"));
			pageContext.Add("page", string.Format(CultureInfo.InvariantCulture, "{{\r\n                \"DoesUserHaveEditPermission\" : {0},\r\n                \"Content\" : {1}\r\n            }}", new object[2]
			{
				JsonUtility.SerializeToJson(listItem.DoesUserHavePermissions(SPBasePermissions.EditListItems)),
				text
			}));
		}
	}

	private static string SerializeToODataJson(object value, string currentWebUrl, string options = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (TextWriter writer = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			Uri baseUri = new Uri(SPUrlUtility.CombineUrl(currentWebUrl, "_api"));
			if (options != null)
			{
				ODataSerializationOptions oDataSerializationOptions = new ODataSerializationOptions();
				oDataSerializationOptions.Query = options;
				JsonUtility.SerializeToODataJson(value, ODataProtocolVersion.V4, baseUri, writer, oDataSerializationOptions);
			}
			else
			{
				JsonUtility.SerializeToODataJson(value, ODataProtocolVersion.V4, baseUri, writer);
			}
		}
		if (stringBuilder.Length != 0)
		{
			return stringBuilder.ToString().Replace("<", "\\u003c").Replace(">", "\\u003e");
		}
		return "undefined";
	}

	private string PageContextToJson(Dictionary<string, string> pageContext)
	{
		IEnumerable<string> values = pageContext.Select((KeyValuePair<string, string> d) => string.Format(CultureInfo.InvariantCulture, "\"{0}\" : {1}", new object[2] { d.Key, d.Value }));
		return "{ \r\n\r\n" + string.Join(",\r\n\r\n", values) + "\r\n}";
	}

	private string GetMicroServiceEndpointUrl()
	{
		try
		{
			List<string> serviceEndpointUrl = MicroServiceUtilities.GetServiceEndpointUrl("completeness");
			if (serviceEndpointUrl == null || serviceEndpointUrl.Count <= 0)
			{
				return string.Empty;
			}
			return serviceEndpointUrl[0];
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(25216658u, ULSCat.msoulscat_WSS_General, ex, "Failed to retrieve the Data Completeness Micorservice URL.");
			return string.Empty;
		}
	}
}
