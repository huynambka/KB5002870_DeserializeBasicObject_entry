using System;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class QueryChangesRequestTelemetryElement : SerializationElementAuto
{
	public ulong FileSize { get; set; }

	public ulong TotalBlobsRead { get; set; }

	public ulong TotalBytesRead { get; set; }

	public ulong TotalBlobsWritten { get; set; }

	public ulong TotalBytesWritten { get; set; }

	public ulong TotalBlobsDeleted { get; set; }

	public bool NoChanges { get; set; }

	public bool IsPartialDownload { get; set; }

	public bool IsPartialMrtResult { get; set; }

	public bool AllowFragments { get; set; }

	public bool IncludeFilteredOutInKnowledge { get; set; }

	public bool RoundInputKnowledgeToWholeCellChanges { get; set; }

	public bool ReturnFileHash { get; set; }

	public bool UsedGraphTraversal { get; set; }

	public bool CheckForFileExists { get; set; }

	public bool UserContentEquivalentVersionOk { get; set; }

	public bool UserContentEquivalentVersionReturned { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public ulong ResponseStreamSize { get; set; }

	public Cobalt.Filter Filter { get; set; }

	public Cobalt.VersionToken Version { get; set; }

	public ResourceConsumptionMetrics QueryChangesGraphTraversalResourceMetrics { get; set; }

	public Knowledge Knowledge { get; set; }

	public Knowledge LearnedKnowledge { get; set; }

	public static QueryChangesRequestTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		QueryChangesRequestTelemetryElement queryChangesRequestTelemetryElement = new QueryChangesRequestTelemetryElement();
		queryChangesRequestTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return queryChangesRequestTelemetryElement;
	}

	public static QueryChangesRequestTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		QueryChangesRequestTelemetryElement queryChangesRequestTelemetryElement = new QueryChangesRequestTelemetryElement();
		queryChangesRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return queryChangesRequestTelemetryElement;
	}

	public static QueryChangesRequestTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		QueryChangesRequestTelemetryElement queryChangesRequestTelemetryElement = new QueryChangesRequestTelemetryElement();
		queryChangesRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return queryChangesRequestTelemetryElement;
	}

	public static QueryChangesRequestTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		QueryChangesRequestTelemetryElement queryChangesRequestTelemetryElement = new QueryChangesRequestTelemetryElement();
		queryChangesRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return queryChangesRequestTelemetryElement;
	}

	public static QueryChangesRequestTelemetryElement Deserialize(SerializationReader reader)
	{
		QueryChangesRequestTelemetryElement queryChangesRequestTelemetryElement = new QueryChangesRequestTelemetryElement();
		queryChangesRequestTelemetryElement.ReadFromReader(reader);
		return queryChangesRequestTelemetryElement;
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
		FileSize = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		TotalBlobsRead = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		TotalBytesRead = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		TotalBlobsWritten = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		TotalBytesWritten = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		TotalBlobsDeleted = UInt64BinarySerializer.ReadFromBinary(reader);
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		NoChanges = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		IsPartialDownload = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		IsPartialMrtResult = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		AllowFragments = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		IncludeFilteredOutInKnowledge = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		RoundInputKnowledgeToWholeCellChanges = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		ReturnFileHash = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		UsedGraphTraversal = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		CheckForFileExists = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		UserContentEquivalentVersionOk = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		UserContentEquivalentVersionReturned = bitReader.ReadBits(1) != 0;
		if (bitReader.CanRead(5, positionEndOfItems))
		{
			ReservedMustBeZero = bitReader.ReadBits(5);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				ResponseStreamSize = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		BitWriter bitWriter = new BitWriter(binaryWriter.BinaryWriter);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, FileSize);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalBlobsRead);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalBytesRead);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalBlobsWritten);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalBytesWritten);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalBlobsDeleted);
		bitWriter.WriteBits((ulong)(NoChanges ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(IsPartialDownload ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(IsPartialMrtResult ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(AllowFragments ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(IncludeFilteredOutInKnowledge ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(RoundInputKnowledgeToWholeCellChanges ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(ReturnFileHash ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(UsedGraphTraversal ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(CheckForFileExists ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(UserContentEquivalentVersionOk ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(UserContentEquivalentVersionReturned ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 5);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ResponseStreamSize);
		if (Filter != null)
		{
			Filter.Serialize(writer, 1);
		}
		if (Version != null)
		{
			Version.Serialize(writer, 2);
		}
		if (QueryChangesGraphTraversalResourceMetrics != null)
		{
			QueryChangesGraphTraversalResourceMetrics.Serialize(writer, 3);
		}
		if (Knowledge != null)
		{
			Knowledge.Serialize(writer, 4);
		}
		if (LearnedKnowledge != null)
		{
			LearnedKnowledge.Serialize(writer, 5);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(FileSize);
				num += UInt64BinarySerializer.GetBinarySerializedSize(TotalBlobsRead);
				num += UInt64BinarySerializer.GetBinarySerializedSize(TotalBytesRead);
				num += UInt64BinarySerializer.GetBinarySerializedSize(TotalBlobsWritten);
				num += UInt64BinarySerializer.GetBinarySerializedSize(TotalBytesWritten);
				num += UInt64BinarySerializer.GetBinarySerializedSize(TotalBlobsDeleted);
				num += UInt64BinarySerializer.GetBinarySerializedSize(ResponseStreamSize);
				return num + 2;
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
				Filter = Cobalt.Filter.Deserialize(serializationReader);
				break;
			case 2:
				Version = Cobalt.VersionToken.Deserialize(serializationReader);
				break;
			case 3:
				QueryChangesGraphTraversalResourceMetrics = ResourceConsumptionMetrics.Deserialize(serializationReader);
				break;
			case 4:
				Knowledge = Knowledge.Deserialize(serializationReader);
				break;
			case 5:
				LearnedKnowledge = Knowledge.Deserialize(serializationReader);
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
		case 3:
			return typeof(DelayLoadedSerializationElement);
		case 4:
			return typeof(DelayLoadedSerializationElement);
		case 5:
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
