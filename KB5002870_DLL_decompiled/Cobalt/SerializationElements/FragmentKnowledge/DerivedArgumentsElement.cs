using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.FragmentKnowledge;

public class DerivedArgumentsElement : SerializationElementAuto
{
	public List<FragmentDescriptorElement> FragmentDescriptorElements { get; set; }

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
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		if (FragmentDescriptorElements == null)
		{
			return;
		}
		foreach (FragmentDescriptorElement fragmentDescriptorElement in FragmentDescriptorElements)
		{
			writer.Write(fragmentDescriptorElement, 1);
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
				if (FragmentDescriptorElements == null)
				{
					FragmentDescriptorElements = new List<FragmentDescriptorElement>();
				}
				FragmentDescriptorElement item = FragmentDescriptorElement.Deserialize(serializationReader);
				FragmentDescriptorElements.Add(item);
			}
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		if (childElementId == 1)
		{
			return typeof(FragmentDescriptorElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(FragmentDescriptorElement))
		{
			return 1;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
