using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceRangeOperatorToken : TimeIntelligenceOperatorToken
{
	[XmlIgnore]
	public override string DisplayName => ClientResources.GetString("TimeIntelligence_RangeOperatorToken");

	public TimeIntelligenceRangeOperatorToken()
	{
	}

	public TimeIntelligenceRangeOperatorToken(int position, char charValue)
		: base(position, charValue)
	{
	}

	public TimeIntelligenceRangeOperatorToken(TimeIntelligenceRangeOperatorToken template)
		: base(template)
	{
	}

	public override object Clone()
	{
		return new TimeIntelligenceRangeOperatorToken(this);
	}
}
