using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceEofToken : TimeIntelligenceToken
{
	[XmlIgnore]
	public override string DisplayName => ClientResources.GetString("TimeIntelligence_EofToken");

	public TimeIntelligenceEofToken()
	{
	}

	public TimeIntelligenceEofToken(int position)
		: base(position, '\n')
	{
	}

	public TimeIntelligenceEofToken(TimeIntelligenceEofToken template)
		: base(template)
	{
	}

	public override object Clone()
	{
		return new TimeIntelligenceEofToken(this);
	}
}
