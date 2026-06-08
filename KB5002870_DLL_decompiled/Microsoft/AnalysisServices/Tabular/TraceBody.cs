using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices.Tabular;

internal class TraceBody : TraceBody
{
	public TraceEventCollection events = new TraceEventCollection();

	public TraceBody(Trace trace)
		: base((Trace)(object)trace)
	{
	}
}
