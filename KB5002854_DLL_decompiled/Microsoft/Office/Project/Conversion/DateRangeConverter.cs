using System;
using System.Text;

namespace Microsoft.Office.Project.Conversion;

public class DateRangeConverter
{
	private readonly TextConverter textConverter;

	private string separator;

	public string Separator
	{
		get
		{
			return separator;
		}
		set
		{
			if (value == null)
			{
				throw new InvalidOperationException("Date range separator cannot be null.");
			}
			separator = value;
		}
	}

	public DateRangeConverter(TextConverter textConverter)
	{
		this.textConverter = textConverter;
		separator = "-";
	}

	public void Parse(string s, out DateTime start, out DateTime finish)
	{
		textConverter.SetStatus(TryParseReturnStatus(s, MissingTimeAction.None, out start, out finish), throwOnFatalError: true);
	}

	public bool TryParse(string s, out DateTime start, out DateTime finish)
	{
		return textConverter.IsSuccess(TryParseReturnStatus(s, MissingTimeAction.None, out start, out finish));
	}

	public TextConversionStatus TryParseReturnStatus(string s, MissingTimeAction missingTimeAction, out DateTime start, out DateTime finish)
	{
		TextConversionStatus textConversionStatus = TextConversionStatus.MissingInput;
		start = DateTime.MaxValue;
		finish = DateTime.MaxValue;
		if (!string.IsNullOrEmpty(s))
		{
			s = Utilities.NormalizeNumbers(s, textConverter.LocaleCulture);
			string[] array = s.Split(new string[1] { separator }, StringSplitOptions.RemoveEmptyEntries);
			if (array == null || array.Length < 2)
			{
				return TextConversionStatus.MissingInput;
			}
			textConversionStatus = textConverter.Date.TryParseReturnStatus(array[0], (missingTimeAction != MissingTimeAction.None) ? MissingTimeAction.DefaultStart : MissingTimeAction.None, out start);
			if (textConverter.IsSuccess(textConversionStatus))
			{
				string text = array[1].Trim();
				if (text == separator)
				{
					if (array.Length < 3)
					{
						return TextConversionStatus.MissingInput;
					}
					text = array[2];
				}
				textConversionStatus = textConverter.Date.TryParseReturnStatus(text, (missingTimeAction != MissingTimeAction.None) ? MissingTimeAction.DefaultFinish : MissingTimeAction.None, out finish);
			}
		}
		textConverter.SetStatus(textConversionStatus, throwOnFatalError: false);
		return textConversionStatus;
	}

	public string ToString(object start, object finish)
	{
		return ToString(start, finish, textConverter.Date.DefaultFormat);
	}

	public string ToString(object start, object finish, DateFormatType format)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(textConverter.Date.ToString(start, format));
		stringBuilder.Append(" ");
		stringBuilder.Append(separator);
		stringBuilder.Append(" ");
		stringBuilder.Append(textConverter.Date.ToString(finish, format));
		return stringBuilder.ToString();
	}
}
