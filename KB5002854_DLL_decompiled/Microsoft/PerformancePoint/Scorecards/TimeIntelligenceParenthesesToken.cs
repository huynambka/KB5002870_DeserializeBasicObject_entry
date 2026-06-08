using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceParenthesesToken : TimeIntelligenceToken
{
	[XmlIgnore]
	public override string DisplayName => ClientResources.GetString("TimeIntelligence_ParenthesesToken");

	public TimeIntelligenceParenthesesToken()
	{
	}

	public TimeIntelligenceParenthesesToken(int position, char charValue)
		: base(position, charValue)
	{
	}

	public TimeIntelligenceParenthesesToken(TimeIntelligenceParenthesesToken template)
		: base(template)
	{
	}

	public override object Clone()
	{
		return new TimeIntelligenceParenthesesToken(this);
	}
}
