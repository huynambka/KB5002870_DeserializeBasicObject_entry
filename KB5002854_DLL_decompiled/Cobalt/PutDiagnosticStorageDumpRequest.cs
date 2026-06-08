using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinaryProtocol;
using Cobalt.StreamObjects.PutDiagnosticStorageDumpRequest;

namespace Cobalt;

[Request(RequestCategory.Cell)]
[RequestSupportsCProtocol]
public class PutDiagnosticStorageDumpRequest : RequestBase<PutDiagnosticStorageDumpRequest.InputType, PutDiagnosticStorageDumpRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 35u);

		public ArrayGuid DumpFormatId { get; set; }

		public Atom Dump { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			PutDiagnosticStorageDumpRequest putDiagnosticStorageDumpRequest = requestBatch.CreateRequest<PutDiagnosticStorageDumpRequest>();
			putDiagnosticStorageDumpRequest.Input = this;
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
				num += ArrayGuid.GetBinarySerializedSize(DumpFormatId);
				num += Atom.GetBinarySerializedSize(Dump);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, DumpFormatId);
				Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, Dump);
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
					DumpFormatId = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						Dump = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			DumpFormatId = source.DumpFormatId;
			Dump = ((source.Dump != null) ? ((Atom)source.Dump.Clone()) : null);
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 35u);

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

	public override RequestKind Kind => RequestKind.PutDiagnosticStorageDumpRequest;

	public override bool FailOnFileNotFound => false;

	public override bool TargetsSpecificPartition => true;

	public override bool HasSideEffects => true;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.PutDiagnosticStorageDump;

	public void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		PutDiagnosticStorageDumpRequestSO putDiagnosticStorageDumpRequestSO = new PutDiagnosticStorageDumpRequestSO();
		putDiagnosticStorageDumpRequestSO.DumpFormatId = base.Input.DumpFormatId;
		putDiagnosticStorageDumpRequestSO.Dump = base.Input.Dump;
		streamObjectWriter.WriteSingle(putDiagnosticStorageDumpRequestSO);
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType inputType = new InputType();
		while (parser.MoveNext())
		{
			switch (parser.TypeIdOfCurrent)
			{
			case 116u:
			{
				PutDiagnosticStorageDumpRequestSO putDiagnosticStorageDumpRequestSO = parser.Current<PutDiagnosticStorageDumpRequestSO>();
				inputType.DumpFormatId = putDiagnosticStorageDumpRequestSO.DumpFormatId;
				inputType.Dump = putDiagnosticStorageDumpRequestSO.Dump;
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
		OutputType output = new OutputType();
		while (parser.MoveNext())
		{
			_ = parser.TypeIdOfCurrent;
		}
		base.Output = output;
	}
}
