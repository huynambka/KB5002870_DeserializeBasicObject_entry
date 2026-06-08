using System;
using Cobalt;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Fda.SerializationElements;

public class FileHostBlobMapElement : SerializationElementManual
{
	public Atom MapBlob { get; set; }

	public ulong FileBsn { get; set; }

	public static FileHostBlobMapElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		FileHostBlobMapElement fileHostBlobMapElement = new FileHostBlobMapElement();
		fileHostBlobMapElement.ReadFromReader(new BinarySerializationReader(reader));
		return fileHostBlobMapElement;
	}

	public static FileHostBlobMapElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FileHostBlobMapElement fileHostBlobMapElement = new FileHostBlobMapElement();
		fileHostBlobMapElement.ReadFromReader(binarySerializationReader);
		return fileHostBlobMapElement;
	}

	public static FileHostBlobMapElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FileHostBlobMapElement fileHostBlobMapElement = new FileHostBlobMapElement();
		fileHostBlobMapElement.ReadFromReader(binarySerializationReader);
		return fileHostBlobMapElement;
	}

	public static FileHostBlobMapElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FileHostBlobMapElement fileHostBlobMapElement = new FileHostBlobMapElement();
		fileHostBlobMapElement.ReadFromReader(binarySerializationReader);
		return fileHostBlobMapElement;
	}

	public static FileHostBlobMapElement Deserialize(SerializationReader reader)
	{
		FileHostBlobMapElement fileHostBlobMapElement = new FileHostBlobMapElement();
		fileHostBlobMapElement.ReadFromReader(reader);
		return fileHostBlobMapElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			MapBlob = Atom.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				FileBsn = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		Atom.WriteToBinary(binaryWriter.BinaryWriter, MapBlob);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, FileBsn);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Atom.GetBinarySerializedSize(MapBlob);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(FileBsn);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
