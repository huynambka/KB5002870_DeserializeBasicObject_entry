using System;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class VerboseIndexLookupQueryLatencyDataBuffer : DataBuffer
{
	public string NodeName;

	public Guid CorrelationId;

	public int TotalQueryTimeMs;

	public string QueryTree;

	public bool OperationType;

	public int FirstPassMs;

	public int SecondPassMs;

	public int TangoTimeMs;

	public int MergeTimeMs;

	public int QueryLookupMs;

	public int DocSumLookupMs;

	public int AverageQueuingTimeMs;

	public int AverageTransferTimeMs;

	public long TotalHits;

	public long TotalHitsWithDuplicates;

	public long TotalBytesReceived;
}
