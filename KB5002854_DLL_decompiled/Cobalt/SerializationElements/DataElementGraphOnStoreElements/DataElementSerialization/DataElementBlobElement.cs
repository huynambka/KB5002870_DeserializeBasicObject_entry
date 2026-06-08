using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementGraphOnStoreElements.DataElementSerialization;

public class DataElementBlobElement : SerializationElementManual
{
	public bool ReservedMustBeTrue { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public static DataElementBlobElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		DataElementBlobElement dataElementBlobElement = new DataElementBlobElement();
		dataElementBlobElement.ReadFromReader(new BinarySerializationReader(reader));
		return dataElementBlobElement;
	}

	public static DataElementBlobElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementBlobElement dataElementBlobElement = new DataElementBlobElement();
		dataElementBlobElement.ReadFromReader(binarySerializationReader);
		return dataElementBlobElement;
	}

	public static DataElementBlobElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementBlobElement dataElementBlobElement = new DataElementBlobElement();
		dataElementBlobElement.ReadFromReader(binarySerializationReader);
		return dataElementBlobElement;
	}

	public static DataElementBlobElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementBlobElement dataElementBlobElement = new DataElementBlobElement();
		dataElementBlobElement.ReadFromReader(binarySerializationReader);
		return dataElementBlobElement;
	}

	public static DataElementBlobElement Deserialize(SerializationReader reader)
	{
		DataElementBlobElement dataElementBlobElement = new DataElementBlobElement();
		dataElementBlobElement.ReadFromReader(reader);
		return dataElementBlobElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0)
		{
			return;
		}
		BitReader bitReader = new BitReader(reader);
		if (bitReader.CanRead(1, positionEndOfItems))
		{
			ReservedMustBeTrue = bitReader.ReadBits(1) != 0;
			if (bitReader.CanRead(7, positionEndOfItems))
			{
				ReservedMustBeZero = bitReader.ReadBits(7);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		BitWriter bitWriter = new BitWriter(binaryWriter.BinaryWriter);
		bitWriter.WriteBits((ulong)(ReservedMustBeTrue ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + 1);
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
