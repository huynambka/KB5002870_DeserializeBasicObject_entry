using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceSetProduction : TimeIntelligenceProduction
{
	private DateAggregationTypes _level;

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
}
