using System;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements;

public class ComponentMonitoringResultsElement : SerializationElementAuto
{
	public ulong Id { get; set; }

	public ResourceConsumptionMetrics Metrics { get; set; }

	public static ComponentMonitoringResultsElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ComponentMonitoringResultsElement componentMonitoringResultsElement = new ComponentMonitoringResultsElement();
		componentMonitoringResultsElement.ReadFromReader(new BinarySerializationReader(reader));
		return componentMonitoringResultsElement;
	}

	public static ComponentMonitoringResultsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ComponentMonitoringResultsElement componentMonitoringResultsElement = new ComponentMonitoringResultsElement();
		componentMonitoringResultsElement.ReadFromReader(binarySerializationReader);
		return componentMonitoringResultsElement;
	}

	public static ComponentMonitoringResultsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ComponentMonitoringResultsElement componentMonitoringResultsElement = new ComponentMonitoringResultsElement();
		componentMonitoringResultsElement.ReadFromReader(binarySerializationReader);
		return componentMonitoringResultsElement;
	}

	public static ComponentMonitoringResultsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ComponentMonitoringResultsElement componentMonitoringResultsElement = new ComponentMonitoringResultsElement();
		componentMonitoringResultsElement.ReadFromReader(binarySerializationReader);
		return componentMonitoringResultsElement;
	}

	public static ComponentMonitoringResultsElement Deserialize(SerializationReader reader)
	{
		ComponentMonitoringResultsElement componentMonitoringResultsElement = new ComponentMonitoringResultsElement();
		componentMonitoringResultsElement.ReadFromReader(reader);
		return componentMonitoringResultsElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			Id = UInt64BinarySerializer.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Id);
		if (Metrics != null)
		{
			Metrics.Serialize(writer, 1);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + UInt64BinarySerializer.GetBinarySerializedSize(Id));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}

	protected override void ReadManagedChildElements(SerializationReader reader)
	{
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 1)
			{
				Metrics = ResourceConsumptionMetrics.Deserialize(serializationReader);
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
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
