namespace Microsoft.Office.Server.Search.Monitoring;

internal class AggregatedFlowLatencyDataBuffer : DataBuffer
{
	public string TenantId;

	public string ApplicationType;

	public string ResultPageUrl;

	public string ImsFlow;

	public string CustomTags;

	public string FlowName;

	public int Executions;

	public int TotalTimeMs;
}
