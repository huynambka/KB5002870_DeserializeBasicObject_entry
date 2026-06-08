using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.PutTelemetry;

public class StsMrtElement : SerializationElementManual
{
	public ulong MrtId { get; set; }

	public ulong MrtSequenceNumber { get; set; }

	public static StsMrtElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		StsMrtElement stsMrtElement = new StsMrtElement();
		stsMrtElement.ReadFromReader(new BinarySerializationReader(reader));
		return stsMrtElement;
	}

	public static StsMrtElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StsMrtElement stsMrtElement = new StsMrtElement();
		stsMrtElement.ReadFromReader(binarySerializationReader);
		return stsMrtElement;
	}

	public static StsMrtElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StsMrtElement stsMrtElement = new StsMrtElement();
		stsMrtElement.ReadFromReader(binarySerializationReader);
		return stsMrtElement;
	}

	public static StsMrtElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StsMrtElement stsMrtElement = new StsMrtElement();
		stsMrtElement.ReadFromReader(binarySerializationReader);
		return stsMrtElement;
	}

	public static StsMrtElement Deserialize(SerializationReader reader)
	{
		StsMrtElement stsMrtElement = new StsMrtElement();
		stsMrtElement.ReadFromReader(reader);
		return stsMrtElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			MrtId = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				MrtSequenceNumber = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, MrtId);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, MrtSequenceNumber);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(MrtId);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(MrtSequenceNumber);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
