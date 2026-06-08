using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceWhiteSpaceToken : TimeIntelligenceToken
{
	[XmlIgnore]
	public override string DisplayName => ClientResources.GetString("TimeIntelligence_WhiteSpaceToken");

	public TimeIntelligenceWhiteSpaceToken()
	{
	}

	public TimeIntelligenceWhiteSpaceToken(int position, char charValue)
		: base(position, charValue)
	{
	}

	public TimeIntelligenceWhiteSpaceToken(TimeIntelligenceWhiteSpaceToken template)
		: base(template)
	{
	}

	public override object Clone()
	{
		return new TimeIntelligenceWhiteSpaceToken(this);
	}
}
