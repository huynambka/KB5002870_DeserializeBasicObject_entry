using System;

namespace Microsoft.Office.Project.Conversion;

public class WorkRateConverter
{
	public class WorkRate : IWorkRate
	{
		public double Value { get; set; }

		public WorkRateFormatType Format { get; set; }
	}

	private readonly TextConverter textConverter;

	public WorkRateFormatType DefaultFormat
	{
		get
		{
			return textConverter.Configuration.WorkRateDefaultFormat;
		}
		set
		{
			textConverter.Configuration.WorkRateDefaultFormat = value;
		}
	}

	public WorkRateConverter(TextConverter textConverter)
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
		return textConverter.IsSuccess(TryParseReturnStatus(s, out result));
	}

	public TextConversionStatus TryParseReturnStatus(string s, out double result)
	{
		WorkRateFormatType type;
		TextConversionStatus textConversionStatus = ParseCore(s, tryParse: true, out result, out type);
		textConverter.SetStatus(textConversionStatus, throwOnFatalError: false);
		return textConversionStatus;
	}

	public bool TryParse(string s, out IWorkRate result)
	{
		double result2;
		WorkRateFormatType type;
		TextConversionStatus status = ParseCore(s, tryParse: true, out result2, out type);
		result = new WorkRate
		{
			Value = result2,
			Format = type
		};
		textConverter.SetStatus(status, throwOnFatalError: false);
		return textConverter.IsSuccess(status);
	}

	private TextConversionStatus ParseCore(string s, bool tryParse, out double result, out WorkRateFormatType type)
	{
		type = DefaultFormat;
		result = 0.0;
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
		if (num < s.Length)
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
			type = durationLabels.ParseWorkRateSymbol(symbol);
		}
		if (textConversionStatus == TextConversionStatus.Success)
		{
			textConversionStatus = Utilities.ParseDouble(s, 0, num, 2, ignoreTrailingChars: false, allowHex: false, textConverter.NumberFormat, out result);
			if (textConversionStatus != TextConversionStatus.Success && !tryParse && textConversionStatus != TextConversionStatus.LossOfPrecision)
			{
				throw new FormatException("The input string does not represent a valid work rate.");
			}
			switch (type)
			{
			case WorkRateFormatType.DaysPerWeek:
				result /= textConverter.MinutesPerWeek / textConverter.MinutesPerDay;
				break;
			case WorkRateFormatType.HoursPerDay:
				result = result / (double)textConverter.MinutesPerDay * 60.0;
				break;
			case WorkRateFormatType.HoursPerWeek:
				result = result / (double)textConverter.MinutesPerWeek * 60.0;
				break;
			default:
				if (!tryParse)
				{
					throw new FormatException("The input string has a missing or invalid work rate label.");
				}
				textConversionStatus = TextConversionStatus.InvalidFormatType;
				break;
			}
		}
		return textConversionStatus;
	}

	public string ToString(IWorkRate wr)
	{
		return ToString(wr.Value, wr.Format);
	}

	public string ToString(object value)
	{
		if (!(value is IWorkRate workRate))
		{
			return ToString(value, DefaultFormat);
		}
		return ToString(workRate);
	}

	public string ToString(object value, WorkRateFormatType format)
	{
		string result = null;
		if ((value is string && textConverter.IsSuccess(ParseCore((string)value, tryParse: true, out var result2, out var _))) || Utilities.ConvertToDouble(value, out result2))
		{
			ToStringCore(result2, format, tryToString: false, useDefault: false, out result);
		}
		if (result == null)
		{
			result = textConverter.ErrorText;
		}
		return result;
	}

	private TextConversionStatus ToStringCore(double value, WorkRateFormatType format, bool tryToString, bool useDefault, out string result)
	{
		if (!Valid(format) || useDefault)
		{
			format = DefaultFormat;
		}
		switch (format)
		{
		case WorkRateFormatType.DaysPerWeek:
			value *= (double)(textConverter.MinutesPerWeek / textConverter.MinutesPerDay);
			break;
		case WorkRateFormatType.HoursPerDay:
			value = value * (double)textConverter.MinutesPerDay / 60.0;
			break;
		case WorkRateFormatType.HoursPerWeek:
			value = value * (double)textConverter.MinutesPerWeek / 60.0;
			break;
		}
		int decimalDigits = textConverter.Work.DecimalDigits;
		result = Utilities.DoubleToString(value, textConverter.NumberFormat, decimalDigits);
		if (decimalDigits > 0)
		{
			result = Utilities.TruncateZeros(result, textConverter.NumberFormat.NumberDecimalSeparator, decimalDigits);
		}
		if (!textConverter.AppendUnits(value, format, omitSpace: false, ref result) && !tryToString)
		{
			throw new ArgumentException(textConverter.LCIDNotSupported);
		}
		return TextConversionStatus.Success;
	}

	private bool Valid(WorkRateFormatType type)
	{
		switch (type)
		{
		case WorkRateFormatType.HoursPerDay:
		case WorkRateFormatType.HoursPerWeek:
		case WorkRateFormatType.DaysPerWeek:
			return true;
		default:
			return false;
		}
	}
}
