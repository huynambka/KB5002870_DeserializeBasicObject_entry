using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceLagOperatorToken : TimeIntelligenceOffsetOperatorToken
{
	[XmlIgnore]
	public override string DisplayName => ClientResources.GetString("TimeIntelligence_LagOperatorToken");

	public TimeIntelligenceLagOperatorToken()
	{
	}

	public TimeIntelligenceLagOperatorToken(int position, char charValue)
		: base(position, charValue)
	{
	}

	public TimeIntelligenceLagOperatorToken(TimeIntelligenceLagOperatorToken template)
		: base(template)
	{
	}

	public override object Clone()
	{
		return new TimeIntelligenceLagOperatorToken(this);
	}
}
