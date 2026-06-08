using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementDump;

public class DataElementDumpElement : SerializationElementAuto
{
	public DataElementId StorageIndexId { get; set; }

	public Cobalt.DataElementCollection DataElementCollection { get; set; }

	public static DataElementDumpElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		DataElementDumpElement dataElementDumpElement = new DataElementDumpElement();
		dataElementDumpElement.ReadFromReader(new BinarySerializationReader(reader));
		return dataElementDumpElement;
	}

	public static DataElementDumpElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementDumpElement dataElementDumpElement = new DataElementDumpElement();
		dataElementDumpElement.ReadFromReader(binarySerializationReader);
		return dataElementDumpElement;
	}

	public static DataElementDumpElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementDumpElement dataElementDumpElement = new DataElementDumpElement();
		dataElementDumpElement.ReadFromReader(binarySerializationReader);
		return dataElementDumpElement;
	}

	public static DataElementDumpElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementDumpElement dataElementDumpElement = new DataElementDumpElement();
		dataElementDumpElement.ReadFromReader(binarySerializationReader);
		return dataElementDumpElement;
	}

	public static DataElementDumpElement Deserialize(SerializationReader reader)
	{
		DataElementDumpElement dataElementDumpElement = new DataElementDumpElement();
		dataElementDumpElement.ReadFromReader(reader);
		return dataElementDumpElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			StorageIndexId = DataElementId.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		DataElementId.WriteToBinary(binaryWriter.BinaryWriter, StorageIndexId);
		if (DataElementCollection != null)
		{
			DataElementCollection.Serialize(writer, 1);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + DataElementId.GetBinarySerializedSize(StorageIndexId));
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
				DataElementCollection = Cobalt.DataElementCollection.Deserialize(serializationReader);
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
