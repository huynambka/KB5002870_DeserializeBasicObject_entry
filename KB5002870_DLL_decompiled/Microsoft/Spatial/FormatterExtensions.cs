using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace Microsoft.Spatial;

public static class FormatterExtensions
{
	public static string Write(this SpatialFormatter<TextReader, TextWriter> formatter, ISpatial spatial)
	{
		Util.CheckArgumentNull(formatter, "formatter");
		StringBuilder stringBuilder = new StringBuilder();
		using (TextWriter writerStream = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
		{
			formatter.Write(spatial, writerStream);
		}
		return stringBuilder.ToString();
	}

	public static string Write(this SpatialFormatter<XmlReader, XmlWriter> formatter, ISpatial spatial)
	{
		Util.CheckArgumentNull(formatter, "formatter");
		StringBuilder stringBuilder = new StringBuilder();
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.OmitXmlDeclaration = true;
		XmlWriterSettings settings = xmlWriterSettings;
		using (XmlWriter writerStream = XmlWriter.Create(stringBuilder, settings))
		{
			formatter.Write(spatial, writerStream);
		}
		return stringBuilder.ToString();
	}
}
