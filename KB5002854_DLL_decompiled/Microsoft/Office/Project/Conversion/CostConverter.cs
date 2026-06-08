using System;
using System.Globalization;

namespace Microsoft.Office.Project.Conversion;

public class CostConverter
{
	public static readonly int CostMultiplier = 100;

	private readonly TextConverter textConverter;

	public bool MultiplierEnabled
	{
		get
		{
			return textConverter.Configuration.CostMultiplierEnabled;
		}
		set
		{
			textConverter.Configuration.CostMultiplierEnabled = value;
		}
	}

	public CostConverter(TextConverter textConverter)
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
		bool flag = true;
		s = Utilities.NormalizeNumbers(s, textConverter.LocaleCulture);
		if (tryParse)
		{
			flag = double.TryParse(s, NumberStyles.Currency, textConverter.NumberFormat, out result);
		}
		else
		{
			try
			{
				result = double.Parse(s, NumberStyles.Currency, textConverter.NumberFormat);
			}
			catch (FormatException)
			{
				flag = false;
			}
		}
		bool lostPrecision = false;
		if (flag)
		{
			result = (MultiplierEnabled ? Utilities.Round(result * (double)CostMultiplier, 0, out lostPrecision) : Utilities.Round(result, 2, out lostPrecision));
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

	public string ToString(object value)
	{
		string result = null;
		if ((value is string && textConverter.IsSuccess(ParseCore((string)value, tryParse: true, out var result2))) || Utilities.ConvertToDouble(value, out result2))
		{
			if (MultiplierEnabled)
			{
				result2 /= (double)CostMultiplier;
			}
			ToStringCore(result2, out result);
		}
		if (result == null)
		{
			result = textConverter.ErrorText;
		}
		return result;
	}

	private TextConversionStatus ToStringCore(double value, out string result)
	{
		if (double.IsNaN(value))
		{
			result = textConverter.ErrorText;
			return TextConversionStatus.NaN;
		}
		result = value.ToString("c", textConverter.NumberFormat);
		return TextConversionStatus.Success;
	}
}
