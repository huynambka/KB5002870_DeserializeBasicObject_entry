using System;
using System.Diagnostics;
using System.Net;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Search.Query;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class MultiGeoQueryExecutor : SpoQueryExecutor
{
	public override ResultTableCollection ExecuteQuery(SearchRequestConfig config)
	{
		if (config.RoutingConfig.EvaluationMode == SearchEvaluationMode.Canned)
		{
			return SpoQueryReponseParser.GetCannedResult();
		}
		ScenarioContext context = new ScenarioContext(config.RoutingConfig.EvaluationMode, config.RoutingConfig.OperationType, config.Telemetry.QuerySpSiteSubscriptionId, config.Telemetry.QueryClientType);
		Exception ex = null;
		AbstractReliabilityMonitor monitor = MonitorFactory.GetMonitor(ScenarioType.MultiGeoScenarioMonitor, context);
		Stopwatch stopwatch = new Stopwatch();
		try
		{
			stopwatch.Start();
			SubstrateSearchSpoQueryRequest request = new SubstrateSearchSpoQueryRequest(config, MultiGeoQueryBuilder.Build(config));
			HttpWebRequestExecutor httpWebRequestExecutor = new HttpWebRequestExecutor();
			HttpWebResponse httpWebResponse = httpWebRequestExecutor.ExecuteRequestWithHttpMonitor(request, AuthProviderFactory.GetAuthProvider(config.AuthMode, "SubstrateSearch-Internal.ReadWrite"), context, config.Telemetry);
			SubstrateExecutorHelper.ExtractHeaders(httpWebResponse, config.Telemetry);
			JObject val = HttpUtilities.ConvertToJObectAndDisposeResponse(httpWebResponse);
			SpoQueryExecutor.ExtractDetailedLatencies((JToken)(object)val, config.Telemetry);
			return SpoQueryExecutor.TryUnpackSharePointResponseOrThrowOnError(val, GetResponseParser(config), config.Telemetry);
		}
		catch (Exception ex2)
		{
			ex = ex2;
			SubstrateExecutorHelper.ReadExceptionResponseAndDispose(config, ex);
			throw Extensions.PreserveStackTrace(ex2);
		}
		finally
		{
			stopwatch.Stop();
			config.Telemetry.QueryEnd2EndLatency = stopwatch.ElapsedMilliseconds;
			if (ex == null)
			{
				monitor.Success(config.Telemetry);
			}
			else
			{
				monitor.Failure(config.Telemetry, ex);
			}
			monitor.LogEvent();
			config.Telemetry.WriteLog();
		}
	}
}
