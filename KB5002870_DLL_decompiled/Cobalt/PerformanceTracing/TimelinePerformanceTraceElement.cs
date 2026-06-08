using System;
using System.Collections.Immutable;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.PerformanceTracing;

public class TimelinePerformanceTraceElement : SerializationElementAuto
{
	public ImmutableList<PerformanceTraceEvent> Events { get; set; }

	public static TimelinePerformanceTraceElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		TimelinePerformanceTraceElement timelinePerformanceTraceElement = new TimelinePerformanceTraceElement();
		timelinePerformanceTraceElement.ReadFromReader(new BinarySerializationReader(reader));
		return timelinePerformanceTraceElement;
	}

	public static TimelinePerformanceTraceElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		TimelinePerformanceTraceElement timelinePerformanceTraceElement = new TimelinePerformanceTraceElement();
		timelinePerformanceTraceElement.ReadFromReader(binarySerializationReader);
		return timelinePerformanceTraceElement;
	}

	public static TimelinePerformanceTraceElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		TimelinePerformanceTraceElement timelinePerformanceTraceElement = new TimelinePerformanceTraceElement();
		timelinePerformanceTraceElement.ReadFromReader(binarySerializationReader);
		return timelinePerformanceTraceElement;
	}

	public static TimelinePerformanceTraceElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		TimelinePerformanceTraceElement timelinePerformanceTraceElement = new TimelinePerformanceTraceElement();
		timelinePerformanceTraceElement.ReadFromReader(binarySerializationReader);
		return timelinePerformanceTraceElement;
	}

	public static TimelinePerformanceTraceElement Deserialize(SerializationReader reader)
	{
		TimelinePerformanceTraceElement timelinePerformanceTraceElement = new TimelinePerformanceTraceElement();
		timelinePerformanceTraceElement.ReadFromReader(reader);
		return timelinePerformanceTraceElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (Events == null)
		{
			return;
		}
		Enumerator<PerformanceTraceEvent> enumerator = Events.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				PerformanceTraceEvent current = enumerator.Current;
				current.Serialize(writer, 1);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
	}

	protected override void ReadManagedChildElements(SerializationReader reader)
	{
		Builder<PerformanceTraceEvent> val = null;
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 1)
			{
				if (val == null)
				{
					val = ImmutableList.CreateBuilder<PerformanceTraceEvent>();
				}
				PerformanceTraceEvent performanceTraceEvent = PerformanceTraceEvent.Deserialize(serializationReader);
				if (performanceTraceEvent != null)
				{
					val.Add(performanceTraceEvent);
				}
			}
		}
		if (val != null)
		{
			Events = val.ToImmutable();
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		if (childElementId == 1)
		{
			return typeof(DelayLoadedSerializationElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(DelayLoadedSerializationElement))
		{
			return 1;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
