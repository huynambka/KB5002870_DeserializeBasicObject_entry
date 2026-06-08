using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;

namespace Microsoft.Office.Project.Conversion;

public sealed class DurationLabels
{
	private const char ShortLabelToken = '+';

	private const char FullLabelToken = '*';

	private Dictionary<string, DurationFormatType> values;

	private Dictionary<DurationFormatType, string> defaultShort;

	private Dictionary<DurationFormatType, string> defaultFull;

	public DurationLabels(TextConverter textConv, ResourceCache rc)
	{
		InitLabels(textConv, rc);
	}

	private void InitLabels(TextConverter textConv, ResourceCache rc)
	{
		int length = Enum.GetValues(typeof(DurationFormatType)).Length;
		values = new Dictionary<string, DurationFormatType>(6 * length);
		defaultShort = new Dictionary<DurationFormatType, string>(length);
		defaultFull = new Dictionary<DurationFormatType, string>(length);
		string[] array = new string[16]
		{
			"DU_SECONDS", "DU_ESECONDS", "DU_MINUTES", "DU_EMINUTES", "DU_HOURS", "DU_EHOURS", "DU_DAYS", "DU_EDAYS", "DU_WEEKS", "DU_EWEEKS",
			"DU_MONTHS", "DU_EMONTHS", "DU_YEARS", "DU_EYEARS", "DU_PERCENTLAG", "DU_EPERCENTLAG"
		};
		DurationFormatType[] array2 = new DurationFormatType[16]
		{
			DurationFormatType.Seconds,
			DurationFormatType.ElapsedSeconds,
			DurationFormatType.Minutes,
			DurationFormatType.ElapsedMinutes,
			DurationFormatType.Hours,
			DurationFormatType.ElapsedHours,
			DurationFormatType.Days,
			DurationFormatType.ElapsedDays,
			DurationFormatType.Weeks,
			DurationFormatType.ElapsedWeeks,
			DurationFormatType.Months,
			DurationFormatType.ElapsedMonths,
			DurationFormatType.Years,
			DurationFormatType.ElapsedYears,
			DurationFormatType.Percent,
			DurationFormatType.ElapsedPercent
		};
		for (int i = 0; i < array.Length; i++)
		{
			DurationFormatType durationFormatType = array2[i];
			string text = rc.GetString(array[i], textConv);
			string[] array3 = text.Split(',');
			for (int j = 0; j < array3.Length; j++)
			{
				bool flag = false;
				bool flag2 = false;
				while (true)
				{
					if (array3[j][0] == '+')
					{
						flag2 = true;
						array3[j] = array3[j].Substring(1);
						continue;
					}
					if (array3[j][0] != '*')
					{
						break;
					}
					flag = true;
					array3[j] = array3[j].Substring(1);
				}
				string text2 = array3[j];
				if (flag2)
				{
					defaultShort[durationFormatType] = text2;
				}
				if (flag)
				{
					defaultFull[durationFormatType] = text2;
				}
				text2 = text2.ToLower(Thread.CurrentThread.CurrentCulture);
				if (!values.ContainsKey(text2))
				{
					values[text2] = durationFormatType;
				}
			}
		}
	}

	public DurationFormatType ParseDurationSymbol(string symbol)
	{
		if (symbol != null)
		{
			symbol = symbol.ToLower(CultureInfo.InvariantCulture).Trim();
			if (values.ContainsKey(symbol))
			{
				return values[symbol];
			}
		}
		return DurationFormatType.Invalid;
	}

	public WorkRateFormatType ParseWorkRateSymbol(string symbol)
	{
		if (symbol == null)
		{
			return (WorkRateFormatType)(-1);
		}
		string[] array = symbol.ToLower(CultureInfo.InvariantCulture).Split('/');
		if (array.Length != 2)
		{
			return (WorkRateFormatType)(-1);
		}
		array[0] = array[0].Trim();
		DurationFormatType durationFormatType = DurationFormatType.Invalid;
		if (values.ContainsKey(array[0]))
		{
			durationFormatType = values[array[0]];
		}
		array[1] = array[1].Trim();
		DurationFormatType durationFormatType2 = DurationFormatType.Invalid;
		if (values.ContainsKey(array[1]))
		{
			durationFormatType2 = values[array[1]];
		}
		if (durationFormatType == DurationFormatType.Days && durationFormatType2 == DurationFormatType.Weeks)
		{
			return WorkRateFormatType.DaysPerWeek;
		}
		if (durationFormatType == DurationFormatType.Hours && durationFormatType2 == DurationFormatType.Days)
		{
			return WorkRateFormatType.HoursPerDay;
		}
		if (durationFormatType == DurationFormatType.Hours && durationFormatType2 == DurationFormatType.Weeks)
		{
			return WorkRateFormatType.HoursPerWeek;
		}
		return (WorkRateFormatType)(-1);
	}

	public string FindDurationSymbol(DurationFormatType type, bool pluralLabel, bool fullLabel)
	{
		if (type == DurationFormatType.Invalid || type == DurationFormatType.Material)
		{
			return "";
		}
		if (fullLabel)
		{
			return defaultFull[type];
		}
		return defaultShort[type];
	}
}
