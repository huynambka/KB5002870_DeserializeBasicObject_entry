using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Obj;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.DataEdit.Engagements;

internal class EngagementCalendarFunctionality : BasicCalendar
{
	private ProjCntr _projectContainer;

	private CalCntr _calendarContainer;

	private bool UseCache;

	internal Dictionary<Tuple<DateTime, DateTime>, RelTime> WorkTimeBetweenCache = new Dictionary<Tuple<DateTime, DateTime>, RelTime>();

	internal CalNode StandardCalendar => _calendarContainer.StandardCalendar;

	internal EngagementCalendarFunctionality(BasicCalendar basicCalendar, ProjCntr projectContainer, CalCntr calendarContainer)
		: base(basicCalendar)
	{
		if (calendarContainer != null)
		{
			_calendarContainer = calendarContainer;
			if (projectContainer != null)
			{
				_projectContainer = projectContainer;
				return;
			}
			throw new ArgumentNullException("projectContainer");
		}
		throw new ArgumentNullException("calendarContainer");
	}

	public void SetUseCache(bool useCache)
	{
		UseCache = useCache;
		WorkTimeBetweenCache = new Dictionary<Tuple<DateTime, DateTime>, RelTime>();
	}

	internal RelTime WorkTimeBetween(DateTime dtStart, DateTime dtFinish, ContourExceptions exceptions)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (UseCache)
		{
			RelTime value = RelTime.Zero;
			Tuple<DateTime, DateTime> key = new Tuple<DateTime, DateTime>(dtStart, dtFinish);
			if (WorkTimeBetweenCache.TryGetValue(key, out value))
			{
				return value;
			}
			value = WorkTimeBetweenInternal(dtStart, dtFinish, exceptions);
			WorkTimeBetweenCache[key] = value;
			return value;
		}
		return WorkTimeBetweenInternal(dtStart, dtFinish, exceptions);
	}

	private RelTime WorkTimeBetweenInternal(DateTime dtStart, DateTime dtFinish, ContourExceptions exceptions)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		RelTime zero = RelTime.Zero;
		RelTime val = ((CalendarFunctionality)this).WorkTimeBetween(dtStart, dtFinish);
		RelTime val2 = ContourExceptions.ExceptionWorkTimeBetween(exceptions, dtStart, dtFinish);
		if (val == RelTime.op_Implicit(0))
		{
			return val2;
		}
		if (val2 == RelTime.op_Implicit(0))
		{
			return val;
		}
		zero = val + val2;
		RelTime val3 = ContourExceptions.CalendarTimeInExceptionTime(dtStart, dtFinish, (CalendarFunctionality)(object)this, exceptions);
		return zero - val3;
	}

	internal DateTime GetDateEnd(EngagementNode engagementNode, DateTime dtStart, RelTime durSpan, ContourExceptions exceptions)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (exceptions == null)
		{
			DateTime dateEnd = ((CalendarFunctionality)this).GetDateEnd(dtStart, durSpan);
			if (!(dateEnd == WinConst.s_max_date))
			{
				return dateEnd;
			}
			return GetPrevFinishDate(WinConst.s_max_availibility_date, exceptions);
		}
		bool ranOutOfTime = false;
		return _projectContainer.GetDateEnd(engagementNode, dtStart, durSpan, (CalendarFunctionality)(object)this, exceptions, ref ranOutOfTime);
	}

	internal DateTime GetDateStart(EngagementNode engagementNode, DateTime dtFinish, RelTime durSpan, ContourExceptions exceptions)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (exceptions == null)
		{
			return ((CalendarFunctionality)this).GetDateStart(dtFinish, durSpan);
		}
		return _projectContainer.GetDateStart(engagementNode, dtFinish, durSpan, (CalendarFunctionality)(object)this, exceptions);
	}

	internal DateTime GetNextStartDate(DateTime dtStart, ContourExceptions exceptions)
	{
		DateTime dateTime = dtStart;
		dateTime = ((CalendarFunctionality)this).GetNextStartDate(dtStart);
		if (exceptions != null)
		{
			ContourExceptions.AdjustNextStartDateBasedOnExceptions(dtStart, ref dateTime, exceptions);
		}
		return dateTime;
	}

	internal DateTime GetPrevFinishDate(DateTime dtFinish, ContourExceptions exceptions)
	{
		DateTime dateTime = dtFinish;
		dateTime = ((CalendarFunctionality)this).GetPrevFinishDate(dtFinish);
		if (exceptions != null)
		{
			ContourExceptions.AdjustPreviousFinishDateBasedOnExceptions(dtFinish, ref dateTime, exceptions);
		}
		return dateTime;
	}
}
