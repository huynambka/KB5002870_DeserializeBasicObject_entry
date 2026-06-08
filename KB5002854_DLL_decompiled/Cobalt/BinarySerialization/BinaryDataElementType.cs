namespace Cobalt.BinarySerialization;

public static class BinaryDataElementType
{
	public static DataElementType ToDataElementId(ulong binaryTypeId)
	{
		if ((long)binaryTypeId <= 21L)
		{
			if ((long)binaryTypeId < 0L)
			{
				goto IL_009f;
			}
			switch (binaryTypeId)
			{
			case 0uL:
				return DataElementType.Nil;
			case 1uL:
				return DataElementType.StorageIndex;
			case 2uL:
				return DataElementType.StorageManifest;
			case 3uL:
				return DataElementType.CellManifest;
			case 4uL:
				return DataElementType.RevisionManifest;
			case 5uL:
				return DataElementType.ObjectGroup;
			case 6uL:
				return DataElementType.DataElementFragment;
			case 10uL:
				return DataElementType.ObjectDataBlob;
			case 11uL:
				return DataElementType.ObjectGroupFragment;
			case 12uL:
				return DataElementType.ObjectDataBlobFragment;
			case 20uL:
				return DataElementType.CompositeStreamBlob;
			case 21uL:
				return DataElementType.StreamBlob;
			case 7uL:
			case 8uL:
			case 9uL:
			case 13uL:
			case 14uL:
			case 15uL:
			case 16uL:
			case 17uL:
			case 18uL:
			case 19uL:
				goto IL_009f;
			}
		}
		switch (binaryTypeId)
		{
		case 25uL:
			return DataElementType.ExpiryDictionaryValueNode;
		case 98uL:
			return DataElementType.Test;
		}
		goto IL_009f;
		IL_009f:
		return DataElementType.Unknown;
	}

	public static ulong ToBinaryId(DataElementType dataElementType)
	{
		return dataElementType switch
		{
			DataElementType.Nil => 0uL, 
			DataElementType.StorageIndex => 1uL, 
			DataElementType.StorageManifest => 2uL, 
			DataElementType.CellManifest => 3uL, 
			DataElementType.RevisionManifest => 4uL, 
			DataElementType.ObjectGroup => 5uL, 
			DataElementType.DataElementFragment => 6uL, 
			DataElementType.ObjectDataBlob => 10uL, 
			DataElementType.ObjectGroupFragment => 11uL, 
			DataElementType.ObjectDataBlobFragment => 12uL, 
			DataElementType.CompositeStreamBlob => 20uL, 
			DataElementType.StreamBlob => 21uL, 
			DataElementType.ExpiryDictionaryValueNode => 25uL, 
			DataElementType.Test => 98uL, 
			DataElementType.Unknown => 99uL, 
			_ => 99uL, 
		};
	}
}
