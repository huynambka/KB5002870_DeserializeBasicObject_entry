using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.GetPriorPerformanceTraceRequest;

namespace Cobalt;

[Request(RequestCategory.Properties)]
[RequestSupportsCProtocol]
public class GetPriorPerformanceTraceRequest : RequestBase<GetPriorPerformanceTraceRequest.InputType, GetPriorPerformanceTraceRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 20u);

		public Atom Key { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			GetPriorPerformanceTraceRequest getPriorPerformanceTraceRequest = requestBatch.CreateRequest<GetPriorPerformanceTraceRequest>();
			getPriorPerformanceTraceRequest.Input = this;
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
			num = checked(num + Atom.GetBinarySerializedSize(Key));
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, Key);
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
					Key = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			Key = ((source.Key != null) ? ((Atom)source.Key.Clone()) : null);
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 20u);

		public PerformanceTrace PerformanceTrace { get; set; }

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
			if (PerformanceTrace != null)
			{
				PerformanceTrace.Serialize(writer, 2);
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
					PerformanceTrace = PerformanceTrace.Deserialize((BinarySerializationReader)serializationReader);
				}
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			PerformanceTrace = ((source.PerformanceTrace != null) ? ((PerformanceTrace)source.PerformanceTrace.Clone()) : null);
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.GetPriorPerformanceTraceRequest;

	public override bool FailOnFileNotFound => false;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.GetPriorPerformanceTraceRequest;

	public void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		GetPriorPerformanceTraceRequestSO getPriorPerformanceTraceRequestSO = new GetPriorPerformanceTraceRequestSO();
		getPriorPerformanceTraceRequestSO.Key = base.Input.Key;
		GetPriorPerformanceTraceRequestSO streamObject = getPriorPerformanceTraceRequestSO;
		streamObjectWriter.WriteSingle(streamObject);
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		GetPriorPerformanceTraceResponseSO getPriorPerformanceTraceResponseSO = new GetPriorPerformanceTraceResponseSO();
		getPriorPerformanceTraceResponseSO.PerformanceTraceAtom = ((base.Output.PerformanceTrace != null) ? CobaltSerializable.Serialize(base.Output.PerformanceTrace) : Atom.Empty);
		GetPriorPerformanceTraceResponseSO streamObject = getPriorPerformanceTraceResponseSO;
		streamObjectWriter.WriteSingle(streamObject);
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType inputType = new InputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 158)
			{
				GetPriorPerformanceTraceRequestSO getPriorPerformanceTraceRequestSO = parser.Current<GetPriorPerformanceTraceRequestSO>();
				inputType.Key = getPriorPerformanceTraceRequestSO.Key;
			}
		}
		base.Input = inputType;
	}

	public void DeserializeResponseFromStreamObjects(StreamObjectParser parser)
	{
		OutputType outputType = new OutputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 159)
			{
				GetPriorPerformanceTraceResponseSO getPriorPerformanceTraceResponseSO = parser.Current<GetPriorPerformanceTraceResponseSO>();
				if (getPriorPerformanceTraceResponseSO.PerformanceTraceAtom.Length > 0)
				{
					outputType.PerformanceTrace = CobaltSerializable.Deserialize<PerformanceTrace>(getPriorPerformanceTraceResponseSO.PerformanceTraceAtom);
				}
			}
		}
		base.Output = outputType;
	}
}
