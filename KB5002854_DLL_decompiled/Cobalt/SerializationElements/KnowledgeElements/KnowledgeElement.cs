using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.KnowledgeElements;

public class KnowledgeElement : SerializationElementAuto
{
	public List<Cobalt.ContainedKnowledge> ContainedKnowledges { get; set; }

	public static KnowledgeElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		KnowledgeElement knowledgeElement = new KnowledgeElement();
		knowledgeElement.ReadFromReader(new BinarySerializationReader(reader));
		return knowledgeElement;
	}

	public static KnowledgeElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		KnowledgeElement knowledgeElement = new KnowledgeElement();
		knowledgeElement.ReadFromReader(binarySerializationReader);
		return knowledgeElement;
	}

	public static KnowledgeElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		KnowledgeElement knowledgeElement = new KnowledgeElement();
		knowledgeElement.ReadFromReader(binarySerializationReader);
		return knowledgeElement;
	}

	public static KnowledgeElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		KnowledgeElement knowledgeElement = new KnowledgeElement();
		knowledgeElement.ReadFromReader(binarySerializationReader);
		return knowledgeElement;
	}

	public static KnowledgeElement Deserialize(SerializationReader reader)
	{
		KnowledgeElement knowledgeElement = new KnowledgeElement();
		knowledgeElement.ReadFromReader(reader);
		return knowledgeElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		if (ContainedKnowledges == null)
		{
			return;
		}
		foreach (Cobalt.ContainedKnowledge containedKnowledge in ContainedKnowledges)
		{
			containedKnowledge.Serialize(writer, 1);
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
				if (ContainedKnowledges == null)
				{
					ContainedKnowledges = new List<Cobalt.ContainedKnowledge>();
				}
				Cobalt.ContainedKnowledge containedKnowledge = Cobalt.ContainedKnowledge.Deserialize(serializationReader);
				if (containedKnowledge != null)
				{
					ContainedKnowledges.Add(containedKnowledge);
				}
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
		if (childElementType == typeof(DelayLoadedSerializationElement))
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
