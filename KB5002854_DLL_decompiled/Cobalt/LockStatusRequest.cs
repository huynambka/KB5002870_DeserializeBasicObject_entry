using System;
using System.Xml;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[FssHttpSerializable("LockStatus", null)]
[Request(RequestCategory.Coauth)]
[RequestSupportsCProtocol]
public class LockStatusRequest : RequestBase<LockStatusRequest.InputType, LockStatusRequest.OutputType>, IRequestFssHttpSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 29u);

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			LockStatusRequest lockStatusRequest = requestBatch.CreateRequest<LockStatusRequest>();
			lockStatusRequest.Input = this;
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

		public InputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			nextReader.SkipRemainingItemGroups();
		}

		protected InputType(InputType source)
			: base(source)
		{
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 29u);

		public LockType LockType { get; set; }

		public LockId LockId { get; set; }

		public string LockedBy { get; set; }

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
				num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)LockType));
				num += LockId.GetBinarySerializedSize(LockId);
				num += StringBinarySerializer.GetBinarySerializedSize(LockedBy);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
			}
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)LockType);
			LockId.WriteToBinary(binarySerializationWriter.BinaryWriter, LockId);
			StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, LockedBy);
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
					LockType = (LockType)checked((uint)num);
					if (binaryItemGroupReader.MoreItems)
					{
						LockId = LockId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							LockedBy = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			LockType = source.LockType;
			LockId = source.LockId;
			LockedBy = ((source.LockedBy != null) ? ((string)source.LockedBy.Clone()) : null);
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.LockStatusRequest;

	public override bool FailOnFileNotFound => true;

	public void SerializeRequestInputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
	}

	public void SerializeRequestInputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void SerializeRequestOutputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		switch (base.Output.LockType)
		{
		case LockType.None:
			xmlAttributeCache.SetAttribute("LockType", 0);
			break;
		case LockType.SchemaLock:
			xmlAttributeCache.SetAttribute("LockType", 1);
			break;
		case LockType.ExclusiveLock:
			xmlAttributeCache.SetAttribute("LockType", 2);
			break;
		default:
			throw new MissingCodeException();
		}
		xmlAttributeCache.SetAttribute("LockID", base.Output.LockId.ToString());
		if (!string.IsNullOrEmpty(base.Output.LockedBy))
		{
			xmlAttributeCache.SetAttribute("LockedBy", base.Output.LockedBy);
		}
	}

	public void SerializeRequestOutputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void DeserializeRequestInputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		base.Input = new InputType();
	}

	public void DeserializeRequestInputFromFssHttp(XmlReader xmlReader)
	{
	}

	public void DeserializeRequestOutputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		base.Output = new OutputType
		{
			LockId = xmlAttributeCache.AttributeAsLockId("LockID", LockId.EmptyGuid)
		};
		switch (xmlAttributeCache.AttributeAsInt("LockType"))
		{
		case 0:
			base.Output.LockType = LockType.None;
			break;
		case 1:
			base.Output.LockType = LockType.SchemaLock;
			break;
		case 2:
			base.Output.LockType = LockType.ExclusiveLock;
			break;
		default:
			base.Output.LockType = LockType.Unknown;
			break;
		}
		if (xmlAttributeCache.HasAttribute("LockedBy"))
		{
			base.Output.LockedBy = xmlAttributeCache.AttributeAsString("LockedBy");
		}
	}

	public void DeserializeRequestOutputFromFssHttp(XmlReader xmlReader)
	{
	}
}
