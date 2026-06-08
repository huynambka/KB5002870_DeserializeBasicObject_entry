using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.CollabVectorClock;

public class CollabVectorClockElement : SerializationElementAuto
{
	public List<ClockData> Items { get; set; }

	public static CollabVectorClockElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		CollabVectorClockElement collabVectorClockElement = new CollabVectorClockElement();
		collabVectorClockElement.ReadFromReader(new BinarySerializationReader(reader));
		return collabVectorClockElement;
	}

	public static CollabVectorClockElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CollabVectorClockElement collabVectorClockElement = new CollabVectorClockElement();
		collabVectorClockElement.ReadFromReader(binarySerializationReader);
		return collabVectorClockElement;
	}

	public static CollabVectorClockElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CollabVectorClockElement collabVectorClockElement = new CollabVectorClockElement();
		collabVectorClockElement.ReadFromReader(binarySerializationReader);
		return collabVectorClockElement;
	}

	public static CollabVectorClockElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CollabVectorClockElement collabVectorClockElement = new CollabVectorClockElement();
		collabVectorClockElement.ReadFromReader(binarySerializationReader);
		return collabVectorClockElement;
	}

	public static CollabVectorClockElement Deserialize(SerializationReader reader)
	{
		CollabVectorClockElement collabVectorClockElement = new CollabVectorClockElement();
		collabVectorClockElement.ReadFromReader(reader);
		return collabVectorClockElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		if (Items == null)
		{
			return;
		}
		foreach (ClockData item in Items)
		{
			item.Serialize(writer, 1);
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
				if (Items == null)
				{
					Items = new List<ClockData>();
				}
				ClockData clockData = ClockData.Deserialize(serializationReader);
				if (clockData != null)
				{
					Items.Add(clockData);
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
