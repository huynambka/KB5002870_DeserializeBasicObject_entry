using System.Collections.Generic;
using Cobalt.Base;

namespace Cobalt.BlobStorage;

public class BlobCollectionDictionary : Dictionary<BinaryId, BxStore.BlobCollection>
{
	public BlobCollectionDictionary()
	{
	}

	public BlobCollectionDictionary(int capacity)
		: base(capacity)
	{
	}

	public void AddBlob(BlobStore.Blob storeBlob)
	{
		BxStore.Blob blob = new BxStore.Blob(storeBlob);
		if (TryGetValue(storeBlob.BlobId.BinaryId, out var value))
		{
			base[storeBlob.BlobId.BinaryId] = value.AddBlob(blob);
		}
		else
		{
			Add(storeBlob.BlobId.BinaryId, new BxStore.BlobCollection(storeBlob.BlobId.BinaryId, blob, storeBlob.Properties.ChangeFrequency, isCollectionIncomplete: true));
		}
	}
}
