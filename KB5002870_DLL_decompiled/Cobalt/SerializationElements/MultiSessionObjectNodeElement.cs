using System;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements;

public class MultiSessionObjectNodeElement : SerializationElementAuto
{
	public ArrayGuid SessionId { get; set; }

	public ulong SessionExpirationTicks { get; set; }

	public bool IsPendingDataComplete { get; set; }

	public bool UseExpectedFinalLength { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public Atom PendingData { get; set; }

	public ulong DataStreamPostitionStart { get; set; }

	public ulong AnalysisStreamPostitionStart { get; set; }

	public Range PendingChunkPosition { get; set; }

	public ulong ExpectedFinalLength { get; set; }

	public UnitOfChangeAnalyzer UnitOfChangeAnalyzer { get; set; }

	public GenericFdaIncrementalShreddingMetrics Metrics { get; set; }

	public static MultiSessionObjectNodeElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		MultiSessionObjectNodeElement multiSessionObjectNodeElement = new MultiSessionObjectNodeElement();
		multiSessionObjectNodeElement.ReadFromReader(new BinarySerializationReader(reader));
		return multiSessionObjectNodeElement;
	}

	public static MultiSessionObjectNodeElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MultiSessionObjectNodeElement multiSessionObjectNodeElement = new MultiSessionObjectNodeElement();
		multiSessionObjectNodeElement.ReadFromReader(binarySerializationReader);
		return multiSessionObjectNodeElement;
	}

	public static MultiSessionObjectNodeElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MultiSessionObjectNodeElement multiSessionObjectNodeElement = new MultiSessionObjectNodeElement();
		multiSessionObjectNodeElement.ReadFromReader(binarySerializationReader);
		return multiSessionObjectNodeElement;
	}

	public static MultiSessionObjectNodeElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MultiSessionObjectNodeElement multiSessionObjectNodeElement = new MultiSessionObjectNodeElement();
		multiSessionObjectNodeElement.ReadFromReader(binarySerializationReader);
		return multiSessionObjectNodeElement;
	}

	public static MultiSessionObjectNodeElement Deserialize(SerializationReader reader)
	{
		MultiSessionObjectNodeElement multiSessionObjectNodeElement = new MultiSessionObjectNodeElement();
		multiSessionObjectNodeElement.ReadFromReader(reader);
		return multiSessionObjectNodeElement;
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
		SessionId = ArrayGuid.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		SessionExpirationTicks = UInt64BinarySerializer.ReadFromBinary(reader);
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		IsPendingDataComplete = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		UseExpectedFinalLength = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(6, positionEndOfItems))
		{
			return;
		}
		ReservedMustBeZero = bitReader.ReadBits(6);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		PendingData = Atom.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		DataStreamPostitionStart = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		AnalysisStreamPostitionStart = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			PendingChunkPosition = Range.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				ExpectedFinalLength = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		BitWriter bitWriter = new BitWriter(binaryWriter.BinaryWriter);
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, SessionId);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, SessionExpirationTicks);
		bitWriter.WriteBits((ulong)(IsPendingDataComplete ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(UseExpectedFinalLength ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 6);
		Atom.WriteToBinary(binaryWriter.BinaryWriter, PendingData);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, DataStreamPostitionStart);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, AnalysisStreamPostitionStart);
		Range.WriteToBinary(binaryWriter.BinaryWriter, PendingChunkPosition);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ExpectedFinalLength);
		if (UnitOfChangeAnalyzer != null)
		{
			UnitOfChangeAnalyzer.Serialize(writer, 1);
		}
		if (Metrics != null)
		{
			Metrics.Serialize(writer, 2);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += ArrayGuid.GetBinarySerializedSize(SessionId);
				num += UInt64BinarySerializer.GetBinarySerializedSize(SessionExpirationTicks);
				num += Atom.GetBinarySerializedSize(PendingData);
				num++;
				num += UInt64BinarySerializer.GetBinarySerializedSize(DataStreamPostitionStart);
				num += UInt64BinarySerializer.GetBinarySerializedSize(AnalysisStreamPostitionStart);
				num += Range.GetBinarySerializedSize(PendingChunkPosition);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(ExpectedFinalLength);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}

	protected override void ReadManagedChildElements(SerializationReader reader)
	{
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			switch (serializationReader.ElementId)
			{
			case 1:
				UnitOfChangeAnalyzer = UnitOfChangeAnalyzer.Deserialize(serializationReader);
				break;
			case 2:
				Metrics = GenericFdaIncrementalShreddingMetrics.Deserialize(serializationReader);
				break;
			}
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 1:
			return typeof(DelayLoadedSerializationElement);
		case 2:
			return typeof(DelayLoadedSerializationElement);
		default:
			if (throwIfNotFound)
			{
				throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
			}
			return null;
		}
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
