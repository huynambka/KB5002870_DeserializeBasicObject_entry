using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Web.Script.Serialization;

namespace Microsoft.Office.Web.Common;

public class ClientCultureInfo
{
	private static readonly ConcurrentDictionary<CultureInfo, string> _cultureInfoStringCache = new ConcurrentDictionary<CultureInfo, string>();

	private static int eraNumber = 0;

	private static int eraName = 1;

	private static int eraStart = 2;

	private static int eraYearOffset = 3;

	public DateTimeFormatInfo dateTimeFormat;

	public string name;

	public NumberFormatInfo numberFormat;

	public object[] eras;

	private ClientCultureInfo(CultureInfo seedCulture)
	{
		dateTimeFormat = seedCulture.DateTimeFormat;
		name = seedCulture.Name;
		numberFormat = seedCulture.NumberFormat;
		Calendar calendar = ((dateTimeFormat == null) ? null : dateTimeFormat.Calendar);
		if (calendar == null)
		{
			return;
		}
		checked
		{
			eras = new object[calendar.Eras.Length * 4];
			int num = 0;
			int[] array = calendar.Eras;
			foreach (int num2 in array)
			{
				eras[num + eraNumber] = num2;
				eras[num + eraName] = dateTimeFormat.GetEraName(num2);
				eras[num + eraYearOffset] = 0;
				num += 4;
			}
			Type type = calendar.GetType();
			if (type != typeof(GregorianCalendar))
			{
				if (type == typeof(TaiwanCalendar))
				{
					eras[eraYearOffset] = 1911;
				}
				else if (type == typeof(KoreanCalendar))
				{
					eras[eraYearOffset] = -2333;
				}
				else if (type == typeof(ThaiBuddhistCalendar))
				{
					eras[eraYearOffset] = -543;
				}
				else if (type == typeof(JapaneseCalendar))
				{
					eras[eraStart] = 60022080000L;
					eras[eraYearOffset] = 1988;
					eras[4 + eraStart] = -1357603200000L;
					eras[4 + eraYearOffset] = 1925;
					eras[8 + eraStart] = -1812153600000L;
					eras[8 + eraYearOffset] = 1911;
					eras[12 + eraYearOffset] = 1867;
				}
			}
		}
	}

	public static string GetCultureInfoString(CultureInfo culture)
	{
		return _cultureInfoStringCache.GetOrAdd(culture, (CultureInfo cultureKey) => new JavaScriptSerializer().Serialize(new ClientCultureInfo(cultureKey)));
	}
}
