using Microsoft.AnalysisServices.Streaming.Callbacks;

namespace Microsoft.AnalysisServices.Streaming.Interop;

internal interface ICallbacks
{
	CloneDatabase CloneDatabase { get; }

	LoadDatabase LoadDatabase { get; }
}
