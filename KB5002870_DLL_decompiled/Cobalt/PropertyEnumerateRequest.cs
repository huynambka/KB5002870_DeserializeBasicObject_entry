using System;
using System.Collections.Generic;
using System.Xml;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[FssHttpSerializable("Properties", "PropertyEnumerate")]
[Request(RequestCategory.Properties)]
[RequestSupportsCProtocol]
public class PropertyEnumerateRequest : RequestBase<PropertyEnumerateRequest.InputType, PropertyEnumerateRequest.OutputType>, IRequestFssHttpSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 32u);

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			PropertyEnumerateRequest propertyEnumerateRequest = requestBatch.CreateRequest<PropertyEnumerateRequest>();
			propertyEnumerateRequest.Input = this;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 32u);

		public HashSet<string> PropertyIds { get; set; }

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
				if (PropertyIds != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((uint)PropertyIds.Count);
					foreach (string propertyId in PropertyIds)
					{
						num += StringBinarySerializer.GetBinarySerializedSize(propertyId);
					}
				}
				else
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
				}
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				if (PropertyIds != null)
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)PropertyIds.Count);
					foreach (string propertyId2 in PropertyIds)
					{
						StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, propertyId2);
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
				}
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
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					HashSet<string> hashSet = new HashSet<string>();
					for (ulong num2 = 0uL; num2 < num; num2 = checked(num2 + 1))
					{
						string item = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						hashSet.Add(item);
					}
					PropertyIds = hashSet;
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			PropertyIds = new HashSet<string>(source.PropertyIds);
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.PropertyEnumerateRequest;

	public override bool FailOnFileNotFound => true;

	public void SerializeRequestInputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
	}

	public void SerializeRequestInputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void SerializeRequestOutputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
	}

	public void SerializeRequestOutputToFssHttp(XmlWriter xmlWriter)
	{
		xmlWriter.WriteStartElement("PropertyIds");
		foreach (string propertyId in base.Output.PropertyIds)
		{
			xmlWriter.WriteStartElement("PropertyId");
			xmlWriter.WriteAttributeString("id", propertyId);
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	public void DeserializeRequestInputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
	}

	public void DeserializeRequestInputFromFssHttp(XmlReader xmlReader)
	{
	}

	public void DeserializeRequestOutputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
	}

	public void DeserializeRequestOutputFromFssHttp(XmlReader xmlReader)
	{
		HashSet<string> hashSet = new HashSet<string>();
		XmlReaderIterator xmlReaderIterator = new XmlReaderIterator(xmlReader);
		if (xmlReaderIterator.GoFirstChild())
		{
			do
			{
				if (!xmlReaderIterator.IsElement("PropertyIds") || !xmlReaderIterator.GoFirstChild())
				{
					continue;
				}
				do
				{
					if (xmlReaderIterator.IsElement("PropertyId"))
					{
						hashSet.Add(xmlReaderIterator.GetElementAttributes().AttributeAsString("id"));
					}
				}
				while (xmlReaderIterator.GoNextChildOrPop());
			}
			while (xmlReaderIterator.GoNextChildOrPop());
		}
		base.Output = new OutputType
		{
			PropertyIds = hashSet
		};
	}
}
