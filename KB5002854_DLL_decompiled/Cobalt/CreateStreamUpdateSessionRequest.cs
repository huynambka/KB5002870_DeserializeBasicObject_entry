using System;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.RequestBatchTelemetry;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.CreateStreamUpdateSessionRequest;
using Cobalt.StreamStorage;

namespace Cobalt;

[Request(RequestCategory.Stream)]
[RequestSupportsCProtocol]
public class CreateStreamUpdateSessionRequest : RequestBase<CreateStreamUpdateSessionRequest.InputType, CreateStreamUpdateSessionRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 13u);

		public StreamPath StreamPath { get; set; }

		public ArrayGuid SessionId { get; set; }

		public Atom CoherencyToken { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			CreateStreamUpdateSessionRequest createStreamUpdateSessionRequest = requestBatch.CreateRequest<CreateStreamUpdateSessionRequest>();
			createStreamUpdateSessionRequest.Input = this;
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
				num += Atom.GetBinarySerializedSize(CoherencyToken);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				Path.WriteToBinary(binarySerializationWriter.BinaryWriter, StreamPath);
				ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, SessionId);
				Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, CoherencyToken);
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
						if (binaryItemGroupReader.MoreItems)
						{
							CoherencyToken = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						}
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
			CoherencyToken = ((source.CoherencyToken != null) ? ((Atom)source.CoherencyToken.Clone()) : null);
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 13u);

		public UpdateSessionStatus UpdateSessionStatus { get; set; }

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
			if (UpdateSessionStatus != null)
			{
				UpdateSessionStatus.Serialize(writer, 2, 0);
			}
			writer.Finish();
		}

		public OutputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			nextReader.SkipRemainingItemGroups();
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				int elementId = serializationReader.ElementId;
				if (elementId == 2)
				{
					UpdateSessionStatus = UpdateSessionStatus.Deserialize((BinarySerializationReader)serializationReader);
				}
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			UpdateSessionStatus = ((source.UpdateSessionStatus != null) ? ((UpdateSessionStatus)source.UpdateSessionStatus.Clone()) : null);
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public class Telemetry : RequestSpecificTelemetry
	{
		public ArrayGuid SessionId { get; set; }

		public ulong TotalBlobsRead { get; private set; }

		public ulong TotalBytesRead { get; private set; }

		public ulong TotalBlobsWritten { get; private set; }

		public ulong TotalBytesWritten { get; private set; }

		public ulong TotalBlobsDeleted { get; private set; }

		public Telemetry(CreateStreamUpdateSessionRequest request)
		{
			SessionId = request.Input.SessionId;
			HostBlobStoreMetrics metrics = request.GetMetrics<HostBlobStoreMetrics>();
			checked
			{
				if (metrics != null)
				{
					TotalBlobsRead = (ulong)(metrics.ReadBlobsFound + metrics.ChangeQueriedBlobs);
					TotalBytesRead = metrics.ReadBlobBytes + metrics.ChangeQueriedBlobBytes;
					TotalBlobsWritten = (ulong)metrics.WrittenBlobs;
					TotalBytesWritten = metrics.WrittenBlobBytes;
					TotalBlobsDeleted = (ulong)metrics.DeletedBlobs;
				}
			}
		}

		public static Telemetry Deserialize(SerializationReader reader)
		{
			CreateStreamUpdateSessionRequestTelemetryElement element = CreateStreamUpdateSessionRequestTelemetryElement.Deserialize(reader);
			return new Telemetry(element);
		}

		public override void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
		{
			writer.Write(new CreateStreamUpdateSessionRequestTelemetryElement
			{
				SessionId = SessionId,
				TotalBlobsRead = TotalBlobsRead,
				TotalBytesRead = TotalBytesRead,
				TotalBlobsWritten = TotalBlobsWritten,
				TotalBytesWritten = TotalBytesWritten,
				TotalBlobsDeleted = TotalBlobsDeleted
			}, idOfRootElement);
		}

		protected Telemetry(CreateStreamUpdateSessionRequestTelemetryElement element)
		{
			SessionId = element.SessionId;
			TotalBlobsRead = element.TotalBlobsRead;
			TotalBytesRead = element.TotalBytesRead;
			TotalBlobsWritten = element.TotalBlobsWritten;
			TotalBytesWritten = element.TotalBytesWritten;
			TotalBlobsDeleted = element.TotalBlobsDeleted;
		}

		public override object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("SessionId", SessionId);
			diagnosticDumpTable.AddRow("TotalBlobsRead", TotalBlobsRead);
			diagnosticDumpTable.AddRow("TotalBytesRead", TotalBytesRead);
			diagnosticDumpTable.AddRow("TotalBlobsWritten", TotalBlobsWritten);
			diagnosticDumpTable.AddRow("TotalBytesWritten", TotalBytesWritten);
			diagnosticDumpTable.AddRow("TotalBlobsDeleted", TotalBlobsDeleted);
			return diagnosticDumpTable;
		}
	}

	public override RequestKind Kind => RequestKind.CreateStreamUpdateSessionRequest;

	public override bool FailOnFileNotFound => false;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.CreateStreamUpdateSessionRequest;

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
		streamObjectWriter.WriteSingle(new CreateStreamUpdateSessionRequestSO
		{
			StreamId = ((base.Input.StreamPath != null) ? base.Input.StreamPath.StreamId.AsExtendedGuid : ExtendedGuid.Nil),
			Scope = ((base.Input.StreamPath != null) ? base.Input.StreamPath.ToString() : null),
			SessionId = base.Input.SessionId,
			CoherencyToken = base.Input.CoherencyToken
		});
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new CreateStreamUpdateSessionResponseSO
		{
			SessionId = base.Output.UpdateSessionStatus.SessionId,
			ExpirationDateTime = base.Output.UpdateSessionStatus.ExpirationDateTime,
			NextExpectedRanges = base.Output.UpdateSessionStatus.NextExpectedRanges,
			ExpectedFinalLength = (base.Output.UpdateSessionStatus.ExpectedFinalLength.HasValue ? base.Output.UpdateSessionStatus.ExpectedFinalLength.Value : 0),
			CoherencyToken = base.Output.UpdateSessionStatus.CoherencyToken
		});
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType input = new InputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 57)
			{
				CreateStreamUpdateSessionRequestSO createStreamUpdateSessionRequestSO = parser.Current<CreateStreamUpdateSessionRequestSO>();
				InputType inputType = new InputType();
				inputType.StreamPath = new StreamPath(createStreamUpdateSessionRequestSO.Scope);
				inputType.SessionId = createStreamUpdateSessionRequestSO.SessionId;
				inputType.CoherencyToken = createStreamUpdateSessionRequestSO.CoherencyToken;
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
			if (typeIdOfCurrent == 58)
			{
				CreateStreamUpdateSessionResponseSO createStreamUpdateSessionResponseSO = parser.Current<CreateStreamUpdateSessionResponseSO>();
				OutputType outputType = new OutputType();
				outputType.UpdateSessionStatus = new UpdateSessionStatus(createStreamUpdateSessionResponseSO.SessionId, createStreamUpdateSessionResponseSO.ExpirationDateTime, createStreamUpdateSessionResponseSO.NextExpectedRanges, createStreamUpdateSessionResponseSO.ExpectedFinalLength, createStreamUpdateSessionResponseSO.CoherencyToken);
				output = outputType;
			}
		}
		base.Output = output;
	}

	public override RequestSpecificTelemetry GetRequestSpecificTelemetry()
	{
		return new Telemetry(this);
	}
}
