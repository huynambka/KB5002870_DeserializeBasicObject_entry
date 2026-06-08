using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Internal.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class Schedule
{
	private const int minsInDay = 1440;

	internal TaskTrigger trigger;

	private SearchServiceApplication app;

	private string description;

	private DateTime nextStart;

	private DateTime lastRefresh;

	private static readonly TimeSpan GauranteedFreshInterval = new TimeSpan(0, 0, 15);

	public int BeginDay
	{
		get
		{
			return trigger.beginDay;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange(value, "BeginDay", 1, 31);
			trigger.beginDay = (ushort)value;
			Invalidate();
		}
	}

	public int BeginMonth
	{
		get
		{
			return trigger.beginMonth;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange(value, "BeginMonth", 1, 12);
			trigger.beginMonth = (ushort)value;
			Invalidate();
		}
	}

	public int BeginYear
	{
		get
		{
			return trigger.beginYear;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange(value, "BeginYear", 1601, 30827);
			trigger.beginYear = (ushort)value;
			Invalidate();
		}
	}

	public int StartHour
	{
		get
		{
			return trigger.startHour;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange(value, "StartHour", 0, 23);
			trigger.startHour = (ushort)value;
			Invalidate();
		}
	}

	public int StartMinute
	{
		get
		{
			return trigger.startMinute;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange(value, "StartMinute", 0, 59);
			trigger.startMinute = (ushort)value;
			Invalidate();
		}
	}

	public int RepeatDuration
	{
		get
		{
			return (int)trigger.duration;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange(value, "RepeatDuration", 0, 1440);
			trigger.duration = (uint)value;
			Invalidate();
		}
	}

	public int RepeatInterval
	{
		get
		{
			return (int)trigger.interval;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange(value, "RepeatInterval", 0, 1439);
			trigger.interval = (uint)value;
			Invalidate();
		}
	}

	public string Description
	{
		get
		{
			RefreshIfNeeded();
			return description;
		}
	}

	public DateTime NextRunTime
	{
		get
		{
			RefreshIfNeeded();
			return nextStart;
		}
	}

	internal unsafe static Schedule GetSchedule(SearchServiceApplication app, byte[] triggerBytes, string description, DateTime nextStartTime)
	{
		int num = Marshal.SizeOf(typeof(TaskTrigger));
		if (triggerBytes == null || triggerBytes.Length != num)
		{
			return null;
		}
		TaskTrigger taskTrigger = default(TaskTrigger);
		fixed (byte* ptr = triggerBytes)
		{
			byte* ptr2 = ptr;
			byte* ptr3 = (byte*)(&taskTrigger);
			for (int i = 0; i < num; i++)
			{
				*(ptr3++) = *(ptr2++);
			}
		}
		Schedule schedule = null;
		switch (taskTrigger.type)
		{
		case 1u:
			schedule = new DailySchedule(taskTrigger, app);
			break;
		case 2u:
			schedule = new WeeklySchedule(taskTrigger, app);
			break;
		case 3u:
			schedule = new MonthlyDateSchedule(taskTrigger, app);
			break;
		case 4u:
			schedule = new MonthlyDayOfWeekSchedule(taskTrigger, app);
			break;
		default:
			ULS.SendTraceTag(1684813360u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Unexpected schedule trigger encountered of type {0}.", taskTrigger.type);
			break;
		}
		schedule.description = description;
		schedule.nextStart = nextStartTime;
		schedule.lastRefresh = DateTime.Now;
		return schedule;
	}

	internal unsafe byte[] GetTriggerBytes()
	{
		int num = Marshal.SizeOf(typeof(TaskTrigger));
		byte[] array = new byte[num];
		fixed (TaskTrigger* ptr = &trigger)
		{
			fixed (byte* ptr2 = array)
			{
				byte* ptr3 = (byte*)ptr;
				byte* ptr4 = ptr2;
				for (int i = 0; i < num; i++)
				{
					*(ptr4++) = *(ptr3++);
				}
			}
		}
		return array;
	}

	protected internal void Invalidate()
	{
		description = null;
	}

	protected internal Schedule(SearchContext searchContext)
	{
		if (searchContext == null || (SPPersistedObject)(object)searchContext.SearchApplication == (SPPersistedObject)null)
		{
			throw new ArgumentException("searchContext");
		}
		Initialize(searchContext.SearchApplication);
	}

	protected internal Schedule(SearchServiceApplication searchApplication)
	{
		if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApplication");
		}
		Initialize(searchApplication);
	}

	private void Initialize(SearchServiceApplication app)
	{
		DateTime now = DateTime.Now;
		BeginDay = now.Day;
		BeginMonth = now.Month;
		BeginYear = now.Year;
		StartHour = 0;
		StartMinute = 0;
		RepeatDuration = 0;
		RepeatInterval = 0;
		trigger.size = (ushort)Marshal.SizeOf(typeof(TaskTrigger));
		trigger.flags = 0u;
		description = null;
		nextStart = DateTime.MaxValue;
		this.app = app;
	}

	internal Schedule(TaskTrigger trigger, SearchServiceApplication app)
	{
		this.trigger = trigger;
		description = null;
		nextStart = DateTime.MaxValue;
		this.app = app;
	}

	private void RefreshIfNeeded()
	{
		TimeSpan timeSpan = DateTime.Now - lastRefresh;
		if (description == null || timeSpan.CompareTo(GauranteedFreshInterval) > 0)
		{
			TriggerUpdate triggerUpdate = app.SearchApi.ValidateScheduleTrigger(GetTriggerBytes());
			description = triggerUpdate.description;
			nextStart = triggerUpdate.nextStart;
			lastRefresh = DateTime.Now;
		}
	}
}
