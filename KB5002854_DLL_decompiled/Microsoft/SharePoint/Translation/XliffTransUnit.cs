using System;
using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal sealed class XliffTransUnit : XliffElement
{
	internal const string IdXmlName = "id";

	internal const string TransUnitXmlName = "trans-unit";

	private const string FieldTitleNoteName = "fieldTitle";

	internal string Id { get; private set; }

	internal XliffDataType DataType { get; private set; }

	internal XliffSource SourceElement { get; private set; }

	internal XliffTarget TargetElement { get; private set; }

	internal string FieldTitle { get; private set; }

	internal XliffBody Parent { get; private set; }

	internal XliffTransUnit()
	{
	}

	internal XliffTransUnit(string id, XliffDataType dataType, XliffSource sourceElement, XliffTarget targetElement, string fieldTitle)
	{
		CommonUtilities.ConfirmNotNull((object)sourceElement, "sourceElement");
		if (string.IsNullOrWhiteSpace(id))
		{
			throw new ArgumentOutOfRangeException("id");
		}
		Id = id;
		DataType = dataType;
		SourceElement = sourceElement;
		TargetElement = targetElement;
		FieldTitle = fieldTitle;
	}

	internal sealed override void Deserialize(XmlNode node, XmlNamespaceManager nsmgr)
	{
		CommonUtilities.ConfirmNotNull((object)node, "node");
		CommonUtilities.ConfirmNotNull((object)nsmgr, "nsmgr");
		foreach (XmlAttribute attribute in node.Attributes)
		{
			if (attribute.LocalName == "id")
			{
				Id = attribute.Value;
			}
			else if (attribute.LocalName == "datatype")
			{
				DataType = XliffElement.GetDataTypeEnumFromXml(attribute.Value);
			}
		}
		XmlNodeList xmlNodeList = node.SelectNodes("xliff:source", nsmgr);
		if (xmlNodeList.Count != 1)
		{
			throw new XmlException();
		}
		SourceElement = new XliffSource();
		SourceElement.Deserialize(xmlNodeList[0], nsmgr);
		xmlNodeList = node.SelectNodes("xliff:target", nsmgr);
		if (xmlNodeList.Count > 1)
		{
			throw new XmlException();
		}
		if (xmlNodeList.Count == 1)
		{
			TargetElement = new XliffTarget();
			TargetElement.Deserialize(xmlNodeList[0], nsmgr);
		}
		xmlNodeList = node.SelectNodes("xliff:note", nsmgr);
		foreach (XmlNode item in xmlNodeList)
		{
			if (string.IsNullOrEmpty(item.InnerText))
			{
				continue;
			}
			char[] separator = new char[1] { '=' };
			string[] array = item.InnerText.Split(separator);
			if (array.Length == 2)
			{
				string text = array[0];
				string fieldTitle = array[1];
				if (text == "fieldTitle")
				{
					FieldTitle = fieldTitle;
					break;
				}
			}
		}
	}

	internal sealed override void Serialize(XmlWriter writer, XliffElement parent)
	{
		Serialize(writer, parent);
	}

	internal void Serialize(XmlWriter writer, XliffBody parent)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		CommonUtilities.ConfirmNotNull((object)parent, "parent");
		Parent = parent;
		EnsureValidForExport();
		writer.WriteStartElement("trans-unit");
		writer.WriteAttributeString("id", Id);
		if (DataType != XliffDataType.None && DataType != XliffDataType.Unknown)
		{
			writer.WriteAttributeString("datatype", XliffElement.GetDataTypeXmlFromEnum(DataType));
		}
		SourceElement.Serialize(writer, this);
		if (TargetElement != null)
		{
			TargetElement.Serialize(writer, this);
		}
		if (!string.IsNullOrWhiteSpace(FieldTitle))
		{
			writer.WriteElementString("note", "fieldTitle=" + FieldTitle);
		}
		writer.WriteEndElement();
	}

	internal sealed override void EnsureValidForExport()
	{
		if (string.IsNullOrWhiteSpace(Id))
		{
			throw new InvalidOperationException();
		}
		if (SourceElement == null)
		{
			throw new InvalidOperationException();
		}
		SourceElement.EnsureValidForExport();
		if (TargetElement != null)
		{
			TargetElement.EnsureValidForExport();
		}
	}

	internal sealed override bool IsImportable()
	{
		if (string.IsNullOrWhiteSpace(Id))
		{
			return false;
		}
		if (SourceElement == null || !SourceElement.IsImportable())
		{
			return false;
		}
		if (TargetElement != null && !TargetElement.IsImportable())
		{
			return false;
		}
		return true;
	}
}
