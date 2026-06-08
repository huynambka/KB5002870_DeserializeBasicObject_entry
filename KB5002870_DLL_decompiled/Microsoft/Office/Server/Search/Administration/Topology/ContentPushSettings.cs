namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class ContentPushSettings : IContentProcessingComponent
{
	public string EndPointAddress { get; set; }

	public string ServiceTenant { get; set; }

	public string FrontendServiceTenant { get; set; }

	public string ContentFarmId { get; set; }

	public string FarmId { get; set; }

	public string NumberOfFlows { get; set; }

	public bool ProfileFlows { get; set; }

	public string NumberOfGetWorkThreads { get; set; }

	public string NumberOfSendUpdateThreads { get; set; }

	public string TestId { get; set; }

	public bool SsaPaused { get; set; }

	public string Owner { get; set; }

	public int NumberOfNodesWithContentPush { get; set; }

	public bool MigrationBrokerInScs { get; set; }
}
