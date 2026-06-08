using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceCommaOperatorToken : TimeIntelligenceOperatorToken
{
	[XmlIgnore]
	public override string DisplayName => ClientResources.GetString("TimeIntelligence_CommaOperatorToken");

	public TimeIntelligenceCommaOperatorToken()
	{
	}

	public TimeIntelligenceCommaOperatorToken(int position, char charValue)
		: base(position, charValue)
	{
	}

	public TimeIntelligenceCommaOperatorToken(TimeIntelligenceCommaOperatorToken template)
		: base(template)
	{
	}

	public override object Clone()
	{
		return new TimeIntelligenceCommaOperatorToken(this);
	}
}
