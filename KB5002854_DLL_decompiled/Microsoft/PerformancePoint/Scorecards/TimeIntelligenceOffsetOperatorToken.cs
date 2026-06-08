using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceOffsetOperatorToken : TimeIntelligenceOperatorToken
{
	[XmlIgnore]
	public override string DisplayName => ClientResources.GetString("TimeIntelligence_OffsetOperatorToken");

	public TimeIntelligenceOffsetOperatorToken()
	{
	}

	public TimeIntelligenceOffsetOperatorToken(int position, char charValue)
		: base(position, charValue)
	{
	}

	public TimeIntelligenceOffsetOperatorToken(TimeIntelligenceOffsetOperatorToken template)
		: base(template)
	{
	}

	public override object Clone()
	{
		return new TimeIntelligenceOffsetOperatorToken(this);
	}
}
