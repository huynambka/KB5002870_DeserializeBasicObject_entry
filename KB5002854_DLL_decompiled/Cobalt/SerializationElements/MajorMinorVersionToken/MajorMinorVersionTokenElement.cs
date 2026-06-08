using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.MajorMinorVersionToken;

public class MajorMinorVersionTokenElement : SerializationElementManual
{
	public ulong Major { get; set; }

	public ulong Minor { get; set; }

	public static MajorMinorVersionTokenElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		MajorMinorVersionTokenElement majorMinorVersionTokenElement = new MajorMinorVersionTokenElement();
		majorMinorVersionTokenElement.ReadFromReader(new BinarySerializationReader(reader));
		return majorMinorVersionTokenElement;
	}

	public static MajorMinorVersionTokenElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MajorMinorVersionTokenElement majorMinorVersionTokenElement = new MajorMinorVersionTokenElement();
		majorMinorVersionTokenElement.ReadFromReader(binarySerializationReader);
		return majorMinorVersionTokenElement;
	}

	public static MajorMinorVersionTokenElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MajorMinorVersionTokenElement majorMinorVersionTokenElement = new MajorMinorVersionTokenElement();
		majorMinorVersionTokenElement.ReadFromReader(binarySerializationReader);
		return majorMinorVersionTokenElement;
	}

	public static MajorMinorVersionTokenElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MajorMinorVersionTokenElement majorMinorVersionTokenElement = new MajorMinorVersionTokenElement();
		majorMinorVersionTokenElement.ReadFromReader(binarySerializationReader);
		return majorMinorVersionTokenElement;
	}

	public static MajorMinorVersionTokenElement Deserialize(SerializationReader reader)
	{
		MajorMinorVersionTokenElement majorMinorVersionTokenElement = new MajorMinorVersionTokenElement();
		majorMinorVersionTokenElement.ReadFromReader(reader);
		return majorMinorVersionTokenElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			Major = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Minor = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Major);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Minor);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(Major);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(Minor);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
