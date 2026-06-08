using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class BlackBoxTransactionEndRecord : BlackBoxRecord, ICobaltSerializable, IDiagnosticDumpable
{
	public class BlackBoxTransactionEndRecordRootElement : SerializationElementAuto
	{
		public ulong Duration { get; set; }

		public static BlackBoxTransactionEndRecordRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			BlackBoxTransactionEndRecordRootElement blackBoxTransactionEndRecordRootElement = new BlackBoxTransactionEndRecordRootElement();
			blackBoxTransactionEndRecordRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return blackBoxTransactionEndRecordRootElement;
		}

		public static BlackBoxTransactionEndRecordRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxTransactionEndRecordRootElement blackBoxTransactionEndRecordRootElement = new BlackBoxTransactionEndRecordRootElement();
			blackBoxTransactionEndRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxTransactionEndRecordRootElement;
		}

		public static BlackBoxTransactionEndRecordRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxTransactionEndRecordRootElement blackBoxTransactionEndRecordRootElement = new BlackBoxTransactionEndRecordRootElement();
			blackBoxTransactionEndRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxTransactionEndRecordRootElement;
		}

		public static BlackBoxTransactionEndRecordRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxTransactionEndRecordRootElement blackBoxTransactionEndRecordRootElement = new BlackBoxTransactionEndRecordRootElement();
			blackBoxTransactionEndRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxTransactionEndRecordRootElement;
		}

		public static BlackBoxTransactionEndRecordRootElement Deserialize(SerializationReader reader)
		{
			BlackBoxTransactionEndRecordRootElement blackBoxTransactionEndRecordRootElement = new BlackBoxTransactionEndRecordRootElement();
			blackBoxTransactionEndRecordRootElement.ReadFromReader(reader);
			return blackBoxTransactionEndRecordRootElement;
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
		{
			if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
			{
				Duration = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Duration);
		}

		private ulong SizeItemGroup(int itemGroupId)
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				return checked(num + UInt64BinarySerializer.GetBinarySerializedSize(Duration));
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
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

	public ulong Duration { get; set; }

	public override FormattedString DiagnosticDumpName => "BlackBoxTransactionEndRecord";

	public BlackBoxTransactionEndRecord()
	{
	}

	protected override void SerializeDerived(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new BlackBoxTransactionEndRecordRootElement
		{
			Duration = Duration
		}, idOfRootElement);
	}

	public BlackBoxTransactionEndRecord(BlackBoxRecordRootElement baseElement, BlackBoxTransactionEndRecordRootElement element)
		: base(baseElement)
	{
		Duration = element.Duration;
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = (DiagnosticDumpTable)base.ToDiagnosticDump();
		diagnosticDumpTable.AddRow("Duration", Duration);
		return diagnosticDumpTable;
	}
}
