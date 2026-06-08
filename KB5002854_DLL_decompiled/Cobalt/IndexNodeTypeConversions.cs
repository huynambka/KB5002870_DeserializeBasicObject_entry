using Cobalt.Base;

namespace Cobalt;

public static class IndexNodeTypeConversions
{
	public static IndexNodeType FromNodeType(DataElementGraphNodeType nodeType)
	{
		if (nodeType.IsNil)
		{
			return IndexNodeType.Nil;
		}
		return (CoreDataElementGraphNodeType)nodeType.GetIdSpaceSpecificInteger(IdSpace.Core) switch
		{
			CoreDataElementGraphNodeType.Cell => IndexNodeType.CellId, 
			CoreDataElementGraphNodeType.Revision => IndexNodeType.RevisionId, 
			CoreDataElementGraphNodeType.StreamIndex => IndexNodeType.StreamIndex, 
			CoreDataElementGraphNodeType.DictionaryStorageObject => IndexNodeType.DictionaryStorageObject, 
			CoreDataElementGraphNodeType.ExpiryDictionaryKeyIndexNode => IndexNodeType.ExpiryDictionaryKeyIndexNode, 
			CoreDataElementGraphNodeType.ExpiryDictionaryExpiryIndexNode => IndexNodeType.ExpiryDictionaryExpiryIndexNode, 
			CoreDataElementGraphNodeType.Generic => IndexNodeType.Generic, 
			CoreDataElementGraphNodeType.ExpiryDictionaryStorageObjectNode => IndexNodeType.ExpiryDictionaryStorageObjectNode, 
			_ => throw new MissingCodeException(), 
		};
	}

	public static DataElementGraphNodeType ToNodeType(IndexNodeType indexNodeType)
	{
		return indexNodeType switch
		{
			IndexNodeType.Nil => DataElementGraphNodeType.Nil, 
			IndexNodeType.CellId => new DataElementGraphNodeType(IdSpace.Core, 11u), 
			IndexNodeType.RevisionId => new DataElementGraphNodeType(IdSpace.Core, 12u), 
			IndexNodeType.StreamIndex => new DataElementGraphNodeType(IdSpace.Core, 33u), 
			IndexNodeType.DictionaryStorageObject => new DataElementGraphNodeType(IdSpace.Core, 35u), 
			IndexNodeType.ExpiryDictionaryKeyIndexNode => new DataElementGraphNodeType(IdSpace.Core, 37u), 
			IndexNodeType.ExpiryDictionaryExpiryIndexNode => new DataElementGraphNodeType(IdSpace.Core, 38u), 
			IndexNodeType.Generic => new DataElementGraphNodeType(IdSpace.Core, 3u), 
			IndexNodeType.ExpiryDictionaryStorageObjectNode => new DataElementGraphNodeType(IdSpace.Core, 36u), 
			_ => throw new MissingCodeException(), 
		};
	}
}
