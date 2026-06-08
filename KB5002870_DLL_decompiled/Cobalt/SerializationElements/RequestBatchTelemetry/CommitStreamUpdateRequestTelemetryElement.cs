using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class CommitStreamUpdateRequestTelemetryElement : SerializationElementManual
{
	public ArrayGuid SessionId { get; set; }

	public ulong OldFileSize { get; set; }

	public ulong NewFileSize { get; set; }

	public ulong TotalBlobsRead { get; set; }

	public ulong TotalBytesRead { get; set; }

	public ulong TotalBlobsWritten { get; set; }

	public ulong TotalBytesWritten { get; set; }

	public ulong TotalBlobsDeleted { get; set; }

	public static CommitStreamUpdateRequestTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		CommitStreamUpdateRequestTelemetryElement commitStreamUpdateRequestTelemetryElement = new CommitStreamUpdateRequestTelemetryElement();
		commitStreamUpdateRequestTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return commitStreamUpdateRequestTelemetryElement;
	}

	public static CommitStreamUpdateRequestTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CommitStreamUpdateRequestTelemetryElement commitStreamUpdateRequestTelemetryElement = new CommitStreamUpdateRequestTelemetryElement();
		commitStreamUpdateRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return commitStreamUpdateRequestTelemetryElement;
	}

	public static CommitStreamUpdateRequestTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CommitStreamUpdateRequestTelemetryElement commitStreamUpdateRequestTelemetryElement = new CommitStreamUpdateRequestTelemetryElement();
		commitStreamUpdateRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return commitStreamUpdateRequestTelemetryElement;
	}

	public static CommitStreamUpdateRequestTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CommitStreamUpdateRequestTelemetryElement commitStreamUpdateRequestTelemetryElement = new CommitStreamUpdateRequestTelemetryElement();
		commitStreamUpdateRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return commitStreamUpdateRequestTelemetryElement;
	}

	public static CommitStreamUpdateRequestTelemetryElement Deserialize(SerializationReader reader)
	{
		CommitStreamUpdateRequestTelemetryElement commitStreamUpdateRequestTelemetryElement = new CommitStreamUpdateRequestTelemetryElement();
		commitStreamUpdateRequestTelemetryElement.ReadFromReader(reader);
		return commitStreamUpdateRequestTelemetryElement;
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
		OldFileSize = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		NewFileSize = UInt64BinarySerializer.ReadFromBinary(reader);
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
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, OldFileSize);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, NewFileSize);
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
				num += UInt64BinarySerializer.GetBinarySerializedSize(OldFileSize);
				num += UInt64BinarySerializer.GetBinarySerializedSize(NewFileSize);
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
