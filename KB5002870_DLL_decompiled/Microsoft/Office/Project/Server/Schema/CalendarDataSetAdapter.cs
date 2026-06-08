using System;

namespace Microsoft.Office.Project.Server.Schema;

public class CalendarDataSetAdapter
{
	private CalendarExceptionsDataTableAdapter calendarExceptionsDataTableAdapter;

	private CalendarsDataTableAdapter calendarsDataTableAdapter;

	public CalendarExceptionsDataTableAdapter CalendarExceptions => calendarExceptionsDataTableAdapter;

	public CalendarsDataTableAdapter Calendars => calendarsDataTableAdapter;

	public CalendarDataSetAdapter(CalendarDataSet dataSet)
	{
		if (dataSet == null)
		{
			throw new ArgumentNullException("dataSet");
		}
		calendarsDataTableAdapter = new CalendarsDataTableAdapter(dataSet.Calendars, this);
		calendarExceptionsDataTableAdapter = new CalendarExceptionsDataTableAdapter(dataSet.CalendarExceptions, this);
	}

	public CalendarDataSetAdapter(ResourceDataSet dataSet)
	{
		if (dataSet == null)
		{
			throw new ArgumentNullException("dataSet");
		}
		calendarsDataTableAdapter = new CalendarsDataTableAdapter(dataSet.Resources, this);
		calendarExceptionsDataTableAdapter = new CalendarExceptionsDataTableAdapter(dataSet.CalendarExceptions, this);
	}

	public void AcceptChanges()
	{
		if (CalendarExceptions.Table != null)
		{
			CalendarExceptions.AcceptChanges();
		}
		if (Calendars.Table != null)
		{
			Calendars.AcceptChanges();
		}
	}

	public void SetTracker(CalendarFieldTracker tracker)
	{
		calendarsDataTableAdapter.Tracker = tracker;
		calendarExceptionsDataTableAdapter.Tracker = tracker;
	}
}
