using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.BranchStorage;

public class AnyEndpointSignatureElement : SerializationElementManual
{
	public static AnyEndpointSignatureElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		AnyEndpointSignatureElement anyEndpointSignatureElement = new AnyEndpointSignatureElement();
		anyEndpointSignatureElement.ReadFromReader(new BinarySerializationReader(reader));
		return anyEndpointSignatureElement;
	}

	public static AnyEndpointSignatureElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		AnyEndpointSignatureElement anyEndpointSignatureElement = new AnyEndpointSignatureElement();
		anyEndpointSignatureElement.ReadFromReader(binarySerializationReader);
		return anyEndpointSignatureElement;
	}

	public static AnyEndpointSignatureElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		AnyEndpointSignatureElement anyEndpointSignatureElement = new AnyEndpointSignatureElement();
		anyEndpointSignatureElement.ReadFromReader(binarySerializationReader);
		return anyEndpointSignatureElement;
	}

	public static AnyEndpointSignatureElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		AnyEndpointSignatureElement anyEndpointSignatureElement = new AnyEndpointSignatureElement();
		anyEndpointSignatureElement.ReadFromReader(binarySerializationReader);
		return anyEndpointSignatureElement;
	}

	public static AnyEndpointSignatureElement Deserialize(SerializationReader reader)
	{
		AnyEndpointSignatureElement anyEndpointSignatureElement = new AnyEndpointSignatureElement();
		anyEndpointSignatureElement.ReadFromReader(reader);
		return anyEndpointSignatureElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}
}
