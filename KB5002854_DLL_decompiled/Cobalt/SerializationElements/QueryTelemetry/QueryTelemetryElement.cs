using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.QueryTelemetry;

public class QueryTelemetryElement : SerializationElementManual
{
	public static QueryTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		QueryTelemetryElement queryTelemetryElement = new QueryTelemetryElement();
		queryTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return queryTelemetryElement;
	}

	public static QueryTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		QueryTelemetryElement queryTelemetryElement = new QueryTelemetryElement();
		queryTelemetryElement.ReadFromReader(binarySerializationReader);
		return queryTelemetryElement;
	}

	public static QueryTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		QueryTelemetryElement queryTelemetryElement = new QueryTelemetryElement();
		queryTelemetryElement.ReadFromReader(binarySerializationReader);
		return queryTelemetryElement;
	}

	public static QueryTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		QueryTelemetryElement queryTelemetryElement = new QueryTelemetryElement();
		queryTelemetryElement.ReadFromReader(binarySerializationReader);
		return queryTelemetryElement;
	}

	public static QueryTelemetryElement Deserialize(SerializationReader reader)
	{
		QueryTelemetryElement queryTelemetryElement = new QueryTelemetryElement();
		queryTelemetryElement.ReadFromReader(reader);
		return queryTelemetryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}
}
