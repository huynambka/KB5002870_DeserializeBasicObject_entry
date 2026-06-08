using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.ContainedKnowledge;

public class RootElement : SerializationElementAuto
{
	public Cobalt.ContainedKnowledge Derived { get; set; }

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
		if (Derived != null)
		{
			if (Derived is Cobalt.SerialNumberKnowledge)
			{
				Derived.Serialize(writer, 1, 2);
			}
			else if (Derived is Cobalt.WaterlineKnowledge)
			{
				Derived.Serialize(writer, 2, 2);
			}
			else if (Derived is Cobalt.OpaqueKnowledge)
			{
				Derived.Serialize(writer, 3, 2);
			}
			else if (Derived is Cobalt.FragmentKnowledge)
			{
				Derived.Serialize(writer, 4, 2);
			}
			else if (Derived is Cobalt.VersionTokenKnowledge)
			{
				Derived.Serialize(writer, 5, 2);
			}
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
				Derived = Cobalt.SerialNumberKnowledge.Deserialize(serializationReader);
				break;
			case 2:
				Derived = Cobalt.WaterlineKnowledge.Deserialize(serializationReader);
				break;
			case 3:
				Derived = Cobalt.OpaqueKnowledge.Deserialize(serializationReader);
				break;
			case 4:
				Derived = Cobalt.FragmentKnowledge.Deserialize(serializationReader);
				break;
			case 5:
				Derived = Cobalt.VersionTokenKnowledge.Deserialize(serializationReader);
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
		case 3:
			return typeof(DelayLoadedSerializationElement);
		case 4:
			return typeof(DelayLoadedSerializationElement);
		case 5:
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
