using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Threading;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PolicyResource
{
	private XmlDocument m_xmlDoc;

	private PolicyResourceCollection m_container;

	private CultureInfo m_ci;

	public string Id
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlDoc.NameTable);
			xmlNamespaceManager.AddNamespace("p", "urn:schemas-microsoft-com:office:server:policy");
			return m_xmlDoc.SelectSingleNode("p:PolicyResource", xmlNamespaceManager).Attributes["id"].Value;
		}
	}

	public string FeatureId
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlDoc.NameTable);
			xmlNamespaceManager.AddNamespace("p", "urn:schemas-microsoft-com:office:server:policy");
			return m_xmlDoc.SelectSingleNode("p:PolicyResource", xmlNamespaceManager).Attributes["featureId"].Value;
		}
	}

	public string Type
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlDoc.NameTable);
			xmlNamespaceManager.AddNamespace("p", "urn:schemas-microsoft-com:office:server:policy");
			return m_xmlDoc.SelectSingleNode("p:PolicyResource", xmlNamespaceManager).Attributes["type"].Value;
		}
	}

	internal string LocalizationResources
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlDoc.NameTable);
			xmlNamespaceManager.AddNamespace("p", "urn:schemas-microsoft-com:office:server:policy");
			return m_xmlDoc.SelectSingleNode("descendant::p:LocalizationResources", xmlNamespaceManager)?.InnerText;
		}
	}

	public string Name
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlDoc.NameTable);
			xmlNamespaceManager.AddNamespace("p", "urn:schemas-microsoft-com:office:server:policy");
			string innerText = m_xmlDoc.SelectSingleNode("descendant::p:Name", xmlNamespaceManager).InnerText;
			return GetLocalizedValue(innerText);
		}
	}

	public string Description
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlDoc.NameTable);
			xmlNamespaceManager.AddNamespace("p", "urn:schemas-microsoft-com:office:server:policy");
			XmlNode xmlNode = m_xmlDoc.SelectSingleNode("descendant::p:Description", xmlNamespaceManager);
			if (xmlNode == null)
			{
				return null;
			}
			return GetLocalizedValue(xmlNode.InnerText);
		}
	}

	public string Publisher
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlDoc.NameTable);
			xmlNamespaceManager.AddNamespace("p", "urn:schemas-microsoft-com:office:server:policy");
			XmlNode xmlNode = m_xmlDoc.SelectSingleNode("descendant::p:Publisher", xmlNamespaceManager);
			if (xmlNode == null)
			{
				return null;
			}
			return GetLocalizedValue(xmlNode.InnerText);
		}
	}

	public string AssemblyName
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlDoc.NameTable);
			xmlNamespaceManager.AddNamespace("p", "urn:schemas-microsoft-com:office:server:policy");
			return m_xmlDoc.SelectSingleNode("descendant::p:AssemblyName", xmlNamespaceManager)?.InnerText;
		}
	}

	public string ClassName
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlDoc.NameTable);
			xmlNamespaceManager.AddNamespace("p", "urn:schemas-microsoft-com:office:server:policy");
			return m_xmlDoc.SelectSingleNode("descendant::p:ClassName", xmlNamespaceManager)?.InnerText;
		}
	}

	public string GlobalConfigPage
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlDoc.NameTable);
			xmlNamespaceManager.AddNamespace("p", "urn:schemas-microsoft-com:office:server:policy");
			return m_xmlDoc.SelectSingleNode("descendant::p:GlobalConfigPage", xmlNamespaceManager)?.InnerText;
		}
	}

	public string GlobalCustomData
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlDoc.NameTable);
			xmlNamespaceManager.AddNamespace("p", "urn:schemas-microsoft-com:office:server:policy");
			return m_xmlDoc.SelectSingleNode("descendant::p:GlobalCustomData", xmlNamespaceManager)?.InnerXml;
		}
		set
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlDoc.NameTable);
			xmlNamespaceManager.AddNamespace("p", "urn:schemas-microsoft-com:office:server:policy");
			XmlNode xmlNode = m_xmlDoc.SelectSingleNode("descendant::p:GlobalCustomData", xmlNamespaceManager);
			if (xmlNode == null)
			{
				xmlNode = m_xmlDoc.CreateNode(XmlNodeType.Element, "p", "GlobalCustomData", "urn:schemas-microsoft-com:office:server:policy");
				m_xmlDoc.DocumentElement.AppendChild(xmlNode);
			}
			xmlNode.InnerXml = (string.IsNullOrEmpty(value) ? "" : value);
		}
	}

	public string DefaultCustomData
	{
		get
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlDoc.NameTable);
			xmlNamespaceManager.AddNamespace("p", "urn:schemas-microsoft-com:office:server:policy");
			return m_xmlDoc.SelectSingleNode("descendant::p:DefaultCustomData", xmlNamespaceManager)?.InnerXml;
		}
	}

	internal PolicyResource(PolicyResourceCollection resourceList, string xmlDefinition)
	{
		m_ci = Thread.CurrentThread.CurrentUICulture;
		m_container = resourceList;
		m_xmlDoc = new XmlDocument();
		using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlDefinition));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		m_xmlDoc.Load(xmlTextReader);
	}

	internal string GetLocalizedValue(string value)
	{
		if (LocalizationResources != null)
		{
			return SPUtility.GetLocalizedString(value, LocalizationResources, (uint)m_ci.LCID);
		}
		return value;
	}

	public static void ValidateManifest(string xmlManifest)
	{
		ValidateManifest(xmlManifest, out var _);
	}

	internal static void ValidateManifest(string xmlManifest, out string strID)
	{
		if (string.IsNullOrEmpty(xmlManifest))
		{
			throw new ArgumentNullException("xmlManifest");
		}
		strID = null;
		StringReader input = new StringReader("<xsd:schema xmlns:xsd='http://www.w3.org/2001/XMLSchema' xmlns='urn:schemas-microsoft-com:office:server:policy' elementFormDefault='qualified' targetNamespace='urn:schemas-microsoft-com:office:server:policy'><xsd:element name='PolicyResource' type='policyResource' /><xsd:complexType name='policyResource'><xsd:sequence><xsd:element name='LocalizationResources' type='xsd:string' minOccurs='0' /><xsd:element name='Name'><xsd:simpleType><xsd:restriction base='xsd:normalizedString'><xsd:whiteSpace value='collapse' /><xsd:pattern value='[^\\s](.)*' /></xsd:restriction></xsd:simpleType></xsd:element><xsd:element name='Description' type='xsd:string' minOccurs='0' /><xsd:element name='Publisher' type='xsd:string' minOccurs='0' /><xsd:element name='GlobalConfigPage' type='xsd:string' minOccurs='0' /><xsd:element name='GlobalCustomData' type='customData' minOccurs='0' /><xsd:element name='AssemblyName' type='xsd:string' minOccurs='0' /><xsd:element name='ClassName'><xsd:simpleType><xsd:restriction base='xsd:string'><xsd:pattern value='([^\\s])+' /></xsd:restriction></xsd:simpleType></xsd:element></xsd:sequence><xsd:attribute name='id' type='xsd:string' use='required' /><xsd:attribute name='featureId' type='xsd:string' use='required' /><xsd:attribute name='type' type='xsd:string' use='required' /></xsd:complexType><xsd:complexType name='customData'><xsd:sequence><xsd:any processContents='skip' minOccurs='0' maxOccurs='unbounded' /></xsd:sequence></xsd:complexType></xsd:schema>");
		XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		XmlSchema schema = XmlSchema.Read(xmlTextReader, null);
		XmlSchemaSet xmlSchemaSet = new XmlSchemaSet();
		xmlSchemaSet.Add(schema);
		xmlSchemaSet.Compile();
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.Schemas = xmlSchemaSet;
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		StringReader input2 = new StringReader(xmlManifest);
		XmlTextReader xmlTextReader2 = new XmlTextReader(input2);
		xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
		XmlReader xmlReader = XmlReader.Create(xmlTextReader2, xmlReaderSettings);
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xmlReader);
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("p", "urn:schemas-microsoft-com:office:server:policy");
			xmlNamespaceManager.AddNamespace("", "urn:schemas-microsoft-com:office:server:policy");
			XmlNode xmlNode = xmlDocument.SelectSingleNode("p:PolicyResource", xmlNamespaceManager);
			if (xmlNode == null)
			{
				throw new XmlSchemaValidationException("Namespace required");
			}
			strID = xmlNode.Attributes["id"].Value;
		}
		catch (Exception)
		{
			xmlTextReader.Close();
			xmlReader.Close();
			throw;
		}
		xmlTextReader.Close();
		xmlReader.Close();
	}

	public void Validate()
	{
		string assemblyName = AssemblyName;
		if (!string.IsNullOrEmpty(assemblyName))
		{
			Assembly assembly = Assembly.Load(assemblyName);
			if (assembly == null)
			{
				throw new FileNotFoundException(assemblyName);
			}
		}
	}

	internal string ToXML()
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(m_xmlDoc.NameTable);
		xmlNamespaceManager.AddNamespace("p", "urn:schemas-microsoft-com:office:server:policy");
		return m_xmlDoc.SelectSingleNode("p:PolicyResource", xmlNamespaceManager).OuterXml;
	}

	public void Update()
	{
		m_container.UpdateItem(Id, m_xmlDoc.OuterXml);
	}
}
