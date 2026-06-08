namespace Microsoft.Office.Server.Search.Query.Throttling;

internal enum ThrottlingGateType
{
	Latency,
	CpuQueryProcessing,
	CpuIndex,
	Load
}
