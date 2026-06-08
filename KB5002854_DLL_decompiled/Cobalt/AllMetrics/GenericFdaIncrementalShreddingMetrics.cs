using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;

namespace Cobalt.AllMetrics;

public class GenericFdaIncrementalShreddingMetrics : Metrics, ICobaltSerializable
{
	public class GenericFdaIncrementalShreddingMetricsElement : SerializationElementManual
	{
		public ulong ExistingDataMaintained { get; set; }

		public ulong NewDataCopied { get; set; }

		public long ExistingSubgraphsMaintained { get; set; }

		public long NewNodesAdded { get; set; }

		public static GenericFdaIncrementalShreddingMetricsElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			GenericFdaIncrementalShreddingMetricsElement genericFdaIncrementalShreddingMetricsElement = new GenericFdaIncrementalShreddingMetricsElement();
			genericFdaIncrementalShreddingMetricsElement.ReadFromReader(new BinarySerializationReader(reader));
			return genericFdaIncrementalShreddingMetricsElement;
		}

		public static GenericFdaIncrementalShreddingMetricsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			GenericFdaIncrementalShreddingMetricsElement genericFdaIncrementalShreddingMetricsElement = new GenericFdaIncrementalShreddingMetricsElement();
			genericFdaIncrementalShreddingMetricsElement.ReadFromReader(binarySerializationReader);
			return genericFdaIncrementalShreddingMetricsElement;
		}

		public static GenericFdaIncrementalShreddingMetricsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			GenericFdaIncrementalShreddingMetricsElement genericFdaIncrementalShreddingMetricsElement = new GenericFdaIncrementalShreddingMetricsElement();
			genericFdaIncrementalShreddingMetricsElement.ReadFromReader(binarySerializationReader);
			return genericFdaIncrementalShreddingMetricsElement;
		}

		public static GenericFdaIncrementalShreddingMetricsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			GenericFdaIncrementalShreddingMetricsElement genericFdaIncrementalShreddingMetricsElement = new GenericFdaIncrementalShreddingMetricsElement();
			genericFdaIncrementalShreddingMetricsElement.ReadFromReader(binarySerializationReader);
			return genericFdaIncrementalShreddingMetricsElement;
		}

		public static GenericFdaIncrementalShreddingMetricsElement Deserialize(SerializationReader reader)
		{
			GenericFdaIncrementalShreddingMetricsElement genericFdaIncrementalShreddingMetricsElement = new GenericFdaIncrementalShreddingMetricsElement();
			genericFdaIncrementalShreddingMetricsElement.ReadFromReader(reader);
			return genericFdaIncrementalShreddingMetricsElement;
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
		{
			if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			ExistingDataMaintained = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			NewDataCopied = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				ExistingSubgraphsMaintained = Primitives.ReadInt64(reader);
				if (reader.LogicalPosition < positionEndOfItems)
				{
					NewNodesAdded = Primitives.ReadInt64(reader);
				}
			}
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ExistingDataMaintained);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, NewDataCopied);
			Primitives.WriteInt64(binaryWriter.BinaryWriter, ExistingSubgraphsMaintained);
			Primitives.WriteInt64(binaryWriter.BinaryWriter, NewNodesAdded);
		}

		private ulong SizeItemGroup(int itemGroupId)
		{
			checked
			{
				if (itemGroupId == 0)
				{
					ulong num = 0uL;
					num += UInt64BinarySerializer.GetBinarySerializedSize(ExistingDataMaintained);
					num += UInt64BinarySerializer.GetBinarySerializedSize(NewDataCopied);
					num += Primitives.SerializedSizeOfInt64(ExistingSubgraphsMaintained);
					return num + Primitives.SerializedSizeOfInt64(NewNodesAdded);
				}
				throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
			}
		}
	}

	public ulong ExistingDataMaintained { get; set; }

	public ulong NewDataCopied { get; set; }

	public int ExistingSubgraphsMaintained { get; set; }

	public int NewNodesAdded { get; set; }

	public override string DisplayName => "GenericFdaIncrementalShreddingMetrics";

	public GenericFdaIncrementalShreddingMetrics CloneMetrics()
	{
		GenericFdaIncrementalShreddingMetrics genericFdaIncrementalShreddingMetrics = new GenericFdaIncrementalShreddingMetrics();
		genericFdaIncrementalShreddingMetrics.AddFrom(this, copyNonNumericProperties: true);
		return genericFdaIncrementalShreddingMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(GenericFdaIncrementalShreddingMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				ExistingDataMaintained += source.ExistingDataMaintained;
				NewDataCopied += source.NewDataCopied;
				ExistingSubgraphsMaintained += source.ExistingSubgraphsMaintained;
				NewNodesAdded += source.NewNodesAdded;
			}
		}
	}

	public void Subtract(GenericFdaIncrementalShreddingMetrics source)
	{
		checked
		{
			if (source != null)
			{
				ExistingDataMaintained -= source.ExistingDataMaintained;
				NewDataCopied -= source.NewDataCopied;
				ExistingSubgraphsMaintained -= source.ExistingSubgraphsMaintained;
				NewNodesAdded -= source.NewNodesAdded;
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
		table.AddRow("ExistingDataMaintained", ExistingDataMaintained);
		table.AddRow("NewDataCopied", NewDataCopied);
		table.AddRow("ExistingSubgraphsMaintained", ExistingSubgraphsMaintained);
		table.AddRow("NewNodesAdded", NewNodesAdded);
	}

	public static GenericFdaIncrementalShreddingMetrics Deserialize(SerializationReader reader)
	{
		GenericFdaIncrementalShreddingMetricsElement element = GenericFdaIncrementalShreddingMetricsElement.Deserialize(reader);
		return new GenericFdaIncrementalShreddingMetrics(element);
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new GenericFdaIncrementalShreddingMetricsElement
		{
			ExistingDataMaintained = ExistingDataMaintained,
			NewDataCopied = NewDataCopied,
			ExistingSubgraphsMaintained = ExistingSubgraphsMaintained,
			NewNodesAdded = NewNodesAdded
		}, idOfRootElement);
	}

	protected GenericFdaIncrementalShreddingMetrics(GenericFdaIncrementalShreddingMetricsElement element)
	{
		ExistingDataMaintained = element.ExistingDataMaintained;
		NewDataCopied = element.NewDataCopied;
		checked
		{
			ExistingSubgraphsMaintained = (int)element.ExistingSubgraphsMaintained;
			NewNodesAdded = (int)element.NewNodesAdded;
		}
	}

	public GenericFdaIncrementalShreddingMetrics()
	{
	}
}
