using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class ObjectDataBlobFragmentExcludedElement : SerializationElementManual
{
	public DataElementId FragmentOf { get; set; }

	public SerialNumber SerialNumberOf { get; set; }

	public ulong DataSize { get; set; }

	public static ObjectDataBlobFragmentExcludedElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ObjectDataBlobFragmentExcludedElement objectDataBlobFragmentExcludedElement = new ObjectDataBlobFragmentExcludedElement();
		objectDataBlobFragmentExcludedElement.ReadFromReader(new BinarySerializationReader(reader));
		return objectDataBlobFragmentExcludedElement;
	}

	public static ObjectDataBlobFragmentExcludedElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobFragmentExcludedElement objectDataBlobFragmentExcludedElement = new ObjectDataBlobFragmentExcludedElement();
		objectDataBlobFragmentExcludedElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobFragmentExcludedElement;
	}

	public static ObjectDataBlobFragmentExcludedElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobFragmentExcludedElement objectDataBlobFragmentExcludedElement = new ObjectDataBlobFragmentExcludedElement();
		objectDataBlobFragmentExcludedElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobFragmentExcludedElement;
	}

	public static ObjectDataBlobFragmentExcludedElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobFragmentExcludedElement objectDataBlobFragmentExcludedElement = new ObjectDataBlobFragmentExcludedElement();
		objectDataBlobFragmentExcludedElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobFragmentExcludedElement;
	}

	public static ObjectDataBlobFragmentExcludedElement Deserialize(SerializationReader reader)
	{
		ObjectDataBlobFragmentExcludedElement objectDataBlobFragmentExcludedElement = new ObjectDataBlobFragmentExcludedElement();
		objectDataBlobFragmentExcludedElement.ReadFromReader(reader);
		return objectDataBlobFragmentExcludedElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		FragmentOf = DataElementId.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			SerialNumberOf = SerialNumber.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				DataSize = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		DataElementId.WriteToBinary(binaryWriter.BinaryWriter, FragmentOf);
		SerialNumber.WriteToBinary(binaryWriter.BinaryWriter, SerialNumberOf);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, DataSize);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += DataElementId.GetBinarySerializedSize(FragmentOf);
				num += SerialNumber.GetBinarySerializedSize(SerialNumberOf);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(DataSize);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
