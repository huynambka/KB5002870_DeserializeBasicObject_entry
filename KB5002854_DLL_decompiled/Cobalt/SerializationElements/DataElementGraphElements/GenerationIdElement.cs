using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementGraphElements;

public class GenerationIdElement : SerializationElementManual
{
	public ulong UniqueId { get; set; }

	public ulong LineagePosition { get; set; }

	public static GenerationIdElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		GenerationIdElement generationIdElement = new GenerationIdElement();
		generationIdElement.ReadFromReader(new BinarySerializationReader(reader));
		return generationIdElement;
	}

	public static GenerationIdElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GenerationIdElement generationIdElement = new GenerationIdElement();
		generationIdElement.ReadFromReader(binarySerializationReader);
		return generationIdElement;
	}

	public static GenerationIdElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GenerationIdElement generationIdElement = new GenerationIdElement();
		generationIdElement.ReadFromReader(binarySerializationReader);
		return generationIdElement;
	}

	public static GenerationIdElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GenerationIdElement generationIdElement = new GenerationIdElement();
		generationIdElement.ReadFromReader(binarySerializationReader);
		return generationIdElement;
	}

	public static GenerationIdElement Deserialize(SerializationReader reader)
	{
		GenerationIdElement generationIdElement = new GenerationIdElement();
		generationIdElement.ReadFromReader(reader);
		return generationIdElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			UniqueId = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				LineagePosition = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, UniqueId);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, LineagePosition);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(UniqueId);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(LineagePosition);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
