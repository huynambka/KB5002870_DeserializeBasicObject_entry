using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceFunctionToken : TimeIntelligenceOperandToken
{
	private static readonly Dictionary<string, TimeIntelligenceFunction> _functions;

	private static readonly Dictionary<TimeIntelligenceFunction, DateAggregationTypes> _levels;

	private static readonly Dictionary<TimeIntelligenceFunction, bool> _isOffsetableFunctionFlags;

	private TimeIntelligenceFunction _function;

	private DateAggregationTypes _level;

	[XmlIgnore]
	public override string DisplayName => ClientResources.GetString("TimeIntelligence_FunctionToken");

	public virtual TimeIntelligenceFunction Function
	{
		get
		{
			return _function;
		}
		set
		{
			_function = value;
		}
	}

	public virtual DateAggregationTypes Level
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

	public virtual bool IsOffsetable => IsOffsetableFunction(_function);

	static TimeIntelligenceFunctionToken()
	{
		_functions = new Dictionary<string, TimeIntelligenceFunction>();
		_functions.Add("parent", TimeIntelligenceFunction.Parent);
		_functions.Add("firstchild", TimeIntelligenceFunction.FirstChild);
		_functions.Add("lastchild", TimeIntelligenceFunction.LastChild);
		_functions.Add("firstsemester", TimeIntelligenceFunction.FirstSemester);
		_functions.Add("lastsemester", TimeIntelligenceFunction.LastSemester);
		_functions.Add("firstquarter", TimeIntelligenceFunction.FirstQuarter);
		_functions.Add("lastquarter", TimeIntelligenceFunction.LastQuarter);
		_functions.Add("firstmonth", TimeIntelligenceFunction.FirstMonth);
		_functions.Add("lastmonth", TimeIntelligenceFunction.LastMonth);
		_functions.Add("firstweek", TimeIntelligenceFunction.FirstWeek);
		_functions.Add("lastweek", TimeIntelligenceFunction.LastWeek);
		_functions.Add("firstday", TimeIntelligenceFunction.FirstDay);
		_functions.Add("lastday", TimeIntelligenceFunction.LastDay);
		_functions.Add("firsthour", TimeIntelligenceFunction.FirstHour);
		_functions.Add("lasthour", TimeIntelligenceFunction.LastHour);
		_functions.Add("firstminute", TimeIntelligenceFunction.FirstMinute);
		_functions.Add("lastminute", TimeIntelligenceFunction.LastMinute);
		_functions.Add("firstsecond", TimeIntelligenceFunction.FirstSecond);
		_functions.Add("lastsecond", TimeIntelligenceFunction.LastSecond);
		_functions.Add("yeartodate", TimeIntelligenceFunction.YearToDate);
		_functions.Add("semestertodate", TimeIntelligenceFunction.SemesterToDate);
		_functions.Add("quartertodate", TimeIntelligenceFunction.QuarterToDate);
		_functions.Add("monthtodate", TimeIntelligenceFunction.MonthToDate);
		_functions.Add("weektodate", TimeIntelligenceFunction.WeekToDate);
		_functions.Add("daytodate", TimeIntelligenceFunction.DayToDate);
		_functions.Add("fullyear", TimeIntelligenceFunction.FullYear);
		_functions.Add("fullsemester", TimeIntelligenceFunction.FullSemester);
		_functions.Add("fullquarter", TimeIntelligenceFunction.FullQuarter);
		_functions.Add("fullmonth", TimeIntelligenceFunction.FullMonth);
		_functions.Add("fullweek", TimeIntelligenceFunction.FullWeek);
		_functions.Add("fullday", TimeIntelligenceFunction.FullDay);
		_functions.Add("fullhour", TimeIntelligenceFunction.FullHour);
		_functions.Add("fullminute", TimeIntelligenceFunction.FullMinute);
		_functions.Add("fullsecond", TimeIntelligenceFunction.FullSecond);
		_levels = new Dictionary<TimeIntelligenceFunction, DateAggregationTypes>();
		_levels.Add(TimeIntelligenceFunction.FirstSemester, DateAggregationTypes.Semester);
		_levels.Add(TimeIntelligenceFunction.LastSemester, DateAggregationTypes.Semester);
		_levels.Add(TimeIntelligenceFunction.FirstQuarter, DateAggregationTypes.Quarter);
		_levels.Add(TimeIntelligenceFunction.LastQuarter, DateAggregationTypes.Quarter);
		_levels.Add(TimeIntelligenceFunction.FirstMonth, DateAggregationTypes.Month);
		_levels.Add(TimeIntelligenceFunction.LastMonth, DateAggregationTypes.Month);
		_levels.Add(TimeIntelligenceFunction.FirstWeek, DateAggregationTypes.Week);
		_levels.Add(TimeIntelligenceFunction.LastWeek, DateAggregationTypes.Week);
		_levels.Add(TimeIntelligenceFunction.FirstDay, DateAggregationTypes.Day);
		_levels.Add(TimeIntelligenceFunction.LastDay, DateAggregationTypes.Day);
		_levels.Add(TimeIntelligenceFunction.FirstHour, DateAggregationTypes.Hour);
		_levels.Add(TimeIntelligenceFunction.LastHour, DateAggregationTypes.Hour);
		_levels.Add(TimeIntelligenceFunction.FirstMinute, DateAggregationTypes.Minute);
		_levels.Add(TimeIntelligenceFunction.LastMinute, DateAggregationTypes.Minute);
		_levels.Add(TimeIntelligenceFunction.FirstSecond, DateAggregationTypes.Second);
		_levels.Add(TimeIntelligenceFunction.LastSecond, DateAggregationTypes.Second);
		_levels.Add(TimeIntelligenceFunction.YearToDate, DateAggregationTypes.Year);
		_levels.Add(TimeIntelligenceFunction.SemesterToDate, DateAggregationTypes.Semester);
		_levels.Add(TimeIntelligenceFunction.QuarterToDate, DateAggregationTypes.Quarter);
		_levels.Add(TimeIntelligenceFunction.MonthToDate, DateAggregationTypes.Month);
		_levels.Add(TimeIntelligenceFunction.WeekToDate, DateAggregationTypes.Week);
		_levels.Add(TimeIntelligenceFunction.DayToDate, DateAggregationTypes.Day);
		_levels.Add(TimeIntelligenceFunction.FullYear, DateAggregationTypes.Year);
		_levels.Add(TimeIntelligenceFunction.FullSemester, DateAggregationTypes.Semester);
		_levels.Add(TimeIntelligenceFunction.FullQuarter, DateAggregationTypes.Quarter);
		_levels.Add(TimeIntelligenceFunction.FullMonth, DateAggregationTypes.Month);
		_levels.Add(TimeIntelligenceFunction.FullWeek, DateAggregationTypes.Week);
		_levels.Add(TimeIntelligenceFunction.FullDay, DateAggregationTypes.Day);
		_levels.Add(TimeIntelligenceFunction.FullHour, DateAggregationTypes.Hour);
		_levels.Add(TimeIntelligenceFunction.FullMinute, DateAggregationTypes.Minute);
		_levels.Add(TimeIntelligenceFunction.FullSecond, DateAggregationTypes.Second);
		_isOffsetableFunctionFlags = new Dictionary<TimeIntelligenceFunction, bool>();
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.FirstSemester, value: false);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.LastSemester, value: false);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.FirstQuarter, value: false);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.LastQuarter, value: false);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.FirstMonth, value: false);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.LastMonth, value: false);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.FirstWeek, value: false);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.LastWeek, value: false);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.FirstDay, value: false);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.LastDay, value: false);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.FirstHour, value: false);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.LastHour, value: false);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.FirstMinute, value: false);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.LastMinute, value: false);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.FirstSecond, value: false);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.LastSecond, value: false);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.YearToDate, value: true);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.SemesterToDate, value: true);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.QuarterToDate, value: true);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.MonthToDate, value: true);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.WeekToDate, value: true);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.DayToDate, value: true);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.FullYear, value: true);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.FullSemester, value: true);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.FullQuarter, value: true);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.FullMonth, value: true);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.FullWeek, value: true);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.FullDay, value: true);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.FullHour, value: true);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.FullMinute, value: true);
		_isOffsetableFunctionFlags.Add(TimeIntelligenceFunction.FullSecond, value: true);
	}

	public TimeIntelligenceFunctionToken()
	{
	}

	public TimeIntelligenceFunctionToken(int firstPosition, int lastPosition, string textValue)
		: base(firstPosition, lastPosition, textValue)
	{
		CheckValidity();
	}

	public TimeIntelligenceFunctionToken(TimeIntelligenceFunctionToken template)
		: base(template)
	{
		CheckValidity();
	}

	public override object Clone()
	{
		return new TimeIntelligenceFunctionToken(this);
	}

	protected TimeIntelligenceFunction GetFunctionValue(string textValue)
	{
		string key = textValue.ToLower(CultureInfo.CurrentCulture);
		if (_functions.ContainsKey(key))
		{
			return _functions[key];
		}
		return TimeIntelligenceFunction.None;
	}

	protected DateAggregationTypes GetFunctionLevel(TimeIntelligenceFunction function)
	{
		if (_levels.ContainsKey(function))
		{
			return _levels[function];
		}
		return DateAggregationTypes.None;
	}

	public static bool IsOffsetableFunction(TimeIntelligenceFunction function)
	{
		if (_isOffsetableFunctionFlags.ContainsKey(function))
		{
			return _isOffsetableFunctionFlags[function];
		}
		return false;
	}

	private void CheckValidity()
	{
		base.IsValid = false;
		_function = GetFunctionValue(base.TextValue);
		_level = GetFunctionLevel(_function);
		if (_function != TimeIntelligenceFunction.None)
		{
			base.IsValid = true;
		}
	}
}
