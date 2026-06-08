using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.BxStoreOnBlobStore.Index;

public class IndexLeafElement : SerializationElementManual
{
	public bool IsMultiSession { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public static IndexLeafElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		IndexLeafElement indexLeafElement = new IndexLeafElement();
		indexLeafElement.ReadFromReader(new BinarySerializationReader(reader));
		return indexLeafElement;
	}

	public static IndexLeafElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafElement indexLeafElement = new IndexLeafElement();
		indexLeafElement.ReadFromReader(binarySerializationReader);
		return indexLeafElement;
	}

	public static IndexLeafElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafElement indexLeafElement = new IndexLeafElement();
		indexLeafElement.ReadFromReader(binarySerializationReader);
		return indexLeafElement;
	}

	public static IndexLeafElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafElement indexLeafElement = new IndexLeafElement();
		indexLeafElement.ReadFromReader(binarySerializationReader);
		return indexLeafElement;
	}

	public static IndexLeafElement Deserialize(SerializationReader reader)
	{
		IndexLeafElement indexLeafElement = new IndexLeafElement();
		indexLeafElement.ReadFromReader(reader);
		return indexLeafElement;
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
			IsMultiSession = bitReader.ReadBits(1) != 0;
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
		bitWriter.WriteBits((ulong)(IsMultiSession ? 1 : 0), 1);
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

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 2:
			return typeof(IndexLeafEntriesElement);
		case 9:
			return typeof(PreviousCommittedIndexLeafElement);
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
		if (childElementType == typeof(IndexLeafEntriesElement))
		{
			return 2;
		}
		if (childElementType == typeof(PreviousCommittedIndexLeafElement))
		{
			return 9;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
