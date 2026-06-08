namespace Microsoft.Office.Project.Conversion;

public class StringConverter
{
	private readonly TextConverter textConverter;

	public StringConverter(TextConverter textConverter)
	{
		this.textConverter = textConverter;
	}

	public string Parse(string s)
	{
		textConverter.SetStatus(TextConversionStatus.Success, throwOnFatalError: false);
		return s;
	}

	public bool TryParse(string s, out string result)
	{
		return textConverter.IsSuccess(TryParseReturnStatus(s, out result));
	}

	public TextConversionStatus TryParseReturnStatus(string s, out string result)
	{
		result = s;
		textConverter.SetStatus(TextConversionStatus.Success, throwOnFatalError: false);
		return TextConversionStatus.Success;
	}

	public string ToString(object value)
	{
		if (value != null)
		{
			return value.ToString();
		}
		return string.Empty;
	}
}
