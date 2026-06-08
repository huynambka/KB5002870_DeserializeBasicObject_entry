using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinaryProtocol;
using Cobalt.StreamObjects.SetMultipleStreamsDataRequest;
using Cobalt.StreamStorage;

namespace Cobalt;

[Request(RequestCategory.Stream)]
[RequestSupportsCProtocol]
public class SetMultipleStreamsDataRequest : RequestBase<SetMultipleStreamsDataRequest.InputType, SetMultipleStreamsDataRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 53u);

		public List<SetStreamData> StreamsToSet { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			SetMultipleStreamsDataRequest setMultipleStreamsDataRequest = requestBatch.CreateRequest<SetMultipleStreamsDataRequest>();
			setMultipleStreamsDataRequest.Input = this;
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
			writer.WriteBeginElement(2);
			if (StreamsToSet != null)
			{
				foreach (SetStreamData item in StreamsToSet)
				{
					item?.Serialize(writer, 1, 0);
				}
			}
			writer.WriteEndElement();
			writer.Finish();
		}

		public InputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			nextReader.SkipRemainingItemGroups();
			StreamsToSet = new List<SetStreamData>();
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				int elementId = serializationReader.ElementId;
				if (elementId != 2)
				{
					continue;
				}
				List<SetStreamData> list = new List<SetStreamData>();
				serializationReader.SkipRemainingItemGroups();
				SerializationReader serializationReader2;
				while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
				{
					if (serializationReader2.ElementId == 1)
					{
						SetStreamData item = SetStreamData.Deserialize((BinarySerializationReader)serializationReader2);
						list.Add(item);
					}
				}
				StreamsToSet = list;
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			StreamsToSet = source.StreamsToSet.ToList();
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 53u);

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

	public override RequestKind Kind => RequestKind.SetMultipleStreamsDataRequest;

	public override bool FailOnFileNotFound => false;

	public override bool HasSideEffects => true;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.SetMultipleStreamsDataRequest;

	public override FilePartitionId PartitionId
	{
		get
		{
			ScopePath scopeForStreams = GetScopeForStreams(base.Input);
			if (!(scopeForStreams != null))
			{
				return FilePartitionId.Content;
			}
			return scopeForStreams.PartitionId;
		}
	}

	public void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		SetMultipleStreamsDataRequestSO streamObject = new SetMultipleStreamsDataRequestSO();
		streamObjectWriter.Write(streamObject);
		foreach (SetStreamData item in (base.Input.StreamsToSet != null) ? base.Input.StreamsToSet : Enumerable.Empty<SetStreamData>())
		{
			if (item.ExpectedFinalDataHash != null)
			{
				streamObjectWriter.WriteSingle(new FileHashSO
				{
					Type = checked((ulong)item.ExpectedFinalDataHash.Type),
					Hash = item.ExpectedFinalDataHash.DataHash
				});
			}
			streamObjectWriter.WriteSingle(new StreamPathDataSO
			{
				Data = item.Data.GetAsAtom(),
				StreamPath = item.StreamPath.ToString(),
				IsDiffGram = item.IsDiffGram,
				CoherencyToken = item.CoherencyToken
			});
		}
		streamObjectWriter.WriteEnd(streamObject);
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new SetMultipleStreamsDataResponseSO());
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType input = new InputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent != 150)
			{
				continue;
			}
			parser.Current<SetMultipleStreamsDataRequestSO>();
			List<SetStreamData> list = new List<SetStreamData>();
			InputType inputType = new InputType();
			inputType.StreamsToSet = list;
			input = inputType;
			StreamObjectParser streamObjectParser = new StreamObjectParser(parser, 150u);
			FileHash expectedFinalDataHash = null;
			while (streamObjectParser.MoveNext())
			{
				switch (streamObjectParser.TypeIdOfCurrent)
				{
				case 151u:
				{
					StreamPathDataSO streamPathDataSO = streamObjectParser.Current<StreamPathDataSO>();
					list.Add(new SetStreamData(new StreamPath(streamPathDataSO.StreamPath), streamPathDataSO.Data, streamPathDataSO.IsDiffGram, streamPathDataSO.CoherencyToken, expectedFinalDataHash));
					expectedFinalDataHash = null;
					break;
				}
				case 142u:
				{
					FileHashSO fileHashSO = streamObjectParser.Current<FileHashSO>();
					expectedFinalDataHash = new FileHash((FileHash.HashType)checked((int)fileHashSO.Type), fileHashSO.Hash);
					break;
				}
				}
			}
		}
		base.Input = input;
	}

	public void DeserializeResponseFromStreamObjects(StreamObjectParser parser)
	{
		OutputType output = new OutputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 152)
			{
				parser.Current<SetMultipleStreamsDataResponseSO>();
			}
		}
		base.Output = output;
	}

	public static ScopePath GetScopeForStreams(InputType input)
	{
		if (input.StreamsToSet == null)
		{
			return null;
		}
		ScopePath scopePath = null;
		foreach (SetStreamData item in input.StreamsToSet)
		{
			if (scopePath == null)
			{
				scopePath = item.StreamPath.Scope;
			}
			else if (scopePath != item.StreamPath.Scope)
			{
				throw new ErrorExceptionTag(23660570u, ErrorValue.RequestArgumentsInvalid, "All stream paths should be under the same scope");
			}
		}
		return scopePath;
	}
}
