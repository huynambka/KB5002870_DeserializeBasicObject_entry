using System;
using System.Collections.Generic;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.BlobStorage;

namespace Cobalt;

public class HostBlobStoreEmpty : HostBlobStore
{
	private readonly ArrayGuid _uniqueId;

	private readonly HostBlobStoreIds _hostBlobStoreIds;

	public override ArrayGuid UniqueId => _uniqueId;

	public override HostBlobStoreReader Reader
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override HostBlobStoreIds HostBlobStoreIds => _hostBlobStoreIds;

	public static HostBlobStore Create(ArrayGuid uniqueId, HostBlobStoreIds hostBlobStoreIds = null)
	{
		return new HostBlobStoreEmptyOverride(new HostBlobStoreEmpty(uniqueId, hostBlobStoreIds));
	}

	private HostBlobStoreEmpty(ArrayGuid uniqueId, HostBlobStoreIds hostBlobStoreIds)
	{
		_uniqueId = uniqueId;
		_hostBlobStoreIds = hostBlobStoreIds ?? new HostBlobStoreIds(0uL);
	}

	public override void ExecuteQuery(IEnumerable<StoreQuery> queries)
	{
		throw new InvalidOperationException();
	}

	public override HostBlobStoreMetrics GetMetrics()
	{
		return new HostBlobStoreMetrics();
	}

	public override Update CreateUpdate(StoreUpdateOptions options = null, IHostBlobStoreIdAllocator idAllocator = null)
	{
		throw new InvalidOperationException();
	}

	public override ulong GetTargetBlobSize(BlobChangeFrequency freq, bool isNewFile)
	{
		return 65000uL;
	}
}
