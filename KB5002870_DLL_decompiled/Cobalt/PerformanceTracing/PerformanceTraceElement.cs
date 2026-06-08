using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.PerformanceTracing;

public class PerformanceTraceElement : SerializationElementManual
{
	public PerformanceTraceType ThePerformanceTraceType { get; set; }

	public static PerformanceTraceElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		PerformanceTraceElement performanceTraceElement = new PerformanceTraceElement();
		performanceTraceElement.ReadFromReader(new BinarySerializationReader(reader));
		return performanceTraceElement;
	}

	public static PerformanceTraceElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PerformanceTraceElement performanceTraceElement = new PerformanceTraceElement();
		performanceTraceElement.ReadFromReader(binarySerializationReader);
		return performanceTraceElement;
	}

	public static PerformanceTraceElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PerformanceTraceElement performanceTraceElement = new PerformanceTraceElement();
		performanceTraceElement.ReadFromReader(binarySerializationReader);
		return performanceTraceElement;
	}

	public static PerformanceTraceElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PerformanceTraceElement performanceTraceElement = new PerformanceTraceElement();
		performanceTraceElement.ReadFromReader(binarySerializationReader);
		return performanceTraceElement;
	}

	public static PerformanceTraceElement Deserialize(SerializationReader reader)
	{
		PerformanceTraceElement performanceTraceElement = new PerformanceTraceElement();
		performanceTraceElement.ReadFromReader(reader);
		return performanceTraceElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			ThePerformanceTraceType = (PerformanceTraceType)UInt32BinarySerializer.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)ThePerformanceTraceType);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				return num + UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)ThePerformanceTraceType));
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 1:
			return typeof(TimelinePerformanceTraceElement);
		case 2:
			return typeof(AggregatedPerformanceTraceElement);
		case 10:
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
		if (childElementType == typeof(TimelinePerformanceTraceElement))
		{
			return 1;
		}
		if (childElementType == typeof(AggregatedPerformanceTraceElement))
		{
			return 2;
		}
		if (childElementType == typeof(DelayLoadedSerializationElement))
		{
			return 10;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
