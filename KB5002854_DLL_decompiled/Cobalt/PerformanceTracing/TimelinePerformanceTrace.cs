using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Text;
using Cobalt.AllMetrics;
using Cobalt.Base.Collections;
using Cobalt.Serialization;

namespace Cobalt.PerformanceTracing;

public class TimelinePerformanceTrace : PerformanceTrace
{
	public class Builder : BuilderBase
	{
		private readonly ulong _eventThresholdMsec;

		private readonly Builder<PerformanceTraceEvent> _events = ImmutableList.CreateBuilder<PerformanceTraceEvent>();

		public override PerformanceTraceType TraceType => PerformanceTraceType.Timeline;

		public Builder(ulong eventThresholdMsec)
		{
			_eventThresholdMsec = eventThresholdMsec;
		}

		public override void LogEvent(PerformanceTraceEvent traceEvent)
		{
			if (traceEvent.ComponentId != ComponentId.SharePointMonitoredScopes && traceEvent.InclusiveResources.WallClockTimeInMsec() >= _eventThresholdMsec)
			{
				_events.Add(traceEvent);
			}
		}

		public override PerformanceTrace ToPerformanceTrace(ResourceConsumptionMetrics totalResourceUsage, IEnumerable<PerformanceTraceEvent> outstandingEvents = null)
		{
			outstandingEvents = outstandingEvents ?? Enumerable.Empty<PerformanceTraceEvent>();
			return new TimelinePerformanceTrace(_events.ToImmutable().AddRange(outstandingEvents), totalResourceUsage);
		}
	}

	public enum OpfType
	{
		WallClockNanosec,
		WallClockMsec,
		ManagedBytes,
		ManagedLohBytes,
		NativeBytes
	}

	public static readonly string[] OpfHeaderColumns = new string[10] { "Calls", "Level", "Function", "Module", "Time", "Type", "Warnings", "TimeMin", "TimeMax", "TimeSwitched" };

	private readonly ImmutableList<PerformanceTraceEvent> _events;

	public override FormattedString DiagnosticDumpName => "Timeline Trace";

	public IList<PerformanceTraceEvent> Events => (IList<PerformanceTraceEvent>)_events;

	private TimelinePerformanceTrace(ImmutableList<PerformanceTraceEvent> events, ResourceConsumptionMetrics totalResourceUsage)
		: base(totalResourceUsage)
	{
		_events = events;
		CheckTotalResourceUsage();
	}

	public override ResourceConsumptionMetrics GetTotalResourceUsageForComponent(ComponentId componentId)
	{
		ResourceConsumptionMetrics resourceConsumptionMetrics = new ResourceConsumptionMetrics();
		foreach (PerformanceTraceEvent item in ((IEnumerable<PerformanceTraceEvent>)_events).Where((PerformanceTraceEvent e) => e.ComponentId == componentId))
		{
			resourceConsumptionMetrics.AddFrom(item.ExclusiveResources);
		}
		return resourceConsumptionMetrics;
	}

