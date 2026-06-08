using System;
using System.Globalization;
using System.Text;
using System.Threading;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal sealed class FormulaConvert
{
	private const char NumberBaseChar = '&';

	private const char HexFormattingChar = 'h';

	private const char OctFormattingChar = 'o';

	private const int TicksPerSecond = 6;

	private const double DoubleEpsilon = 1E-05;

	private const long TimeSpanTicks = 60000000L;

	public const int MaxStringLength = 256;

	private static readonly NumberStyles HexNumberStyle = NumberStyles.AllowTrailingWhite | NumberStyles.AllowHexSpecifier;

	internal static readonly DateTime InternalBaseDate = new DateTime(1900, 1, 1);

	internal static readonly DateTime WinProjBaseDate = new DateTime(1899, 12, 30);

	private static readonly char[] trimChars = new char[4] { ' ', '\t', '\n', '\r' };

	public static readonly DateTime MaxFormulaResultDate = WinConst.s_max_date.AddDays(-1.0).AddMinutes(-1.0).AddTicks(60000000L);

	private FormulaConvert()
	{
	}

	public static DateTime ConstrainDateTime(DateTime date)
	{
		if (date < WinConst.s_min_date || date >= WinConst.s_max_date.Date)
		{
			return WinConst.s_bad_date;
		}
		return date;
	}

	public static DateTime ConstrainDateTime(DateTime date, ref bool valid)
	{
		return Microsoft.Office.Project.Conversion.Utilities.ConstrainDateTime(date, ref valid);
	}

	private static object ConstrainDateTimeToNull(object value)
	{
		DateTime? dateTime = value as DateTime?;
		if (dateTime.HasValue && ConstrainDateTime(dateTime.Value) == WinConst.s_bad_date)
		{
			return null;
		}
		return value;
	}

	public static object ConstrainNumber(double number)
	{
		if (number <= -1000000000000.0 || number >= 1000000000000.0 || double.IsNaN(number))
		{
			return null;
		}
		return number;
	}

	public static object Constrain(TextConverter textConverter, object value)
	{
		if (value is DateTime)
		{
			return ConstrainDateTime((DateTime)value);
		}
		if (IsNumeric(textConverter, value))
		{
			return ConstrainNumber(ToNumber(textConverter, value));
		}
		return value;
	}

	public static object ConvertToFieldType(TextConverter textConverter, object result, FieldType fieldType)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if (IsNumber(result))
		{
			result = ConstrainNumber(ToNumber(textConverter, result));
		}
		if (result == null)
		{
			return null;
		}
		switch (fieldType)
		{
		case FieldType.Cost:
			result = ToCurrency(textConverter, result);
			break;
		case FieldType.Date:
		{
			bool flag = false;
			if (IsNumber(result))
			{
				result = ConvertDoubleToDate((double)result);
				flag = true;
			}
			else if (result is string)
			{
				flag = textConverter.Date.TryParse(result.ToString(), MissingTimeAction.DefaultStart, out var result2);
				result = result2;
			}
			else if (result is DateTime)
			{
				flag = true;
			}
			else if (result is AbsDateTime val && !((AbsDateTime)(ref val)).IsNA)
			{
				result = ((AbsDateTime)(ref val)).ToDateTime();
				flag = true;
			}
			result = (flag ? ((object)ConstrainDateTime((DateTime)result)) : null);
			break;
		}
		case FieldType.Duration:
		{
			bool valid2 = true;
			if (result is string s)
			{
				valid2 = textConverter.Duration.TryParse(s, out int result3);
				result = result3 / 10;
			}
			else
			{
				result = ToInt32(textConverter, result, ref valid2);
			}
			if (!valid2)
			{
				result = null;
			}
			break;
		}
		case FieldType.Flag:
		{
			bool valid = true;
			result = ToFlag(textConverter, result, anyTextIsTrue: false, parseText: true, ref valid);
			if (!valid)
			{
				result = null;
			}
			break;
		}
		case FieldType.Number:
		{
			result = ((!IsNumeric(textConverter, result) && !(result is DateTime)) ? ((!(result is string) || !TryParseNumericString(textConverter, result.ToString(), HexParseInfo.DoNotParse, out var number)) ? null : ((object)number)) : ConstrainNumber(ToNumber(textConverter, result)));
			break;
		}
		case FieldType.Text:
			if (result != null)
			{
				if (result is DateTime)
				{
					result = ConstrainDateTime((DateTime)result);
				}
				result = ToString(textConverter, result);
			}
			break;
		}
		return result;
	}

	public static double? ConvertDateToDouble(DateTime dt)
	{
		if (dt == WinConst.s_bad_date)
		{
			return null;
		}
		TimeSpan timeSpan = dt.Subtract(InternalBaseDate);
		return (double)timeSpan.Days + ((double)timeSpan.Hours + ((double)timeSpan.Minutes + (double)timeSpan.Seconds / 60.0) / 60.0) / 24.0;
	}

	public static DateTime ConvertDoubleToDate(double value)
	{
		return new DateTime(1900, 1, 1).AddDays(value);
	}

	public static object Divide(TextConverter textConverter, object value, int scaling)
	{
		if (value == null)
		{
			return null;
		}
		if (value is TimeSpan timeSpan)
		{
			return new TimeSpan(timeSpan.Ticks / scaling);
		}
		if (IsNumeric(textConverter, value))
		{
			return ToNumber(textConverter, value) / (double)scaling;
		}
		return null;
	}

	public static bool IsNull(object value)
	{
		return value == null;
	}

	public static bool IsNumber(object value)
	{
		if (value != null)
		{
			if (!(value is short) && !(value is int) && !(value is long) && !(value is float) && !(value is double) && !(value is decimal) && !(value is ushort) && !(value is uint))
			{
				return value is ulong;
			}
			return true;
		}
		return false;
	}

	public static bool IsNumeric(TextConverter textConverter, object value)
	{
		bool valid = true;
		ToNumber(textConverter, value, HexParseInfo.Int32, allowText: true, ref valid);
		return valid;
	}

	public static bool IsNumeric(TextConverter textConverter, object value, HexParseInfo hexParseInfo)
	{
		bool valid = true;
		ToNumber(textConverter, value, hexParseInfo, allowText: true, ref valid);
		return valid;
	}

	public static bool IsNumericString(TextConverter textConverter, string text, HexParseInfo hexParseInfo)
	{
		double number;
		return TryParseNumericString(textConverter, text, hexParseInfo, out number);
	}

	public static bool IsNumericString(TextConverter textConverter, string text)
	{
		double number;
		return TryParseNumericString(textConverter, text, HexParseInfo.Int32, out number);
	}

	public static object ToByte(TextConverter textConverter, object value)
	{
		bool valid = true;
		int num = ToInt32(textConverter, value, ref valid);
		if (valid && num >= 0 && num <= 255)
		{
			return (byte)num;
		}
		return null;
	}

	public static decimal ToCurrency(TextConverter textConverter, object value)
	{
		if (value == null)
		{
			return 0m;
		}
		decimal num = 0m;
		try
		{
			if (value is DateTime)
			{
				return System.Convert.ToDecimal(ToNumber(textConverter, (DateTime)value), NumberFormatInfo.InvariantInfo);
			}
			return System.Convert.ToDecimal(value, NumberFormatInfo.InvariantInfo);
		}
		catch (Exception)
		{
			return 0m;
		}
	}

	public static DateTime ToDate(TextConverter textConverter, object value, ref bool valid)
	{
		return ToDate(textConverter, MissingTimeAction.None, value, ref valid);
	}

	public static DateTime ToDate(TextConverter textConverter, MissingTimeAction missingTimeAction, object value, ref bool valid)
	{
		if (value is DateTime)
		{
			return (DateTime)value;
		}
		if (value is string && DateTime.TryParse(value.ToString(), textConverter.DateFormat, DateTimeStyles.NoCurrentDateDefault, out var result))
		{
			return result;
		}
		if (IsNumeric(textConverter, value))
		{
			try
			{
				return InternalBaseDate.AddDays(ToNumber(textConverter, value));
			}
			catch (ArgumentOutOfRangeException)
			{
				valid = false;
				return WinConst.s_bad_date;
			}
		}
		valid = false;
		return WinConst.s_bad_date;
	}

	public static TimeSpan ToDuration(TextConverter textConverter, object value, bool alignToProjectResolution, ref bool valid)
	{
		if (value is TimeSpan)
		{
			if (alignToProjectResolution)
			{
				return new TimeSpan(((TimeSpan)value).Ticks / 60000000 * 60000000);
			}
			return new TimeSpan(((TimeSpan)value).Ticks / 6 * 6);
		}
		if (value is DateTime)
		{
			valid = false;
			return TimeSpan.Zero;
		}
		bool flag = IsNumeric(textConverter, value);
		if (value is string && textConverter.Duration.TryParse(value.ToString(), out int result))
		{
			return TimeSpan.FromSeconds(result * 6);
		}
		if (flag)
		{
			double num = ToNumber(textConverter, value);
			if (num >= (double)(-((RelTime)(ref WinConst.s_max_duration)).Minutes) && num <= (double)((RelTime)(ref WinConst.s_max_duration)).Minutes)
			{
				return TimeSpan.FromMinutes(num);
			}
		}
		valid = false;
		return TimeSpan.Zero;
	}

	public static bool ToFlag(TextConverter textConverter, object value, ref bool valid)
	{
		return ToFlag(textConverter, value, anyTextIsTrue: true, parseText: false, ref valid);
	}

	public static bool ToFlag(TextConverter textConverter, object value, bool anyTextIsTrue, bool parseText, ref bool valid)
	{
		bool result = false;
		string text = value as string;
		if (value is TimeSpan)
		{
			return (TimeSpan)value == TimeSpan.Zero;
		}
		if (value is bool)
		{
			return System.Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
		if (!string.IsNullOrEmpty(text) && anyTextIsTrue)
		{
			result = value != null;
		}
		else if (!string.IsNullOrEmpty(text) && parseText)
		{
			if (IsNumeric(textConverter, value))
			{
				valid &= TryParseIntegerString(text, out var number);
				if (valid)
				{
					switch (number)
					{
					case 1:
						result = true;
						break;
					case 0:
						result = false;
						break;
					default:
						valid = false;
						break;
					}
				}
			}
			else
			{
				valid &= textConverter.YesNo.TryParse(text, out result);
			}
		}
		else
		{
			if (IsNumeric(textConverter, value))
			{
				return System.Convert.ToBoolean(ToNumber(textConverter, value), CultureInfo.InvariantCulture);
			}
			if (!parseText && !string.IsNullOrEmpty(text))
			{
				valid &= bool.TryParse(text, out result);
			}
			else
			{
				valid = false;
			}
		}
		return result;
	}

	public static short ToInt16(TextConverter textConverter, object value, ref bool valid)
	{
		double num = Math.Round(ToNumber(textConverter, value, HexParseInfo.Int16, allowText: true, ref valid));
		if (num < -32768.0 || num > 32767.0)
		{
			valid = false;
		}
		return (short)num;
	}

	public static int ToInt32(TextConverter textConverter, object value, ref bool valid)
	{
		double num = Math.Round(ToNumber(textConverter, value, HexParseInfo.Int32, allowText: true, ref valid));
		if (num < -2147483648.0 || num > 2147483647.0)
		{
			valid = false;
		}
		return (int)num;
	}

	public static double ToNumber(TextConverter textConverter, object value)
	{
		return ToNumber(textConverter, value, HexParseInfo.Int32, allowText: true);
	}

	public static double ToNumber(TextConverter textConverter, object value, bool allowText)
	{
		return ToNumber(textConverter, value, HexParseInfo.Int32, allowText);
	}

	public static double ToNumber(TextConverter textConverter, object value, HexParseInfo hexParseInfo, bool allowText)
	{
		bool valid = true;
		return ToNumber(textConverter, value, hexParseInfo, allowText, ref valid);
	}

	public static double ToNumber(TextConverter textConverter, object value, HexParseInfo hexParseInfo, bool allowText, ref bool valid)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		double number = 0.0;
		bool flag = true;
		if (value == null)
		{
			valid = false;
		}
		else if (value is DateTime)
		{
			number = ToNumber((DateTime)value);
		}
		else if (value is AbsDateTime val)
		{
			number = ToNumber(((AbsDateTime)(ref val)).ToDateTime());
		}
		else if (value is TimeSpan timeSpan)
		{
			number = timeSpan.TotalMinutes;
		}
		else if (value is RelTime)
		{
			number = (double)((RelTime)value).Units / (double)Microsoft.Office.Project.Library.Constants.UnitsPerMinute;
		}
		else if (value is bool)
		{
			number = (((bool)value) ? (-1.0) : 0.0);
		}
		else
		{
			flag = false;
		}
		if (!flag && allowText && value is string)
		{
			flag = true;
			if (!TryParseNumericString(textConverter, value.ToString(), hexParseInfo, out number))
			{
				valid = false;
				number = 0.0;
			}
		}
		if (!flag && valid)
		{
			try
			{
				number = System.Convert.ToDouble(value, NumberFormatInfo.InvariantInfo);
			}
			catch (FormatException)
			{
				valid = false;
				number = 0.0;
			}
			catch (InvalidCastException)
			{
				valid = false;
				number = 0.0;
			}
		}
		return number;
	}

	public static double ToNumber(DateTime value)
	{
		double? num = ConvertDateToDouble(value);
		if (!num.HasValue)
		{
			num = 0.0;
		}
		return num.Value;
	}

	public static string ToString(TextConverter textConverter, object value)
	{
		if (value != null)
		{
			if (value is bool)
			{
				if (!(bool)value)
				{
					return "0";
				}
				return "-1";
			}
			if (value is DateTime dateTime)
			{
				if (dateTime == WinConst.s_bad_date)
				{
					return PSResourceManager.PSI.GetString("CUSTFLD_INVALID_DATE");
				}
				if (dateTime.Date == InternalBaseDate)
				{
					return dateTime.ToString("T", textConverter.DateFormat);
				}
				return textConverter.Date.ToString(value);
			}
			if (value is TimeSpan)
			{
				return textConverter.Number.ToString(((TimeSpan)value).TotalMinutes);
			}
			if (value is decimal)
			{
				return double.Parse(value.ToString()).ToString();
			}
			return value.ToString();
		}
		return string.Empty;
	}

	public static bool TryParseIntegerString(string text, out int number)
	{
		return int.TryParse(text, NumberStyles.Integer, Thread.CurrentThread.CurrentUICulture.NumberFormat, out number);
	}

	public static bool TryParseNumericString(TextConverter textConverter, string text, HexParseInfo hexParseInfo, out double number)
	{
		number = 0.0;
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		int i;
		for (i = 0; i < text.Length && char.IsWhiteSpace(text[i]); i++)
		{
		}
		if (i < text.Length)
		{
			if (hexParseInfo != HexParseInfo.DoNotParse && text[i] == '&' && i + 1 < text.Length)
			{
				i++;
				if (char.ToLowerInvariant(text[i]) == 'h' && i + 1 < text.Length)
				{
					return TryParseHexNumericString(text, i + 1, hexParseInfo, out number);
				}
				if (char.ToLowerInvariant(text[i]) == 'o' && i + 1 < text.Length)
				{
					return TryParseOctString(text.Substring(i + 1), out number);
				}
				return TryParseOctString(text.Substring(i), out number);
			}
			return textConverter.Number.TryParse((i == 0) ? text : text.Substring(i), out number);
		}
		return false;
	}

	public static bool TryParseHexNumericString(string text, int start, HexParseInfo hexParseInfo, out double number)
	{
		long result;
		bool flag = long.TryParse(text.Substring(start), HexNumberStyle, Thread.CurrentThread.CurrentUICulture.NumberFormat, out result);
		if ((result & 0x1111000000000000L) != 0)
		{
			flag = false;
		}
		if (flag)
		{
			text = text.Substring(start).TrimEnd(trimChars);
			if (hexParseInfo == HexParseInfo.Int16)
			{
				if (text.Length <= 4)
				{
					flag = short.TryParse(text, HexNumberStyle, Thread.CurrentThread.CurrentUICulture.NumberFormat, out var result2);
					result = result2;
				}
				else if (text.Length <= 8)
				{
					flag = int.TryParse(text, HexNumberStyle, Thread.CurrentThread.CurrentUICulture.NumberFormat, out var result3);
					if ((result3 & 0xFFFF0000u) > 0)
					{
						if ((result3 & 0xFFFF0000u) == 4294901760u)
						{
							result3 = (short)(result3 | -65536);
							if (result3 >= 0)
							{
								flag = false;
							}
						}
						else
						{
							flag = false;
						}
					}
					result = result3;
				}
				else if (text.Length <= 12)
				{
					text = text.Substring(text.Length - 4, 4);
					flag = short.TryParse(text, HexNumberStyle, Thread.CurrentThread.CurrentUICulture.NumberFormat, out var result4);
					result = result4;
				}
				else
				{
					flag = int.TryParse(text, HexNumberStyle, Thread.CurrentThread.CurrentUICulture.NumberFormat, out var result5);
					result = result5;
				}
			}
			else if (text.Length > 8)
			{
				flag = long.TryParse(text, HexNumberStyle, Thread.CurrentThread.CurrentUICulture.NumberFormat, out var result6);
				result = result6;
			}
			else
			{
				flag = int.TryParse(text, HexNumberStyle, Thread.CurrentThread.CurrentUICulture.NumberFormat, out var result7);
				result = result7;
			}
		}
		number = result;
		return flag;
	}

	public static bool FormulaEquals(TextConverter textConverter, object value1, object value2)
	{
		value1 = ConstrainDateTimeToNull(value1);
		value2 = ConstrainDateTimeToNull(value2);
		if (IsNumeric(textConverter, value1) && IsNumeric(textConverter, value2))
		{
			return Math.Abs(ToNumber(textConverter, value1) - ToNumber(textConverter, value2)) < 1E-05;
		}
		return value1?.Equals(value2) ?? (value2 == null);
	}

	public static object FormulaGreater(TextConverter textConverter, object value1, object value2)
	{
		if (KillSwitch.ComparisonHandleNonNumericValuesKillSwitch_IsActivated)
		{
			if (IsNumeric(textConverter, value1) && IsNumeric(textConverter, value2))
			{
				return ToNumber(textConverter, value1) > ToNumber(textConverter, value2);
			}
		}
		else
		{
			bool flag = IsNumeric(textConverter, value1);
			bool flag2 = IsNumeric(textConverter, value2);
			if (flag && flag2)
			{
				return ToNumber(textConverter, value1) > ToNumber(textConverter, value2);
			}
			if (flag)
			{
				return true;
			}
			if (flag2)
			{
				return false;
			}
		}
		return null;
	}

	public static object FormulaGreaterEqual(TextConverter textConverter, object value1, object value2)
	{
		if (IsNumeric(textConverter, value1) && IsNumeric(textConverter, value2))
		{
			return ToNumber(textConverter, value1) >= ToNumber(textConverter, value2);
		}
		return null;
	}

	public static object Add(TextConverter textConverter, object value1, object value2)
	{
		if (value1 == null || value2 == null)
		{
			return null;
		}
		if (value1 is TimeSpan)
		{
			if (value2 is TimeSpan)
			{
				return (TimeSpan)value1 + (TimeSpan)value2;
			}
			return null;
		}
		if (value1 is decimal && value2 is decimal)
		{
			try
			{
				return (decimal)value1 + (decimal)value2;
			}
			catch (OverflowException)
			{
				return null;
			}
		}
		bool valid = true;
		bool valid2 = true;
		double num = ToNumber(textConverter, value1, HexParseInfo.Int32, allowText: true, ref valid);
		double num2 = ToNumber(textConverter, value2, HexParseInfo.Int32, allowText: true, ref valid2);
		if (value1 is DateTime && valid2)
		{
			return ((DateTime)value1).AddDays(num2);
		}
		if (value2 is DateTime && valid)
		{
			return ((DateTime)value2).AddDays(num);
		}
		if (valid && valid2)
		{
			return num + num2;
		}
		return null;
	}

	public static object Subtract(TextConverter textConverter, object value1, object value2)
	{
		if (value1 == null || value2 == null)
		{
			return null;
		}
		if (value1 is TimeSpan)
		{
			if (value2 is TimeSpan)
			{
				return (TimeSpan)value1 - (TimeSpan)value2;
			}
			return null;
		}
		if (value1 is decimal && value2 is decimal)
		{
			try
			{
				return (decimal)value1 - (decimal)value2;
			}
			catch (OverflowException)
			{
				return null;
			}
		}
		bool valid = true;
		bool valid2 = true;
		double num = ToNumber(textConverter, value1, HexParseInfo.Int32, allowText: true, ref valid);
		double num2 = ToNumber(textConverter, value2, HexParseInfo.Int32, allowText: true, ref valid2);
		if (valid && valid2)
		{
			return num - num2;
		}
		return null;
	}

	public static object Multiply(TextConverter textConverter, object value1, object value2)
	{
		if (value1 == null || value2 == null)
		{
			return null;
		}
		if (value1 is decimal && value2 is decimal)
		{
			try
			{
				return (decimal)value1 * (decimal)value2;
			}
			catch (OverflowException)
			{
				return null;
			}
		}
		bool valid = true;
		bool valid2 = true;
		double num = ToNumber(textConverter, value1, HexParseInfo.Int32, allowText: true, ref valid);
		double num2 = ToNumber(textConverter, value2, HexParseInfo.Int32, allowText: true, ref valid2);
		if (valid && valid2)
		{
			return num * num2;
		}
		return null;
	}

	public static string NumberToOctString(int result, int maxValue, string negativeSign)
	{
		bool flag = false;
		if (result < 0)
		{
			result = -result;
			flag = true;
		}
		if (result == 0)
		{
			return "0";
		}
		if (result == int.MinValue)
		{
			return "20000000000";
		}
		if (result >= 0 && result <= maxValue)
		{
			int num = 1;
			int num2 = 1;
			while (num < result && num <= 268435455)
			{
				num *= 8;
				num2++;
			}
			StringBuilder stringBuilder = new StringBuilder(num2);
			while (num > 0)
			{
				int num3 = result / num;
				if (num3 > 0 || stringBuilder.Length > 0)
				{
					stringBuilder.Append(num3);
					result -= num * num3;
				}
				num /= 8;
			}
			if (flag)
			{
				return negativeSign + stringBuilder.ToString();
			}
			return stringBuilder.ToString();
		}
		return null;
	}

	public static bool TryParseOctString(string text, out double number)
	{
		bool flag = true;
		text = text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			flag = false;
		}
		number = 0.0;
		int num = 0;
		while (flag && num < text.Length)
		{
			double numericValue = char.GetNumericValue(text, num);
			flag = numericValue >= -0.01 && numericValue <= 7.01;
			if (flag)
			{
				number = number * 8.0 + numericValue;
			}
			num++;
		}
		return flag;
	}
}
