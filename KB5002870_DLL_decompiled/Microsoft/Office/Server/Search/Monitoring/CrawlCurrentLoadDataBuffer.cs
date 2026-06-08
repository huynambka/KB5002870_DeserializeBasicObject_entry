namespace Microsoft.Office.Server.Search.Monitoring;

internal class CrawlCurrentLoadDataBuffer : DataBuffer
{
	public int Delayed;

	public int Started;

	public int Filtering;

	public int InProgress;

	public int Completed;

	public int WaitingInContentPlugin;

	public int CTSSubmitted;

	public int SubmittedToSPO;

	public int WaitingInAzurePlugin;

	public int WaitingInAzurePluginThrottling;
}
