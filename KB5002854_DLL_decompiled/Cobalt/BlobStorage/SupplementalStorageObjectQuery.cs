using System;

namespace Cobalt.BlobStorage;

public class SupplementalStorageObjectQuery : StoreQuery
{
	public Type ObjectType { get; set; }

	public SupplementalStoreObject Object { get; set; }
}
