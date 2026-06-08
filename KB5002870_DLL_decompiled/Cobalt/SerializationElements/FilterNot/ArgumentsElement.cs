using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.FilterNot;

public class ArgumentsElement : SerializationElementAuto
{
	public Cobalt.Filter NotArg { get; set; }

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
		if (NotArg != null)
		{
			NotArg.Serialize(writer, 1);
		}
	}

	protected override void ReadManagedChildElements(SerializationReader reader)
	{
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 1)
			{
				NotArg = Cobalt.Filter.Deserialize(serializationReader);
			}
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		if (childElementId == 1)
		{
			return typeof(DelayLoadedSerializationElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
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
