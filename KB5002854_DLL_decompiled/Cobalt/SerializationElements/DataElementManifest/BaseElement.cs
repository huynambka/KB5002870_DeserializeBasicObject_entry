using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.FragmentStorage;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementManifest;

public class BaseElement : SerializationElementManual
{
	public DataElementManifestType TheDataElementManifestType { get; set; }

	public ulong LastFragmentBlobId { get; set; }

	public static BaseElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		BaseElement baseElement = new BaseElement();
		baseElement.ReadFromReader(new BinarySerializationReader(reader));
		return baseElement;
	}

	public static BaseElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		BaseElement baseElement = new BaseElement();
		baseElement.ReadFromReader(binarySerializationReader);
		return baseElement;
	}

	public static BaseElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		BaseElement baseElement = new BaseElement();
		baseElement.ReadFromReader(binarySerializationReader);
		return baseElement;
	}

	public static BaseElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		BaseElement baseElement = new BaseElement();
		baseElement.ReadFromReader(binarySerializationReader);
		return baseElement;
	}

	public static BaseElement Deserialize(SerializationReader reader)
	{
		BaseElement baseElement = new BaseElement();
		baseElement.ReadFromReader(reader);
		return baseElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			TheDataElementManifestType = (DataElementManifestType)UInt32BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				LastFragmentBlobId = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)TheDataElementManifestType);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, LastFragmentBlobId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)TheDataElementManifestType));
				return num + UInt64BinarySerializer.GetBinarySerializedSize(LastFragmentBlobId);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 1:
			return typeof(BinaryDataElementManifestElement);
		case 2:
			return typeof(ObjectGroupManifestElement);
		case 3:
			return typeof(ObjectDataBlobManifestElement);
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
		if (childElementType == typeof(BinaryDataElementManifestElement))
		{
			return 1;
		}
		if (childElementType == typeof(ObjectGroupManifestElement))
		{
			return 2;
		}
		if (childElementType == typeof(ObjectDataBlobManifestElement))
		{
			return 3;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