	public override IEnumerable<Tuple<ComponentId, ResourceConsumptionMetrics>> GetTotalResourceUsageForComponents()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<ComponentId, ResourceConsumptionMetrics> dictionary = new Dictionary<ComponentId, ResourceConsumptionMetrics>();
		Enumerator<PerformanceTraceEvent> enumerator = _events.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				PerformanceTraceEvent current = enumerator.Current;
				((IDictionary<ComponentId, ResourceConsumptionMetrics>)dictionary).GetAddIfNot(current.ComponentId, (Func<ResourceConsumptionMetrics>)(() => new ResourceConsumptionMetrics())).AddFrom(current.ExclusiveResources);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
		return dictionary.Select((KeyValuePair<ComponentId, ResourceConsumptionMetrics> kv) => new Tuple<ComponentId, ResourceConsumptionMetrics>(kv.Key, kv.Value)).ToArray();
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Totals", base.TotalResourceUsage);
		diagnosticDumpTable.AddRow("Events", _events);
		return diagnosticDumpTable;
	}

	public TimelinePerformanceTrace(PerformanceTraceElement element)
		: base(element)
	{
		foreach (SerializationElementManual.ChildHelper item in element.ReadAllChildren())
		{
			if (item.ElementId == 10)
			{
				base.TotalResourceUsage = ResourceConsumptionMetrics.Deserialize(item.GetReader());
			}
			if (item.Is<TimelinePerformanceTraceElement>())
			{
				TimelinePerformanceTraceElement timelinePerformanceTraceElement = TimelinePerformanceTraceElement.Deserialize(item.GetReader());
				_events = timelinePerformanceTraceElement.Events;
			}
		}
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		writer.Write(new TimelinePerformanceTraceElement
		{
			Events = _events
		});
	}

	public void WriteOpf(OpfType opfType, string filepath)
	{
		using FileStream output = File.Create(filepath);
		WriteOpf(opfType, output);
	}

	public void WriteOpf(OpfType opfType, Stream output)
	{
		ResourceConsumptionType resourceConsumptionType = opfType switch
		{
			OpfType.WallClockNanosec => ResourceConsumptionType.WallClockNanosec, 
			OpfType.WallClockMsec => ResourceConsumptionType.WallClockMsec, 
			OpfType.ManagedBytes => ResourceConsumptionType.ManagedBytes, 
			OpfType.ManagedLohBytes => ResourceConsumptionType.ManagedLohBytes, 
			OpfType.NativeBytes => ResourceConsumptionType.NativeBytes, 
			_ => throw new MissingCodeException(), 
		};
		StringBuilder stringBuilder = new StringBuilder();
		Dictionary<ComponentId, int> dictionary = new Dictionary<ComponentId, int>();
		int num = 0;
		foreach (ComponentId item in Events.Select((PerformanceTraceEvent x) => x.ComponentId))
		{
			if (!dictionary.ContainsKey(item))
			{
				dictionary.Add(item, num);
				stringBuilder.AppendFormat("#{0} {1}", num, item);
				stringBuilder.AppendLine();
				num = checked(num + 1);
			}
		}
		Dictionary<PerformanceTraceEvent, int> depths = new Dictionary<PerformanceTraceEvent, int>();
		List<PerformanceTraceEvent> sortedEvents = new List<PerformanceTraceEvent>();
		PerformanceTraceEvent.WalkEventDepths(Events, delegate(PerformanceTraceEvent ev, int depth)
		{
			depths.Add(ev, depth);
			sortedEvents.Add(ev);
		}, ignoreBadlyNested: true, resourceConsumptionType);
		using StreamWriter streamWriter = new StreamWriter(output, Encoding.UTF8);
		streamWriter.WriteLine(string.Join("\t", OpfHeaderColumns));
		foreach (PerformanceTraceEvent item2 in sortedEvents)
		{
			object[] values = new object[6]
			{
				1,
				depths[item2],
				item2.ComponentMethodName,
				dictionary[item2.ComponentId],
				item2.InclusiveResources.GetResourceConsumption(resourceConsumptionType),
				"T"
			};
			streamWriter.WriteLine(string.Join("\t", values));
		}
		streamWriter.WriteLine();
		streamWriter.WriteLine("MODULES:");
		streamWriter.Write(stringBuilder);
		streamWriter.WriteLine();
		streamWriter.WriteLine("INSTRUMENTATION:");
		streamWriter.WriteLine();
		streamWriter.WriteLine("STATISTICS:");
		streamWriter.WriteLine("Total Threads = {0}", 0);
		streamWriter.WriteLine("Total Function Nodes = {0}", sortedEvents.Count);
		streamWriter.WriteLine("Memory Buffer Used = 0K");
		streamWriter.WriteLine("Memory Buffer Reserved = 0K");
		streamWriter.WriteLine();
	}
}
