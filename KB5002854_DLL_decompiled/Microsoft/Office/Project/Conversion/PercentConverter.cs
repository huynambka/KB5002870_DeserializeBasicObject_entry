namespace Microsoft.Office.Project.Conversion;

public class PercentConverter
{
	private readonly TextConverter textConverter;

	public bool ValidateRange
	{
		get
		{
			return textConverter.Configuration.PercentValidateRange;
		}
		set
		{
			textConverter.Configuration.PercentValidateRange = value;
		}
	}

	public PercentConverter(TextConverter textConverter)
	{
		this.textConverter = textConverter;
	}

	public double Parse(string s)
	{
		Utilities.StripStartEnd(ref s, textConverter.NumberFormat.PercentSymbol);
		double num = textConverter.Number.Parse(s);
		if (ValidateRange && textConverter.Status == TextConversionStatus.Success && (num < 0.0 || num > 100.0))
		{
			num = 0.0;
			textConverter.SetStatus(TextConversionStatus.PercentageOutOfRange, throwOnFatalError: true);
		}
		return num;
	}

	public bool TryParse(string s, out double result)
	{
		bool flag = textConverter.IsSuccess(TryParseReturnStatus(s, out result));
		if (ValidateRange && flag && (result < 0.0 || result > 100.0))
		{
			flag = false;
			textConverter.SetStatus(TextConversionStatus.PercentageOutOfRange, throwOnFatalError: false);
		}
		return flag;
	}

	public TextConversionStatus TryParseReturnStatus(string s, out double result)
	{
		Utilities.StripStartEnd(ref s, textConverter.NumberFormat.PercentSymbol);
		TextConversionStatus textConversionStatus = textConverter.Number.TryParseReturnStatus(s, out result);
		if (ValidateRange && textConversionStatus == TextConversionStatus.Success && (result < 0.0 || result > 100.0))
		{
			textConversionStatus = TextConversionStatus.PercentageOutOfRange;
			textConverter.SetStatus(textConversionStatus, throwOnFatalError: false);
		}
		return textConversionStatus;
	}

	public string ToString(object value)
	{
		if (textConverter.LocaleCulture.TextInfo.IsRightToLeft)
		{
			return textConverter.NumberFormat.PercentSymbol + textConverter.Number.ToString(value);
		}
		return textConverter.Number.ToString(value) + textConverter.NumberFormat.PercentSymbol;
	}
}
