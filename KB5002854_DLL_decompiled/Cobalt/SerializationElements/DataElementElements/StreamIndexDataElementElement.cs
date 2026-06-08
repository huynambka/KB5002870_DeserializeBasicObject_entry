using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class StreamIndexDataElementElement : SerializationElementManual
{
	public static StreamIndexDataElementElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		StreamIndexDataElementElement streamIndexDataElementElement = new StreamIndexDataElementElement();
		streamIndexDataElementElement.ReadFromReader(new BinarySerializationReader(reader));
		return streamIndexDataElementElement;
	}

	public static StreamIndexDataElementElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StreamIndexDataElementElement streamIndexDataElementElement = new StreamIndexDataElementElement();
		streamIndexDataElementElement.ReadFromReader(binarySerializationReader);
		return streamIndexDataElementElement;
	}

	public static StreamIndexDataElementElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StreamIndexDataElementElement streamIndexDataElementElement = new StreamIndexDataElementElement();
		streamIndexDataElementElement.ReadFromReader(binarySerializationReader);
		return streamIndexDataElementElement;
	}

	public static StreamIndexDataElementElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StreamIndexDataElementElement streamIndexDataElementElement = new StreamIndexDataElementElement();
		streamIndexDataElementElement.ReadFromReader(binarySerializationReader);
		return streamIndexDataElementElement;
	}

	public static StreamIndexDataElementElement Deserialize(SerializationReader reader)
	{
		StreamIndexDataElementElement streamIndexDataElementElement = new StreamIndexDataElementElement();
		streamIndexDataElementElement.ReadFromReader(reader);
		return streamIndexDataElementElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}
}
