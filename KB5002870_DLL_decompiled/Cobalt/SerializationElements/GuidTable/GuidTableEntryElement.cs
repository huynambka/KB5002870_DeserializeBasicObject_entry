using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.GuidTable;

public class GuidTableEntryElement : SerializationElementManual
{
	public ulong Index { get; set; }

	public ArrayGuid Guid { get; set; }

	public static GuidTableEntryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		GuidTableEntryElement guidTableEntryElement = new GuidTableEntryElement();
		guidTableEntryElement.ReadFromReader(new BinarySerializationReader(reader));
		return guidTableEntryElement;
	}

	public static GuidTableEntryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GuidTableEntryElement guidTableEntryElement = new GuidTableEntryElement();
		guidTableEntryElement.ReadFromReader(binarySerializationReader);
		return guidTableEntryElement;
	}

	public static GuidTableEntryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GuidTableEntryElement guidTableEntryElement = new GuidTableEntryElement();
		guidTableEntryElement.ReadFromReader(binarySerializationReader);
		return guidTableEntryElement;
	}

	public static GuidTableEntryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GuidTableEntryElement guidTableEntryElement = new GuidTableEntryElement();
		guidTableEntryElement.ReadFromReader(binarySerializationReader);
		return guidTableEntryElement;
	}

	public static GuidTableEntryElement Deserialize(SerializationReader reader)
	{
		GuidTableEntryElement guidTableEntryElement = new GuidTableEntryElement();
		guidTableEntryElement.ReadFromReader(reader);
		return guidTableEntryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			Index = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Guid = ArrayGuid.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Index);
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, Guid);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(Index);
				return num + ArrayGuid.GetBinarySerializedSize(Guid);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
