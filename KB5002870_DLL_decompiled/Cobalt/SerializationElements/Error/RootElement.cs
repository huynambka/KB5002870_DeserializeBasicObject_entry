using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.Error;

public class RootElement : SerializationElementAuto
{
	public ErrorValue ErrorValue { get; set; }

	public string Message { get; set; }

	public ulong Tag { get; set; }

	public Cobalt.Error ChainedCobaltError { get; set; }

	public Cobalt.SingleValueErrorBase ChainedSingleValueError { get; set; }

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
		ErrorValue = (ErrorValue)UInt32BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			Message = StringBinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Tag = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)ErrorValue);
		StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Message);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Tag);
		if (ChainedCobaltError != null)
		{
			ChainedCobaltError.Serialize(writer, 1);
		}
		if (ChainedSingleValueError != null)
		{
			ChainedSingleValueError.Serialize(writer, 2);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)ErrorValue));
				num += StringBinarySerializer.GetBinarySerializedSize(Message);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(Tag);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}

	protected override void ReadManagedChildElements(SerializationReader reader)
	{
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			switch (serializationReader.ElementId)
			{
			case 1:
				ChainedCobaltError = Cobalt.Error.Deserialize(serializationReader);
				break;
			case 2:
				ChainedSingleValueError = Cobalt.SingleValueErrorBase.Deserialize(serializationReader);
				break;
			}
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 1:
			return typeof(DelayLoadedSerializationElement);
		case 2:
			return typeof(DelayLoadedSerializationElement);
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
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
