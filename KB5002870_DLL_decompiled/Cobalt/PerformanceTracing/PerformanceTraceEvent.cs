using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.PerformanceTracing;

public class PerformanceTraceEvent : ICobaltSerializable, IDiagnosticDumpable
{
	private class EventAndNestedEvents
	{
		private readonly List<PerformanceTraceEvent> _nestedEvents = new List<PerformanceTraceEvent>();

		public PerformanceTraceEvent Event { get; private set; }

		public IEnumerable<PerformanceTraceEvent> NestedEvents => _nestedEvents;

		public EventAndNestedEvents(PerformanceTraceEvent theEvent)
		{
			Event = theEvent;
		}

		public void AddPossibleNestedEvent(PerformanceTraceEvent nestedEvent)
		{
			if (Event.InclusiveWallClockTimeRange.Intersects(nestedEvent.InclusiveWallClockTimeRange))
			{
				_nestedEvents.Add(nestedEvent);
			}
		}
	}

	public class PerformanceTraceEventRootElement : SerializationElementAuto
	{
		public ComponentId ComponentId { get; set; }

		public string ComponentMethodName { get; set; }

		public ulong SequenceNumber { get; set; }

		public ResourceConsumptionMetrics StartTraceRelativeResources { get; set; }

		public ResourceConsumptionMetrics InclusiveResources { get; set; }

		public ResourceConsumptionMetrics ExclusiveResources { get; set; }

		public static PerformanceTraceEventRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			PerformanceTraceEventRootElement performanceTraceEventRootElement = new PerformanceTraceEventRootElement();
			performanceTraceEventRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return performanceTraceEventRootElement;
		}

