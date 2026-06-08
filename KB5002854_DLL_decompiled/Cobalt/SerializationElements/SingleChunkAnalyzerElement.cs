using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements;

public class SingleChunkAnalyzerElement : SerializationElementManual
{
	public ulong Cursor { get; set; }

	public static SingleChunkAnalyzerElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		SingleChunkAnalyzerElement singleChunkAnalyzerElement = new SingleChunkAnalyzerElement();
		singleChunkAnalyzerElement.ReadFromReader(new BinarySerializationReader(reader));
		return singleChunkAnalyzerElement;
	}

	public static SingleChunkAnalyzerElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SingleChunkAnalyzerElement singleChunkAnalyzerElement = new SingleChunkAnalyzerElement();
		singleChunkAnalyzerElement.ReadFromReader(binarySerializationReader);
		return singleChunkAnalyzerElement;
	}

	public static SingleChunkAnalyzerElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SingleChunkAnalyzerElement singleChunkAnalyzerElement = new SingleChunkAnalyzerElement();
		singleChunkAnalyzerElement.ReadFromReader(binarySerializationReader);
		return singleChunkAnalyzerElement;
	}

	public static SingleChunkAnalyzerElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SingleChunkAnalyzerElement singleChunkAnalyzerElement = new SingleChunkAnalyzerElement();
		singleChunkAnalyzerElement.ReadFromReader(binarySerializationReader);
		return singleChunkAnalyzerElement;
	}

	public static SingleChunkAnalyzerElement Deserialize(SerializationReader reader)
	{
		SingleChunkAnalyzerElement singleChunkAnalyzerElement = new SingleChunkAnalyzerElement();
		singleChunkAnalyzerElement.ReadFromReader(reader);
		return singleChunkAnalyzerElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			Cursor = UInt64BinarySerializer.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Cursor);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + UInt64BinarySerializer.GetBinarySerializedSize(Cursor));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
