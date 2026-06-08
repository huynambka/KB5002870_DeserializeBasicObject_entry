using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinaryProtocol;
using Cobalt.StreamObjects.SetStreamDataRequest;
using Cobalt.StreamStorage;

namespace Cobalt;

[Request(RequestCategory.Stream)]
[RequestSupportsCProtocol]
public class SetStreamDataRequest : RequestBase<SetStreamDataRequest.InputType, SetStreamDataRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 52u);

		public StreamPath StreamPath { get; set; }

		public Atom Data { get; set; }

		public bool IsDiffGram { get; set; }

		public Atom CoherencyToken { get; set; }

		public FileHash ExpectedFinalDataHash { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			SetStreamDataRequest setStreamDataRequest = requestBatch.CreateRequest<SetStreamDataRequest>();
			setStreamDataRequest.Input = this;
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
				b = (byte)(b | (IsDiffGram ? 1 : 0));
				ulong num = 0uL;
				num += Path.GetBinarySerializedSize(StreamPath);
				num += Atom.GetBinarySerializedSize(Data);
				num += Atom.GetBinarySerializedSize(CoherencyToken);
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				Path.WriteToBinary(binarySerializationWriter.BinaryWriter, StreamPath);
				Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, Data);
				Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, CoherencyToken);
				binarySerializationWriter.BinaryWriter.Write(b);
				if (ExpectedFinalDataHash != null)
				{
					ExpectedFinalDataHash.Serialize(writer, 2);
				}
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
						Data = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							CoherencyToken = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							if (binaryItemGroupReader.MoreItems)
							{
								byte b = binaryItemGroupReader.BinaryReader.ReadByte();
								IsDiffGram = (b & 1) > 0;
							}
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				int elementId = serializationReader.ElementId;
				if (elementId == 2)
				{
					ExpectedFinalDataHash = FileHash.Deserialize((BinarySerializationReader)serializationReader);
				}
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			StreamPath = ((source.StreamPath != null) ? ((StreamPath)source.StreamPath.Clone()) : null);
			Data = ((source.Data != null) ? ((Atom)source.Data.Clone()) : null);
			IsDiffGram = source.IsDiffGram;
			CoherencyToken = ((source.CoherencyToken != null) ? ((Atom)source.CoherencyToken.Clone()) : null);
			ExpectedFinalDataHash = ((source.ExpectedFinalDataHash != null) ? ((FileHash)source.ExpectedFinalDataHash.Clone()) : null);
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 52u);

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

	public override RequestKind Kind => RequestKind.SetStreamDataRequest;

	public override bool FailOnFileNotFound => false;

	public override bool HasSideEffects => true;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.SetStreamDataRequest;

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
		streamObjectWriter.WriteSingle(new SetStreamDataRequestSO
		{
			StreamId = ((base.Input.StreamPath != null) ? base.Input.StreamPath.StreamId.AsExtendedGuid : ExtendedGuid.Nil),
			Scope = ((base.Input.StreamPath != null) ? base.Input.StreamPath.ToString() : null),
			Data = base.Input.Data,
			IsDiffGram = base.Input.IsDiffGram,
			CoherencyToken = base.Input.CoherencyToken
		});
		if (base.Input.ExpectedFinalDataHash != null)
		{
			streamObjectWriter.WriteSingle(new FileHashSO
			{
				Type = checked((ulong)base.Input.ExpectedFinalDataHash.Type),
				Hash = base.Input.ExpectedFinalDataHash.DataHash
			});
		}
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new SetStreamDataResponseSO());
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType inputType = new InputType();
		while (parser.MoveNext())
		{
			switch (parser.TypeIdOfCurrent)
			{
			case 59u:
			{
				SetStreamDataRequestSO setStreamDataRequestSO = parser.Current<SetStreamDataRequestSO>();
				InputType inputType2 = new InputType();
				inputType2.StreamPath = new StreamPath(setStreamDataRequestSO.Scope);
				inputType2.Data = setStreamDataRequestSO.Data;
				inputType2.IsDiffGram = setStreamDataRequestSO.IsDiffGram;
				inputType2.CoherencyToken = setStreamDataRequestSO.CoherencyToken;
				inputType = inputType2;
				break;
			}
			case 142u:
			{
				FileHashSO fileHashSO = parser.Current<FileHashSO>();
				inputType.ExpectedFinalDataHash = new FileHash((FileHash.HashType)checked((int)fileHashSO.Type), fileHashSO.Hash);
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
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 60)
			{
				parser.Current<SetStreamDataResponseSO>();
			}
		}
		base.Output = output;
	}
}
