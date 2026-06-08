using System;
using System.Xml;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[FssHttpSerializable("FileOperation", "Rename")]
[Request(RequestCategory.FileOperation)]
[RequestSupportsCProtocol]
public class RenameFileRequest : RequestBase<RenameFileRequest.InputType, RenameFileRequest.OutputType>, IRequestFssHttpSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 48u);

		public string NewFilename { get; set; }

		public string DestinationFolderResourceId { get; set; }

		public LockId? LockId { get; set; }

		public ArrayGuid? OriginatorId { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			RenameFileRequest renameFileRequest = requestBatch.CreateRequest<RenameFileRequest>();
			renameFileRequest.Input = this;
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
				num += StringBinarySerializer.GetBinarySerializedSize(NewFilename);
				num += StringBinarySerializer.GetBinarySerializedSize(DestinationFolderResourceId);
				num++;
				if (LockId.HasValue)
				{
					num += Cobalt.Base.LockId.GetBinarySerializedSize(LockId.Value);
				}
				num++;
				if (OriginatorId.HasValue)
				{
					num += ArrayGuid.GetBinarySerializedSize(OriginatorId.Value);
				}
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, NewFilename);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, DestinationFolderResourceId);
				if (LockId.HasValue)
				{
					binarySerializationWriter.BinaryWriter.Write((byte)1);
					Cobalt.Base.LockId.WriteToBinary(binarySerializationWriter.BinaryWriter, LockId.Value);
				}
				else
				{
					binarySerializationWriter.BinaryWriter.Write((byte)0);
				}
				if (OriginatorId.HasValue)
				{
					binarySerializationWriter.BinaryWriter.Write((byte)1);
					ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, OriginatorId.Value);
				}
				else
				{
					binarySerializationWriter.BinaryWriter.Write((byte)0);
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
					NewFilename = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						DestinationFolderResourceId = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							if (binaryItemGroupReader.BinaryReader.ReadByte() > 0)
							{
								LockId = Cobalt.Base.LockId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							}
							if (binaryItemGroupReader.MoreItems && binaryItemGroupReader.BinaryReader.ReadByte() > 0)
							{
								OriginatorId = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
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
			NewFilename = ((source.NewFilename != null) ? ((string)source.NewFilename.Clone()) : null);
			DestinationFolderResourceId = ((source.DestinationFolderResourceId != null) ? ((string)source.DestinationFolderResourceId.Clone()) : null);
			LockId = source.LockId;
			OriginatorId = source.OriginatorId;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 48u);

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

	public override RequestKind Kind => RequestKind.RenameFileRequest;

	public override bool FailOnFileNotFound => true;

	public void SerializeRequestInputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		xmlAttributeCache.SetAttribute("NewFileName", base.Input.NewFilename);
		xmlAttributeCache.SetAttribute("DestinationFolderResourceId", base.Input.DestinationFolderResourceId);
		if (base.Input.LockId.HasValue)
		{
			xmlAttributeCache.SetAttribute("LockID", base.Input.LockId.ToString());
		}
		if (base.Input.OriginatorId.HasValue)
		{
			xmlAttributeCache.SetAttribute("OriginatorId", base.Input.OriginatorId.ToString());
		}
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
			NewFilename = xmlAttributeCache.AttributeAsString("NewFileName", null, nullIfNotFound: true),
			DestinationFolderResourceId = xmlAttributeCache.AttributeAsString("DestinationFolderResourceId", null, nullIfNotFound: true),
			OriginatorId = (xmlAttributeCache.HasAttribute("OriginatorId") ? new ArrayGuid?(xmlAttributeCache.AttributeAsGuid("OriginatorId")) : ((ArrayGuid?)null))
		};
		if (xmlAttributeCache.HasAttribute("ExclusiveLockID"))
		{
			base.Input.LockId = xmlAttributeCache.AttributeAsLockId("ExclusiveLockID");
		}
		if (xmlAttributeCache.HasAttribute("LockID"))
		{
			base.Input.LockId = xmlAttributeCache.AttributeAsLockId("LockID");
		}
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
