using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class StreamStorageTelemetryElement : SerializationElementAuto
{
	public StreamStorageOperationKind OperationKind { get; set; }

	public FileType.KnownId KnownFileTypeId { get; set; }

	public string FileExtension { get; set; }

	public ArrayGuid SiteId { get; set; }

	public ArrayGuid DocId { get; set; }

	public string StreamPath { get; set; }

	public BxStoreUser.StoreSchema StoreSchema { get; set; }

	public ulong StreamLengthBefore { get; set; }

	public ulong StreamLengthAfter { get; set; }

	public ulong BxStoreVersionInfo { get; set; }

	public CompactUserAgent UserAgent { get; set; }

	public Cobalt.BuildNumber ServerBuildNumber { get; set; }

	public PerformanceTrace ExecutionPerformanceTrace { get; set; }

	public Cobalt.Error Result { get; set; }

	public static StreamStorageTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		StreamStorageTelemetryElement streamStorageTelemetryElement = new StreamStorageTelemetryElement();
		streamStorageTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return streamStorageTelemetryElement;
	}

	public static StreamStorageTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StreamStorageTelemetryElement streamStorageTelemetryElement = new StreamStorageTelemetryElement();
		streamStorageTelemetryElement.ReadFromReader(binarySerializationReader);
		return streamStorageTelemetryElement;
	}

	public static StreamStorageTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StreamStorageTelemetryElement streamStorageTelemetryElement = new StreamStorageTelemetryElement();
		streamStorageTelemetryElement.ReadFromReader(binarySerializationReader);
		return streamStorageTelemetryElement;
	}

	public static StreamStorageTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StreamStorageTelemetryElement streamStorageTelemetryElement = new StreamStorageTelemetryElement();
		streamStorageTelemetryElement.ReadFromReader(binarySerializationReader);
		return streamStorageTelemetryElement;
	}

	public static StreamStorageTelemetryElement Deserialize(SerializationReader reader)
	{
		StreamStorageTelemetryElement streamStorageTelemetryElement = new StreamStorageTelemetryElement();
		streamStorageTelemetryElement.ReadFromReader(reader);
		return streamStorageTelemetryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		OperationKind = (StreamStorageOperationKind)checked((int)UInt32BinarySerializer.ReadFromBinary(reader));
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		KnownFileTypeId = (FileType.KnownId)UInt32BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		FileExtension = StringBinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		SiteId = ArrayGuid.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		DocId = ArrayGuid.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		StreamPath = StringBinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		StoreSchema = (BxStoreUser.StoreSchema)checked((int)UInt32BinarySerializer.ReadFromBinary(reader));
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		StreamLengthBefore = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			StreamLengthAfter = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				BxStoreVersionInfo = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, checked((uint)OperationKind));
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)KnownFileTypeId);
		StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, FileExtension);
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, SiteId);
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, DocId);
		StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, StreamPath);
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, checked((uint)StoreSchema));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, StreamLengthBefore);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, StreamLengthAfter);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, BxStoreVersionInfo);
		if (UserAgent != null)
		{
			UserAgent.Serialize(writer, 1);
		}
		_ = ServerBuildNumber;
		ServerBuildNumber.Serialize(writer, 9);
		if (ExecutionPerformanceTrace != null)
		{
			ExecutionPerformanceTrace.Serialize(writer, 10);
		}
		if (Result != null)
		{
			Result.Serialize(writer, 11);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt32BinarySerializer.GetBinarySerializedSize((uint)OperationKind);
				num += UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)KnownFileTypeId));
				num += StringBinarySerializer.GetBinarySerializedSize(FileExtension);
				num += ArrayGuid.GetBinarySerializedSize(SiteId);
				num += ArrayGuid.GetBinarySerializedSize(DocId);
				num += StringBinarySerializer.GetBinarySerializedSize(StreamPath);
				num += UInt32BinarySerializer.GetBinarySerializedSize((uint)StoreSchema);
				num += UInt64BinarySerializer.GetBinarySerializedSize(StreamLengthBefore);
				num += UInt64BinarySerializer.GetBinarySerializedSize(StreamLengthAfter);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(BxStoreVersionInfo);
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
				UserAgent = CompactUserAgent.Deserialize(serializationReader);
				break;
			case 9:
				ServerBuildNumber = Cobalt.BuildNumber.Deserialize(serializationReader);
				break;
			case 10:
				ExecutionPerformanceTrace = PerformanceTrace.Deserialize(serializationReader);
				break;
			case 11:
				Result = Cobalt.Error.Deserialize(serializationReader);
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
		case 9:
			return typeof(DelayLoadedSerializationElement);
		case 10:
			return typeof(DelayLoadedSerializationElement);
		case 11:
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
