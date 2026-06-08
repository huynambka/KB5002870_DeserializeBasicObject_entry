using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Xml;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt;

[FssHttpSerializable("EditorsTable", "EnumerateEditorsRequest")]
[Request(RequestCategory.EditorsTable)]
[RequestSupportsCProtocol]
public class EnumerateEditorsRequest : RequestBase<EnumerateEditorsRequest.InputType, EnumerateEditorsRequest.OutputType>, IRequestFssHttpSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 15u);

		public Atom ChangeToken { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			EnumerateEditorsRequest enumerateEditorsRequest = requestBatch.CreateRequest<EnumerateEditorsRequest>();
			enumerateEditorsRequest.Input = this;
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
			num = checked(num + Atom.GetBinarySerializedSize(ChangeToken));
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, ChangeToken);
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
					ChangeToken = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			ChangeToken = ((source.ChangeToken != null) ? ((Atom)source.ChangeToken.Clone()) : null);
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 15u);

		public List<EditorsTableEntryNew> Editors { get; set; }

		public Atom UpdatedChangeToken { get; set; }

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
			num = checked(num + Atom.GetBinarySerializedSize(UpdatedChangeToken));
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, UpdatedChangeToken);
			writer.WriteBeginElement(2);
			if (Editors != null)
			{
				foreach (EditorsTableEntryNew editor in Editors)
				{
					editor?.Serialize(writer, 1, 0);
				}
			}
			writer.WriteEndElement();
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
					UpdatedChangeToken = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
				binaryItemGroupReader.EnsureFinished();
			}
			Editors = new List<EditorsTableEntryNew>();
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				int elementId = serializationReader.ElementId;
				if (elementId != 2)
				{
					continue;
				}
				List<EditorsTableEntryNew> list = new List<EditorsTableEntryNew>();
				serializationReader.SkipRemainingItemGroups();
				SerializationReader serializationReader2;
				while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
				{
					if (serializationReader2.ElementId == 1)
					{
						EditorsTableEntryNew item = EditorsTableEntryNew.Deserialize((BinarySerializationReader)serializationReader2);
						list.Add(item);
					}
				}
				Editors = list;
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			Editors = source.Editors.ToList();
			UpdatedChangeToken = ((source.UpdatedChangeToken != null) ? ((Atom)source.UpdatedChangeToken.Clone()) : null);
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.EnumerateEditorsRequest;

	public override bool FailOnFileNotFound => true;

	public void SerializeRequestInputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		xmlAttributeCache.SetAttribute("ChangeToken", base.Input.ChangeToken);
	}

	public void SerializeRequestInputToFssHttp(XmlWriter xmlWriter)
	{
	}

	public void SerializeRequestOutputToFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		xmlAttributeCache.SetAttribute("ChangeToken", base.Output.UpdatedChangeToken);
	}

	public void SerializeRequestOutputToFssHttp(XmlWriter xmlWriter)
	{
		if (base.Output.Editors == null)
		{
			return;
		}
		xmlWriter.WriteStartElement("Editors");
		foreach (EditorsTableEntryNew editor in base.Output.Editors)
		{
			xmlWriter.WriteStartElement("Editor");
			xmlWriter.WriteAttributeString("Timeout", editor.DtTimeout.ToFileTimeUtc().ToString());
			xmlWriter.WriteAttributeString("ClientId", editor.ClientId.ToString("B"));
			xmlWriter.WriteAttributeString("UserName", editor.UserName);
			xmlWriter.WriteAttributeString("UserLogin", editor.UserLogin);
			xmlWriter.WriteAttributeString("SipAddress", editor.SipAddress);
			xmlWriter.WriteAttributeString("EmailAddress", editor.EmailAddress);
			xmlWriter.WriteAttributeString("HasEditPermission", editor.HasEditPermission.ToString());
			xmlWriter.WriteStartElement("Properties");
			foreach (KeyValuePair<string, PropertyValue> item in (IEnumerable<KeyValuePair<string, PropertyValue>>)(((object)editor.Properties) ?? ((object)Enumerable.Empty<KeyValuePair<string, PropertyValue>>())))
			{
				Property property = new Property(item.Key, item.Value);
				property.WriteToXml(xmlWriter);
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
		}
		xmlWriter.WriteEndElement();
	}

	public void DeserializeRequestInputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		base.Input = new InputType
		{
			ChangeToken = xmlAttributeCache.AttributeAsAtom("ChangeToken", Atom.Empty)
		};
	}

	public void DeserializeRequestInputFromFssHttp(XmlReader xmlReader)
	{
	}

	public void DeserializeRequestOutputFromFssHttp(XmlAttributeCache xmlAttributeCache)
	{
		base.Output = new OutputType
		{
			UpdatedChangeToken = xmlAttributeCache.AttributeAsAtom("ChangeToken", Atom.Empty)
		};
	}

	public void DeserializeRequestOutputFromFssHttp(XmlReader xmlReader)
	{
		List<EditorsTableEntryNew> list = null;
		XmlReaderIterator xmlReaderIterator = new XmlReaderIterator(xmlReader);
		if (xmlReaderIterator.GoFirstChild())
		{
			do
			{
				if (!xmlReaderIterator.IsElement("Editors"))
				{
					continue;
				}
				list = new List<EditorsTableEntryNew>();
				if (!xmlReaderIterator.GoFirstChild())
				{
					continue;
				}
				do
				{
					if (!xmlReaderIterator.IsElement("Editor"))
					{
						continue;
					}
					ArrayGuid result = ArrayGuid.Empty;
					string text = xmlReaderIterator.GetElementAttributes().AttributeAsString("ClientId", null, nullIfNotFound: true);
					if (!string.IsNullOrEmpty(text))
					{
						ArrayGuid.TryParse(text, out result);
					}
					DateTime dtTimeout = xmlReaderIterator.GetElementAttributes().AttributeAsDateTime("Timeout", expectedFileTimeUtc: true);
					string userName = xmlReaderIterator.GetElementAttributes().AttributeAsString("UserName", null, nullIfNotFound: true);
					string userLogin = xmlReaderIterator.GetElementAttributes().AttributeAsString("UserLogin", null, nullIfNotFound: true);
					string sipAddress = xmlReaderIterator.GetElementAttributes().AttributeAsString("SipAddress", null, nullIfNotFound: true);
					string emailAddress = xmlReaderIterator.GetElementAttributes().AttributeAsString("EmailAddress", null, nullIfNotFound: true);
					bool hasEditPermission = xmlReaderIterator.GetElementAttributes().AttributeAsBool("HasEditPermission");
					Builder<string, PropertyValue> val = ImmutableDictionary.CreateBuilder<string, PropertyValue>();
					if (xmlReaderIterator.GoFirstChild())
					{
						do
						{
							if (!xmlReaderIterator.IsElement("Properties") || !xmlReaderIterator.GoFirstChild())
							{
								continue;
							}
							do
							{
								if (xmlReaderIterator.IsElement("Property"))
								{
									Property property = Property.LoadFromXml(xmlReaderIterator.Reader);
									val[property.Id] = property.Value;
								}
							}
							while (xmlReaderIterator.GoNextChildOrPop());
						}
						while (xmlReaderIterator.GoNextChildOrPop());
					}
					EditorsTableEntryNew item = new EditorsTableEntryNew(dtTimeout, result, userName, userLogin, sipAddress, emailAddress, hasEditPermission, val.ToImmutable());
					list.Add(item);
				}
				while (xmlReaderIterator.GoNextChildOrPop());
			}
			while (xmlReaderIterator.GoNextChildOrPop());
		}
		base.Output = new OutputType
		{
			Editors = list,
			UpdatedChangeToken = ((base.Output != null) ? base.Output.UpdatedChangeToken : null)
		};
	}
}
