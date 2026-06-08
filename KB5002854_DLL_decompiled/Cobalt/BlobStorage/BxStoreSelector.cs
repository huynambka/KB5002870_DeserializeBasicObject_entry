using Cobalt.AllMetrics;
using Cobalt.Base;

namespace Cobalt.BlobStorage;

public class BxStoreSelector : BxStore
{
	private readonly HostBlobStore _hostBlobStore;

	private readonly ulong _flushGenerationNumber;

	private readonly BxStoreSelectorStrategy _strategy;

	private readonly BlobAggregatorConfig _blobAggregatorConfig;

	private readonly BxStoreOnBlobStoreNew.Config _config;

	private BxStore _selectedBxStore;

	public override ArrayGuid UniqueId => _hostBlobStore.UniqueId;

	public override BxStoreReader Reader
	{
		get
		{
			EnsureSelectedStore();
			return _selectedBxStore.Reader;
		}
	}

	public override HostBlobStore UnderlyingHostBlobStore
	{
		get
		{
			EnsureSelectedStore();
			return _selectedBxStore.UnderlyingHostBlobStore;
		}
	}

	public override BxStoreMetrics Metrics
	{
		get
		{
			if (_selectedBxStore == null)
			{
				return new BxStoreMetrics();
			}
			return _selectedBxStore.Metrics;
		}
	}

	public override BlobStore UnderlyingBlobStoreForTestsOnly
	{
		get
		{
			EnsureSelectedStore();
			return _selectedBxStore.UnderlyingBlobStoreForTestsOnly;
		}
	}

	public override BxStoreVersionInfo? StoreVersionInfo
	{
		get
		{
			EnsureSelectedStore();
			return _selectedBxStore.StoreVersionInfo;
		}
	}

	public BxStore SelectedStore
	{
		get
		{
			EnsureSelectedStore();
			return _selectedBxStore;
		}
	}

	public BxStoreSelector(HostBlobStore hostBlobStore, ulong flushGenerationNumber, BxStoreSelectorStrategy strategy, BlobAggregatorConfig blobAggregatorConfig = null, BxStoreOnBlobStoreNew.Config config = null)
	{
		_hostBlobStore = hostBlobStore;
		_flushGenerationNumber = flushGenerationNumber;
		_strategy = strategy;
		_blobAggregatorConfig = blobAggregatorConfig;
		_config = config ?? BxStoreOnBlobStoreNew.Config.Default;
	}

	public BxStoreSelector(FilePartitionId filePartitionId, HostBlobStore hostBlobStore, ulong flushGenerationNumber, BlobAggregatorConfig blobAggregatorConfig = null, BxStoreOnBlobStoreNew.Config config = null)
		: this(hostBlobStore, flushGenerationNumber, GetStrategy(filePartitionId), blobAggregatorConfig, config)
	{
	}

	public static BxStoreSelectorStrategy GetStrategy(FilePartitionId filePartitionId)
	{
		if (filePartitionId == FilePartitionId.Preview)
		{
			return BxStoreSelectorStrategy.UseBtree;
		}
		return BxStoreSelectorStrategy.KeepAsIs;
	}

	public override BxStoreReader GetSnapshot()
	{
		EnsureSelectedStore();
		return _selectedBxStore.GetSnapshot();
	}

	public override void RefreshCoherentView()
	{
		_hostBlobStore.RefreshCoherentView();
		_selectedBxStore = null;
	}

	public override Update CreateUpdate(StoreUpdateOptions options = null)
	{
		EnsureSelectedStore();
		return _selectedBxStore.CreateUpdate(options);
	}

	private void EnsureSelectedStore()
	{
		if (_selectedBxStore != null)
		{
			return;
		}
		HostBlobStore.Blob blob = null;
		bool flag = false;
		HostBlobStore.BlobQuery blobQuery = new HostBlobStore.BlobQuery();
		blobQuery.HostBlobId = 1uL;
		HostBlobStore.BlobQuery blobQuery2 = blobQuery;
		_hostBlobStore.ExecuteQuery(blobQuery2);
		blob = blobQuery2.QueriedBlob;
		if (blob != null)
		{
			flag = AggregatorRootHostBlob.IsNewFormat(blob);
		}
		bool flag2 = false;
		BlobStore blobStore;
		if (blob == null)
		{
			switch (_strategy)
			{
			case BxStoreSelectorStrategy.KeepAsIs:
				flag2 = false;
				blobStore = new BlobAggregator(_hostBlobStore, _blobAggregatorConfig);
				break;
			case BxStoreSelectorStrategy.UseBtree:
				flag2 = true;
				blobStore = new BlobAggregatorNew(_hostBlobStore, _blobAggregatorConfig, null, _flushGenerationNumber);
				break;
			default:
				throw new MissingCodeException();
			}
		}
		else
		{
			bool flag3 = flag;
			switch (_strategy)
			{
			case BxStoreSelectorStrategy.KeepAsIs:
				flag2 = flag3;
				blobStore = (flag3 ? ((BlobStore)new BlobAggregatorNew(_hostBlobStore, _blobAggregatorConfig, blob, _flushGenerationNumber)) : ((BlobStore)new BlobAggregator(_hostBlobStore, _blobAggregatorConfig, blob)));
				break;
			case BxStoreSelectorStrategy.UseBtree:
				flag2 = true;
				blobStore = new BlobAggregatorNew(_hostBlobStore, _blobAggregatorConfig, blob, _flushGenerationNumber);
				break;
			default:
				throw new MissingCodeException();
			}
		}
		if (flag2)
		{
			_selectedBxStore = new BxStoreOnBlobStoreNew(blobStore, _config);
		}
		else
		{
			_selectedBxStore = new BxStoreOnBlobStore(blobStore);
		}
	}
}
