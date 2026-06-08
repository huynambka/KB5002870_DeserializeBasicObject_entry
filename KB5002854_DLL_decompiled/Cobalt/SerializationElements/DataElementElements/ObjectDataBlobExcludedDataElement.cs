using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class ObjectDataBlobExcludedDataElement : SerializationElementManual
{
	public ulong DataSize { get; set; }

	public static ObjectDataBlobExcludedDataElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ObjectDataBlobExcludedDataElement objectDataBlobExcludedDataElement = new ObjectDataBlobExcludedDataElement();
		objectDataBlobExcludedDataElement.ReadFromReader(new BinarySerializationReader(reader));
		return objectDataBlobExcludedDataElement;
	}

	public static ObjectDataBlobExcludedDataElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobExcludedDataElement objectDataBlobExcludedDataElement = new ObjectDataBlobExcludedDataElement();
		objectDataBlobExcludedDataElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobExcludedDataElement;
	}

	public static ObjectDataBlobExcludedDataElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobExcludedDataElement objectDataBlobExcludedDataElement = new ObjectDataBlobExcludedDataElement();
		objectDataBlobExcludedDataElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobExcludedDataElement;
	}

	public static ObjectDataBlobExcludedDataElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobExcludedDataElement objectDataBlobExcludedDataElement = new ObjectDataBlobExcludedDataElement();
		objectDataBlobExcludedDataElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobExcludedDataElement;
	}

	public static ObjectDataBlobExcludedDataElement Deserialize(SerializationReader reader)
	{
		ObjectDataBlobExcludedDataElement objectDataBlobExcludedDataElement = new ObjectDataBlobExcludedDataElement();
		objectDataBlobExcludedDataElement.ReadFromReader(reader);
		return objectDataBlobExcludedDataElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			DataSize = UInt64BinarySerializer.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, DataSize);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + UInt64BinarySerializer.GetBinarySerializedSize(DataSize));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
