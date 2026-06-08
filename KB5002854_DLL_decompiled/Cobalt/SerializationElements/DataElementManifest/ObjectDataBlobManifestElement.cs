using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementManifest;

public class ObjectDataBlobManifestElement : SerializationElementManual
{
	public ulong TotalSize { get; set; }

	public RangeSet DataRange { get; set; }

	public static ObjectDataBlobManifestElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ObjectDataBlobManifestElement objectDataBlobManifestElement = new ObjectDataBlobManifestElement();
		objectDataBlobManifestElement.ReadFromReader(new BinarySerializationReader(reader));
		return objectDataBlobManifestElement;
	}

	public static ObjectDataBlobManifestElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobManifestElement objectDataBlobManifestElement = new ObjectDataBlobManifestElement();
		objectDataBlobManifestElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobManifestElement;
	}

	public static ObjectDataBlobManifestElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobManifestElement objectDataBlobManifestElement = new ObjectDataBlobManifestElement();
		objectDataBlobManifestElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobManifestElement;
	}

	public static ObjectDataBlobManifestElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobManifestElement objectDataBlobManifestElement = new ObjectDataBlobManifestElement();
		objectDataBlobManifestElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobManifestElement;
	}

	public static ObjectDataBlobManifestElement Deserialize(SerializationReader reader)
	{
		ObjectDataBlobManifestElement objectDataBlobManifestElement = new ObjectDataBlobManifestElement();
		objectDataBlobManifestElement.ReadFromReader(reader);
		return objectDataBlobManifestElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			TotalSize = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				DataRange = RangeSet.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalSize);
		RangeSet.WriteToBinary(binaryWriter.BinaryWriter, DataRange);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(TotalSize);
				return num + RangeSet.GetBinarySerializedSize(DataRange);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
