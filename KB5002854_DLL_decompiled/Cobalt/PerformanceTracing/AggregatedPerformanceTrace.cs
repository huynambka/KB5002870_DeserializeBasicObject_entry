using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base.Collections;
using Cobalt.Serialization;

namespace Cobalt.PerformanceTracing;

public class AggregatedPerformanceTrace : PerformanceTrace
{
	public class Builder : BuilderBase
	{
		private readonly Builder<ComponentId, ResourceConsumptionMetrics> _resourceConsumption;

		public override PerformanceTraceType TraceType => PerformanceTraceType.Aggregated;

		public Builder()
		{
			_resourceConsumption = ImmutableDictionary.CreateBuilder<ComponentId, ResourceConsumptionMetrics>();
		}

		public override void LogEvent(PerformanceTraceEvent traceEvent)
		{
			_resourceConsumption.GetAddIfNot<ComponentId, ResourceConsumptionMetrics>(traceEvent.ComponentId).AddFrom(traceEvent.ExclusiveResources);
		}

		public override PerformanceTrace ToPerformanceTrace(ResourceConsumptionMetrics totalResourceUsage, IEnumerable<PerformanceTraceEvent> outstandingEvents = null)
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			ImmutableDictionary<ComponentId, ResourceConsumptionMetrics> val = null;
			outstandingEvents = outstandingEvents ?? Enumerable.Empty<PerformanceTraceEvent>();
			if (outstandingEvents.Any())
			{
				Builder<ComponentId, ResourceConsumptionMetrics> val2 = ImmutableDictionary.CreateBuilder<ComponentId, ResourceConsumptionMetrics>();
				Enumerator<ComponentId, ResourceConsumptionMetrics> enumerator = _resourceConsumption.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<ComponentId, ResourceConsumptionMetrics> current = enumerator.Current;
						val2.Add(current.Key, current.Value);
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
				}
				foreach (PerformanceTraceEvent outstandingEvent in outstandingEvents)
				{
					val2.GetAddIfNot<ComponentId, ResourceConsumptionMetrics>(outstandingEvent.ComponentId).AddFrom(outstandingEvent.ExclusiveResources);
				}
				val = val2.ToImmutable();
			}
			else
			{
				val = _resourceConsumption.ToImmutable();
			}
			return new AggregatedPerformanceTrace(val, totalResourceUsage);
		}
	}

	private readonly ImmutableDictionary<ComponentId, ResourceConsumptionMetrics> _aggregatedResourceConsumption;

	public override FormattedString DiagnosticDumpName => "Aggregated Trace";

	public IEnumerable<Tuple<ComponentId, ResourceConsumptionMetrics>> Results => ((IEnumerable<KeyValuePair<ComponentId, ResourceConsumptionMetrics>>)_aggregatedResourceConsumption).Select((KeyValuePair<ComponentId, ResourceConsumptionMetrics> kv) => new Tuple<ComponentId, ResourceConsumptionMetrics>(kv.Key, kv.Value));

	private AggregatedPerformanceTrace(ImmutableDictionary<ComponentId, ResourceConsumptionMetrics> aggregatedConsumption, ResourceConsumptionMetrics totalResourceUsage)
		: base(totalResourceUsage)
	{
		_aggregatedResourceConsumption = aggregatedConsumption;
		CheckTotalResourceUsage();
	}

	public override ResourceConsumptionMetrics GetTotalResourceUsageForComponent(ComponentId componentId)
	{
		ResourceConsumptionMetrics result = default(ResourceConsumptionMetrics);
		if (!_aggregatedResourceConsumption.TryGetValue(componentId, ref result))
		{
			return null;
		}
		return result;
	}

	public override IEnumerable<Tuple<ComponentId, ResourceConsumptionMetrics>> GetTotalResourceUsageForComponents()
	{
		return ((IEnumerable<KeyValuePair<ComponentId, ResourceConsumptionMetrics>>)_aggregatedResourceConsumption).Select((KeyValuePair<ComponentId, ResourceConsumptionMetrics> kv) => new Tuple<ComponentId, ResourceConsumptionMetrics>(kv.Key, kv.Value)).ToArray();
	}

	public override object ToDiagnosticDump()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Totals", base.TotalResourceUsage);
		Enumerator<ComponentId, ResourceConsumptionMetrics> enumerator = _aggregatedResourceConsumption.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<ComponentId, ResourceConsumptionMetrics> current = enumerator.Current;
				diagnosticDumpTable.AddRow(current.Key.ToString(), current.Value);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
		ResourceConsumptionMetrics resourceConsumptionMetrics = new ResourceConsumptionMetrics();
		foreach (Tuple<ComponentId, ResourceConsumptionMetrics> totalResourceUsageForComponent in GetTotalResourceUsageForComponents())
		{
			ResourceConsumptionMetrics item = totalResourceUsageForComponent.Item2;
			resourceConsumptionMetrics.AddFrom(item);
		}
		DiagnosticDumpTable diagnosticDumpTable2 = new DiagnosticDumpTable();
		diagnosticDumpTable2.AddRow("WallClockTime", new TimeSpan(checked((long)resourceConsumptionMetrics.WallClockTimeInNanosec - (long)base.TotalResourceUsage.WallClockTimeInNanosec) / 100));
		diagnosticDumpTable2.AddRow("CpuTime", new TimeSpan(checked((long)resourceConsumptionMetrics.CpuTimeInNanosec - (long)base.TotalResourceUsage.CpuTimeInNanosec) / 100));
		checked
		{
			diagnosticDumpTable2.AddRow("ManagedBytes", new ByteSize((long)resourceConsumptionMetrics.ManagedBytes - (long)base.TotalResourceUsage.ManagedBytes));
			diagnosticDumpTable2.AddRow("ManagedLohBytes", new ByteSize((long)resourceConsumptionMetrics.ManagedLohBytes - (long)base.TotalResourceUsage.ManagedLohBytes));
			diagnosticDumpTable2.AddRow("NativeBytes", new ByteSize((long)resourceConsumptionMetrics.NativeBytes - (long)base.TotalResourceUsage.NativeBytes));
			diagnosticDumpTable2.AddRow("TempBytesInMemory", new ByteSize((long)resourceConsumptionMetrics.TempBytesInMemory - (long)base.TotalResourceUsage.TempBytesInMemory));
			diagnosticDumpTable2.AddRow("TempBytesOnDisk", new ByteSize((long)resourceConsumptionMetrics.TempBytesOnDisk - (long)base.TotalResourceUsage.TempBytesOnDisk));
			diagnosticDumpTable2.AddRow("TempFileCount", new ByteSize((long)resourceConsumptionMetrics.TempFileCount - (long)base.TotalResourceUsage.TempFileCount));
			diagnosticDumpTable2.AddRow("SqlBlobReads", new ByteSize((long)resourceConsumptionMetrics.SqlBlobReads - (long)base.TotalResourceUsage.SqlBlobReads));
			diagnosticDumpTable2.AddRow("SqlBlobWrites", new ByteSize((long)resourceConsumptionMetrics.SqlBlobWrites - (long)base.TotalResourceUsage.SqlBlobWrites));
			diagnosticDumpTable2.AddRow("AbsBlobReads", new ByteSize((long)resourceConsumptionMetrics.AbsBlobReads - (long)base.TotalResourceUsage.AbsBlobReads));
			diagnosticDumpTable2.AddRow("AbsBlobWrites", new ByteSize((long)resourceConsumptionMetrics.AbsBlobWrites - (long)base.TotalResourceUsage.AbsBlobWrites));
			diagnosticDumpTable.AddRow("Calculated vs measured deltas", diagnosticDumpTable2);
			if (resourceConsumptionMetrics.WallClockTimeInNanosec > base.TotalResourceUsage.WallClockTimeInNanosec || resourceConsumptionMetrics.CpuTimeInNanosec > base.TotalResourceUsage.CpuTimeInNanosec || resourceConsumptionMetrics.ManagedBytes > base.TotalResourceUsage.ManagedBytes || resourceConsumptionMetrics.ManagedLohBytes > base.TotalResourceUsage.ManagedLohBytes || resourceConsumptionMetrics.NativeBytes > base.TotalResourceUsage.NativeBytes || resourceConsumptionMetrics.TempBytesInMemory > base.TotalResourceUsage.TempBytesInMemory || resourceConsumptionMetrics.TempBytesOnDisk > base.TotalResourceUsage.TempBytesOnDisk || resourceConsumptionMetrics.TempFileCount > base.TotalResourceUsage.TempFileCount || resourceConsumptionMetrics.SqlBlobReads > base.TotalResourceUsage.SqlBlobReads || resourceConsumptionMetrics.SqlBlobWrites > base.TotalResourceUsage.SqlBlobWrites || resourceConsumptionMetrics.AbsBlobReads > base.TotalResourceUsage.AbsBlobReads || resourceConsumptionMetrics.AbsBlobWrites > base.TotalResourceUsage.AbsBlobWrites)
			{
				diagnosticDumpTable.AddRow("WARNING", "One or more exclusive metric sums exceeds the corresponding value in TotalResourceUsage");
			}
			return diagnosticDumpTable;
		}
	}

	public AggregatedPerformanceTrace(PerformanceTraceElement element)
		: base(element)
	{
		foreach (SerializationElementManual.ChildHelper item in element.ReadAllChildren())
		{
			if (item.ElementId == 10)
			{
				base.TotalResourceUsage = ResourceConsumptionMetrics.Deserialize(item.GetReader());
			}
			if (item.Is<AggregatedPerformanceTraceElement>())
			{
				AggregatedPerformanceTraceElement aggregatedPerformanceTraceElement = AggregatedPerformanceTraceElement.Deserialize(item.GetReader());
				if (aggregatedPerformanceTraceElement.ComponentIds.Count != aggregatedPerformanceTraceElement.Metrics.Count)
				{
					throw new ErrorExceptionTag(23621699u, ErrorValue.InvalidSerialization, "ComponentId count and metrics count are not equal");
				}
				_aggregatedResourceConsumption = ImmutableDictionary.ToImmutableDictionary<KeyValuePair<ComponentId, ResourceConsumptionMetrics>, ComponentId, ResourceConsumptionMetrics>(aggregatedPerformanceTraceElement.ComponentIds.Zip(aggregatedPerformanceTraceElement.Metrics, (ComponentId x, ResourceConsumptionMetrics y) => new KeyValuePair<ComponentId, ResourceConsumptionMetrics>(x, y)), (Func<KeyValuePair<ComponentId, ResourceConsumptionMetrics>, ComponentId>)((KeyValuePair<ComponentId, ResourceConsumptionMetrics> kv) => kv.Key), (Func<KeyValuePair<ComponentId, ResourceConsumptionMetrics>, ResourceConsumptionMetrics>)((KeyValuePair<ComponentId, ResourceConsumptionMetrics> kv) => kv.Value));
			}
		}
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		writer.Write(new AggregatedPerformanceTraceElement
		{
			ComponentIds = _aggregatedResourceConsumption.Keys.ToList(),
			Metrics = _aggregatedResourceConsumption.Values.ToList()
		});
	}
}
