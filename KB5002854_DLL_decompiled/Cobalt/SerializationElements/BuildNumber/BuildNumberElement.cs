using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.BuildNumber;

public class BuildNumberElement : SerializationElementManual
{
	public ulong Major { get; set; }

	public ulong Minor { get; set; }

	public ulong Build { get; set; }

	public ulong Pr { get; set; }

	public static BuildNumberElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		BuildNumberElement buildNumberElement = new BuildNumberElement();
		buildNumberElement.ReadFromReader(new BinarySerializationReader(reader));
		return buildNumberElement;
	}

	public static BuildNumberElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		BuildNumberElement buildNumberElement = new BuildNumberElement();
		buildNumberElement.ReadFromReader(binarySerializationReader);
		return buildNumberElement;
	}

	public static BuildNumberElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		BuildNumberElement buildNumberElement = new BuildNumberElement();
		buildNumberElement.ReadFromReader(binarySerializationReader);
		return buildNumberElement;
	}

	public static BuildNumberElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		BuildNumberElement buildNumberElement = new BuildNumberElement();
		buildNumberElement.ReadFromReader(binarySerializationReader);
		return buildNumberElement;
	}

	public static BuildNumberElement Deserialize(SerializationReader reader)
	{
		BuildNumberElement buildNumberElement = new BuildNumberElement();
		buildNumberElement.ReadFromReader(reader);
		return buildNumberElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Major = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Minor = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			Build = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Pr = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Major);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Minor);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Build);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Pr);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(Major);
				num += UInt64BinarySerializer.GetBinarySerializedSize(Minor);
				num += UInt64BinarySerializer.GetBinarySerializedSize(Build);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(Pr);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
