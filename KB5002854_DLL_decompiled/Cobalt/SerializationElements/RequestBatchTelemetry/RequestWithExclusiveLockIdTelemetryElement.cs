using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class RequestWithExclusiveLockIdTelemetryElement : SerializationElementManual
{
	public LockId ExclusiveLockId { get; set; }

	public static RequestWithExclusiveLockIdTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RequestWithExclusiveLockIdTelemetryElement requestWithExclusiveLockIdTelemetryElement = new RequestWithExclusiveLockIdTelemetryElement();
		requestWithExclusiveLockIdTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return requestWithExclusiveLockIdTelemetryElement;
	}

	public static RequestWithExclusiveLockIdTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RequestWithExclusiveLockIdTelemetryElement requestWithExclusiveLockIdTelemetryElement = new RequestWithExclusiveLockIdTelemetryElement();
		requestWithExclusiveLockIdTelemetryElement.ReadFromReader(binarySerializationReader);
		return requestWithExclusiveLockIdTelemetryElement;
	}

	public static RequestWithExclusiveLockIdTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RequestWithExclusiveLockIdTelemetryElement requestWithExclusiveLockIdTelemetryElement = new RequestWithExclusiveLockIdTelemetryElement();
		requestWithExclusiveLockIdTelemetryElement.ReadFromReader(binarySerializationReader);
		return requestWithExclusiveLockIdTelemetryElement;
	}

	public static RequestWithExclusiveLockIdTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RequestWithExclusiveLockIdTelemetryElement requestWithExclusiveLockIdTelemetryElement = new RequestWithExclusiveLockIdTelemetryElement();
		requestWithExclusiveLockIdTelemetryElement.ReadFromReader(binarySerializationReader);
		return requestWithExclusiveLockIdTelemetryElement;
	}

	public static RequestWithExclusiveLockIdTelemetryElement Deserialize(SerializationReader reader)
	{
		RequestWithExclusiveLockIdTelemetryElement requestWithExclusiveLockIdTelemetryElement = new RequestWithExclusiveLockIdTelemetryElement();
		requestWithExclusiveLockIdTelemetryElement.ReadFromReader(reader);
		return requestWithExclusiveLockIdTelemetryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			ExclusiveLockId = LockId.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		LockId.WriteToBinary(binaryWriter.BinaryWriter, ExclusiveLockId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + LockId.GetBinarySerializedSize(ExclusiveLockId));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
