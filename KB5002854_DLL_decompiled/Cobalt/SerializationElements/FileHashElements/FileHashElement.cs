using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.FileHashElements;

public class FileHashElement : SerializationElementManual
{
	public ulong Type { get; set; }

	public byte[] Hash { get; set; }

	public static FileHashElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		FileHashElement fileHashElement = new FileHashElement();
		fileHashElement.ReadFromReader(new BinarySerializationReader(reader));
		return fileHashElement;
	}

	public static FileHashElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FileHashElement fileHashElement = new FileHashElement();
		fileHashElement.ReadFromReader(binarySerializationReader);
		return fileHashElement;
	}

	public static FileHashElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FileHashElement fileHashElement = new FileHashElement();
		fileHashElement.ReadFromReader(binarySerializationReader);
		return fileHashElement;
	}

	public static FileHashElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FileHashElement fileHashElement = new FileHashElement();
		fileHashElement.ReadFromReader(binarySerializationReader);
		return fileHashElement;
	}

	public static FileHashElement Deserialize(SerializationReader reader)
	{
		FileHashElement fileHashElement = new FileHashElement();
		fileHashElement.ReadFromReader(reader);
		return fileHashElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			Type = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Hash = ByteArrayBinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Type);
		ByteArrayBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Hash);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(Type);
				return num + ByteArrayBinarySerializer.GetBinarySerializedSize(Hash);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
