using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementGraphOnStoreElements;

public class MasterBlobElement : SerializationElementAuto
{
	public ulong MajorVersion { get; set; }

	public ulong MinorVersion { get; set; }

	public ArrayGuid DataElementKnowledgeGuid { get; set; }

	public ArrayGuid IndexKnowledgeGuid { get; set; }

	public ArrayGuid CachedCellSchemaId { get; set; }

	public ulong MaxSerialNumberBsn { get; set; }

	public ArrayGuid LastModifiedSession { get; set; }

	public DataElementGraph.Lineage Lineage { get; set; }

	public DataElementStoreConfiguration StoreConfiguration { get; set; }

	public MasterBlobForensicsElement Forensics { get; set; }

	public static MasterBlobElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		MasterBlobElement masterBlobElement = new MasterBlobElement();
		masterBlobElement.ReadFromReader(new BinarySerializationReader(reader));
		return masterBlobElement;
	}

	public static MasterBlobElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MasterBlobElement masterBlobElement = new MasterBlobElement();
		masterBlobElement.ReadFromReader(binarySerializationReader);
		return masterBlobElement;
	}

	public static MasterBlobElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MasterBlobElement masterBlobElement = new MasterBlobElement();
		masterBlobElement.ReadFromReader(binarySerializationReader);
		return masterBlobElement;
	}

	public static MasterBlobElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MasterBlobElement masterBlobElement = new MasterBlobElement();
		masterBlobElement.ReadFromReader(binarySerializationReader);
		return masterBlobElement;
	}

	public static MasterBlobElement Deserialize(SerializationReader reader)
	{
		MasterBlobElement masterBlobElement = new MasterBlobElement();
		masterBlobElement.ReadFromReader(reader);
		return masterBlobElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		MajorVersion = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		MinorVersion = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		DataElementKnowledgeGuid = ArrayGuid.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		IndexKnowledgeGuid = ArrayGuid.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		CachedCellSchemaId = ArrayGuid.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			MaxSerialNumberBsn = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				LastModifiedSession = ArrayGuid.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, MajorVersion);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, MinorVersion);
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, DataElementKnowledgeGuid);
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, IndexKnowledgeGuid);
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, CachedCellSchemaId);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, MaxSerialNumberBsn);
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, LastModifiedSession);
		if (Lineage != null)
		{
			Lineage.Serialize(writer, 1);
		}
		if (StoreConfiguration != null)
		{
			StoreConfiguration.Serialize(writer, 3);
		}
		if (Forensics != null)
		{
			writer.Write(Forensics, 2);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(MajorVersion);
				num += UInt64BinarySerializer.GetBinarySerializedSize(MinorVersion);
				num += ArrayGuid.GetBinarySerializedSize(DataElementKnowledgeGuid);
				num += ArrayGuid.GetBinarySerializedSize(IndexKnowledgeGuid);
				num += ArrayGuid.GetBinarySerializedSize(CachedCellSchemaId);
				num += UInt64BinarySerializer.GetBinarySerializedSize(MaxSerialNumberBsn);
				return num + ArrayGuid.GetBinarySerializedSize(LastModifiedSession);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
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
				Lineage = DataElementGraph.Lineage.Deserialize(serializationReader);
				break;
			case 3:
				StoreConfiguration = DataElementStoreConfiguration.Deserialize(serializationReader);
				break;
			case 2:
				Forensics = MasterBlobForensicsElement.Deserialize(serializationReader);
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
		case 3:
			return typeof(DelayLoadedSerializationElement);
		case 2:
			return typeof(MasterBlobForensicsElement);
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
		if (childElementType == typeof(MasterBlobForensicsElement))
		{
			return 2;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
