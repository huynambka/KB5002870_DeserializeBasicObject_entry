using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.QueryTelemetry;

public class QueryIoTrackingElement : SerializationElementManual
{
	public ulong WindowStartTime { get; set; }

	public ulong RequestCountForLifeOfKnowledgeAtWindowStart { get; set; }

	public static QueryIoTrackingElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		QueryIoTrackingElement queryIoTrackingElement = new QueryIoTrackingElement();
		queryIoTrackingElement.ReadFromReader(new BinarySerializationReader(reader));
		return queryIoTrackingElement;
	}

	public static QueryIoTrackingElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		QueryIoTrackingElement queryIoTrackingElement = new QueryIoTrackingElement();
		queryIoTrackingElement.ReadFromReader(binarySerializationReader);
		return queryIoTrackingElement;
	}

	public static QueryIoTrackingElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		QueryIoTrackingElement queryIoTrackingElement = new QueryIoTrackingElement();
		queryIoTrackingElement.ReadFromReader(binarySerializationReader);
		return queryIoTrackingElement;
	}

	public static QueryIoTrackingElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		QueryIoTrackingElement queryIoTrackingElement = new QueryIoTrackingElement();
		queryIoTrackingElement.ReadFromReader(binarySerializationReader);
		return queryIoTrackingElement;
	}

	public static QueryIoTrackingElement Deserialize(SerializationReader reader)
	{
		QueryIoTrackingElement queryIoTrackingElement = new QueryIoTrackingElement();
		queryIoTrackingElement.ReadFromReader(reader);
		return queryIoTrackingElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			WindowStartTime = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				RequestCountForLifeOfKnowledgeAtWindowStart = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, WindowStartTime);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, RequestCountForLifeOfKnowledgeAtWindowStart);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(WindowStartTime);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(RequestCountForLifeOfKnowledgeAtWindowStart);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
