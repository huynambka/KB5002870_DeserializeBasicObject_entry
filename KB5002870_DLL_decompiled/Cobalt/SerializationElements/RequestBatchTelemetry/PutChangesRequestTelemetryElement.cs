using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class PutChangesRequestTelemetryElement : SerializationElementManual
{
	public ulong OldFileSize { get; set; }

	public ulong NewFileSize { get; set; }

	public ulong TotalBlobsRead { get; set; }

	public ulong TotalBytesRead { get; set; }

	public ulong TotalBlobsWritten { get; set; }

	public ulong TotalBytesWritten { get; set; }

	public ulong TotalBlobsDeleted { get; set; }

	public ulong MrtId { get; set; }

	public ulong MrtSequenceNumber { get; set; }

	public bool NoChanges { get; set; }

	public bool IsPartialUpload { get; set; }

	public bool NewMrtSupported { get; set; }

	public bool IsPartialMrt { get; set; }

	public bool IsLastPartialMrt { get; set; }

	public bool ImplyNullExpectedIfNoMapping { get; set; }

	public bool RequireStorageMappingsRooted { get; set; }

	public bool FavorCoherencyFailureOverNotFound { get; set; }

	public bool ExtendedCoherencyUpdate { get; set; }

	public bool ReturnAppliedStorageIndexIdEntries { get; set; }

	public bool ReturnDataElementsAdded { get; set; }

	public bool CheckForIdReuse { get; set; }

	public bool CoherencyCheckOnlyAppliedIndexEntries { get; set; }

	public bool FullFileReplacePut { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public ulong RequestStreamSize { get; set; }

	public VersioningBehavior RequestedVersioningBehavior { get; set; }

	public static PutChangesRequestTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		PutChangesRequestTelemetryElement putChangesRequestTelemetryElement = new PutChangesRequestTelemetryElement();
		putChangesRequestTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return putChangesRequestTelemetryElement;
	}

	public static PutChangesRequestTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PutChangesRequestTelemetryElement putChangesRequestTelemetryElement = new PutChangesRequestTelemetryElement();
		putChangesRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return putChangesRequestTelemetryElement;
	}

	public static PutChangesRequestTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PutChangesRequestTelemetryElement putChangesRequestTelemetryElement = new PutChangesRequestTelemetryElement();
		putChangesRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return putChangesRequestTelemetryElement;
	}

	public static PutChangesRequestTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PutChangesRequestTelemetryElement putChangesRequestTelemetryElement = new PutChangesRequestTelemetryElement();
		putChangesRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return putChangesRequestTelemetryElement;
	}

	public static PutChangesRequestTelemetryElement Deserialize(SerializationReader reader)
	{
		PutChangesRequestTelemetryElement putChangesRequestTelemetryElement = new PutChangesRequestTelemetryElement();
		putChangesRequestTelemetryElement.ReadFromReader(reader);
		return putChangesRequestTelemetryElement;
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
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		MrtId = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		MrtSequenceNumber = UInt64BinarySerializer.ReadFromBinary(reader);
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		NoChanges = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		IsPartialUpload = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		NewMrtSupported = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		IsPartialMrt = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		IsLastPartialMrt = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		ImplyNullExpectedIfNoMapping = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		RequireStorageMappingsRooted = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		FavorCoherencyFailureOverNotFound = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		ExtendedCoherencyUpdate = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		ReturnAppliedStorageIndexIdEntries = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		ReturnDataElementsAdded = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		CheckForIdReuse = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		CoherencyCheckOnlyAppliedIndexEntries = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		FullFileReplacePut = bitReader.ReadBits(1) != 0;
		if (!bitReader.CanRead(2, positionEndOfItems))
		{
			return;
		}
		ReservedMustBeZero = bitReader.ReadBits(2);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			RequestStreamSize = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				RequestedVersioningBehavior = (VersioningBehavior)UInt32BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		BitWriter bitWriter = new BitWriter(binaryWriter.BinaryWriter);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, OldFileSize);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, NewFileSize);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalBlobsRead);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalBytesRead);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalBlobsWritten);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalBytesWritten);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalBlobsDeleted);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, MrtId);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, MrtSequenceNumber);
		bitWriter.WriteBits((ulong)(NoChanges ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(IsPartialUpload ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(NewMrtSupported ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(IsPartialMrt ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(IsLastPartialMrt ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(ImplyNullExpectedIfNoMapping ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(RequireStorageMappingsRooted ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(FavorCoherencyFailureOverNotFound ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(ExtendedCoherencyUpdate ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(ReturnAppliedStorageIndexIdEntries ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(ReturnDataElementsAdded ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(CheckForIdReuse ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(CoherencyCheckOnlyAppliedIndexEntries ? 1 : 0), 1);
		bitWriter.WriteBits((ulong)(FullFileReplacePut ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 2);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, RequestStreamSize);
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)RequestedVersioningBehavior);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(OldFileSize);
				num += UInt64BinarySerializer.GetBinarySerializedSize(NewFileSize);
				num += UInt64BinarySerializer.GetBinarySerializedSize(TotalBlobsRead);
				num += UInt64BinarySerializer.GetBinarySerializedSize(TotalBytesRead);
				num += UInt64BinarySerializer.GetBinarySerializedSize(TotalBlobsWritten);
				num += UInt64BinarySerializer.GetBinarySerializedSize(TotalBytesWritten);
				num += UInt64BinarySerializer.GetBinarySerializedSize(TotalBlobsDeleted);
				num += UInt64BinarySerializer.GetBinarySerializedSize(MrtId);
				num += UInt64BinarySerializer.GetBinarySerializedSize(MrtSequenceNumber);
				num += UInt64BinarySerializer.GetBinarySerializedSize(RequestStreamSize);
				num += 2;
				return num + UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)RequestedVersioningBehavior));
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
