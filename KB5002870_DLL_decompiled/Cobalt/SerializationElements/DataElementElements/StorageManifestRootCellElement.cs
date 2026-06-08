using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class StorageManifestRootCellElement : SerializationElementManual
{
	public RootId RootId { get; set; }

	public CellId CellId { get; set; }

	public static StorageManifestRootCellElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		StorageManifestRootCellElement storageManifestRootCellElement = new StorageManifestRootCellElement();
		storageManifestRootCellElement.ReadFromReader(new BinarySerializationReader(reader));
		return storageManifestRootCellElement;
	}

	public static StorageManifestRootCellElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StorageManifestRootCellElement storageManifestRootCellElement = new StorageManifestRootCellElement();
		storageManifestRootCellElement.ReadFromReader(binarySerializationReader);
		return storageManifestRootCellElement;
	}

	public static StorageManifestRootCellElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StorageManifestRootCellElement storageManifestRootCellElement = new StorageManifestRootCellElement();
		storageManifestRootCellElement.ReadFromReader(binarySerializationReader);
		return storageManifestRootCellElement;
	}

	public static StorageManifestRootCellElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StorageManifestRootCellElement storageManifestRootCellElement = new StorageManifestRootCellElement();
		storageManifestRootCellElement.ReadFromReader(binarySerializationReader);
		return storageManifestRootCellElement;
	}

	public static StorageManifestRootCellElement Deserialize(SerializationReader reader)
	{
		StorageManifestRootCellElement storageManifestRootCellElement = new StorageManifestRootCellElement();
		storageManifestRootCellElement.ReadFromReader(reader);
		return storageManifestRootCellElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			RootId = RootId.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				CellId = CellId.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		RootId.WriteToBinary(binaryWriter.BinaryWriter, RootId);
		CellId.WriteToBinary(binaryWriter.BinaryWriter, CellId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += RootId.GetBinarySerializedSize(RootId);
				return num + CellId.GetBinarySerializedSize(CellId);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
