using System;
using Microsoft.Office.Project.Library;

namespace Microsoft.Office.Project.Conversion;

public sealed class DurationConverter
{
	private class Duration : IDuration
	{
		public int Value { get; set; }

		public DurationFormatType Format { get; set; }
	}

	public static readonly int MinutesPerDay = 1440;

	public static readonly int DurationUnitsPerMinute = 10;

	public static readonly int MinDuration = int.MinValue;

	public static readonly int MaxDuration = int.MaxValue;

	public static readonly int MaterialUnitsMultiplier = 60;

	private readonly TextConverter textConverter;

	private bool showBeforeEstimated;

	private bool spaceBetweenDurationAndEstimated;

	public int DecimalDigits
	{
		get
		{
			return textConverter.Configuration.DurationDecimalDigits;
		}
		set
		{
			textConverter.Configuration.DurationDecimalDigits = value;
		}
	}

	public DurationFormatType DefaultFormat
	{
		get
		{
			return textConverter.Configuration.DurationDefaultFormat;
		}
		set
		{
			textConverter.Configuration.DurationDefaultFormat = value;
		}
	}

	public bool ShowDurationBeforeEstimated
	{
		get
		{
			return showBeforeEstimated;
		}
		set
		{
			showBeforeEstimated = value;
		}
	}

	public bool SpaceBetweenDurationAndEstimated
	{
		get
		{
			return spaceBetweenDurationAndEstimated;
		}
		set
		{
			spaceBetweenDurationAndEstimated = value;
		}
	}

	public static bool IsDurationFormatEmpty(int format)
	{
		int num = format & -33;
		if (num != 21)
		{
			return num == 7;
		}
		return true;
	}

	public static IDuration CreateDuration(int value, DurationFormatType format)
	{
		Duration duration = new Duration();
		duration.Value = value;
		duration.Format = format;
		return duration;
	}

	public DurationConverter(TextConverter textConverter)
	{
		this.textConverter = textConverter;
		showBeforeEstimated = false;
		spaceBetweenDurationAndEstimated = false;
	}

	public int Parse(string s)
	{
		textConverter.SetStatus(ParseCore(s, tryParse: false, allowPct: false, out int result, out double _, out DurationFormatType _), throwOnFatalError: true);
		return result;
	}

	public int Parse(string s, out double baseValue, out DurationFormatType type)
	{
		textConverter.SetStatus(ParseCore(s, tryParse: false, allowPct: false, out int result, out baseValue, out type), throwOnFatalError: true);
		return result;
	}

	public bool TryParse(string s, out int result)
	{
		return textConverter.IsSuccess(TryParseReturnStatus(s, out result));
	}

	public TextConversionStatus TryParseReturnStatus(string s, out int result)
	{
		double baseValue;
		DurationFormatType type;
		TextConversionStatus textConversionStatus = ParseCore(s, tryParse: true, allowPct: false, out result, out baseValue, out type);
		textConverter.SetStatus(textConversionStatus, throwOnFatalError: false);
		return textConversionStatus;
	}

	public bool TryParse(string s, out int result, out double baseValue, out DurationFormatType type)
	{
		TextConversionStatus status = ParseCore(s, tryParse: true, allowPct: false, out result, out baseValue, out type);
		textConverter.SetStatus(status, throwOnFatalError: false);
		return textConverter.IsSuccess(status);
	}

	public bool TryParse(string s, out IDuration result)
	{
		return TryParse(s, allowPct: false, out result);
	}

	public bool TryParse(string s, bool allowPct, out IDuration result)
	{
		int result2;
		double baseValue;
		DurationFormatType type;
		TextConversionStatus status = ParseCore(s, tryParse: true, allowPct, out result2, out baseValue, out type);
		result = new Duration
		{
			Value = result2,
			Format = type
		};
		textConverter.SetStatus(status, throwOnFatalError: false);
		return textConverter.IsSuccess(status);
	}

