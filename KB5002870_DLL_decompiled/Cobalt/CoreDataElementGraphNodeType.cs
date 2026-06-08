namespace Cobalt;

public enum CoreDataElementGraphNodeType : uint
{
	Nil = 0u,
	Unknown = 1u,
	Unresolved = 2u,
	Generic = 3u,
	CellStorageBegin = 10u,
	StorageManifest = 10u,
	Cell = 11u,
	Revision = 12u,
	CellManifest = 13u,
	RevisionManifest = 14u,
	ObjectGroup = 15u,
	DataElementFragment = 16u,
	ObjectDataBlob = 17u,
	ObjectGroupFragment = 18u,
	ObjectDataBlobFragment = 19u,
	CellStorageEnd = 29u,
	ObjectStorageBegin = 30u,
	CompositeStreamBlob = 31u,
	StreamBlob = 32u,
	StreamIndex = 33u,
	StreamNode = 34u,
	DictionaryStorageObject = 35u,
	ExpiryDictionaryStorageObjectNode = 36u,
	ExpiryDictionaryKeyIndexNode = 37u,
	ExpiryDictionaryExpiryIndexNode = 38u,
	ExpiryDictionaryValueNode = 39u,
	ObjectStorageEnd = 59u,
	Test = 6000u
}
