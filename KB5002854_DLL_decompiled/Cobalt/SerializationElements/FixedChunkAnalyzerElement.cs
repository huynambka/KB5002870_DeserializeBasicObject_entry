using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements;

public class FixedChunkAnalyzerElement : SerializationElementAuto
{
	public ulong ChunkSize { get; set; }

	public ulong NextChunkStart { get; set; }

	public ulong CurrentInputLimit { get; set; }

	public bool ReachedEndOfInput { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public SignatureGenerator SignatureGenerator { get; set; }

	public static FixedChunkAnalyzerElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		FixedChunkAnalyzerElement fixedChunkAnalyzerElement = new FixedChunkAnalyzerElement();
		fixedChunkAnalyzerElement.ReadFromReader(new BinarySerializationReader(reader));
		return fixedChunkAnalyzerElement;
	}

	public static FixedChunkAnalyzerElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FixedChunkAnalyzerElement fixedChunkAnalyzerElement = new FixedChunkAnalyzerElement();
		fixedChunkAnalyzerElement.ReadFromReader(binarySerializationReader);
		return fixedChunkAnalyzerElement;
	}

	public static FixedChunkAnalyzerElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FixedChunkAnalyzerElement fixedChunkAnalyzerElement = new FixedChunkAnalyzerElement();
		fixedChunkAnalyzerElement.ReadFromReader(binarySerializationReader);
		return fixedChunkAnalyzerElement;
	}

	public static FixedChunkAnalyzerElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FixedChunkAnalyzerElement fixedChunkAnalyzerElement = new FixedChunkAnalyzerElement();
		fixedChunkAnalyzerElement.ReadFromReader(binarySerializationReader);
		return fixedChunkAnalyzerElement;
	}

	public static FixedChunkAnalyzerElement Deserialize(SerializationReader reader)
	{
		FixedChunkAnalyzerElement fixedChunkAnalyzerElement = new FixedChunkAnalyzerElement();
		fixedChunkAnalyzerElement.ReadFromReader(reader);
		return fixedChunkAnalyzerElement;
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
		ChunkSize = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		NextChunkStart = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		CurrentInputLimit = UInt64BinarySerializer.ReadFromBinary(reader);
		if (bitReader.CanRead(1, positionEndOfItems))
		{
			ReachedEndOfInput = bitReader.ReadBits(1) != 0;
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
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ChunkSize);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, NextChunkStart);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CurrentInputLimit);
		bitWriter.WriteBits((ulong)(ReachedEndOfInput ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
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
				num += UInt64BinarySerializer.GetBinarySerializedSize(ChunkSize);
				num += UInt64BinarySerializer.GetBinarySerializedSize(NextChunkStart);
				num += UInt64BinarySerializer.GetBinarySerializedSize(CurrentInputLimit);
				return num + 1;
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
