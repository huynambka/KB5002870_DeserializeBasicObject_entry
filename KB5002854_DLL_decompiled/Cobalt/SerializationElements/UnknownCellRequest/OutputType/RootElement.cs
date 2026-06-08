using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.UnknownCellRequest.OutputType;

public class RootElement : SerializationElementManual
{
	public static RootElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RootElement rootElement = new RootElement();
		rootElement.ReadFromReader(new BinarySerializationReader(reader));
		return rootElement;
	}

	public static RootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RootElement rootElement = new RootElement();
		rootElement.ReadFromReader(binarySerializationReader);
		return rootElement;
	}

	public static RootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RootElement rootElement = new RootElement();
		rootElement.ReadFromReader(binarySerializationReader);
		return rootElement;
	}

	public static RootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RootElement rootElement = new RootElement();
		rootElement.ReadFromReader(binarySerializationReader);
		return rootElement;
	}

	public static RootElement Deserialize(SerializationReader reader)
	{
		RootElement rootElement = new RootElement();
		rootElement.ReadFromReader(reader);
		return rootElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}
}
