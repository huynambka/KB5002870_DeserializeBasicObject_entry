namespace Microsoft.Office.Server.Search.Monitoring;

internal class AggregatedIndexLookupQueryLatencyDataBuffer : DataBuffer
{
	public string TenantId;

	public string ApplicationType;

	public string ResultPageUrl;

	public string ImsFlow;

	public string CustomTags;

	public int NumQueries;

	public int TotalQueryTimeMs;

	public int FirstPassMs;

	public int SecondPassMs;

	public int TangoTimeMs;

	public int MergeTimeMs;

	public int QueryLookupMs;

	public int DocSumLookupMs;

	public int AverageQueuingTimeMs;

	public int AverageTransferTimeMs;
}
