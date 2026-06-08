namespace Microsoft.AnalysisServices.Streaming;

internal interface IDatabase
{
	string Location { get; set; }

	string Name { get; }

	string Server { get; }

	int Version { get; set; }

	bool IsReadOnly { get; }

	object UsageHandle { get; }

	string LoadedBy { get; set; }

	string LoadedByUserId { get; set; }

	bool UnattendedRefresh { get; set; }

	IConnection Connect(DatabaseConnectionProperties props);
}
