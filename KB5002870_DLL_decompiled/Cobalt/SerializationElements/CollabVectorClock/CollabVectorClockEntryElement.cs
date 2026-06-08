using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.CollabVectorClock;

public class CollabVectorClockEntryElement : SerializationElementManual
{
	public ArrayGuid ClientId { get; set; }

	public ArrayGuid ClockPrefix { get; set; }

	public uint ClockValue { get; set; }

	public DateTime LastModified { get; set; }

	public static CollabVectorClockEntryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		CollabVectorClockEntryElement collabVectorClockEntryElement = new CollabVectorClockEntryElement();
		collabVectorClockEntryElement.ReadFromReader(new BinarySerializationReader(reader));
		return collabVectorClockEntryElement;
	}

	public static CollabVectorClockEntryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CollabVectorClockEntryElement collabVectorClockEntryElement = new CollabVectorClockEntryElement();
		collabVectorClockEntryElement.ReadFromReader(binarySerializationReader);
		return collabVectorClockEntryElement;
	}

	public static CollabVectorClockEntryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CollabVectorClockEntryElement collabVectorClockEntryElement = new CollabVectorClockEntryElement();
		collabVectorClockEntryElement.ReadFromReader(binarySerializationReader);
		return collabVectorClockEntryElement;
	}

	public static CollabVectorClockEntryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CollabVectorClockEntryElement collabVectorClockEntryElement = new CollabVectorClockEntryElement();
		collabVectorClockEntryElement.ReadFromReader(binarySerializationReader);
		return collabVectorClockEntryElement;
	}

	public static CollabVectorClockEntryElement Deserialize(SerializationReader reader)
	{
		CollabVectorClockEntryElement collabVectorClockEntryElement = new CollabVectorClockEntryElement();
		collabVectorClockEntryElement.ReadFromReader(reader);
		return collabVectorClockEntryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		ClientId = ArrayGuid.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		ClockPrefix = ArrayGuid.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			ClockValue = UInt32BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				LastModified = DateTimeBinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, ClientId);
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, ClockPrefix);
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ClockValue);
		DateTimeBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, LastModified);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += ArrayGuid.GetBinarySerializedSize(ClientId);
				num += ArrayGuid.GetBinarySerializedSize(ClockPrefix);
				num += UInt32BinarySerializer.GetBinarySerializedSize(ClockValue);
				return num + DateTimeBinarySerializer.GetBinarySerializedSize(LastModified);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
