using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementManifest;

public class BinaryDataElementManifestElement : SerializationElementManual
{
	public ulong TotalSize { get; set; }

	public RangeSet DataRange { get; set; }

	public static BinaryDataElementManifestElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		BinaryDataElementManifestElement binaryDataElementManifestElement = new BinaryDataElementManifestElement();
		binaryDataElementManifestElement.ReadFromReader(new BinarySerializationReader(reader));
		return binaryDataElementManifestElement;
	}

	public static BinaryDataElementManifestElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		BinaryDataElementManifestElement binaryDataElementManifestElement = new BinaryDataElementManifestElement();
		binaryDataElementManifestElement.ReadFromReader(binarySerializationReader);
		return binaryDataElementManifestElement;
	}

	public static BinaryDataElementManifestElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		BinaryDataElementManifestElement binaryDataElementManifestElement = new BinaryDataElementManifestElement();
		binaryDataElementManifestElement.ReadFromReader(binarySerializationReader);
		return binaryDataElementManifestElement;
	}

	public static BinaryDataElementManifestElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		BinaryDataElementManifestElement binaryDataElementManifestElement = new BinaryDataElementManifestElement();
		binaryDataElementManifestElement.ReadFromReader(binarySerializationReader);
		return binaryDataElementManifestElement;
	}

	public static BinaryDataElementManifestElement Deserialize(SerializationReader reader)
	{
		BinaryDataElementManifestElement binaryDataElementManifestElement = new BinaryDataElementManifestElement();
		binaryDataElementManifestElement.ReadFromReader(reader);
		return binaryDataElementManifestElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			TotalSize = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				DataRange = RangeSet.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TotalSize);
		RangeSet.WriteToBinary(binaryWriter.BinaryWriter, DataRange);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(TotalSize);
				return num + RangeSet.GetBinarySerializedSize(DataRange);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
