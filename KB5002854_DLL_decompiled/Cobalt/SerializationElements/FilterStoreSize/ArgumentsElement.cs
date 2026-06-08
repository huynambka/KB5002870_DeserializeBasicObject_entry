using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.FilterStoreSize;

public class ArgumentsElement : SerializationElementManual
{
	public ulong SizeToCompare { get; set; }

	public bool MatchAllIfStoreSizeGreater { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public static ArgumentsElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ArgumentsElement argumentsElement = new ArgumentsElement();
		argumentsElement.ReadFromReader(new BinarySerializationReader(reader));
		return argumentsElement;
	}

	public static ArgumentsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ArgumentsElement argumentsElement = new ArgumentsElement();
		argumentsElement.ReadFromReader(binarySerializationReader);
		return argumentsElement;
	}

	public static ArgumentsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ArgumentsElement argumentsElement = new ArgumentsElement();
		argumentsElement.ReadFromReader(binarySerializationReader);
		return argumentsElement;
	}

	public static ArgumentsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ArgumentsElement argumentsElement = new ArgumentsElement();
		argumentsElement.ReadFromReader(binarySerializationReader);
		return argumentsElement;
	}

	public static ArgumentsElement Deserialize(SerializationReader reader)
	{
		ArgumentsElement argumentsElement = new ArgumentsElement();
		argumentsElement.ReadFromReader(reader);
		return argumentsElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0)
		{
			return;
		}
		BitReader bitReader = new BitReader(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		SizeToCompare = UInt64BinarySerializer.ReadFromBinary(reader);
		if (bitReader.CanRead(1, positionEndOfItems))
		{
			MatchAllIfStoreSizeGreater = bitReader.ReadBits(1) != 0;
			if (bitReader.CanRead(7, positionEndOfItems))
			{
				ReservedMustBeZero = bitReader.ReadBits(7);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		BitWriter bitWriter = new BitWriter(binaryWriter.BinaryWriter);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, SizeToCompare);
		bitWriter.WriteBits((ulong)(MatchAllIfStoreSizeGreater ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(SizeToCompare);
				return num + 1;
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
