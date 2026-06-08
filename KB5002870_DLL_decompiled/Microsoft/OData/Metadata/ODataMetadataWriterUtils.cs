using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.OData.Metadata;

internal static class ODataMetadataWriterUtils
{
	internal static XmlWriter CreateXmlWriter(Stream stream, ODataMessageWriterSettings messageWriterSettings, Encoding encoding)
	{
		XmlWriterSettings settings = CreateXmlWriterSettings(messageWriterSettings, encoding);
		return XmlWriter.Create(stream, settings);
	}

	internal static void WriteError(XmlWriter writer, ODataError error, bool includeDebugInformation, int maxInnerErrorDepth)
	{
		ErrorUtils.WriteXmlError(writer, error, includeDebugInformation, maxInnerErrorDepth);
	}

	private static XmlWriterSettings CreateXmlWriterSettings(ODataMessageWriterSettings messageWriterSettings, Encoding encoding)
	{
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.CheckCharacters = messageWriterSettings.EnableCharactersCheck;
		xmlWriterSettings.ConformanceLevel = ConformanceLevel.Document;
		xmlWriterSettings.OmitXmlDeclaration = false;
		xmlWriterSettings.Encoding = encoding ?? MediaTypeUtils.EncodingUtf8NoPreamble;
		xmlWriterSettings.NewLineHandling = NewLineHandling.Entitize;
		xmlWriterSettings.CloseOutput = false;
		return xmlWriterSettings;
	}
}
