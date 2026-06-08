namespace Microsoft.Office.Server.Search.Administration.Topology;

public interface IIndexComponent : ISearchComponent
{
	uint IndexPartitionOrdinal { get; }

	string RootDirectory { get; }
}
