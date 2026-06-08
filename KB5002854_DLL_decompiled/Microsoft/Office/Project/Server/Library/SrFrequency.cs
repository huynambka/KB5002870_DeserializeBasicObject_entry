using System;
using System.Data;

namespace Microsoft.Office.Project.Server.Library;

internal abstract class SrFrequency
{
	protected DateTime startDate;

	protected SrPeriod firstPeriod;

	internal DateTime StartDate
	{
		get
		{
			return startDate;
		}
		set
		{
			startDate = value;
		}
	}

	internal SrPeriod FirstPeriod => new SrPeriod(firstPeriod);

	internal SrFrequency(DateTime date)
	{
		StartDate = date;
	}

	internal static SrFrequency NewFrequency(DataRow row)
	{
		int columnAsInt = PSDataTable.GetColumnAsInt32(row, "SR_FREQ");
		SrFrequency srFrequency = null;
		return (SrRecurrense)columnAsInt switch
		{
			SrRecurrense.Weekly => new SrWeeklyFrequency(row), 
			SrRecurrense.Monthly => new SrMonthlyFrequency(row), 
			SrRecurrense.Yearly => new SrYearlyFrequency(row), 
			_ => throw new ArgumentException("Invalid frequency in the data row", "row"), 
		};
	}

	protected abstract void SetFirstPeriod();

	internal abstract SrPeriod GetNextPeriod(SrPeriod period);

	internal SrPeriod GetPeriodForDate(DateTime date)
	{
		SrPeriod nextPeriod = FirstPeriod;
		while (nextPeriod.End < date)
		{
			nextPeriod = GetNextPeriod(nextPeriod);
		}
		return nextPeriod;
	}

	internal DateTime GotoNthWeekday(DateTime date, int pos, int weekday)
	{
		DateTime dateTime = new DateTime(date.Year, date.Month, 1);
		int dayOfWeek = (int)dateTime.DayOfWeek;
		dateTime = ((weekday < dayOfWeek) ? dateTime.AddDays(7 - (dayOfWeek - weekday)) : dateTime.AddDays(weekday - dayOfWeek)).AddDays((pos - 1) * 7);
		if (dateTime.Month == date.Month)
		{
			return dateTime;
		}
		return dateTime.AddDays(-7.0);
	}
}
