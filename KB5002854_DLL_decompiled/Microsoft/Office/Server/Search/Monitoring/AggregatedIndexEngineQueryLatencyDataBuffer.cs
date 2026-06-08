namespace Microsoft.Office.Server.Search.Monitoring;

internal class AggregatedIndexEngineQueryLatencyDataBuffer : DataBuffer
{
	public string TenantId;

	public string ApplicationType;

	public string ResultPageUrl;

	public string ImsFlow;

	public string CustomTags;

	public int NumLookups;

	public int NumDocSums;

	public int LookupMs;

	public int RecallMs;

	public int RankStage1Ms;

	public int RankStage2Ms;

	public int AggregatorsMs;

	public int FinalSortMs;

	public int LookupBytesRead;

	public int LookupNumReads;

	public int DocSumMs;

	public int DocSumBytesRead;

	public int DocSumNumReads;
}
