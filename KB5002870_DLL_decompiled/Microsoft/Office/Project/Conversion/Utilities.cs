using System;
using System.Globalization;
using System.Text;
using Microsoft.Office.Project.Library;

namespace Microsoft.Office.Project.Conversion;

public sealed class Utilities
{
	private const int MaxRoundingDigits = 15;

	private const double MinNonnegativeDouble = 1E-323;

	private const char NumberBaseChar = '&';

	private const char HexFormattingChar = 'h';

	private const char OctFormattingChar = 'o';

	private static readonly NumberStyles HexNumberStyle = NumberStyles.AllowTrailingWhite | NumberStyles.AllowHexSpecifier;

	public static DateTime ConstrainDateTime(DateTime date, ref bool valid)
	{
		if (date < Constants.MinDate || date >= Constants.MaxDate.Date)
		{
			valid = false;
			return Constants.BadDate;
		}
		return date;
	}

	public static bool DurationIsElapsed(object format)
	{
		if (!(format is DBNull))
		{
			return DurationIsElapsed(Convert.ToInt32(format, CultureInfo.InvariantCulture));
		}
		return false;
	}

	public static bool DurationIsElapsed(int format)
	{
		if (format >= 0)
		{
			return format % 2 == 0;
		}
		return false;
	}

	public static bool DurationIsEstimated(object format)
	{
		if (!(format is DBNull))
		{
			return DurationIsEstimated(Convert.ToInt32(format, CultureInfo.InvariantCulture));
		}
		return false;
	}

	public static bool DurationIsEstimated(int format)
	{
		if (format >= 35)
		{
			return format != 53;
		}
		return false;
	}

	public static bool Strip(ref string s, string token)
	{
		bool result = false;
		if (s != null && s.IndexOf(token, 0, s.Length, StringComparison.Ordinal) >= 0)
		{
			result = true;
			s = s.Replace(token, string.Empty);
		}
		return result;
	}

	public static bool Strip(ref string s, string token1, string token2)
	{
		bool result = false;
		if (s != null)
		{
			int num = -1;
			num = s.IndexOf(token1, 0, s.Length, StringComparison.Ordinal);
			if (num >= 0)
			{
				result = true;
				s = s.Replace(token1, string.Empty);
			}
			num = s.IndexOf(token2, 0, s.Length, StringComparison.Ordinal);
			if (num >= 0)
			{
				result = true;
				s = s.Replace(token2, string.Empty);
			}
		}
		return result;
	}

	public static bool StripStartEnd(ref string s, string token)
	{
		bool result = false;
		if (!string.IsNullOrEmpty(s) && !string.IsNullOrEmpty(token) && s.Length >= token.Length)
		{
			int num = (s.StartsWith(token, StringComparison.Ordinal) ? token.Length : 0);
			int num2 = (s.EndsWith(token, StringComparison.Ordinal) ? (s.Length - token.Length) : s.Length);
			result = num != 0 || num2 != s.Length;
			if (num <= num2)
			{
				s = s.Substring(num, num2 - num);
			}
			else
			{
				s = string.Empty;
			}
		}
		return result;
	}

	public static int SkipNumeric(string s, int startIndex)
	{
		if (s != null)
		{
			int i;
			for (i = startIndex; i < s.Length; i++)
			{
				if (!char.IsDigit(s[i]) && !char.IsWhiteSpace(s[i]) && (!char.IsPunctuation(s[i]) || s[i] == '%') && s[i] != '+' && s[i] != '-')
				{
					return i;
				}
			}
			return i;
		}
		return -1;
	}

	public static bool ConvertToInt32(object value, out int result)
	{
		if (value is TimeSpan)
		{
			result = (int)(((TimeSpan)value).TotalMinutes * 10.0);
			return true;
		}
		if (value is IRelTime)
		{
			result = ((IRelTime)value).TimeUnits;
			return true;
		}
		try
		{
			result = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			result = 0;
			return false;
		}
		return true;
	}

