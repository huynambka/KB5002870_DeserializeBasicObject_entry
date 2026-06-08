using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceIdentifierToken : TimeIntelligenceOperandToken
{
	[XmlIgnore]
	public override string DisplayName => ClientResources.GetString("TimeIntelligence_IdentifierToken");

	public TimeIntelligenceIdentifierToken()
	{
	}

	public TimeIntelligenceIdentifierToken(int firstPosition, int lastPosition, string textValue)
		: base(firstPosition, lastPosition, textValue)
	{
	}

	public TimeIntelligenceIdentifierToken(TimeIntelligenceIdentifierToken template)
		: base(template)
	{
	}

	public override object Clone()
	{
		return new TimeIntelligenceIdentifierToken(this);
	}
}
