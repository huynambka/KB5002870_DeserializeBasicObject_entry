using System;
using System.Data;

namespace Microsoft.Office.Project.Server.Library;

internal class SrYearlyFrequency : SrFrequency
{
	private const int DayOfYear = 0;

	private int due;

	private int dayPos;

	private int weekDay;

	private int month;

	private DateTime yearlyDate;

	internal SrYearlyFrequency(DataRow row)
		: base(PSDataTable.GetColumnAsDateTime(row, "SR_START_DATE"))
	{
		due = PSDataTable.GetColumnAsInt32(row, "SR_FREQPAR1");
		dayPos = PSDataTable.GetColumnAsInt32(row, "SR_FREQPAR2");
		weekDay = PSDataTable.GetColumnAsInt32(row, "SR_FREQPAR3");
		month = PSDataTable.GetColumnAsInt32(row, "SR_FREQPAR4");
		yearlyDate = PSDataTable.GetColumnAsDateTime(row, "SR_FREQPAR_DATE");
		SetFirstPeriod();
	}

	protected override void SetFirstPeriod()
	{
		DateTime dateTime;
		if (due == 0)
		{
			dateTime = new DateTime(base.StartDate.Year, yearlyDate.Month, Math.Min(yearlyDate.Day, DateTime.DaysInMonth(base.StartDate.Year, yearlyDate.Month)));
			if (dateTime < base.StartDate)
			{
				dateTime = dateTime.AddYears(1);
				if (dateTime.Day < yearlyDate.Day)
				{
					dateTime = new DateTime(dateTime.Year, dateTime.Month, Math.Min(yearlyDate.Day, DateTime.DaysInMonth(dateTime.Year, dateTime.Month)));
				}
			}
		}
		else
		{
			dateTime = new DateTime(base.StartDate.Year, month, 1);
			dateTime = GotoNthWeekday(dateTime, dayPos, weekDay);
			if (dateTime < base.StartDate)
			{
				dateTime = dateTime.AddYears(1);
				dateTime = GotoNthWeekday(dateTime, dayPos, weekDay);
			}
		}
		firstPeriod = new SrPeriod(base.StartDate.Ticks, dateTime.Ticks);
	}

	internal override SrPeriod GetNextPeriod(SrPeriod period)
	{
		SrPeriod result = new SrPeriod
		{
			Start = period.End.AddDays(1.0),
			End = period.End.AddYears(1)
		};
		if (due == 0)
		{
			if (result.End.Day < yearlyDate.Day)
			{
				result.End = new DateTime(result.End.Year, result.End.Month, Math.Min(yearlyDate.Day, DateTime.DaysInMonth(result.End.Year, result.End.Month)));
			}
		}
		else
		{
			result.End = GotoNthWeekday(result.End, dayPos, weekDay);
		}
		return result;
	}
}
