using System;
using System.Xml;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.SerializationElements.RequestBatchTelemetry;

namespace Cobalt;

[FssHttpSerializable("Coauth", "JoinCoauthoring")]
[Request(RequestCategory.Coauth)]
[RequestSupportsCProtocol]
public class JoinCoauthoringRequest : RequestBase<JoinCoauthoringRequest.InputType, JoinCoauthoringRequest.OutputType>, IRequestFssHttpSerialization
{
	public class Telemetry : RequestSpecificTelemetry
	{
		public LockId ExclusiveLockId { get; private set; }

		public ArrayGuid ClientId { get; private set; }

		public LockType LockType { get; private set; }

		public CoauthStatusType CoauthStatus { get; private set; }

		public ExclusiveLockReturnReasonType ExclusiveLockReturnReason { get; private set; }

		public Telemetry(JoinCoauthoringRequest request)
		{
			ExclusiveLockId = request.Input.ExclusiveLockId;
			ClientId = request.Input.ClientId;
			if (request.Output != null)
			{
				LockType = request.Output.Lock;
				CoauthStatus = request.Output.CoauthStatus;
				ExclusiveLockReturnReason = request.Output.ExclusiveLockReturnReason;
			}
		}

		public static Telemetry Deserialize(SerializationReader reader)
		{
			JoinCoauthoringRequestTelemetryElement element = JoinCoauthoringRequestTelemetryElement.Deserialize(reader);
			return new Telemetry(element);
		}

		public override void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
		{
			writer.Write(new JoinCoauthoringRequestTelemetryElement
			{
				ExclusiveLockId = ExclusiveLockId,
				ClientId = ClientId,
				LockType = LockType,
				CoauthStatus = CoauthStatus,
				ExclusiveLockReturnReason = ExclusiveLockReturnReason
			}, idOfRootElement);
		}

		protected Telemetry(JoinCoauthoringRequestTelemetryElement element)
		{
			ExclusiveLockId = element.ExclusiveLockId;
			ClientId = element.ClientId;
			LockType = element.LockType;
			CoauthStatus = element.CoauthStatus;
			ExclusiveLockReturnReason = element.ExclusiveLockReturnReason;
		}

