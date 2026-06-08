using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal static class XmlUtilities
{
	public static XElement ValidateAndParse(XmlSchemaSet schemaSet, string markup)
	{
		using XmlReader reader = CreateXmlReader(schemaSet, markup, validate: true);
		return XElement.Load(reader);
	}

	public static XElement ParseWithoutValidation(string markup)
	{
		return XElement.Parse(markup);
	}

	public static XmlReader CreateXmlReader(XmlSchemaSet schemaSet, string markup, bool validate)
	{
		if (string.IsNullOrEmpty(markup))
		{
			return null;
		}
		StringReader input = new StringReader(markup);
		XmlReaderSettings settings = CreateXmlReaderSettings(schemaSet, validate);
		return XmlReader.Create(input, settings);
	}

	public static XmlSchemaSet CreateSchemaSet(string[] schemaResourceNames)
	{
		return CreateSchemaSet(schemaResourceNames, Assembly.GetExecutingAssembly());
	}

	public static XmlSchemaSet CreateSchemaSet(string[] schemaResourceNames, Assembly containingAssembly)
	{
		try
		{
			XmlSchemaSet xmlSchemaSet = new XmlSchemaSet();
			foreach (string name in schemaResourceNames)
			{
				Stream manifestResourceStream = containingAssembly.GetManifestResourceStream(name);
				using XmlReader reader = XmlReader.Create(manifestResourceStream);
				xmlSchemaSet.Add(XmlSchema.Read(reader, OnValidationFailure));
			}
			xmlSchemaSet.Compile();
			return xmlSchemaSet;
		}
		catch (Exception ex)
		{
			ULS.ShipAssertTag(1664249186u, ULSCat.msoulscat_ACCSRV_Publish, false, "XmlUtilities.CreateSchemaSet: Failed to load the AXL schema from the assembly, exception {0}.", ex.Message);
		}
		return null;
	}

	public static XElement GetFirstElementWithAttribute(XElement rootNode, XName elementName, string attributeName)
	{
		return rootNode.Descendants(elementName).FirstOrDefault((XElement node) => null != node.Attribute(attributeName));
	}

	public static XElement GetFirstElementWithName(XElement rootNode, XName elementName)
	{
		return rootNode.Descendants(elementName).FirstOrDefault();
	}

	public static IEnumerable<XElement> GetElementsWithName(XElement rootNode, XName elementName)
	{
		return rootNode.Descendants(elementName);
	}

	public static XmlDocument GetXmlDocumentFromXElement(XElement rootNode)
	{
		XmlReader reader = rootNode.CreateReader();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(reader);
		return xmlDocument;
	}

	public static void UpdateValueofFirstDescendent(XElement rootNode, XName descendentName, string oldName, string newName)
	{
		XElement xElement = null;
		if (descendentName != null)
		{
			xElement = rootNode.Descendants(descendentName).FirstOrDefault();
			if (string.Equals(xElement.Value, oldName))
			{
				xElement.Value = newName;
			}
		}
	}

	public static void UpdateAttributeValueofFirstDescendent(XElement rootNode, XName descendentName, XName attributeName, string oldName, string newName)
	{
		XElement xElement = null;
		((!(descendentName != null)) ? rootNode.Descendants().FirstOrDefault((XElement node) => node.Attribute(attributeName) != null && string.Equals(node.Attribute(attributeName).Value, oldName)) : rootNode.Descendants(descendentName).FirstOrDefault((XElement node) => node.Attribute(attributeName) != null && string.Equals(node.Attribute(attributeName).Value, oldName)))?.SetAttributeValue(attributeName, newName);
	}

	public static void UpdateAttributeOfAllDescendents(XElement rootNode, XName descendentName, XName attributeName, string oldName, string newName)
	{
		IEnumerable<XElement> enumerable = ((!(descendentName != null)) ? (from node in rootNode.Descendants()
			where node.Attribute(attributeName) != null && string.Equals(node.Attribute(attributeName).Value, oldName)
			select node) : (from node in rootNode.Descendants(descendentName)
			where node.Attribute(attributeName) != null && string.Equals(node.Attribute(attributeName).Value, oldName)
			select node));
		foreach (XElement item in enumerable)
		{
			item.SetAttributeValue(attributeName, newName);
		}
	}

	public static void UpdateNodeAttribute(XElement rootNode, XName attributeName, string oldName, string newName)
	{
		if (rootNode != null && rootNode.Attribute(attributeName) != null && string.Equals(rootNode.Attribute(attributeName).Value, oldName, StringComparison.Ordinal))
		{
			rootNode.SetAttributeValue(attributeName, newName);
		}
	}

	public static IEnumerable<XElement> GetElementsWithGivenAttribute(XElement rootNode, XName descendentName, XName attributeName)
	{
		if (descendentName != null)
		{
			return from node in rootNode.Descendants(descendentName)
				where null != node.Attribute(attributeName)
				select node;
		}
		return from node in rootNode.Descendants()
			where null != node.Attribute(attributeName)
			select node;
	}

	public static XmlNode GetXmlNodeFromString(string xmlString)
	{
		if (string.IsNullOrWhiteSpace(xmlString))
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using XmlReader xmlReader = CreateXmlReader(null, xmlString, validate: false);
		xmlReader.MoveToContent();
		return xmlDocument.ReadNode(xmlReader);
	}

	public static string GetStringFromXmlNode(XmlNode xmlNode)
	{
		return xmlNode?.OuterXml;
	}

	public static XmlNode ConvertToXmlNode(this XElement element)
	{
		using XmlReader reader = element.CreateReader();
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(reader);
		return xmlDocument;
	}

	public static XElement GetLastElementWithAttribute(XElement rootNode, XName elementName, string attributeName)
	{
		if (rootNode == null)
		{
			return null;
		}
		IEnumerable<XElement> elementsWithGivenAttribute = GetElementsWithGivenAttribute(rootNode, elementName, attributeName);
		if (elementsWithGivenAttribute.Count() == 0)
		{
			return null;
		}
		return rootNode.Elements(elementName).Last((XElement node) => null != node.Attribute(attributeName));
	}

	public static XElement GetLastElementWithName(XElement rootNode, XName elementName)
	{
		return rootNode?.Descendants(elementName).Last();
	}

	private static void OnValidationFailure(object sender, ValidationEventArgs args)
	{
		XmlSchemaException exception = args.Exception;
		ULS.SendTraceTag(1664249187u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Medium, "XmlUtilities.ValidationCallBack: Failed XSD validation {{{0}}}. Line: {1}, Position: {2}", exception, exception.LineNumber, exception.LinePosition);
		throw exception;
	}

	private static XmlReaderSettings CreateXmlReaderSettings(XmlSchemaSet schemaSet, bool validate)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		if (validate)
		{
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			xmlReaderSettings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
			xmlReaderSettings.Schemas.Add(schemaSet);
			xmlReaderSettings.ValidationEventHandler += OnValidationFailure;
		}
		else
		{
			xmlReaderSettings.ValidationType = ValidationType.None;
		}
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
		xmlReaderSettings.MaxCharactersFromEntities = 1L;
		return xmlReaderSettings;
	}
}
