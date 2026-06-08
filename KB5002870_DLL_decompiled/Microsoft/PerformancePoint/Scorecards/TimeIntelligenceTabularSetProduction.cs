using System;
using System.Collections.ObjectModel;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TimeIntelligenceTabularSetProduction : TimeIntelligenceSetProduction
{
	private Collection<DateTime> _dates;

	private MemberCollection _members;

	public Collection<DateTime> Dates => _dates;

	public MemberCollection Members => _members;

	public TimeIntelligenceTabularSetProduction()
	{
		_dates = new Collection<DateTime>();
		_members = new MemberCollection();
	}
}
