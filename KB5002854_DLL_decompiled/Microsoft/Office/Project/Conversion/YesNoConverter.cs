using System;
using System.Globalization;
using System.Linq;

namespace Microsoft.Office.Project.Conversion;

public class YesNoConverter
{
	private readonly TextConverter textConverter;

	private readonly ResourceCache cache;

	private string[] validTrueStrings;

	private string[] validFalseStrings;

	public YesNoConverter(TextConverter textConverter, ResourceCache resourceCache)
	{
		if (resourceCache == null)
		{
			throw new ArgumentNullException("resourceCache");
		}
		this.textConverter = textConverter;
		cache = resourceCache;
	}

	public bool Parse(string s)
	{
		textConverter.SetStatus(ParseCore(s, out var result), throwOnFatalError: true);
		return result;
	}

	public bool TryParse(string s, out bool result)
	{
		return textConverter.IsSuccess(TryParseReturnStatus(s, out result));
	}

	public TextConversionStatus TryParseReturnStatus(string s, out bool result)
	{
		TextConversionStatus textConversionStatus = ParseCore(s, out result);
		textConverter.SetStatus(textConversionStatus, throwOnFatalError: false);
		return textConversionStatus;
	}

	private TextConversionStatus ParseCore(string s, out bool result)
	{
		if (string.IsNullOrEmpty(s))
		{
			result = false;
			return TextConversionStatus.MissingInput;
		}
		StringComparer comparer = StringComparer.Create(textConverter.LocaleCulture, ignoreCase: true);
		EnsureValidBoolStringsLoaded();
		if (validTrueStrings.Contains(s, comparer))
		{
			result = true;
			return TextConversionStatus.Success;
		}
		if (validFalseStrings.Contains(s, comparer))
		{
			result = false;
			return TextConversionStatus.Success;
		}
		result = false;
		return TextConversionStatus.ParseFailure;
	}

	public string ToString(object value)
	{
		EnsureValidBoolStringsLoaded();
		if (!Convert.ToBoolean(value, CultureInfo.InvariantCulture))
		{
			return validFalseStrings[0];
		}
		return validTrueStrings[0];
	}

	private void EnsureValidBoolStringsLoaded()
	{
		if (validTrueStrings == null)
		{
			validTrueStrings = cache.GetString("BOOL_VALID_YES_VALUES", textConverter).Split(',');
			validFalseStrings = cache.GetString("BOOL_VALID_NO_VALUES", textConverter).Split(',');
		}
	}
}
