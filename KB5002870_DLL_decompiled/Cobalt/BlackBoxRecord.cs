using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public abstract class BlackBoxRecord : ICobaltSerializable, IDiagnosticDumpable
{
	public class BlackBoxRecordRootElement : SerializationElementAuto
	{
		public ulong TypeId { get; set; }

		public static BlackBoxRecordRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			BlackBoxRecordRootElement blackBoxRecordRootElement = new BlackBoxRecordRootElement();
			blackBoxRecordRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return blackBoxRecordRootElement;
		}

		public static BlackBoxRecordRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxRecordRootElement blackBoxRecordRootElement = new BlackBoxRecordRootElement();
			blackBoxRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxRecordRootElement;
		}

		public static BlackBoxRecordRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxRecordRootElement blackBoxRecordRootElement = new BlackBoxRecordRootElement();
			blackBoxRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxRecordRootElement;
		}

		public static BlackBoxRecordRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxRecordRootElement blackBoxRecordRootElement = new BlackBoxRecordRootElement();
			blackBoxRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxRecordRootElement;
		}

		public static BlackBoxRecordRootElement Deserialize(SerializationReader reader)
		{
			BlackBoxRecordRootElement blackBoxRecordRootElement = new BlackBoxRecordRootElement();
			blackBoxRecordRootElement.ReadFromReader(reader);
			return blackBoxRecordRootElement;
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
		{
			if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
			{
				TypeId = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TypeId);
		}

		private ulong SizeItemGroup(int itemGroupId)
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				return checked(num + UInt64BinarySerializer.GetBinarySerializedSize(TypeId));
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}

		protected override void ReadManagedChildElements(SerializationReader reader)
		{
			SerializationReader serializationReader;
			while ((serializationReader = reader.ReadNextChild()) != null)
			{
				switch (serializationReader.ElementId)
				{
				case 1:
					SetNextChild(serializationReader);
					return;
				case 2:
					SetNextChild(serializationReader);
					return;
				case 3:
					SetNextChild(serializationReader);
					return;
				case 4:
					SetNextChild(serializationReader);
					return;
				case 5:
					SetNextChild(serializationReader);
					return;
				case 6:
					SetNextChild(serializationReader);
					return;
				case 7:
					SetNextChild(serializationReader);
					return;
				case 8:
					SetNextChild(serializationReader);
					return;
				case 9:
					SetNextChild(serializationReader);
					return;
				case 10:
					SetNextChild(serializationReader);
					return;
				case 11:
					SetNextChild(serializationReader);
					return;
				}
			}
		}
	}

	public virtual FormattedString DiagnosticDumpName => "BlackBoxRecord";

	protected BlackBoxRecord()
	{
	}

	protected abstract void SerializeDerived(SerializationWriter writer, int idOfRootElement, int scope = 0);

	public static BlackBoxRecord Deserialize(SerializationReader reader)
	{
		BlackBoxRecordRootElement blackBoxRecordRootElement = BlackBoxRecordRootElement.Deserialize(reader);
		if (blackBoxRecordRootElement.TypeId == 1)
		{
			return new BlackBoxTransactionStartRecord(blackBoxRecordRootElement, blackBoxRecordRootElement.FindChild(1).Cast<BlackBoxTransactionStartRecord.BlackBoxTransactionStartRecordRootElement>());
		}
		if (blackBoxRecordRootElement.TypeId == 2)
		{
			return new BlackBoxTransactionEndRecord(blackBoxRecordRootElement, blackBoxRecordRootElement.FindChild(2).Cast<BlackBoxTransactionEndRecord.BlackBoxTransactionEndRecordRootElement>());
		}
		if (blackBoxRecordRootElement.TypeId == 3)
		{
			return new BlackBoxDataElementGraphRecord(blackBoxRecordRootElement, blackBoxRecordRootElement.FindChild(3).Cast<BlackBoxDataElementGraphRecord.BlackBoxDataElementGraphRecordRootElement>());
		}
		if (blackBoxRecordRootElement.TypeId == 4)
		{
			return new BlackBoxBlobAggregatorCommitRecord(blackBoxRecordRootElement, blackBoxRecordRootElement.FindChild(4).Cast<BlackBoxBlobAggregatorCommitRecord.BlackBoxBlobAggregatorCommitRecordRootElement>());
		}
		if (blackBoxRecordRootElement.TypeId == 5)
		{
			return new BlackBoxPutChangesUpdateRecord(blackBoxRecordRootElement, blackBoxRecordRootElement.FindChild(5).Cast<BlackBoxPutChangesUpdateRecord.BlackBoxPutChangesUpdateRecordRootElement>());
		}
		if (blackBoxRecordRootElement.TypeId == 6)
		{
			return new BlackBoxAllocateExtendedGuidRangeRecord(blackBoxRecordRootElement, blackBoxRecordRootElement.FindChild(6).Cast<BlackBoxAllocateExtendedGuidRangeRecord.BlackBoxAllocateExtendedGuidRangeRecordRootElement>());
		}
		if (blackBoxRecordRootElement.TypeId == 7)
		{
			return new BlackBoxSetStreamDataRecord(blackBoxRecordRootElement, blackBoxRecordRootElement.FindChild(7).Cast<BlackBoxSetStreamDataRecord.BlackBoxSetStreamDataRecordRootElement>());
		}
		if (blackBoxRecordRootElement.TypeId == 8)
		{
			return new BlackBoxCreateStreamUpdateSessionRecord(blackBoxRecordRootElement, blackBoxRecordRootElement.FindChild(8).Cast<BlackBoxCreateStreamUpdateSessionRecord.BlackBoxCreateStreamUpdateSessionRecordRootElement>());
		}
		if (blackBoxRecordRootElement.TypeId == 9)
		{
			return new BlackBoxStreamFragmentUpdateRecord(blackBoxRecordRootElement, blackBoxRecordRootElement.FindChild(9).Cast<BlackBoxStreamFragmentUpdateRecord.BlackBoxStreamFragmentUpdateRecordRootElement>());
		}
		if (blackBoxRecordRootElement.TypeId == 10)
		{
			return new BlackBoxCommitStreamUpdateRecord(blackBoxRecordRootElement, blackBoxRecordRootElement.FindChild(10).Cast<BlackBoxCommitStreamUpdateRecord.BlackBoxCommitStreamUpdateRecordRootElement>());
		}
		if (blackBoxRecordRootElement.TypeId == 11)
		{
			return new BlackBoxAbortStreamUpdateRecord(blackBoxRecordRootElement, blackBoxRecordRootElement.FindChild(11).Cast<BlackBoxAbortStreamUpdateRecord.BlackBoxAbortStreamUpdateRecordRootElement>());
		}
		return null;
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		ulong typeId;
		int idOfRootElement2;
		if (this is BlackBoxTransactionStartRecord)
		{
			typeId = 1uL;
			idOfRootElement2 = 1;
		}
		else if (this is BlackBoxTransactionEndRecord)
		{
			typeId = 2uL;
			idOfRootElement2 = 2;
		}
		else if (this is BlackBoxDataElementGraphRecord)
		{
			typeId = 3uL;
			idOfRootElement2 = 3;
		}
		else if (this is BlackBoxBlobAggregatorCommitRecord)
		{
			typeId = 4uL;
			idOfRootElement2 = 4;
		}
		else if (this is BlackBoxPutChangesUpdateRecord)
		{
			typeId = 5uL;
			idOfRootElement2 = 5;
		}
		else if (this is BlackBoxAllocateExtendedGuidRangeRecord)
		{
			typeId = 6uL;
			idOfRootElement2 = 6;
		}
		else if (this is BlackBoxSetStreamDataRecord)
		{
			typeId = 7uL;
			idOfRootElement2 = 7;
		}
		else if (this is BlackBoxCreateStreamUpdateSessionRecord)
		{
			typeId = 8uL;
			idOfRootElement2 = 8;
		}
		else if (this is BlackBoxStreamFragmentUpdateRecord)
		{
			typeId = 9uL;
			idOfRootElement2 = 9;
		}
		else if (this is BlackBoxCommitStreamUpdateRecord)
		{
			typeId = 10uL;
			idOfRootElement2 = 10;
		}
		else
		{
			if (!(this is BlackBoxAbortStreamUpdateRecord))
			{
				throw new ArgumentException();
			}
			typeId = 11uL;
			idOfRootElement2 = 11;
		}
		BlackBoxRecordRootElement blackBoxRecordRootElement = new BlackBoxRecordRootElement();
		blackBoxRecordRootElement.TypeId = typeId;
		BlackBoxRecordRootElement element = blackBoxRecordRootElement;
		writer.WriteStart(element, idOfRootElement);
		SerializeDerived(writer, idOfRootElement2);
		writer.WriteEnd(element);
	}

	protected BlackBoxRecord(BlackBoxRecordRootElement element)
	{
	}

	public virtual object ToDiagnosticDump()
	{
		return new DiagnosticDumpTable();
	}
}
