using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.OpcSchema;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.OpcSchema.PartRoot;

public class PartRootSerializationElement : SerializationElementManual
{
	public string Uri { get; set; }

	public string ContentType { get; set; }

	public CompressionOption CompressionOption { get; set; }

	public uint Crc { get; set; }

	public ulong UncompressedDataSize { get; set; }

	public static PartRootSerializationElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		PartRootSerializationElement partRootSerializationElement = new PartRootSerializationElement();
		partRootSerializationElement.ReadFromReader(new BinarySerializationReader(reader));
		return partRootSerializationElement;
	}

	public static PartRootSerializationElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PartRootSerializationElement partRootSerializationElement = new PartRootSerializationElement();
		partRootSerializationElement.ReadFromReader(binarySerializationReader);
		return partRootSerializationElement;
	}

	public static PartRootSerializationElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PartRootSerializationElement partRootSerializationElement = new PartRootSerializationElement();
		partRootSerializationElement.ReadFromReader(binarySerializationReader);
		return partRootSerializationElement;
	}

	public static PartRootSerializationElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PartRootSerializationElement partRootSerializationElement = new PartRootSerializationElement();
		partRootSerializationElement.ReadFromReader(binarySerializationReader);
		return partRootSerializationElement;
	}

	public static PartRootSerializationElement Deserialize(SerializationReader reader)
	{
		PartRootSerializationElement partRootSerializationElement = new PartRootSerializationElement();
		partRootSerializationElement.ReadFromReader(reader);
		return partRootSerializationElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Uri = StringBinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		ContentType = StringBinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		CompressionOption = (CompressionOption)UInt32BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			Crc = UInt32BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				UncompressedDataSize = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Uri);
		StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ContentType);
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)CompressionOption);
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Crc);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, UncompressedDataSize);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += StringBinarySerializer.GetBinarySerializedSize(Uri);
				num += StringBinarySerializer.GetBinarySerializedSize(ContentType);
				num += UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)CompressionOption));
				num += UInt32BinarySerializer.GetBinarySerializedSize(Crc);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(UncompressedDataSize);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
