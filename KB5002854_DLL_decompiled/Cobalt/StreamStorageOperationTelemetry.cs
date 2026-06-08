using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class StreamStorageOperationTelemetry : OperationTelemetry, ICobaltSerializable, IDiagnosticDumpable
{
	public class StreamStorageOperationTelemetryRootElement : SerializationElementAuto
	{
		public static StreamStorageOperationTelemetryRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			StreamStorageOperationTelemetryRootElement streamStorageOperationTelemetryRootElement = new StreamStorageOperationTelemetryRootElement();
			streamStorageOperationTelemetryRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return streamStorageOperationTelemetryRootElement;
		}

		public static StreamStorageOperationTelemetryRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			StreamStorageOperationTelemetryRootElement streamStorageOperationTelemetryRootElement = new StreamStorageOperationTelemetryRootElement();
			streamStorageOperationTelemetryRootElement.ReadFromReader(binarySerializationReader);
			return streamStorageOperationTelemetryRootElement;
		}

		public static StreamStorageOperationTelemetryRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			StreamStorageOperationTelemetryRootElement streamStorageOperationTelemetryRootElement = new StreamStorageOperationTelemetryRootElement();
			streamStorageOperationTelemetryRootElement.ReadFromReader(binarySerializationReader);
			return streamStorageOperationTelemetryRootElement;
		}

		public static StreamStorageOperationTelemetryRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			StreamStorageOperationTelemetryRootElement streamStorageOperationTelemetryRootElement = new StreamStorageOperationTelemetryRootElement();
			streamStorageOperationTelemetryRootElement.ReadFromReader(binarySerializationReader);
			return streamStorageOperationTelemetryRootElement;
		}

		public static StreamStorageOperationTelemetryRootElement Deserialize(SerializationReader reader)
		{
			StreamStorageOperationTelemetryRootElement streamStorageOperationTelemetryRootElement = new StreamStorageOperationTelemetryRootElement();
			streamStorageOperationTelemetryRootElement.ReadFromReader(reader);
			return streamStorageOperationTelemetryRootElement;
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
		{
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
		}

		protected override void ReadManagedChildElements(SerializationReader reader)
		{
			SerializationReader serializationReader;
			while ((serializationReader = reader.ReadNextChild()) != null)
			{
				_ = serializationReader.ElementId;
			}
		}
	}

	public override FormattedString DiagnosticDumpName => "StreamStorageOperationTelemetry";

	protected override void SerializeDerived(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new StreamStorageOperationTelemetryRootElement(), idOfRootElement);
	}

	public StreamStorageOperationTelemetry(OperationTelemetryRootElement baseElement, StreamStorageOperationTelemetryRootElement element)
		: base(baseElement)
	{
	}

	public override object ToDiagnosticDump()
	{
		return (DiagnosticDumpTable)base.ToDiagnosticDump();
	}
}
