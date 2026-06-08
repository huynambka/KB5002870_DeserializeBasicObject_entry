using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath;
using Microsoft.SharePoint;

namespace Microsoft.Office.Workflow;

internal class IPPage
{
	private IPPage()
	{
	}

	internal static void PopulateDataObject(DataSource dataSource, string xml)
	{
		StringReader stringReader = null;
		try
		{
			stringReader = new StringReader(xml);
			XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			stringReader = null;
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			XPathNavigator dataObjectRootNode = GetDataObjectRootNode(dataSource);
			if (dataObjectRootNode != null)
			{
				dataObjectRootNode.ReplaceSelf(xmlTextReader);
				return;
			}
			XPathNavigator xPathNavigator = dataSource.CreateNavigator();
			xPathNavigator.AppendChild(xmlTextReader);
		}
		catch
		{
		}
		finally
		{
			if (stringReader != null)
			{
				stringReader.Close();
				stringReader = null;
			}
		}
	}

	internal static void PopulateDataObject(DataSource dataSource, string tagName, List<KeyValuePair<string, string>> attribs)
	{
		XPathNavigator xPathNavigator = GetDataObjectRootNode(dataSource);
		if (xPathNavigator == null)
		{
			XPathNavigator xPathNavigator2 = dataSource.CreateNavigator();
			xPathNavigator2.AppendChildElement(null, tagName, null, null);
			xPathNavigator = GetRootNode(xPathNavigator2);
		}
		foreach (KeyValuePair<string, string> attrib in attribs)
		{
			SetAttribute(xPathNavigator, attrib.Key, attrib.Value);
		}
	}

	internal static XPathNavigator GetDataObjectRootNode(DataSource dataSource)
	{
		return GetRootNode(dataSource.CreateNavigator());
	}

	internal static XPathNavigator GetDataFieldsNode(DataSource dataSource)
	{
		XPathNavigator dataObjectRootNode = GetDataObjectRootNode(dataSource);
		if (dataObjectRootNode == null)
		{
			return null;
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(dataObjectRootNode.NameTable);
		xmlNamespaceManager.AddNamespace("dfs", "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution");
		return dataObjectRootNode.SelectSingleNode("dfs:dataFields", xmlNamespaceManager);
	}

	internal static XPathNavigator GetRootNode(XPathNavigator xnav)
	{
		XPathNodeIterator xPathNodeIterator = xnav.SelectChildren(XPathNodeType.Element);
		if (xPathNodeIterator.MoveNext())
		{
			return xPathNodeIterator.Current;
		}
		return null;
	}

	internal static bool SetAttribute(XPathNavigator xnavNode, string attrName, string attrValue)
	{
		if (xnavNode.MoveToAttribute(attrName, string.Empty))
		{
			xnavNode.SetValue(attrValue);
			return xnavNode.MoveToParent();
		}
		xnavNode.CreateAttribute(null, attrName, null, attrValue);
		return true;
	}

	internal static DataSource FindDataObject(DataSourceCollection dataSources, string name)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		foreach (DataSource dataSource in dataSources)
		{
			DataSource val = dataSource;
			if (string.CompareOrdinal(val.Name, name) == 0)
			{
				return val;
			}
		}
		return null;
	}

	internal static string GetLocalizedFormUrn(string formUrn, SPWeb web)
	{
		return formUrn.Replace("$Subst:LCID;", web.Language.ToString(CultureInfo.InvariantCulture));
	}
}
