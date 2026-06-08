using System;
using Microsoft.Office.Project.Library;

namespace Microsoft.Office.Project.Conversion;

public class WorkConverter
{
	public class Work : IWork
	{
		public double Value { get; set; }

		public WorkFormatType Format { get; set; }
	}

	private const double MaxWork = 100000000.0;

	private readonly TextConverter textConverter;

	public static readonly int WorkUnitsPerMinute = 1000;

	public WorkFormatType DefaultFormat
	{
		get
		{
			return textConverter.Configuration.WorkDefaultFormat;
		}
		set
		{
			textConverter.Configuration.WorkDefaultFormat = value;
		}
	}

	public int DecimalDigits
	{
		get
		{
			return textConverter.Configuration.WorkDecimalDigits;
		}
		set
		{
			textConverter.Configuration.WorkDecimalDigits = value;
		}
	}

	public WorkConverter(TextConverter textConverter)
	{
		this.textConverter = textConverter;
	}

	public double Parse(string s)
	{
		textConverter.SetStatus(ParseCore(s, tryParse: false, out var result, out var _), throwOnFatalError: true);
		return result;
	}

	public bool TryParse(string s, out double result)
	{
		WorkFormatType workType;
		TextConversionStatus status = ParseCore(s, tryParse: true, out result, out workType);
		textConverter.SetStatus(status, throwOnFatalError: false);
		return textConverter.IsSuccess(status);
	}

	public TextConversionStatus TryParseReturnStatus(string s, out double result)
	{
		WorkFormatType workType;
		TextConversionStatus textConversionStatus = ParseCore(s, tryParse: true, out result, out workType);
		textConverter.SetStatus(textConversionStatus, throwOnFatalError: false);
		return textConversionStatus;
	}

	public bool TryParse(string s, out IWork result)
	{
		double result2;
		WorkFormatType workType;
		TextConversionStatus status = ParseCore(s, tryParse: true, out result2, out workType);
		result = new Work
		{
			Value = result2,
			Format = workType
		};
		textConverter.SetStatus(status, throwOnFatalError: false);
		return textConverter.IsSuccess(status);
	}

	private TextConversionStatus ParseCore(string s, bool tryParse, out double result, out WorkFormatType workType)
	{
		result = 0.0;
		workType = DefaultFormat;
		if (string.IsNullOrEmpty(s))
		{
			return TextConversionStatus.Success;
		}
		s = Utilities.NormalizeNumbers(s, textConverter.LocaleCulture);
		TextConversionStatus textConversionStatus = TextConversionStatus.Success;
		int num = Utilities.SkipNumeric(s, 0);
		if (num < 0)
		{
			num = s.Length;
		}
		DurationFormatType type;
		if (num >= s.Length)
		{
			type = ToDurationType(DefaultFormat);
		}
		else
		{
			string symbol = s.Substring(num);
			DurationLabels durationLabels = textConverter.DurationLabelsTable.Find(initializeIfNotFound: true);
			if (durationLabels == null)
			{
				if (!tryParse)
				{
					throw new ArgumentException(textConverter.LCIDNotSupported);
				}
				textConversionStatus = TextConversionStatus.LCIDNotSupported;
			}
			type = durationLabels.ParseDurationSymbol(symbol);
			workType = FromDurationType(type);
			if (!DurationConverter.IsValid(type, allowElapsed: false))
			{
				if (!tryParse)
				{
					throw new FormatException("The input string has a missing or invalid units label.");
				}
				textConversionStatus = TextConversionStatus.ParseFailure;
			}
		}
		if (textConversionStatus == TextConversionStatus.Success)
		{
			textConversionStatus = Utilities.ParseDouble(s, 0, num, null, ignoreTrailingChars: false, allowHex: false, textConverter.NumberFormat, out result);
			if (textConversionStatus != TextConversionStatus.Success && !tryParse && textConversionStatus != TextConversionStatus.LossOfPrecision)
			{
				throw new FormatException("The input string does not represent a valid work value.");
			}
			if (!textConverter.Duration.ApplyUnits(type, ref result, work: true))
			{
				if (!tryParse)
				{
					throw new FormatException("The input string has a missing or invalid units label.");
				}
				textConversionStatus = TextConversionStatus.ParseFailure;
			}
		}
		return textConversionStatus;
	}

	public string ToString(IWork w)
	{
		return ToString(w.Value, w.Format);
	}

