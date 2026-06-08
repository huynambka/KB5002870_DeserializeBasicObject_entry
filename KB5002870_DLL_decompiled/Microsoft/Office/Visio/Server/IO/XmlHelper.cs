using System.IO;
using System.Xml;
using System.Xml.XPath;

namespace Microsoft.Office.Visio.Server.IO;

internal static class XmlHelper
{
	public static XmlReaderSettings CreateSafeXmlReaderSettings()
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.XmlResolver = null;
		xmlReaderSettings.CloseInput = true;
		return xmlReaderSettings;
	}

	public static XmlReader CreateSafeXmlReader(Stream input)
	{
		XmlReaderSettings settings = CreateSafeXmlReaderSettings();
		return XmlReader.Create(input, settings);
	}

	public static XmlReader CreateSafeXmlReader(string input)
	{
		XmlReaderSettings settings = CreateSafeXmlReaderSettings();
		StringReader stringReader = new StringReader(input);
		try
		{
			XmlReader result = XmlReader.Create(stringReader, settings);
			stringReader = null;
			return result;
		}
		finally
		{
			stringReader?.Dispose();
		}
	}

	public static void SafeLoadXml(string input, XmlDocument output)
	{
		using XmlReader reader = CreateSafeXmlReader(input);
		output.Load(reader);
	}

	public static XPathDocument CreateSafeXPathDocument(Stream input)
	{
		using XmlReader reader = CreateSafeXmlReader(input);
		return new XPathDocument(reader);
	}

	public static XPathDocument CreateSafeXPathDocument(string input)
	{
		using XmlReader reader = CreateSafeXmlReader(input);
		return new XPathDocument(reader);
	}
}
