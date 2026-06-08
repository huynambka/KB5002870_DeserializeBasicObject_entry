using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.REST;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal static class SearchEndpointsHelper
{
	private static readonly LogContext LogContext = new LogContext("SearchEndpointsHelper");

	public static IQueryConfigurationHelper QueryConfigurationHelper = new QueryConfigurationHelper();

	internal static JArray GetSearchFarmMultiGeoEndpoints(SearchRequestConfig searchRequestConfig)
	{
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected O, but got Unknown
		Stopwatch stopwatch = new Stopwatch();
		QueryConfiguration queryConfiguration;
		try
		{
			stopwatch.Start();
			if (searchRequestConfig.DebugMode == DebugMode.TDSTesting)
			{
				queryConfiguration = GetQueryConfigurationForTesting();
			}
			else
			{
				if (searchRequestConfig.SPSearchContext == null)
				{
					throw new NullSpSearchContextException("searchRequestConfig.SPSearchContext");
				}
				queryConfiguration = QueryConfigurationHelper.GetQueryConfigurationInternal(searchRequestConfig.SPSearchContext);
			}
		}
		finally
		{
			stopwatch.Stop();
			searchRequestConfig.Telemetry.TenantPortalsFetchLatency = stopwatch.ElapsedMilliseconds;
		}
		List<MultiGeoEndpoint> geoEndpoints = ValidateQueryConfigurationAndConvertToMultiGeoEndpoint(queryConfiguration, searchRequestConfig).ToList();
		geoEndpoints = PostProcessMultiGeoEndpoints(searchRequestConfig.QueryProperties, geoEndpoints);
		foreach (MultiGeoEndpoint item in geoEndpoints)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("[{0}, {1}, {2}, {3}, {4}, {5}, {6}]", item.DataLocation, item.Endpoint, item.SourceId, item.SearchFarmEndpoint, item.AfdEndpoint, item.SiteId, item.WebId);
			searchRequestConfig.Telemetry.TenantPortalsGeoLocationList.Add(item.DataLocation);
			ULS.SendTraceTag(35190178u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogContext.Format("Final Tenant Instance Info Entries : {0}.", new object[1] { stringBuilder.ToString() }));
		}
		searchRequestConfig.Telemetry.TenantPortalsGeoLocationCount = geoEndpoints.Count;
		return new JArray((object)((IEnumerable<MultiGeoEndpoint>)geoEndpoints).Select((Func<MultiGeoEndpoint, JObject>)((MultiGeoEndpoint endpoint) => new JObject(new object[7]
		{
			(object)new JProperty("GeoLocation", (object)endpoint.DataLocation),
			(object)new JProperty("Endpoint", (object)endpoint.Endpoint),
			(object)new JProperty("SourceId", (object)endpoint.SourceId),
			(object)new JProperty("SearchFarmEndpoint", (object)endpoint.SearchFarmEndpoint),
			(object)new JProperty("AfdEndpoint", (object)endpoint.AfdEndpoint),
			(object)new JProperty("SiteId", (object)endpoint.SiteId),
			(object)new JProperty("WebId", (object)endpoint.WebId)
		}))));
	}

	internal static List<MultiGeoEndpoint> PostProcessMultiGeoEndpoints(QueryProperties properties, List<MultiGeoEndpoint> geoEndpoints)
	{
		if (geoEndpoints == null)
		{
			throw new ArgumentNullException("geoEndpoints");
		}
		ULS.SendTraceTag(35190179u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogContext.Format("Post processing search endpoints info.", new object[0]));
		return (from d in geoEndpoints
			group d by d.DataLocation into g
			select g.First()).ToList();
	}

	internal static Uri TryGetContextUri(DebugMode debugMode, QueryProperties properties)
	{
		return null;
	}

	private static IEnumerable<MultiGeoEndpoint> ValidateQueryConfigurationAndConvertToMultiGeoEndpoint(QueryConfiguration queryConfiguration, SearchRequestConfig config)
	{
		if (queryConfiguration == null)
		{
			throw new InvalidQueryConfiguration("QueryConfiguration is null.");
		}
		if (queryConfiguration.QueryRoutingInfo == null)
		{
			throw new InvalidQueryConfiguration("QueryRoutingInfo is null.");
		}
		if (queryConfiguration.QueryRoutingInfo.SearchEndpoints == null)
		{
			throw new InvalidQueryConfiguration("SearchEndpoints is null.");
		}
		foreach (SearchEndpoints searchEndpoint in queryConfiguration.QueryRoutingInfo.SearchEndpoints)
		{
			if (string.IsNullOrWhiteSpace(searchEndpoint.Geolocation))
			{
				throw new InvalidQueryConfiguration("Geolocation");
			}
			if (searchEndpoint.QueryContext.PortalUrl == null)
			{
				throw new InvalidQueryConfiguration("QueryContext.PortalUrl");
			}
			if (string.IsNullOrWhiteSpace(searchEndpoint.QueryEndpoint))
			{
				throw new InvalidQueryConfiguration("QueryEndpoint");
			}
			if (string.IsNullOrWhiteSpace(searchEndpoint.AfdEndpoint))
			{
				throw new InvalidQueryConfiguration("AfdEndpoint");
			}
			if (searchEndpoint.QueryContext.SpSiteId == Guid.Empty)
			{
				throw new InvalidQueryConfiguration("SpSiteId");
			}
			if (searchEndpoint.QueryContext.SpWebId == Guid.Empty)
			{
				throw new InvalidQueryConfiguration("SpWebId");
			}
			yield return new MultiGeoEndpoint(searchEndpoint.Geolocation, searchEndpoint.QueryContext.PortalUrl, config.QueryProperties.SourceId.ToString(), searchEndpoint.QueryEndpoint, searchEndpoint.AfdEndpoint, searchEndpoint.QueryContext.SpSiteId, searchEndpoint.QueryContext.SpWebId);
		}
	}

	private static QueryConfiguration GetQueryConfigurationForTesting()
	{
		QueryConfiguration queryConfiguration = new QueryConfiguration();
		queryConfiguration.QueryContext = new QueryContext
		{
			PortalUrl = new Uri("https://microsoft.sharepoint.com/search"),
			SpSiteId = new Guid("704c37ca-123d-4d59-8841-bb8e5d4655a4"),
			SpWebId = new Guid("c189f20a-07c6-4e84-ad5d-a7d39c28c20c")
		};
		queryConfiguration.QueryRoutingInfo = new QueryRoutingInfo
		{
			SearchEndpoints = new List<SearchEndpoints>
			{
				new SearchEndpoints
				{
					AdminEndpoint = "https://msit-9409-sa.prod.sponlinesearch.com:443/api/chameleon",
					AfdEndpoint = "https://afd.prod.sponlinesearch.com:443/",
					QueryEndpoint = "https://msit-9409.prod.sponlinesearch.com:443/query/",
					Geolocation = "NAM",
					QueryContext = new QueryContext
					{
						PortalUrl = new Uri("https://microsoft.sharepoint.com/search"),
						SpSiteId = new Guid("704c37ca-123d-4d59-8841-bb8e5d4655a4"),
						SpWebId = new Guid("c189f20a-07c6-4e84-ad5d-a7d39c28c20c")
					}
				},
				new SearchEndpoints
				{
					AdminEndpoint = "https://spdf-9472-sa.prod.sponlinesearch.com:443/api/chameleon",
					AfdEndpoint = "https://afd.prod.sponlinesearch.com:443/",
					QueryEndpoint = "https://spdf-9472.prod.sponlinesearch.com:443/query/",
					Geolocation = "CAN",
					QueryContext = new QueryContext
					{
						PortalUrl = new Uri("https://microsoft.sharepoint-df.com/"),
						SpSiteId = new Guid("20ec8f3b-cb56-4a02-b158-eda14b2f4d7a"),
						SpWebId = new Guid("51804040-c347-41cc-a141-57c3bf5553f3")
					}
				},
				new SearchEndpoints
				{
					AdminEndpoint = "https://emeamsiteur-183015-sa.prod.sponlinesearch.com:443/api/chameleon",
					AfdEndpoint = "https://afd.prod.sponlinesearch.com:443/",
					QueryEndpoint = "https://emeamsiteur-183015.prod.sponlinesearch.com:443/query/",
					Geolocation = "EUR",
					QueryContext = new QueryContext
					{
						PortalUrl = new Uri("https://microsoft.sharepointeu.com/"),
						SpSiteId = new Guid("82b2c6af-6796-41cb-a9ce-292b8d294ca6"),
						SpWebId = new Guid("a9077a61-3b8d-4a9b-8357-a480da63681c")
					}
				},
				new SearchEndpoints
				{
					AdminEndpoint = "https://msitapac1-9464-sa.prod.sponlinesearch.com:443/api/chameleon",
					AfdEndpoint = "https://afd.prod.sponlinesearch.com:443/",
					QueryEndpoint = "https://msitapac1-9464.prod.sponlinesearch.com:443/query/",
					Geolocation = "APC",
					QueryContext = new QueryContext
					{
						PortalUrl = new Uri("https://microsoftapc.sharepoint.com/"),
						SpSiteId = new Guid("201ecede-eeba-4dd8-8729-1e21288e4549"),
						SpWebId = new Guid("7e026129-668d-4f3e-ba70-fd440540ccae")
					}
				}
			}
		};
		return queryConfiguration;
	}
}
