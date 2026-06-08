using System;
using System.Text;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.AllMetrics;

public class ResourceConsumptionMetrics : Metrics, ICobaltSerializable
{
	public class ResourceConsumptionMetricsElement : SerializationElementManual
	{
		public ulong WallClockTimeInNanosec { get; set; }

		public ulong CpuTimeInNanosec { get; set; }

		public ulong ManagedBytes { get; set; }

		public ulong ManagedLohBytes { get; set; }

		public ulong NativeBytes { get; set; }

		public ulong TempBytesInMemory { get; set; }

		public ulong TempBytesOnDisk { get; set; }

		public ulong TempFileCount { get; set; }

		public ulong SqlBlobReads { get; set; }

		public ulong SqlBlobWrites { get; set; }

		public ulong AbsBlobReads { get; set; }

		public ulong AbsBlobWrites { get; set; }

		public static ResourceConsumptionMetricsElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			ResourceConsumptionMetricsElement resourceConsumptionMetricsElement = new ResourceConsumptionMetricsElement();
			resourceConsumptionMetricsElement.ReadFromReader(new BinarySerializationReader(reader));
			return resourceConsumptionMetricsElement;
		}

		public static ResourceConsumptionMetricsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			ResourceConsumptionMetricsElement resourceConsumptionMetricsElement = new ResourceConsumptionMetricsElement();
			resourceConsumptionMetricsElement.ReadFromReader(binarySerializationReader);
			return resourceConsumptionMetricsElement;
		}

		public static ResourceConsumptionMetricsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			ResourceConsumptionMetricsElement resourceConsumptionMetricsElement = new ResourceConsumptionMetricsElement();
			resourceConsumptionMetricsElement.ReadFromReader(binarySerializationReader);
			return resourceConsumptionMetricsElement;
		}

		public static ResourceConsumptionMetricsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			ResourceConsumptionMetricsElement resourceConsumptionMetricsElement = new ResourceConsumptionMetricsElement();
			resourceConsumptionMetricsElement.ReadFromReader(binarySerializationReader);
			return resourceConsumptionMetricsElement;
		}

		public static ResourceConsumptionMetricsElement Deserialize(SerializationReader reader)
		{
			ResourceConsumptionMetricsElement resourceConsumptionMetricsElement = new ResourceConsumptionMetricsElement();
			resourceConsumptionMetricsElement.ReadFromReader(reader);
			return resourceConsumptionMetricsElement;
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
		{
			if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			WallClockTimeInNanosec = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			CpuTimeInNanosec = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			ManagedBytes = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			ManagedLohBytes = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			NativeBytes = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			TempBytesInMemory = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			TempBytesOnDisk = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			TempFileCount = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			SqlBlobReads = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			SqlBlobWrites = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				AbsBlobReads = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition < positionEndOfItems)
				{
					AbsBlobWrites = UInt64BinarySerializer.ReadFromBinary(reader);
				}
			}
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, WallClockTimeInNanosec);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CpuTimeInNanosec);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ManagedBytes);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ManagedLohBytes);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, NativeBytes);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TempBytesInMemory);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TempBytesOnDisk);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TempFileCount);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, SqlBlobReads);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, SqlBlobWrites);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, AbsBlobReads);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, AbsBlobWrites);
		}

		private ulong SizeItemGroup(int itemGroupId)
		{
			checked
			{
				if (itemGroupId == 0)
				{
					ulong num = 0uL;
					num += UInt64BinarySerializer.GetBinarySerializedSize(WallClockTimeInNanosec);
					num += UInt64BinarySerializer.GetBinarySerializedSize(CpuTimeInNanosec);
					num += UInt64BinarySerializer.GetBinarySerializedSize(ManagedBytes);
					num += UInt64BinarySerializer.GetBinarySerializedSize(ManagedLohBytes);
					num += UInt64BinarySerializer.GetBinarySerializedSize(NativeBytes);
					num += UInt64BinarySerializer.GetBinarySerializedSize(TempBytesInMemory);
					num += UInt64BinarySerializer.GetBinarySerializedSize(TempBytesOnDisk);
					num += UInt64BinarySerializer.GetBinarySerializedSize(TempFileCount);
					num += UInt64BinarySerializer.GetBinarySerializedSize(SqlBlobReads);
					num += UInt64BinarySerializer.GetBinarySerializedSize(SqlBlobWrites);
					num += UInt64BinarySerializer.GetBinarySerializedSize(AbsBlobReads);
					return num + UInt64BinarySerializer.GetBinarySerializedSize(AbsBlobWrites);
				}
				throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
			}
		}
	}

	public ulong WallClockTimeInNanosec { get; set; }

	public ulong CpuTimeInNanosec { get; set; }

	public ulong ManagedBytes { get; set; }

	public ulong ManagedLohBytes { get; set; }

	public ulong NativeBytes { get; set; }

	public ulong TempBytesInMemory { get; set; }

	public ulong TempBytesOnDisk { get; set; }

	public ulong TempFileCount { get; set; }

	public ulong SqlBlobReads { get; set; }

	public ulong SqlBlobWrites { get; set; }

	public ulong AbsBlobReads { get; set; }

	public ulong AbsBlobWrites { get; set; }

	public override string DisplayName => "ResourceConsumptionMetrics";

	protected void AddToDiagnosticTable(DiagnosticDumpTable table)
	{
		table.AddRow("WallClockTime", this.WallClockTimeInMsec());
		table.AddRow("CpuTime", this.CpuTimeInMsec());
		table.AddRow("ManagedBytes", new ByteSize(ManagedBytes));
		table.AddRow("ManagedLohBytes", new ByteSize(ManagedLohBytes));
		table.AddRow("NativeBytes", new ByteSize(NativeBytes));
		table.AddRow("TempBytesInMemory", new ByteSize(TempBytesInMemory));
		table.AddRow("TempBytesOnDisk", new ByteSize(TempBytesOnDisk));
		table.AddRow("TempFileCount", TempFileCount);
		table.AddRow("SqlBlobReads", SqlBlobReads);
		table.AddRow("SqlBlobWrites", SqlBlobWrites);
		table.AddRow("AbsBlobReads", AbsBlobReads);
		table.AddRow("AbsBlobWrites", AbsBlobWrites);
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[{0}: ", "TotalResources");
		stringBuilder.AppendFormat("Wall-{0},Cpu-{1},Soh-{2},AbsBlobReads-{3},AbsBlobWrites-{4},SqlBlobReads-{5},SqlBlobWrites-{6}", this.WallClockTimeInMsec(), this.CpuTimeInMsec(), new ByteSize(ManagedBytes), AbsBlobReads, AbsBlobWrites, SqlBlobReads, SqlBlobWrites);
		if (ManagedLohBytes != 0)
		{
			stringBuilder.AppendFormat(",Loh-{0}", new ByteSize(ManagedLohBytes));
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

	public ResourceConsumptionMetrics CloneMetrics()
	{
		ResourceConsumptionMetrics resourceConsumptionMetrics = new ResourceConsumptionMetrics();
		resourceConsumptionMetrics.AddFrom(this, copyNonNumericProperties: true);
		return resourceConsumptionMetrics;
	}

	public override object Clone()
	{
		return CloneMetrics();
	}

	public void AddFrom(ResourceConsumptionMetrics source, bool copyNonNumericProperties = false)
	{
		checked
		{
			if (source != null)
			{
				WallClockTimeInNanosec += source.WallClockTimeInNanosec;
				CpuTimeInNanosec += source.CpuTimeInNanosec;
				ManagedBytes += source.ManagedBytes;
				ManagedLohBytes += source.ManagedLohBytes;
				NativeBytes += source.NativeBytes;
				TempBytesInMemory += source.TempBytesInMemory;
				TempBytesOnDisk += source.TempBytesOnDisk;
				TempFileCount += source.TempFileCount;
				SqlBlobReads += source.SqlBlobReads;
				SqlBlobWrites += source.SqlBlobWrites;
				AbsBlobReads += source.AbsBlobReads;
				AbsBlobWrites += source.AbsBlobWrites;
			}
		}
	}

	public void Subtract(ResourceConsumptionMetrics source)
	{
		checked
		{
			if (source != null)
			{
				WallClockTimeInNanosec -= source.WallClockTimeInNanosec;
				CpuTimeInNanosec -= source.CpuTimeInNanosec;
				ManagedBytes -= source.ManagedBytes;
				ManagedLohBytes -= source.ManagedLohBytes;
				NativeBytes -= source.NativeBytes;
				TempBytesInMemory -= source.TempBytesInMemory;
				TempBytesOnDisk -= source.TempBytesOnDisk;
				TempFileCount -= source.TempFileCount;
				SqlBlobReads -= source.SqlBlobReads;
				SqlBlobWrites -= source.SqlBlobWrites;
				AbsBlobReads -= source.AbsBlobReads;
				AbsBlobWrites -= source.AbsBlobWrites;
			}
		}
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable("Metric", "Value");
		AddToDiagnosticTable(diagnosticDumpTable);
		return diagnosticDumpTable;
	}

	public static ResourceConsumptionMetrics Deserialize(SerializationReader reader)
	{
		ResourceConsumptionMetricsElement element = ResourceConsumptionMetricsElement.Deserialize(reader);
		return new ResourceConsumptionMetrics(element);
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new ResourceConsumptionMetricsElement
		{
			WallClockTimeInNanosec = WallClockTimeInNanosec,
			CpuTimeInNanosec = CpuTimeInNanosec,
			ManagedBytes = ManagedBytes,
			ManagedLohBytes = ManagedLohBytes,
			NativeBytes = NativeBytes,
			TempBytesInMemory = TempBytesInMemory,
			TempBytesOnDisk = TempBytesOnDisk,
			TempFileCount = TempFileCount,
			SqlBlobReads = SqlBlobReads,
			SqlBlobWrites = SqlBlobWrites,
			AbsBlobReads = AbsBlobReads,
			AbsBlobWrites = AbsBlobWrites
		}, idOfRootElement);
	}

	protected ResourceConsumptionMetrics(ResourceConsumptionMetricsElement element)
	{
		WallClockTimeInNanosec = element.WallClockTimeInNanosec;
		CpuTimeInNanosec = element.CpuTimeInNanosec;
		ManagedBytes = element.ManagedBytes;
		ManagedLohBytes = element.ManagedLohBytes;
		NativeBytes = element.NativeBytes;
		TempBytesInMemory = element.TempBytesInMemory;
		TempBytesOnDisk = element.TempBytesOnDisk;
		TempFileCount = element.TempFileCount;
		SqlBlobReads = element.SqlBlobReads;
		SqlBlobWrites = element.SqlBlobWrites;
		AbsBlobReads = element.AbsBlobReads;
		AbsBlobWrites = element.AbsBlobWrites;
	}

	public ResourceConsumptionMetrics()
	{
	}
}
