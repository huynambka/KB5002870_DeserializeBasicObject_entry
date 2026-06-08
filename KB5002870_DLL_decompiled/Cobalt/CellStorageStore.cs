using Cobalt.AllMetrics;
using Cobalt.BlobStorage;

namespace Cobalt;

public sealed class CellStorageStore
{
	private readonly BxStore _bxStore;

	private readonly BlobStore _mrtStore;

	private DataElementGraphOnStore _graph;

	private readonly CellStorageConfig _config;

	private readonly CellStorageMetrics _metrics;

	private readonly FilePartitionId? _filePartitionId;

	private readonly bool _multiSessionUpdatesSupported;

	public BxStore TheBxStore => _bxStore;

	public BlobStore MrtStore => _mrtStore;

	public CellStorageConfig TheConfig => _config;

	public CellStorageMetrics Metrics => _metrics;

	public FilePartitionId? PartitionId => _filePartitionId;

	public bool MultiSessionUpdatesSupported => _multiSessionUpdatesSupported;

	public CellStorageStore(BxStore store, BlobStore mrtStore, CellStorageConfig config, CellStorageMetrics metrics, FilePartitionId? partitionId)
	{
		_bxStore = store;
		_mrtStore = mrtStore;
		_config = config;
		_metrics = metrics;
		_filePartitionId = partitionId;
		_multiSessionUpdatesSupported = _bxStore.MultiSessionUpdatesSupported;
	}

	public CellStorageStore(HostBlobStore hostBlobStore, BlobStore mrtStore, CellStorageConfig config, CellStorageMetrics metrics, FilePartitionId? partitionId)
	{
		_bxStore = BxStoreOnBlobStore.Create(hostBlobStore);
		_mrtStore = mrtStore;
		_config = config;
		_metrics = metrics;
		_filePartitionId = partitionId;
		_multiSessionUpdatesSupported = hostBlobStore.MultiSessionUpdatesSupported;
	}

	public DataElementGraphOnStore CheckoutGraph(TransactionContext transactionContext, MultiSessionGraphMode multiSessionGraphMode)
	{
		if (_graph == null || _graph.CurrentTransactionContext != transactionContext || _graph.MultiSessionGraphMode != multiSessionGraphMode)
		{
			_graph = new DataElementGraphOnStore(_bxStore, TheConfig, transactionContext)
			{
				MultiSessionGraphMode = multiSessionGraphMode
			};
		}
		DataElementGraphOnStore graph = _graph;
		_graph = null;
		return graph;
	}

	public void CheckinGraph(DataElementGraphOnStore graph)
	{
		if (_graph == null)
		{
			_graph = graph;
		}
	}

	public void InvalidateGraph()
	{
		_graph = null;
	}

	public void UpdateMetrics(DataElementGraph graph)
	{
		Metrics.LastObservedSchemaId = graph.CellSchemaId;
	}

	public ExpectedStoreAccess GetExpectedStoreAccess()
	{
		ExpectedAccessQuery expectedAccessQuery = new ExpectedAccessQuery();
		_bxStore.Reader.ExecuteQuery(expectedAccessQuery);
		return expectedAccessQuery.ExpectedStoreAccess;
	}
}