	public string ToString(object value)
	{
		if (!(value is IWork work))
		{
			return ToString(value, DefaultFormat);
		}
		return ToString(work);
	}

	public string ToString(object value, WorkFormatType type)
	{
		string result = null;
		if ((value is string && textConverter.IsSuccess(ParseCore((string)value, tryParse: true, out var result2, out var _))) || Utilities.ConvertToDouble(value, out result2))
		{
			if (textConverter.DiscardZeroWorkValue && result2 == 0.0)
			{
				result = string.Empty;
			}
			else
			{
				ToStringCore(result2, type, tryToString: false, out result);
			}
		}
		if (result == null)
		{
			result = textConverter.ErrorText;
		}
		return result;
	}

	private TextConversionStatus ToStringCore(double value, WorkFormatType type, bool tryToString, out string result)
	{
		TextConversionStatus result2 = TextConversionStatus.Success;
		result = "";
		value /= (double)WorkUnitsPerMinute;
		int digits = DecimalDigits;
		switch (type)
		{
		case WorkFormatType.Seconds:
			value *= 60.0;
			digits = 0;
			break;
		case WorkFormatType.Minutes:
			digits = 0;
			break;
		case WorkFormatType.Hours:
			value /= 60.0;
			break;
		case WorkFormatType.Days:
			value /= (double)textConverter.MinutesPerDay;
			break;
		case WorkFormatType.Weeks:
			value /= (double)textConverter.MinutesPerWeek;
			break;
		case WorkFormatType.Months:
			value /= (double)(textConverter.MinutesPerDay * textConverter.DaysPerMonth);
			break;
		case WorkFormatType.Quarters:
			value /= (double)(3 * textConverter.MinutesPerDay * textConverter.DaysPerMonth);
			break;
		case WorkFormatType.Years:
			value /= (double)(52 * textConverter.MinutesPerWeek);
			break;
		case WorkFormatType.Decades:
			value /= (double)(520 * textConverter.MinutesPerWeek);
			break;
		case WorkFormatType.Material:
			value = value * (double)WorkUnitsPerMinute / (double)Constants.MaterialWorkMultiplier;
			break;
		}
		if (value > 100000000.0)
		{
			result2 = TextConversionStatus.WorkOutOfRange;
		}
		result = Utilities.DoubleToString(value, textConverter.NumberFormat, digits);
		if (DecimalDigits > 0)
		{
			result = Utilities.TruncateZeros(result, textConverter.NumberFormat.NumberDecimalSeparator, digits);
		}
		if (true && !textConverter.AppendUnits(value, ToDurationType(type), omitSpace: false, ref result))
		{
			if (!tryToString)
			{
				throw new ArgumentException(textConverter.LCIDNotSupported);
			}
			result2 = TextConversionStatus.LCIDNotSupported;
		}
		return result2;
	}

	public DurationFormatType ToDurationType(WorkFormatType type)
	{
		return type switch
		{
			WorkFormatType.Seconds => DurationFormatType.Seconds, 
			WorkFormatType.Minutes => DurationFormatType.Minutes, 
			WorkFormatType.Hours => DurationFormatType.Hours, 
			WorkFormatType.Days => DurationFormatType.Days, 
			WorkFormatType.Weeks => DurationFormatType.Weeks, 
			WorkFormatType.Months => DurationFormatType.Months, 
			WorkFormatType.Quarters => DurationFormatType.Quarters, 
			WorkFormatType.Years => DurationFormatType.Years, 
			WorkFormatType.Decades => DurationFormatType.Decades, 
			WorkFormatType.Material => DurationFormatType.Material, 
			_ => DurationFormatType.Invalid, 
		};
	}

	public WorkFormatType FromDurationType(DurationFormatType type)
	{
		return type switch
		{
			DurationFormatType.Seconds => WorkFormatType.Seconds, 
			DurationFormatType.Minutes => WorkFormatType.Minutes, 
			DurationFormatType.Hours => WorkFormatType.Hours, 
			DurationFormatType.Days => WorkFormatType.Days, 
			DurationFormatType.Weeks => WorkFormatType.Weeks, 
			DurationFormatType.Months => WorkFormatType.Months, 
			DurationFormatType.Quarters => WorkFormatType.Quarters, 
			DurationFormatType.Years => WorkFormatType.Years, 
			DurationFormatType.Decades => WorkFormatType.Decades, 
			_ => WorkFormatType.None, 
		};
	}
}
