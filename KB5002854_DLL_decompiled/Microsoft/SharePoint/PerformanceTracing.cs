using System;
using System.Collections.Specialized;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;

namespace Microsoft.SharePoint;

internal class PerformanceTracing
{
	private const string TraceTypeHeaderName = "SP-PerformanceTraceType";

	private const string TraceThresholdHeaderName = "SP-PerformanceTraceThreshold";

	private const string TraceKeyHeaderName = "SP-CachedPerformanceTraceKey";

	public static void SetResponseHeaderTraceKey(NameValueCollection responseHeaders, Atom key)
	{
		responseHeaders["SP-CachedPerformanceTraceKey"] = key.ToBase64();
	}

	public static ThreadTracer CreateThreadTracerFromRequestHeaders(NameValueCollection headers)
	{
		ThreadTracer.Config config = CreateConfigFromRequestHeaders(headers);
		if (config == null)
		{
			return null;
		}
		return ThreadTracer.CreateIfNotExists(config);
	}

	public static ThreadTracer.Config CreateConfigFromRequestHeaders(NameValueCollection headers)
	{
		string text = headers["SP-PerformanceTraceType"];
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		PerformanceTraceType performanceTraceType;
		if (text.Equals("Timeline", StringComparison.OrdinalIgnoreCase))
		{
			performanceTraceType = PerformanceTraceType.Timeline;
		}
		else
		{
			if (!text.Equals("Aggregated", StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			performanceTraceType = PerformanceTraceType.Aggregated;
		}
		ulong result = 0uL;
		string text2 = headers["SP-PerformanceTraceThreshold"];
		if (!string.IsNullOrEmpty(text2))
		{
			ulong.TryParse(text2, out result);
		}
		return new ThreadTracer.Config(isTracingEnabled: true, performanceTraceType, result);
	}
}
