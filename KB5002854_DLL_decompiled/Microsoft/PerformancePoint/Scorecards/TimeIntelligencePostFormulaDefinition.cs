using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligencePostFormulaDefinition : TimeIntelligenceBaseDefinition
{
	private static XmlSerializer xmlSerializer;

	public static TimeIntelligencePostFormulaDefinition Deserialize(string xml)
	{
		if (!string.IsNullOrEmpty(xml))
		{
			if (xmlSerializer == null)
			{
				xmlSerializer = new XmlSerializer(typeof(TimeIntelligencePostFormulaDefinition));
			}
			TimeIntelligencePostFormulaDefinition timeIntelligencePostFormulaDefinition = null;
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreWhitespace = true;
			xmlReaderSettings.IgnoreProcessingInstructions = true;
			using XmlReader xmlReader = XmlReader.Create(new StringReader(xml), xmlReaderSettings);
			return (TimeIntelligencePostFormulaDefinition)xmlSerializer.Deserialize(xmlReader);
		}
		return null;
	}

	public static string Serialize(TimeIntelligencePostFormulaDefinition data)
	{
		if (data != null)
		{
			if (xmlSerializer == null)
			{
				xmlSerializer = new XmlSerializer(typeof(TimeIntelligencePostFormulaDefinition));
			}
			StringBuilder stringBuilder = new StringBuilder(1024);
			using (StringWriter textWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
			{
				xmlSerializer.Serialize(textWriter, data);
			}
			return stringBuilder.ToString();
		}
		return null;
	}
}
