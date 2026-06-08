namespace Microsoft.Office.Server.Search.Administration.Topology;

public interface IContentProcessingComponent
{
	string EndPointAddress { get; set; }

	string ServiceTenant { get; set; }

	string FrontendServiceTenant { get; set; }

	string ContentFarmId { get; set; }

	string FarmId { get; set; }

	string NumberOfFlows { get; set; }

	bool ProfileFlows { get; }

	string NumberOfGetWorkThreads { get; }

	string NumberOfSendUpdateThreads { get; }

	string TestId { get; set; }

	bool SsaPaused { get; set; }

	string Owner { get; set; }

	int NumberOfNodesWithContentPush { get; set; }

	bool MigrationBrokerInScs { get; set; }
}
