using System;
using System.Collections.Specialized;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;

namespace Microsoft.SharePoint
{
	// Token: 0x0200114B RID: 4427
	internal class PerformanceTracing
	{
		// Token: 0x0600B194 RID: 45460 RVA: 0x00479F73 File Offset: 0x00478173
		public static void SetResponseHeaderTraceKey(NameValueCollection responseHeaders, Atom key)
		{
			responseHeaders["SP-CachedPerformanceTraceKey"] = key.ToBase64();
		}

		// Token: 0x0600B195 RID: 45461 RVA: 0x00479F88 File Offset: 0x00478188
		public static ThreadTracer CreateThreadTracerFromRequestHeaders(NameValueCollection headers)
		{
			ThreadTracer.Config config = PerformanceTracing.CreateConfigFromRequestHeaders(headers);
			if (config == null)
			{
				return null;
			}
			return ThreadTracer.CreateIfNotExists(config);
		}

		// Token: 0x0600B196 RID: 45462 RVA: 0x00479FA8 File Offset: 0x004781A8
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
			ulong num = 0UL;
			string text2 = headers["SP-PerformanceTraceThreshold"];
			if (!string.IsNullOrEmpty(text2))
			{
				ulong.TryParse(text2, out num);
			}
			return new ThreadTracer.Config(true, performanceTraceType, num);
		}

		// Token: 0x040065B2 RID: 26034
		private const string TraceTypeHeaderName = "SP-PerformanceTraceType";

		// Token: 0x040065B3 RID: 26035
		private const string TraceThresholdHeaderName = "SP-PerformanceTraceThreshold";

		// Token: 0x040065B4 RID: 26036
		private const string TraceKeyHeaderName = "SP-CachedPerformanceTraceKey";
	}
}
