using Cobalt.Base;

namespace Cobalt;

public class PackageMetadata
{
	public ArrayGuid FileId { get; private set; }

	public ArrayGuid FileVersion { get; private set; }

	public ArrayGuid CellSchemaId { get; private set; }

	public DataElementId StorageIndexId { get; private set; }

	public PackageMetadata(ArrayGuid fileId, ArrayGuid fileVersion, ArrayGuid cellSchemaId, DataElementId storageIndexId)
	{
		FileId = fileId;
		FileVersion = fileVersion;
		CellSchemaId = cellSchemaId;
		StorageIndexId = storageIndexId;
	}
}
