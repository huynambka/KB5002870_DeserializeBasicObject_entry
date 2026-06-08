using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceBaseDefinition
{
	private TimeIntelligenceDataSource _masterDataSource;

	private TimeIntelligenceDataSourceCollection _dataSources;

	public TimeIntelligenceDataSource MasterDataSource
	{
		get
		{
			return _masterDataSource;
		}
		set
		{
			_masterDataSource = value;
		}
	}

	[XmlArray]
	public TimeIntelligenceDataSourceCollection DataSources => _dataSources;

	public TimeIntelligenceBaseDefinition()
	{
		_dataSources = new TimeIntelligenceDataSourceCollection();
	}

	public virtual void Validate()
	{
		if (_masterDataSource == null)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"MasterDataSource",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
		try
		{
			_masterDataSource.Validate();
		}
		catch (BpmException exception)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"MasterDataSource",
				GetType()
			}), exception, ErrorCode.InvalidTimeIntelligenceSetting);
		}
		if (_dataSources == null || _dataSources.Count == 0)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"DataSources",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
		try
		{
			_dataSources.Validate();
		}
		catch (BpmException exception2)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"DataSources",
				GetType()
			}), exception2, ErrorCode.InvalidTimeIntelligenceSetting);
		}
	}
}
