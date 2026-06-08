using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.FragmentKnowledge;

public class FragmentDescriptorElement : SerializationElementManual
{
	public DataElementId DataElementId { get; set; }

	public ulong DataElementSize { get; set; }

	public Range FragmentRange { get; set; }

	public static FragmentDescriptorElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		FragmentDescriptorElement fragmentDescriptorElement = new FragmentDescriptorElement();
		fragmentDescriptorElement.ReadFromReader(new BinarySerializationReader(reader));
		return fragmentDescriptorElement;
	}

	public static FragmentDescriptorElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FragmentDescriptorElement fragmentDescriptorElement = new FragmentDescriptorElement();
		fragmentDescriptorElement.ReadFromReader(binarySerializationReader);
		return fragmentDescriptorElement;
	}

	public static FragmentDescriptorElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FragmentDescriptorElement fragmentDescriptorElement = new FragmentDescriptorElement();
		fragmentDescriptorElement.ReadFromReader(binarySerializationReader);
		return fragmentDescriptorElement;
	}

	public static FragmentDescriptorElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FragmentDescriptorElement fragmentDescriptorElement = new FragmentDescriptorElement();
		fragmentDescriptorElement.ReadFromReader(binarySerializationReader);
		return fragmentDescriptorElement;
	}

	public static FragmentDescriptorElement Deserialize(SerializationReader reader)
	{
		FragmentDescriptorElement fragmentDescriptorElement = new FragmentDescriptorElement();
		fragmentDescriptorElement.ReadFromReader(reader);
		return fragmentDescriptorElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		DataElementId = DataElementId.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			DataElementSize = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				FragmentRange = Range.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		DataElementId.WriteToBinary(binaryWriter.BinaryWriter, DataElementId);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, DataElementSize);
		Range.WriteToBinary(binaryWriter.BinaryWriter, FragmentRange);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += DataElementId.GetBinarySerializedSize(DataElementId);
				num += UInt64BinarySerializer.GetBinarySerializedSize(DataElementSize);
				return num + Range.GetBinarySerializedSize(FragmentRange);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
