namespace Cobalt;

[AutoRandomEnum]
public enum IndexNodeType : uint
{
	[ExcludeFromRandom]
	Nil,
	Root,
	CellId,
	RevisionId,
	Generic,
	StreamIndex,
	DictionaryStorageObject,
	ExpiryDictionaryKeyIndexNode,
	ExpiryDictionaryExpiryIndexNode,
	ExpiryDictionaryStorageObjectNode
}
