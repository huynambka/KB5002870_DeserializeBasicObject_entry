namespace Microsoft.Office.Server.Search.Monitoring;

internal class AggregatedDiagnosticsCounterDataBuffer : DataBuffer
{
	public string TenantId;

	public string CounterKey;

	public long TotalValue;

	public int NumEntries;
}