	private TextConversionStatus ParseCore(string s, bool tryParse, bool allowPct, out int result, out double baseValue, out DurationFormatType type)
	{
		double result3;
		TextConversionStatus result2 = ParseCore(s, tryParse, allowPct, out result3, out baseValue, out type);
		if (-2147483648.0 < result3 && result3 < 2147483647.0)
		{
			result = Convert.ToInt32(result3);
		}
		else
		{
			result2 = TextConversionStatus.DurationOutOfRange;
			result = 0;
		}
		return result2;
	}

	private TextConversionStatus ParseCore(string s, bool tryParse, bool allowPct, out double result, out double baseValue, out DurationFormatType type)
	{
		TextConversionStatus textConversionStatus = TextConversionStatus.Success;
		result = 0.0;
		baseValue = 0.0;
		type = DurationFormatType.None;
		if (string.IsNullOrEmpty(s))
		{
			return TextConversionStatus.MissingInput;
		}
		s = Utilities.NormalizeNumbers(s, textConverter.LocaleCulture);
		bool flag = Utilities.Strip(ref s, textConverter.EstimatedSymbol, textConverter.EstimatedSymbolAlternate);
		s = s.Trim();
		if (s.Length == 0)
		{
			result = -2.0;
			baseValue = 0.0;
			type = DurationFormatType.None;
			return TextConversionStatus.Success;
		}
		int num = Utilities.SkipNumeric(s, 0);
		if (num < 0)
		{
			num = s.Length;
		}
		if (num >= s.Length)
		{
			type = DefaultFormat;
		}
		else
		{
			string symbol = s.Substring(num);
			DurationLabels durationLabels = textConverter.DurationLabelsTable.Find(initializeIfNotFound: true);
			if (durationLabels == null)
			{
				if (!tryParse)
				{
					throw new ArgumentException(textConverter.LCIDNotSupported, "s");
				}
				textConversionStatus = TextConversionStatus.LCIDNotSupported;
			}
			type = durationLabels.ParseDurationSymbol(symbol);
			if (type == DurationFormatType.Invalid || (!allowPct && (type == DurationFormatType.Percent || type == DurationFormatType.ElapsedPercent)))
			{
				if (!tryParse)
				{
					throw new FormatException("The input string has a missing or invalid duration units label.");
				}
				textConversionStatus = TextConversionStatus.MissingInput;
			}
		}
		if (textConversionStatus == TextConversionStatus.Success)
		{
			textConversionStatus = Utilities.ParseDouble(s, 0, num, null, ignoreTrailingChars: false, allowHex: false, textConverter.NumberFormat, out baseValue);
			double value = baseValue;
			if (textConversionStatus != TextConversionStatus.Success && !tryParse && textConversionStatus != TextConversionStatus.LossOfPrecision)
			{
				throw new FormatException("The input string does not represent a valid duration.");
			}
			if (!IsValid(type, allowElapsed: true))
			{
				if (!tryParse)
				{
					throw new FormatException("The input string has a missing or invalid duration units label.");
				}
				textConversionStatus = TextConversionStatus.ParseFailure;
			}
			if (!ApplyUnits(type, ref value, work: false))
			{
				if (!tryParse)
				{
					throw new FormatException("The input string has a missing or invalid duration units label.");
				}
				textConversionStatus = TextConversionStatus.ParseFailure;
			}
			if (flag)
			{
				type |= DurationFormatType.EstimatedFlag;
			}
			if (value < (double)MinDuration)
			{
				if (!tryParse)
				{
					throw new ArgumentOutOfRangeException("s", "The duration is less than the minimum valid duration.");
				}
				textConversionStatus = TextConversionStatus.DurationOutOfRange;
			}
			else if (value > (double)MaxDuration)
			{
				if (!tryParse)
				{
					throw new ArgumentOutOfRangeException("s", "The duration is greater than the maximum valid duration.");
				}
				textConversionStatus = TextConversionStatus.DurationOutOfRange;
			}
			result = Utilities.RoundToInt32(value);
			if (textConversionStatus == TextConversionStatus.Success && result != value)
			{
				textConversionStatus = TextConversionStatus.LossOfPrecision;
			}
		}
		return textConversionStatus;
	}

