using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.SingleValueErrorBase;

public class RootElement : SerializationElementManual
{
	public SingleValueErrorBaseErrorType TheErrorType { get; set; }

	public ulong TheErrorValue { get; set; }

	public string Message { get; set; }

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
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		TheErrorType = (SingleValueErrorBaseErrorType)UInt32BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			TheErrorValue = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Message = StringBinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)TheErrorType);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TheErrorValue);
		StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Message);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)TheErrorType));
				num += UInt64BinarySerializer.GetBinarySerializedSize(TheErrorValue);
				return num + StringBinarySerializer.GetBinarySerializedSize(Message);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
