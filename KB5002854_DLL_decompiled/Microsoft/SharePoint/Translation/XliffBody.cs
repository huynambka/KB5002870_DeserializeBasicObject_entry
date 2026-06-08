using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Publishing;

namespace Microsoft.SharePoint.Translation;

internal sealed class XliffBody : XliffElement
{
	internal const string BodyXmlName = "body";

	internal List<XliffTransUnit> TransUnitElements { get; private set; }

	internal List<XliffBinUnit> BinUnitElements { get; private set; }

	internal XliffFile Parent { get; private set; }

	internal XliffBody()
	{
	}

	internal XliffBody(List<XliffTransUnit> transUnits, List<XliffBinUnit> binUnits)
	{
		CommonUtilities.ConfirmNotNull((object)transUnits, "transUnits");
		CommonUtilities.ConfirmNotNull((object)binUnits, "binUnits");
		TransUnitElements = transUnits;
		BinUnitElements = binUnits;
	}

	internal sealed override void Deserialize(XmlNode node, XmlNamespaceManager nsmgr)
	{
		CommonUtilities.ConfirmNotNull((object)node, "node");
		CommonUtilities.ConfirmNotNull((object)nsmgr, "nsmgr");
		XmlNodeList xmlNodeList = node.SelectNodes("xliff:trans-unit", nsmgr);
		TransUnitElements = new List<XliffTransUnit>(xmlNodeList.Count);
		foreach (XmlNode item in xmlNodeList)
		{
			XliffTransUnit xliffTransUnit = new XliffTransUnit();
			xliffTransUnit.Deserialize(item, nsmgr);
			TransUnitElements.Add(xliffTransUnit);
		}
		xmlNodeList = node.SelectNodes("xliff:bin-unit", nsmgr);
		BinUnitElements = new List<XliffBinUnit>(xmlNodeList.Count);
		foreach (XmlNode item2 in xmlNodeList)
		{
			XliffBinUnit xliffBinUnit = new XliffBinUnit();
			xliffBinUnit.Deserialize(item2, nsmgr);
			BinUnitElements.Add(xliffBinUnit);
		}
	}

	internal sealed override void Serialize(XmlWriter writer, XliffElement parent)
	{
		Serialize(writer, parent as XliffFile);
	}

	internal void Serialize(XmlWriter writer, XliffFile parent)
	{
		CommonUtilities.ConfirmNotNull((object)writer, "writer");
		CommonUtilities.ConfirmNotNull((object)parent, "parent");
		Parent = parent;
		EnsureValidForExport();
		writer.WriteStartElement("body");
		foreach (XliffTransUnit transUnitElement in TransUnitElements)
		{
			transUnitElement.Serialize(writer, this);
		}
		foreach (XliffBinUnit binUnitElement in BinUnitElements)
		{
			binUnitElement.Serialize(writer, this);
		}
		writer.WriteEndElement();
	}

	internal sealed override void EnsureValidForExport()
	{
		if (TransUnitElements == null)
		{
			throw new InvalidOperationException();
		}
		if (BinUnitElements == null)
		{
			throw new InvalidOperationException();
		}
		if (checked(TransUnitElements.Count + BinUnitElements.Count) < 1)
		{
			throw new InvalidOperationException();
		}
		foreach (XliffTransUnit transUnitElement in TransUnitElements)
		{
			transUnitElement.EnsureValidForExport();
		}
		foreach (XliffBinUnit binUnitElement in BinUnitElements)
		{
			binUnitElement.EnsureValidForExport();
		}
	}

	internal sealed override bool IsImportable()
	{
		if (TransUnitElements == null)
		{
			return false;
		}
		if (BinUnitElements == null)
		{
			return false;
		}
		foreach (XliffTransUnit transUnitElement in TransUnitElements)
		{
			if (transUnitElement.IsImportable())
			{
				return true;
			}
		}
		foreach (XliffBinUnit binUnitElement in BinUnitElements)
		{
			if (binUnitElement.IsImportable())
			{
				return true;
			}
		}
		return false;
	}
}
