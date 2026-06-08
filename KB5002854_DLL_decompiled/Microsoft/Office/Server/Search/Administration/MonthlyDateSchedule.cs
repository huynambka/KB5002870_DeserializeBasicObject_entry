using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MonthlyDateSchedule : Schedule
{
	public DaysOfMonth DaysOfMonth
	{
		get
		{
			return (DaysOfMonth)trigger.monthlyDateTrigger.daysOfMonth;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange((int)value, "DaysOfMonth", 1, int.MaxValue);
			trigger.monthlyDateTrigger.daysOfMonth = (uint)value;
			Invalidate();
		}
	}

	public MonthsOfYear MonthsOfYear
	{
		get
		{
			return (MonthsOfYear)trigger.monthlyDateTrigger.monthsOfYear;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange((int)value, "MonthsOfYear", 1, 4095);
			trigger.monthlyDateTrigger.monthsOfYear = (ushort)value;
			Invalidate();
		}
	}

	public MonthlyDateSchedule(SearchContext searchContext)
		: base(searchContext)
	{
		Initialize();
	}

	public MonthlyDateSchedule(SearchServiceApplication app)
		: base(app)
	{
		Initialize();
	}

	private void Initialize()
	{
		DaysOfMonth = DaysOfMonth.Day1;
		MonthsOfYear = MonthsOfYear.January;
		trigger.type = 3u;
	}

	internal MonthlyDateSchedule(TaskTrigger trigger, SearchServiceApplication app)
		: base(trigger, app)
	{
	}
}
