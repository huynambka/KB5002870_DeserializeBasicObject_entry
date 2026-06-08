using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceOpenParenthesesToken : TimeIntelligenceParenthesesToken
{
	[XmlIgnore]
	public override string DisplayName => ClientResources.GetString("TimeIntelligence_OpenParenthesesToken");

	public TimeIntelligenceOpenParenthesesToken()
	{
	}

	public TimeIntelligenceOpenParenthesesToken(int position, char charValue)
		: base(position, charValue)
	{
	}

	public TimeIntelligenceOpenParenthesesToken(TimeIntelligenceOpenParenthesesToken template)
		: base(template)
	{
	}

	public override object Clone()
	{
		return new TimeIntelligenceOpenParenthesesToken(this);
	}
}
