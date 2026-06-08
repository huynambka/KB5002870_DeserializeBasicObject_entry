using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class NamedSetParameterDefinition
{
	private static XmlSerializer xmlSerializer;

	private string _name;

	private string _expression;

	private string _measureUniqueName;

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public string Expression
	{
		get
		{
			return _expression;
		}
		set
		{
			_expression = value;
		}
	}

	public string MeasureUniqueName
	{
		get
		{
			return _measureUniqueName;
		}
		set
		{
			_measureUniqueName = value;
		}
	}

	public NamedSetParameterDefinition()
	{
		_name = string.Empty;
		_expression = string.Empty;
		_measureUniqueName = string.Empty;
	}

	public static NamedSetParameterDefinition Deserialize(string xml)
	{
		if (!string.IsNullOrEmpty(xml))
		{
			if (xmlSerializer == null)
			{
				xmlSerializer = new XmlSerializer(typeof(NamedSetParameterDefinition));
			}
			NamedSetParameterDefinition namedSetParameterDefinition = null;
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreWhitespace = true;
			xmlReaderSettings.IgnoreProcessingInstructions = true;
			using XmlReader xmlReader = XmlReader.Create(new StringReader(xml), xmlReaderSettings);
			return (NamedSetParameterDefinition)xmlSerializer.Deserialize(xmlReader);
		}
		return null;
	}

	public static string Serialize(NamedSetParameterDefinition data)
	{
		if (data != null)
		{
			if (xmlSerializer == null)
			{
				xmlSerializer = new XmlSerializer(typeof(NamedSetParameterDefinition));
			}
			StringBuilder stringBuilder = new StringBuilder();
			using (StringWriter textWriter = new StringWriter(stringBuilder, CultureInfo.CurrentCulture))
			{
				xmlSerializer.Serialize(textWriter, data);
			}
			return stringBuilder.ToString();
		}
		return null;
	}
}
