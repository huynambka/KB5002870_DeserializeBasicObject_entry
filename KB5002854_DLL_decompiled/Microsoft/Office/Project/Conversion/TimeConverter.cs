using System;

namespace Microsoft.Office.Project.Conversion;

public class TimeConverter
{
	private readonly TextConverter textConverter;

	public TimeConverter(TextConverter textConverter)
	{
		this.textConverter = textConverter;
	}

	public TimeSpan Parse(string s)
	{
		bool dateConstrainToProjectRange = textConverter.Configuration.DateConstrainToProjectRange;
		textConverter.Configuration.DateConstrainToProjectRange = false;
		TimeSpan timeOfDay = textConverter.Date.Parse(s).TimeOfDay;
		textConverter.Configuration.DateConstrainToProjectRange = dateConstrainToProjectRange;
		return timeOfDay;
	}

	public bool TryParse(string s, out TimeSpan result)
	{
		bool dateConstrainToProjectRange = textConverter.Configuration.DateConstrainToProjectRange;
		textConverter.Configuration.DateConstrainToProjectRange = false;
		bool result2 = textConverter.IsSuccess(TryParseReturnStatus(s, out result));
		textConverter.Configuration.DateConstrainToProjectRange = dateConstrainToProjectRange;
		return result2;
	}

	public TextConversionStatus TryParseReturnStatus(string s, out TimeSpan result)
	{
		bool dateConstrainToProjectRange = textConverter.Configuration.DateConstrainToProjectRange;
		textConverter.Configuration.DateConstrainToProjectRange = false;
		DateTime result3;
		TextConversionStatus result2 = textConverter.Date.TryParseReturnStatus(s, MissingTimeAction.None, out result3);
		result = result3.TimeOfDay;
		textConverter.Configuration.DateConstrainToProjectRange = dateConstrainToProjectRange;
		return result2;
	}

	public string ToString(object value)
	{
		bool dateConstrainToProjectRange = textConverter.Configuration.DateConstrainToProjectRange;
		textConverter.Configuration.DateConstrainToProjectRange = false;
		string result = textConverter.Date.ToString(value, DateFormatType.ShortTime);
		textConverter.Configuration.DateConstrainToProjectRange = dateConstrainToProjectRange;
		return result;
	}
}
