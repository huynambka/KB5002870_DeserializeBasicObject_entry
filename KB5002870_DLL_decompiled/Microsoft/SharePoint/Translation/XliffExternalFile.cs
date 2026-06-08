using System;
using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal sealed class XliffExternalFile : XliffBinFile
{
	internal const string ExternalFileXmlName = "external-file";

	internal const string HrefXmlName = "href";

	internal string Href { get; private set; }

	internal XliffBinUnitSubElement Parent { get; private set; }

	internal XliffExternalFile()
	{
	}

	internal XliffExternalFile(string href)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(href, "href");
		Href = href;
	}

	internal sealed override void Deserialize(XmlNode node, XmlNamespaceManager nsmgr)
	{
		CommonUtilities.ConfirmNotNull((object)node, "node");
		CommonUtilities.ConfirmNotNull((object)nsmgr, "nsmgr");
		foreach (XmlAttribute attribute in node.Attributes)
		{
			if (attribute.LocalName == "href")
			{
				Href = attribute.Value;
			}
		}
	}

	internal sealed override void Serialize(XmlWriter writer, XliffElement parent)
	{
		Serialize(writer, parent as XliffBinUnitSubElement);
	}

	internal sealed override void Serialize(XmlWriter writer, XliffBinUnitSubElement parent)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		CommonUtilities.ConfirmNotNull((object)parent, "parent");
		Parent = parent;
		EnsureValidForExport();
		writer.WriteStartElement("external-file");
		writer.WriteAttributeString("href", Href);
		writer.WriteEndElement();
	}

	internal sealed override void EnsureValidForExport()
	{
		if (string.IsNullOrEmpty(Href))
		{
			throw new InvalidOperationException();
		}
	}

	internal sealed override bool IsImportable()
	{
		if (string.IsNullOrEmpty(Href))
		{
			return false;
		}
		return true;
	}
}
