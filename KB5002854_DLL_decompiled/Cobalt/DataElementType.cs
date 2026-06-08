namespace Cobalt;

[AutoRandomEnum]
public enum DataElementType : uint
{
	[ExcludeFromRandom]
	Nil = 0u,
	[ExcludeFromRandom]
	Unknown = 1u,
	StorageIndex = 2u,
	StorageManifest = 3u,
	CellManifest = 4u,
	RevisionManifest = 5u,
	ObjectGroup = 6u,
	DataElementFragment = 7u,
	ObjectDataBlob = 8u,
	ObjectGroupFragment = 9u,
	ObjectDataBlobFragment = 10u,
	[ExcludeFromRandom]
	Test = 11u,
	CompositeStreamBlob = 12u,
	StreamBlob = 13u,
	ExpiryDictionaryValueNode = 17u
}
