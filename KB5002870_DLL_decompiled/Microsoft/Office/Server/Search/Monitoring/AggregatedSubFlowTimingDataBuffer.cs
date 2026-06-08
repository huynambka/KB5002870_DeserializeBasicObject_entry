namespace Microsoft.Office.Server.Search.Monitoring;

internal class AggregatedSubFlowTimingDataBuffer : DataBuffer
{
	public string TenantId;

	public string ApplicationType;

	public string ResultPageUrl;

	public string ImsFlow;

	public string CustomTags;

	public string NodeName;

	public string ParentFlow;

	public string SubFlow;

	public string FlowCategory;

	public double SubFlowTimeMs;

	public int NoOfExecutions;

	public int ContentSource;
}
