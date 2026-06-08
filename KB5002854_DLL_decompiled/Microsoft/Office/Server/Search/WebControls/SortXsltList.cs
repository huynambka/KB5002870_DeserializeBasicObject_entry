using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.WebControls;

public class SortXsltList
{
	private List<SortXsltEntry> sortList = new List<SortXsltEntry>();

	public List<SortXsltEntry> SortList => sortList;

	internal XmlElement GetAsXmlNode(XmlDocument xmlDoc)
	{
		if (xmlDoc == null)
		{
			return null;
		}
		XmlElement xmlElement = null;
		try
		{
			xmlElement = xmlDoc.CreateElement("SortList");
			foreach (SortXsltEntry sort in sortList)
			{
				xmlElement.AppendChild(CreateXmlSortItem(xmlDoc, sort));
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684943982u, ULSCat.msoulscat_SEARCH_Query, ex, "Error build sort list!");
		}
		return xmlElement;
	}

	private static XmlElement CreateXmlSortItem(XmlDocument xmlDoc, SortXsltEntry entry)
	{
		XmlElement xmlElement = xmlDoc.CreateElement("SortEntry");
		XmlElement newChild = CreateXmlElementItem(xmlDoc, "SortId", entry.SortId);
		XmlElement newChild2 = CreateXmlElementItem(xmlDoc, "IsSelected", entry.IsSelected.ToString());
		XmlElement newChild3 = CreateXmlElementItem(xmlDoc, "SelectionUrl", entry.SelectionUrl);
		XmlElement newChild4 = CreateXmlElementItem(xmlDoc, "DisplayName", entry.DisplayName);
		xmlElement.AppendChild(newChild);
		xmlElement.AppendChild(newChild2);
		xmlElement.AppendChild(newChild3);
		xmlElement.AppendChild(newChild4);
		return xmlElement;
	}

	private static XmlElement CreateXmlElementItem(XmlDocument xmlDoc, string elementName, string value)
	{
		XmlElement xmlElement = xmlDoc.CreateElement(elementName);
		xmlElement.InnerText = value;
		return xmlElement;
	}
}
