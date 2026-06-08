using System;
using System.Xml;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[FssHttpSerializable("EditorsTable", "UpdateEditorMetadata")]
[Request(RequestCategory.EditorsTable)]
[RequestSupportsCProtocol]
public class UpdateEditorMetadataRequest : RequestBase<UpdateEditorMetadataRequest.InputType, UpdateEditorMetadataRequest.OutputType>, IRequestFssHttpSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 58u);

		public ArrayGuid ClientId { get; set; }

		public string Key { get; set; }

		public Atom Value { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			UpdateEditorMetadataRequest updateEditorMetadataRequest = requestBatch.CreateRequest<UpdateEditorMetadataRequest>();
			updateEditorMetadataRequest.Input = this;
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
				num += ArrayGuid.GetBinarySerializedSize(ClientId);
				num += StringBinarySerializer.GetBinarySerializedSize(Key);
				num += Atom.GetBinarySerializedSize(Value);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, ClientId);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Key);
				Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, Value);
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
						Key = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							Value = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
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
			Key = ((source.Key != null) ? ((string)source.Key.Clone()) : null);
			Value = ((source.Value != null) ? ((Atom)source.Value.Clone()) : null);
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 58u);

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

	public override RequestKind Kind => RequestKind.UpdateEditorMetadataRequest;

	public override bool FailOnFileNotFound => true;

	public void SerializeRequestInputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		xmlAttributeCache.SetAttribute("ClientID", base.Input.ClientId);
		xmlAttributeCache.SetAttribute("Key", base.Input.Key);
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
			ClientId = xmlAttributeCache.AttributeAsGuid("ClientID"),
			Key = xmlAttributeCache.AttributeAsString("Key")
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
