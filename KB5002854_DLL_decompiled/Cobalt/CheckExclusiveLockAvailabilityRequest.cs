using System;
using System.Xml;
using Cobalt.Base;
using Cobalt.Serialization;
using Cobalt.SerializationElements.RequestBatchTelemetry;

namespace Cobalt;

[FssHttpSerializable("ExclusiveLock", "CheckLockAvailability")]
[Request(RequestCategory.Coauth)]
[RequestSupportsCProtocol]
public class CheckExclusiveLockAvailabilityRequest : RequestBase<CheckExclusiveLockAvailabilityRequest.InputType, CheckExclusiveLockAvailabilityRequest.OutputType>, IRequestFssHttpSerialization
{
	public class Telemetry : RequestSpecificTelemetry
	{
		public LockId ExclusiveLockId { get; private set; }

		public Telemetry(CheckExclusiveLockAvailabilityRequest request)
		{
			ExclusiveLockId = request.Input.ExclusiveLockId;
		}

		public static Telemetry Deserialize(SerializationReader reader)
		{
			RequestWithExclusiveLockIdTelemetryElement element = RequestWithExclusiveLockIdTelemetryElement.Deserialize(reader);
			return new Telemetry(element);
		}

		public override void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
		{
			writer.Write(new RequestWithExclusiveLockIdTelemetryElement
			{
				ExclusiveLockId = ExclusiveLockId
			}, idOfRootElement);
		}

		protected Telemetry(RequestWithExclusiveLockIdTelemetryElement element)
		{
			ExclusiveLockId = element.ExclusiveLockId;
		}

		public override object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("ExclusiveLockId", ExclusiveLockId);
			return diagnosticDumpTable;
		}
	}

	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 5u);

		public LockId ExclusiveLockId { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			CheckExclusiveLockAvailabilityRequest checkExclusiveLockAvailabilityRequest = requestBatch.CreateRequest<CheckExclusiveLockAvailabilityRequest>();
			checkExclusiveLockAvailabilityRequest.Input = this;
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
			num = checked(num + LockId.GetBinarySerializedSize(ExclusiveLockId));
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			LockId.WriteToBinary(binarySerializationWriter.BinaryWriter, ExclusiveLockId);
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
					ExclusiveLockId = LockId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			ExclusiveLockId = source.ExclusiveLockId;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 5u);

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

	public override RequestKind Kind => RequestKind.CheckExclusiveLockAvailabilityRequest;

	public override bool FailOnFileNotFound => true;

	public override RequestSpecificTelemetry GetRequestSpecificTelemetry()
	{
		return new Telemetry(this);
	}

	public void SerializeRequestInputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		xmlAttributeCache.SetAttribute("ExclusiveLockID", base.Input.ExclusiveLockId);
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
			ExclusiveLockId = xmlAttributeCache.AttributeAsLockId("ExclusiveLockID")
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
