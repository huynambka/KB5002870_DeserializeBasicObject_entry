using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceCloseParenthesesToken : TimeIntelligenceParenthesesToken
{
	[XmlIgnore]
	public override string DisplayName => ClientResources.GetString("TimeIntelligence_CloseParenthesesToken");

	public TimeIntelligenceCloseParenthesesToken()
	{
	}

	public TimeIntelligenceCloseParenthesesToken(int position, char charValue)
		: base(position, charValue)
	{
	}

	public TimeIntelligenceCloseParenthesesToken(TimeIntelligenceCloseParenthesesToken template)
		: base(template)
	{
	}

	public override object Clone()
	{
		return new TimeIntelligenceCloseParenthesesToken(this);
	}
}
