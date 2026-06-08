using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal static class SubstrateClient
{
	private static readonly LogContext LogContext = new LogContext("SubstrateClient");

	public static SubstrateResponse EvaluateRoutingAndExecuteRemoteQuery(QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context, DebugMode debugMode = DebugMode.None)
	{
		return SearchController.TryExecuteSearch(EvaluateRoutingRequirement(properties, snapshot, context));
	}

	public static IEnumerable<SearchRequestConfig> EvaluateRoutingRequirement(QueryProperties properties, VariantConfigurationSnapshot snapshot, SPContext context, DebugMode debugMode = DebugMode.None)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		try
		{
			List<IRoutingSelector> routingSelectors = SearchController.GetRoutingSelectors();
			List<SearchRequestConfig> list = new List<SearchRequestConfig>();
			SPSearchContext spSearchContext = null;
			try
			{
				spSearchContext = new SPSearchContext();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35678286u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogContext.Format("Failed to initialize SPSearchContext. {0}.", new object[1] { ex.Message }));
			}
			foreach (IRoutingSelector item in routingSelectors)
			{
				RoutingConfig route = item.GetRoute(properties, snapshot, context);
				if (route.IsActive)
				{
					list.Add(new SearchRequestConfig((QueryProperties)properties.Clone(), snapshot, route, DebugMode.None, context.GetLoginName(), spSearchContext));
				}
			}
			return list;
		}
		finally
		{
			stopwatch.Stop();
			ULS.SendTraceTag(35190174u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, LogContext.Format("RouteEvaluation Completed. {0}ms.", new object[1] { stopwatch.ElapsedMilliseconds }));
		}
	}
}
