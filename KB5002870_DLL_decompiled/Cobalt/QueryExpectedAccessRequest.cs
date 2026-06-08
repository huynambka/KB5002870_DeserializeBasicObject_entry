using System;
using Cobalt.Base;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinaryProtocol;
using Cobalt.StreamObjects.QueryExpectedAccessRequest;

namespace Cobalt;

[Request(RequestCategory.Cell)]
[RequestSupportsCProtocol]
public class QueryExpectedAccessRequest : RequestBase<QueryExpectedAccessRequest.InputType, QueryExpectedAccessRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 39u);

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			QueryExpectedAccessRequest queryExpectedAccessRequest = requestBatch.CreateRequest<QueryExpectedAccessRequest>();
			queryExpectedAccessRequest.Input = this;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 39u);

		public Error ErrorExpectedOnRead { get; set; }

		public Error ErrorExpectedOnWrite { get; set; }

		public Error ErrorExpectedOnReviewWrite { get; set; }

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
			if (ErrorExpectedOnRead != null)
			{
				ErrorExpectedOnRead.Serialize(writer, 2);
			}
			if (ErrorExpectedOnWrite != null)
			{
				ErrorExpectedOnWrite.Serialize(writer, 3);
			}
			if (ErrorExpectedOnReviewWrite != null)
			{
				ErrorExpectedOnReviewWrite.Serialize(writer, 4);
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
				switch (serializationReader.ElementId)
				{
				case 2:
					ErrorExpectedOnRead = Error.Deserialize((BinarySerializationReader)serializationReader);
					break;
				case 3:
					ErrorExpectedOnWrite = Error.Deserialize((BinarySerializationReader)serializationReader);
					break;
				case 4:
					ErrorExpectedOnReviewWrite = Error.Deserialize((BinarySerializationReader)serializationReader);
					break;
				}
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			ErrorExpectedOnRead = ((source.ErrorExpectedOnRead != null) ? ((Error)source.ErrorExpectedOnRead.Clone()) : null);
			ErrorExpectedOnWrite = ((source.ErrorExpectedOnWrite != null) ? ((Error)source.ErrorExpectedOnWrite.Clone()) : null);
			ErrorExpectedOnReviewWrite = ((source.ErrorExpectedOnReviewWrite != null) ? ((Error)source.ErrorExpectedOnReviewWrite.Clone()) : null);
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.QueryExpectedAccessRequest;

	public override bool FailOnFileNotFound => true;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.QueryExpectedAccess;

	public void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		QueryExpectedAccessOnReadResponseSO streamObject = new QueryExpectedAccessOnReadResponseSO();
		streamObjectWriter.Write(streamObject);
		BinaryErrorSerializer.Serialize(FssHttpError.MapToFssHttpError(base.Output.ErrorExpectedOnRead, forBinaryProtocol: true), streamObjectWriter);
		streamObjectWriter.WriteEnd(streamObject);
		QueryExpectedAccessOnWriteResponseSO streamObject2 = new QueryExpectedAccessOnWriteResponseSO();
		streamObjectWriter.Write(streamObject2);
		BinaryErrorSerializer.Serialize(FssHttpError.MapToFssHttpError(base.Output.ErrorExpectedOnWrite, forBinaryProtocol: true), streamObjectWriter);
		streamObjectWriter.WriteEnd(streamObject2);
		QueryExpectedAccessOnReviewWriteResponseSO streamObject3 = new QueryExpectedAccessOnReviewWriteResponseSO();
		streamObjectWriter.Write(streamObject3);
		BinaryErrorSerializer.Serialize(FssHttpError.MapToFssHttpError(base.Output.ErrorExpectedOnReviewWrite, forBinaryProtocol: true), streamObjectWriter);
		streamObjectWriter.WriteEnd(streamObject3);
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		base.Input = new InputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 131)
			{
				PartitionIdSO partitionIdSO = parser.Current<PartitionIdSO>();
				PartitionId = new FilePartitionId(partitionIdSO.PartitionId);
			}
		}
	}

	public void DeserializeResponseFromStreamObjects(StreamObjectParser parser)
	{
		OutputType outputType = new OutputType();
		while (parser.MoveNext())
		{
			switch (parser.TypeIdOfCurrent)
			{
			case 67u:
			{
				StreamObjectParser streamObjectParser3 = new StreamObjectParser(parser, 67u);
				streamObjectParser3.SeekNext(77u);
				outputType.ErrorExpectedOnRead = FssHttpError.MapFromFssHttpError(BinaryErrorSerializer.Deserialize(streamObjectParser3), forBinaryProtocol: true);
				streamObjectParser3.MoveToEnd();
				break;
			}
			case 70u:
			{
				StreamObjectParser streamObjectParser2 = new StreamObjectParser(parser, 70u);
				streamObjectParser2.SeekNext(77u);
				outputType.ErrorExpectedOnWrite = FssHttpError.MapFromFssHttpError(BinaryErrorSerializer.Deserialize(streamObjectParser2), forBinaryProtocol: true);
				streamObjectParser2.MoveToEnd();
				break;
			}
			case 164u:
			{
				StreamObjectParser streamObjectParser = new StreamObjectParser(parser, 164u);
				streamObjectParser.SeekNext(77u);
				outputType.ErrorExpectedOnReviewWrite = FssHttpError.MapFromFssHttpError(BinaryErrorSerializer.Deserialize(streamObjectParser), forBinaryProtocol: true);
				streamObjectParser.MoveToEnd();
				break;
			}
			}
		}
		base.Output = outputType;
	}
}
