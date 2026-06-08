using System;
using System.Xml;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[FssHttpSerializable("AmIAlone", null)]
[Request(RequestCategory.CoauthExtensions)]
[RequestSupportsCProtocol]
public class AmIAloneRequest : RequestBase<AmIAloneRequest.InputType, AmIAloneRequest.OutputType>, IRequestFssHttpSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 3u);

		public ArrayGuid TransitionId { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			AmIAloneRequest amIAloneRequest = requestBatch.CreateRequest<AmIAloneRequest>();
			amIAloneRequest.Input = this;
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
			num = checked(num + ArrayGuid.GetBinarySerializedSize(TransitionId));
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, TransitionId);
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
					TransitionId = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			TransitionId = source.TransitionId;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 3u);

		public bool AmIAlone { get; set; }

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
			byte b = 0;
			checked
			{
				b = (byte)(b | (AmIAlone ? 1 : 0));
				ulong num = 0uL;
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				binarySerializationWriter.BinaryWriter.Write(b);
				writer.Finish();
			}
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
					byte b = binaryItemGroupReader.BinaryReader.ReadByte();
					AmIAlone = (b & 1) > 0;
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			AmIAlone = source.AmIAlone;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.AmIAloneRequest;

	public override bool FailOnFileNotFound => true;

	public void SerializeRequestInputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		xmlAttributeCache.SetAttribute("TransitionID", base.Input.TransitionId);
	}

	public void SerializeRequestInputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void SerializeRequestOutputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		xmlAttributeCache.SetAttribute("AmIAlone", base.Output.AmIAlone);
	}

	public void SerializeRequestOutputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void DeserializeRequestInputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		base.Input = new InputType
		{
			TransitionId = xmlAttributeCache.AttributeAsGuid("TransitionID")
		};
	}

	public void DeserializeRequestInputFromFssHttp(XmlReader xmlReader)
	{
	}

	public void DeserializeRequestOutputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		base.Output = new OutputType
		{
			AmIAlone = xmlAttributeCache.AttributeAsBool("AmIAlone")
		};
	}

	public void DeserializeRequestOutputFromFssHttp(XmlReader xmlReader)
	{
	}
}
