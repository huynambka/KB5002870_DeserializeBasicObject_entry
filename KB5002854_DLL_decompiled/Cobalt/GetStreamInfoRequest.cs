using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.GetStreamInfoRequest;
using Cobalt.StreamStorage;

namespace Cobalt;

[Request(RequestCategory.Stream)]
[RequestSupportsCProtocol]
public class GetStreamInfoRequest : RequestBase<GetStreamInfoRequest.InputType, GetStreamInfoRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 63u);

		public ImmutableList<Path> StreamOrScopePaths { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			GetStreamInfoRequest getStreamInfoRequest = requestBatch.CreateRequest<GetStreamInfoRequest>();
			getStreamInfoRequest.Input = this;
		}

		protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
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
				if (StreamOrScopePaths != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((uint)StreamOrScopePaths.Count);
					Enumerator<Path> enumerator = StreamOrScopePaths.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							Path current = enumerator.Current;
							num += Path.GetBinarySerializedSize(current);
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
					}
				}
				else
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
				}
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				if (StreamOrScopePaths != null)
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)StreamOrScopePaths.Count);
					Enumerator<Path> enumerator2 = StreamOrScopePaths.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							Path current2 = enumerator2.Current;
							Path.WriteToBinary(binarySerializationWriter.BinaryWriter, current2);
						}
					}
					finally
					{
						((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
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
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					Builder<Path> val = ImmutableList.CreateBuilder<Path>();
					for (ulong num2 = 0uL; num2 < num; num2 = checked(num2 + 1))
					{
						Path path = Path.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						val.Add(path);
					}
					StreamOrScopePaths = val.ToImmutable();
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			StreamOrScopePaths = source.StreamOrScopePaths;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 63u);

		public ImmutableList<StreamInfo> StreamInfos { get; set; }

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
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			base.Serialize(polyWriter);
			PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
			IBinarySerializationWriter binarySerializationWriter = writer;
			if (binarySerializationWriter == null)
			{
				throw new NotSupportedException();
			}
			writer.WriteBeginElement(2);
			if (StreamInfos != null)
			{
				Enumerator<StreamInfo> enumerator = StreamInfos.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current?.Serialize(writer, 1, 0);
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
				}
			}
			writer.WriteEndElement();
			writer.Finish();
		}

		public OutputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			nextReader.SkipRemainingItemGroups();
			StreamInfos = ImmutableList<StreamInfo>.Empty;
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				int elementId = serializationReader.ElementId;
				if (elementId != 2)
				{
					continue;
				}
				Builder<StreamInfo> val = ImmutableList.CreateBuilder<StreamInfo>();
				serializationReader.SkipRemainingItemGroups();
				SerializationReader serializationReader2;
				while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
				{
					if (serializationReader2.ElementId == 1)
					{
						StreamInfo streamInfo = StreamInfo.Deserialize((BinarySerializationReader)serializationReader2);
						val.Add(streamInfo);
					}
				}
				StreamInfos = val.ToImmutable();
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			StreamInfos = source.StreamInfos;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.GetStreamInfoRequest;

	public override bool FailOnFileNotFound => true;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.GetStreamInfoRequest;

	public override bool HasSideEffects => false;

	public override FilePartitionId PartitionId => FilePartitionId.Preview;

	public void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new GetStreamInfoRequestSO
		{
			StreamOrScopePaths = ImmutableList.CreateRange<string>(((IEnumerable<Path>)base.Input.StreamOrScopePaths).Select((Path x) => x.ToString()))
		});
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		GetStreamInfoResponseSO streamObject = new GetStreamInfoResponseSO();
		streamObjectWriter.Write(streamObject);
		Enumerator<StreamInfo> enumerator = base.Output.StreamInfos.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				StreamInfo current = enumerator.Current;
				streamObjectWriter.WriteSingle(new StreamInfoSO
				{
					StreamPath = current.StreamPath.ToString(),
					Exists = current.Exists,
					Length = current.Length,
					CoherencyToken = current.CoherencyToken,
					XorHash = current.XorHash
				});
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
		}
		streamObjectWriter.WriteEnd(streamObject);
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType input = new InputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 153)
			{
				GetStreamInfoRequestSO getStreamInfoRequestSO = parser.Current<GetStreamInfoRequestSO>();
				InputType inputType = new InputType();
				inputType.StreamOrScopePaths = ImmutableList.CreateRange<Path>(((IEnumerable<string>)getStreamInfoRequestSO.StreamOrScopePaths).Select(Path.Create));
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
			if (typeIdOfCurrent != 154)
			{
				continue;
			}
			parser.Current<GetStreamInfoResponseSO>();
			Builder<StreamInfo> val = ImmutableList.CreateBuilder<StreamInfo>();
			StreamObjectParser streamObjectParser = new StreamObjectParser(parser, 154u);
			while (streamObjectParser.MoveNext())
			{
				uint typeIdOfCurrent2 = streamObjectParser.TypeIdOfCurrent;
				if (typeIdOfCurrent2 == 155)
				{
					StreamInfoSO streamInfoSO = streamObjectParser.Current<StreamInfoSO>();
					val.Add(new StreamInfo(new StreamPath(streamInfoSO.StreamPath), streamInfoSO.Exists, streamInfoSO.Length, streamInfoSO.XorHash, streamInfoSO.CoherencyToken));
				}
			}
			outputType.StreamInfos = val.ToImmutable();
		}
		base.Output = outputType;
	}
}
