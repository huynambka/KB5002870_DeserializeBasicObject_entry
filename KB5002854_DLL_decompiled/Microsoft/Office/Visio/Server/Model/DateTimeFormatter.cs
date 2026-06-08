using System;
using System.Globalization;
using System.Text;

namespace Microsoft.Office.Visio.Server.Model;

internal class DateTimeFormatter
{
	internal const string DefaultDateFormat = "d";

	internal const string DefaultVisioDateFormat = "ddddd";

	internal const string DefaultDateTimeFormat = "G";

	internal const string DefaultTimeFormat = "T";

	internal const string DefaultDurationFormat = "[d] 'ed.";

	private const string DatetimeChars = "hHmMsSdDyYtTgGnNeEwWcC";

	private const string NumberFormatChars = "#0";

	private const byte DurNone = 0;

	private const byte DurSeconds = 1;

	private const byte DurMinutes = 2;

	private const byte DurHours = 4;

	private const byte DurDays = 8;

	private const byte DurWeeks = 16;

	private const byte DurYears = 32;

	internal static string Format(FormulaToken token, string format, CultureInfo cultureInfo, EntryContext context)
	{
		if (string.IsNullOrEmpty(format))
		{
			format = "G";
		}
		double value = TDouble.ValueFromToken(token, context).Value;
		DateTime minValue = DateTime.MinValue;
		try
		{
			minValue = DateTime.FromOADate(value);
		}
		catch (ArgumentException)
		{
			return string.Empty;
		}
		string format2 = FormatDuration(value, ref format);
		if (IsDateTimeFormat(format2) || ContainSingleQuote(format2))
		{
			try
			{
				return minValue.ToString(GetDotNetDateTimeFormat(value, format), cultureInfo);
			}
			catch (ArgumentOutOfRangeException)
			{
				return string.Empty;
			}
		}
		return format;
	}

	internal static bool IsDateTimeFormat(string format)
	{
		char[] anyOf = "hHmMsSdDyYtTgGnNeEwWcC".ToCharArray();
		if (!NumberFormatter.IsNumberFormatString(format))
		{
			return format.IndexOfAny(anyOf) >= 0;
		}
		return false;
	}

	private static bool ContainSingleQuote(string format)
	{
		return format.IndexOf('\'') >= 0;
	}

	private static string GetDotNetDateTimeFormat(double dateTimeValue, string format)
	{
		format = ConvertMSODateTimeformatToVisioFormat(format);
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		int num = -1;
		checked
		{
			if ((num = format.ToUpperInvariant().IndexOf("AM/PM", StringComparison.OrdinalIgnoreCase)) >= 0)
			{
				stringBuilder2.Append(format.Substring(0, num));
				stringBuilder2.Append("tt");
				if (num + 5 < format.Length)
				{
					stringBuilder2.Append(format.Substring(num + 5, format.Length - num + 5));
				}
				format = stringBuilder2.ToString();
				stringBuilder2.Clear();
			}
			for (int i = 0; i < format.Length; i++)
			{
				if (format[i] == '\'')
				{
					int num2 = format.IndexOf('\'', i + 1);
					if (num2 <= i)
					{
						stringBuilder2.Append(format.Substring(i, format.Length - i));
						stringBuilder2.Append('\'');
						break;
					}
					stringBuilder2.Append(format.Substring(i, num2 - i + 1));
					i = num2 + 1;
					if (i >= format.Length)
					{
						break;
					}
				}
				if (IsDateTimeChar(format[i]))
				{
					stringBuilder.Append(format[i]);
					continue;
				}
				if (stringBuilder.Length > 0)
				{
					stringBuilder2.Append(ConvertVisioDateTimeformatToNetFormat(dateTimeValue, stringBuilder.ToString()));
					stringBuilder.Clear();
				}
				stringBuilder2.Append(format[i]);
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder2.Append(ConvertVisioDateTimeformatToNetFormat(dateTimeValue, stringBuilder.ToString()));
			}
			return stringBuilder2.ToString();
		}
	}

	private static string ConvertVisioDateTimeformatToNetFormat(double dateTimeValue, string visioFormatStr)
	{
		switch (visioFormatStr)
		{
		case "c":
		{
			if (TDateTime.SplitDateTimePart(dateTimeValue, out var _) == 0.0)
			{
				return "d";
			}
			return "G";
		}
		case "C":
			return "dddd, MMMM dd, yyyy hh:mm:ss tt";
		case "w":
			return "ddd";
		case "ww":
			return "dddd";
		case "ddddd":
			return "d";
		case "dddddd":
			return "D";
		case "T":
			return "T";
		default:
			if (visioFormatStr.Length == 1)
			{
				return "%" + visioFormatStr;
			}
			return visioFormatStr;
		}
	}

