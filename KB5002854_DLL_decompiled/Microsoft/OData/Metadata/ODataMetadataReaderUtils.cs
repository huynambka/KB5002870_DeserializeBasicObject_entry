using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.OData.Metadata;

internal static class ODataMetadataReaderUtils
{
	internal static XmlReader CreateXmlReader(Stream stream, Encoding encoding, ODataMessageReaderSettings messageReaderSettings)
	{
		XmlReaderSettings settings = CreateXmlReaderSettings(messageReaderSettings);
		if (encoding != null)
		{
			return XmlReader.Create(new StreamReader(stream, encoding), settings);
		}
		return XmlReader.Create(stream, settings);
	}

	private static XmlReaderSettings CreateXmlReaderSettings(ODataMessageReaderSettings messageReaderSettings)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.CheckCharacters = messageReaderSettings.EnableCharactersCheck;
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Document;
		xmlReaderSettings.CloseInput = true;
		xmlReaderSettings.DtdProcessing = DtdProcessing.Prohibit;
		return xmlReaderSettings;
	}
}
