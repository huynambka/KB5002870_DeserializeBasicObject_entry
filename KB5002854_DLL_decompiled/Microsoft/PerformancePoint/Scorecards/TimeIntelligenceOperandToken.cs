using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceOperandToken : TimeIntelligenceToken
{
	[XmlIgnore]
	public override string DisplayName => ClientResources.GetString("TimeIntelligence_OperandToken");

	public TimeIntelligenceOperandToken()
	{
	}

	public TimeIntelligenceOperandToken(int firstPosition, int lastPosition, string textValue)
		: base(firstPosition, lastPosition, textValue)
	{
	}

	public TimeIntelligenceOperandToken(TimeIntelligenceOperandToken template)
		: base(template)
	{
	}

	public override object Clone()
	{
		return new TimeIntelligenceOperandToken(this);
	}
}
