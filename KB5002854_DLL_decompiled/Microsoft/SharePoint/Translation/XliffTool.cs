using System;
using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal sealed class XliffTool : XliffElement
{
	internal const string ToolXmlName = "tool";

	internal const string ToolIdXmlName = "tool-id";

	internal const string ToolNameXmlName = "tool-name";

	internal const string XliffToolId = "SharePoint Server 2019";

	internal string ToolId { get; private set; }

	internal string ToolName { get; private set; }

	internal XliffHeader Parent { get; private set; }

	internal XliffTool()
	{
	}

	internal XliffTool(string toolId, string toolName)
	{
		ToolId = toolId;
		ToolName = toolName;
	}

	internal sealed override void Deserialize(XmlNode node, XmlNamespaceManager nsmgr)
	{
		CommonUtilities.ConfirmNotNull((object)node, "node");
		CommonUtilities.ConfirmNotNull((object)nsmgr, "nsmgr");
		foreach (XmlAttribute attribute in node.Attributes)
		{
			if (attribute.LocalName == "tool-id")
			{
				ToolId = attribute.Value;
			}
			else if (attribute.LocalName == "tool-name")
			{
				ToolName = attribute.Value;
			}
		}
	}

	internal sealed override void Serialize(XmlWriter writer, XliffElement parent)
	{
		Serialize(writer, parent as XliffHeader);
	}

	internal void Serialize(XmlWriter writer, XliffHeader parent)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		CommonUtilities.ConfirmNotNull((object)parent, "parent");
		Parent = parent;
		EnsureValidForExport();
		writer.WriteStartElement("tool");
		writer.WriteAttributeString("tool-id", ToolId);
		writer.WriteAttributeString("tool-name", ToolName);
		writer.WriteEndElement();
	}

	internal sealed override void EnsureValidForExport()
	{
		if (string.IsNullOrWhiteSpace(ToolId) || string.IsNullOrWhiteSpace(ToolName))
		{
			throw new InvalidOperationException();
		}
	}

	internal sealed override bool IsImportable()
	{
		if (string.IsNullOrWhiteSpace(ToolId) || string.IsNullOrWhiteSpace(ToolName))
		{
			return false;
		}
		return true;
	}
}
