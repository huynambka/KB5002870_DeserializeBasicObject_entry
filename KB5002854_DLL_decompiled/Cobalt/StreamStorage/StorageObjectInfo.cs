using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamStorage;

public class StorageObjectInfo
{
	public BinaryId Id { get; private set; }

	public bool Exists { get; private set; }

	public StorageObjectType Type { get; private set; }

	public Atom CoherencyToken { get; private set; }

	public StorageObjectInfo(BinaryId id, bool exists, StorageObjectType type, Atom coherencyToken)
	{
		Id = id;
		Exists = exists;
		Type = type;
		CoherencyToken = coherencyToken;
	}

	public StorageObjectInfo(BinaryId id, StorageObjectType type, Atom coherencyToken)
	{
		Id = id;
		Exists = true;
		Type = type;
		CoherencyToken = coherencyToken;
	}

	public StorageObjectInfo(BinaryId id)
	{
		Id = id;
		Exists = false;
	}
}
