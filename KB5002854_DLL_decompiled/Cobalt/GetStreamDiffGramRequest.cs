using System;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.GetStreamDiffGramRequest;
using Cobalt.StreamStorage;

namespace Cobalt;

[Request(RequestCategory.Stream)]
[RequestSupportsCProtocol]
public class GetStreamDiffGramRequest : RequestBase<GetStreamDiffGramRequest.InputType, GetStreamDiffGramRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 62u);

		public StreamPath StreamPath { get; set; }

		public Manifest Manifest { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			GetStreamDiffGramRequest getStreamDiffGramRequest = requestBatch.CreateRequest<GetStreamDiffGramRequest>();
			getStreamDiffGramRequest.Input = this;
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
			num = checked(num + Path.GetBinarySerializedSize(StreamPath));
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			Path.WriteToBinary(binarySerializationWriter.BinaryWriter, StreamPath);
			if (Manifest != null)
			{
				Manifest.Serialize(writer, 2, 0);
			}
			writer.Finish();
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
				}
				binaryItemGroupReader.EnsureFinished();
			}
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				int elementId = serializationReader.ElementId;
				if (elementId == 2)
				{
					Manifest = Manifest.Deserialize((BinarySerializationReader)serializationReader);
				}
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			StreamPath = ((source.StreamPath != null) ? ((StreamPath)source.StreamPath.Clone()) : null);
			Manifest = ((source.Manifest != null) ? ((Manifest)source.Manifest.Clone()) : null);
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 62u);

		public DiffGram DiffGram { get; set; }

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
			if (DiffGram != null)
			{
				DiffGram.Serialize(writer, 2, 0);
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
					DiffGram = DiffGram.Deserialize((BinarySerializationReader)serializationReader);
				}
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			DiffGram = ((source.DiffGram != null) ? ((DiffGram)source.DiffGram.Clone()) : null);
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.GetStreamDiffGramRequest;

	public override bool FailOnFileNotFound => true;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.GetStreamDiffGramRequest;

	public void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new GetStreamDiffGramRequestSO
		{
			StreamPath = ((base.Input.StreamPath != null) ? base.Input.StreamPath.ToString() : null),
			Manifest = CobaltSerializable.Serialize(base.Input.Manifest)
		});
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new GetStreamDiffGramResponseSO
		{
			DiffGram = CobaltSerializable.Serialize(base.Output.DiffGram)
		});
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType input = new InputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 148)
			{
				GetStreamDiffGramRequestSO getStreamDiffGramRequestSO = parser.Current<GetStreamDiffGramRequestSO>();
				InputType inputType = new InputType();
				inputType.StreamPath = ((getStreamDiffGramRequestSO.StreamPath != null) ? new StreamPath(getStreamDiffGramRequestSO.StreamPath) : StreamPath.Content);
				inputType.Manifest = CobaltSerializable.Deserialize<Manifest>(getStreamDiffGramRequestSO.Manifest);
				input = inputType;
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
			if (typeIdOfCurrent == 149)
			{
				GetStreamDiffGramResponseSO getStreamDiffGramResponseSO = parser.Current<GetStreamDiffGramResponseSO>();
				outputType.DiffGram = CobaltSerializable.Deserialize<DiffGram>(getStreamDiffGramResponseSO.DiffGram);
			}
		}
		base.Output = outputType;
	}
}
