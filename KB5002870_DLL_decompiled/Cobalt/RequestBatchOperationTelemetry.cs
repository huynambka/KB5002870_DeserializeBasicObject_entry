using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

public class RequestBatchOperationTelemetry : OperationTelemetry, ICobaltSerializable, IDiagnosticDumpable
{
	public class RequestBatchOperationTelemetryRootElement : SerializationElementAuto
	{
		public ulong ClientScenarioFlags { get; set; }

		public ArrayGuid ClientMachineGuid { get; set; }

		public List<RequestTelemetry> Requests { get; set; }

		public static RequestBatchOperationTelemetryRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			RequestBatchOperationTelemetryRootElement requestBatchOperationTelemetryRootElement = new RequestBatchOperationTelemetryRootElement();
			requestBatchOperationTelemetryRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return requestBatchOperationTelemetryRootElement;
		}

		public static RequestBatchOperationTelemetryRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			RequestBatchOperationTelemetryRootElement requestBatchOperationTelemetryRootElement = new RequestBatchOperationTelemetryRootElement();
			requestBatchOperationTelemetryRootElement.ReadFromReader(binarySerializationReader);
			return requestBatchOperationTelemetryRootElement;
		}

		public static RequestBatchOperationTelemetryRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			RequestBatchOperationTelemetryRootElement requestBatchOperationTelemetryRootElement = new RequestBatchOperationTelemetryRootElement();
			requestBatchOperationTelemetryRootElement.ReadFromReader(binarySerializationReader);
			return requestBatchOperationTelemetryRootElement;
		}

		public static RequestBatchOperationTelemetryRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			RequestBatchOperationTelemetryRootElement requestBatchOperationTelemetryRootElement = new RequestBatchOperationTelemetryRootElement();
			requestBatchOperationTelemetryRootElement.ReadFromReader(binarySerializationReader);
			return requestBatchOperationTelemetryRootElement;
		}

		public static RequestBatchOperationTelemetryRootElement Deserialize(SerializationReader reader)
		{
			RequestBatchOperationTelemetryRootElement requestBatchOperationTelemetryRootElement = new RequestBatchOperationTelemetryRootElement();
			requestBatchOperationTelemetryRootElement.ReadFromReader(reader);
			return requestBatchOperationTelemetryRootElement;
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
		{
			if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
			{
				ClientScenarioFlags = UInt64BinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition < positionEndOfItems)
				{
					ClientMachineGuid = ArrayGuid.ReadFromBinary(reader);
				}
			}
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ClientScenarioFlags);
			ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, ClientMachineGuid);
			if (Requests == null)
			{
				return;
			}
			foreach (RequestTelemetry request in Requests)
			{
				request.Serialize(writer, 1);
			}
		}

		private ulong SizeItemGroup(int itemGroupId)
		{
			checked
			{
				if (itemGroupId == 0)
				{
					ulong num = 0uL;
					num += UInt64BinarySerializer.GetBinarySerializedSize(ClientScenarioFlags);
					return num + ArrayGuid.GetBinarySerializedSize(ClientMachineGuid);
				}
				throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
			}
		}

		protected override void ReadManagedChildElements(SerializationReader reader)
		{
			SerializationReader serializationReader;
			while ((serializationReader = reader.ReadNextChild()) != null)
			{
				int elementId = serializationReader.ElementId;
				if (elementId == 1)
				{
					if (Requests == null)
					{
						Requests = new List<RequestTelemetry>();
					}
					RequestTelemetry requestTelemetry = RequestTelemetry.Deserialize(serializationReader);
					if (requestTelemetry != null)
					{
						Requests.Add(requestTelemetry);
					}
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
			if (childElementType == typeof(DelayLoadedSerializationElement))
			{
				return 1;
			}
			if (throwIfNotFound)
			{
				throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
			}
			return -1;
		}
	}

	public List<RequestTelemetry> Requests { get; private set; }

	public ulong ClientScenarioFlags { get; private set; }

	public ArrayGuid ClientMachineGuid { get; private set; }

	public override FormattedString DiagnosticDumpName => "RequestBatchOperationTelemetry";

	protected override void SerializeDerived(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new RequestBatchOperationTelemetryRootElement
		{
			Requests = Requests,
			ClientScenarioFlags = ClientScenarioFlags,
			ClientMachineGuid = ClientMachineGuid
		}, idOfRootElement);
	}

	public RequestBatchOperationTelemetry(OperationTelemetryRootElement baseElement, RequestBatchOperationTelemetryRootElement element)
		: base(baseElement)
	{
		Requests = element.Requests;
		ClientScenarioFlags = element.ClientScenarioFlags;
		ClientMachineGuid = element.ClientMachineGuid;
	}

	public override object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = (DiagnosticDumpTable)base.ToDiagnosticDump();
		diagnosticDumpTable.AddRow("Requests", Requests);
		diagnosticDumpTable.AddRow("ClientScenarioFlags", ClientScenarioFlags);
		diagnosticDumpTable.AddRow("ClientMachineGuid", ClientMachineGuid);
		return diagnosticDumpTable;
	}
}
