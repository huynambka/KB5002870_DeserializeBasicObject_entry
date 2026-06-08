using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.AllMetrics;

public class ReferenceGuidHashTableMetrics : Metrics, ICobaltSerializable
{
	public class ReferenceGuidHashTableMetricsElement : SerializationElementManual
	{
		public ulong MaxEntryCount { get; set; }

		public ulong TableHitCount { get; set; }

		public ulong TableMissCount { get; set; }

		public ulong RotationCount { get; set; }

		public static ReferenceGuidHashTableMetricsElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			ReferenceGuidHashTableMetricsElement referenceGuidHashTableMetricsElement = new ReferenceGuidHashTableMetricsElement();
			referenceGuidHashTableMetricsElement.ReadFromReader(new BinarySerializationReader(reader));
			return referenceGuidHashTableMetricsElement;
		}

		public static ReferenceGuidHashTableMetricsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			ReferenceGuidHashTableMetricsElement referenceGuidHashTableMetricsElement = new ReferenceGuidHashTableMetricsElement();
			referenceGuidHashTableMetricsElement.ReadFromReader(binarySerializationReader);
			return referenceGuidHashTableMetricsElement;
		}

		public static ReferenceGuidHashTableMetricsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			ReferenceGuidHashTableMetricsElement referenceGuidHashTableMetricsElement = new ReferenceGuidHashTableMetricsElement();
			referenceGuidHashTableMetricsElement.ReadFromReader(binarySerializationReader);
			return referenceGuidHashTableMetricsElement;
		}

		public static ReferenceGuidHashTableMetricsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			ReferenceGuidHashTableMetricsElement referenceGuidHashTableMetricsElement = new ReferenceGuidHashTableMetricsElement();
			referenceGuidHashTableMetricsElement.ReadFromReader(binarySerializationReader);
			return referenceGuidHashTableMetricsElement;
		}

		public static ReferenceGuidHashTableMetricsElement Deserialize(SerializationReader reader)
		{
			ReferenceGuidHashTableMetricsElement referenceGuidHashTableMetricsElement = new ReferenceGuidHashTableMetricsElement();
			referenceGuidHashTableMetricsElement.ReadFromReader(reader);
			return referenceGuidHashTableMetricsElement;
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
		{
			if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			MaxEntryCount = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			TableHitCount = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				TableMissCount = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition < positionEndOfItems)
				{
					RotationCount = UInt64BinarySerializer.ReadFromBinary(reader);
				}
			}
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, MaxEntryCount);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TableHitCount);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TableMissCount);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, RotationCount);
		}

		private ulong SizeItemGroup(int itemGroupId)
		{
			checked
			{
				if (itemGroupId == 0)
				{
					ulong num = 0uL;
					num += UInt64BinarySerializer.GetBinarySerializedSize(MaxEntryCount);
					num += UInt64BinarySerializer.GetBinarySerializedSize(TableHitCount);
					num += UInt64BinarySerializer.GetBinarySerializedSize(TableMissCount);
					return num + UInt64BinarySerializer.GetBinarySerializedSize(RotationCount);
				}
				throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
			}
		}
	}

	public ulong MaxEntryCount { get; set; }

	public ulong TableHitCount { get; set; }

	public ulong TableMissCount { get; set; }

	public ulong RotationCount { get; set; }

	public override string DisplayName => "ReferenceGuidHashTableMetrics";

	public ReferenceGuidHashTableMetrics CloneMetrics()
	{
		ReferenceGuidHashTableMetrics referenceGuidHashTableMetrics = new ReferenceGuidHashTableMetrics();
		referenceGuidHashTableMetrics.AddFrom(this, copyNonNumericProperties: true);
		return referenceGuidHashTableMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(ReferenceGuidHashTableMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				MaxEntryCount += source.MaxEntryCount;
				TableHitCount += source.TableHitCount;
				TableMissCount += source.TableMissCount;
				RotationCount += source.RotationCount;
			}
		}
	}

	public void Subtract(ReferenceGuidHashTableMetrics source)
	{
		checked
		{
			if (source != null)
			{
				MaxEntryCount -= source.MaxEntryCount;
				TableHitCount -= source.TableHitCount;
				TableMissCount -= source.TableMissCount;
				RotationCount -= source.RotationCount;
			}
		}
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable("Metric", "Value");
		AddToDiagnosticTable(diagnosticDumpTable);
		return diagnosticDumpTable;
	}

	protected void AddToDiagnosticTable(DiagnosticDumpTable table)
	{
		table.AddRow("MaxEntryCount", MaxEntryCount);
		table.AddRow("TableHitCount", TableHitCount);
		table.AddRow("TableMissCount", TableMissCount);
		table.AddRow("RotationCount", RotationCount);
	}

	public static ReferenceGuidHashTableMetrics Deserialize(SerializationReader reader)
	{
		ReferenceGuidHashTableMetricsElement element = ReferenceGuidHashTableMetricsElement.Deserialize(reader);
		return new ReferenceGuidHashTableMetrics(element);
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new ReferenceGuidHashTableMetricsElement
		{
			MaxEntryCount = MaxEntryCount,
			TableHitCount = TableHitCount,
			TableMissCount = TableMissCount,
			RotationCount = RotationCount
		}, idOfRootElement);
	}

	protected ReferenceGuidHashTableMetrics(ReferenceGuidHashTableMetricsElement element)
	{
		MaxEntryCount = element.MaxEntryCount;
		TableHitCount = element.TableHitCount;
		TableMissCount = element.TableMissCount;
		RotationCount = element.RotationCount;
	}

	public ReferenceGuidHashTableMetrics()
	{
	}
}
