using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class WSRPProducer
{
	private static class ConfigurationEntries
	{
		internal const string NameAttributeName = "Name";

		internal const string ValueAttributeName = "Value";

		internal const string AllowScriptsAttributeName = "AllowScripts";

		internal const string ProxyAddressAttributeName = "ProxyAddress";

		internal const string ProducerTagName = "Producer";

		internal const string ServiceDescriptionUrlTagName = "ServiceDescriptionURL";

		internal const string RegistrationUrlTagName = "RegistrationURL";

		internal const string MarkupUrlTagName = "MarkupURL";

		internal const string PortletManagementUrlTagName = "PortletManagementURL";

		internal const string SsoAuthenticationTagName = "SsoAuthentication";

		internal const string RegistrationPropertyTagName = "RegistrationProperty";

		internal const string RedirectUrlTagName = "RedirectServer";

		internal const string XSD = "                \r\n                <xsd:schema xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"\r\n                    elementFormDefault=\"qualified\"\r\n                    xmlns:wsrp =\"http://schemas.microsoft.com/office/sps/2005/WSRP/Configuration\"\r\n                    targetNamespace=\"http://schemas.microsoft.com/office/sps/2005/WSRP/Configuration\"> \r\n                <xsd:element name=\"Configuration\" type=\"wsrp:ConfigurationType\"/>\r\n                 \r\n                <xsd:complexType name=\"ConfigurationType\">\r\n                    <xsd:sequence>\r\n                        <xsd:element name=\"Producer\"  type=\"wsrp:ProducerType\" minOccurs=\"0\" maxOccurs=\"unbounded\"/>\r\n                    </xsd:sequence>\r\n                    <xsd:attribute name=\"ProxyAddress\" use=\"optional\" type=\"xsd:string\"/>\r\n                </xsd:complexType> \r\n                    \r\n                <xsd:complexType name=\"ProducerType\">      \r\n                    <xsd:all>    \r\n                        <xsd:element name=\"ServiceDescriptionURL\"  type=\"xsd:string\" minOccurs=\"1\" maxOccurs=\"1\"/>\r\n                        <xsd:element name=\"RegistrationURL\"  type=\"xsd:string\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n                        <xsd:element name=\"MarkupURL\"  type=\"xsd:string\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n                        <xsd:element name=\"PortletManagementURL\"  type=\"xsd:string\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n                        <xsd:element name=\"SsoAuthentication\"  type=\"wsrp:SsoAuthenticationType\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n                        <xsd:element name=\"RegistrationProperties\"  type=\"wsrp:RegistrationPropertiesType\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n                        <xsd:element name=\"RedirectServers\"  type=\"wsrp:RedirectServersType\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n                    </xsd:all>\r\n                    <xsd:attribute name=\"Name\" use=\"required\" type=\"xsd:string\"/>\r\n                    <xsd:attribute name=\"AllowScripts\" use=\"optional\" type=\"xsd:boolean\"/>\r\n                </xsd:complexType> \r\n                    \r\n                <xsd:complexType name=\"SsoAuthenticationType\">\r\n                    <xsd:attribute name=\"Name\" use=\"required\" type=\"xsd:string\"/>\r\n                </xsd:complexType> \r\n                    \r\n                <xsd:complexType name=\"RegistrationPropertiesType\">\r\n                    <xsd:sequence>\r\n                        <xsd:element name=\"RegistrationProperty\"  type=\"wsrp:RegistrationPropertyType\" minOccurs=\"0\" maxOccurs=\"unbounded\"/>\r\n                    </xsd:sequence>\r\n                </xsd:complexType> \r\n\r\n                <xsd:complexType name=\"RedirectServersType\">\r\n                    <xsd:sequence>\r\n                        <xsd:element name=\"RedirectServer\"  type=\"xsd:string\" minOccurs=\"0\" maxOccurs=\"unbounded\"/>\r\n                    </xsd:sequence>\r\n                </xsd:complexType> \r\n                    \r\n                <xsd:complexType name=\"RegistrationPropertyType\">\r\n                    <xsd:attribute name=\"Name\" use=\"required\" type=\"xsd:string\"/>\r\n                    <xsd:attribute name=\"Value\" use=\"required\" type=\"xsd:string\"/>\r\n                </xsd:complexType>                  \r\n                 \r\n                </xsd:schema>\r\n\r\n            ";
	}

	private string name;

	private string serviceDescriptionUrl;

	private string markupUrl;

	private string registrationUrl;

	private string portletManagementUrl;

	private string ssoApplicationName;

	private bool allowScripts;

	private string proxyAddress;

	private Dictionary<string, string> registrationProperties = new Dictionary<string, string>();

	private List<string> redirectUrls = new List<string>();

	public string ProxyAddress => proxyAddress;

	public bool AllowScripts => allowScripts;

	public string Name => name;

	public string ServiceDescriptionUrl => serviceDescriptionUrl;

	public string RegistrationUrl => registrationUrl;

	public string MarkupUrl => markupUrl;

	public string PortletManagementUrl => portletManagementUrl;

	public Dictionary<string, string> RegistrationProperties
	{
		get
		{
			return registrationProperties;
		}
		set
		{
			registrationProperties = value;
		}
	}

	public string SsoApplicationName => ssoApplicationName;

	public bool RedirectUrlAllowed(Uri redirectUri)
	{
		return redirectUrls.Contains(redirectUri.Authority.ToUpperInvariant());
	}

	internal static Dictionary<string, WSRPProducer> Read(string path)
	{
		Dictionary<string, WSRPProducer> dictionary = new Dictionary<string, WSRPProducer>();
		if (File.Exists(path))
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("                \r\n                <xsd:schema xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"\r\n                    elementFormDefault=\"qualified\"\r\n                    xmlns:wsrp =\"http://schemas.microsoft.com/office/sps/2005/WSRP/Configuration\"\r\n                    targetNamespace=\"http://schemas.microsoft.com/office/sps/2005/WSRP/Configuration\"> \r\n                <xsd:element name=\"Configuration\" type=\"wsrp:ConfigurationType\"/>\r\n                 \r\n                <xsd:complexType name=\"ConfigurationType\">\r\n                    <xsd:sequence>\r\n                        <xsd:element name=\"Producer\"  type=\"wsrp:ProducerType\" minOccurs=\"0\" maxOccurs=\"unbounded\"/>\r\n                    </xsd:sequence>\r\n                    <xsd:attribute name=\"ProxyAddress\" use=\"optional\" type=\"xsd:string\"/>\r\n                </xsd:complexType> \r\n                    \r\n                <xsd:complexType name=\"ProducerType\">      \r\n                    <xsd:all>    \r\n                        <xsd:element name=\"ServiceDescriptionURL\"  type=\"xsd:string\" minOccurs=\"1\" maxOccurs=\"1\"/>\r\n                        <xsd:element name=\"RegistrationURL\"  type=\"xsd:string\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n                        <xsd:element name=\"MarkupURL\"  type=\"xsd:string\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n                        <xsd:element name=\"PortletManagementURL\"  type=\"xsd:string\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n                        <xsd:element name=\"SsoAuthentication\"  type=\"wsrp:SsoAuthenticationType\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n                        <xsd:element name=\"RegistrationProperties\"  type=\"wsrp:RegistrationPropertiesType\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n                        <xsd:element name=\"RedirectServers\"  type=\"wsrp:RedirectServersType\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n                    </xsd:all>\r\n                    <xsd:attribute name=\"Name\" use=\"required\" type=\"xsd:string\"/>\r\n                    <xsd:attribute name=\"AllowScripts\" use=\"optional\" type=\"xsd:boolean\"/>\r\n                </xsd:complexType> \r\n                    \r\n                <xsd:complexType name=\"SsoAuthenticationType\">\r\n                    <xsd:attribute name=\"Name\" use=\"required\" type=\"xsd:string\"/>\r\n                </xsd:complexType> \r\n                    \r\n                <xsd:complexType name=\"RegistrationPropertiesType\">\r\n                    <xsd:sequence>\r\n                        <xsd:element name=\"RegistrationProperty\"  type=\"wsrp:RegistrationPropertyType\" minOccurs=\"0\" maxOccurs=\"unbounded\"/>\r\n                    </xsd:sequence>\r\n                </xsd:complexType> \r\n\r\n                <xsd:complexType name=\"RedirectServersType\">\r\n                    <xsd:sequence>\r\n                        <xsd:element name=\"RedirectServer\"  type=\"xsd:string\" minOccurs=\"0\" maxOccurs=\"unbounded\"/>\r\n                    </xsd:sequence>\r\n                </xsd:complexType> \r\n                    \r\n                <xsd:complexType name=\"RegistrationPropertyType\">\r\n                    <xsd:attribute name=\"Name\" use=\"required\" type=\"xsd:string\"/>\r\n                    <xsd:attribute name=\"Value\" use=\"required\" type=\"xsd:string\"/>\r\n                </xsd:complexType>                  \r\n                 \r\n                </xsd:schema>\r\n\r\n            "));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlReaderSettings.Schemas.Add(null, xmlTextReader);
			StreamReader streamReader = new StreamReader(path);
			XmlReader xmlReader = null;
			try
			{
				XmlTextReader xmlTextReader2 = new XmlTextReader(streamReader);
				xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
				xmlReader = XmlReader.Create(xmlTextReader2, xmlReaderSettings);
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(xmlReader);
				string attribute = xmlDocument.DocumentElement.GetAttribute("ProxyAddress");
				XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("Producer");
				foreach (XmlElement item in elementsByTagName)
				{
					WSRPProducer wSRPProducer = new WSRPProducer(attribute, item);
					dictionary.Add(wSRPProducer.Name, wSRPProducer);
				}
			}
			finally
			{
				xmlReader?.Close();
				streamReader?.Close();
			}
		}
		return dictionary;
	}

	private WSRPProducer(string proxyAddress, XmlElement producerEl)
	{
		this.proxyAddress = proxyAddress;
		name = producerEl.GetAttribute("Name").Trim();
		string text = producerEl.GetAttribute("AllowScripts").Trim();
		if (!string.IsNullOrEmpty(text) && text.Equals("true", StringComparison.OrdinalIgnoreCase))
		{
			allowScripts = true;
		}
		SetValueFromElementText(producerEl, "ServiceDescriptionURL", ref serviceDescriptionUrl);
		SetValueFromElementText(producerEl, "RegistrationURL", ref registrationUrl);
		SetValueFromElementText(producerEl, "MarkupURL", ref markupUrl);
		SetValueFromElementText(producerEl, "PortletManagementURL", ref portletManagementUrl);
		SetValueFromElementAttribute(producerEl, "SsoAuthentication", "Name", ref ssoApplicationName);
		XmlNodeList elementsByTagName = producerEl.GetElementsByTagName("RegistrationProperty");
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			foreach (XmlElement item2 in elementsByTagName)
			{
				string attribute = item2.GetAttribute("Name");
				string attribute2 = item2.GetAttribute("Value");
				registrationProperties.Add(attribute, attribute2);
			}
		}
		XmlNodeList elementsByTagName2 = producerEl.GetElementsByTagName("RedirectServer");
		if (elementsByTagName2 == null || elementsByTagName2.Count <= 0)
		{
			return;
		}
		foreach (XmlElement item3 in elementsByTagName2)
		{
			string item = item3.InnerText.Trim().ToUpperInvariant();
			redirectUrls.Add(item);
		}
	}

	private void SetValueFromElementAttribute(XmlElement root, string tagName, string attributeName, ref string field)
	{
		XmlNodeList elementsByTagName = root.GetElementsByTagName(tagName);
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlElement xmlElement = elementsByTagName[0] as XmlElement;
			string text = xmlElement.GetAttribute(attributeName).Trim();
			if (!string.IsNullOrEmpty(text))
			{
				field = text;
			}
		}
	}

	private void SetValueFromElementText(XmlElement root, string tagName, ref string field)
	{
		XmlNodeList elementsByTagName = root.GetElementsByTagName(tagName);
		if (elementsByTagName != null && elementsByTagName.Count > 0)
		{
			XmlElement xmlElement = elementsByTagName[0] as XmlElement;
			field = xmlElement.InnerText.Trim();
		}
	}
}
