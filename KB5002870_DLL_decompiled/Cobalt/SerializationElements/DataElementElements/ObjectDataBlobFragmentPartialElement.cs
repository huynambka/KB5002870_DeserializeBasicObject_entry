using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class ObjectDataBlobFragmentPartialElement : SerializationElementManual
{
	public DataElementId FragmentOf { get; set; }

	public SerialNumber SerialNumberOf { get; set; }

	public ulong DataSize { get; set; }

	public Range FragmentRange { get; set; }

	public Atom FragmentData { get; set; }

	public static ObjectDataBlobFragmentPartialElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ObjectDataBlobFragmentPartialElement objectDataBlobFragmentPartialElement = new ObjectDataBlobFragmentPartialElement();
		objectDataBlobFragmentPartialElement.ReadFromReader(new BinarySerializationReader(reader));
		return objectDataBlobFragmentPartialElement;
	}

	public static ObjectDataBlobFragmentPartialElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobFragmentPartialElement objectDataBlobFragmentPartialElement = new ObjectDataBlobFragmentPartialElement();
		objectDataBlobFragmentPartialElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobFragmentPartialElement;
	}

	public static ObjectDataBlobFragmentPartialElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobFragmentPartialElement objectDataBlobFragmentPartialElement = new ObjectDataBlobFragmentPartialElement();
		objectDataBlobFragmentPartialElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobFragmentPartialElement;
	}

	public static ObjectDataBlobFragmentPartialElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobFragmentPartialElement objectDataBlobFragmentPartialElement = new ObjectDataBlobFragmentPartialElement();
		objectDataBlobFragmentPartialElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobFragmentPartialElement;
	}

	public static ObjectDataBlobFragmentPartialElement Deserialize(SerializationReader reader)
	{
		ObjectDataBlobFragmentPartialElement objectDataBlobFragmentPartialElement = new ObjectDataBlobFragmentPartialElement();
		objectDataBlobFragmentPartialElement.ReadFromReader(reader);
		return objectDataBlobFragmentPartialElement;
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
		SerialNumberOf = SerialNumber.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		DataSize = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			FragmentRange = Range.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				FragmentData = Atom.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		DataElementId.WriteToBinary(binaryWriter.BinaryWriter, FragmentOf);
		SerialNumber.WriteToBinary(binaryWriter.BinaryWriter, SerialNumberOf);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, DataSize);
		Range.WriteToBinary(binaryWriter.BinaryWriter, FragmentRange);
		Atom.WriteToBinary(binaryWriter.BinaryWriter, FragmentData);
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
				num += UInt64BinarySerializer.GetBinarySerializedSize(DataSize);
				num += Range.GetBinarySerializedSize(FragmentRange);
				return num + Atom.GetBinarySerializedSize(FragmentData);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
