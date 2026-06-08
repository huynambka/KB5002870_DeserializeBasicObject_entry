using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceLeadOperatorToken : TimeIntelligenceOffsetOperatorToken
{
	[XmlIgnore]
	public override string DisplayName => ClientResources.GetString("TimeIntelligence_LeadOperatorToken");

	public TimeIntelligenceLeadOperatorToken()
	{
	}

	public TimeIntelligenceLeadOperatorToken(int position, char charValue)
		: base(position, charValue)
	{
	}

	public TimeIntelligenceLeadOperatorToken(TimeIntelligenceLeadOperatorToken template)
		: base(template)
	{
	}

	public override object Clone()
	{
		return new TimeIntelligenceLeadOperatorToken(this);
	}
}
