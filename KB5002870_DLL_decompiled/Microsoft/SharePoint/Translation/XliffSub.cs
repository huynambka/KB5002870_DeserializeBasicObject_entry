using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal sealed class XliffSub : XliffElement
{
	internal const string SubXmlName = "sub";

	internal string Content { get; private set; }

	internal XliffTransUnitContent Parent { get; private set; }

	internal XliffSub()
	{
	}

	internal XliffSub(string content)
	{
		Content = content;
	}

	internal sealed override void Deserialize(XmlNode node, XmlNamespaceManager nsmgr)
	{
		CommonUtilities.ConfirmNotNull((object)node, "node");
		CommonUtilities.ConfirmNotNull((object)nsmgr, "nsmgr");
		Content = ((node.InnerText == null) ? string.Empty : node.InnerText);
	}

	internal sealed override void Serialize(XmlWriter writer, XliffElement parent)
	{
		Serialize(writer, parent as XliffTransUnitContent);
	}

	internal void Serialize(XmlWriter writer, XliffTransUnitContent parent)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		CommonUtilities.ConfirmNotNull((object)parent, "parent");
		Parent = parent;
		EnsureValidForExport();
		writer.WriteStartElement("sub");
		writer.WriteString(Content);
		writer.WriteEndElement();
	}

	internal sealed override void EnsureValidForExport()
	{
		if (Content == null)
		{
			Content = string.Empty;
		}
	}

	internal sealed override bool IsImportable()
	{
		return true;
	}
}
