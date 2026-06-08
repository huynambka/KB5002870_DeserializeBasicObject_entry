using System;
using System.Xml;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.SerializationElements.RequestBatchTelemetry;

namespace Cobalt;

[FssHttpSerializable("Coauth", "RefreshCoauthoring")]
[Request(RequestCategory.Coauth)]
[RequestSupportsCProtocol]
public class RefreshCoauthoringSessionRequest : RequestBase<RefreshCoauthoringSessionRequest.InputType, RefreshCoauthoringSessionRequest.OutputType>, IRequestFssHttpSerialization
{
	public class Telemetry : RequestSpecificTelemetry
	{
		public ArrayGuid ClientId { get; private set; }

		public LockType LockType { get; private set; }

		public CoauthStatusType CoauthStatus { get; private set; }

		public ExclusiveLockReturnReasonType ExclusiveLockReturnReason { get; private set; }

		public Telemetry(RefreshCoauthoringSessionRequest request)
		{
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
			RefreshCoauthoringSessionRequestTelemetryElement element = RefreshCoauthoringSessionRequestTelemetryElement.Deserialize(reader);
			return new Telemetry(element);
		}

		public override void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
		{
			writer.Write(new RefreshCoauthoringSessionRequestTelemetryElement
			{
				ClientId = ClientId,
				LockType = LockType,
				CoauthStatus = CoauthStatus,
				ExclusiveLockReturnReason = ExclusiveLockReturnReason
			}, idOfRootElement);
		}

		protected Telemetry(RefreshCoauthoringSessionRequestTelemetryElement element)
		{
			ClientId = element.ClientId;
			LockType = element.LockType;
			CoauthStatus = element.CoauthStatus;
			ExclusiveLockReturnReason = element.ExclusiveLockReturnReason;
		}

		public override object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 41u);

		public ArrayGuid ClientId { get; set; }

		public uint Timeout { get; set; }

		public LockId SchemaLockId { get; set; }

		public bool DoNotAddToEditorsTable { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			RefreshCoauthoringSessionRequest refreshCoauthoringSessionRequest = requestBatch.CreateRequest<RefreshCoauthoringSessionRequest>();
			refreshCoauthoringSessionRequest.Input = this;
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
				b = (byte)(b | (DoNotAddToEditorsTable ? 1 : 0));
				ulong num = 0uL;
				num += ArrayGuid.GetBinarySerializedSize(ClientId);
				num += UInt32BinarySerializer.GetBinarySerializedSize(Timeout);
				num += LockId.GetBinarySerializedSize(SchemaLockId);
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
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
								DoNotAddToEditorsTable = (b & 1) > 0;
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
			ClientId = source.ClientId;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 41u);

		public LockType Lock { get; set; }

		public CoauthStatusType CoauthStatus { get; set; }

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
				num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)ExclusiveLockReturnReason));
				binarySerializationWriter.WriteBeginItemGroup(0, num);
			}
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)Lock);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)CoauthStatus);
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
							ulong num3 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							ExclusiveLockReturnReason = (ExclusiveLockReturnReasonType)checked((uint)num3);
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
			ExclusiveLockReturnReason = source.ExclusiveLockReturnReason;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.RefreshCoauthoringSessionRequest;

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
		xmlAttributeCache.SetAttribute("DoNotAddToEditorsTable", base.Input.DoNotAddToEditorsTable);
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
	}

	public void SerializeRequestOutputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void DeserializeRequestInputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		base.Input = new InputType
		{
			ClientId = xmlAttributeCache.AttributeAsGuid("ClientID", ArrayGuid.Empty),
			DoNotAddToEditorsTable = xmlAttributeCache.AttributeAsBool("DoNotAddToEditorsTable", false),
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
			ExclusiveLockReturnReason = FssHttpProtocol.ExclusiveLockReturnReasonTypeFromString(xmlAttributeCache.AttributeAsString("ExclusiveLockReturnReason", "None"))
		};
	}

	public void DeserializeRequestOutputFromFssHttp(XmlReader xmlReader)
	{
	}
}
