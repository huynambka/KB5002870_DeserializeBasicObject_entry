using System;
using System.Collections.Generic;
using Cobalt.Base.Collections;

namespace Cobalt.BlobStorage;

public class HostBlobMap : Dictionary<ulong, IList<BlobStore.BlobId>>
{
	private readonly Dictionary<BlobStore.BlobId, ulong> _blobsToStorageToken = new Dictionary<BlobStore.BlobId, ulong>();

	public HostBlobMap()
	{
	}

	public HostBlobMap(IDictionary<BlobStore.BlobId, ulong> blobsToStorageToken)
	{
		UpdateFromFinalizeResult(blobsToStorageToken);
	}

	public void UpdateFromFinalizeResult(IDictionary<BlobStore.BlobId, ulong> blobsToStorageToken)
	{
		foreach (KeyValuePair<BlobStore.BlobId, ulong> item in blobsToStorageToken)
		{
			if (_blobsToStorageToken.TryGetValue(item.Key, out var value) && value != item.Value)
			{
				base[value].Remove(item.Key);
			}
			((IDictionary<ulong, IList<BlobStore.BlobId>>)this).GetAddIfNot(item.Value, (Func<IList<BlobStore.BlobId>>)(() => new List<BlobStore.BlobId>())).Add(item.Key);
		}
	}
}
