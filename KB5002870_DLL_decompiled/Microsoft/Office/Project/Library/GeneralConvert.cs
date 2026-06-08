using System;
using System.Globalization;
using System.Text;

namespace Microsoft.Office.Project.Library;

public sealed class GeneralConvert
{
	private GeneralConvert()
	{
	}

	public static TimeSpan TimeSpanFromWinProjDuration(int duration)
	{
		return new TimeSpan(duration * Constants.TicksPerWinProjTimeUnits);
	}

	public static int WinProjDurationFromTimeSpan(TimeSpan timeSpan)
	{
		return (int)(timeSpan.Ticks / Constants.TicksPerWinProjTimeUnits);
	}

	public static DateTime DateTimeFromWinProjDate(uint date)
	{
		if (date == 0)
		{
			return Constants.BadDate;
		}
		uint days = (date & 0xFFFF0000u) >> 16;
		uint num = date & 0xFFFF;
		return Constants.WinProjBaseDate.Add(new TimeSpan((int)days, 0, (int)(num / 10), (int)(num % 10 * 6)));
	}

	public static uint WinProjDateFromDateTime(DateTime date)
	{
		DateTime winProjBaseDate = Constants.WinProjBaseDate;
		if (date < winProjBaseDate)
		{
			return 0u;
		}
		TimeSpan timeSpan = date.Subtract(winProjBaseDate);
		uint num = (uint)(timeSpan.Days << 16);
		return num + (uint)(10 * (timeSpan.Hours * 60 + timeSpan.Minutes) + timeSpan.Seconds / 6);
	}

	public static double LoadUnitsFromWinProjLoadUnits(double units)
	{
		return (int)(units / Constants.WinProjLoadUnitsPerWebProjUnit);
	}

	public static double LoadUnitsToWinProjLoadUnits(double units)
	{
		return units * Constants.WinProjLoadUnitsPerWebProjUnit;
	}

	public static long Int64FromWinProjWork(double work)
	{
		return (long)(work / (double)Constants.WinProjWorkUnitsPerWebProjUnit);
	}

	public static double Int64ToWinProjWork(long work)
	{
		return work * Constants.WinProjWorkUnitsPerWebProjUnit;
	}

	public static long Int64FromWinProjCost(long cost)
	{
		return cost * Constants.WebProjCostUnitsPerWinProjUnit;
	}

	public static long Int64ToWinProjCost(long cost)
	{
		return cost / Constants.WebProjCostUnitsPerWinProjUnit;
	}

	public static double DoubleFromWinProjCost(long cost)
	{
		return (double)cost / (double)Constants.WinProjIntegralUnitsPerCostValue;
	}

	public static long DoubleToWinProjCost(double cost)
	{
		return (long)Math.Round(cost * (double)Constants.WinProjIntegralUnitsPerCostValue, 2);
	}

	public static double DoubleFromWinProjCostRate(double rate)
	{
		return rate;
	}

	public static double DoubleToWinProjCostRate(double rate)
	{
		return rate;
	}

	public static int SqlBoolToInt32(object sqlBoolean)
	{
		if (sqlBoolean == DBNull.Value || !(bool)sqlBoolean)
		{
			return 0;
		}
		return 1;
	}

	public static int GuidToInt32(Guid guid)
	{
		return int.Parse(guid.ToString(string.Empty, CultureInfo.InvariantCulture).Substring(0, 8), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
	}

	public static int[] GuidToInt32(Guid[] guids)
	{
		int[] array = new int[guids.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = GuidToInt32(guids[i]);
		}
		return array;
	}

	public static string IntArrayToString(int[] ints)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < ints.Length; i++)
		{
			stringBuilder.Append(ints[i].ToString(CultureInfo.InvariantCulture));
			if (i < ints.Length - 1)
			{
				stringBuilder.Append(", ");
			}
		}
		return stringBuilder.ToString();
	}
}
