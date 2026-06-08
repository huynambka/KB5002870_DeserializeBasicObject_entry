using System;
using System.Diagnostics;
using System.Net;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Search.Query;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class TenantShardSearchQueryExecutor : SpoQueryExecutor
{
	public override ResultTableCollection ExecuteQuery(SearchRequestConfig config)
	{
		ScenarioContext context = new ScenarioContext(config.RoutingConfig.EvaluationMode, config.RoutingConfig.OperationType, config.Telemetry.QuerySpSiteSubscriptionId, config.Telemetry.QueryClientType);
		Exception ex = null;
		AbstractReliabilityMonitor monitor = MonitorFactory.GetMonitor(ScenarioType.TenantShardSearchScenarioMonitor, context);
		Stopwatch stopwatch = new Stopwatch();
		try
		{
			stopwatch.Start();
			TenantShardSearchRequest request = new TenantShardSearchRequest(config);
			HttpWebRequestExecutor httpWebRequestExecutor = new HttpWebRequestExecutor();
			HttpWebResponse httpWebResponse = httpWebRequestExecutor.ExecuteRequestWithHttpMonitor(request, AuthProviderFactory.GetAuthProvider(config.AuthMode, "SubstrateSearch-Internal.ReadWrite"), context, config.Telemetry);
			SubstrateExecutorHelper.ExtractHeaders(httpWebResponse, config.Telemetry);
			JObject val = HttpUtilities.ConvertToJObectAndDisposeResponse(httpWebResponse);
			SpoQueryExecutor.ExtractDetailedLatencies((JToken)(object)val, config.Telemetry);
			try
			{
				return SpoQueryExecutor.TryUnpackSharePointResponseOrThrowOnError(val, GetResponseParser(config), config.Telemetry);
			}
			catch (ResponseMapperUnableToParseResponseException)
			{
				if (config.RoutingConfig.EvaluationMode.IsEcho())
				{
					return SpoQueryReponseParser.GetCannedResult();
				}
				throw;
			}
		}
		catch (Exception ex3)
		{
			ex = ex3;
			SubstrateExecutorHelper.ReadExceptionResponseAndDispose(config, ex);
			throw Extensions.PreserveStackTrace(ex3);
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
