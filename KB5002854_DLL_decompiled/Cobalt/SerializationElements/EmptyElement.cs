using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements;

public class EmptyElement : SerializationElementManual
{
	public static EmptyElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		EmptyElement emptyElement = new EmptyElement();
		emptyElement.ReadFromReader(new BinarySerializationReader(reader));
		return emptyElement;
	}

	public static EmptyElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		EmptyElement emptyElement = new EmptyElement();
		emptyElement.ReadFromReader(binarySerializationReader);
		return emptyElement;
	}

	public static EmptyElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		EmptyElement emptyElement = new EmptyElement();
		emptyElement.ReadFromReader(binarySerializationReader);
		return emptyElement;
	}

	public static EmptyElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		EmptyElement emptyElement = new EmptyElement();
		emptyElement.ReadFromReader(binarySerializationReader);
		return emptyElement;
	}

	public static EmptyElement Deserialize(SerializationReader reader)
	{
		EmptyElement emptyElement = new EmptyElement();
		emptyElement.ReadFromReader(reader);
		return emptyElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}
}
