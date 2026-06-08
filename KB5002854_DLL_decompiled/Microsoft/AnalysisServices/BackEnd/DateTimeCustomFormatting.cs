using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class DateTimeCustomFormatting
{
	public int LCID { get; private set; }

	public DateTimeCustomFormatGroup FormatGroup { get; private set; }

	public string FormatString { get; private set; }

	public DateTimeCustomFormatting(int lcid, DateTimeCustomFormatGroup dateTimeFormatGroup, string formatString)
	{
		LCID = lcid;
		FormatGroup = dateTimeFormatGroup;
		FormatString = formatString;
	}

	public static IEnumerable<string> GetAllDateTimeFormatPatterns()
	{
		string[] myPatternsArray = GetDateTimeFormatPatternsPerGroup(DateTimeCustomFormatGroup.GeneralLongDateTime, CultureInfo.CurrentCulture);
		for (int i = 0; i < myPatternsArray.Length; i++)
		{
			yield return myPatternsArray[i];
		}
		myPatternsArray = GetDateTimeFormatPatternsPerGroup(DateTimeCustomFormatGroup.GeneralShortDateTime, CultureInfo.CurrentCulture);
		for (int j = 0; j < myPatternsArray.Length; j++)
		{
			yield return myPatternsArray[j];
		}
		myPatternsArray = GetDateTimeFormatPatternsPerGroup(DateTimeCustomFormatGroup.LongDate, CultureInfo.CurrentCulture);
		for (int k = 0; k < myPatternsArray.Length; k++)
		{
			yield return myPatternsArray[k];
		}
		myPatternsArray = GetDateTimeFormatPatternsPerGroup(DateTimeCustomFormatGroup.ShortDate, CultureInfo.CurrentCulture);
		for (int l = 0; l < myPatternsArray.Length; l++)
		{
			yield return myPatternsArray[l];
		}
		myPatternsArray = GetDateTimeFormatPatternsPerGroup(DateTimeCustomFormatGroup.YearMonth, CultureInfo.CurrentCulture);
		for (int m = 0; m < myPatternsArray.Length; m++)
		{
			yield return myPatternsArray[m];
		}
		myPatternsArray = GetDateTimeFormatPatternsPerGroup(DateTimeCustomFormatGroup.MonthDay, CultureInfo.CurrentCulture);
		for (int n = 0; n < myPatternsArray.Length; n++)
		{
			yield return myPatternsArray[n];
		}
		myPatternsArray = GetDateTimeFormatPatternsPerGroup(DateTimeCustomFormatGroup.LongTime, CultureInfo.CurrentCulture);
		for (int num = 0; num < myPatternsArray.Length; num++)
		{
			yield return myPatternsArray[num];
		}
		myPatternsArray = GetDateTimeFormatPatternsPerGroup(DateTimeCustomFormatGroup.ShortTime, CultureInfo.CurrentCulture);
		for (int num2 = 0; num2 < myPatternsArray.Length; num2++)
		{
			yield return myPatternsArray[num2];
		}
		myPatternsArray = GetDateTimeFormatPatternsPerGroup(DateTimeCustomFormatGroup.SortableDateTime, CultureInfo.CurrentCulture);
		for (int num3 = 0; num3 < myPatternsArray.Length; num3++)
		{
			yield return myPatternsArray[num3];
		}
	}

	public static bool TryGetDateFormatCategoryPerFormatString(string formatString, CultureInfo culture, ref DateTimeCustomFormatGroup mygroup)
	{
		foreach (DateTimeCustomFormatGroup value in Enum.GetValues(typeof(DateTimeCustomFormatGroup)))
		{
			if (GetDateTimeFormatPatternsPerGroup(value, culture).Any((string r) => string.CompareOrdinal(r, formatString) == 0))
			{
				mygroup = value;
				return true;
			}
		}
		return false;
	}

	public static string[] GetDateTimeFormatPatternsPerGroup(DateTimeCustomFormatGroup group, CultureInfo culture)
	{
		char format = group switch
		{
			DateTimeCustomFormatGroup.GeneralLongDateTime => 'G', 
			DateTimeCustomFormatGroup.GeneralShortDateTime => 'g', 
			DateTimeCustomFormatGroup.LongDate => 'D', 
			DateTimeCustomFormatGroup.ShortDate => 'd', 
			DateTimeCustomFormatGroup.YearMonth => 'Y', 
			DateTimeCustomFormatGroup.MonthDay => 'M', 
			DateTimeCustomFormatGroup.LongTime => 'T', 
			DateTimeCustomFormatGroup.ShortTime => 't', 
			DateTimeCustomFormatGroup.SortableDateTime => 's', 
			_ => ' ', 
		};
		DateTimeFormatInfo dateTimeFormat = culture.DateTimeFormat;
		return dateTimeFormat.GetAllDateTimePatterns(format);
	}
}