	public static bool ConvertToDouble(object value, out double result)
	{
		if (value != null && value is IRelTime)
		{
			value = ((IRelTime)value).TimeUnits;
		}
		try
		{
			result = Convert.ToDouble(value, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			result = 0.0;
			return false;
		}
		return true;
	}

	public static bool ConvertToDateTime(object value, out DateTime result, CultureInfo culture)
	{
		if (value is int || value is long || value is uint || value is ulong)
		{
			result = ProjectIntegerToDateTime(Convert.ToUInt32(value, culture));
		}
		else
		{
			try
			{
				result = Convert.ToDateTime(value, culture);
			}
			catch (FormatException)
			{
				result = new DateTime(0L);
				return false;
			}
		}
		return true;
	}

	public static DateTime ProjectIntegerToDateTime(uint projectDate)
	{
		uint days = (projectDate & 0xFFFF0000u) >> 16;
		uint num = projectDate & 0xFFFF;
		return new DateTime(1983, 12, 31, 0, 0, 0).Add(new TimeSpan((int)days, 0, (int)(num / 10), (int)(num % 10)));
	}

	public static int RoundToInt32(double value)
	{
		return (int)((value >= 0.0) ? (value + 0.5) : (value - 0.5));
	}

	public static double Round(double value, int digits, out bool lostPrecision)
	{
		double num = ((value > 0.0) ? value : (0.0 - value));
		if (num < 1E-323)
		{
			num = 0.0;
		}
		if (num > 0.0)
		{
			if (digits == 0)
			{
				num = Math.Truncate(num + 0.5);
			}
			else if (digits == 1)
			{
				num = Math.Truncate(num * 10.0 + 0.5) / 10.0;
			}
			else if (digits == 2)
			{
				num = Math.Truncate(num * 100.0 + 0.5) / 100.0;
			}
			else if (digits <= 15)
			{
				num = Math.Round(num, digits, MidpointRounding.AwayFromZero);
			}
		}
		if (value < 0.0)
		{
			num = 0.0 - num;
		}
		lostPrecision = value != num;
		return num;
	}

	public static string NormalizeNumbers(string s, CultureInfo ci)
	{
		return s.Normalize(NormalizationForm.FormKD);
	}

	public static TextConversionStatus ParseDouble(string s, int startIndex, int count, int? digits, bool ignoreTrailingChars, bool allowHex, NumberFormatInfo numberFormat, out double result)
	{
		bool flag = false;
		if (s != null)
		{
			if (startIndex + count >= s.Length)
			{
				count = s.Length - startIndex;
			}
			if (s != null && startIndex >= 0 && startIndex < s.Length && count >= 0 && startIndex + count <= s.Length)
			{
				flag = true;
			}
			if (flag && allowHex)
			{
				int num = startIndex + count;
				while (startIndex < num && char.IsWhiteSpace(s[startIndex]))
				{
					startIndex++;
					count--;
				}
				if (startIndex < num && s[startIndex] == '&' && startIndex + 1 < num)
				{
					startIndex++;
					count--;
					if (char.ToLowerInvariant(s[startIndex]) == 'h' && startIndex + 1 < num)
					{
						return TryParseHexString(s, startIndex + 1, count - 1, ignoreTrailingChars, numberFormat, out result);
					}
					if (char.ToLowerInvariant(s[startIndex]) == 'o' && startIndex + 1 < num)
					{
						return TryParseOctString(s.Substring(startIndex + 1, count - 1), ignoreTrailingChars, out result);
					}
					return TryParseOctString(s.Substring(startIndex, count), ignoreTrailingChars, out result);
				}
			}
			if (flag && ignoreTrailingChars)
			{
				int num2 = count;
				for (count = 1; count <= num2; count++)
				{
					flag = double.TryParse(s.Substring(startIndex, count), NumberStyles.Number, numberFormat, out result);
					if (!flag)
					{
						break;
					}
				}
				if (!flag)
				{
					count--;
					flag = true;
				}
				else
				{
					count = num2;
				}
				if (count < 0 && startIndex + count >= s.Length)
				{
					flag = false;
				}
			}
			if (flag)
			{
				s = s.Substring(startIndex, count);
				flag = double.TryParse(s, NumberStyles.Number, numberFormat, out result);
				bool lostPrecision;
				if (digits.HasValue)
				{
					result = Round(result, digits.Value, out lostPrecision);
				}
				else
				{
					lostPrecision = false;
				}
				if (!flag)
				{
					return TextConversionStatus.ParseFailure;
				}
				if (!lostPrecision)
				{
					return TextConversionStatus.Success;
				}
				return TextConversionStatus.LossOfPrecision;
			}
		}
		result = 0.0;
		return TextConversionStatus.MissingInput;
	}

	public static TextConversionStatus ParseDecimal(string s, int startIndex, int count, bool ignoreTrailingChars, NumberFormatInfo numberFormat, out object result)
	{
		bool flag = false;
		if (s != null)
		{
			if (startIndex + count >= s.Length)
			{
				count = s.Length - startIndex;
			}
			if (s != null && startIndex >= 0 && startIndex < s.Length && count >= 0 && startIndex + count <= s.Length)
			{
				flag = true;
			}
			if (flag && ignoreTrailingChars)
			{
				int num = count;
				for (count = 1; count <= num; count++)
				{
					flag = decimal.TryParse(s.Substring(startIndex, count), NumberStyles.Number, numberFormat, out var result2);
					result = result2;
					if (!flag)
					{
						break;
					}
				}
				if (!flag)
				{
					count--;
					flag = true;
				}
				else
				{
					count = num;
				}
				if (count < 0 && startIndex + count >= s.Length)
				{
					flag = false;
				}
			}
			if (flag)
			{
				s = s.Substring(startIndex, count);
				flag = decimal.TryParse(s, NumberStyles.Number, numberFormat, out var result3);
				result = result3;
				if (!flag)
				{
					double result5;
					TextConversionStatus result4 = ParseDouble(s, startIndex, count, 325, ignoreTrailingChars, allowHex: false, numberFormat, out result5);
					result = result5;
					return result4;
				}
				return TextConversionStatus.Success;
			}
		}
		result = 0.0m;
		return TextConversionStatus.MissingInput;
	}

	private static TextConversionStatus TryParseHexString(string text, int startIndex, int count, bool ignoreTrailingChars, NumberFormatInfo numberFormat, out double number)
	{
		int result = 0;
		bool flag = true;
		if (flag && ignoreTrailingChars)
		{
			int num = count;
			for (count = 1; count <= num; count++)
			{
				flag = int.TryParse(text.Substring(startIndex, count), HexNumberStyle, numberFormat, out result);
				if (!flag)
				{
					break;
				}
			}
			if (!flag)
			{
				count--;
				flag = true;
			}
			else
			{
				count = num;
			}
			if (count < 0 && startIndex + count >= text.Length)
			{
				flag = false;
			}
		}
		if (flag)
		{
			flag = int.TryParse(text.Substring(startIndex, count), HexNumberStyle, numberFormat, out result);
		}
		number = result;
		if (!flag)
		{
			return TextConversionStatus.ParseFailure;
		}
		return TextConversionStatus.Success;
	}

	private static TextConversionStatus TryParseOctString(string text, bool ignoreTrailingChars, out double number)
	{
		TextConversionStatus textConversionStatus = TextConversionStatus.Success;
		text = text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			textConversionStatus = TextConversionStatus.MissingInput;
		}
		number = 0.0;
		int num = 0;
		while (textConversionStatus == TextConversionStatus.Success && num < text.Length)
		{
			double numericValue = char.GetNumericValue(text, num);
			if (numericValue >= -0.01 && numericValue <= 7.01)
			{
				number = number * 8.0 + numericValue;
			}
			else
			{
				if (ignoreTrailingChars)
				{
					break;
				}
				textConversionStatus = TextConversionStatus.ParseFailure;
			}
			num++;
		}
		return textConversionStatus;
	}

	public static string DoubleToString(double value, NumberFormatInfo numberFormat, int digits)
	{
		return value.ToString("N" + digits, numberFormat);
	}

	public static string TruncateZeros(string s, string separator, int digits)
	{
		if (s != null && s.IndexOf(separator, StringComparison.Ordinal) >= 0)
		{
			int length = s.Length;
			if (length > digits)
			{
				int num = --length;
				while (num > length - digits && s[num] == '0')
				{
					num--;
				}
				if (num > length - digits)
				{
					return s.Substring(0, num + 1);
				}
				return s.Substring(0, num);
			}
		}
		return s;
	}

	private Utilities()
	{
	}
}
