using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Project.Library;

namespace Microsoft.Office.Project.Conversion;

public class DateConverter
{
	private static readonly char[] delimiters = new char[4] { ' ', '.', '"', '\'' };

	private static readonly char[] yearFormatters = new char[2] { 'y', 'Y' };

	private static readonly string shortDayFormatter = "ddd";

	private TextConverter textConverter;

	private Dictionary<CultureInfo, Dictionary<string, DayOfWeek>> dayOfWeekCache;

	private static uint DUR_MULTIPLIER = 10u;

	public bool ConstrainToProjectRange
	{
		get
		{
			return textConverter.Configuration.DateConstrainToProjectRange;
		}
		set
		{
			textConverter.Configuration.DateConstrainToProjectRange = value;
		}
	}

	public DateFormatType DefaultFormat
	{
		get
		{
			return textConverter.Configuration.DateDefaultFormat;
		}
		set
		{
			textConverter.Configuration.DateDefaultFormat = value;
		}
	}

	public bool RoundToMinute
	{
		get
		{
			return textConverter.Configuration.DateRoundToMinute;
		}
		set
		{
			textConverter.Configuration.DateRoundToMinute = value;
		}
	}

	public DateConverter(TextConverter textConverter)
	{
		this.textConverter = textConverter;
		dayOfWeekCache = new Dictionary<CultureInfo, Dictionary<string, DayOfWeek>>(1);
	}

	public string Format(DateTime date, string formatString)
	{
		return Format(date, formatString, 0, 0);
	}

	public string Format(DateTime date, string formatString, int firstDayOfWeek, int firstWeekOfYear)
	{
		if (ConstrainToProjectRange)
		{
			bool valid = true;
			date = Utilities.ConstrainDateTime(date, ref valid);
			if (!valid)
			{
				return textConverter.InvalidDate;
			}
		}
		if (string.IsNullOrEmpty(formatString))
		{
			return CompleteDateTime(date);
		}
		StringBuilder stringBuilder = new StringBuilder();
		int position = 0;
		while (position < formatString.Length)
		{
			string text = NextFormatToken(formatString, ref position);
			if (!string.IsNullOrEmpty(text) && text[0] == '*')
			{
				text = "*";
			}
			switch (text)
			{
			case "n":
				stringBuilder.Append(date.Minute.ToString(CultureInfo.InvariantCulture));
				break;
			case "h":
				stringBuilder.Append(date.Hour.ToString(CultureInfo.InvariantCulture));
				break;
			case "m":
				stringBuilder.Append(date.Month.ToString(CultureInfo.InvariantCulture));
				break;
			case "d":
				stringBuilder.Append(date.Day.ToString(CultureInfo.InvariantCulture));
				break;
			case "y":
				stringBuilder.Append(" ");
				break;
			case "q":
				stringBuilder.Append((date.Month / 4 + 1).ToString(CultureInfo.InvariantCulture));
				break;
			case "w":
				stringBuilder.Append(((int)(date.DayOfWeek + 7 - firstDayOfWeek) % 7 + 1).ToString(CultureInfo.InvariantCulture));
				break;
			case "ww":
			{
				int num = (int)(date.AddDays(1 - date.DayOfYear).DayOfWeek + 7 - firstDayOfWeek) % 7 + 1;
				int num2 = (date.DayOfYear + num - 1) / 7 + 1;
				if (firstWeekOfYear > 0)
				{
					num2 -= firstWeekOfYear;
				}
				stringBuilder.Append(num2.ToString(CultureInfo.InvariantCulture));
				break;
			}
			case "mm":
				text = "MM";
				stringBuilder.Append(date.ToString(text, CultureInfo.InvariantCulture));
				break;
			case "mmm":
				text = "MMM";
				stringBuilder.Append(date.ToString(text, CultureInfo.InvariantCulture));
				break;
			case "mmmm":
				text = "MMMM";
				stringBuilder.Append(date.ToString(text, CultureInfo.InvariantCulture));
				break;
			case "c":
				stringBuilder.Append(CompleteDateTime(date));
				break;
			case "ss":
			case "hh":
			case "dd":
			case "ddd":
			case "dddd":
			case "yy":
			case "yyyy":
				stringBuilder.Append(date.ToString(text, CultureInfo.InvariantCulture));
				break;
			case "yyy":
				stringBuilder.Append(date.ToString("yy", CultureInfo.InvariantCulture));
				stringBuilder.Append("y");
				break;
			default:
				stringBuilder.Append(text);
				break;
			case "*":
				break;
			}
		}
		return stringBuilder.ToString();
	}

