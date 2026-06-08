using System;
using System.Xml;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.SerializationElements.RequestBatchTelemetry;

namespace Cobalt;

[FssHttpSerializable("ExclusiveLock", "ConvertToSchemaJoinCoauth")]
[Request(RequestCategory.Coauth)]
[RequestSupportsCProtocol]
public class ConvertExclusiveLockWithCoauthTransitionRequest : RequestBase<ConvertExclusiveLockWithCoauthTransitionRequest.InputType, ConvertExclusiveLockWithCoauthTransitionRequest.OutputType>, IRequestFssHttpSerialization
{
	public class Telemetry : RequestSpecificTelemetry
	{
		public LockId ExclusiveLockId { get; private set; }

		public ArrayGuid ClientId { get; private set; }

		public CoauthStatusType CoauthStatus { get; private set; }

		public Telemetry(ConvertExclusiveLockWithCoauthTransitionRequest request)
		{
			ExclusiveLockId = request.Input.ExclusiveLockId;
			ClientId = request.Input.ClientId;
			if (request.Output != null)
			{
				CoauthStatus = request.Output.CoauthStatus;
			}
		}

		public static Telemetry Deserialize(SerializationReader reader)
		{
			ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement element = ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement.Deserialize(reader);
			return new Telemetry(element);
		}

		public override void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
		{
			writer.Write(new ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement
			{
				ExclusiveLockId = ExclusiveLockId,
				ClientId = ClientId,
				CoauthStatus = CoauthStatus
			}, idOfRootElement);
		}

		protected Telemetry(ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement element)
		{
			ExclusiveLockId = element.ExclusiveLockId;
			ClientId = element.ClientId;
			CoauthStatus = element.CoauthStatus;
		}

		public override object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("ExclusiveLockId", ExclusiveLockId);
			diagnosticDumpTable.AddRow("ClientId", ClientId);
			diagnosticDumpTable.AddRow("CoauthStatus", CoauthStatus);
			return diagnosticDumpTable;
		}
	}

	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 11u);

		public LockId ExclusiveLockId { get; set; }

		public ArrayGuid ClientId { get; set; }

		public LockId SchemaLockId { get; set; }

		public uint Timeout { get; set; }

		public bool DoNotAddToEditorsTable { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			ConvertExclusiveLockWithCoauthTransitionRequest convertExclusiveLockWithCoauthTransitionRequest = requestBatch.CreateRequest<ConvertExclusiveLockWithCoauthTransitionRequest>();
			convertExclusiveLockWithCoauthTransitionRequest.Input = this;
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
				num += LockId.GetBinarySerializedSize(ExclusiveLockId);
				num += ArrayGuid.GetBinarySerializedSize(ClientId);
				num += LockId.GetBinarySerializedSize(SchemaLockId);
				num += UInt32BinarySerializer.GetBinarySerializedSize(Timeout);
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				LockId.WriteToBinary(binarySerializationWriter.BinaryWriter, ExclusiveLockId);
				ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, ClientId);
				LockId.WriteToBinary(binarySerializationWriter.BinaryWriter, SchemaLockId);
				UInt32BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Timeout);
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
							SchemaLockId = LockId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							if (binaryItemGroupReader.MoreItems)
							{
								Timeout = UInt32BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								if (binaryItemGroupReader.MoreItems)
								{
									byte b = binaryItemGroupReader.BinaryReader.ReadByte();
									DoNotAddToEditorsTable = (b & 1) > 0;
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
			SchemaLockId = source.SchemaLockId;
			Timeout = source.Timeout;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 11u);

		public CoauthStatusType CoauthStatus { get; set; }

		public ArrayGuid TransitionId { get; set; }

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
				num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)CoauthStatus));
				num += ArrayGuid.GetBinarySerializedSize(TransitionId);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
			}
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)CoauthStatus);
			ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, TransitionId);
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
					CoauthStatus = (CoauthStatusType)checked((uint)num);
					if (binaryItemGroupReader.MoreItems)
					{
						TransitionId = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			CoauthStatus = source.CoauthStatus;
			TransitionId = source.TransitionId;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.ConvertExclusiveLockWithCoauthTransitionRequest;

	public override bool FailOnFileNotFound => false;

	public override RequestSpecificTelemetry GetRequestSpecificTelemetry()
	{
		return new Telemetry(this);
	}

	public void SerializeRequestInputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		xmlAttributeCache.SetAttribute("ClientID", base.Input.ClientId);
		xmlAttributeCache.SetAttribute("ExclusiveLockID", base.Input.ExclusiveLockId);
		xmlAttributeCache.SetAttribute("Timeout", base.Input.Timeout);
		xmlAttributeCache.SetAttribute("SchemaLockID", base.Input.SchemaLockId);
		xmlAttributeCache.SetAttribute("DoNotAddToEditorsTable", base.Input.DoNotAddToEditorsTable);
	}

	public void SerializeRequestInputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void SerializeRequestOutputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		xmlAttributeCache.SetAttribute("CoauthStatus", base.Output.CoauthStatus.ToString());
		xmlAttributeCache.SetAttribute("TransitionID", base.Output.TransitionId);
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
			ExclusiveLockId = xmlAttributeCache.AttributeAsLockId("ExclusiveLockID"),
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
			CoauthStatus = FssHttpProtocol.CoauthStatusTypeFromString(xmlAttributeCache.AttributeAsString("CoauthStatus")),
			TransitionId = xmlAttributeCache.AttributeAsGuid("TransitionID")
		};
	}

	public void DeserializeRequestOutputFromFssHttp(XmlReader xmlReader)
	{
	}
}
