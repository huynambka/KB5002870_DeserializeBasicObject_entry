using System.Collections.Generic;
using Cobalt.Base;

namespace Cobalt.StreamStorage;

public interface IObjectStorage
{
	int CountOfObjects { get; }

	IObjectStorageUpdateTransaction CreateUpdateTransaction();

	TStorageObject CreateStorageObject<TStorageObject>() where TStorageObject : IStorageObject;

	IStorageObject GetStorageObject(BinaryId id);

	TStorageObject GetStorageObject<TStorageObject>(BinaryId id, bool nullIfWrongType = false) where TStorageObject : class, IStorageObject;

	TStorageObject GetStorageObjectEnsure<TStorageObject>(BinaryId id) where TStorageObject : class, IStorageObject;

	IEnumerable<BinaryId> GetObjectIds();

	StorageObjectInfo GetStorageObjectInfo(BinaryId id);

	bool RemoveObject(BinaryId id);
}
