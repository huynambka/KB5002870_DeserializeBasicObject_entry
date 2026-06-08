using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class AbortStreamUpdateRequestTelemetryElement : SerializationElementManual
{
	public ArrayGuid SessionId { get; set; }

	public static AbortStreamUpdateRequestTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		AbortStreamUpdateRequestTelemetryElement abortStreamUpdateRequestTelemetryElement = new AbortStreamUpdateRequestTelemetryElement();
		abortStreamUpdateRequestTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return abortStreamUpdateRequestTelemetryElement;
	}

	public static AbortStreamUpdateRequestTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		AbortStreamUpdateRequestTelemetryElement abortStreamUpdateRequestTelemetryElement = new AbortStreamUpdateRequestTelemetryElement();
		abortStreamUpdateRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return abortStreamUpdateRequestTelemetryElement;
	}

	public static AbortStreamUpdateRequestTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		AbortStreamUpdateRequestTelemetryElement abortStreamUpdateRequestTelemetryElement = new AbortStreamUpdateRequestTelemetryElement();
		abortStreamUpdateRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return abortStreamUpdateRequestTelemetryElement;
	}

	public static AbortStreamUpdateRequestTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		AbortStreamUpdateRequestTelemetryElement abortStreamUpdateRequestTelemetryElement = new AbortStreamUpdateRequestTelemetryElement();
		abortStreamUpdateRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return abortStreamUpdateRequestTelemetryElement;
	}

	public static AbortStreamUpdateRequestTelemetryElement Deserialize(SerializationReader reader)
	{
		AbortStreamUpdateRequestTelemetryElement abortStreamUpdateRequestTelemetryElement = new AbortStreamUpdateRequestTelemetryElement();
		abortStreamUpdateRequestTelemetryElement.ReadFromReader(reader);
		return abortStreamUpdateRequestTelemetryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			SessionId = ArrayGuid.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, SessionId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + ArrayGuid.GetBinarySerializedSize(SessionId));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
