using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class StrategyMapViewData
{
	private static readonly XmlSerializer StrategyMapViewDataSerializer = new XmlSerializer(typeof(StrategyMapViewData));

	private RepositoryLocation _parentLoc = new RepositoryLocation();

	[DefaultValue(StrategyMapToolbarOptions.None)]
	[XmlElement]
	public StrategyMapToolbarOptions ToolbarOptions { get; set; }

	[XmlElement]
	public string VDX { get; set; }

	[XmlElement]
	public string Version { get; set; }

	[XmlElement]
	public RepositoryLocation ParentLocation
	{
		get
		{
			return _parentLoc;
		}
		set
		{
			_parentLoc = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	[XmlElement]
	public FirstClassObjectType ParentType { get; set; }

	[XmlElement]
	public string Parameters { get; set; }

	[DefaultValue(StrategyMapViewDataFormat.Vdx)]
	[XmlElement]
	public StrategyMapViewDataFormat Format { get; set; }

	public static StrategyMapViewData Create(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			throw new ArgumentNullException("input");
		}
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.IgnoreProcessingInstructions = true;
		using XmlReader xmlReader = XmlReader.Create(new StringReader(input), xmlReaderSettings);
		return StrategyMapViewDataSerializer.Deserialize(xmlReader) as StrategyMapViewData;
	}

	public static string Serialize(StrategyMapViewData data)
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		using StringWriter textWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
		StrategyMapViewDataSerializer.Serialize(textWriter, data);
		return stringBuilder.ToString();
	}
}
