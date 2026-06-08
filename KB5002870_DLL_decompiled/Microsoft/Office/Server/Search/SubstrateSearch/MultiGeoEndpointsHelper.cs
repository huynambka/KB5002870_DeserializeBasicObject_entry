using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal static class MultiGeoEndpointsHelper
{
	private static readonly LogContext LogContext = new LogContext("MultiGeoEndpointsHelper");

	internal static JArray GetMultiGeoEndpoints(SearchRequestConfig searchRequestConfig)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected O, but got Unknown
		List<MultiGeoEndpoint> list = TryGetMultiGeoEndpoints(searchRequestConfig);
		if (searchRequestConfig.DebugMode != DebugMode.TDSTesting && !UseCustomTargetEndpoints(searchRequestConfig))
		{
			ULS.SendTraceTag(33660958u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogContext.Format("Post processing tenant instance info.", new object[0]));
			list = PostProcessMultiGeoEndpoints(searchRequestConfig.QueryProperties, list);
		}
		foreach (MultiGeoEndpoint item in list)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("[{0}, {1}]", item.DataLocation, item.Endpoint);
			searchRequestConfig.Telemetry.TenantPortalsGeoLocationList.Add(item.DataLocation);
			ULS.SendTraceTag(25041093u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogContext.Format("Final Tenant Instance Info Entries : {0}.", new object[1] { stringBuilder.ToString() }));
		}
		searchRequestConfig.Telemetry.TenantPortalsGeoLocationCount = list.Count;
		return new JArray((object)((IEnumerable<MultiGeoEndpoint>)list).Select((Func<MultiGeoEndpoint, JObject>)((MultiGeoEndpoint endpoint) => new JObject(new object[3]
		{
			(object)new JProperty("GeoLocation", (object)endpoint.DataLocation),
			(object)new JProperty("Endpoint", (object)endpoint.Endpoint),
			(object)new JProperty("SourceId", (object)endpoint.SourceId)
		}))));
	}

	internal static List<MultiGeoEndpoint> PostProcessMultiGeoEndpoints(QueryProperties properties, List<MultiGeoEndpoint> geoEndpoints)
	{
		if (geoEndpoints == null)
		{
			throw new ArgumentNullException("geoEndpoints");
		}
		List<MultiGeoEndpoint> list = (from d in geoEndpoints
			group d by d.DataLocation into g
			select g.First()).ToList();
		UpdateEndpointsWithContextUri(properties, list);
		return list;
	}

	private static void UpdateEndpointsWithContextUri(QueryProperties properties, List<MultiGeoEndpoint> trimmedEndpoints)
	{
	}

	private static bool UseCustomTargetEndpoints(SearchRequestConfig searchRequestConfig)
	{
		if (KillSwitchControl.SubstrateSearchDisableCustomEndpointsInput)
		{
			return false;
		}
		if (searchRequestConfig.QueryProperties.ContainsKey("MultiGeoSearchConfiguration") && searchRequestConfig.QueryProperties["MultiGeoSearchConfiguration"] is string)
		{
			return !string.IsNullOrWhiteSpace((string)searchRequestConfig.QueryProperties["MultiGeoSearchConfiguration"]);
		}
		return false;
	}

	private static List<MultiGeoEndpoint> TryGetMultiGeoEndpoints(SearchRequestConfig searchRequestConfig)
	{
		bool flag = UseCustomTargetEndpoints(searchRequestConfig);
		if ((searchRequestConfig.DebugMode == DebugMode.DevboxTesting || searchRequestConfig.DebugMode == DebugMode.TDSTesting) && !flag)
		{
			return GetMultiGeoEndpointsForTesting(searchRequestConfig);
		}
		if (SPServiceContext.Current == (SPServiceContext)null)
		{
			throw new ArgumentNullException("spServiceContext");
		}
		if (SPServiceContext.Current.SiteSubscriptionId == (SPSiteSubscriptionIdentifier)null)
		{
			throw new ArgumentNullException("SiteSubscriptionId");
		}
		SPSiteSubscriptionIdentifier siteSubscriptionId = SPServiceContext.Current.SiteSubscriptionId;
		searchRequestConfig.Telemetry.QuerySpSiteSubscriptionId = SPSiteSubscriptionIdentifier.op_Implicit(siteSubscriptionId);
		List<MultiGeoEndpoint> list = new List<MultiGeoEndpoint>();
		if (flag)
		{
			list = GetMultiGeoEndpointsFromQueryProperties(searchRequestConfig.QueryProperties);
			searchRequestConfig.QueryProperties["MultiGeoSearchConfiguration"] = string.Empty;
		}
		else
		{
			list = GetMultiGeoEndpointsFromTenantInstanceInfo(SPSiteSubscriptionIdentifier.op_Implicit(SPServiceContext.Current.SiteSubscriptionId), searchRequestConfig.QueryProperties, searchRequestConfig.Telemetry);
		}
		return list;
	}

	private static List<MultiGeoEndpoint> GetMultiGeoEndpointsFromQueryProperties(QueryProperties properties)
	{
		object obj = properties["MultiGeoSearchConfiguration"];
		List<MultiGeoEndpoint> list = new List<MultiGeoEndpoint>();
		if (obj is string)
		{
			try
			{
				string text = (string)obj;
				ULS.SendTraceTag(33660959u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogContext.Format("<name>{0}</name>", new object[1] { text }));
				list = JsonConvert.DeserializeObject<List<MultiGeoEndpoint>>(text);
				List<string> list2 = new List<string>();
				foreach (MultiGeoEndpoint endpoint in list)
				{
					Predicate<string> match = (string x) => x.Equals(endpoint.DataLocation, StringComparison.OrdinalIgnoreCase);
					if (list2.FindIndex(match) != -1)
					{
						throw new NotSupportedException($"Duplicate data locations not supported. GeoLocation : {endpoint.DataLocation}");
					}
					list2.Add(endpoint.DataLocation);
				}
				properties["MultiGeoSearchConfiguration"] = "";
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(33660960u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, LogContext.FormatE("MalformedMultiGeoConfiguration", ex));
				throw new MalformedMultiGeoSearchConfigurationException("MultiGeoSearchConfiguration");
			}
		}
		return list;
	}

	private static List<MultiGeoEndpoint> GetMultiGeoEndpointsFromTenantInstanceInfo(Guid spSiteSubscriptionId, QueryProperties properties, LogEvent telemetry)
	{
		Stopwatch stopwatch = new Stopwatch();
		_ = properties.SourceId;
		bool flag = false;
		List<MultiGeoEndpoint> result = new List<MultiGeoEndpoint>();
		ScenarioContext context = new ScenarioContext(SearchEvaluationMode.None, SearchOperationType.Local, spSiteSubscriptionId, properties.ClientType);
		AbstractReliabilityMonitor monitor = MonitorFactory.GetMonitor(ScenarioType.TenantInstanceInfoMonitor, context);
		try
		{
			stopwatch.Start();
			ULS.SendTraceTag(25041095u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogContext.Format("3S Request : Request SPTenantInstanceInfo for SpSiteSubscriptionId : {0}", new object[1] { spSiteSubscriptionId.ToString() }));
			flag = true;
			return result;
		}
		catch (Exception ex)
		{
			string text = "Error getting the tenant instance info entries.";
			ULS.SendTraceTag(25041097u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, LogContext.Format("{0} : {1}.", new object[2] { text, ex.Message }));
			throw new TenantInstanceInfoLookupException(text, ex);
		}
		finally
		{
			stopwatch.Stop();
			telemetry.TenantPortalsFetchLatency = stopwatch.ElapsedMilliseconds;
			if (flag)
			{
				monitor.Success(telemetry);
			}
			else
			{
				monitor.Failure(telemetry, ErrorClassification.TenantInstanceInfoError);
			}
			monitor.LogEvent();
		}
	}

	private static List<MultiGeoEndpoint> GetMultiGeoEndpointsForTesting(SearchRequestConfig searchRequestConfig)
	{
		List<MultiGeoEndpoint> list = new List<MultiGeoEndpoint>();
		list.Add(new MultiGeoEndpoint("NAM", new Uri("https://microsoft.sharepoint.com/search"), searchRequestConfig.QueryProperties.SourceId));
		list.Add(new MultiGeoEndpoint("EUR", new Uri("https://microsoft.sharepointeu.com"), searchRequestConfig.QueryProperties.SourceId));
		list.Add(new MultiGeoEndpoint("APC", new Uri("https://microsoftapc.sharepoint.com"), searchRequestConfig.QueryProperties.SourceId));
		list.Add(new MultiGeoEndpoint("CAN", new Uri("https://microsoft.sharepoint-df.com"), searchRequestConfig.QueryProperties.SourceId));
		return list;
	}
}
