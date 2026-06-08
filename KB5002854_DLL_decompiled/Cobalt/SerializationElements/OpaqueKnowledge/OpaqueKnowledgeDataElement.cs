using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.OpaqueKnowledge;

public class OpaqueKnowledgeDataElement : SerializationElementManual
{
	public ExtendedGuid Id { get; set; }

	public Atom Data { get; set; }

	public static OpaqueKnowledgeDataElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		OpaqueKnowledgeDataElement opaqueKnowledgeDataElement = new OpaqueKnowledgeDataElement();
		opaqueKnowledgeDataElement.ReadFromReader(new BinarySerializationReader(reader));
		return opaqueKnowledgeDataElement;
	}

	public static OpaqueKnowledgeDataElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		OpaqueKnowledgeDataElement opaqueKnowledgeDataElement = new OpaqueKnowledgeDataElement();
		opaqueKnowledgeDataElement.ReadFromReader(binarySerializationReader);
		return opaqueKnowledgeDataElement;
	}

	public static OpaqueKnowledgeDataElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		OpaqueKnowledgeDataElement opaqueKnowledgeDataElement = new OpaqueKnowledgeDataElement();
		opaqueKnowledgeDataElement.ReadFromReader(binarySerializationReader);
		return opaqueKnowledgeDataElement;
	}

	public static OpaqueKnowledgeDataElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		OpaqueKnowledgeDataElement opaqueKnowledgeDataElement = new OpaqueKnowledgeDataElement();
		opaqueKnowledgeDataElement.ReadFromReader(binarySerializationReader);
		return opaqueKnowledgeDataElement;
	}

	public static OpaqueKnowledgeDataElement Deserialize(SerializationReader reader)
	{
		OpaqueKnowledgeDataElement opaqueKnowledgeDataElement = new OpaqueKnowledgeDataElement();
		opaqueKnowledgeDataElement.ReadFromReader(reader);
		return opaqueKnowledgeDataElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			Id = ExtendedGuid.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Data = Atom.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		ExtendedGuid.WriteToBinary(binaryWriter.BinaryWriter, Id);
		Atom.WriteToBinary(binaryWriter.BinaryWriter, Data);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += ExtendedGuid.GetBinarySerializedSize(Id);
				return num + Atom.GetBinarySerializedSize(Data);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
