using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceFunctionOperatorToken : TimeIntelligenceOperatorToken
{
	[XmlIgnore]
	public override string DisplayName => ClientResources.GetString("TimeIntelligence_FunctionOperatorToken");

	public TimeIntelligenceFunctionOperatorToken()
	{
	}

	public TimeIntelligenceFunctionOperatorToken(int position, char charValue)
		: base(position, charValue)
	{
	}

	public TimeIntelligenceFunctionOperatorToken(TimeIntelligenceFunctionOperatorToken template)
		: base(template)
	{
	}

	public override object Clone()
	{
		return new TimeIntelligenceFunctionOperatorToken(this);
	}
}