		public static PerformanceTraceEventRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			PerformanceTraceEventRootElement performanceTraceEventRootElement = new PerformanceTraceEventRootElement();
			performanceTraceEventRootElement.ReadFromReader(binarySerializationReader);
			return performanceTraceEventRootElement;
		}

		public static PerformanceTraceEventRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			PerformanceTraceEventRootElement performanceTraceEventRootElement = new PerformanceTraceEventRootElement();
			performanceTraceEventRootElement.ReadFromReader(binarySerializationReader);
			return performanceTraceEventRootElement;
		}

		public static PerformanceTraceEventRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			PerformanceTraceEventRootElement performanceTraceEventRootElement = new PerformanceTraceEventRootElement();
			performanceTraceEventRootElement.ReadFromReader(binarySerializationReader);
			return performanceTraceEventRootElement;
		}

		public static PerformanceTraceEventRootElement Deserialize(SerializationReader reader)
		{
			PerformanceTraceEventRootElement performanceTraceEventRootElement = new PerformanceTraceEventRootElement();
			performanceTraceEventRootElement.ReadFromReader(reader);
			return performanceTraceEventRootElement;
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
		{
			if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			ComponentId = (ComponentId)UInt32BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				ComponentMethodName = StringBinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition < positionEndOfItems)
				{
					SequenceNumber = UInt64BinarySerializer.ReadFromBinary(reader);
				}
			}
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
			UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)ComponentId);
			StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ComponentMethodName);
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, SequenceNumber);
			if (StartTraceRelativeResources != null)
			{
				StartTraceRelativeResources.Serialize(writer, 1);
			}
			if (InclusiveResources != null)
			{
				InclusiveResources.Serialize(writer, 2);
			}
			if (ExclusiveResources != null)
			{
				ExclusiveResources.Serialize(writer, 3);
			}
		}

		private ulong SizeItemGroup(int itemGroupId)
		{
			checked
			{
				if (itemGroupId == 0)
				{
					ulong num = 0uL;
					num += UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)ComponentId));
					num += StringBinarySerializer.GetBinarySerializedSize(ComponentMethodName);
					return num + UInt64BinarySerializer.GetBinarySerializedSize(SequenceNumber);
				}
				throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
			}
		}

		protected override void ReadManagedChildElements(SerializationReader reader)
		{
			SerializationReader serializationReader;
			while ((serializationReader = reader.ReadNextChild()) != null)
			{
				switch (serializationReader.ElementId)
				{
				case 1:
					StartTraceRelativeResources = ResourceConsumptionMetrics.Deserialize(serializationReader);
					break;
				case 2:
					InclusiveResources = ResourceConsumptionMetrics.Deserialize(serializationReader);
					break;
				case 3:
					ExclusiveResources = ResourceConsumptionMetrics.Deserialize(serializationReader);
					break;
				}
			}
		}

		public override Type GetElementType(int childElementId, bool throwIfNotFound)
		{
			switch (childElementId)
			{
			case 1:
				return typeof(DelayLoadedSerializationElement);
			case 2:
				return typeof(DelayLoadedSerializationElement);
			case 3:
				return typeof(DelayLoadedSerializationElement);
			default:
				if (throwIfNotFound)
				{
					throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
				}
				return null;
			}
		}

		public override int GetElementId(Type childElementType, bool throwIfNotFound)
		{
			if (throwIfNotFound)
			{
				throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
			}
			return -1;
		}
	}

	public ComponentId ComponentId { get; private set; }

	public string ComponentMethodName { get; private set; }

	public ulong SequenceNumber { get; private set; }

	public ResourceConsumptionMetrics StartTraceRelativeResources { get; private set; }

	public ResourceConsumptionMetrics FinishTraceRelativeResources
	{
		get
		{
			ResourceConsumptionMetrics resourceConsumptionMetrics = StartTraceRelativeResources.CloneMetrics();
			resourceConsumptionMetrics.AddFrom(InclusiveResources);
			return resourceConsumptionMetrics;
		}
	}

	public ResourceConsumptionMetrics InclusiveResources { get; private set; }

	public ResourceConsumptionMetrics ExclusiveResources { get; private set; }

	public Range InclusiveWallClockTimeRange => Range.CreateFromFirstAndSize(StartTraceRelativeResources.WallClockTimeInNanosec, InclusiveResources.WallClockTimeInNanosec);

	public FormattedString DiagnosticDumpName => "PerformanceTraceEvent";

	public PerformanceTraceEvent(ComponentId componentId, string componentMethodName, ulong sequenceNumber, ResourceConsumptionMetrics startTraceRelativeResources, ResourceConsumptionMetrics inclusiveResources, ResourceConsumptionMetrics exclusiveResources)
	{
		ComponentId = componentId;
		ComponentMethodName = componentMethodName;
		SequenceNumber = sequenceNumber;
		StartTraceRelativeResources = startTraceRelativeResources;
		InclusiveResources = inclusiveResources;
		ExclusiveResources = exclusiveResources;
	}

	public static PerformanceTraceEvent CreateFromStartFinishResources(ComponentId componentId, string componentMethodName, ulong sequenceNumber, ResourceConsumptionMetrics startTraceRelativeResources, ResourceConsumptionMetrics finishTraceRelativeResources)
	{
		ResourceConsumptionMetrics resourceConsumptionMetrics = finishTraceRelativeResources.CloneMetrics();
		resourceConsumptionMetrics.SubtractWithOverflowProtection(startTraceRelativeResources);
		return new PerformanceTraceEvent(componentId, componentMethodName, sequenceNumber, startTraceRelativeResources, resourceConsumptionMetrics, new ResourceConsumptionMetrics());
	}

	public Range GetInclusiveRange(ResourceConsumptionType resourceConsumptionType)
	{
		return Range.CreateFromFirstAndSize(StartTraceRelativeResources.GetResourceConsumption(resourceConsumptionType), InclusiveResources.GetResourceConsumption(resourceConsumptionType));
	}

	public override string ToString()
	{
		return $"{ComponentId}:{ComponentMethodName}, msec: {StartTraceRelativeResources.WallClockTimeInMsec()}-{FinishTraceRelativeResources.WallClockTimeInMsec()}";
	}

	public IList<PerformanceTraceEvent> BreakIntoExclusiveEvents(IEnumerable<PerformanceTraceEvent> nestedEvents)
	{
		ulong num = 0uL;
		List<PerformanceTraceEvent> list = new List<PerformanceTraceEvent>(nestedEvents);
		list.Sort((PerformanceTraceEvent x, PerformanceTraceEvent y) => x.StartTraceRelativeResources.WallClockTimeInNanosec.CompareTo(y.StartTraceRelativeResources.WallClockTimeInNanosec));
		List<PerformanceTraceEvent> list2 = new List<PerformanceTraceEvent>();
		ResourceConsumptionMetrics resourceConsumptionMetrics = StartTraceRelativeResources;
		checked
		{
			foreach (PerformanceTraceEvent item in list)
			{
				if (item.StartTraceRelativeResources.WallClockTimeInNanosec >= resourceConsumptionMetrics.WallClockTimeInNanosec)
				{
					list2.Add(CreateFromStartFinishResources(ComponentId, ComponentMethodName, num++, resourceConsumptionMetrics, item.StartTraceRelativeResources));
					resourceConsumptionMetrics = item.FinishTraceRelativeResources;
				}
			}
			if (resourceConsumptionMetrics.WallClockTimeInNanosec < FinishTraceRelativeResources.WallClockTimeInNanosec)
			{
				list2.Add(CreateFromStartFinishResources(ComponentId, ComponentMethodName, num++, resourceConsumptionMetrics, FinishTraceRelativeResources));
			}
			return list2;
		}
	}

	public static void WalkEventDepths(IEnumerable<PerformanceTraceEvent> events, Action<PerformanceTraceEvent, int> func, bool ignoreBadlyNested = false, ResourceConsumptionType resourceConsumptionType = ResourceConsumptionType.WallClockNanosec)
	{
		List<PerformanceTraceEvent> list = events.ToList();
		list.Sort((PerformanceTraceEvent x, PerformanceTraceEvent y) => x.StartTraceRelativeResources.WallClockTimeInNanosec.CompareTo(y.StartTraceRelativeResources.WallClockTimeInNanosec));
		Stack<Range> stack = new Stack<Range>();
		foreach (PerformanceTraceEvent item in list)
		{
			Range inclusiveRange = item.GetInclusiveRange(resourceConsumptionType);
			Range range = ((stack.Count > 0) ? stack.Peek() : Range.Nil);
			if (!range.Intersects(inclusiveRange) || range.Contains(inclusiveRange) || !ignoreBadlyNested)
			{
				while (stack.Count > 0 && !stack.Peek().Contains(inclusiveRange))
				{
					stack.Pop();
				}
				stack.Push(inclusiveRange);
				func(item, checked(stack.Count - 1));
			}
		}
	}

	public static void CalculateExclusiveEvents(IEnumerable<PerformanceTraceEvent> events, out IList<PerformanceTraceEvent> exclusiveEvents, out IDictionary<PerformanceTraceEvent, int> depths)
	{
		List<PerformanceTraceEvent> list = new List<PerformanceTraceEvent>();
		depths = new Dictionary<PerformanceTraceEvent, int>();
		Dictionary<int, List<EventAndNestedEvents>> eventsByDepth = new Dictionary<int, List<EventAndNestedEvents>>();
		WalkEventDepths(events, delegate(PerformanceTraceEvent ev, int depth)
		{
			eventsByDepth.GetAddIfNot(depth).Add(new EventAndNestedEvents(ev));
		});
		KeyValuePair<int, List<EventAndNestedEvents>>[] array = eventsByDepth.OrderBy((KeyValuePair<int, List<EventAndNestedEvents>> kv) => kv.Key).ToArray();
		checked
		{
			for (int num = 0; num < array.Length; num++)
			{
				List<EventAndNestedEvents> value = array[num].Value;
				for (int num2 = num + 1; num2 < array.Length; num2++)
				{
					foreach (EventAndNestedEvents item in array[num2].Value)
					{
						foreach (EventAndNestedEvents item2 in value)
						{
							item2.AddPossibleNestedEvent(item.Event);
						}
					}
				}
				foreach (EventAndNestedEvents item3 in value)
				{
					IList<PerformanceTraceEvent> list2 = item3.Event.BreakIntoExclusiveEvents(item3.NestedEvents);
					foreach (PerformanceTraceEvent item4 in list2)
					{
						depths[item4] = num;
					}
					list.AddRange(list2);
				}
			}
			list.Sort((PerformanceTraceEvent x, PerformanceTraceEvent y) => x.StartTraceRelativeResources.WallClockTimeInNanosec.CompareTo(y.StartTraceRelativeResources.WallClockTimeInNanosec));
			exclusiveEvents = list;
		}
	}

	public static PerformanceTraceEvent Deserialize(SerializationReader reader)
	{
		PerformanceTraceEventRootElement element = PerformanceTraceEventRootElement.Deserialize(reader);
		return new PerformanceTraceEvent(element);
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new PerformanceTraceEventRootElement
		{
			ComponentId = ComponentId,
			ComponentMethodName = ComponentMethodName,
			SequenceNumber = SequenceNumber,
			StartTraceRelativeResources = StartTraceRelativeResources,
			InclusiveResources = InclusiveResources,
			ExclusiveResources = ExclusiveResources
		}, idOfRootElement);
	}

	protected PerformanceTraceEvent(PerformanceTraceEventRootElement element)
	{
		ComponentId = element.ComponentId;
		ComponentMethodName = element.ComponentMethodName;
		SequenceNumber = element.SequenceNumber;
		StartTraceRelativeResources = element.StartTraceRelativeResources;
		InclusiveResources = element.InclusiveResources;
		ExclusiveResources = element.ExclusiveResources;
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("ComponentId", ComponentId);
		diagnosticDumpTable.AddRow("ComponentMethodName", ComponentMethodName);
		diagnosticDumpTable.AddRow("SequenceNumber", SequenceNumber);
		diagnosticDumpTable.AddRow("StartTraceRelativeResources", StartTraceRelativeResources);
		diagnosticDumpTable.AddRow("InclusiveResources", InclusiveResources);
		diagnosticDumpTable.AddRow("ExclusiveResources", ExclusiveResources);
		return diagnosticDumpTable;
	}
}
