namespace Microsoft.Office.Project.Conversion;

public class NumberConverter
{
	private readonly TextConverter textConverter;

	public int DecimalDigits
	{
		get
		{
			return textConverter.Configuration.NumberDecimalDigits;
		}
		set
		{
			textConverter.Configuration.NumberDecimalDigits = value;
		}
	}

	public NumberConverter(TextConverter textConverter)
	{
		this.textConverter = textConverter;
	}

	public double Parse(string s)
	{
		textConverter.SetStatus(ParseCore(s, ignoreTrailingChars: false, allowHex: false, out var result), throwOnFatalError: true);
		return result;
	}

	public bool TryParse(string s, out double result)
	{
		return textConverter.IsSuccess(TryParseReturnStatus(s, out result));
	}

	public TextConversionStatus TryParseReturnStatus(string s, out double result)
	{
		TextConversionStatus textConversionStatus = ParseCore(s, ignoreTrailingChars: false, allowHex: false, out result);
		textConverter.SetStatus(textConversionStatus, throwOnFatalError: false);
		return textConversionStatus;
	}

	public bool TryParse(string s, bool ignoreTrailingChars, out double result)
	{
		TextConversionStatus status = ParseCore(s, ignoreTrailingChars, allowHex: false, out result);
		textConverter.SetStatus(status, throwOnFatalError: false);
		return textConverter.IsSuccess(status);
	}

	public bool TryParse(string s, bool ignoreTrailingChars, bool allowHex, out double result)
	{
		TextConversionStatus status = ParseCore(s, ignoreTrailingChars, allowHex, out result);
		textConverter.SetStatus(status, throwOnFatalError: false);
		return textConverter.IsSuccess(status);
	}

	private TextConversionStatus ParseCore(string s, bool ignoreTrailingChars, bool allowHex, out double result)
	{
		if (string.IsNullOrEmpty(s))
		{
			result = 0.0;
			return TextConversionStatus.MissingInput;
		}
		s = Utilities.NormalizeNumbers(s, textConverter.LocaleCulture);
		return Utilities.ParseDouble(s, 0, s.Length, DecimalDigits, ignoreTrailingChars, allowHex, textConverter.NumberFormat, out result);
	}

	public string ToString(object value)
	{
		string result = null;
		if ((value is string && textConverter.IsSuccess(ParseCore((string)value, ignoreTrailingChars: false, allowHex: false, out var result2))) || Utilities.ConvertToDouble(value, out result2))
		{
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
		result = Utilities.DoubleToString(value, textConverter.NumberFormat, DecimalDigits);
		result = Utilities.TruncateZeros(result, textConverter.NumberFormat.NumberDecimalSeparator, DecimalDigits);
		return TextConversionStatus.Success;
	}
}
