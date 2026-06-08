using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class DataElementHashElement : SerializationElementManual
{
	public ulong HashingSchemeValue { get; set; }

	public Atom HashValue { get; set; }

	public static DataElementHashElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		DataElementHashElement dataElementHashElement = new DataElementHashElement();
		dataElementHashElement.ReadFromReader(new BinarySerializationReader(reader));
		return dataElementHashElement;
	}

	public static DataElementHashElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementHashElement dataElementHashElement = new DataElementHashElement();
		dataElementHashElement.ReadFromReader(binarySerializationReader);
		return dataElementHashElement;
	}

	public static DataElementHashElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementHashElement dataElementHashElement = new DataElementHashElement();
		dataElementHashElement.ReadFromReader(binarySerializationReader);
		return dataElementHashElement;
	}

	public static DataElementHashElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementHashElement dataElementHashElement = new DataElementHashElement();
		dataElementHashElement.ReadFromReader(binarySerializationReader);
		return dataElementHashElement;
	}

	public static DataElementHashElement Deserialize(SerializationReader reader)
	{
		DataElementHashElement dataElementHashElement = new DataElementHashElement();
		dataElementHashElement.ReadFromReader(reader);
		return dataElementHashElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			HashingSchemeValue = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				HashValue = Atom.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, HashingSchemeValue);
		Atom.WriteToBinary(binaryWriter.BinaryWriter, HashValue);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(HashingSchemeValue);
				return num + Atom.GetBinarySerializedSize(HashValue);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
