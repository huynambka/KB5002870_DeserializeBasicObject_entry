namespace Microsoft.Office.Server.Search.Query;

internal enum CallAndProbeState
{
	NotYetRun,
	Running,
	Suceeded,
	Failed,
	Timeout,
	LongTimeout
}
