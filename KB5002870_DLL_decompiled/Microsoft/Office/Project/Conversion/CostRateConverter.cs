using System;

namespace Microsoft.Office.Project.Conversion;

public class CostRateConverter
{
	private readonly TextConverter textConverter;

	public WorkFormatType DefaultFormat
	{
		get
		{
			return textConverter.Configuration.CostRateDefaultFormat;
		}
		set
		{
			textConverter.Configuration.CostRateDefaultFormat = value;
		}
	}

	public CostRateConverter(TextConverter textConverter)
	{
		this.textConverter = textConverter;
	}

	public double Parse(string s)
	{
		ParseCore(s, tryParse: false, out var result);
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
		if (string.IsNullOrEmpty(s))
		{
			result = 0.0;
			return TextConversionStatus.MissingInput;
		}
		s = Utilities.NormalizeNumbers(s, textConverter.LocaleCulture);
		TextConversionStatus result2 = TextConversionStatus.Success;
		string[] array = s.Split(textConverter.RateSeparator);
		if (array.Length > 2)
		{
			result = 0.0;
			return TextConversionStatus.MissingRateSeparator;
		}
		if (!textConverter.Cost.TryParse(array[0], out result))
		{
			result = 0.0;
			return TextConversionStatus.ParseFailure;
		}
		WorkFormatType workFormatType;
		if (array.Length < 2)
		{
			workFormatType = DefaultFormat;
		}
		else
		{
			DurationLabels durationLabels = textConverter.DurationLabelsTable.Find(initializeIfNotFound: true);
			if (durationLabels == null)
			{
				if (!tryParse)
				{
					throw new ArgumentException(textConverter.LCIDNotSupported, "s");
				}
				result2 = TextConversionStatus.LCIDNotSupported;
			}
			workFormatType = textConverter.Work.FromDurationType(durationLabels.ParseDurationSymbol(array[1]));
		}
		switch (workFormatType)
		{
		case WorkFormatType.Minutes:
			result *= 60.0;
			break;
		case WorkFormatType.Days:
			result = result / (double)textConverter.MinutesPerDay * 60.0;
			break;
		case WorkFormatType.Weeks:
			result = result / (double)textConverter.MinutesPerWeek * 60.0;
			break;
		case WorkFormatType.Months:
			result = result / (double)(textConverter.MinutesPerDay * textConverter.DaysPerMonth) * 60.0;
			break;
		case WorkFormatType.Quarters:
			result = result / (double)(textConverter.MinutesPerDay * textConverter.DaysPerMonth * 3) * 60.0;
			break;
		case WorkFormatType.Years:
			result = result / (double)textConverter.MinutesPerWeek / 52.0 * 60.0;
			break;
		default:
			result2 = TextConversionStatus.InvalidFormatType;
			if (!tryParse)
			{
				throw new ArgumentException("Invalid cost rate string.", "s");
			}
			break;
		case WorkFormatType.None:
		case WorkFormatType.Hours:
			break;
		}
		if (textConverter.Configuration.CostRateMultiplierEnabled)
		{
			result /= CostConverter.CostMultiplier;
		}
		return result2;
	}

	public string ToString(object value)
	{
		return ToString(value, DefaultFormat);
	}

	public string ToString(object value, WorkFormatType format)
	{
		string result = null;
		if ((value is string && textConverter.IsSuccess(ParseCore((string)value, tryParse: true, out var result2))) || Utilities.ConvertToDouble(value, out result2))
		{
			ToStringCore(result2, format, tryToString: false, useDefault: false, out result);
		}
		if (result == null)
		{
			result = textConverter.ErrorText;
		}
		return result;
	}

	private TextConversionStatus ToStringCore(double value, WorkFormatType format, bool tryToString, bool useDefault, out string result)
	{
		if (!Valid(format) || useDefault)
		{
			format = DefaultFormat;
		}
		switch (format)
		{
		case WorkFormatType.Minutes:
			value /= 60.0;
			break;
		case WorkFormatType.Days:
			value = value * (double)textConverter.MinutesPerDay / 60.0;
			break;
		case WorkFormatType.Weeks:
			value = value * (double)textConverter.MinutesPerWeek / 60.0;
			break;
		case WorkFormatType.Months:
			value = value * (double)textConverter.MinutesPerDay * (double)textConverter.DaysPerMonth / 60.0;
			break;
		case WorkFormatType.Quarters:
			value = value * (double)textConverter.MinutesPerDay * (double)textConverter.DaysPerMonth * 3.0 / 60.0;
			break;
		case WorkFormatType.Years:
			value = value * (double)textConverter.MinutesPerWeek * 52.0 / 60.0;
			break;
		}
		if (double.IsNaN(value))
		{
			result = textConverter.ErrorText;
			return TextConversionStatus.NaN;
		}
		result = value.ToString("c", textConverter.NumberFormat);
		result += textConverter.RateSeparator;
		if (!textConverter.AppendUnits(value, textConverter.Work.ToDurationType(format), omitSpace: false, ref result) && !tryToString)
		{
			throw new ArgumentException(textConverter.LCIDNotSupported);
		}
		return TextConversionStatus.Success;
	}

	private bool Valid(WorkFormatType type)
	{
		switch (type)
		{
		case WorkFormatType.None:
		case WorkFormatType.Minutes:
		case WorkFormatType.Hours:
		case WorkFormatType.Days:
		case WorkFormatType.Weeks:
		case WorkFormatType.Months:
		case WorkFormatType.Quarters:
		case WorkFormatType.Years:
			return true;
		default:
			return false;
		}
	}
}
