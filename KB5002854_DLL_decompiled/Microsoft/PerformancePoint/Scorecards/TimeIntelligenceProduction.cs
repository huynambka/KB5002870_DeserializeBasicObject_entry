using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceProduction
{
	private string _displayExpression;

	public string DisplayExpression
	{
		get
		{
			return _displayExpression;
		}
		set
		{
			_displayExpression = value;
		}
	}

	public override string ToString()
	{
		return _displayExpression;
	}

	public virtual void CopyFrom(TimeIntelligenceProduction production)
	{
		if (production != null)
		{
			_displayExpression = production.DisplayExpression;
		}
	}
}
