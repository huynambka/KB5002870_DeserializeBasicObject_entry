using System.IO;
using System.Xml;

namespace System.Data;

internal static class XmlUtil
{
	internal static XmlReader CreateSafeXmlReader(XmlReader innerReader)
	{
		XmlReaderSettings xmlReaderSettings = ((innerReader.Settings != null) ? innerReader.Settings.Clone() : new XmlReaderSettings());
		xmlReaderSettings.XmlResolver = null;
		xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
		xmlReaderSettings.IgnoreWhitespace = true;
		return XmlReader.Create(innerReader, xmlReaderSettings);
	}

	internal static XmlReader CreateSafeXmlReader(string xmlBlob)
	{
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlBlob));
		xmlTextReader.XmlResolver = null;
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		return xmlTextReader;
	}
}
