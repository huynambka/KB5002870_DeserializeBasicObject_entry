using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.BranchStorage;

public class EmptyEndpointSignatureElement : SerializationElementManual
{
	public static EmptyEndpointSignatureElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		EmptyEndpointSignatureElement emptyEndpointSignatureElement = new EmptyEndpointSignatureElement();
		emptyEndpointSignatureElement.ReadFromReader(new BinarySerializationReader(reader));
		return emptyEndpointSignatureElement;
	}

	public static EmptyEndpointSignatureElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		EmptyEndpointSignatureElement emptyEndpointSignatureElement = new EmptyEndpointSignatureElement();
		emptyEndpointSignatureElement.ReadFromReader(binarySerializationReader);
		return emptyEndpointSignatureElement;
	}

	public static EmptyEndpointSignatureElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		EmptyEndpointSignatureElement emptyEndpointSignatureElement = new EmptyEndpointSignatureElement();
		emptyEndpointSignatureElement.ReadFromReader(binarySerializationReader);
		return emptyEndpointSignatureElement;
	}

	public static EmptyEndpointSignatureElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		EmptyEndpointSignatureElement emptyEndpointSignatureElement = new EmptyEndpointSignatureElement();
		emptyEndpointSignatureElement.ReadFromReader(binarySerializationReader);
		return emptyEndpointSignatureElement;
	}

	public static EmptyEndpointSignatureElement Deserialize(SerializationReader reader)
	{
		EmptyEndpointSignatureElement emptyEndpointSignatureElement = new EmptyEndpointSignatureElement();
		emptyEndpointSignatureElement.ReadFromReader(reader);
		return emptyEndpointSignatureElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}
}
