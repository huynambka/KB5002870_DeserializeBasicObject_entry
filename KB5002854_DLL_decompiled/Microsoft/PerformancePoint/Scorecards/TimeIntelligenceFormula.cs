using System;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceFormula
{
	private string _displayName;

	private string _formula;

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

	public string Formula
	{
		get
		{
			return _formula;
		}
		set
		{
			_formula = value;
		}
	}

	public TimeIntelligenceFormula()
	{
	}

	public TimeIntelligenceFormula(string formula, string displayName)
	{
		_displayName = displayName;
		_formula = formula;
	}

	public virtual void Validate()
	{
		if (_displayName != null && _displayName.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"DisplayName",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
		if (_formula == null || _formula.Trim().Length == 0 || _formula.Length > Constants.MaxTimeIntelligenceFormula)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("InvalidTimeIntelligenceSetting"), new object[2]
			{
				"Formula",
				GetType()
			}), ErrorCode.InvalidTimeIntelligenceSetting);
		}
	}
}
