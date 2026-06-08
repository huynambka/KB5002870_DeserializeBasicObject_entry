using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal class SPOfficeExtensionManifestBase
{
	internal const int DefaultHeightWidth = 32;

	protected const string XsiNamespace = "http://www.w3.org/2001/XMLSchema-instance";

	protected const string DefaultValueAttributeName = "DefaultValue";

	protected const string TypeAttributeNameFullQualified = "{http://www.w3.org/2001/XMLSchema-instance}type";

	protected const string XmlnsAttributeNameFullQualified = "xmlns";

	protected string title = string.Empty;

	protected string titleXml = string.Empty;

	protected string description = string.Empty;

	protected string descriptionXml = string.Empty;

	protected string iconUrl = string.Empty;

	protected string iconUrlXml = string.Empty;

	internal string Type { get; set; }

	internal string ID { get; set; }

	internal string VersionString { get; set; }

	internal string AlternateId { get; set; }

	internal string DefaultLocale { get; set; }

	internal string Title => title;

	internal string TitleXML => titleXml;

	internal string Description => description;

	internal string DescriptionXML => descriptionXml;

	internal string ProviderName { get; set; }

	internal int RequestedHeight { get; set; }

	internal int RequestedWidth { get; set; }

	internal string IconURL => iconUrl;

	internal string IconURLXML => iconUrlXml;

	internal string CapabilitiesXML { get; set; }

	internal string TargetLanguagesXML { get; set; }

	protected static void GetLocaleAwareSettings(XElement parentElement, string elementName, out string defaultValue, out string outXml)
	{
		XElement xElement = parentElement.Element(elementName);
		if (xElement == null)
		{
			defaultValue = string.Empty;
			outXml = string.Empty;
		}
		else
		{
			outXml = xElement.ToString();
			XAttribute xAttribute = xElement.Attribute("DefaultValue");
			defaultValue = ((xAttribute == null) ? string.Empty : xAttribute.Value);
		}
	}

	protected static int GetInteger(XElement rootElement, string elementName, int defaultValue)
	{
		string s = GetString(rootElement, elementName);
		if (!int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return defaultValue;
		}
		return result;
	}

	protected static string GetString(XElement parentElement, string elementName)
	{
		XElement xElement = parentElement.Element(elementName);
		if (xElement != null)
		{
			return xElement.Value;
		}
		return string.Empty;
	}

	protected static XmlReaderSettings GetXmlReaderSettings()
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ValidationType = ValidationType.None;
		XmlSecureResolver xmlResolver = new XmlSecureResolver(new XmlUrlResolver(), new PermissionSet(PermissionState.None));
		xmlReaderSettings.XmlResolver = xmlResolver;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		return xmlReaderSettings;
	}

	protected static XmlReaderSettings GetXmlReaderSettings(string nameSpace, XmlReader xsdReader)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		xmlReaderSettings.Schemas.Add(nameSpace, xsdReader);
		XmlSecureResolver xmlResolver = new XmlSecureResolver(new XmlUrlResolver(), new PermissionSet(PermissionState.None));
		xmlReaderSettings.XmlResolver = xmlResolver;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		return xmlReaderSettings;
	}

	protected static void GetManifestVersion(Stream stream, out string manifestVersion)
	{
		manifestVersion = string.Empty;
		XmlReaderSettings xmlReaderSettings = GetXmlReaderSettings();
		using (XmlReader reader = XmlReader.Create(stream, xmlReaderSettings))
		{
			XDocument xDocument = XDocument.Load(reader);
			XElement root = xDocument.Root;
			XAttribute xAttribute = root.Attribute("xmlns");
			if (xAttribute != null)
			{
				string value = xAttribute.Value;
				int num = value.LastIndexOf('/');
				if (num != -1 && num != value.Length - 1)
				{
					manifestVersion = value.Substring(num + 1);
				}
			}
		}
		stream.Seek(0L, SeekOrigin.Begin);
	}
}
