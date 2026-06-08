using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinaryProtocol;
using Cobalt.StreamObjects.GetCollabVectorClockRequest;

namespace Cobalt;

[Request(RequestCategory.Cell)]
[RequestSupportsCProtocol]
public class GetCollabVectorClockRequest : RequestBase<GetCollabVectorClockRequest.InputType, GetCollabVectorClockRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 65u);

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			GetCollabVectorClockRequest getCollabVectorClockRequest = requestBatch.CreateRequest<GetCollabVectorClockRequest>();
			getCollabVectorClockRequest.Input = this;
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

		public InputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			nextReader.SkipRemainingItemGroups();
		}

		protected InputType(InputType source)
			: base(source)
		{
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 65u);

		public CollabVectorClock CollabVectorClock { get; set; }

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
			if (CollabVectorClock != null)
			{
				CollabVectorClock.Serialize(writer, 2);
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
					CollabVectorClock = CollabVectorClock.Deserialize((BinarySerializationReader)serializationReader);
				}
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			CollabVectorClock = ((source.CollabVectorClock != null) ? ((CollabVectorClock)source.CollabVectorClock.Clone()) : null);
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.GetCollabVectorClockRequest;

	public override bool FailOnFileNotFound => true;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.GetCollabVectorClockRequest;

	public void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		GetCollabVectorClockRequestSO streamObject = new GetCollabVectorClockRequestSO();
		streamObjectWriter.WriteSingle(streamObject);
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		GetCollabVectorClockResponseSO getCollabVectorClockResponseSO = new GetCollabVectorClockResponseSO();
		getCollabVectorClockResponseSO.CollabVectorClockAtom = ((base.Output.CollabVectorClock != null) ? CobaltSerializable.Serialize(base.Output.CollabVectorClock) : Atom.Empty);
		GetCollabVectorClockResponseSO streamObject = getCollabVectorClockResponseSO;
		streamObjectWriter.WriteSingle(streamObject);
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType input = new InputType();
		while (parser.MoveNext())
		{
			switch (parser.TypeIdOfCurrent)
			{
			case 131u:
			{
				PartitionIdSO partitionIdSO = parser.Current<PartitionIdSO>();
				PartitionId = new FilePartitionId(partitionIdSO.PartitionId);
				break;
			}
			}
		}
		base.Input = input;
	}

	public void DeserializeResponseFromStreamObjects(StreamObjectParser parser)
	{
		OutputType outputType = new OutputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 161)
			{
				GetCollabVectorClockResponseSO getCollabVectorClockResponseSO = parser.Current<GetCollabVectorClockResponseSO>();
				if (getCollabVectorClockResponseSO.CollabVectorClockAtom.Length > 0)
				{
					outputType.CollabVectorClock = CobaltSerializable.Deserialize<CollabVectorClock>(getCollabVectorClockResponseSO.CollabVectorClockAtom);
				}
			}
		}
		base.Output = outputType;
	}
}
