using System;
using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal sealed class XliffInternalFile : XliffBinFile
{
	internal const string InternalFileXmlName = "internal-file";

	internal const string FormAttributeXmlName = "form";

	internal const string Base64FormatName = "base64";

	internal string Content { get; private set; }

	internal XliffBinUnitSubElement Parent { get; private set; }

	internal XliffInternalFile()
	{
	}

	internal XliffInternalFile(string content)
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
		Serialize(writer, parent as XliffBinUnitSubElement);
	}

	internal sealed override void Serialize(XmlWriter writer, XliffBinUnitSubElement parent)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		CommonUtilities.ConfirmNotNull((object)parent, "parent");
		Parent = parent;
		EnsureValidForExport();
		writer.WriteStartElement("internal-file");
		writer.WriteAttributeString("form", "base64");
		writer.WriteCData(Content);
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
