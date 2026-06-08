using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class BlackBoxAllocateExtendedGuidRangeRecord : BlackBoxRecord, ICobaltSerializable, IDiagnosticDumpable
{
	public class BlackBoxAllocateExtendedGuidRangeRecordRootElement : SerializationElementAuto
	{
		public ArrayGuid GuidComponent { get; set; }

		public Range IntegerRange { get; set; }

		public static BlackBoxAllocateExtendedGuidRangeRecordRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			BlackBoxAllocateExtendedGuidRangeRecordRootElement blackBoxAllocateExtendedGuidRangeRecordRootElement = new BlackBoxAllocateExtendedGuidRangeRecordRootElement();
			blackBoxAllocateExtendedGuidRangeRecordRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return blackBoxAllocateExtendedGuidRangeRecordRootElement;
		}

		public static BlackBoxAllocateExtendedGuidRangeRecordRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxAllocateExtendedGuidRangeRecordRootElement blackBoxAllocateExtendedGuidRangeRecordRootElement = new BlackBoxAllocateExtendedGuidRangeRecordRootElement();
			blackBoxAllocateExtendedGuidRangeRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxAllocateExtendedGuidRangeRecordRootElement;
		}

		public static BlackBoxAllocateExtendedGuidRangeRecordRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxAllocateExtendedGuidRangeRecordRootElement blackBoxAllocateExtendedGuidRangeRecordRootElement = new BlackBoxAllocateExtendedGuidRangeRecordRootElement();
			blackBoxAllocateExtendedGuidRangeRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxAllocateExtendedGuidRangeRecordRootElement;
		}

		public static BlackBoxAllocateExtendedGuidRangeRecordRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			BlackBoxAllocateExtendedGuidRangeRecordRootElement blackBoxAllocateExtendedGuidRangeRecordRootElement = new BlackBoxAllocateExtendedGuidRangeRecordRootElement();
			blackBoxAllocateExtendedGuidRangeRecordRootElement.ReadFromReader(binarySerializationReader);
			return blackBoxAllocateExtendedGuidRangeRecordRootElement;
		}

		public static BlackBoxAllocateExtendedGuidRangeRecordRootElement Deserialize(SerializationReader reader)
		{
			BlackBoxAllocateExtendedGuidRangeRecordRootElement blackBoxAllocateExtendedGuidRangeRecordRootElement = new BlackBoxAllocateExtendedGuidRangeRecordRootElement();
			blackBoxAllocateExtendedGuidRangeRecordRootElement.ReadFromReader(reader);
			return blackBoxAllocateExtendedGuidRangeRecordRootElement;
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
		{
			if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
			{
				GuidComponent = ArrayGuid.ReadFromBinary(reader);
				if (reader.LogicalPosition < positionEndOfItems)
				{
					IntegerRange = Range.ReadFromBinary(reader);
				}
			}
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
			ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, GuidComponent);
			Range.WriteToBinary(binaryWriter.BinaryWriter, IntegerRange);
		}

		private ulong SizeItemGroup(int itemGroupId)
		{
			checked
			{
				if (itemGroupId == 0)
				{
					ulong num = 0uL;
					num += ArrayGuid.GetBinarySerializedSize(GuidComponent);
					return num + Range.GetBinarySerializedSize(IntegerRange);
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

	public ArrayGuid GuidComponent { get; set; }

	public Range IntegerRange { get; set; }

	public override FormattedString DiagnosticDumpName => "BlackBoxAllocateExtendedGuidRangeRecord";

	protected override void SerializeDerived(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new BlackBoxAllocateExtendedGuidRangeRecordRootElement
		{
			GuidComponent = GuidComponent,
			IntegerRange = IntegerRange
		}, idOfRootElement);
	}

	public BlackBoxAllocateExtendedGuidRangeRecord(BlackBoxRecordRootElement baseElement, BlackBoxAllocateExtendedGuidRangeRecordRootElement element)
		: base(baseElement)
	{
		GuidComponent = element.GuidComponent;
		IntegerRange = element.IntegerRange;
	}

	public BlackBoxAllocateExtendedGuidRangeRecord()
	{
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = (DiagnosticDumpTable)base.ToDiagnosticDump();
		diagnosticDumpTable.AddRow("GuidComponent", GuidComponent);
		diagnosticDumpTable.AddRow("IntegerRange", IntegerRange);
		return diagnosticDumpTable;
	}
}
