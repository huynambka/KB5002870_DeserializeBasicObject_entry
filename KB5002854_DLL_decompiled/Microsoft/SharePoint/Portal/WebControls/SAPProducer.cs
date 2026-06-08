using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class SAPProducer
{
	private static class ConfigurationEntries
	{
		internal const string NameAttributeName = "Name";

		internal const string ServerTagName = "Server";

		internal const string ServerUrlTagName = "ServerURL";

		internal const string SsoAuthenticationTagName = "SsoAuthentication";

		internal const string XSD = "                \r\n                <xsd:schema xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"\r\n                    elementFormDefault=\"qualified\"\r\n                    xmlns:iview =\"http://schemas.microsoft.com/office/sps/2005/IView/Configuration\"\r\n                    targetNamespace=\"http://schemas.microsoft.com/office/sps/2005/IView/Configuration\"> \r\n                <xsd:element name=\"Configuration\" type=\"iview:ConfigurationType\"/>\r\n                 \r\n                <xsd:complexType name=\"ConfigurationType\">\r\n                    <xsd:sequence>\r\n                        <xsd:element name=\"Server\"  type=\"iview:ServerType\" minOccurs=\"0\" maxOccurs=\"unbounded\"/>\r\n                    </xsd:sequence>\r\n                </xsd:complexType> \r\n                    \r\n                <xsd:complexType name=\"ServerType\">      \r\n                    <xsd:all>    \r\n                        <xsd:element name=\"ServerURL\"  type=\"xsd:string\" minOccurs=\"1\" maxOccurs=\"1\"/>\r\n                        <xsd:element name=\"SsoAuthentication\"  type=\"iview:SsoAuthenticationType\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n                    </xsd:all>\r\n                    <xsd:attribute name=\"Name\" use=\"required\" type=\"xsd:string\"/>\r\n                </xsd:complexType> \r\n                    \r\n                <xsd:complexType name=\"SsoAuthenticationType\">\r\n                    <xsd:attribute name=\"Name\" use=\"required\" type=\"xsd:string\"/>\r\n                </xsd:complexType>                              \r\n                 \r\n                </xsd:schema>\r\n\r\n            ";
	}

	private string name;

	private string serverUrl;

	private string ssoApplicationName;

	internal string Name => name;

	internal string ServerUrl => serverUrl;

	internal string SsoApplicationName => ssoApplicationName;

	internal static Dictionary<string, SAPProducer> Read(string path)
	{
		Dictionary<string, SAPProducer> dictionary = new Dictionary<string, SAPProducer>();
		if (File.Exists(path))
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("                \r\n                <xsd:schema xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"\r\n                    elementFormDefault=\"qualified\"\r\n                    xmlns:iview =\"http://schemas.microsoft.com/office/sps/2005/IView/Configuration\"\r\n                    targetNamespace=\"http://schemas.microsoft.com/office/sps/2005/IView/Configuration\"> \r\n                <xsd:element name=\"Configuration\" type=\"iview:ConfigurationType\"/>\r\n                 \r\n                <xsd:complexType name=\"ConfigurationType\">\r\n                    <xsd:sequence>\r\n                        <xsd:element name=\"Server\"  type=\"iview:ServerType\" minOccurs=\"0\" maxOccurs=\"unbounded\"/>\r\n                    </xsd:sequence>\r\n                </xsd:complexType> \r\n                    \r\n                <xsd:complexType name=\"ServerType\">      \r\n                    <xsd:all>    \r\n                        <xsd:element name=\"ServerURL\"  type=\"xsd:string\" minOccurs=\"1\" maxOccurs=\"1\"/>\r\n                        <xsd:element name=\"SsoAuthentication\"  type=\"iview:SsoAuthenticationType\" minOccurs=\"0\" maxOccurs=\"1\"/>\r\n                    </xsd:all>\r\n                    <xsd:attribute name=\"Name\" use=\"required\" type=\"xsd:string\"/>\r\n                </xsd:complexType> \r\n                    \r\n                <xsd:complexType name=\"SsoAuthenticationType\">\r\n                    <xsd:attribute name=\"Name\" use=\"required\" type=\"xsd:string\"/>\r\n                </xsd:complexType>                              \r\n                 \r\n                </xsd:schema>\r\n\r\n            "));
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlReaderSettings.Schemas.Add(null, xmlTextReader);
			StreamReader streamReader = new StreamReader(path);
			XmlReader xmlReader = XmlReader.Create(streamReader, xmlReaderSettings);
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xmlReader);
			XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("Server");
			foreach (XmlElement item in elementsByTagName)
			{
				SAPProducer sAPProducer = new SAPProducer(item);
				dictionary.Add(sAPProducer.Name, sAPProducer);
			}
			xmlReader.Close();
			streamReader.Close();
		}
		return dictionary;
	}

	private SAPProducer(XmlElement producerEl)
	{
		name = producerEl.GetAttribute("Name").Trim();
		SetValueFromElementText(producerEl, "ServerURL", ref serverUrl);
		SetValueFromElementAttribute(producerEl, "SsoAuthentication", "Name", ref ssoApplicationName);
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
