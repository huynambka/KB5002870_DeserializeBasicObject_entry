using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.BranchStorage;

public class EndpointSignatureElement : SerializationElementManual
{
	public EndpointSignatureType TheEndpointSignatureType { get; set; }

	public static EndpointSignatureElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		EndpointSignatureElement endpointSignatureElement = new EndpointSignatureElement();
		endpointSignatureElement.ReadFromReader(new BinarySerializationReader(reader));
		return endpointSignatureElement;
	}

	public static EndpointSignatureElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		EndpointSignatureElement endpointSignatureElement = new EndpointSignatureElement();
		endpointSignatureElement.ReadFromReader(binarySerializationReader);
		return endpointSignatureElement;
	}

	public static EndpointSignatureElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		EndpointSignatureElement endpointSignatureElement = new EndpointSignatureElement();
		endpointSignatureElement.ReadFromReader(binarySerializationReader);
		return endpointSignatureElement;
	}

	public static EndpointSignatureElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		EndpointSignatureElement endpointSignatureElement = new EndpointSignatureElement();
		endpointSignatureElement.ReadFromReader(binarySerializationReader);
		return endpointSignatureElement;
	}

	public static EndpointSignatureElement Deserialize(SerializationReader reader)
	{
		EndpointSignatureElement endpointSignatureElement = new EndpointSignatureElement();
		endpointSignatureElement.ReadFromReader(reader);
		return endpointSignatureElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			TheEndpointSignatureType = (EndpointSignatureType)UInt32BinarySerializer.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)TheEndpointSignatureType);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				return num + UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)TheEndpointSignatureType));
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 1:
			return typeof(EmptyEndpointSignatureElement);
		case 2:
			return typeof(AnyEndpointSignatureElement);
		case 3:
			return typeof(CellEndpointSignatureElement);
		default:
			if (throwIfNotFound)
			{
				throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
			}
			return null;
		}
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(EmptyEndpointSignatureElement))
		{
			return 1;
		}
		if (childElementType == typeof(AnyEndpointSignatureElement))
		{
			return 2;
		}
		if (childElementType == typeof(CellEndpointSignatureElement))
		{
			return 3;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
