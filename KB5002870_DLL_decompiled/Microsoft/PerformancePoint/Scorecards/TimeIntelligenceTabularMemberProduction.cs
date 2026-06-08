using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceTabularMemberProduction : TimeIntelligenceMemberProduction
{
	private DateTime _dateTime;

	private Member _member;

	public DateTime DateTime
	{
		get
		{
			return _dateTime;
		}
		set
		{
			_dateTime = value;
		}
	}

	public Member Member
	{
		get
		{
			return _member;
		}
		set
		{
			_member = value;
		}
	}
}
