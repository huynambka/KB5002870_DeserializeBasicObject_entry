using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class StreamBlobDataElementElement : SerializationElementManual
{
	public byte[] XorHash { get; set; }

	public Atom Data { get; set; }

	public static StreamBlobDataElementElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		StreamBlobDataElementElement streamBlobDataElementElement = new StreamBlobDataElementElement();
		streamBlobDataElementElement.ReadFromReader(new BinarySerializationReader(reader));
		return streamBlobDataElementElement;
	}

	public static StreamBlobDataElementElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StreamBlobDataElementElement streamBlobDataElementElement = new StreamBlobDataElementElement();
		streamBlobDataElementElement.ReadFromReader(binarySerializationReader);
		return streamBlobDataElementElement;
	}

	public static StreamBlobDataElementElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StreamBlobDataElementElement streamBlobDataElementElement = new StreamBlobDataElementElement();
		streamBlobDataElementElement.ReadFromReader(binarySerializationReader);
		return streamBlobDataElementElement;
	}

	public static StreamBlobDataElementElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StreamBlobDataElementElement streamBlobDataElementElement = new StreamBlobDataElementElement();
		streamBlobDataElementElement.ReadFromReader(binarySerializationReader);
		return streamBlobDataElementElement;
	}

	public static StreamBlobDataElementElement Deserialize(SerializationReader reader)
	{
		StreamBlobDataElementElement streamBlobDataElementElement = new StreamBlobDataElementElement();
		streamBlobDataElementElement.ReadFromReader(reader);
		return streamBlobDataElementElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			XorHash = ByteArrayBinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Data = Atom.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		ByteArrayBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, XorHash);
		Atom.WriteToBinary(binaryWriter.BinaryWriter, Data);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += ByteArrayBinarySerializer.GetBinarySerializedSize(XorHash);
				return num + Atom.GetBinarySerializedSize(Data);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
