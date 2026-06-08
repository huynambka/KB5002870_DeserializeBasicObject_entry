using System;
using System.Diagnostics;
using System.Net;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.SubstrateSearch.RestModel;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class SubstrateSearchQueryExecutor : IQueryExecutor
{
	private const string SubstrateQueryApiScopes = "SubstrateSearch-Internal.ReadWrite";

	public IResponseParser GetResponseParser(SearchRequestConfig config)
	{
		return new SubstrateSearchResponseParser(config);
	}

	public ResultTableCollection ExecuteQuery(SearchRequestConfig config)
	{
		ScenarioContext scenarioContext = new ScenarioContext(config.RoutingConfig.EvaluationMode, config.RoutingConfig.OperationType, config.Telemetry.QuerySpSiteSubscriptionId, config.Telemetry.QueryClientType);
		Exception ex = null;
		AbstractReliabilityMonitor monitor = GetMonitor(scenarioContext);
		Stopwatch stopwatch = new Stopwatch();
		try
		{
			stopwatch.Start();
			AbstractSubstrateSearchRequest searchRequest = GetSearchRequest(config);
			HttpWebRequestExecutor httpWebRequestExecutor = new HttpWebRequestExecutor();
			HttpWebResponse httpWebResponse = httpWebRequestExecutor.ExecuteRequestWithHttpMonitor(searchRequest, AuthProviderFactory.GetAuthProvider(config.AuthMode, "SubstrateSearch-Internal.ReadWrite"), scenarioContext, config.Telemetry);
			SubstrateExecutorHelper.ExtractHeaders(httpWebResponse, config.Telemetry);
			JObject val = HttpUtilities.ConvertToJObectAndDisposeResponse(httpWebResponse);
			ExtractDetailedLatencies((JToken)(object)val, config.Telemetry);
			return TryUnpackResponseOrThrowOnError(val, GetResponseParser(config), config.Telemetry);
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

	internal static ResultTableCollection TryUnpackResponseOrThrowOnError(JObject jsonResponse, IResponseParser parser, LogEvent telemetry)
	{
		JToken val = ((JToken)jsonResponse).SelectToken("error");
		if (val != null)
		{
			ULS.SendTraceTag(25211155u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "SubstrateSearchQueryExecutor: Found non-empty error token. <name>{0}</name>", ((object)val).ToString());
			ErrorDetails errorDetails = SubstrateSearchResponseParser.ReadErrorToken(val);
			telemetry.QueryDetailedErrorToken = ((object)val).ToString();
			telemetry.QueryDetailedErrorCode = errorDetails.Code;
			telemetry.QueryDetailedErrorLevel = errorDetails.Level.ToString();
			if (errorDetails != null && errorDetails.Level == ErrorLevel.Error)
			{
				throw new RemoteWorkflowException(errorDetails);
			}
		}
		return parser.MapResponse(((JToken)jsonResponse).Root);
	}

	private static AbstractReliabilityMonitor GetMonitor(ScenarioContext scenarioContext)
	{
		return MonitorFactory.GetMonitor((scenarioContext.SearchOperationType == SearchOperationType.UnifiedOneDriveSearch) ? ScenarioType.SubstrateSearchScenarioMonitor : ScenarioType.SpHomeSearchScenarioMonitor, scenarioContext);
	}

	private static AbstractSubstrateSearchRequest GetSearchRequest(SearchRequestConfig config)
	{
		if (config.RoutingConfig.OperationType != SearchOperationType.UnifiedOneDriveSearch)
		{
			return new SpHomeSearchRequest(config);
		}
		return new OdbSearchRequest(config);
	}

	private static void ExtractDetailedLatencies(JToken responseToken, LogEvent telemetry)
	{
	}
}
