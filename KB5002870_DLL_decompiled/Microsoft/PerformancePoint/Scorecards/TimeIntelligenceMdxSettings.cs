using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceMdxSettings : TimeIntelligenceSettings
{
	private static XmlSerializer xmlSerializer;

	private DateTime _referenceDateTime;

	private Dimension _referenceDimension;

	private Member _referenceMember;

	private DateAggregationTypes _referenceLevel;

	private TimeIntelligenceLevelBindingCollection _levelBindings;

	public Dimension ReferenceDimension
	{
		get
		{
			return _referenceDimension;
		}
		set
		{
			_referenceDimension = value;
		}
	}

	public DateAggregationTypes ReferenceLevel
	{
		get
		{
			return _referenceLevel;
		}
		set
		{
			_referenceLevel = value;
		}
	}

	public Member ReferenceMember
	{
		get
		{
			return _referenceMember;
		}
		set
		{
			_referenceMember = value;
		}
	}

	public DateTime ReferenceDateTime
	{
		get
		{
			return _referenceDateTime;
		}
		set
		{
			_referenceDateTime = value;
		}
	}

	public TimeIntelligenceLevelBindingCollection LevelBindings => _levelBindings;

	public TimeIntelligenceMdxSettings()
	{
		_referenceDateTime = DateTime.MinValue;
		_levelBindings = new TimeIntelligenceLevelBindingCollection();
	}

	public static TimeIntelligenceMdxSettings Deserialize(string xml)
	{
		try
		{
			if (!string.IsNullOrEmpty(xml))
			{
				if (xmlSerializer == null)
				{
					xmlSerializer = new XmlSerializer(typeof(TimeIntelligenceMdxSettings));
				}
				TimeIntelligenceMdxSettings result = null;
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.ConformanceLevel = ConformanceLevel.Auto;
				xmlReaderSettings.IgnoreComments = true;
				xmlReaderSettings.IgnoreWhitespace = true;
				xmlReaderSettings.IgnoreProcessingInstructions = true;
				using (XmlReader xmlReader = XmlReader.Create(new StringReader(xml), xmlReaderSettings))
				{
					result = (TimeIntelligenceMdxSettings)xmlSerializer.Deserialize(xmlReader);
				}
				return result;
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static string Serialize(TimeIntelligenceMdxSettings data)
	{
		try
		{
			if (data != null)
			{
				if (xmlSerializer == null)
				{
					xmlSerializer = new XmlSerializer(typeof(TimeIntelligenceMdxSettings));
				}
				StringBuilder stringBuilder = new StringBuilder(1024);
				using (StringWriter textWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
				{
					xmlSerializer.Serialize(textWriter, data);
				}
				return stringBuilder.ToString();
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public override void Validate()
	{
		base.Validate();
		if (_referenceDateTime == DateTime.MinValue || _referenceDateTime == DateTime.MaxValue)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"ReferenceDateTime",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
		if (_referenceDimension == null)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"ReferenceDimension",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
		try
		{
			_referenceDimension.Validate();
		}
		catch (BpmException exception)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"ReferenceDimension",
				GetType()
			}), exception, ErrorCode.InvalidTimeIntelligenceSetting);
		}
		if (_referenceMember == null)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"ReferenceMember",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
		try
		{
			_referenceMember.Validate();
		}
		catch (BpmException exception2)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"ReferenceMember",
				GetType()
			}), exception2, ErrorCode.InvalidTimeIntelligenceSetting);
		}
		if (_referenceMember.DimensionUniqueName != _referenceDimension.UniqueName)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"ReferenceMember",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
		if (_referenceLevel == DateAggregationTypes.None)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"ReferenceLevel",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
		if (_levelBindings == null || _levelBindings.Count == 0)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"LevelBindings",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
		try
		{
			_levelBindings.Validate();
		}
		catch (BpmException exception3)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"LevelBindings",
				GetType()
			}), exception3, ErrorCode.InvalidTimeIntelligenceSetting);
		}
	}
}
