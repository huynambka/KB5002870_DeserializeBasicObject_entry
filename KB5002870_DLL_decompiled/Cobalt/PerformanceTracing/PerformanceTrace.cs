using System;
using System.Collections.Generic;
using System.Text;
using Cobalt.AllMetrics;
using Cobalt.Serialization;

namespace Cobalt.PerformanceTracing;

public abstract class PerformanceTrace : ICobaltSerializable, IDiagnosticDumpable, ICloneable
{
	public abstract class BuilderBase
	{
		private ulong _nextSequenceNumber;

		public abstract PerformanceTraceType TraceType { get; }

		public abstract void LogEvent(PerformanceTraceEvent traceEvent);

		public abstract PerformanceTrace ToPerformanceTrace(ResourceConsumptionMetrics totalResourceUsage, IEnumerable<PerformanceTraceEvent> outstandingEvents = null);

		public ulong AllocateSequenceNumber()
		{
			return checked(_nextSequenceNumber++);
		}
	}

	public ResourceConsumptionMetrics TotalResourceUsage { get; protected set; }

	public abstract FormattedString DiagnosticDumpName { get; }

	public abstract ResourceConsumptionMetrics GetTotalResourceUsageForComponent(ComponentId componentId);

	public abstract IEnumerable<Tuple<ComponentId, ResourceConsumptionMetrics>> GetTotalResourceUsageForComponents();

	protected PerformanceTrace(ResourceConsumptionMetrics totalResourceUsage)
	{
		TotalResourceUsage = totalResourceUsage;
	}

