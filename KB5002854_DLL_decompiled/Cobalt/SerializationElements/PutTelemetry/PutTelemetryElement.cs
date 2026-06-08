using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.PutTelemetry;

public class PutTelemetryElement : SerializationElementManual
{
	public static PutTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		PutTelemetryElement putTelemetryElement = new PutTelemetryElement();
		putTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return putTelemetryElement;
	}

	public static PutTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PutTelemetryElement putTelemetryElement = new PutTelemetryElement();
		putTelemetryElement.ReadFromReader(binarySerializationReader);
		return putTelemetryElement;
	}

	public static PutTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PutTelemetryElement putTelemetryElement = new PutTelemetryElement();
		putTelemetryElement.ReadFromReader(binarySerializationReader);
		return putTelemetryElement;
	}

	public static PutTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PutTelemetryElement putTelemetryElement = new PutTelemetryElement();
		putTelemetryElement.ReadFromReader(binarySerializationReader);
		return putTelemetryElement;
	}

	public static PutTelemetryElement Deserialize(SerializationReader reader)
	{
		PutTelemetryElement putTelemetryElement = new PutTelemetryElement();
		putTelemetryElement.ReadFromReader(reader);
		return putTelemetryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}
}
