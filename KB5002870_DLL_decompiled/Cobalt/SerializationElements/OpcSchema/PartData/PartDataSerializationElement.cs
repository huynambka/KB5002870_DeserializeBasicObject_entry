using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.OpcSchema.PartData;

public class PartDataSerializationElement : SerializationElementManual
{
	public Atom Atom { get; set; }

	public static PartDataSerializationElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		PartDataSerializationElement partDataSerializationElement = new PartDataSerializationElement();
		partDataSerializationElement.ReadFromReader(new BinarySerializationReader(reader));
		return partDataSerializationElement;
	}

	public static PartDataSerializationElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PartDataSerializationElement partDataSerializationElement = new PartDataSerializationElement();
		partDataSerializationElement.ReadFromReader(binarySerializationReader);
		return partDataSerializationElement;
	}

	public static PartDataSerializationElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PartDataSerializationElement partDataSerializationElement = new PartDataSerializationElement();
		partDataSerializationElement.ReadFromReader(binarySerializationReader);
		return partDataSerializationElement;
	}

	public static PartDataSerializationElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PartDataSerializationElement partDataSerializationElement = new PartDataSerializationElement();
		partDataSerializationElement.ReadFromReader(binarySerializationReader);
		return partDataSerializationElement;
	}

	public static PartDataSerializationElement Deserialize(SerializationReader reader)
	{
		PartDataSerializationElement partDataSerializationElement = new PartDataSerializationElement();
		partDataSerializationElement.ReadFromReader(reader);
		return partDataSerializationElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			Atom = Atom.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		Atom.WriteToBinary(binaryWriter.BinaryWriter, Atom);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + Atom.GetBinarySerializedSize(Atom));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