		public override object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("ExclusiveLockId", ExclusiveLockId);
			diagnosticDumpTable.AddRow("ClientId", ClientId);
			diagnosticDumpTable.AddRow("LockType", LockType);
			diagnosticDumpTable.AddRow("CoauthStatus", CoauthStatus);
			diagnosticDumpTable.AddRow("ExclusiveLockReturnReason", ExclusiveLockReturnReason);
			return diagnosticDumpTable;
		}
	}

	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 26u);

		public LockId ExclusiveLockId { get; set; }

		public ArrayGuid ClientId { get; set; }

		public bool AllowFallbackToExclusive { get; set; }

		public uint Timeout { get; set; }

		public LockId SchemaLockId { get; set; }

		public bool DoNotAddToEditorsTable { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			JoinCoauthoringRequest joinCoauthoringRequest = requestBatch.CreateRequest<JoinCoauthoringRequest>();
			joinCoauthoringRequest.Input = this;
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
				b = (byte)(b | (DoNotAddToEditorsTable ? 2 : 0));
				b = (byte)(b | (AllowFallbackToExclusive ? 1 : 0));
				ulong num = 0uL;
				num += LockId.GetBinarySerializedSize(ExclusiveLockId);
				num += ArrayGuid.GetBinarySerializedSize(ClientId);
				num += UInt32BinarySerializer.GetBinarySerializedSize(Timeout);
				num += LockId.GetBinarySerializedSize(SchemaLockId);
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				LockId.WriteToBinary(binarySerializationWriter.BinaryWriter, ExclusiveLockId);
				ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, ClientId);
				UInt32BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Timeout);
				LockId.WriteToBinary(binarySerializationWriter.BinaryWriter, SchemaLockId);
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
					ExclusiveLockId = LockId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						ClientId = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							Timeout = UInt32BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							if (binaryItemGroupReader.MoreItems)
							{
								SchemaLockId = LockId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								if (binaryItemGroupReader.MoreItems)
								{
									byte b = binaryItemGroupReader.BinaryReader.ReadByte();
									AllowFallbackToExclusive = (b & 1) > 0;
									DoNotAddToEditorsTable = (b & 2) > 0;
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
			ExclusiveLockId = source.ExclusiveLockId;
			ClientId = source.ClientId;
			AllowFallbackToExclusive = source.AllowFallbackToExclusive;
			Timeout = source.Timeout;
			SchemaLockId = source.SchemaLockId;
			DoNotAddToEditorsTable = source.DoNotAddToEditorsTable;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 26u);

		public LockType Lock { get; set; }

		public CoauthStatusType CoauthStatus { get; set; }

		public ArrayGuid TransitionId { get; set; }

		public ExclusiveLockReturnReasonType ExclusiveLockReturnReason { get; set; }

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
				num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)Lock));
				num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)CoauthStatus));
				num += ArrayGuid.GetBinarySerializedSize(TransitionId);
				num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)ExclusiveLockReturnReason));
				binarySerializationWriter.WriteBeginItemGroup(0, num);
			}
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)Lock);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)CoauthStatus);
			ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, TransitionId);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)ExclusiveLockReturnReason);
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
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					Lock = (LockType)checked((uint)num);
					if (binaryItemGroupReader.MoreItems)
					{
						ulong num2 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						CoauthStatus = (CoauthStatusType)checked((uint)num2);
						if (binaryItemGroupReader.MoreItems)
						{
							TransitionId = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							if (binaryItemGroupReader.MoreItems)
							{
								ulong num3 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								ExclusiveLockReturnReason = (ExclusiveLockReturnReasonType)checked((uint)num3);
							}
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			Lock = source.Lock;
			CoauthStatus = source.CoauthStatus;
			TransitionId = source.TransitionId;
			ExclusiveLockReturnReason = source.ExclusiveLockReturnReason;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.JoinCoauthoringRequest;

	public override bool FailOnFileNotFound => true;

	public override RequestSpecificTelemetry GetRequestSpecificTelemetry()
	{
		return new Telemetry(this);
	}

	public void SerializeRequestInputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		xmlAttributeCache.SetAttribute("ClientID", base.Input.ClientId);
		xmlAttributeCache.SetAttribute("SchemaLockID", base.Input.SchemaLockId);
		xmlAttributeCache.SetAttribute("Timeout", base.Input.Timeout);
		xmlAttributeCache.SetAttribute("AllowFallbackToExclusive", base.Input.AllowFallbackToExclusive);
		xmlAttributeCache.SetAttribute("DoNotAddToEditorsTable", base.Input.DoNotAddToEditorsTable);
		if (!base.Input.ExclusiveLockId.IsEmpty())
		{
			xmlAttributeCache.SetAttribute("ExclusiveLockID", base.Input.ExclusiveLockId);
		}
	}

	public void SerializeRequestInputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void SerializeRequestOutputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		xmlAttributeCache.SetAttribute("LockType", base.Output.Lock.ToString());
		xmlAttributeCache.SetAttribute("CoauthStatus", base.Output.CoauthStatus.ToString());
		if (base.Output.ExclusiveLockReturnReason != ExclusiveLockReturnReasonType.None)
		{
			xmlAttributeCache.SetAttribute("ExclusiveLockReturnReason", base.Output.ExclusiveLockReturnReason.ToString());
		}
		xmlAttributeCache.SetAttribute("TransitionID", base.Output.TransitionId);
	}

	public void SerializeRequestOutputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void DeserializeRequestInputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		base.Input = new InputType
		{
			AllowFallbackToExclusive = xmlAttributeCache.AttributeAsBool("AllowFallbackToExclusive", false),
			ClientId = xmlAttributeCache.AttributeAsGuid("ClientID", ArrayGuid.Empty),
			DoNotAddToEditorsTable = xmlAttributeCache.AttributeAsBool("DoNotAddToEditorsTable", false),
			ExclusiveLockId = xmlAttributeCache.AttributeAsLockId("ExclusiveLockID", LockId.EmptyGuid),
			SchemaLockId = xmlAttributeCache.AttributeAsLockId("SchemaLockID"),
			Timeout = xmlAttributeCache.AttributeAsUint("Timeout")
		};
	}

	public void DeserializeRequestInputFromFssHttp(XmlReader xmlReader)
	{
	}

	public void DeserializeRequestOutputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		base.Output = new OutputType
		{
			Lock = FssHttpProtocol.LockTypeFromString(xmlAttributeCache.AttributeAsString("LockType")),
			CoauthStatus = FssHttpProtocol.CoauthStatusTypeFromString(xmlAttributeCache.AttributeAsString("CoauthStatus")),
			TransitionId = xmlAttributeCache.AttributeAsGuid("TransitionID"),
			ExclusiveLockReturnReason = FssHttpProtocol.ExclusiveLockReturnReasonTypeFromString(xmlAttributeCache.AttributeAsString("ExclusiveLockReturnReason", "None"))
		};
	}

	public void DeserializeRequestOutputFromFssHttp(XmlReader xmlReader)
	{
	}
}
