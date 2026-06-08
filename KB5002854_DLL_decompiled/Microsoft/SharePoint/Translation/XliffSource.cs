using System;
using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal sealed class XliffSource : XliffTransUnitSubElement
{
	internal const string SourceXmlName = "source";

	internal string Content { get; private set; }

	internal XliffSource()
	{
	}

	internal XliffSource(string content)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(content, "content");
		Content = content;
	}

	internal sealed override void Deserialize(XmlNode node, XmlNamespaceManager nsmgr)
	{
		CommonUtilities.ConfirmNotNull((object)node, "node");
		CommonUtilities.ConfirmNotNull((object)nsmgr, "nsmgr");
		Content = node.InnerText;
	}

	internal sealed override void Serialize(XmlWriter writer, XliffElement parent)
	{
		Serialize(writer, parent as XliffTransUnit);
	}

	internal void Serialize(XmlWriter writer, XliffTransUnit parent)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		CommonUtilities.ConfirmNotNull((object)parent, "parent");
		base.Parent = parent;
		EnsureValidForExport();
		TranslationType translationType = TranslationType.Vendor;
		XliffDataType xliffDataType = XliffDataType.Unknown;
		XliffTransUnit parent2 = base.Parent;
		XliffFile parent3 = parent2.Parent.Parent;
		XliffHeader headerElement = parent3.HeaderElement;
		translationType = headerElement.TranslatorType;
		xliffDataType = ((parent2.DataType != XliffDataType.None && parent2.DataType != XliffDataType.Unknown) ? parent2.DataType : parent3.DataType);
		writer.WriteStartElement("source");
		if (translationType == TranslationType.Machine)
		{
			writer.WriteCData(Content);
		}
		else if (xliffDataType == XliffDataType.Html)
		{
			Content = Content.Replace("\u200b", string.Empty);
			foreach (XliffTransUnitContent item in XliffSgmlParser.ParseSgml(Content))
			{
				item.Serialize(writer, this);
			}
		}
		else
		{
			writer.WriteValue(Content);
		}
		writer.WriteEndElement();
	}

	internal sealed override void EnsureValidForExport()
	{
		if (string.IsNullOrEmpty(Content))
		{
			throw new InvalidOperationException();
		}
	}

	internal sealed override bool IsImportable()
	{
		return true;
	}
}
