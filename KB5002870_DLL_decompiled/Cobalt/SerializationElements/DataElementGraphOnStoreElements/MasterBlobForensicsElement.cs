using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementGraphOnStoreElements;

public class MasterBlobForensicsElement : SerializationElementAuto
{
	public DateTime CreationTime { get; set; }

	public DateTime LastModifiedTime { get; set; }

	public ulong ChangeCount { get; set; }

	public Cobalt.BuildNumber CreationBuildNumber { get; set; }

	public Cobalt.BuildNumber LastModifiedBuildNumber { get; set; }

	public Cobalt.UserAgent LastModifiedUserAgent { get; set; }

	public Cobalt.BuildNumber BuildNumberRangeMin { get; set; }

	public Cobalt.BuildNumber BuildNumberRangeMax { get; set; }

	public static MasterBlobForensicsElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		MasterBlobForensicsElement masterBlobForensicsElement = new MasterBlobForensicsElement();
		masterBlobForensicsElement.ReadFromReader(new BinarySerializationReader(reader));
		return masterBlobForensicsElement;
	}

	public static MasterBlobForensicsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MasterBlobForensicsElement masterBlobForensicsElement = new MasterBlobForensicsElement();
		masterBlobForensicsElement.ReadFromReader(binarySerializationReader);
		return masterBlobForensicsElement;
	}

	public static MasterBlobForensicsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MasterBlobForensicsElement masterBlobForensicsElement = new MasterBlobForensicsElement();
		masterBlobForensicsElement.ReadFromReader(binarySerializationReader);
		return masterBlobForensicsElement;
	}

	public static MasterBlobForensicsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MasterBlobForensicsElement masterBlobForensicsElement = new MasterBlobForensicsElement();
		masterBlobForensicsElement.ReadFromReader(binarySerializationReader);
		return masterBlobForensicsElement;
	}

	public static MasterBlobForensicsElement Deserialize(SerializationReader reader)
	{
		MasterBlobForensicsElement masterBlobForensicsElement = new MasterBlobForensicsElement();
		masterBlobForensicsElement.ReadFromReader(reader);
		return masterBlobForensicsElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		CreationTime = DateTimeBinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			LastModifiedTime = DateTimeBinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				ChangeCount = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		DateTimeBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CreationTime);
		DateTimeBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, LastModifiedTime);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ChangeCount);
		_ = CreationBuildNumber;
		CreationBuildNumber.Serialize(writer, 1);
		_ = LastModifiedBuildNumber;
		LastModifiedBuildNumber.Serialize(writer, 2);
		if (LastModifiedUserAgent != null)
		{
			LastModifiedUserAgent.Serialize(writer, 3);
		}
		_ = BuildNumberRangeMin;
		BuildNumberRangeMin.Serialize(writer, 4);
		_ = BuildNumberRangeMax;
		BuildNumberRangeMax.Serialize(writer, 5);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += DateTimeBinarySerializer.GetBinarySerializedSize(CreationTime);
				num += DateTimeBinarySerializer.GetBinarySerializedSize(LastModifiedTime);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(ChangeCount);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}

	protected override void ReadManagedChildElements(SerializationReader reader)
	{
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			switch (serializationReader.ElementId)
			{
			case 1:
				CreationBuildNumber = Cobalt.BuildNumber.Deserialize(serializationReader);
				break;
			case 2:
				LastModifiedBuildNumber = Cobalt.BuildNumber.Deserialize(serializationReader);
				break;
			case 3:
				LastModifiedUserAgent = Cobalt.UserAgent.Deserialize(serializationReader);
				break;
			case 4:
				BuildNumberRangeMin = Cobalt.BuildNumber.Deserialize(serializationReader);
				break;
			case 5:
				BuildNumberRangeMax = Cobalt.BuildNumber.Deserialize(serializationReader);
				break;
			}
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 1:
			return typeof(DelayLoadedSerializationElement);
		case 2:
			return typeof(DelayLoadedSerializationElement);
		case 3:
			return typeof(DelayLoadedSerializationElement);
		case 4:
			return typeof(DelayLoadedSerializationElement);
		case 5:
			return typeof(DelayLoadedSerializationElement);
		default:
			if (throwIfNotFound)
			{
				throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
			}
			return null;
		}
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