	public string ToString(IDuration d)
	{
		DurationFormatType durationFormatType = (IsDurationFormatEmpty((int)d.Format) ? DefaultFormat : d.Format);
		return ToString(d.Value, durationFormatType);
	}

	public string ToString(object value)
	{
		if (!(value is IDuration duration))
		{
			return ToString(value, DefaultFormat);
		}
		return ToString(duration);
	}

	public string ToString(object value, DurationFormatType type)
	{
		TextConversionStatus status = TextConversionStatus.Success;
		string result = null;
		int result2 = 0;
		DurationFormatType type2 = DurationFormatType.Days;
		double result3;
		double baseValue;
		if (value is TimeSpan && Utilities.ConvertToInt32(value, out result2))
		{
			status = ToStringCore(result2, type, tryToString: false, addUnits: true, out result);
		}
		else if ((value is string && textConverter.IsSuccess(ParseCore((string)value, tryParse: true, allowPct: false, out result3, out baseValue, out type2))) || Utilities.ConvertToDouble(value, out result3))
		{
			status = ToStringCore(result3, type, tryToString: false, addUnits: true, out result);
		}
		if (result == null)
		{
			result = textConverter.ErrorText;
		}
		textConverter.SetStatus(status, throwOnFatalError: true);
		return result;
	}

	private TextConversionStatus ToStringCore(double value, DurationFormatType type, bool tryToString, bool addUnits, out string result)
	{
		TextConversionStatus result2 = TextConversionStatus.Success;
		bool flag = true;
		bool omitSpace = false;
		double num = Convert.ToDouble(value);
		DurationFormatType durationFormatType = type & (DurationFormatType)(-33);
		switch (durationFormatType)
		{
		case DurationFormatType.Percent:
		case DurationFormatType.ElapsedPercent:
			flag = false;
			omitSpace = true;
			break;
		case DurationFormatType.Seconds:
			num *= 60.0;
			break;
		case DurationFormatType.Hours:
		case DurationFormatType.ElapsedHours:
			num /= 60.0;
			break;
		case DurationFormatType.Days:
			num = ((textConverter.MinutesPerDay == 0) ? 0.0 : (num / (double)textConverter.MinutesPerDay));
			break;
		case DurationFormatType.ElapsedDays:
			num /= (double)MinutesPerDay;
			break;
		case DurationFormatType.Weeks:
			num = ((textConverter.MinutesPerWeek == 0) ? 0.0 : (num / (double)textConverter.MinutesPerWeek));
			break;
		case DurationFormatType.ElapsedWeeks:
			num /= (double)MinutesPerDay * 7.0;
			break;
		case DurationFormatType.Months:
			num = ((textConverter.MinutesPerDay == 0 || textConverter.DaysPerMonth == 0) ? 0.0 : (num / (double)(textConverter.MinutesPerDay * textConverter.DaysPerMonth)));
			break;
		case DurationFormatType.ElapsedMonths:
			num = ((textConverter.DaysPerMonth == 0) ? 0.0 : (num / (double)(MinutesPerDay * 30)));
			break;
		default:
			result = textConverter.ErrorText;
			return TextConversionStatus.InvalidFormatType;
		case DurationFormatType.Minutes:
		case DurationFormatType.ElapsedMinutes:
			break;
		}
		if (flag)
		{
			num /= (double)DurationUnitsPerMinute;
		}
		result = Utilities.DoubleToString(num, textConverter.NumberFormat, DecimalDigits);
		result = Utilities.TruncateZeros(result, textConverter.NumberFormat.NumberDecimalSeparator, DecimalDigits);
		if (addUnits && !textConverter.AppendUnits(value, durationFormatType, omitSpace, ref result))
		{
			if (!tryToString)
			{
				throw new ArgumentException(textConverter.LCIDNotSupported);
			}
			result2 = TextConversionStatus.LCIDNotSupported;
		}
		if ((type & DurationFormatType.EstimatedFlag) != 0)
		{
			if (showBeforeEstimated)
			{
				if (spaceBetweenDurationAndEstimated)
				{
					result = result + ' ' + textConverter.EstimatedSymbol;
				}
				else
				{
					result += textConverter.EstimatedSymbol;
				}
			}
			else if (spaceBetweenDurationAndEstimated)
			{
				result = textConverter.EstimatedSymbol + ' ' + result;
			}
			else
			{
				result = textConverter.EstimatedSymbol + result;
			}
		}
		return result2;
	}

