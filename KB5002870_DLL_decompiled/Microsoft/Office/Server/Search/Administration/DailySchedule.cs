using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DailySchedule : Schedule
{
	public int DaysInterval
	{
		get
		{
			return trigger.dailyTrigger.daysInterval;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange(value, "DaysInterval", 1, 65535);
			trigger.dailyTrigger.daysInterval = (ushort)value;
			Invalidate();
		}
	}

	[Obsolete("This constructor is deprecated now.")]
	public DailySchedule(SearchContext searchContext)
		: base(searchContext)
	{
		Initialize();
	}

	public DailySchedule(SearchServiceApplication app)
		: base(app)
	{
		Initialize();
	}

	private void Initialize()
	{
		DaysInterval = 1;
		trigger.type = 1u;
	}

	internal DailySchedule(TaskTrigger trigger, SearchServiceApplication app)
		: base(trigger, app)
	{
	}
}
