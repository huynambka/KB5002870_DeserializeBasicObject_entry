using System;
using Cobalt.SerializationElements.DataElementManifest;

namespace Cobalt.FragmentStorage;

public static class DataElementManifestTypeFactory
{
	public static DataElementManifest CreateInstance(DataElementManifestType value, BaseElement arg0)
	{
		return value switch
		{
			DataElementManifestType.BinaryDataElementManifest => new BinaryDataElementManifest(arg0), 
			DataElementManifestType.ObjectGroupManifest => new ObjectGroupManifest(arg0), 
			DataElementManifestType.ObjectDataBlobManifest => new ObjectDataBlobManifest(arg0), 
			_ => throw new ArgumentException(), 
		};
	}

	public static DataElementManifestType GetTypeId(Type type)
	{
		if (type == typeof(BinaryDataElementManifest))
		{
			return DataElementManifestType.BinaryDataElementManifest;
		}
		if (type == typeof(ObjectGroupManifest))
		{
			return DataElementManifestType.ObjectGroupManifest;
		}
		if (type == typeof(ObjectDataBlobManifest))
		{
			return DataElementManifestType.ObjectDataBlobManifest;
		}
		throw new ArgumentException();
	}

	public static DataElementManifestType GetTypeId(DataElementManifest obj)
	{
		if (obj is BinaryDataElementManifest)
		{
			return DataElementManifestType.BinaryDataElementManifest;
		}
		if (obj is ObjectGroupManifest)
		{
			return DataElementManifestType.ObjectGroupManifest;
		}
		if (obj is ObjectDataBlobManifest)
		{
			return DataElementManifestType.ObjectDataBlobManifest;
		}
		throw new ArgumentException();
	}

	public static Type EnumToType(DataElementManifestType value)
	{
		return value switch
		{
			DataElementManifestType.BinaryDataElementManifest => typeof(BinaryDataElementManifest), 
			DataElementManifestType.ObjectGroupManifest => typeof(ObjectGroupManifest), 
			DataElementManifestType.ObjectDataBlobManifest => typeof(ObjectDataBlobManifest), 
			_ => throw new ArgumentException(), 
		};
	}
}
