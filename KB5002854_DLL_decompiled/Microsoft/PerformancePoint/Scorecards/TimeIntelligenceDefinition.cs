using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceDefinition : TimeIntelligenceBaseDefinition
{
	private static XmlSerializer xmlSerializer;

	private TimeIntelligenceFormulaCollection _formulas;

	[XmlArray]
	public TimeIntelligenceFormulaCollection Formulas => _formulas;

	public TimeIntelligenceDefinition()
	{
		_formulas = new TimeIntelligenceFormulaCollection();
	}

	public static TimeIntelligenceDefinition Deserialize(string xml)
	{
		if (!string.IsNullOrEmpty(xml))
		{
			if (xmlSerializer == null)
			{
				xmlSerializer = new XmlSerializer(typeof(TimeIntelligenceDefinition));
			}
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreWhitespace = true;
			xmlReaderSettings.IgnoreProcessingInstructions = true;
			using XmlReader xmlReader = XmlReader.Create(new StringReader(xml), xmlReaderSettings);
			return (TimeIntelligenceDefinition)xmlSerializer.Deserialize(xmlReader);
		}
		return null;
	}

	public static string Serialize(TimeIntelligenceDefinition data)
	{
		if (data != null)
		{
			if (xmlSerializer == null)
			{
				xmlSerializer = new XmlSerializer(typeof(TimeIntelligenceDefinition));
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

	public override void Validate()
	{
		base.Validate();
		if (_formulas == null || _formulas.Count == 0)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"Formulas",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
		try
		{
			_formulas.Validate();
		}
		catch (BpmException exception)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"Formulas",
				GetType()
			}), exception, ErrorCode.InvalidTimeIntelligenceSetting);
		}
	}
}
