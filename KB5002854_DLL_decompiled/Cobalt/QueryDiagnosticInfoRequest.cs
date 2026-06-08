using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinaryProtocol;
using Cobalt.StreamObjects.QueryDiagnosticInfoRequest;

namespace Cobalt;

[Request(RequestCategory.Cell)]
[RequestSupportsCProtocol]
public class QueryDiagnosticInfoRequest : RequestBase<QueryDiagnosticInfoRequest.InputType, QueryDiagnosticInfoRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 37u);

		public ArrayGuid DiagnosticInfoId { get; set; }

		public Atom DiagnosticRequestInfo { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			QueryDiagnosticInfoRequest queryDiagnosticInfoRequest = requestBatch.CreateRequest<QueryDiagnosticInfoRequest>();
			queryDiagnosticInfoRequest.Input = this;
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
				num += ArrayGuid.GetBinarySerializedSize(DiagnosticInfoId);
				num += Atom.GetBinarySerializedSize(DiagnosticRequestInfo);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, DiagnosticInfoId);
				Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, DiagnosticRequestInfo);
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
					DiagnosticInfoId = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						DiagnosticRequestInfo = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			DiagnosticInfoId = source.DiagnosticInfoId;
			DiagnosticRequestInfo = ((source.DiagnosticRequestInfo != null) ? ((Atom)source.DiagnosticRequestInfo.Clone()) : null);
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 37u);

		public Atom DiagnosticInfo { get; set; }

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
			num = checked(num + Atom.GetBinarySerializedSize(DiagnosticInfo));
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, DiagnosticInfo);
			writer.Finish();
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
					DiagnosticInfo = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			DiagnosticInfo = ((source.DiagnosticInfo != null) ? ((Atom)source.DiagnosticInfo.Clone()) : null);
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public static readonly ArrayGuid QueryBlackBloxId = new ArrayGuid("BF3ACD3B-0303-40D1-9B7D-657B47B9BC76");

	public override RequestKind Kind => RequestKind.QueryDiagnosticInfoRequest;

	public override bool FailOnFileNotFound => true;

	public override bool TargetsSpecificPartition => true;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.QueryDiagnosticStoreInfo;

	public void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		QueryDiagnosticStorageInfoRequestSO queryDiagnosticStorageInfoRequestSO = new QueryDiagnosticStorageInfoRequestSO();
		queryDiagnosticStorageInfoRequestSO.DiagnosticInfoId = base.Input.DiagnosticInfoId;
		queryDiagnosticStorageInfoRequestSO.DiagnosticRequestInfo = base.Input.DiagnosticRequestInfo;
		streamObjectWriter.WriteSingle(queryDiagnosticStorageInfoRequestSO);
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		QueryDiagnosticStorageInfoResponseSO queryDiagnosticStorageInfoResponseSO = new QueryDiagnosticStorageInfoResponseSO();
		queryDiagnosticStorageInfoResponseSO.DiagnosticInfo = base.Output.DiagnosticInfo;
		streamObjectWriter.WriteSingle(queryDiagnosticStorageInfoResponseSO);
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType inputType = new InputType();
		while (parser.MoveNext())
		{
			switch (parser.TypeIdOfCurrent)
			{
			case 117u:
			{
				QueryDiagnosticStorageInfoRequestSO queryDiagnosticStorageInfoRequestSO = parser.Current<QueryDiagnosticStorageInfoRequestSO>();
				inputType.DiagnosticInfoId = queryDiagnosticStorageInfoRequestSO.DiagnosticInfoId;
				inputType.DiagnosticRequestInfo = queryDiagnosticStorageInfoRequestSO.DiagnosticRequestInfo;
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
		base.Input = inputType;
	}

	public void DeserializeResponseFromStreamObjects(StreamObjectParser parser)
	{
		OutputType outputType = new OutputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 118)
			{
				QueryDiagnosticStorageInfoResponseSO queryDiagnosticStorageInfoResponseSO = parser.Current<QueryDiagnosticStorageInfoResponseSO>();
				outputType.DiagnosticInfo = queryDiagnosticStorageInfoResponseSO.DiagnosticInfo;
			}
		}
		base.Output = outputType;
	}
}
