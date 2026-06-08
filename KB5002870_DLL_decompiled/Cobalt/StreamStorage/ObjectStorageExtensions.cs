using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;

namespace Cobalt.StreamStorage;

public static class ObjectStorageExtensions
{
	public static IList<Tuple<BinaryId, IStreamStorageObject>> GetStreams(this IObjectStorage objectStorage)
	{
		return (from id in objectStorage.GetObjectIds()
			select new Tuple<BinaryId, IStreamStorageObject>(id, objectStorage.GetStorageObject<IStreamStorageObject>(id, nullIfWrongType: true)) into x
			where x.Item2 != null
			select x).ToList();
	}

	public static IStreamStorageObject CreateStream(this IObjectStorage objectstorage)
	{
		return objectstorage.CreateStorageObject<IStreamStorageObject>();
	}

	public static IDictionaryStorageObject CreateDictionary(this IObjectStorage objectstorage)
	{
		return objectstorage.CreateStorageObject<IDictionaryStorageObject>();
	}

	public static IStreamStorageObject GetStream(this IObjectStorage objectstorage, BinaryId id)
	{
		return objectstorage.GetStorageObject<IStreamStorageObject>(id);
	}

	public static IDictionaryStorageObject GetDictionary(this IObjectStorage objectstorage, BinaryId id)
	{
		return objectstorage.GetStorageObject<IDictionaryStorageObject>(id);
	}

	public static IStreamStorageObject GetStreamEnsure(this IObjectStorage objectstorage, BinaryId id)
	{
		return objectstorage.GetStorageObjectEnsure<IStreamStorageObject>(id);
	}

	public static IDictionaryStorageObject GetDictionaryEnsure(this IObjectStorage objectstorage, BinaryId id)
	{
		return objectstorage.GetStorageObjectEnsure<IDictionaryStorageObject>(id);
	}
}
