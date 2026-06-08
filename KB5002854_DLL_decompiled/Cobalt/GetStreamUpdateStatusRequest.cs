using System;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.GetStreamUpdateStatusRequest;
using Cobalt.StreamStorage;

namespace Cobalt;

[Request(RequestCategory.Stream)]
[RequestSupportsCProtocol]
public class GetStreamUpdateStatusRequest : RequestBase<GetStreamUpdateStatusRequest.InputType, GetStreamUpdateStatusRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 24u);

		public StreamPath StreamPath { get; set; }

		public ArrayGuid SessionId { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			GetStreamUpdateStatusRequest getStreamUpdateStatusRequest = requestBatch.CreateRequest<GetStreamUpdateStatusRequest>();
			getStreamUpdateStatusRequest.Input = this;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 24u);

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

	public override RequestKind Kind => RequestKind.GetStreamUpdateStatusRequest;

	public override bool FailOnFileNotFound => false;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.GetStreamUpdateStatusRequest;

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
		streamObjectWriter.WriteSingle(new GetStreamUpdateStatusRequestSO
		{
			StreamId = ((base.Input.StreamPath != null) ? base.Input.StreamPath.StreamId.AsExtendedGuid : ExtendedGuid.Nil),
			Scope = ((base.Input.StreamPath != null) ? base.Input.StreamPath.ToString() : null),
			SessionId = base.Input.SessionId
		});
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new GetStreamUpdateStatusResponseSO
		{
			SessionId = base.Output.UpdateSessionStatus.SessionId,
			ExpirationDateTime = base.Output.UpdateSessionStatus.ExpirationDateTime,
			NextExpectedRanges = base.Output.UpdateSessionStatus.NextExpectedRanges,
			UseExpectedFinalLength = base.Output.UpdateSessionStatus.ExpectedFinalLength.HasValue,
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
			if (typeIdOfCurrent == 61)
			{
				GetStreamUpdateStatusRequestSO getStreamUpdateStatusRequestSO = parser.Current<GetStreamUpdateStatusRequestSO>();
				InputType inputType = new InputType();
				inputType.StreamPath = new StreamPath(getStreamUpdateStatusRequestSO.Scope);
				inputType.SessionId = getStreamUpdateStatusRequestSO.SessionId;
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
			if (typeIdOfCurrent == 62)
			{
				GetStreamUpdateStatusResponseSO getStreamUpdateStatusResponseSO = parser.Current<GetStreamUpdateStatusResponseSO>();
				OutputType outputType = new OutputType();
				outputType.UpdateSessionStatus = new UpdateSessionStatus(getStreamUpdateStatusResponseSO.SessionId, getStreamUpdateStatusResponseSO.ExpirationDateTime, getStreamUpdateStatusResponseSO.NextExpectedRanges, getStreamUpdateStatusResponseSO.UseExpectedFinalLength ? new ulong?(getStreamUpdateStatusResponseSO.ExpectedFinalLength) : ((ulong?)null), getStreamUpdateStatusResponseSO.CoherencyToken);
				output = outputType;
			}
		}
		base.Output = output;
	}
}
