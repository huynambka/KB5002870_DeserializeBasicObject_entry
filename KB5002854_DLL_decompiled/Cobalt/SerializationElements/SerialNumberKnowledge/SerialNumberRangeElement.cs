using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.SerialNumberKnowledge;

public class SerialNumberRangeElement : SerializationElementAuto
{
	public ArrayGuid GuidComponent { get; set; }

	public List<SerialNumberIntegerRangeElement> RangeElements { get; set; }

	public static SerialNumberRangeElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		SerialNumberRangeElement serialNumberRangeElement = new SerialNumberRangeElement();
		serialNumberRangeElement.ReadFromReader(new BinarySerializationReader(reader));
		return serialNumberRangeElement;
	}

	public static SerialNumberRangeElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SerialNumberRangeElement serialNumberRangeElement = new SerialNumberRangeElement();
		serialNumberRangeElement.ReadFromReader(binarySerializationReader);
		return serialNumberRangeElement;
	}

	public static SerialNumberRangeElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SerialNumberRangeElement serialNumberRangeElement = new SerialNumberRangeElement();
		serialNumberRangeElement.ReadFromReader(binarySerializationReader);
		return serialNumberRangeElement;
	}

	public static SerialNumberRangeElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SerialNumberRangeElement serialNumberRangeElement = new SerialNumberRangeElement();
		serialNumberRangeElement.ReadFromReader(binarySerializationReader);
		return serialNumberRangeElement;
	}

	public static SerialNumberRangeElement Deserialize(SerializationReader reader)
	{
		SerialNumberRangeElement serialNumberRangeElement = new SerialNumberRangeElement();
		serialNumberRangeElement.ReadFromReader(reader);
		return serialNumberRangeElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			GuidComponent = ArrayGuid.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, GuidComponent);
		if (RangeElements == null)
		{
			return;
		}
		foreach (SerialNumberIntegerRangeElement rangeElement in RangeElements)
		{
			writer.Write(rangeElement, 1);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + ArrayGuid.GetBinarySerializedSize(GuidComponent));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}

	protected override void ReadManagedChildElements(SerializationReader reader)
	{
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 1)
			{
				if (RangeElements == null)
				{
					RangeElements = new List<SerialNumberIntegerRangeElement>();
				}
				SerialNumberIntegerRangeElement item = SerialNumberIntegerRangeElement.Deserialize(serializationReader);
				RangeElements.Add(item);
			}
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		if (childElementId == 1)
		{
			return typeof(SerialNumberIntegerRangeElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(SerialNumberIntegerRangeElement))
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