	private string CompleteDateTime(DateTime date)
	{
		return ToString(date, DateFormatType.ShortDateTime);
	}

	private string NextFormatToken(string formatString, ref int position)
	{
		if (formatString == null || position >= formatString.Length)
		{
			return "";
		}
		int num = position;
		char c = formatString[position];
		if (IsFormatSpecifierChar(c))
		{
			position++;
			while (position < formatString.Length && IsFormatSpecifierContinuationChar(c, formatString[position], position - num + 1))
			{
				c = formatString[position++];
			}
		}
		else
		{
			position++;
			while (position < formatString.Length && !IsFormatSpecifierChar(formatString[position]))
			{
				position++;
			}
		}
		return formatString.Substring(num, position - num);
	}

	private bool IsFormatSpecifierChar(char c)
	{
		if (c != 'd' && c != 'm' && c != 'y' && c != 'h' && c != 'w' && c != 'n' && c != 'c' && c != 'q' && c != 's')
		{
			return c == '*';
		}
		return true;
	}

	private bool IsFormatSpecifierContinuationChar(char p, char c, int len)
	{
		if ((p != '*' || len > 2) && ((c != 'd' && c != 'm' && c != 'y') || p != c || len > 4))
		{
			if ((c == 'y' || c == 'w' || c == 'h' || c == 's' || c == 'm') && p == c)
			{
				return len <= 2;
			}
			return false;
		}
		return true;
	}

	public DateTime Parse(string s)
	{
		textConverter.SetStatus(ParseCore(s, tryParse: false, MissingTimeAction.DefaultStart, out var result), throwOnFatalError: true);
		return result;
	}

	public DateTime Parse(string s, MissingTimeAction missingTimeAction)
	{
		textConverter.SetStatus(ParseCore(s, tryParse: false, missingTimeAction, out var result), throwOnFatalError: true);
		return result;
	}

	public DateTime ParseWinProjDateValue(uint dval)
	{
		uint num = dval >> 16;
		uint num2 = (dval & 0xFFFF) / DUR_MULTIPLIER;
		uint num3 = num2 / 60;
		uint num4 = num2 % 60;
		return new DateTime(1984, 1, 1, 0, 0, 0).AddDays(num - 1).AddHours(num3).AddMinutes(num4);
	}

	public bool TryParse(string s, MissingTimeAction missingTimeAction, out DateTime result)
	{
		return TryParseReturnStatus(s, missingTimeAction, out result) == TextConversionStatus.Success;
	}

	public TextConversionStatus TryParseReturnStatus(string s, MissingTimeAction missingTimeAction, out DateTime result)
	{
		TextConversionStatus textConversionStatus = ParseCore(s, tryParse: true, missingTimeAction, out result);
		textConverter.SetStatus(textConversionStatus, throwOnFatalError: false);
		return textConversionStatus;
	}

	private TextConversionStatus ParseCore(string s, bool tryParse, MissingTimeAction missingTimeAction, out DateTime result)
	{
		result = DateTime.MinValue;
		TextConversionStatus status = TextConversionStatus.Success;
		s = Preparse(s, tryParse, ref status);
		if (!DateTime.TryParse(s, textConverter.DateFormat, DateTimeStyles.NoCurrentDateDefault, out result))
		{
			s = Utilities.NormalizeNumbers(s, textConverter.LocaleCulture);
			try
			{
				result = DateTime.Parse(s, textConverter.DateFormat, DateTimeStyles.NoCurrentDateDefault);
			}
			catch (FormatException)
			{
				status = TextConversionStatus.ParseFailure;
			}
		}
		if (status == TextConversionStatus.ParseFailure)
		{
			status = CustomParse(s, ref result);
		}
		if (status == TextConversionStatus.Success)
		{
			if (RoundToMinute)
			{
				if (result.Second < 30)
				{
					result = new DateTime(result.Ticks - result.Ticks % 600000000);
				}
				else
				{
					result = new DateTime(result.Ticks + TimeSpan.FromSeconds(30.0).Ticks - result.Ticks % 600000000);
				}
			}
			if (result.Date == result && !HasTimePart(s))
			{
				switch (missingTimeAction)
				{
				case MissingTimeAction.DefaultStart:
					result = result.AddSeconds(textConverter.Configuration.DateDefaultStartSecs);
					break;
				case MissingTimeAction.DefaultFinish:
					result = result.AddSeconds(textConverter.Configuration.DateDefaultFinishSecs);
					break;
				}
			}
			if (!s.Contains(result.Year.ToString(textConverter.LocaleCulture)))
			{
				int num = result.Year % 100;
				int num2 = ((num >= 84 && num <= 99) ? (1900 + num) : (2000 + num));
				if (result.Year != num2)
				{
					if (tryParse)
					{
						try
						{
							result = new DateTime(num2, result.Month, result.Day, result.Hour, result.Minute, result.Second, result.Millisecond);
						}
						catch (ArgumentException)
						{
							status = TextConversionStatus.ParseFailure;
						}
					}
					else
					{
						result = new DateTime(num2, result.Month, result.Day, result.Hour, result.Minute, result.Second, result.Millisecond);
					}
				}
			}
		}
		else if (!tryParse)
		{
			throw new FormatException();
		}
		if (ConstrainToProjectRange && status == TextConversionStatus.Success)
		{
			bool valid = true;
			result = Utilities.ConstrainDateTime(result, ref valid);
			if (!valid)
			{
				status = TextConversionStatus.DateOutOfRange;
			}
		}
		return status;
	}

