using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.AppDeployment;

internal class RemoteWebSiteConfigurationFile
{
	private const string appSettingsName = "appSettings";

	private const string addElementName = "add";

	private const string keyAttributeName = "key";

	private const string valueAttributeName = "value";

	private XDocument xdoc;

	private string originalFilePath;

	public RemoteWebSiteConfigurationFile(string filePath)
	{
		originalFilePath = filePath;
		xdoc = SPAppFileSystemUtility.ElevateToLoadXDocument(filePath);
	}

	public void AddOrUpdateAppSettingsValue(string name, string value)
	{
		XElement rootElement = AddOrSelectSingleXElement(xdoc.Root, "appSettings");
		AddOrUpdateKeyValueElement(rootElement, name, value);
	}

	public bool TryGetAppSettingsValue(string key, out string value)
	{
		XElement xElement = xdoc.Root.Element("appSettings");
		IEnumerable<XElement> source = xElement.Elements("add");
		IEnumerable<string> source2 = from e in source
			where e.Attribute("key") != null && string.Equals(key, e.Attribute("key").Value, StringComparison.Ordinal)
			select (e.Attribute("value") != null) ? e.Attribute("value").Value : null;
		if (source2.Count() == 0)
		{
			value = null;
			return false;
		}
		value = source2.First();
		return true;
	}

	public void Save()
	{
		xdoc.Save(originalFilePath);
	}

	private static void AddOrUpdateKeyValueElement(XElement rootElement, string keyAttributeValue, string valueAttributeValue)
	{
		XElement xElement = null;
		IEnumerable<XElement> source = from ele in rootElement.Elements("add")
			where ele.Attribute("key") != null && string.Equals(ele.Attribute("key").Value, keyAttributeValue, StringComparison.Ordinal)
			select ele;
		if (source.Count() > 0)
		{
			xElement = source.First();
			AddOrUpdateAttribute(xElement, "value", valueAttributeValue);
			return;
		}
		xElement = new XElement("add");
		AddOrUpdateAttribute(xElement, "key", keyAttributeValue);
		AddOrUpdateAttribute(xElement, "value", valueAttributeValue);
		rootElement.Add(xElement);
	}

	private static void AddOrUpdateAttribute(XElement element, string attributeName, string value)
	{
		XAttribute xAttribute = element.Attribute(attributeName);
		if (xAttribute == null)
		{
			xAttribute = new XAttribute(attributeName, value);
			element.Add(xAttribute);
		}
		else
		{
			xAttribute.Value = value;
		}
	}

	private static XElement AddOrSelectSingleXElement(XElement rootElement, string elementName)
	{
		XElement xElement = rootElement.Elements(elementName).FirstOrDefault();
		if (xElement == null)
		{
			xElement = new XElement(elementName);
			rootElement.AddFirst(xElement);
		}
		return xElement;
	}
}
