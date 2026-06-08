using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.FilterMax;

public class SignatureGeneratorElement : SerializationElementManual
{
	public byte[] Buffer { get; set; }

	public ulong CurrentInputLength { get; set; }

	public ulong A { get; set; }

	public ulong B { get; set; }

	public ulong C { get; set; }

	public ulong D { get; set; }

	public static SignatureGeneratorElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		SignatureGeneratorElement signatureGeneratorElement = new SignatureGeneratorElement();
		signatureGeneratorElement.ReadFromReader(new BinarySerializationReader(reader));
		return signatureGeneratorElement;
	}

	public static SignatureGeneratorElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SignatureGeneratorElement signatureGeneratorElement = new SignatureGeneratorElement();
		signatureGeneratorElement.ReadFromReader(binarySerializationReader);
		return signatureGeneratorElement;
	}

	public static SignatureGeneratorElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SignatureGeneratorElement signatureGeneratorElement = new SignatureGeneratorElement();
		signatureGeneratorElement.ReadFromReader(binarySerializationReader);
		return signatureGeneratorElement;
	}

	public static SignatureGeneratorElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SignatureGeneratorElement signatureGeneratorElement = new SignatureGeneratorElement();
		signatureGeneratorElement.ReadFromReader(binarySerializationReader);
		return signatureGeneratorElement;
	}

	public static SignatureGeneratorElement Deserialize(SerializationReader reader)
	{
		SignatureGeneratorElement signatureGeneratorElement = new SignatureGeneratorElement();
		signatureGeneratorElement.ReadFromReader(reader);
		return signatureGeneratorElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Buffer = ByteArrayBinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		CurrentInputLength = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		A = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		B = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			C = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				D = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		ByteArrayBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Buffer);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CurrentInputLength);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, A);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, B);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, C);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, D);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += ByteArrayBinarySerializer.GetBinarySerializedSize(Buffer);
				num += UInt64BinarySerializer.GetBinarySerializedSize(CurrentInputLength);
				num += UInt64BinarySerializer.GetBinarySerializedSize(A);
				num += UInt64BinarySerializer.GetBinarySerializedSize(B);
				num += UInt64BinarySerializer.GetBinarySerializedSize(C);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(D);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
