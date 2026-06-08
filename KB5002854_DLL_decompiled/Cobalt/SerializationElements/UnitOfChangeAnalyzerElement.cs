using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements;

public class UnitOfChangeAnalyzerElement : SerializationElementManual
{
	public UnitOfChangeAnalyzerType TheUnitOfChangeAnalyzerType { get; set; }

	public static UnitOfChangeAnalyzerElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		UnitOfChangeAnalyzerElement unitOfChangeAnalyzerElement = new UnitOfChangeAnalyzerElement();
		unitOfChangeAnalyzerElement.ReadFromReader(new BinarySerializationReader(reader));
		return unitOfChangeAnalyzerElement;
	}

	public static UnitOfChangeAnalyzerElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		UnitOfChangeAnalyzerElement unitOfChangeAnalyzerElement = new UnitOfChangeAnalyzerElement();
		unitOfChangeAnalyzerElement.ReadFromReader(binarySerializationReader);
		return unitOfChangeAnalyzerElement;
	}

	public static UnitOfChangeAnalyzerElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		UnitOfChangeAnalyzerElement unitOfChangeAnalyzerElement = new UnitOfChangeAnalyzerElement();
		unitOfChangeAnalyzerElement.ReadFromReader(binarySerializationReader);
		return unitOfChangeAnalyzerElement;
	}

	public static UnitOfChangeAnalyzerElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		UnitOfChangeAnalyzerElement unitOfChangeAnalyzerElement = new UnitOfChangeAnalyzerElement();
		unitOfChangeAnalyzerElement.ReadFromReader(binarySerializationReader);
		return unitOfChangeAnalyzerElement;
	}

	public static UnitOfChangeAnalyzerElement Deserialize(SerializationReader reader)
	{
		UnitOfChangeAnalyzerElement unitOfChangeAnalyzerElement = new UnitOfChangeAnalyzerElement();
		unitOfChangeAnalyzerElement.ReadFromReader(reader);
		return unitOfChangeAnalyzerElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			TheUnitOfChangeAnalyzerType = (UnitOfChangeAnalyzerType)UInt32BinarySerializer.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)TheUnitOfChangeAnalyzerType);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				return num + UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)TheUnitOfChangeAnalyzerType));
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
