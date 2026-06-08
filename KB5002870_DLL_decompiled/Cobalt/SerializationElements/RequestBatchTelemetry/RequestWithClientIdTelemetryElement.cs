using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class RequestWithClientIdTelemetryElement : SerializationElementManual
{
	public ArrayGuid ClientId { get; set; }

	public static RequestWithClientIdTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RequestWithClientIdTelemetryElement requestWithClientIdTelemetryElement = new RequestWithClientIdTelemetryElement();
		requestWithClientIdTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return requestWithClientIdTelemetryElement;
	}

	public static RequestWithClientIdTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RequestWithClientIdTelemetryElement requestWithClientIdTelemetryElement = new RequestWithClientIdTelemetryElement();
		requestWithClientIdTelemetryElement.ReadFromReader(binarySerializationReader);
		return requestWithClientIdTelemetryElement;
	}

	public static RequestWithClientIdTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RequestWithClientIdTelemetryElement requestWithClientIdTelemetryElement = new RequestWithClientIdTelemetryElement();
		requestWithClientIdTelemetryElement.ReadFromReader(binarySerializationReader);
		return requestWithClientIdTelemetryElement;
	}

	public static RequestWithClientIdTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RequestWithClientIdTelemetryElement requestWithClientIdTelemetryElement = new RequestWithClientIdTelemetryElement();
		requestWithClientIdTelemetryElement.ReadFromReader(binarySerializationReader);
		return requestWithClientIdTelemetryElement;
	}

	public static RequestWithClientIdTelemetryElement Deserialize(SerializationReader reader)
	{
		RequestWithClientIdTelemetryElement requestWithClientIdTelemetryElement = new RequestWithClientIdTelemetryElement();
		requestWithClientIdTelemetryElement.ReadFromReader(reader);
		return requestWithClientIdTelemetryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			ClientId = ArrayGuid.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, ClientId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + ArrayGuid.GetBinarySerializedSize(ClientId));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
