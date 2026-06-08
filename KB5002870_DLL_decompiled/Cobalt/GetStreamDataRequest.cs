using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.GetStreamDataRequest;
using Cobalt.StreamStorage;

namespace Cobalt;

[Request(RequestCategory.Stream)]
[RequestSupportsCProtocol]
public class GetStreamDataRequest : RequestBase<GetStreamDataRequest.InputType, GetStreamDataRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 23u);

		public Atom CoherencyToken { get; set; }

		public Range StreamRange { get; set; }

		public StreamPath StreamPath { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			GetStreamDataRequest getStreamDataRequest = requestBatch.CreateRequest<GetStreamDataRequest>();
			getStreamDataRequest.Input = this;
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
				num += Atom.GetBinarySerializedSize(CoherencyToken);
				num += Range.GetBinarySerializedSize(StreamRange);
				num += Path.GetBinarySerializedSize(StreamPath);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, CoherencyToken);
				Range.WriteToBinary(binarySerializationWriter.BinaryWriter, StreamRange);
				Path.WriteToBinary(binarySerializationWriter.BinaryWriter, StreamPath);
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
					CoherencyToken = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						StreamRange = Range.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							StreamPath = StreamPath.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			CoherencyToken = ((source.CoherencyToken != null) ? ((Atom)source.CoherencyToken.Clone()) : null);
			StreamRange = source.StreamRange;
			StreamPath = ((source.StreamPath != null) ? ((StreamPath)source.StreamPath.Clone()) : null);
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 23u);

		public Atom Data { get; set; }

		public ulong StreamLength { get; set; }

		public Atom CoherencyToken { get; set; }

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
				num += Atom.GetBinarySerializedSize(Data);
				num += UInt64BinarySerializer.GetBinarySerializedSize(StreamLength);
				num += Atom.GetBinarySerializedSize(CoherencyToken);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, Data);
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, StreamLength);
				Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, CoherencyToken);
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
					Data = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						StreamLength = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							CoherencyToken = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			Data = ((source.Data != null) ? ((Atom)source.Data.Clone()) : null);
			StreamLength = source.StreamLength;
			CoherencyToken = ((source.CoherencyToken != null) ? ((Atom)source.CoherencyToken.Clone()) : null);
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.GetStreamDataRequest;

	public override bool FailOnFileNotFound => true;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.GetStreamDataRequest;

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
		streamObjectWriter.WriteSingle(new GetStreamDataRequestSO
		{
			CoherencyToken = base.Input.CoherencyToken,
			StreamRange = base.Input.StreamRange,
			StreamId = ((base.Input.StreamPath != null) ? base.Input.StreamPath.StreamId.AsExtendedGuid : ExtendedGuid.Nil),
			Scope = ((base.Input.StreamPath != null) ? base.Input.StreamPath.ToString() : null)
		});
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new GetStreamDataResponseSO
		{
			Data = base.Output.Data,
			StreamLength = base.Output.StreamLength,
			CoherencyToken = base.Output.CoherencyToken
		});
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType input = new InputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 49)
			{
				GetStreamDataRequestSO getStreamDataRequestSO = parser.Current<GetStreamDataRequestSO>();
				InputType inputType = new InputType();
				inputType.CoherencyToken = getStreamDataRequestSO.CoherencyToken;
				inputType.StreamRange = getStreamDataRequestSO.StreamRange;
				inputType.StreamPath = new StreamPath(getStreamDataRequestSO.Scope);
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
			if (typeIdOfCurrent == 50)
			{
				GetStreamDataResponseSO getStreamDataResponseSO = parser.Current<GetStreamDataResponseSO>();
				outputType.Data = getStreamDataResponseSO.Data;
				outputType.StreamLength = getStreamDataResponseSO.StreamLength;
				outputType.CoherencyToken = getStreamDataResponseSO.CoherencyToken;
			}
		}
		base.Output = outputType;
	}
}
