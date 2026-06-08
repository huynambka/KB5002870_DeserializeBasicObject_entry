using System;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceDataSource
{
	private RepositoryLocation _dataSourceLocation = new RepositoryLocation();

	private string _displayName;

	public RepositoryLocation DataSourceLocation
	{
		get
		{
			return _dataSourceLocation;
		}
		set
		{
			_dataSourceLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	public string DisplayName
	{
		get
		{
			return _displayName;
		}
		set
		{
			_displayName = value;
		}
	}

	public TimeIntelligenceDataSource()
	{
	}

	public TimeIntelligenceDataSource(string displayName, RepositoryLocation dataSourceLocation)
	{
		_displayName = displayName;
		_dataSourceLocation = dataSourceLocation;
	}

	public virtual void Validate()
	{
		if (RepositoryLocation.IsNullOrEmpty(_dataSourceLocation))
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"DataSourceId",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
		if (_displayName != null && _displayName.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"DisplayName",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
	}
}
