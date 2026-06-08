using System.Collections.Generic;
using Cobalt.Base;

namespace Cobalt.StreamStorage;

public class ObjectStorageOnBlobStore : IObjectStorage
{
	private readonly StreamGraphStoreInBlobs _store;

	private readonly StreamGraph _graph;

	public int CountOfObjects => _graph.CountOfObjects;

	public ObjectStorageOnBlobStore(HostBlobStore hostBlobStore)
	{
		_store = new StreamGraphStoreInBlobs(hostBlobStore);
		_graph = new StreamGraph(_store);
	}

	public IObjectStorageUpdateTransaction CreateUpdateTransaction()
	{
		return ((IObjectStorage)_graph).CreateUpdateTransaction();
	}

	public TStorageObject CreateStorageObject<TStorageObject>() where TStorageObject : IStorageObject
	{
		return _graph.CreateStorageObject<TStorageObject>();
	}

	public IStorageObject GetStorageObject(BinaryId id)
	{
		return _graph.GetStorageObject(id);
	}

	public TStorageObject GetStorageObject<TStorageObject>(BinaryId id, bool nullIfWrongType = false) where TStorageObject : class, IStorageObject
	{
		return _graph.GetStorageObject<TStorageObject>(id, nullIfWrongType);
	}

	public TStorageObject GetStorageObjectEnsure<TStorageObject>(BinaryId id) where TStorageObject : class, IStorageObject
	{
		return _graph.GetStorageObjectEnsure<TStorageObject>(id);
	}

	public IEnumerable<BinaryId> GetObjectIds()
	{
		return _graph.GetObjectIds();
	}

	public StorageObjectInfo GetStorageObjectInfo(BinaryId id)
	{
		return _graph.GetStorageObjectInfo(id);
	}

	public bool RemoveObject(BinaryId id)
	{
		return _graph.RemoveObject(id);
	}
}
