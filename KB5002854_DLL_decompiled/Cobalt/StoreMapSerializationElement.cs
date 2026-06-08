using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;

namespace Cobalt;

public class StoreMapSerializationElement : SerializationElementManual
{
	public List<ulong> HostBlobIds { get; set; }

	public static StoreMapSerializationElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		StoreMapSerializationElement storeMapSerializationElement = new StoreMapSerializationElement();
		storeMapSerializationElement.ReadFromReader(new BinarySerializationReader(reader));
		return storeMapSerializationElement;
	}

	public static StoreMapSerializationElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StoreMapSerializationElement storeMapSerializationElement = new StoreMapSerializationElement();
		storeMapSerializationElement.ReadFromReader(binarySerializationReader);
		return storeMapSerializationElement;
	}

	public static StoreMapSerializationElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StoreMapSerializationElement storeMapSerializationElement = new StoreMapSerializationElement();
		storeMapSerializationElement.ReadFromReader(binarySerializationReader);
		return storeMapSerializationElement;
	}

	public static StoreMapSerializationElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StoreMapSerializationElement storeMapSerializationElement = new StoreMapSerializationElement();
		storeMapSerializationElement.ReadFromReader(binarySerializationReader);
		return storeMapSerializationElement;
	}

	public static StoreMapSerializationElement Deserialize(SerializationReader reader)
	{
		StoreMapSerializationElement storeMapSerializationElement = new StoreMapSerializationElement();
		storeMapSerializationElement.ReadFromReader(reader);
		return storeMapSerializationElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			int num = Primitives.ReadInt32Count(reader);
			HostBlobIds = new List<ulong>(num);
			for (int i = 0; i < num; i = checked(i + 1))
			{
				ulong item = UInt64BinarySerializer.ReadFromBinary(reader);
				HostBlobIds.Add(item);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		if (HostBlobIds != null)
		{
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, checked((ulong)HostBlobIds.Count));
			{
				foreach (ulong hostBlobId in HostBlobIds)
				{
					UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, hostBlobId);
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
				if (HostBlobIds != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)HostBlobIds.Count);
					foreach (ulong hostBlobId in HostBlobIds)
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize(hostBlobId);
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
