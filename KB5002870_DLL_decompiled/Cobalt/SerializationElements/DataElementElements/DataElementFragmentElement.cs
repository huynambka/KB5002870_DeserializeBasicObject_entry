using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class DataElementFragmentElement : SerializationElementManual
{
	public DataElementId FragmentOf { get; set; }

	public ulong DataElementSize { get; set; }

	public Range FragmentRange { get; set; }

	public Atom Data { get; set; }

	public static DataElementFragmentElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		DataElementFragmentElement dataElementFragmentElement = new DataElementFragmentElement();
		dataElementFragmentElement.ReadFromReader(new BinarySerializationReader(reader));
		return dataElementFragmentElement;
	}

	public static DataElementFragmentElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementFragmentElement dataElementFragmentElement = new DataElementFragmentElement();
		dataElementFragmentElement.ReadFromReader(binarySerializationReader);
		return dataElementFragmentElement;
	}

	public static DataElementFragmentElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementFragmentElement dataElementFragmentElement = new DataElementFragmentElement();
		dataElementFragmentElement.ReadFromReader(binarySerializationReader);
		return dataElementFragmentElement;
	}

	public static DataElementFragmentElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementFragmentElement dataElementFragmentElement = new DataElementFragmentElement();
		dataElementFragmentElement.ReadFromReader(binarySerializationReader);
		return dataElementFragmentElement;
	}

	public static DataElementFragmentElement Deserialize(SerializationReader reader)
	{
		DataElementFragmentElement dataElementFragmentElement = new DataElementFragmentElement();
		dataElementFragmentElement.ReadFromReader(reader);
		return dataElementFragmentElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		FragmentOf = DataElementId.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		DataElementSize = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			FragmentRange = Range.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Data = Atom.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		DataElementId.WriteToBinary(binaryWriter.BinaryWriter, FragmentOf);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, DataElementSize);
		Range.WriteToBinary(binaryWriter.BinaryWriter, FragmentRange);
		Atom.WriteToBinary(binaryWriter.BinaryWriter, Data);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += DataElementId.GetBinarySerializedSize(FragmentOf);
				num += UInt64BinarySerializer.GetBinarySerializedSize(DataElementSize);
				num += Range.GetBinarySerializedSize(FragmentRange);
				return num + Atom.GetBinarySerializedSize(Data);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
