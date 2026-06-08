using System;
using System.Data;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Utility;

internal static class TimePhasedUtility
{
	public static void AddTimephasedStructureToDataTables(DataTable datesTable, DataTable timephasedDataTable, DateTime startDate, DateTime endDate, short timeScale, int firstDayOfWeek, bool addToTimephasedDataTable)
	{
		foreach (TimephasedInterval item in new TimephasedIntervals(startDate, endDate, (TimeScaleClass.TimeScale)timeScale, (DayOfWeek)firstDayOfWeek))
		{
			if (addToTimephasedDataTable)
			{
				timephasedDataTable.Columns.Add(item.IntervalName, typeof(float));
			}
			DataRow dataRow = datesTable.NewRow();
			dataRow[0] = item.IntervalStart;
			dataRow[1] = item.IntervalEnd;
			dataRow[2] = item.IntervalName;
			datesTable.Rows.Add(dataRow);
		}
	}

	internal static DateTime GetEndDateBasedOnStartDateAndTimeScale(DateTime startDate, short timeScale, int firstDayOfWeek)
	{
		DateTime result;
		switch (timeScale)
		{
		default:
			return startDate + new TimeSpan(1, 0, 0, 0);
		case 4:
		{
			int days = (int)(firstDayOfWeek - startDate.DayOfWeek + (((int)startDate.DayOfWeek >= firstDayOfWeek) ? 7 : 0));
			return startDate + new TimeSpan(days, 0, 0, 0);
		}
		case 5:
		{
			int year = ((startDate.Month < 12) ? startDate.Year : (startDate.Year + 1));
			result = new DateTime(year, startDate.Month % 12 + 1, 1);
			break;
		}
		case 6:
		{
			int year = ((startDate.Month < 10) ? startDate.Year : (startDate.Year + 1));
			int num = (int)Math.Floor((double)(startDate.Month - 1) / 3.0) * 3 + 4;
			result = new DateTime(year, num % 12, 1);
			break;
		}
		case 7:
			result = new DateTime(startDate.Year + 1, 1, 1);
			break;
		}
		return result;
	}
}
