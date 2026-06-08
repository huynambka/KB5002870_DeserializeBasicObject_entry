using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceMdxSetProduction : TimeIntelligenceSetProduction
{
	private TimeIntelligenceLevelBinding _levelBinding;

	private string _expression;

	public TimeIntelligenceLevelBinding LevelBinding
	{
		get
		{
			return _levelBinding;
		}
		set
		{
			_levelBinding = value;
		}
	}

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
}
