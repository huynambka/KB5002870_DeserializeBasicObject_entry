using Microsoft.AnalysisServices.Streaming.Diagnostics;

namespace Microsoft.AnalysisServices.Streaming.Callbacks;

public delegate void LogMessageDelegate(uint tagId, TraceLevel traceLevel, string messageFormat, params object[] formatParameters);
