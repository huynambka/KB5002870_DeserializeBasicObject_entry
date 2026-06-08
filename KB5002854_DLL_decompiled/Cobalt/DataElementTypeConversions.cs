using Cobalt.Base;

namespace Cobalt;

public static class DataElementTypeConversions
{
	public static DataElementType FromNodeType(DataElementGraphNodeType nodeType)
	{
		if (nodeType.IsNil)
		{
			return DataElementType.Nil;
		}
		return (CoreDataElementGraphNodeType)nodeType.GetIdSpaceSpecificInteger(IdSpace.Core) switch
		{
			CoreDataElementGraphNodeType.Unknown => DataElementType.Unknown, 
			CoreDataElementGraphNodeType.CellStorageBegin => DataElementType.StorageManifest, 
			CoreDataElementGraphNodeType.CellManifest => DataElementType.CellManifest, 
			CoreDataElementGraphNodeType.RevisionManifest => DataElementType.RevisionManifest, 
			CoreDataElementGraphNodeType.ObjectGroup => DataElementType.ObjectGroup, 
			CoreDataElementGraphNodeType.DataElementFragment => DataElementType.DataElementFragment, 
			CoreDataElementGraphNodeType.ObjectDataBlob => DataElementType.ObjectDataBlob, 
			CoreDataElementGraphNodeType.ObjectGroupFragment => DataElementType.ObjectGroupFragment, 
			CoreDataElementGraphNodeType.ObjectDataBlobFragment => DataElementType.ObjectDataBlobFragment, 
			CoreDataElementGraphNodeType.Test => DataElementType.Test, 
			CoreDataElementGraphNodeType.CompositeStreamBlob => DataElementType.CompositeStreamBlob, 
			CoreDataElementGraphNodeType.StreamBlob => DataElementType.StreamBlob, 
			CoreDataElementGraphNodeType.ExpiryDictionaryValueNode => DataElementType.ExpiryDictionaryValueNode, 
			_ => throw new MissingCodeException(), 
		};
	}

	public static DataElementGraphNodeType ToNodeType(DataElementType dataElementType)
	{
		return dataElementType switch
		{
			DataElementType.Nil => DataElementGraphNodeType.Nil, 
			DataElementType.Unknown => new DataElementGraphNodeType(IdSpace.Core, 1u), 
			DataElementType.StorageManifest => new DataElementGraphNodeType(IdSpace.Core, 10u), 
			DataElementType.CellManifest => new DataElementGraphNodeType(IdSpace.Core, 13u), 
			DataElementType.RevisionManifest => new DataElementGraphNodeType(IdSpace.Core, 14u), 
			DataElementType.ObjectGroup => new DataElementGraphNodeType(IdSpace.Core, 15u), 
			DataElementType.DataElementFragment => new DataElementGraphNodeType(IdSpace.Core, 16u), 
			DataElementType.ObjectDataBlob => new DataElementGraphNodeType(IdSpace.Core, 17u), 
			DataElementType.ObjectGroupFragment => new DataElementGraphNodeType(IdSpace.Core, 18u), 
			DataElementType.ObjectDataBlobFragment => new DataElementGraphNodeType(IdSpace.Core, 19u), 
			DataElementType.Test => new DataElementGraphNodeType(IdSpace.Core, 6000u), 
			DataElementType.CompositeStreamBlob => new DataElementGraphNodeType(IdSpace.Core, 31u), 
			DataElementType.StreamBlob => new DataElementGraphNodeType(IdSpace.Core, 32u), 
			DataElementType.ExpiryDictionaryValueNode => new DataElementGraphNodeType(IdSpace.Core, 39u), 
			_ => throw new MissingCodeException(), 
		};
	}
}
