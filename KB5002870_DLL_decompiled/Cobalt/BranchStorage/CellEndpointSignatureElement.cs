using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.BranchStorage;

public class CellEndpointSignatureElement : SerializationElementManual
{
	public static CellEndpointSignatureElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		CellEndpointSignatureElement cellEndpointSignatureElement = new CellEndpointSignatureElement();
		cellEndpointSignatureElement.ReadFromReader(new BinarySerializationReader(reader));
		return cellEndpointSignatureElement;
	}

	public static CellEndpointSignatureElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CellEndpointSignatureElement cellEndpointSignatureElement = new CellEndpointSignatureElement();
		cellEndpointSignatureElement.ReadFromReader(binarySerializationReader);
		return cellEndpointSignatureElement;
	}

	public static CellEndpointSignatureElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CellEndpointSignatureElement cellEndpointSignatureElement = new CellEndpointSignatureElement();
		cellEndpointSignatureElement.ReadFromReader(binarySerializationReader);
		return cellEndpointSignatureElement;
	}

	public static CellEndpointSignatureElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CellEndpointSignatureElement cellEndpointSignatureElement = new CellEndpointSignatureElement();
		cellEndpointSignatureElement.ReadFromReader(binarySerializationReader);
		return cellEndpointSignatureElement;
	}

	public static CellEndpointSignatureElement Deserialize(SerializationReader reader)
	{
		CellEndpointSignatureElement cellEndpointSignatureElement = new CellEndpointSignatureElement();
		cellEndpointSignatureElement.ReadFromReader(reader);
		return cellEndpointSignatureElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}
}
