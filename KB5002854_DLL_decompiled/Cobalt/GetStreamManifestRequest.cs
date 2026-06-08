using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.GetStreamManifestRequest;
using Cobalt.StreamStorage;

namespace Cobalt;

[Request(RequestCategory.Stream)]
[RequestSupportsCProtocol]
public class GetStreamManifestRequest : RequestBase<GetStreamManifestRequest.InputType, GetStreamManifestRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 61u);

		public StreamPath StreamPath { get; set; }

		public UnitOfChangeAnalysis.AnalysisTypes AnalysisType { get; set; }

		public Atom CoherencyToken { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			GetStreamManifestRequest getStreamManifestRequest = requestBatch.CreateRequest<GetStreamManifestRequest>();
			getStreamManifestRequest.Input = this;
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
				num += Path.GetBinarySerializedSize(StreamPath);
				num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)AnalysisType));
				num += Atom.GetBinarySerializedSize(CoherencyToken);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				Path.WriteToBinary(binarySerializationWriter.BinaryWriter, StreamPath);
			}
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)AnalysisType);
			Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, CoherencyToken);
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
					if (binaryItemGroupReader.MoreItems)
					{
						ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						AnalysisType = (UnitOfChangeAnalysis.AnalysisTypes)checked((uint)num);
						if (binaryItemGroupReader.MoreItems)
						{
							CoherencyToken = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			StreamPath = ((source.StreamPath != null) ? ((StreamPath)source.StreamPath.Clone()) : null);
			AnalysisType = source.AnalysisType;
			CoherencyToken = ((source.CoherencyToken != null) ? ((Atom)source.CoherencyToken.Clone()) : null);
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 61u);

		public Manifest Manifest { get; set; }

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
			if (Manifest != null)
			{
				Manifest.Serialize(writer, 2, 0);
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
					Manifest = Manifest.Deserialize((BinarySerializationReader)serializationReader);
				}
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			Manifest = ((source.Manifest != null) ? ((Manifest)source.Manifest.Clone()) : null);
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.GetStreamManifestRequest;

	public override bool FailOnFileNotFound => true;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.GetStreamManifestRequest;

	public void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new GetStreamManifestRequestSO
		{
			StreamPath = ((base.Input.StreamPath != null) ? base.Input.StreamPath.ToString() : null),
			AnalysisType = (uint)base.Input.AnalysisType,
			CoherencyToken = base.Input.CoherencyToken
		});
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new GetStreamManifestResponseSO
		{
			Manifest = CobaltSerializable.Serialize(base.Output.Manifest)
		});
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType input = new InputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 146)
			{
				GetStreamManifestRequestSO getStreamManifestRequestSO = parser.Current<GetStreamManifestRequestSO>();
				InputType inputType = new InputType();
				inputType.StreamPath = ((getStreamManifestRequestSO.StreamPath != null) ? new StreamPath(getStreamManifestRequestSO.StreamPath) : StreamPath.Content);
				inputType.AnalysisType = (UnitOfChangeAnalysis.AnalysisTypes)getStreamManifestRequestSO.AnalysisType;
				inputType.CoherencyToken = getStreamManifestRequestSO.CoherencyToken;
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
			if (typeIdOfCurrent == 147)
			{
				GetStreamManifestResponseSO getStreamManifestResponseSO = parser.Current<GetStreamManifestResponseSO>();
				outputType.Manifest = CobaltSerializable.Deserialize<Manifest>(getStreamManifestResponseSO.Manifest);
			}
		}
		base.Output = outputType;
	}
}