	private static string ConvertMSODateTimeformatToVisioFormat(string msoFormatStr)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = -1;
		int num2 = 0;
		int num3 = 0;
		checked
		{
			while ((num = msoFormatStr.IndexOf("{{", num3, StringComparison.OrdinalIgnoreCase)) >= 0)
			{
				if ((num2 = msoFormatStr.IndexOf("}}", num, StringComparison.OrdinalIgnoreCase)) <= num)
				{
					stringBuilder.Append(msoFormatStr.Substring(num3 + 2, msoFormatStr.Length - num3 - 2));
					num3 = num + 1;
					continue;
				}
				if (num > 0)
				{
					int num4 = ((num3 != 0) ? (num3 + 2) : 0);
					stringBuilder.Append(msoFormatStr.Substring(num4, num - num4));
				}
				stringBuilder.Append(msoFormatStr.Substring(num + 2, num2 - num - 2));
				num3 = num2;
			}
			if (num2 > 0 && num2 < msoFormatStr.Length - 2)
			{
				stringBuilder.Append(msoFormatStr.Substring(num2 + 2, msoFormatStr.Length - num2 - 2));
			}
			if (stringBuilder.Length > 0)
			{
				return stringBuilder.ToString();
			}
			return msoFormatStr;
		}
	}

	private static string FormatDuration(double dateTimeValue, ref string format)
	{
		byte allDurationMasks = GetAllDurationMasks(format);
		if (allDurationMasks == 0)
		{
			return format;
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		int num = -1;
		int num2 = 0;
		int num3 = 0;
		checked
		{
			while ((num = format.IndexOf("[", num3, StringComparison.OrdinalIgnoreCase)) >= 0 && (num2 = format.IndexOf("]", num, StringComparison.OrdinalIgnoreCase)) > num)
			{
				byte durMask = 0;
				double num4 = dateTimeValue;
				string text = format.Substring(num + 1, num2 - num - 1);
				durMask = GetDurationMask(durMask, text);
				num4 = AdjustDateTimeValue(dateTimeValue, allDurationMasks, durMask);
				if (num > 0)
				{
					int num5 = ((num3 != 0) ? (num3 + 1) : 0);
					stringBuilder.Append(format.Substring(num5, num - num5));
					stringBuilder2.Append(format.Substring(num5, num - num5));
				}
				double num6 = Math.Floor(num4);
				string text2 = "0";
				if (text.Length == 2)
				{
					text2 = "00";
				}
				stringBuilder.Append(num6.ToString(text2, CultureInfo.InvariantCulture));
				num3 = num2;
			}
			if (num2 > 0 && num2 < format.Length - 1)
			{
				stringBuilder.Append(format.Substring(num2 + 1, format.Length - num2 - 1));
				stringBuilder2.Append(format.Substring(num2 + 1, format.Length - num2 - 1));
			}
			if (stringBuilder.Length > 0)
			{
				format = stringBuilder.ToString();
			}
			return stringBuilder2.ToString();
		}
	}

	private static double AdjustDateTimeValue(double dateTimeValue, byte durMasks, byte curDurMask)
	{
		long datePart;
		double num = TDateTime.SplitDateTimePart(dateTimeValue, out datePart);
		double num2 = dateTimeValue;
		if ((durMasks & 0x20) != 0 && curDurMask < 32)
		{
			num2 = num + (double)(Convert.ToInt64(dateTimeValue) % 365);
		}
		if ((durMasks & 0x10) != 0 && curDurMask < 16)
		{
			num2 = num + (double)(Convert.ToInt64(dateTimeValue) % 7);
		}
		if ((durMasks & 8) != 0 && curDurMask < 8)
		{
			num2 = num;
		}
		if ((durMasks & 4) != 0 && curDurMask < 4)
		{
			num2 = TDateTime.SplitDateTimePart(num * 24.0, out datePart) / 24.0;
		}
		if ((durMasks & 2) != 0 && curDurMask < 2)
		{
			num2 = TDateTime.SplitDateTimePart(num * 1440.0, out datePart) / 1440.0;
		}
		switch (curDurMask)
		{
		case 32:
			num2 /= 365.0;
			break;
		case 16:
			num2 /= 7.0;
			break;
		case 4:
			num2 *= 24.0;
			break;
		case 2:
			num2 *= 1440.0;
			break;
		case 1:
			num2 *= 86400.0;
			break;
		}
		return num2;
	}

	private static byte GetAllDurationMasks(string format)
	{
		byte b = 0;
		int num = -1;
		int num2 = 0;
		int startIndex = 0;
		while ((num = format.IndexOf("[", startIndex, StringComparison.OrdinalIgnoreCase)) >= 0 && (num2 = format.IndexOf("]", num, StringComparison.OrdinalIgnoreCase)) > num)
		{
			string durString = checked(format.Substring(num + 1, num2 - num - 1));
			b = GetDurationMask(b, durString);
			startIndex = num2;
		}
		return b;
	}

	private static byte GetDurationMask(byte durMask, string durString)
	{
		checked
		{
			switch (durString)
			{
			case "y":
			case "Y":
			case "yy":
			case "YY":
				durMask |= 0x20;
				break;
			case "w":
			case "W":
			case "ww":
			case "WW":
				durMask |= 0x10;
				break;
			case "d":
			case "D":
			case "dd":
			case "DD":
				durMask |= 8;
				break;
			case "h":
			case "H":
			case "hh":
			case "HH":
				durMask |= 4;
				break;
			case "m":
			case "mm":
				durMask |= 2;
				break;
			case "s":
			case "ss":
				durMask |= 1;
				break;
			}
			return durMask;
		}
	}

	private static bool IsDateTimeChar(char c)
	{
		return "hHmMsSdDyYtTgGnNeEwWcC".Contains(c.ToString());
	}
}
