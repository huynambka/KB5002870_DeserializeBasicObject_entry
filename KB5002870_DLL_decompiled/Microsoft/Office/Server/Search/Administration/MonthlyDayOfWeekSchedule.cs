using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MonthlyDayOfWeekSchedule : Schedule
{
	public DaysOfWeek DaysOfWeek
	{
		get
		{
			return (DaysOfWeek)trigger.monthlyDayOfWeekTrigger.daysOfWeek;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange((int)value, "DaysOfWeek", 1, 127);
			trigger.monthlyDayOfWeekTrigger.daysOfWeek = (ushort)value;
			Invalidate();
		}
	}

	public WeeksOfMonth WeeksOfMonth
	{
		get
		{
			return (WeeksOfMonth)trigger.monthlyDayOfWeekTrigger.weeksOfMonth;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange((int)value, "WeeksOfMonth", 1, 31);
			trigger.monthlyDayOfWeekTrigger.weeksOfMonth = (ushort)value;
			Invalidate();
		}
	}

	public MonthsOfYear MonthsOfYear
	{
		get
		{
			return (MonthsOfYear)trigger.monthlyDayOfWeekTrigger.monthsOfYear;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange((int)value, "MonthsOfYear", 1, 4095);
			trigger.monthlyDayOfWeekTrigger.monthsOfYear = (ushort)value;
			Invalidate();
		}
	}

	[Obsolete("This constructor is deprecated now.")]
	public MonthlyDayOfWeekSchedule(SearchContext searchContext)
		: base(searchContext)
	{
		Initialize();
	}

	public MonthlyDayOfWeekSchedule(SearchServiceApplication app)
		: base(app)
	{
		Initialize();
	}

	private void Initialize()
	{
		DaysOfWeek = DaysOfWeek.Sunday;
		WeeksOfMonth = WeeksOfMonth.First;
		MonthsOfYear = MonthsOfYear.January;
		trigger.type = 4u;
	}

	internal MonthlyDayOfWeekSchedule(TaskTrigger trigger, SearchServiceApplication app)
		: base(trigger, app)
	{
	}
}