	public bool HasTimePart(string input)
	{
		string text = input.ToLower(textConverter.LocaleCulture);
		if (text.Contains(textConverter.DateFormat.TimeSeparator))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(textConverter.DateFormat.AMDesignator) && text.Contains(textConverter.DateFormat.AMDesignator.ToLower(textConverter.LocaleCulture)))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(textConverter.DateFormat.PMDesignator) && text.Contains(textConverter.DateFormat.PMDesignator.ToLower(textConverter.LocaleCulture)))
		{
			return true;
		}
		return false;
	}

	public string ToString(object value)
	{
		return ToString(value, DefaultFormat);
	}

	public string ToString(object value, DateFormatType format)
	{
		string result = null;
		if ((value is string && textConverter.IsSuccess(ParseCore((string)value, tryParse: true, MissingTimeAction.DefaultStart, out var result2))) || Utilities.ConvertToDateTime(value, out result2, textConverter.LocaleCulture))
		{
			ToStringCore(result2, format, out result);
		}
		if (result == null)
		{
			result = textConverter.ErrorText;
		}
		return result;
	}

	public DateTime ParseOrConvertDateTimeValue(object value)
	{
		if (value is DateTime)
		{
			return (DateTime)value;
		}
		DateTime result = DateTime.MinValue;
		if (value is string)
		{
			ParseCore((string)value, tryParse: true, MissingTimeAction.DefaultStart, out result);
		}
		else
		{
			Utilities.ConvertToDateTime(value, out result, textConverter.LocaleCulture);
		}
		return result;
	}

	private TextConversionStatus ToStringCore(DateTime value, DateFormatType format, out string result)
	{
		if (value == Constants.BadDate || value == Constants.BadDate2)
		{
			result = string.Empty;
		}
		else
		{
			if (RoundToMinute && value.Second >= 30)
			{
				value = value.AddSeconds(30.0);
			}
			string formatString = GetFormatString(value, format);
			if (formatString != null)
			{
				result = value.ToString(formatString, textConverter.DateFormat);
			}
			else
			{
				result = CompleteDateTime(value);
			}
		}
		return TextConversionStatus.Success;
	}

	private Dictionary<string, DayOfWeek> EnsureDayOfWeekCache()
	{
		CultureInfo localeCulture = textConverter.LocaleCulture;
		if (!dayOfWeekCache.TryGetValue(localeCulture, out var value))
		{
			value = new Dictionary<string, DayOfWeek>();
			DateTime dateTime = DateTime.Today;
			int num = 0;
			while (num < 7)
			{
				value[dateTime.ToString("ddd", textConverter.DateFormat).ToLowerInvariant()] = dateTime.DayOfWeek;
				value[dateTime.ToString("dddd", textConverter.DateFormat).ToLowerInvariant()] = dateTime.DayOfWeek;
				num++;
				dateTime = dateTime.AddDays(1.0);
			}
			dayOfWeekCache[localeCulture] = value;
		}
		return value;
	}

	private TextConversionStatus CustomParse(string s, ref DateTime result)
	{
		DayOfWeek dayOfWeek = DayOfWeek.Sunday;
		TextConversionStatus result2 = TextConversionStatus.ParseFailure;
		string[] array = s.Split(delimiters);
		if (array.Length > 2)
		{
			return result2;
		}
		if (array.Length == 2)
		{
			Dictionary<string, DayOfWeek> dictionary = EnsureDayOfWeekCache();
			array[0] = array[0].ToLowerInvariant();
			if (dictionary.ContainsKey(array[0]))
			{
				result2 = TextConversionStatus.Success;
				s = array[1];
				dayOfWeek = dictionary[array[0]];
			}
		}
		if (short.TryParse(s, NumberStyles.Integer, textConverter.NumberFormat, out var result3))
		{
			result = DateTime.Today;
			try
			{
				result = new DateTime(result.Year, result.Month, result3);
				dayOfWeek = result.DayOfWeek;
				result2 = TextConversionStatus.Success;
			}
			catch (ArgumentException)
			{
			}
		}
		if (dayOfWeek != result.DayOfWeek)
		{
			result2 = TextConversionStatus.DayOfWeekMismatch;
		}
		return result2;
	}

	private string Preparse(string s, bool tryParse, ref TextConversionStatus status)
	{
		bool flag = false;
		for (int i = 0; i < s.Length; i++)
		{
			if (s[i] == '#')
			{
				status = TextConversionStatus.ParseFailure;
				if (!tryParse)
				{
					throw new FormatException("Invalid character in date string.");
				}
				continue;
			}
			int num = 0;
			while (!flag && num < delimiters.Length)
			{
				if (s[i] == delimiters[num])
				{
					flag = true;
				}
				num++;
			}
		}
		if (flag)
		{
			char[] array = new char[s.Length];
			for (int j = 0; j < s.Length; j++)
			{
				array[j] = s[j];
				int num2 = 0;
				while (!flag && num2 < delimiters.Length)
				{
					if (s[j] == delimiters[num2])
					{
						array[j] = ' ';
						break;
					}
					num2++;
				}
			}
			s = new string(array);
		}
		return s;
	}

	private string GetFormatString(DateTime value, DateFormatType format)
	{
		string text = null;
		switch (format)
		{
		case DateFormatType.ShortDate:
			return "d";
		case DateFormatType.ShortTime:
			return "t";
		case DateFormatType.ShortDateTime:
			return "g";
		case DateFormatType.LongDate:
			return "D";
		case DateFormatType.LongDateTime:
			return "f";
		case DateFormatType.WeekdayDayMonth:
		{
			DateTimeFormatInfo dateFormat = textConverter.DateFormat;
			text = dateFormat.ShortDatePattern;
			int num = text.IndexOfAny(yearFormatters);
			int num2 = text.LastIndexOfAny(yearFormatters);
			if (num > -1)
			{
				string text2 = "";
				string text3 = "";
				bool flag = false;
				if (num > 0)
				{
					text2 = text.Substring(0, num);
					int num3 = text2.LastIndexOf(dateFormat.DateSeparator, StringComparison.Ordinal);
					if (num3 + dateFormat.DateSeparator.Length == text2.Length)
					{
						text2 = text2.Substring(0, text2.Length - dateFormat.DateSeparator.Length);
						flag = true;
					}
				}
				if (num2 + dateFormat.DateSeparator.Length < text.Length)
				{
					text3 = text.Substring(num2 + 1);
					if (!flag && text3.IndexOf(dateFormat.DateSeparator, StringComparison.Ordinal) == 0)
					{
						text3 = text3.Substring(dateFormat.DateSeparator.Length);
						flag = true;
					}
				}
				text = text2 + text3;
			}
			return GetWeekdayDayMonthFormatOrder(dateFormat) ? (shortDayFormatter + " " + text) : (text + " " + shortDayFormatter);
		}
		case DateFormatType.MonthDay:
			return "m";
		case DateFormatType.YearMonth:
			return "y";
		case DateFormatType.Sortable:
			return "s";
		case DateFormatType.SmartShortDateTime:
			if (value.TimeOfDay == new TimeSpan(0, 0, 0))
			{
				return GetFormatString(value, DateFormatType.ShortDate);
			}
			return GetFormatString(value, DateFormatType.ShortDateTime);
		case DateFormatType.GeneralLongDateTime:
			return "G";
		default:
			throw new ArgumentException("Invalid DateFormatType.");
		}
	}

	private static bool GetWeekdayDayMonthFormatOrder(DateTimeFormatInfo dtInfo)
	{
		string[] allDateTimePatterns = dtInfo.GetAllDateTimePatterns('D');
		for (int i = 0; i < allDateTimePatterns.Length; i++)
		{
			int num = allDateTimePatterns[i].IndexOfAny(yearFormatters);
			if (num != -1)
			{
				int num2 = allDateTimePatterns[i].IndexOf(shortDayFormatter, StringComparison.Ordinal);
				if (num2 != -1)
				{
					return num2 < num;
				}
			}
		}
		return true;
	}
}
