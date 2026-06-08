using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.BsnVersionToken;
using Cobalt.SerializationElements.MajorMinorVersionToken;
using Cobalt.SerializationElements.OpaqueVersionToken;

namespace Cobalt.SerializationElements.VersionToken;

public class RootElement : SerializationElementManual
{
	public VersionTokenType TheVersionTokenType { get; set; }

	public static RootElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RootElement rootElement = new RootElement();
		rootElement.ReadFromReader(new BinarySerializationReader(reader));
		return rootElement;
	}

	public static RootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RootElement rootElement = new RootElement();
		rootElement.ReadFromReader(binarySerializationReader);
		return rootElement;
	}

	public static RootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RootElement rootElement = new RootElement();
		rootElement.ReadFromReader(binarySerializationReader);
		return rootElement;
	}

	public static RootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RootElement rootElement = new RootElement();
		rootElement.ReadFromReader(binarySerializationReader);
		return rootElement;
	}

	public static RootElement Deserialize(SerializationReader reader)
	{
		RootElement rootElement = new RootElement();
		rootElement.ReadFromReader(reader);
		return rootElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			TheVersionTokenType = (VersionTokenType)UInt32BinarySerializer.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)TheVersionTokenType);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				return num + UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)TheVersionTokenType));
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 1:
			return typeof(BsnVersionTokenElement);
		case 2:
			return typeof(MajorMinorVersionTokenElement);
		case 3:
			return typeof(OpaqueVersionTokenElement);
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
		if (childElementType == typeof(BsnVersionTokenElement))
		{
			return 1;
		}
		if (childElementType == typeof(MajorMinorVersionTokenElement))
		{
			return 2;
		}
		if (childElementType == typeof(OpaqueVersionTokenElement))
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
