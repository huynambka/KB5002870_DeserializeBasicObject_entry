using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.AdvancedObjectNode;

public class ObjectSerializationElement : SerializationElementManual
{
	public ulong ClassId { get; set; }

	public List<ulong> ChildIds { get; set; }

	public static ObjectSerializationElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ObjectSerializationElement objectSerializationElement = new ObjectSerializationElement();
		objectSerializationElement.ReadFromReader(new BinarySerializationReader(reader));
		return objectSerializationElement;
	}

	public static ObjectSerializationElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectSerializationElement objectSerializationElement = new ObjectSerializationElement();
		objectSerializationElement.ReadFromReader(binarySerializationReader);
		return objectSerializationElement;
	}

	public static ObjectSerializationElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectSerializationElement objectSerializationElement = new ObjectSerializationElement();
		objectSerializationElement.ReadFromReader(binarySerializationReader);
		return objectSerializationElement;
	}

	public static ObjectSerializationElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectSerializationElement objectSerializationElement = new ObjectSerializationElement();
		objectSerializationElement.ReadFromReader(binarySerializationReader);
		return objectSerializationElement;
	}

	public static ObjectSerializationElement Deserialize(SerializationReader reader)
	{
		ObjectSerializationElement objectSerializationElement = new ObjectSerializationElement();
		objectSerializationElement.ReadFromReader(reader);
		return objectSerializationElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		ClassId = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			int num = Primitives.ReadInt32Count(reader);
			ChildIds = new List<ulong>(num);
			for (int i = 0; i < num; i = checked(i + 1))
			{
				ulong item = UInt64BinarySerializer.ReadFromBinary(reader);
				ChildIds.Add(item);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ClassId);
		if (ChildIds != null)
		{
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, checked((ulong)ChildIds.Count));
			{
				foreach (ulong childId in ChildIds)
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, childId);
				}
				return;
			}
		}
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(ClassId);
				if (ChildIds != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)ChildIds.Count);
					foreach (ulong childId in ChildIds)
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize(childId);
					}
				}
				else
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
				}
				return num;
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
