using System;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.SerializationElements.RequestBatchTelemetry;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.AbortStreamUpdateRequest;
using Cobalt.StreamStorage;

namespace Cobalt;

[Request(RequestCategory.Stream)]
[RequestSupportsCProtocol]
public class AbortStreamUpdateRequest : RequestBase<AbortStreamUpdateRequest.InputType, AbortStreamUpdateRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

		public StreamPath StreamPath { get; set; }

		public ArrayGuid SessionId { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			AbortStreamUpdateRequest abortStreamUpdateRequest = requestBatch.CreateRequest<AbortStreamUpdateRequest>();
			abortStreamUpdateRequest.Input = this;
		}

		protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			base.Serialize(polyWriter);
			PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
			IBinarySerializationWriter binarySerializationWriter = writer;
			if (binarySerializationWriter == null)
			{
				throw new NotSupportedException();
			}
			ulong num = 0uL;
			checked
			{
				num += Path.GetBinarySerializedSize(StreamPath);
				num += ArrayGuid.GetBinarySerializedSize(SessionId);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				Path.WriteToBinary(binarySerializationWriter.BinaryWriter, StreamPath);
				ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, SessionId);
				writer.Finish();
			}
		}

		public InputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					StreamPath = StreamPath.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						SessionId = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			StreamPath = ((source.StreamPath != null) ? ((StreamPath)source.StreamPath.Clone()) : null);
			SessionId = source.SessionId;
		}

		public override object Clone()
		{
			return new InputType(this);
		}
	}

	[AutoRandomFromFields]
	[RequestOutput]
	public class OutputType : RequestOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

		public OutputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			Request request = requestBatch.GetRequest(requestId);
			request.OutputObject = this;
		}

		protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			base.Serialize(polyWriter);
			PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
			IBinarySerializationWriter binarySerializationWriter = writer;
			if (binarySerializationWriter == null)
			{
				throw new NotSupportedException();
			}
			writer.Finish();
		}

		public OutputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			nextReader.SkipRemainingItemGroups();
		}

		protected OutputType(OutputType source)
			: base(source)
		{
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public class Telemetry : RequestSpecificTelemetry
	{
		public ArrayGuid SessionId { get; set; }

		public Telemetry(AbortStreamUpdateRequest request)
		{
			SessionId = request.Input.SessionId;
		}

		public static Telemetry Deserialize(SerializationReader reader)
		{
			AbortStreamUpdateRequestTelemetryElement element = AbortStreamUpdateRequestTelemetryElement.Deserialize(reader);
			return new Telemetry(element);
		}

		public override void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
		{
			writer.Write(new AbortStreamUpdateRequestTelemetryElement
			{
				SessionId = SessionId
			}, idOfRootElement);
		}

		protected Telemetry(AbortStreamUpdateRequestTelemetryElement element)
		{
			SessionId = element.SessionId;
		}

		public override object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("SessionId", SessionId);
			return diagnosticDumpTable;
		}
	}

	public override RequestKind Kind => RequestKind.AbortStreamUpdateRequest;

	public override bool FailOnFileNotFound => false;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.AbortStreamUpdateRequest;

	public override FilePartitionId PartitionId
	{
		get
		{
			if (!(base.Input.StreamPath != null))
			{
				return FilePartitionId.Content;
			}
			return base.Input.StreamPath.PartitionId;
		}
	}

	public void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new AbortStreamUpdateRequestSO
		{
			StreamId = ((base.Input.StreamPath != null) ? base.Input.StreamPath.StreamId.AsExtendedGuid : ExtendedGuid.Nil),
			Scope = ((base.Input.StreamPath != null) ? base.Input.StreamPath.ToString() : null),
			SessionId = base.Input.SessionId
		});
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new AbortStreamUpdateResponseSO());
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType input = new InputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 55)
			{
				AbortStreamUpdateRequestSO abortStreamUpdateRequestSO = parser.Current<AbortStreamUpdateRequestSO>();
				InputType inputType = new InputType();
				inputType.StreamPath = new StreamPath(abortStreamUpdateRequestSO.Scope);
				inputType.SessionId = abortStreamUpdateRequestSO.SessionId;
				input = inputType;
			}
		}
		base.Input = input;
	}

	public void DeserializeResponseFromStreamObjects(StreamObjectParser parser)
	{
		OutputType output = new OutputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			_ = 56;
		}
		base.Output = output;
	}

	public override RequestSpecificTelemetry GetRequestSpecificTelemetry()
	{
		return new Telemetry(this);
	}
}
