using System;

namespace Microsoft.Office.Server.Search.Monitoring;

internal class VerboseIndexEngineQueryLatencyDataBuffer : DataBuffer
{
	public string NodeName;

	public Guid CorrelationId;

	public int LookupMs;

	public int RecallMs;

	public int RankStage1Ms;

	public int RankStage2Ms;

	public int AggregatorsMs;

	public int FinalSortMs;

	public int LookupBytesRead;

	public int LookupNumReads;

	public int NumLookups;

	public int DocSumMs;

	public int DocSumBytesRead;

	public int DocSumNumReads;

	public int NumDocSums;

	public bool LookupTimingsReceived;

	public bool DocSumTimingsReceived;
}
