using System;
using System.Xml;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.SerializationElements.RequestBatchTelemetry;

namespace Cobalt;

[FssHttpSerializable("SchemaLock", "ConvertToExclusive")]
[Request(RequestCategory.Coauth)]
[RequestSupportsCProtocol]
public class ConvertSchemaLockToExclusiveLockRequest : RequestBase<ConvertSchemaLockToExclusiveLockRequest.InputType, ConvertSchemaLockToExclusiveLockRequest.OutputType>, IRequestFssHttpSerialization
{
	public class Telemetry : RequestSpecificTelemetry
	{
		public LockId ExclusiveLockId { get; private set; }

		public ArrayGuid ClientId { get; private set; }

		public Telemetry(ConvertSchemaLockToExclusiveLockRequest request)
		{
			ExclusiveLockId = request.Input.ExclusiveLockId;
			ClientId = request.Input.ClientId;
		}

		public static Telemetry Deserialize(SerializationReader reader)
		{
			ConvertSchemaLockToExclusiveLockRequestTelemetryElement element = ConvertSchemaLockToExclusiveLockRequestTelemetryElement.Deserialize(reader);
			return new Telemetry(element);
		}

		public override void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
		{
			writer.Write(new ConvertSchemaLockToExclusiveLockRequestTelemetryElement
			{
				ExclusiveLockId = ExclusiveLockId,
				ClientId = ClientId
			}, idOfRootElement);
		}

		protected Telemetry(ConvertSchemaLockToExclusiveLockRequestTelemetryElement element)
		{
			ExclusiveLockId = element.ExclusiveLockId;
			ClientId = element.ClientId;
		}

		public override object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("ExclusiveLockId", ExclusiveLockId);
			diagnosticDumpTable.AddRow("ClientId", ClientId);
			return diagnosticDumpTable;
		}
	}

	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 12u);

		public LockId ExclusiveLockId { get; set; }

		public ArrayGuid ClientId { get; set; }

		public bool ReleaseLockOnConversionFailure { get; set; }

		public uint Timeout { get; set; }

		public LockId SchemaLockId { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			ConvertSchemaLockToExclusiveLockRequest convertSchemaLockToExclusiveLockRequest = requestBatch.CreateRequest<ConvertSchemaLockToExclusiveLockRequest>();
			convertSchemaLockToExclusiveLockRequest.Input = this;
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
				b = (byte)(b | (ReleaseLockOnConversionFailure ? 1 : 0));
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
									ReleaseLockOnConversionFailure = (b & 1) > 0;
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
			ReleaseLockOnConversionFailure = source.ReleaseLockOnConversionFailure;
			Timeout = source.Timeout;
			SchemaLockId = source.SchemaLockId;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 12u);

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

	public override RequestKind Kind => RequestKind.ConvertSchemaLockToExclusiveLockRequest;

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
		xmlAttributeCache.SetAttribute("ExclusiveLockID", base.Input.ExclusiveLockId);
		xmlAttributeCache.SetAttribute("ReleaseLockOnConversionToExclusiveFailure", base.Input.ReleaseLockOnConversionFailure);
	}

	public void SerializeRequestInputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void SerializeRequestOutputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
	}

	public void SerializeRequestOutputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void DeserializeRequestInputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		base.Input = new InputType
		{
			ClientId = xmlAttributeCache.AttributeAsGuid("ClientID", ArrayGuid.Empty),
			ExclusiveLockId = xmlAttributeCache.AttributeAsLockId("ExclusiveLockID", LockId.EmptyGuid),
			ReleaseLockOnConversionFailure = xmlAttributeCache.AttributeAsBool("ReleaseLockOnConversionToExclusiveFailure"),
			SchemaLockId = xmlAttributeCache.AttributeAsLockId("SchemaLockID"),
			Timeout = xmlAttributeCache.AttributeAsUint("Timeout")
		};
	}

	public void DeserializeRequestInputFromFssHttp(XmlReader xmlReader)
	{
	}

	public void DeserializeRequestOutputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		base.Output = new OutputType();
	}

	public void DeserializeRequestOutputFromFssHttp(XmlReader xmlReader)
	{
	}
}
