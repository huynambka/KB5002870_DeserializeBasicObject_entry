using System;
using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal sealed class XliffBinTarget : XliffBinUnitSubElement
{
	internal const string BinTargetXmlName = "bin-target";

	internal XliffBinFile File { get; private set; }

	internal XliffBinTarget()
	{
	}

	internal XliffBinTarget(XliffBinFile binFile)
	{
		CommonUtilities.ConfirmNotNull((object)binFile, "content");
		File = binFile;
	}

	internal sealed override void Deserialize(XmlNode node, XmlNamespaceManager nsmgr)
	{
		CommonUtilities.ConfirmNotNull((object)node, "node");
		CommonUtilities.ConfirmNotNull((object)nsmgr, "nsmgr");
		XmlNodeList childNodes = node.ChildNodes;
		if (childNodes.Count != 1)
		{
			throw new XmlException();
		}
		if (childNodes[0].Name == "internal-file")
		{
			File = new XliffInternalFile();
		}
		else
		{
			if (!(childNodes[0].Name == "external-file"))
			{
				throw new XmlException();
			}
			File = new XliffExternalFile();
		}
		File.Deserialize(childNodes[0], nsmgr);
	}

	internal sealed override void Serialize(XmlWriter writer, XliffElement parent)
	{
		Serialize(writer, parent as XliffBinUnit);
	}

	internal void Serialize(XmlWriter writer, XliffBinUnit parent)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		CommonUtilities.ConfirmNotNull((object)parent, "parent");
		base.Parent = parent;
		EnsureValidForExport();
		writer.WriteStartElement("bin-target");
		File.Serialize(writer, this);
		writer.WriteEndElement();
	}

	internal sealed override void EnsureValidForExport()
	{
		if (File == null)
		{
			throw new InvalidOperationException();
		}
		File.EnsureValidForExport();
	}

	internal sealed override bool IsImportable()
	{
		if (File != null)
		{
			return File.IsImportable();
		}
		return false;
	}
}
