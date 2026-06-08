using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class StreamFragmentUpdateRequestTelemetryElement : SerializationElementManual
{
	public ArrayGuid SessionId { get; set; }

	public ulong TotalBlobsRead { get; set; }

	public ulong TotalBytesRead { get; set; }

	public ulong TotalBlobsWritten { get; set; }

	public ulong TotalBytesWritten { get; set; }

	public ulong TotalBlobsDeleted { get; set; }

	public static StreamFragmentUpdateRequestTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		StreamFragmentUpdateRequestTelemetryElement streamFragmentUpdateRequestTelemetryElement = new StreamFragmentUpdateRequestTelemetryElement();
		streamFragmentUpdateRequestTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return streamFragmentUpdateRequestTelemetryElement;
	}

	public static StreamFragmentUpdateRequestTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StreamFragmentUpdateRequestTelemetryElement streamFragmentUpdateRequestTelemetryElement = new StreamFragmentUpdateRequestTelemetryElement();
		streamFragmentUpdateRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return streamFragmentUpdateRequestTelemetryElement;
	}

	public static StreamFragmentUpdateRequestTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StreamFragmentUpdateRequestTelemetryElement streamFragmentUpdateRequestTelemetryElement = new StreamFragmentUpdateRequestTelemetryElement();
		streamFragmentUpdateRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return streamFragmentUpdateRequestTelemetryElement;
	}

	public static StreamFragmentUpdateRequestTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StreamFragmentUpdateRequestTelemetryElement streamFragmentUpdateRequestTelemetryElement = new StreamFragmentUpdateRequestTelemetryElement();
		streamFragmentUpdateRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return streamFragmentUpdateRequestTelemetryElement;
	}

	public static StreamFragmentUpdateRequestTelemetryElement Deserialize(SerializationReader reader)
	{
		StreamFragmentUpdateRequestTelemetryElement streamFragmentUpdateRequestTelemetryElement = new StreamFragmentUpdateRequestTelemetryElement();
		streamFragmentUpdateRequestTelemetryElement.ReadFromReader(reader);
		return streamFragmentUpdateRequestTelemetryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		SessionId = ArrayGuid.ReadFromBinary(reader);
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
		if (reader.LogicalPosition < positionEndOfItems)
		{
			TotalBytesWritten = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				TotalBlobsDeleted = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, SessionId);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalBlobsRead);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalBytesRead);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalBlobsWritten);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalBytesWritten);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalBlobsDeleted);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += ArrayGuid.GetBinarySerializedSize(SessionId);
				num += UInt64BinarySerializer.GetBinarySerializedSize(TotalBlobsRead);
				num += UInt64BinarySerializer.GetBinarySerializedSize(TotalBytesRead);
				num += UInt64BinarySerializer.GetBinarySerializedSize(TotalBlobsWritten);
				num += UInt64BinarySerializer.GetBinarySerializedSize(TotalBytesWritten);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(TotalBlobsDeleted);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
