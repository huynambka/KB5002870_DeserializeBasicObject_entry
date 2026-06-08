using System;
using System.Data;

namespace Microsoft.Office.Project.Server.Library;

internal class SrMonthlyFrequency : SrFrequency
{
	private const int DayOfMonth = 0;

	private int due;

	private int dayNum;

	private int dayEvery;

	private int dayPos;

	private int weekDay;

	private int monthEvery;

	internal SrMonthlyFrequency(DataRow row)
		: base(PSDataTable.GetColumnAsDateTime(row, "SR_START_DATE"))
	{
		due = PSDataTable.GetColumnAsInt32(row, "SR_FREQPAR1");
		dayNum = PSDataTable.GetColumnAsInt32(row, "SR_FREQPAR2");
		dayEvery = PSDataTable.GetColumnAsInt32(row, "SR_FREQPAR3");
		dayPos = PSDataTable.GetColumnAsInt32(row, "SR_FREQPAR4");
		weekDay = PSDataTable.GetColumnAsInt32(row, "SR_FREQPAR5");
		monthEvery = PSDataTable.GetColumnAsInt32(row, "SR_FREQPAR6");
		SetFirstPeriod();
	}

	protected override void SetFirstPeriod()
	{
		DateTime dateTime;
		if (due == 0)
		{
			dateTime = new DateTime(base.StartDate.Year, base.StartDate.Month, Math.Min(dayNum, DateTime.DaysInMonth(base.StartDate.Year, base.StartDate.Month)));
			if (dateTime.Day < base.StartDate.Day)
			{
				dateTime = dateTime.AddMonths(dayEvery);
				if (dateTime.Day != dayNum)
				{
					dateTime = new DateTime(dateTime.Year, dateTime.Month, Math.Min(dayNum, DateTime.DaysInMonth(dateTime.Year, dateTime.Month)));
				}
			}
		}
		else
		{
			dateTime = GotoNthWeekday(base.StartDate, dayPos, weekDay);
			if (dateTime.Day < base.StartDate.Day)
			{
				dateTime = dateTime.AddMonths(monthEvery);
				dateTime = GotoNthWeekday(dateTime, dayPos, weekDay);
			}
		}
		firstPeriod = new SrPeriod(base.StartDate.Ticks, dateTime.Ticks);
	}

	internal override SrPeriod GetNextPeriod(SrPeriod period)
	{
		SrPeriod result = new SrPeriod
		{
			Start = period.End.AddDays(1.0)
		};
		if (due == 0)
		{
			result.End = period.End.AddMonths(dayEvery);
			if (result.End.Day != dayNum)
			{
				result.End = new DateTime(result.End.Year, result.End.Month, Math.Min(dayNum, DateTime.DaysInMonth(result.End.Year, result.End.Month)));
			}
		}
		else
		{
			result.End = period.End.AddMonths(monthEvery);
			result.End = GotoNthWeekday(result.End, dayPos, weekDay);
		}
		return result;
	}
}
