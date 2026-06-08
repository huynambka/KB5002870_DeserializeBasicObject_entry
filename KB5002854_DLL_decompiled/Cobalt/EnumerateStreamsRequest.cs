using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.EnumerateStreamsRequest;
using Cobalt.StreamStorage;

namespace Cobalt;

[Request(RequestCategory.Stream)]
[RequestSupportsCProtocol]
public class EnumerateStreamsRequest : RequestBase<EnumerateStreamsRequest.InputType, EnumerateStreamsRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 16u);

		public ScopePath ScopePath { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			EnumerateStreamsRequest enumerateStreamsRequest = requestBatch.CreateRequest<EnumerateStreamsRequest>();
			enumerateStreamsRequest.Input = this;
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
			num = checked(num + Path.GetBinarySerializedSize(ScopePath));
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			Path.WriteToBinary(binarySerializationWriter.BinaryWriter, ScopePath);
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
					ScopePath = ScopePath.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			ScopePath = ((source.ScopePath != null) ? ((ScopePath)source.ScopePath.Clone()) : null);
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 16u);

		public ImmutableList<StreamPath> StreamPaths { get; set; }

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
				if (StreamPaths != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((uint)StreamPaths.Count);
					Enumerator<StreamPath> enumerator = StreamPaths.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							StreamPath current = enumerator.Current;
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
				if (StreamPaths != null)
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)StreamPaths.Count);
					Enumerator<StreamPath> enumerator2 = StreamPaths.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							StreamPath current2 = enumerator2.Current;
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
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					Builder<StreamPath> val = ImmutableList.CreateBuilder<StreamPath>();
					for (ulong num2 = 0uL; num2 < num; num2 = checked(num2 + 1))
					{
						StreamPath streamPath = StreamPath.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						val.Add(streamPath);
					}
					StreamPaths = val.ToImmutable();
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			StreamPaths = source.StreamPaths;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.EnumerateStreamsRequest;

	public override bool FailOnFileNotFound => true;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.EnumerateStreamsRequest;

	public override bool HasSideEffects => false;

	public override FilePartitionId PartitionId => FilePartitionId.Preview;

	public void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new EnumerateStreamsRequestSO
		{
			Scope = base.Input.ScopePath.ToString()
		});
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new EnumerateStreamsResponseSO
		{
			StreamPaths = ((IEnumerable<StreamPath>)base.Output.StreamPaths).Select((StreamPath x) => x.ToString()).ToList()
		});
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType input = new InputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 144)
			{
				EnumerateStreamsRequestSO enumerateStreamsRequestSO = parser.Current<EnumerateStreamsRequestSO>();
				InputType inputType = new InputType();
				inputType.ScopePath = new ScopePath(enumerateStreamsRequestSO.Scope);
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
			if (typeIdOfCurrent == 145)
			{
				EnumerateStreamsResponseSO enumerateStreamsResponseSO = parser.Current<EnumerateStreamsResponseSO>();
				outputType.StreamPaths = ImmutableList.ToImmutableList<StreamPath>(enumerateStreamsResponseSO.StreamPaths.Select((string x) => new StreamPath(x)));
			}
		}
		base.Output = outputType;
	}
}
