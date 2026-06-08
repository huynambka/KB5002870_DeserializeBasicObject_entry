using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public static class SerializationUtils
{
	public static string SerializeToString(XmlSerializer serializer, object obj)
	{
		if (serializer == null)
		{
			throw new ArgumentNullException("serializer");
		}
		StringBuilder stringBuilder = new StringBuilder(1024);
		StringWriter stringWriter = new StringWriter(stringBuilder, CultureInfo.CurrentCulture);
		try
		{
			serializer.Serialize(stringWriter, obj);
			return stringBuilder.ToString();
		}
		finally
		{
			stringWriter.Close();
		}
	}

	public static object DeserializeFromString(XmlSerializer serializer, string xmlString)
	{
		if (serializer == null)
		{
			throw new ArgumentNullException("serializer");
		}
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.IgnoreProcessingInstructions = true;
		using XmlReader xmlReader = XmlReader.Create(new StringReader(xmlString), xmlReaderSettings);
		return serializer.Deserialize(xmlReader);
	}
}
