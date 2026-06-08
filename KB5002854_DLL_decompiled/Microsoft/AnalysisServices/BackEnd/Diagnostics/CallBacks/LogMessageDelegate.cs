namespace Microsoft.AnalysisServices.BackEnd.Diagnostics.CallBacks;

public delegate void LogMessageDelegate(uint tagId, TraceLevel traceLevel, string messageFormat, params object[] formatParameters);
