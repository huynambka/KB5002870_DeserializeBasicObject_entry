using System;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceDimensionBinding
{
	private DateAggregationTypes _level;

	private string _displayName;

	private string _uniqueName;

	private string _levelUniqueName;

	public DateAggregationTypes Level
	{
		get
		{
			return _level;
		}
		set
		{
			_level = value;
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

	public string UniqueName
	{
		get
		{
			return _uniqueName;
		}
		set
		{
			_uniqueName = value;
		}
	}

	public string LevelUniqueName
	{
		get
		{
			return _levelUniqueName;
		}
		set
		{
			_levelUniqueName = value;
		}
	}

	public TimeIntelligenceDimensionBinding()
	{
	}

	public TimeIntelligenceDimensionBinding(DateAggregationTypes level, string levelUniqueName, string displayName, string uniqueName)
	{
		_level = level;
		_displayName = displayName;
		_uniqueName = uniqueName;
		_levelUniqueName = levelUniqueName;
	}

	public virtual void Validate()
	{
		if (_level == DateAggregationTypes.None)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"Level",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
		if (_displayName == null || _displayName.Trim().Length == 0 || _displayName.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"DisplayName",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
		if (_uniqueName == null || _uniqueName.Trim().Length == 0 || _uniqueName.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"UniqueName",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
		if (_levelUniqueName == null || _levelUniqueName.Trim().Length == 0 || _levelUniqueName.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"LevelUniqueName",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
	}

	public static int Compare(TimeIntelligenceDimensionBinding lhs, TimeIntelligenceDimensionBinding rhs)
	{
		if (lhs == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("LHS"));
		}
		if (rhs == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("RHS"));
		}
		return DateAggregationUtil.Compare(lhs.Level, rhs.Level);
	}
}