	public bool ApplyUnits(DurationFormatType type, ref double value, bool work)
	{
		bool result = true;
		bool flag = true;
		switch (type)
		{
		case DurationFormatType.None:
			flag = false;
			break;
		case DurationFormatType.Percent:
		case DurationFormatType.ElapsedPercent:
			flag = false;
			if (work)
			{
				result = false;
			}
			break;
		case DurationFormatType.Minutes:
		case DurationFormatType.ElapsedMinutes:
			if (Math.Abs(value) < 0.5)
			{
				value = 0.0;
			}
			if (work && type == DurationFormatType.ElapsedMinutes)
			{
				result = false;
			}
			break;
		case DurationFormatType.Hours:
		case DurationFormatType.ElapsedHours:
			value *= 60.0;
			if (work && type == DurationFormatType.ElapsedHours)
			{
				result = false;
			}
			break;
		case DurationFormatType.ElapsedDays:
			value *= MinutesPerDay;
			if (work)
			{
				result = false;
			}
			break;
		case DurationFormatType.Days:
			value *= textConverter.MinutesPerDay;
			break;
		case DurationFormatType.ElapsedWeeks:
			value *= 7.0 * (double)MinutesPerDay;
			if (work)
			{
				result = false;
			}
			break;
		case DurationFormatType.Weeks:
			value *= textConverter.MinutesPerWeek;
			break;
		case DurationFormatType.ElapsedMonths:
			value *= MinutesPerDay * 30;
			if (work)
			{
				result = false;
			}
			break;
		case DurationFormatType.Months:
			value *= textConverter.DaysPerMonth * textConverter.MinutesPerDay;
			break;
		case DurationFormatType.Material:
			value *= Constants.MaterialWorkMultiplier;
			flag = false;
			break;
		}
		if (flag)
		{
			if (work)
			{
				value *= WorkConverter.WorkUnitsPerMinute;
			}
			else
			{
				value *= DurationUnitsPerMinute;
			}
		}
		return result;
	}

	public static bool IsValid(DurationFormatType type, bool allowElapsed)
	{
		switch (type)
		{
		case DurationFormatType.ElapsedMinutes:
		case DurationFormatType.ElapsedHours:
		case DurationFormatType.ElapsedDays:
		case DurationFormatType.ElapsedWeeks:
		case DurationFormatType.ElapsedMonths:
		case DurationFormatType.ElapsedQuarters:
		case DurationFormatType.ElapsedYears:
		case DurationFormatType.ElapsedDecades:
		case DurationFormatType.ElapsedPercent:
			return allowElapsed;
		case DurationFormatType.Minutes:
		case DurationFormatType.Hours:
		case DurationFormatType.Days:
		case DurationFormatType.Weeks:
		case DurationFormatType.Months:
		case DurationFormatType.Percent:
			return true;
		case DurationFormatType.Quarters:
		case DurationFormatType.Years:
		case DurationFormatType.Decades:
			return false;
		default:
			return false;
		}
	}
}
