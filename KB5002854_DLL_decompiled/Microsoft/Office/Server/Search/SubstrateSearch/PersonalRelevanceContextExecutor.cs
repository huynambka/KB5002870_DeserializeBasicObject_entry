using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.SubstrateSearch.RestModel;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class PersonalRelevanceContextExecutor : IQueryExecutor
{
	public IResponseParser GetResponseParser(SearchRequestConfig config)
	{
		return new PersonalRelevanceContextResponseParser();
	}

	public ResultTableCollection ExecuteQuery(SearchRequestConfig config)
	{
		ScenarioContext context = new ScenarioContext(config.RoutingConfig.EvaluationMode, config.RoutingConfig.OperationType, config.Telemetry.QuerySpSiteSubscriptionId, config.Telemetry.QueryClientType);
		Exception ex = null;
		AbstractReliabilityMonitor monitor = MonitorFactory.GetMonitor(ScenarioType.PersonalRelevanceContextScenarioMonitor, context);
		Stopwatch stopwatch = new Stopwatch();
		try
		{
			stopwatch.Start();
			if (!KillSwitchControl.SubstrateSearchUserModeDetection && config.UserMode != UserMode.Regular)
			{
				return PersonalRelevanceContextResponseParser.GetNotSupportedResponseWithStatus();
			}
			SubstrateSearchSpoQueryRequest request = new SubstrateSearchSpoQueryRequest(config, PersonalRelevanceContextQueryBuilder.Build(config));
			HttpWebRequestExecutor httpWebRequestExecutor = new HttpWebRequestExecutor();
			HttpWebResponse httpWebResponse = httpWebRequestExecutor.ExecuteRequestWithHttpMonitor(request, AuthProviderFactory.GetAuthProvider(config.AuthMode, "SubstrateSearch-Internal.ReadWrite"), context, config.Telemetry);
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

	private static void ExtractDetailedLatencies(JToken responseToken, LogEvent telemetry)
	{
		if (responseToken == null || KillSwitchControl.SubstrateSearchDiagnosticsExtraction)
		{
			return;
		}
		JToken val = responseToken.SelectToken("Diagnostics");
		if (val == null)
		{
			return;
		}
		Microsoft.Office.Server.Search.SubstrateSearch.RestModel.Diagnostics diagnostics = val.ToObject<Microsoft.Office.Server.Search.SubstrateSearch.RestModel.Diagnostics>();
		if (diagnostics == null || diagnostics.Latencies == null)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (LatencyMarker latency in diagnostics.Latencies)
		{
			if (latency == null || string.IsNullOrWhiteSpace(latency.ComponentName) || string.Compare(latency.ComponentName, "XapEndToEndLatency") != 0)
			{
				continue;
			}
			try
			{
				telemetry.MultiGeoXapEnd2EndLatency = Convert.ToInt32(latency.LatencyMS);
			}
			catch (OverflowException)
			{
				telemetry.MultiGeoXapEnd2EndLatency = 0;
			}
			if (latency.DownstreamLatencyMarkers == null)
			{
				continue;
			}
			foreach (LatencyMarker downstreamLatencyMarker in latency.DownstreamLatencyMarkers)
			{
				string text = ExtractLatenciesFromInnerXapMarker(downstreamLatencyMarker);
				if (!string.IsNullOrWhiteSpace(text))
				{
					list.Add(text);
				}
			}
		}
		string multiGeoSpoLatencies = string.Join("-", list);
		telemetry.MultiGeoSpoLatencies = multiGeoSpoLatencies;
	}

	private static string ExtractLatenciesFromInnerXapMarker(LatencyMarker xapLatency)
	{
		if (!string.IsNullOrWhiteSpace(xapLatency.ComponentName))
		{
			return string.Format("C={0}#L={1}#H={2}", xapLatency.ComponentName, xapLatency.LatencyMS, xapLatency.HttpStatusCode.HasValue ? xapLatency.HttpStatusCode.ToString() : "null");
		}
		return string.Empty;
	}

	private static ResultTableCollection TryUnpackResponseOrThrowOnError(JObject jResponse, IResponseParser parser, LogEvent telemetry)
	{
		JToken val = ((JToken)jResponse).SelectToken("error");
		if (val != null)
		{
			SubstrateExecutorHelper.SanitzeErrorToken(val);
			ErrorDetails errorDetails = SpoQueryReponseParser.ReadErrorToken(val);
			ULS.SendTraceTag(34919010u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "PersonalRelevanceContextExecutor : Found non-empty error token.");
			if (string.Compare(errorDetails.Code, "PersonalRelevanceError", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(errorDetails.Code, "PersonalRelevanceRequestError", StringComparison.OrdinalIgnoreCase) == 0)
			{
				ULS.SendTraceTag(34919011u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "PersonalRelevanceContextExecutor : Error/Warning Token - <name>{0}</name>", ((object)val).ToString());
				telemetry.QueryDetailedErrorToken = ((object)val).ToString();
			}
			telemetry.QueryDetailedErrorCode = errorDetails.Code;
			telemetry.QueryDetailedErrorLevel = errorDetails.Level.ToString();
			if (errorDetails != null && errorDetails.Level == ErrorLevel.Error)
			{
				throw new RemoteWorkflowException(errorDetails);
			}
		}
		return parser.MapResponse((JToken)(object)jResponse);
	}
}
