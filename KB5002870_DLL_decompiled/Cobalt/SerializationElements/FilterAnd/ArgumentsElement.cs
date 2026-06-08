using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.FilterAnd;

public class ArgumentsElement : SerializationElementAuto
{
	public Cobalt.Filter AndArg1 { get; set; }

	public Cobalt.Filter AndArg2 { get; set; }

	public static ArgumentsElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ArgumentsElement argumentsElement = new ArgumentsElement();
		argumentsElement.ReadFromReader(new BinarySerializationReader(reader));
		return argumentsElement;
	}

	public static ArgumentsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ArgumentsElement argumentsElement = new ArgumentsElement();
		argumentsElement.ReadFromReader(binarySerializationReader);
		return argumentsElement;
	}

	public static ArgumentsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ArgumentsElement argumentsElement = new ArgumentsElement();
		argumentsElement.ReadFromReader(binarySerializationReader);
		return argumentsElement;
	}

	public static ArgumentsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ArgumentsElement argumentsElement = new ArgumentsElement();
		argumentsElement.ReadFromReader(binarySerializationReader);
		return argumentsElement;
	}

	public static ArgumentsElement Deserialize(SerializationReader reader)
	{
		ArgumentsElement argumentsElement = new ArgumentsElement();
		argumentsElement.ReadFromReader(reader);
		return argumentsElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		if (AndArg1 != null)
		{
			AndArg1.Serialize(writer, 1);
		}
		if (AndArg2 != null)
		{
			AndArg2.Serialize(writer, 2);
		}
	}

	protected override void ReadManagedChildElements(SerializationReader reader)
	{
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			switch (serializationReader.ElementId)
			{
			case 1:
				AndArg1 = Cobalt.Filter.Deserialize(serializationReader);
				break;
			case 2:
				AndArg2 = Cobalt.Filter.Deserialize(serializationReader);
				break;
			}
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 1:
			return typeof(DelayLoadedSerializationElement);
		case 2:
			return typeof(DelayLoadedSerializationElement);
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
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
