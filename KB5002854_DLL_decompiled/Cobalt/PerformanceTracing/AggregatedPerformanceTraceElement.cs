using System;
using System.Collections.Generic;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;

namespace Cobalt.PerformanceTracing;

public class AggregatedPerformanceTraceElement : SerializationElementAuto
{
	public List<ComponentId> ComponentIds { get; set; }

	public List<ResourceConsumptionMetrics> Metrics { get; set; }

	public static AggregatedPerformanceTraceElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		AggregatedPerformanceTraceElement aggregatedPerformanceTraceElement = new AggregatedPerformanceTraceElement();
		aggregatedPerformanceTraceElement.ReadFromReader(new BinarySerializationReader(reader));
		return aggregatedPerformanceTraceElement;
	}

	public static AggregatedPerformanceTraceElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		AggregatedPerformanceTraceElement aggregatedPerformanceTraceElement = new AggregatedPerformanceTraceElement();
		aggregatedPerformanceTraceElement.ReadFromReader(binarySerializationReader);
		return aggregatedPerformanceTraceElement;
	}

	public static AggregatedPerformanceTraceElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		AggregatedPerformanceTraceElement aggregatedPerformanceTraceElement = new AggregatedPerformanceTraceElement();
		aggregatedPerformanceTraceElement.ReadFromReader(binarySerializationReader);
		return aggregatedPerformanceTraceElement;
	}

	public static AggregatedPerformanceTraceElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		AggregatedPerformanceTraceElement aggregatedPerformanceTraceElement = new AggregatedPerformanceTraceElement();
		aggregatedPerformanceTraceElement.ReadFromReader(binarySerializationReader);
		return aggregatedPerformanceTraceElement;
	}

	public static AggregatedPerformanceTraceElement Deserialize(SerializationReader reader)
	{
		AggregatedPerformanceTraceElement aggregatedPerformanceTraceElement = new AggregatedPerformanceTraceElement();
		aggregatedPerformanceTraceElement.ReadFromReader(reader);
		return aggregatedPerformanceTraceElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			int num = Primitives.ReadInt32Count(reader);
			ComponentIds = new List<ComponentId>(num);
			for (int i = 0; i < num; i = checked(i + 1))
			{
				ComponentId item = (ComponentId)UInt32BinarySerializer.ReadFromBinary(reader);
				ComponentIds.Add(item);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		if (ComponentIds != null)
		{
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, checked((ulong)ComponentIds.Count));
			foreach (ComponentId componentId in ComponentIds)
			{
				UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)componentId);
			}
		}
		else
		{
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
		}
		if (Metrics == null)
		{
			return;
		}
		foreach (ResourceConsumptionMetrics metric in Metrics)
		{
			metric.Serialize(writer, 1);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				if (ComponentIds != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)ComponentIds.Count);
					foreach (ComponentId componentId in ComponentIds)
					{
						num += UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)componentId));
					}
				}
				else
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
				}
				return num;
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}

	protected override void ReadManagedChildElements(SerializationReader reader)
	{
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 1)
			{
				if (Metrics == null)
				{
					Metrics = new List<ResourceConsumptionMetrics>();
				}
				ResourceConsumptionMetrics resourceConsumptionMetrics = ResourceConsumptionMetrics.Deserialize(serializationReader);
				if (resourceConsumptionMetrics != null)
				{
					Metrics.Add(resourceConsumptionMetrics);
				}
			}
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
