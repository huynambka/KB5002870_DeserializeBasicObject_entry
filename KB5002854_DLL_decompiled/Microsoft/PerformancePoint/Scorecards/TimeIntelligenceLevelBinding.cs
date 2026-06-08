using System;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceLevelBinding
{
	private DateAggregationTypes _level;

	private string _uniqueName;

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

	public TimeIntelligenceLevelBinding()
	{
	}

	public TimeIntelligenceLevelBinding(DateAggregationTypes level, string uniqueName)
	{
		_level = level;
		_uniqueName = uniqueName;
	}

	public static int Compare(TimeIntelligenceLevelBinding lhs, TimeIntelligenceLevelBinding rhs)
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
		if (_uniqueName == null || _uniqueName.Trim().Length == 0 || _uniqueName.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"UniqueName",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
	}

	public virtual void CopyFrom(TimeIntelligenceLevelBinding binding)
	{
		if (binding != null)
		{
			_level = binding.Level;
			_uniqueName = binding.UniqueName;
		}
	}
}
