using System;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.RequestBatchTelemetry;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.StreamFragmentUpdateRequest;
using Cobalt.StreamStorage;

namespace Cobalt;

[Request(RequestCategory.Stream)]
[RequestSupportsCProtocol]
public class StreamFragmentUpdateRequest : RequestBase<StreamFragmentUpdateRequest.InputType, StreamFragmentUpdateRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 54u);

		public StreamPath StreamPath { get; set; }

		public ArrayGuid SessionId { get; set; }

		public Range StreamRange { get; set; }

		public Atom Data { get; set; }

		public ulong? ExpectedFinalLength { get; set; }

		public bool IsDiffGram { get; set; }

		public Atom CoherencyToken { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			StreamFragmentUpdateRequest streamFragmentUpdateRequest = requestBatch.CreateRequest<StreamFragmentUpdateRequest>();
			streamFragmentUpdateRequest.Input = this;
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
				num += ArrayGuid.GetBinarySerializedSize(SessionId);
				num += Range.GetBinarySerializedSize(StreamRange);
				num += Atom.GetBinarySerializedSize(Data);
				num++;
				if (ExpectedFinalLength.HasValue)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(ExpectedFinalLength.Value);
				}
				num += Atom.GetBinarySerializedSize(CoherencyToken);
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				Path.WriteToBinary(binarySerializationWriter.BinaryWriter, StreamPath);
				ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, SessionId);
				Range.WriteToBinary(binarySerializationWriter.BinaryWriter, StreamRange);
				Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, Data);
				if (ExpectedFinalLength.HasValue)
				{
					binarySerializationWriter.BinaryWriter.Write((byte)1);
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ExpectedFinalLength.Value);
				}
				else
				{
					binarySerializationWriter.BinaryWriter.Write((byte)0);
				}
				Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, CoherencyToken);
				binarySerializationWriter.BinaryWriter.Write(b);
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
							StreamRange = Range.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							if (binaryItemGroupReader.MoreItems)
							{
								Data = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								if (binaryItemGroupReader.MoreItems)
								{
									if (binaryItemGroupReader.BinaryReader.ReadByte() > 0)
									{
										ExpectedFinalLength = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
									}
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
			SessionId = source.SessionId;
			StreamRange = source.StreamRange;
			Data = ((source.Data != null) ? ((Atom)source.Data.Clone()) : null);
			ExpectedFinalLength = source.ExpectedFinalLength;
			IsDiffGram = source.IsDiffGram;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 54u);

		public ulong StreamLengthSoFar { get; set; }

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
			num = checked(num + UInt64BinarySerializer.GetBinarySerializedSize(StreamLengthSoFar));
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, StreamLengthSoFar);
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
					StreamLengthSoFar = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			StreamLengthSoFar = source.StreamLengthSoFar;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public class Telemetry : RequestSpecificTelemetry
	{
		public ArrayGuid SessionId { get; set; }

		public ulong TotalBlobsRead { get; private set; }

		public ulong TotalBytesRead { get; private set; }

		public ulong TotalBlobsWritten { get; private set; }

		public ulong TotalBytesWritten { get; private set; }

		public ulong TotalBlobsDeleted { get; private set; }

		public Telemetry(StreamFragmentUpdateRequest request)
		{
			SessionId = request.Input.SessionId;
			HostBlobStoreMetrics metrics = request.GetMetrics<HostBlobStoreMetrics>();
			checked
			{
				if (metrics != null)
				{
					TotalBlobsRead = (ulong)(metrics.ReadBlobsFound + metrics.ChangeQueriedBlobs);
					TotalBytesRead = metrics.ReadBlobBytes + metrics.ChangeQueriedBlobBytes;
					TotalBlobsWritten = (ulong)metrics.WrittenBlobs;
					TotalBytesWritten = metrics.WrittenBlobBytes;
					TotalBlobsDeleted = (ulong)metrics.DeletedBlobs;
				}
			}
		}

		public static Telemetry Deserialize(SerializationReader reader)
		{
			StreamFragmentUpdateRequestTelemetryElement element = StreamFragmentUpdateRequestTelemetryElement.Deserialize(reader);
			return new Telemetry(element);
		}

		public override void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
		{
			writer.Write(new StreamFragmentUpdateRequestTelemetryElement
			{
				SessionId = SessionId,
				TotalBlobsRead = TotalBlobsRead,
				TotalBytesRead = TotalBytesRead,
				TotalBlobsWritten = TotalBlobsWritten,
				TotalBytesWritten = TotalBytesWritten,
				TotalBlobsDeleted = TotalBlobsDeleted
			}, idOfRootElement);
		}

		protected Telemetry(StreamFragmentUpdateRequestTelemetryElement element)
		{
			SessionId = element.SessionId;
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
			diagnosticDumpTable.AddRow("TotalBlobsRead", TotalBlobsRead);
			diagnosticDumpTable.AddRow("TotalBytesRead", TotalBytesRead);
			diagnosticDumpTable.AddRow("TotalBlobsWritten", TotalBlobsWritten);
			diagnosticDumpTable.AddRow("TotalBytesWritten", TotalBytesWritten);
			diagnosticDumpTable.AddRow("TotalBlobsDeleted", TotalBlobsDeleted);
			return diagnosticDumpTable;
		}
	}

	public override RequestKind Kind => RequestKind.StreamFragmentUpdateRequest;

	public override bool FailOnFileNotFound => false;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.StreamFragmentUpdateRequest;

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
		streamObjectWriter.WriteSingle(new StreamFragmentUpdateRequestSO
		{
			StreamId = ((base.Input.StreamPath != null) ? base.Input.StreamPath.StreamId.AsExtendedGuid : ExtendedGuid.Nil),
			Scope = ((base.Input.StreamPath != null) ? base.Input.StreamPath.ToString() : null),
			SessionId = base.Input.SessionId,
			StreamRange = base.Input.StreamRange,
			Data = base.Input.Data,
			UseExpectedFinalLength = base.Input.ExpectedFinalLength.HasValue,
			ExpectedFinalLength = (base.Input.ExpectedFinalLength.HasValue ? base.Input.ExpectedFinalLength.Value : 0),
			IsDiffGram = base.Input.IsDiffGram,
			CoherencyToken = base.Input.CoherencyToken
		});
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new StreamFragmentUpdateResponseSO
		{
			StreamLengthSoFar = base.Output.StreamLengthSoFar
		});
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType input = new InputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 51)
			{
				StreamFragmentUpdateRequestSO streamFragmentUpdateRequestSO = parser.Current<StreamFragmentUpdateRequestSO>();
				InputType inputType = new InputType();
				inputType.StreamPath = new StreamPath(streamFragmentUpdateRequestSO.Scope);
				inputType.SessionId = streamFragmentUpdateRequestSO.SessionId;
				inputType.StreamRange = streamFragmentUpdateRequestSO.StreamRange;
				inputType.Data = streamFragmentUpdateRequestSO.Data;
				inputType.ExpectedFinalLength = (streamFragmentUpdateRequestSO.UseExpectedFinalLength ? new ulong?(streamFragmentUpdateRequestSO.ExpectedFinalLength) : ((ulong?)null));
				inputType.IsDiffGram = streamFragmentUpdateRequestSO.IsDiffGram;
				inputType.CoherencyToken = streamFragmentUpdateRequestSO.CoherencyToken;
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
			if (typeIdOfCurrent == 52)
			{
				StreamFragmentUpdateResponseSO streamFragmentUpdateResponseSO = parser.Current<StreamFragmentUpdateResponseSO>();
				outputType.StreamLengthSoFar = streamFragmentUpdateResponseSO.StreamLengthSoFar;
			}
		}
		base.Output = outputType;
	}

	public override RequestSpecificTelemetry GetRequestSpecificTelemetry()
	{
		return new Telemetry(this);
	}
}
