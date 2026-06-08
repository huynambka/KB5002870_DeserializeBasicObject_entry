using System;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.AllocateExtendedGuidRangeRequest;
using Cobalt.StreamObjects.BinaryProtocol;

namespace Cobalt;

[Request(RequestCategory.Cell)]
[RequestSupportsCProtocol]
public class AllocateExtendedGuidRangeRequest : RequestBase<AllocateExtendedGuidRangeRequest.InputType, AllocateExtendedGuidRangeRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 2u);

		public uint RequestedIdCount { get; set; }

		public bool OpportunisticallyReserve { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			AllocateExtendedGuidRangeRequest allocateExtendedGuidRangeRequest = requestBatch.CreateRequest<AllocateExtendedGuidRangeRequest>();
			allocateExtendedGuidRangeRequest.Input = this;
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
			byte b = 0;
			checked
			{
				b = (byte)(b | (OpportunisticallyReserve ? 1 : 0));
				ulong num = 0uL;
				num += UInt32BinarySerializer.GetBinarySerializedSize(RequestedIdCount);
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				UInt32BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, RequestedIdCount);
				binarySerializationWriter.BinaryWriter.Write(b);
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
					RequestedIdCount = UInt32BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						byte b = binaryItemGroupReader.BinaryReader.ReadByte();
						OpportunisticallyReserve = (b & 1) > 0;
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			RequestedIdCount = source.RequestedIdCount;
			OpportunisticallyReserve = source.OpportunisticallyReserve;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 2u);

		public ArrayGuid GuidComponent { get; set; }

		public Range IntegerRange { get; set; }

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
			ulong num = 0uL;
			checked
			{
				num += ArrayGuid.GetBinarySerializedSize(GuidComponent);
				num += Range.GetBinarySerializedSize(IntegerRange);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, GuidComponent);
				Range.WriteToBinary(binarySerializationWriter.BinaryWriter, IntegerRange);
				writer.Finish();
			}
		}

		public OutputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					GuidComponent = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						IntegerRange = Range.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			GuidComponent = source.GuidComponent;
			IntegerRange = source.IntegerRange;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.AllocateExtendedGuidRangeRequest;

	public override bool FailOnFileNotFound => false;

	public override bool TargetsSpecificPartition => true;

	public override bool HasSideEffects => true;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.AllocateExtendedGuidRange;

	public void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new AllocateExtendedGuidRangeRequestSO
		{
			RequestedIdCount = base.Input.RequestedIdCount,
			OpportunisticallyReserve = base.Input.OpportunisticallyReserve
		});
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new AllocateExtendedGuidRangeResponseSO
		{
			GuidComponent = base.Output.GuidComponent,
			IntegerRange = base.Output.IntegerRange
		});
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType input = new InputType();
		while (parser.MoveNext())
		{
			switch (parser.TypeIdOfCurrent)
			{
			case 128u:
			{
				AllocateExtendedGuidRangeRequestSO allocateExtendedGuidRangeRequestSO = parser.Current<AllocateExtendedGuidRangeRequestSO>();
				InputType inputType = new InputType();
				inputType.RequestedIdCount = checked((uint)allocateExtendedGuidRangeRequestSO.RequestedIdCount);
				inputType.OpportunisticallyReserve = allocateExtendedGuidRangeRequestSO.OpportunisticallyReserve;
				input = inputType;
				break;
			}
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
			if (typeIdOfCurrent == 129)
			{
				AllocateExtendedGuidRangeResponseSO allocateExtendedGuidRangeResponseSO = parser.Current<AllocateExtendedGuidRangeResponseSO>();
				outputType.GuidComponent = allocateExtendedGuidRangeResponseSO.GuidComponent;
				outputType.IntegerRange = allocateExtendedGuidRangeResponseSO.IntegerRange;
			}
		}
		base.Output = outputType;
	}
}
