using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.SimpleBlobPluggableSchemaHandler;

public class ObjectSerializationElement : SerializationElementManual
{
	public Atom Data { get; set; }

	public EncodingType InternalEncodingType { get; set; }

	public static ObjectSerializationElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ObjectSerializationElement objectSerializationElement = new ObjectSerializationElement();
		objectSerializationElement.ReadFromReader(new BinarySerializationReader(reader));
		return objectSerializationElement;
	}

	public static ObjectSerializationElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectSerializationElement objectSerializationElement = new ObjectSerializationElement();
		objectSerializationElement.ReadFromReader(binarySerializationReader);
		return objectSerializationElement;
	}

	public static ObjectSerializationElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectSerializationElement objectSerializationElement = new ObjectSerializationElement();
		objectSerializationElement.ReadFromReader(binarySerializationReader);
		return objectSerializationElement;
	}

	public static ObjectSerializationElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectSerializationElement objectSerializationElement = new ObjectSerializationElement();
		objectSerializationElement.ReadFromReader(binarySerializationReader);
		return objectSerializationElement;
	}

	public static ObjectSerializationElement Deserialize(SerializationReader reader)
	{
		ObjectSerializationElement objectSerializationElement = new ObjectSerializationElement();
		objectSerializationElement.ReadFromReader(reader);
		return objectSerializationElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			Data = Atom.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				InternalEncodingType = (EncodingType)UInt32BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		Atom.WriteToBinary(binaryWriter.BinaryWriter, Data);
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)InternalEncodingType);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += Atom.GetBinarySerializedSize(Data);
				return num + UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)InternalEncodingType));
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
