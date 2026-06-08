namespace Cobalt;

public interface ICobaltGraphEndpoint
{
	DataElementGraph GetDataElementGraph(DataElementGraphOnEndpointConfig config = null, bool newGraph = false, FilePartitionId? filePartitionId = null);
}
