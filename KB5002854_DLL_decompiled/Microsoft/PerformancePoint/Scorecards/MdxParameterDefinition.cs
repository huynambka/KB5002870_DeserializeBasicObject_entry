using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class MdxParameterDefinition
{
	private static XmlSerializer xmlSerializer;

	private string _expression;

	private string _measureUniqueName;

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

	public MdxParameterDefinition()
	{
		_expression = string.Empty;
		_measureUniqueName = string.Empty;
	}

	public static MdxParameterDefinition Deserialize(string xml)
	{
		if (!string.IsNullOrEmpty(xml))
		{
			if (xmlSerializer == null)
			{
				xmlSerializer = new XmlSerializer(typeof(MdxParameterDefinition));
			}
			MdxParameterDefinition mdxParameterDefinition = null;
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreWhitespace = true;
			xmlReaderSettings.IgnoreProcessingInstructions = true;
			using XmlReader xmlReader = XmlReader.Create(new StringReader(xml), xmlReaderSettings);
			return (MdxParameterDefinition)xmlSerializer.Deserialize(xmlReader);
		}
		return null;
	}

	public static string Serialize(MdxParameterDefinition data)
	{
		if (data != null)
		{
			if (xmlSerializer == null)
			{
				xmlSerializer = new XmlSerializer(typeof(MdxParameterDefinition));
			}
			StringBuilder stringBuilder = new StringBuilder();
			using (StringWriter output = new StringWriter(stringBuilder, CultureInfo.CurrentCulture))
			{
				using XmlWriter xmlWriter = XmlWriter.Create(output, new XmlWriterSettings
				{
					NewLineHandling = NewLineHandling.Entitize
				});
				xmlSerializer.Serialize(xmlWriter, data);
			}
			return stringBuilder.ToString();
		}
		return null;
	}
}
