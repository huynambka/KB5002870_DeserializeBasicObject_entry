using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements;

public class UnitOfChangeElement : SerializationElementManual
{
	public Range Location { get; set; }

	public byte[] Signature { get; set; }

	public string Filename { get; set; }

	public static UnitOfChangeElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		UnitOfChangeElement unitOfChangeElement = new UnitOfChangeElement();
		unitOfChangeElement.ReadFromReader(new BinarySerializationReader(reader));
		return unitOfChangeElement;
	}

	public static UnitOfChangeElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		UnitOfChangeElement unitOfChangeElement = new UnitOfChangeElement();
		unitOfChangeElement.ReadFromReader(binarySerializationReader);
		return unitOfChangeElement;
	}

	public static UnitOfChangeElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		UnitOfChangeElement unitOfChangeElement = new UnitOfChangeElement();
		unitOfChangeElement.ReadFromReader(binarySerializationReader);
		return unitOfChangeElement;
	}

	public static UnitOfChangeElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		UnitOfChangeElement unitOfChangeElement = new UnitOfChangeElement();
		unitOfChangeElement.ReadFromReader(binarySerializationReader);
		return unitOfChangeElement;
	}

	public static UnitOfChangeElement Deserialize(SerializationReader reader)
	{
		UnitOfChangeElement unitOfChangeElement = new UnitOfChangeElement();
		unitOfChangeElement.ReadFromReader(reader);
		return unitOfChangeElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Location = Range.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			Signature = ByteArrayBinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Filename = StringBinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		Range.WriteToBinary(binaryWriter.BinaryWriter, Location);
		ByteArrayBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Signature);
		StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Filename);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Range.GetBinarySerializedSize(Location);
				num += ByteArrayBinarySerializer.GetBinarySerializedSize(Signature);
				return num + StringBinarySerializer.GetBinarySerializedSize(Filename);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
