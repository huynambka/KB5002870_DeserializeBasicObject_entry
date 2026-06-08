using System;

namespace Microsoft.Office.Project.Conversion;

public class UnitsConverter
{
	public const double UnitsMultiplier = 10000.0;

	public const double NinetyNinAndHalfPct = 9950.0;

	public const double HundredAndHalfPct = 10050.0;

	private readonly TextConverter textConverter;

	public bool ApplyUnitsMultiplierOnParse
	{
		get
		{
			return textConverter.Configuration.UnitsApplyMultiplierOnParse;
		}
		set
		{
			textConverter.Configuration.UnitsApplyMultiplierOnParse = value;
		}
	}

	public DurationFormatType DefaultFormat
	{
		get
		{
			return textConverter.Configuration.UnitsDefaultFormat;
		}
		set
		{
			textConverter.Configuration.UnitsDefaultFormat = value;
		}
	}

	public int DecimalDigits
	{
		get
		{
			return textConverter.Configuration.UnitsDecimalDigits;
		}
		set
		{
			textConverter.Configuration.UnitsDecimalDigits = value;
		}
	}

	public UnitsConverter(TextConverter textConverter)
	{
		this.textConverter = textConverter;
	}

	public double Parse(string s)
	{
		textConverter.SetStatus(ParseCore(s, tryParse: false, out var result), throwOnFatalError: true);
		return result;
	}

	public bool TryParse(string s, out double result)
	{
		return textConverter.IsSuccess(TryParseReturnStatus(s, out result));
	}

	public TextConversionStatus TryParseReturnStatus(string s, out double result)
	{
		TextConversionStatus textConversionStatus = ParseCore(s, tryParse: true, out result);
		textConverter.SetStatus(textConversionStatus, throwOnFatalError: false);
		return textConversionStatus;
	}

	private TextConversionStatus ParseCore(string s, bool tryParse, out double result)
	{
		result = 0.0;
		if (string.IsNullOrEmpty(s))
		{
			return TextConversionStatus.MissingInput;
		}
		s = Utilities.NormalizeNumbers(s, textConverter.LocaleCulture);
		TextConversionStatus textConversionStatus = TextConversionStatus.Success;
		string[] array = s.Split(textConverter.RateSeparator);
		if (array.Length <= 2)
		{
			Utilities.Strip(ref array[0], textConverter.NumberFormat.PercentSymbol);
			textConversionStatus = Utilities.ParseDouble(array[0], 0, array[0].Length, DecimalDigits, ignoreTrailingChars: false, allowHex: false, textConverter.NumberFormat, out result);
			if (array.Length == 1)
			{
				result = (ApplyUnitsMultiplierOnParse ? 10000.0 : 1.0) * result / 100.0;
			}
			if (array.Length == 2)
			{
				DurationLabels durationLabels = textConverter.DurationLabelsTable.Find(initializeIfNotFound: true);
				if (durationLabels == null)
				{
					if (!tryParse)
					{
						throw new ArgumentException(textConverter.LCIDNotSupported);
					}
					textConversionStatus = TextConversionStatus.LCIDNotSupported;
				}
				DurationFormatType type = durationLabels.ParseDurationSymbol(array[1]);
				if (!DurationConverter.IsValid(type, allowElapsed: false))
				{
					if (!tryParse)
					{
						throw new FormatException("The input string has a missing or invalid duration units label.");
					}
					textConversionStatus = TextConversionStatus.InvalidFormatType;
				}
				else
				{
					double value = 1.0;
					if (!textConverter.Duration.ApplyUnits(type, ref value, work: false) && !tryParse)
					{
						value = 1.0;
					}
					else
					{
						result = (double)(DurationConverter.DurationUnitsPerMinute * DurationConverter.MaterialUnitsMultiplier) * result / value;
					}
				}
			}
		}
		else
		{
			textConversionStatus = TextConversionStatus.ParseFailure;
		}
		return textConversionStatus;
	}

	public string ToString(object value)
	{
		return ToString(value, DefaultFormat);
	}

	public string ToString(object value, DurationFormatType type)
	{
		string result = null;
		TextConversionStatus status = TextConversionStatus.Success;
		if ((value is string && textConverter.IsSuccess(ParseCore((string)value, tryParse: true, out var result2))) || Utilities.ConvertToDouble(value, out result2))
		{
			status = ToStringCore(result2, type, tryToString: false, out result);
		}
		textConverter.SetStatus(status, throwOnFatalError: true);
		if (result == null)
		{
			result = textConverter.ErrorText;
		}
		return result;
	}

	private TextConversionStatus ToStringCore(double value, DurationFormatType type, bool tryToString, out string result)
	{
		TextConversionStatus result2 = TextConversionStatus.Success;
		if (type == DurationFormatType.Percent)
		{
			value = value * 100.0 / 10000.0;
			result = Utilities.DoubleToString(value, textConverter.NumberFormat, DecimalDigits);
			result = Utilities.TruncateZeros(result, textConverter.NumberFormat.NumberDecimalSeparator, DecimalDigits);
			result += textConverter.NumberFormat.PercentSymbol;
		}
		else
		{
			bool flag = true;
			switch (type)
			{
			case DurationFormatType.Material:
				value /= 10000.0;
				break;
			default:
			{
				double value2 = 1.0;
				flag = textConverter.Duration.ApplyUnits(type, ref value2, work: false);
				value2 /= (double)(DurationConverter.DurationUnitsPerMinute * DurationConverter.MaterialUnitsMultiplier);
				if (!flag)
				{
					result2 = TextConversionStatus.InvalidFormatType;
					value2 = 1.0;
				}
				value *= value2;
				break;
			}
			case DurationFormatType.Seconds:
			case DurationFormatType.None:
				break;
			}
			result = Utilities.DoubleToString(value, textConverter.NumberFormat, DecimalDigits);
			result = Utilities.TruncateZeros(result, textConverter.NumberFormat.NumberDecimalSeparator, DecimalDigits);
			if (type != DurationFormatType.None && type != DurationFormatType.Seconds && type != DurationFormatType.Material)
			{
				result += textConverter.RateSeparator;
				if (!textConverter.AppendUnits(1.0, type, textConverter.SpaceBeforeLabel, ref result))
				{
					if (!tryToString)
					{
						throw new ArgumentException(textConverter.LCIDNotSupported);
					}
					result2 = TextConversionStatus.LCIDNotSupported;
				}
			}
		}
		return result2;
	}
}
