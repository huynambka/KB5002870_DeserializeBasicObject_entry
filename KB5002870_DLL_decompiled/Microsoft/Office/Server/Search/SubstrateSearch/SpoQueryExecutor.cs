using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.SubstrateSearch.RestModel;
using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal abstract class SpoQueryExecutor : IQueryExecutor
{
	internal const string SubstrateQueryApiScopes = "SubstrateSearch-Internal.ReadWrite";

	protected const string SubstrateQueryResponseToken = "SpoResponse";

	public abstract ResultTableCollection ExecuteQuery(SearchRequestConfig config);

	public IResponseParser GetResponseParser(SearchRequestConfig config)
	{
		return new SpoQueryReponseParser();
	}

	internal static ResultTableCollection TryUnpackSharePointResponseOrThrowOnError(JObject jResponse, IResponseParser parser, LogEvent telemetry)
	{
		ErrorDetails errorDetails = null;
		JToken val = ((JToken)jResponse).SelectToken("error");
		if (val != null)
		{
			SubstrateExecutorHelper.SanitzeErrorToken(val);
			errorDetails = SpoQueryReponseParser.ReadErrorToken(val);
			ULS.SendTraceTag(25700438u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "SpoQueryExecutor : Found non-empty error token.");
			telemetry.QueryDetailedErrorCode = errorDetails.Code;
			telemetry.QueryDetailedErrorLevel = errorDetails.Level.ToString();
			if (errorDetails != null && errorDetails.Level == ErrorLevel.Error)
			{
				throw new RemoteWorkflowException(errorDetails);
			}
		}
		return parser.MapResponse(((JToken)jResponse).SelectToken("SpoResponse"));
	}

	protected static void ExtractDetailedLatencies(JToken responseToken, LogEvent telemetry)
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
		if (!string.IsNullOrWhiteSpace(xapLatency.ComponentName) && string.Compare(xapLatency.ComponentName, "SpLatencyFromXap") == 0 && xapLatency.DownstreamLatencyMarkers != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append($"GEO={xapLatency.GeoName}");
			stringBuilder.Append($"#RDFX={xapLatency.LatencyMS}");
			foreach (LatencyMarker downstreamLatencyMarker in xapLatency.DownstreamLatencyMarkers)
			{
				if (string.Compare(downstreamLatencyMarker.ComponentName, "SpBackendDuration") == 0)
				{
					stringBuilder.Append($"#BD={downstreamLatencyMarker.LatencyMS}");
				}
				if (string.Compare(downstreamLatencyMarker.ComponentName, "SpClientServiceRequestDuration") == 0)
				{
					stringBuilder.Append($"#CSRD={downstreamLatencyMarker.LatencyMS}");
				}
				if (string.Compare(downstreamLatencyMarker.ComponentName, "SpElapsedTime") == 0)
				{
					stringBuilder.Append($"#ET={downstreamLatencyMarker.LatencyMS}");
				}
				if (string.Compare(downstreamLatencyMarker.ComponentName, "SpSearchFarmE2ELatency") == 0)
				{
					stringBuilder.Append($"#SF={downstreamLatencyMarker.LatencyMS}");
				}
			}
			stringBuilder.Append(string.Format("#H={0}", xapLatency.HttpStatusCode.HasValue ? xapLatency.HttpStatusCode.ToString() : "null"));
			return stringBuilder.ToString();
		}
		return string.Empty;
	}
}