	protected void CheckTotalResourceUsage()
	{
		if (!Log.IsEnabled(ComponentId.PerformanceTracing, Log.Level.Verbose))
		{
			return;
		}
		ResourceConsumptionMetrics resourceConsumptionMetrics = new ResourceConsumptionMetrics();
		foreach (Tuple<ComponentId, ResourceConsumptionMetrics> totalResourceUsageForComponent in GetTotalResourceUsageForComponents())
		{
			ResourceConsumptionMetrics item = totalResourceUsageForComponent.Item2;
			resourceConsumptionMetrics.AddFrom(item);
		}
		if (resourceConsumptionMetrics.WallClockTimeInNanosec > TotalResourceUsage.WallClockTimeInNanosec)
		{
			Log.WriteTag(23621659u, ComponentId.PerformanceTracing, Log.Level.Info, "Calculated WallClockTimeInNanosec {0} exceeds actual {1} ({2}%)", resourceConsumptionMetrics.WallClockTimeInNanosec, TotalResourceUsage.WallClockTimeInNanosec, (double)resourceConsumptionMetrics.WallClockTimeInNanosec / (double)TotalResourceUsage.WallClockTimeInNanosec * 100.0);
		}
		if (resourceConsumptionMetrics.CpuTimeInNanosec > TotalResourceUsage.CpuTimeInNanosec)
		{
			Log.WriteTag(23621660u, ComponentId.PerformanceTracing, Log.Level.Info, "Calculated CpuTimeInNanosec {0} exceeds actual {1} ({2}%)", resourceConsumptionMetrics.CpuTimeInNanosec, TotalResourceUsage.CpuTimeInNanosec, (double)resourceConsumptionMetrics.CpuTimeInNanosec / (double)TotalResourceUsage.CpuTimeInNanosec * 100.0);
		}
		if (resourceConsumptionMetrics.ManagedBytes > TotalResourceUsage.ManagedBytes)
		{
			Log.WriteTag(23621661u, ComponentId.PerformanceTracing, Log.Level.Info, "Calculated ManagedBytes {0} exceeds actual {1} ({2}%)", resourceConsumptionMetrics.ManagedBytes, TotalResourceUsage.ManagedBytes, (double)resourceConsumptionMetrics.ManagedBytes / (double)TotalResourceUsage.ManagedBytes * 100.0);
		}
		if (resourceConsumptionMetrics.ManagedLohBytes > TotalResourceUsage.ManagedLohBytes)
		{
			Log.WriteTag(23621662u, ComponentId.PerformanceTracing, Log.Level.Info, "Calculated ManagedLohBytes {0} exceeds actual {1} ({2}%)", resourceConsumptionMetrics.ManagedLohBytes, TotalResourceUsage.ManagedLohBytes, (double)resourceConsumptionMetrics.ManagedLohBytes / (double)TotalResourceUsage.ManagedLohBytes * 100.0);
		}
		if (resourceConsumptionMetrics.NativeBytes > TotalResourceUsage.NativeBytes)
		{
			Log.WriteTag(23621663u, ComponentId.PerformanceTracing, Log.Level.Info, "Calculated NativeBytes {0} exceeds actual {1} ({2}%)", resourceConsumptionMetrics.NativeBytes, TotalResourceUsage.NativeBytes, (double)resourceConsumptionMetrics.NativeBytes / (double)TotalResourceUsage.NativeBytes * 100.0);
		}
		if (resourceConsumptionMetrics.TempBytesInMemory > TotalResourceUsage.TempBytesInMemory)
		{
			Log.WriteTag(23621664u, ComponentId.PerformanceTracing, Log.Level.Info, "Calculated TempBytesInMemory {0} exceeds actual {1} ({2}%)", resourceConsumptionMetrics.TempBytesInMemory, TotalResourceUsage.TempBytesInMemory, (double)resourceConsumptionMetrics.TempBytesInMemory / (double)TotalResourceUsage.TempBytesInMemory * 100.0);
		}
		if (resourceConsumptionMetrics.TempBytesOnDisk > TotalResourceUsage.TempBytesOnDisk)
		{
			Log.WriteTag(23621665u, ComponentId.PerformanceTracing, Log.Level.Info, "Calculated TempBytesOnDisk {0} exceeds actual {1} ({2}%)", resourceConsumptionMetrics.TempBytesOnDisk, TotalResourceUsage.TempBytesOnDisk, (double)resourceConsumptionMetrics.TempBytesOnDisk / (double)TotalResourceUsage.TempBytesOnDisk * 100.0);
		}
		if (resourceConsumptionMetrics.TempFileCount > TotalResourceUsage.TempFileCount)
		{
			Log.WriteTag(23621666u, ComponentId.PerformanceTracing, Log.Level.Info, "Calculated TempFileCount {0} exceeds actual {1} ({2}%)", resourceConsumptionMetrics.TempFileCount, TotalResourceUsage.TempFileCount, (double)resourceConsumptionMetrics.TempFileCount / (double)TotalResourceUsage.TempFileCount * 100.0);
		}
		if (resourceConsumptionMetrics.SqlBlobReads > TotalResourceUsage.SqlBlobReads)
		{
			Log.WriteTag(23621667u, ComponentId.PerformanceTracing, Log.Level.Info, "Calculated SqlBlobReads {0} exceeds actual {1} ({2}%)", resourceConsumptionMetrics.SqlBlobReads, TotalResourceUsage.SqlBlobReads, (double)resourceConsumptionMetrics.SqlBlobReads / (double)TotalResourceUsage.SqlBlobReads * 100.0);
		}
		if (resourceConsumptionMetrics.SqlBlobWrites > TotalResourceUsage.SqlBlobWrites)
		{
			Log.WriteTag(23621696u, ComponentId.PerformanceTracing, Log.Level.Info, "Calculated SqlBlobWrites {0} exceeds actual {1} ({2}%)", resourceConsumptionMetrics.SqlBlobWrites, TotalResourceUsage.SqlBlobWrites, (double)resourceConsumptionMetrics.SqlBlobWrites / (double)TotalResourceUsage.SqlBlobWrites * 100.0);
		}
		if (resourceConsumptionMetrics.AbsBlobReads > TotalResourceUsage.AbsBlobReads)
		{
			Log.WriteTag(23621697u, ComponentId.PerformanceTracing, Log.Level.Info, "Calculated AbsBlobReads {0} exceeds actual {1} ({2}%)", resourceConsumptionMetrics.AbsBlobReads, TotalResourceUsage.AbsBlobReads, (double)resourceConsumptionMetrics.AbsBlobReads / (double)TotalResourceUsage.AbsBlobReads * 100.0);
		}
		if (resourceConsumptionMetrics.AbsBlobWrites > TotalResourceUsage.AbsBlobWrites)
		{
			Log.WriteTag(23621698u, ComponentId.PerformanceTracing, Log.Level.Info, "Calculated AbsBlobWrites {0} exceeds actual {1} ({2}%)", resourceConsumptionMetrics.AbsBlobWrites, TotalResourceUsage.AbsBlobWrites, (double)resourceConsumptionMetrics.AbsBlobWrites / (double)TotalResourceUsage.AbsBlobWrites * 100.0);
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (TotalResourceUsage != null)
		{
			stringBuilder.AppendFormat("[{0}: ", "TotalResources");
			stringBuilder.Append(TotalResourceUsage);
			stringBuilder.Append("]");
		}
		foreach (Tuple<ComponentId, ResourceConsumptionMetrics> totalResourceUsageForComponent in GetTotalResourceUsageForComponents())
		{
			ComponentId item = totalResourceUsageForComponent.Item1;
			ResourceConsumptionMetrics item2 = totalResourceUsageForComponent.Item2;
			stringBuilder.AppendFormat("[{0}: ", item);
			stringBuilder.AppendFormat("Wall-{0},Cpu-{1},Soh-{2}", item2.WallClockTimeInMsec(), item2.CpuTimeInMsec(), new ByteSize(item2.ManagedBytes));
			if (item2.ManagedLohBytes != 0)
			{
				stringBuilder.AppendFormat(",Loh-{0}", new ByteSize(item2.ManagedLohBytes));
			}
			stringBuilder.Append("]");
		}
		return stringBuilder.ToString();
	}

	public object Clone()
	{
		return CobaltSerializable.RoundtripObject(this);
	}

	public static PerformanceTrace Deserialize(SerializationReader reader)
	{
		PerformanceTraceElement performanceTraceElement = PerformanceTraceElement.Deserialize(reader);
		return PerformanceTraceTypeFactory.CreateInstance(performanceTraceElement.ThePerformanceTraceType, performanceTraceElement);
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		PerformanceTraceElement performanceTraceElement = new PerformanceTraceElement();
		performanceTraceElement.ThePerformanceTraceType = PerformanceTraceTypeFactory.GetTypeId(this);
		PerformanceTraceElement element = performanceTraceElement;
		writer.WriteStart(element, idOfRootElement);
		if (TotalResourceUsage != null)
		{
			TotalResourceUsage.Serialize(writer, 10);
		}
		OnSerializeDerived(writer);
		writer.WriteEnd(element);
	}

	protected PerformanceTrace(PerformanceTraceElement element)
	{
	}

	protected abstract void OnSerializeDerived(SerializationWriter writer);

	public abstract object ToDiagnosticDump();
}
