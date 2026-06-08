using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.FilterMax;

public class FilterMaxAnalyzerElement : SerializationElementAuto
{
	public bool NoMoreChunks { get; set; }

	public bool IncompleteLeftWindow { get; set; }

	public bool PerformingSlide { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public ulong Cursor { get; set; }

	public ulong LastChunkStart { get; set; }

	public ulong LastMax { get; set; }

	public Cobalt.HashValues HashValues { get; set; }

	public static FilterMaxAnalyzerElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		FilterMaxAnalyzerElement filterMaxAnalyzerElement = new FilterMaxAnalyzerElement();
		filterMaxAnalyzerElement.ReadFromReader(new BinarySerializationReader(reader));
		return filterMaxAnalyzerElement;
	}

	public static FilterMaxAnalyzerElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FilterMaxAnalyzerElement filterMaxAnalyzerElement = new FilterMaxAnalyzerElement();
		filterMaxAnalyzerElement.ReadFromReader(binarySerializationReader);
		return filterMaxAnalyzerElement;
	}

	public static FilterMaxAnalyzerElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FilterMaxAnalyzerElement filterMaxAnalyzerElement = new FilterMaxAnalyzerElement();
		filterMaxAnalyzerElement.ReadFromReader(binarySerializationReader);
		return filterMaxAnalyzerElement;
	}

	public static FilterMaxAnalyzerElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FilterMaxAnalyzerElement filterMaxAnalyzerElement = new FilterMaxAnalyzerElement();
		filterMaxAnalyzerElement.ReadFromReader(binarySerializationReader);
		return filterMaxAnalyzerElement;
	}

	public static FilterMaxAnalyzerElement Deserialize(SerializationReader reader)
	{
		FilterMaxAnalyzerElement filterMaxAnalyzerElement = new FilterMaxAnalyzerElement();
		filterMaxAnalyzerElement.ReadFromReader(reader);
		return filterMaxAnalyzerElement;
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
		NoMoreChunks = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		IncompleteLeftWindow = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		PerformingSlide = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(5, positionEndOfItems))
		{
			return;
		}
		ReservedMustBeZero = bitReader.ReadBits(5);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Cursor = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			LastChunkStart = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				LastMax = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		BitWriter bitWriter = new BitWriter(binaryWriter.BinaryWriter);
		bitWriter.WriteBits((ulong)(NoMoreChunks ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(IncompleteLeftWindow ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(PerformingSlide ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 5);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Cursor);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, LastChunkStart);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, LastMax);
		if (HashValues != null)
		{
			HashValues.Serialize(writer, 1);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(Cursor);
				num++;
				num += UInt64BinarySerializer.GetBinarySerializedSize(LastChunkStart);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(LastMax);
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
				HashValues = Cobalt.HashValues.Deserialize(serializationReader);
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
