using System;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.RequestBatchTelemetry;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinaryProtocol;
using Cobalt.StreamObjects.CommitStreamUpdateRequest;
using Cobalt.StreamStorage;

namespace Cobalt;

[Request(RequestCategory.Stream)]
[RequestSupportsCProtocol]
public class CommitStreamUpdateRequest : RequestBase<CommitStreamUpdateRequest.InputType, CommitStreamUpdateRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 7u);

		public StreamPath StreamPath { get; set; }

		public ArrayGuid SessionId { get; set; }

		public ulong? ExpectedLength { get; set; }

		public Atom CoherencyToken { get; set; }

		public FileHash ExpectedFinalDataHash { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			CommitStreamUpdateRequest commitStreamUpdateRequest = requestBatch.CreateRequest<CommitStreamUpdateRequest>();
			commitStreamUpdateRequest.Input = this;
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
				num += ArrayGuid.GetBinarySerializedSize(SessionId);
				num++;
				if (ExpectedLength.HasValue)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(ExpectedLength.Value);
				}
				num += Atom.GetBinarySerializedSize(CoherencyToken);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				Path.WriteToBinary(binarySerializationWriter.BinaryWriter, StreamPath);
				ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, SessionId);
				if (ExpectedLength.HasValue)
				{
					binarySerializationWriter.BinaryWriter.Write((byte)1);
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ExpectedLength.Value);
				}
				else
				{
					binarySerializationWriter.BinaryWriter.Write((byte)0);
				}
				Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, CoherencyToken);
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
						SessionId = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							if (binaryItemGroupReader.BinaryReader.ReadByte() > 0)
							{
								ExpectedLength = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							}
							if (binaryItemGroupReader.MoreItems)
							{
								CoherencyToken = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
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
			SessionId = source.SessionId;
			ExpectedLength = source.ExpectedLength;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 7u);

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

	public class Telemetry : RequestSpecificTelemetry
	{
		public ArrayGuid SessionId { get; set; }

		public ulong OldFileSize { get; private set; }

		public ulong NewFileSize { get; private set; }

		public ulong TotalBlobsRead { get; private set; }

		public ulong TotalBytesRead { get; private set; }

		public ulong TotalBlobsWritten { get; private set; }

		public ulong TotalBytesWritten { get; private set; }

		public ulong TotalBlobsDeleted { get; private set; }

		public Telemetry(CommitStreamUpdateRequest request)
		{
			SessionId = request.Input.SessionId;
			GenericFdaShreddingMetrics metrics = request.GetMetrics<GenericFdaShreddingMetrics>();
			if (metrics != null)
			{
				OldFileSize = metrics.PreviousFileSize;
				NewFileSize = metrics.NewFileSize;
			}
			HostBlobStoreMetrics metrics2 = request.GetMetrics<HostBlobStoreMetrics>();
			checked
			{
				if (metrics2 != null)
				{
					TotalBlobsRead = (ulong)(metrics2.ReadBlobsFound + metrics2.ChangeQueriedBlobs);
					TotalBytesRead = metrics2.ReadBlobBytes + metrics2.ChangeQueriedBlobBytes;
					TotalBlobsWritten = (ulong)metrics2.WrittenBlobs;
					TotalBytesWritten = metrics2.WrittenBlobBytes;
					TotalBlobsDeleted = (ulong)metrics2.DeletedBlobs;
				}
			}
		}

		public static Telemetry Deserialize(SerializationReader reader)
		{
			CommitStreamUpdateRequestTelemetryElement element = CommitStreamUpdateRequestTelemetryElement.Deserialize(reader);
			return new Telemetry(element);
		}

		public override void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
		{
			writer.Write(new CommitStreamUpdateRequestTelemetryElement
			{
				SessionId = SessionId,
				OldFileSize = OldFileSize,
				NewFileSize = NewFileSize,
				TotalBlobsRead = TotalBlobsRead,
				TotalBytesRead = TotalBytesRead,
				TotalBlobsWritten = TotalBlobsWritten,
				TotalBytesWritten = TotalBytesWritten,
				TotalBlobsDeleted = TotalBlobsDeleted
			}, idOfRootElement);
		}

		protected Telemetry(CommitStreamUpdateRequestTelemetryElement element)
		{
			SessionId = element.SessionId;
			OldFileSize = element.OldFileSize;
			NewFileSize = element.NewFileSize;
			TotalBlobsRead = element.TotalBlobsRead;
			TotalBytesRead = element.TotalBytesRead;
			TotalBlobsWritten = element.TotalBlobsWritten;
			TotalBytesWritten = element.TotalBytesWritten;
			TotalBlobsDeleted = element.TotalBlobsDeleted;
		}

		public override object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("SessionId", SessionId);
			diagnosticDumpTable.AddRow("OldFileSize", OldFileSize);
			diagnosticDumpTable.AddRow("NewFileSize", NewFileSize);
			diagnosticDumpTable.AddRow("TotalBlobsRead", TotalBlobsRead);
			diagnosticDumpTable.AddRow("TotalBytesRead", TotalBytesRead);
			diagnosticDumpTable.AddRow("TotalBlobsWritten", TotalBlobsWritten);
			diagnosticDumpTable.AddRow("TotalBytesWritten", TotalBytesWritten);
			diagnosticDumpTable.AddRow("TotalBlobsDeleted", TotalBlobsDeleted);
			return diagnosticDumpTable;
		}
	}

	public override RequestKind Kind => RequestKind.CommitStreamUpdateRequest;

	public override bool FailOnFileNotFound => false;

	public override bool HasSideEffects => true;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.CommitStreamUpdateRequest;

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
		streamObjectWriter.WriteSingle(new CommitStreamUpdateRequestSO
		{
			StreamId = ((base.Input.StreamPath != null) ? base.Input.StreamPath.StreamId.AsExtendedGuid : ExtendedGuid.Nil),
			Scope = ((base.Input.StreamPath != null) ? base.Input.StreamPath.ToString() : null),
			SessionId = base.Input.SessionId,
			UseExpectedLength = base.Input.ExpectedLength.HasValue,
			ExpectedLength = (base.Input.ExpectedLength.HasValue ? base.Input.ExpectedLength.Value : 0),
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
		streamObjectWriter.WriteSingle(new CommitStreamUpdateResponseSO());
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType inputType = new InputType();
		while (parser.MoveNext())
		{
			switch (parser.TypeIdOfCurrent)
			{
			case 53u:
			{
				CommitStreamUpdateRequestSO commitStreamUpdateRequestSO = parser.Current<CommitStreamUpdateRequestSO>();
				InputType inputType2 = new InputType();
				inputType2.StreamPath = new StreamPath(commitStreamUpdateRequestSO.Scope);
				inputType2.SessionId = commitStreamUpdateRequestSO.SessionId;
				inputType2.ExpectedLength = (commitStreamUpdateRequestSO.UseExpectedLength ? new ulong?(commitStreamUpdateRequestSO.ExpectedLength) : ((ulong?)null));
				inputType2.CoherencyToken = commitStreamUpdateRequestSO.CoherencyToken;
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
			_ = 54;
		}
		base.Output = output;
	}

	public override RequestSpecificTelemetry GetRequestSpecificTelemetry()
	{
		return new Telemetry(this);
	}
}
