using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.RemoveStreamsRequest;
using Cobalt.StreamStorage;

namespace Cobalt;

[Request(RequestCategory.Stream)]
[RequestSupportsCProtocol]
public class RemoveStreamsRequest : RequestBase<RemoveStreamsRequest.InputType, RemoveStreamsRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 64u);

		public ImmutableList<Path> StreamsToRemove { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			RemoveStreamsRequest removeStreamsRequest = requestBatch.CreateRequest<RemoveStreamsRequest>();
			removeStreamsRequest.Input = this;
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
				if (StreamsToRemove != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((uint)StreamsToRemove.Count);
					Enumerator<Path> enumerator = StreamsToRemove.GetEnumerator();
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
				if (StreamsToRemove != null)
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)StreamsToRemove.Count);
					Enumerator<Path> enumerator2 = StreamsToRemove.GetEnumerator();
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
					StreamsToRemove = val.ToImmutable();
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			StreamsToRemove = source.StreamsToRemove;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 64u);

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

	public override RequestKind Kind => RequestKind.RemoveStreamsRequest;

	public override bool FailOnFileNotFound => true;

	public override bool HasSideEffects => true;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.RemoveStreamsRequest;

	public override FilePartitionId PartitionId
	{
		get
		{
			FilePartitionId[] array = ((IEnumerable<Path>)base.Input.StreamsToRemove).Select((Path x) => x.PartitionId).Distinct().ToArray();
			if (array.Length == 0)
			{
				return FilePartitionId.Content;
			}
			if (array.Length > 1)
			{
				throw new NotSupportedException();
			}
			return array[0];
		}
	}

	public override bool DirectedAtSinglePartition => ((IEnumerable<Path>)base.Input.StreamsToRemove).Select((Path x) => x.PartitionId).Distinct().Count() <= 1;

	public void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new RemoveStreamsRequestSO
		{
			StreamOrScopePaths = ImmutableList.ToImmutableList<string>(((IEnumerable<Path>)base.Input.StreamsToRemove).Select((Path x) => x.ToString()))
		});
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new RemoveStreamsResponseSO());
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType input = new InputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 156)
			{
				RemoveStreamsRequestSO removeStreamsRequestSO = parser.Current<RemoveStreamsRequestSO>();
				InputType inputType = new InputType();
				inputType.StreamsToRemove = ImmutableList.ToImmutableList<Path>(((IEnumerable<string>)removeStreamsRequestSO.StreamOrScopePaths).Select((string x) => Path.Create(x)));
				input = inputType;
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
			if (typeIdOfCurrent == 157)
			{
				parser.Current<RemoveStreamsResponseSO>();
			}
		}
		base.Output = output;
	}
}
