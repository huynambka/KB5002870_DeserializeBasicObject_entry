using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.VersionTokenKnowledge;

public class DerivedArgumentsElement : SerializationElementManual
{
	public Atom VersionTokenData { get; set; }

	public static DerivedArgumentsElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		DerivedArgumentsElement derivedArgumentsElement = new DerivedArgumentsElement();
		derivedArgumentsElement.ReadFromReader(new BinarySerializationReader(reader));
		return derivedArgumentsElement;
	}

	public static DerivedArgumentsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DerivedArgumentsElement derivedArgumentsElement = new DerivedArgumentsElement();
		derivedArgumentsElement.ReadFromReader(binarySerializationReader);
		return derivedArgumentsElement;
	}

	public static DerivedArgumentsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DerivedArgumentsElement derivedArgumentsElement = new DerivedArgumentsElement();
		derivedArgumentsElement.ReadFromReader(binarySerializationReader);
		return derivedArgumentsElement;
	}

	public static DerivedArgumentsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DerivedArgumentsElement derivedArgumentsElement = new DerivedArgumentsElement();
		derivedArgumentsElement.ReadFromReader(binarySerializationReader);
		return derivedArgumentsElement;
	}

	public static DerivedArgumentsElement Deserialize(SerializationReader reader)
	{
		DerivedArgumentsElement derivedArgumentsElement = new DerivedArgumentsElement();
		derivedArgumentsElement.ReadFromReader(reader);
		return derivedArgumentsElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			VersionTokenData = Atom.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		Atom.WriteToBinary(binaryWriter.BinaryWriter, VersionTokenData);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + Atom.GetBinarySerializedSize(VersionTokenData));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
