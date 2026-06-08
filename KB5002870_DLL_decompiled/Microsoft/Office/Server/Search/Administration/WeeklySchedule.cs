using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WeeklySchedule : Schedule
{
	public int WeeksInterval
	{
		get
		{
			return trigger.weeklyTrigger.weeksInterval;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange(value, "WeeksInterval", 1, 65535);
			trigger.weeklyTrigger.weeksInterval = (ushort)value;
			Invalidate();
		}
	}

	public DaysOfWeek DaysOfWeek
	{
		get
		{
			return (DaysOfWeek)trigger.weeklyTrigger.daysOfWeek;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange((int)value, "DaysOfWeek", 1, 127);
			trigger.weeklyTrigger.daysOfWeek = (ushort)value;
			Invalidate();
		}
	}

	[Obsolete("This constructor is deprecated now.")]
	public WeeklySchedule(SearchContext searchContext)
		: base(searchContext)
	{
		Initialize();
	}

	public WeeklySchedule(SearchServiceApplication app)
		: base(app)
	{
		Initialize();
	}

	private void Initialize()
	{
		WeeksInterval = 1;
		DaysOfWeek = DaysOfWeek.Sunday;
		trigger.type = 2u;
	}

	internal WeeklySchedule(TaskTrigger trigger, SearchServiceApplication app)
		: base(trigger, app)
	{
	}
}
