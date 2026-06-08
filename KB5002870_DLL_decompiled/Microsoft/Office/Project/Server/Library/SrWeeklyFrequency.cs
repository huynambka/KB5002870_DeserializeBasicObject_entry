using System;
using System.Data;

namespace Microsoft.Office.Project.Server.Library;

internal class SrWeeklyFrequency : SrFrequency
{
	private int every;

	private int selDays;

	internal SrWeeklyFrequency(DataRow row)
		: base(PSDataTable.GetColumnAsDateTime(row, "SR_START_DATE"))
	{
		every = PSDataTable.GetColumnAsInt32(row, "SR_FREQPAR1");
		selDays = PSDataTable.GetColumnAsInt32(row, "SR_FREQPAR2");
		SetFirstPeriod();
	}

	protected override void SetFirstPeriod()
	{
		DateTime dateTime = new DateTime(base.StartDate.Ticks);
		if (DayToDayBit(dateTime.DayOfWeek) > selDays)
		{
			dateTime = dateTime.AddDays((double)(every * 7) - (double)dateTime.DayOfWeek);
		}
		while ((selDays & DayToDayBit(dateTime.DayOfWeek)) == 0)
		{
			dateTime = dateTime.AddDays(1.0);
		}
		firstPeriod = new SrPeriod(base.StartDate.Ticks, dateTime.Ticks);
	}

	internal override SrPeriod GetNextPeriod(SrPeriod period)
	{
		SrPeriod result = new SrPeriod
		{
			Start = period.End.AddDays(1.0)
		};
		if (result.Start.DayOfWeek == DayOfWeek.Sunday || DayToDayBit(result.Start.DayOfWeek) > selDays)
		{
			result.End = period.End.AddDays((double)(every * 7) - (double)period.End.DayOfWeek);
		}
		else
		{
			result.End = result.Start;
		}
		while ((selDays & DayToDayBit(result.End.DayOfWeek)) == 0)
		{
			result.End = result.End.AddDays(1.0);
		}
		return result;
	}

	private int DayToDayBit(DayOfWeek day)
	{
		int num = 1;
		for (int i = 0; i < (int)day; i++)
		{
			num *= 2;
		}
		return num;
	}
}
