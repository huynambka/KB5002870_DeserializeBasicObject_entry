using System.Net.Http;

namespace System.Web.Http.Tracing;

public interface ITraceWriter
{
	void Trace(HttpRequestMessage request, string category, TraceLevel level, Action<TraceRecord> traceAction);
}
