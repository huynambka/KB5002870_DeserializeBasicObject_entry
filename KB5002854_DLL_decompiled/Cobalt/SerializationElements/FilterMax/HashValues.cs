using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.FilterMax;

public class HashValues : SerializationElementAuto
{
	public bool HaveReachedEndOfInput { get; set; }

	public bool HavePerformedFirstSlide { get; set; }

	public bool InputLengthKnown { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public ulong InputLength { get; set; }

	public ulong SignatureLimit { get; set; }

	public long PrevHorizonStartOffset { get; set; }

	public ulong WindowEnd { get; set; }

	public ulong SlideWindowState { get; set; }

	public uint[] PreviousHorizonHashes { get; set; }

	public byte[] PreviousHorizonData { get; set; }

	public uint[] CurrentHorizonHashes { get; set; }

	public byte[] CurrentHorizonData { get; set; }

	public uint[] NextHorizonHashes { get; set; }

	public byte[] NextHorizonData { get; set; }

	public byte[] LastWindow { get; set; }

	public SignatureGenerator SignatureGenerator { get; set; }

	public static HashValues Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		HashValues hashValues = new HashValues();
		hashValues.ReadFromReader(new BinarySerializationReader(reader));
		return hashValues;
	}

	public static HashValues Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		HashValues hashValues = new HashValues();
		hashValues.ReadFromReader(binarySerializationReader);
		return hashValues;
	}

	public static HashValues Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		HashValues hashValues = new HashValues();
		hashValues.ReadFromReader(binarySerializationReader);
		return hashValues;
	}

	public static HashValues Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		HashValues hashValues = new HashValues();
		hashValues.ReadFromReader(binarySerializationReader);
		return hashValues;
	}

	public static HashValues Deserialize(SerializationReader reader)
	{
		HashValues hashValues = new HashValues();
		hashValues.ReadFromReader(reader);
		return hashValues;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0)
		{
			return;
		}
		BitReader bitReader = new BitReader(reader);
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		HaveReachedEndOfInput = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		HavePerformedFirstSlide = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		InputLengthKnown = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(5, positionEndOfItems))
		{
			return;
		}
		ReservedMustBeZero = bitReader.ReadBits(5);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		InputLength = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		SignatureLimit = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		PrevHorizonStartOffset = Primitives.ReadInt64(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		WindowEnd = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		SlideWindowState = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		PreviousHorizonHashes = Primitives.ReadUInt32Array(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		PreviousHorizonData = ByteArrayBinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		CurrentHorizonHashes = Primitives.ReadUInt32Array(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		CurrentHorizonData = ByteArrayBinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		NextHorizonHashes = Primitives.ReadUInt32Array(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			NextHorizonData = ByteArrayBinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				LastWindow = ByteArrayBinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		BitWriter bitWriter = new BitWriter(binaryWriter.BinaryWriter);
		bitWriter.WriteBits((ulong)(HaveReachedEndOfInput ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(HavePerformedFirstSlide ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(InputLengthKnown ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 5);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, InputLength);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, SignatureLimit);
		Primitives.WriteInt64(binaryWriter.BinaryWriter, PrevHorizonStartOffset);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, WindowEnd);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, SlideWindowState);
		Primitives.WriteUInt32Array(binaryWriter.BinaryWriter, PreviousHorizonHashes);
		ByteArrayBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, PreviousHorizonData);
		Primitives.WriteUInt32Array(binaryWriter.BinaryWriter, CurrentHorizonHashes);
		ByteArrayBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CurrentHorizonData);
		Primitives.WriteUInt32Array(binaryWriter.BinaryWriter, NextHorizonHashes);
		ByteArrayBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, NextHorizonData);
		ByteArrayBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, LastWindow);
		if (SignatureGenerator != null)
		{
			SignatureGenerator.Serialize(writer, 1);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(InputLength);
				num++;
				num += UInt64BinarySerializer.GetBinarySerializedSize(SignatureLimit);
				num += Primitives.SerializedSizeOfInt64(PrevHorizonStartOffset);
				num += UInt64BinarySerializer.GetBinarySerializedSize(WindowEnd);
				num += UInt64BinarySerializer.GetBinarySerializedSize(SlideWindowState);
				num += Primitives.SerializedSizeOfUInt32Array(PreviousHorizonHashes);
				num += ByteArrayBinarySerializer.GetBinarySerializedSize(PreviousHorizonData);
				num += Primitives.SerializedSizeOfUInt32Array(CurrentHorizonHashes);
				num += ByteArrayBinarySerializer.GetBinarySerializedSize(CurrentHorizonData);
				num += Primitives.SerializedSizeOfUInt32Array(NextHorizonHashes);
				num += ByteArrayBinarySerializer.GetBinarySerializedSize(NextHorizonData);
				return num + ByteArrayBinarySerializer.GetBinarySerializedSize(LastWindow);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}

	protected override void ReadManagedChildElements(SerializationReader reader)
	{
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 1)
			{
				SignatureGenerator = SignatureGenerator.Deserialize(serializationReader);
			}
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		if (childElementId == 1)
		{
			return typeof(DelayLoadedSerializationElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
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
