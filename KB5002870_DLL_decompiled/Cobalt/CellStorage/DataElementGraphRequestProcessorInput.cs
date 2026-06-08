using Cobalt.BlobStorage;

namespace Cobalt.CellStorage;

public class DataElementGraphRequestProcessorInput
{
	public CellStorageConfig Config { get; private set; }

	public CellDataElementGraph Graph { get; private set; }

	public CellDataElementGraph MultiSessionGraph { get; private set; }

	public DataElementGraphStoreInBlobs Store { get; private set; }

	public DataElementGraphStoreInBlobs MultiSessionStore { get; private set; }

	public static DataElementGraphRequestProcessorInput Create(HostBlobStore store, CellStorageConfig cellStorageConfig)
	{
		return new DataElementGraphRequestProcessorInput(BxStoreOnBlobStore.Create(store), cellStorageConfig);
	}

	public static DataElementGraphRequestProcessorInput Create(BxStore bxStore, CellStorageConfig cellStorageConfig)
	{
		return new DataElementGraphRequestProcessorInput(bxStore, cellStorageConfig);
	}

	private DataElementGraphRequestProcessorInput(BxStore bxStore, CellStorageConfig cellStorageConfig)
	{
		Config = cellStorageConfig ?? new CellStorageConfig();
		Store = new DataElementGraphStoreInBlobs(bxStore, Config);
		MultiSessionStore = new DataElementGraphStoreInBlobs(bxStore, Config, TransactionContext.MultiSession);
		Graph = new CellDataElementGraph(Store);
		MultiSessionGraph = new CellDataElementGraph(MultiSessionStore);
	}
}
