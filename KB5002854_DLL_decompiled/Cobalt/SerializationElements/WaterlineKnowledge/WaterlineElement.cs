using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.WaterlineKnowledge;

public class WaterlineElement : SerializationElementManual
{
	public ExtendedGuid WaterlineId { get; set; }

	public ulong Waterline { get; set; }

	public static WaterlineElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		WaterlineElement waterlineElement = new WaterlineElement();
		waterlineElement.ReadFromReader(new BinarySerializationReader(reader));
		return waterlineElement;
	}

	public static WaterlineElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		WaterlineElement waterlineElement = new WaterlineElement();
		waterlineElement.ReadFromReader(binarySerializationReader);
		return waterlineElement;
	}

	public static WaterlineElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		WaterlineElement waterlineElement = new WaterlineElement();
		waterlineElement.ReadFromReader(binarySerializationReader);
		return waterlineElement;
	}

	public static WaterlineElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		WaterlineElement waterlineElement = new WaterlineElement();
		waterlineElement.ReadFromReader(binarySerializationReader);
		return waterlineElement;
	}

	public static WaterlineElement Deserialize(SerializationReader reader)
	{
		WaterlineElement waterlineElement = new WaterlineElement();
		waterlineElement.ReadFromReader(reader);
		return waterlineElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			WaterlineId = ExtendedGuid.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Waterline = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		ExtendedGuid.WriteToBinary(binaryWriter.BinaryWriter, WaterlineId);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Waterline);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += ExtendedGuid.GetBinarySerializedSize(WaterlineId);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(Waterline);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
