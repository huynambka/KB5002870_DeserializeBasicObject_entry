using System;
using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal sealed class XliffBinUnit : XliffElement
{
	internal const string IdXmlName = "id";

	internal const string MimeTypeXmlName = "mime-type";

	internal const string BinUnitXmlName = "bin-unit";

	internal Guid Id { get; private set; }

	internal string MimeType { get; private set; }

	internal XliffBinSource SourceElement { get; private set; }

	internal XliffBinTarget TargetElement { get; private set; }

	internal XliffBody Parent { get; private set; }

	internal XliffBinUnit()
	{
	}

	internal XliffBinUnit(Guid id, string mimeType, XliffBinSource sourceElement, XliffBinTarget targetElement)
	{
		CommonUtilities.ConfirmNotNull((object)id, "id");
		CommonUtilities.ConfirmNotNull((object)mimeType, "mimeType");
		CommonUtilities.ConfirmNotNull((object)sourceElement, "sourceElement");
		Id = id;
		MimeType = mimeType;
		SourceElement = sourceElement;
		TargetElement = targetElement;
	}

	internal sealed override void Deserialize(XmlNode node, XmlNamespaceManager nsmgr)
	{
		CommonUtilities.ConfirmNotNull((object)node, "node");
		CommonUtilities.ConfirmNotNull((object)nsmgr, "nsmgr");
		foreach (XmlAttribute attribute in node.Attributes)
		{
			if (attribute.LocalName == "id")
			{
				Id = XliffReader.ParseGuid(attribute.Value);
			}
			else if (attribute.LocalName == "mime-type")
			{
				MimeType = attribute.Value;
			}
		}
		XmlNodeList xmlNodeList = node.SelectNodes("xliff:bin-source", nsmgr);
		if (xmlNodeList.Count != 1)
		{
			throw new XmlException();
		}
		SourceElement = new XliffBinSource();
		SourceElement.Deserialize(xmlNodeList[0], nsmgr);
		xmlNodeList = node.SelectNodes("xliff:bin-target", nsmgr);
		if (xmlNodeList.Count == 1)
		{
			TargetElement = new XliffBinTarget();
			TargetElement.Deserialize(xmlNodeList[0], nsmgr);
		}
		else if (xmlNodeList.Count > 1)
		{
			throw new XmlException();
		}
	}

	internal sealed override void Serialize(XmlWriter writer, XliffElement parent)
	{
		Serialize(writer, parent as XliffBody);
	}

	internal void Serialize(XmlWriter writer, XliffBody parent)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		CommonUtilities.ConfirmNotNull((object)parent, "parent");
		Parent = parent;
		EnsureValidForExport();
		writer.WriteStartElement("bin-unit");
		writer.WriteAttributeString("id", Id.ToString());
		writer.WriteAttributeString("mime-type", MimeType.ToString());
		SourceElement.Serialize(writer, this);
		if (TargetElement != null)
		{
			TargetElement.Serialize(writer, this);
		}
		writer.WriteEndElement();
	}

	internal sealed override void EnsureValidForExport()
	{
		if (Id == Guid.Empty)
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
		if (string.IsNullOrEmpty(MimeType))
		{
			throw new InvalidOperationException();
		}
	}

	internal sealed override bool IsImportable()
	{
		if (Id == Guid.Empty)
		{
			return false;
		}
		if (string.IsNullOrEmpty(MimeType))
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
