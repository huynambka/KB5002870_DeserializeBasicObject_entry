using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class BlackBoxTransactionStartRecord : BlackBoxRecord, ICobaltSerializable, IDiagnosticDumpable
{
	public class BlackBoxTransactionStartRecordRootElement : SerializationElementAuto
	{
		public DateTime Time { get; set; }

		public ArrayGuid CorrelationId { get; set; }

		public ulong TransactionNumber { get; set; }

		public static BlackBoxTransactionStartRecordRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			BlackBoxTransactionStartRecordRootElement blackBoxTransactionStartRecordRootElement = new BlackBoxTransactionStartRecordRootElement();
			blackBoxTransactionStartRecordRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return blackBoxTransactionStartRecordRootElement;
		}

		public static BlackBoxTransactionStartRecordRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxTransactionStartRecordRootElement blackBoxTransactionStartRecordRootElement = new BlackBoxTransactionStartRecordRootElement();
			blackBoxTransactionStartRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxTransactionStartRecordRootElement;
		}

		public static BlackBoxTransactionStartRecordRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxTransactionStartRecordRootElement blackBoxTransactionStartRecordRootElement = new BlackBoxTransactionStartRecordRootElement();
			blackBoxTransactionStartRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxTransactionStartRecordRootElement;
		}

		public static BlackBoxTransactionStartRecordRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxTransactionStartRecordRootElement blackBoxTransactionStartRecordRootElement = new BlackBoxTransactionStartRecordRootElement();
			blackBoxTransactionStartRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxTransactionStartRecordRootElement;
		}

		public static BlackBoxTransactionStartRecordRootElement Deserialize(SerializationReader reader)
		{
			BlackBoxTransactionStartRecordRootElement blackBoxTransactionStartRecordRootElement = new BlackBoxTransactionStartRecordRootElement();
			blackBoxTransactionStartRecordRootElement.ReadFromReader(reader);
			return blackBoxTransactionStartRecordRootElement;
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
		{
			if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			Time = DateTimeBinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				CorrelationId = ArrayGuid.ReadFromBinary(reader);
				if (reader.LogicalPosition < positionEndOfItems)
				{
					TransactionNumber = UInt64BinarySerializer.ReadFromBinary(reader);
				}
			}
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
			DateTimeBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Time);
			ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, CorrelationId);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TransactionNumber);
		}

		private ulong SizeItemGroup(int itemGroupId)
		{
			checked
			{
				if (itemGroupId == 0)
				{
					ulong num = 0uL;
					num += DateTimeBinarySerializer.GetBinarySerializedSize(Time);
					num += ArrayGuid.GetBinarySerializedSize(CorrelationId);
					return num + UInt64BinarySerializer.GetBinarySerializedSize(TransactionNumber);
				}
				throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
			}
		}

		protected override void ReadManagedChildElements(SerializationReader reader)
		{
			SerializationReader serializationReader;
			while ((serializationReader = reader.ReadNextChild()) != null)
			{
				_ = serializationReader.ElementId;
			}
		}
	}

	public ArrayGuid CorrelationId { get; set; }

	public ulong TransactionNumber { get; set; }

	public DateTime Time { get; set; }

	public override FormattedString DiagnosticDumpName => "BlackBoxTransactionStartRecord";

	public BlackBoxTransactionStartRecord()
	{
	}

	protected override void SerializeDerived(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new BlackBoxTransactionStartRecordRootElement
		{
			Time = Time,
			CorrelationId = CorrelationId,
			TransactionNumber = TransactionNumber
		}, idOfRootElement);
	}

	public BlackBoxTransactionStartRecord(BlackBoxRecordRootElement baseElement, BlackBoxTransactionStartRecordRootElement element)
		: base(baseElement)
	{
		Time = element.Time;
		CorrelationId = element.CorrelationId;
		TransactionNumber = element.TransactionNumber;
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = (DiagnosticDumpTable)base.ToDiagnosticDump();
		diagnosticDumpTable.AddRow("Time", Time);
		diagnosticDumpTable.AddRow("CorrelationId", CorrelationId);
		diagnosticDumpTable.AddRow("TransactionNumber", TransactionNumber);
		return diagnosticDumpTable;
	}
}
