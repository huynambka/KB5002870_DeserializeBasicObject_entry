using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.QueryTelemetry;

public class QueryIoTrackingElementOld : SerializationElementManual
{
	public static QueryIoTrackingElementOld Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		QueryIoTrackingElementOld queryIoTrackingElementOld = new QueryIoTrackingElementOld();
		queryIoTrackingElementOld.ReadFromReader(new BinarySerializationReader(reader));
		return queryIoTrackingElementOld;
	}

	public static QueryIoTrackingElementOld Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		QueryIoTrackingElementOld queryIoTrackingElementOld = new QueryIoTrackingElementOld();
		queryIoTrackingElementOld.ReadFromReader(binarySerializationReader);
		return queryIoTrackingElementOld;
	}

	public static QueryIoTrackingElementOld Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		QueryIoTrackingElementOld queryIoTrackingElementOld = new QueryIoTrackingElementOld();
		queryIoTrackingElementOld.ReadFromReader(binarySerializationReader);
		return queryIoTrackingElementOld;
	}

	public static QueryIoTrackingElementOld Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		QueryIoTrackingElementOld queryIoTrackingElementOld = new QueryIoTrackingElementOld();
		queryIoTrackingElementOld.ReadFromReader(binarySerializationReader);
		return queryIoTrackingElementOld;
	}

	public static QueryIoTrackingElementOld Deserialize(SerializationReader reader)
	{
		QueryIoTrackingElementOld queryIoTrackingElementOld = new QueryIoTrackingElementOld();
		queryIoTrackingElementOld.ReadFromReader(reader);
		return queryIoTrackingElementOld;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}
}
