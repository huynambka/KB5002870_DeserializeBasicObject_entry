using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Project.Conversion;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class TextConversionCallbackHandler
{
	protected static readonly string CALLBACK_COMMAND_TAG = "TextConvCallback.668D2E9E";

	private string callbackResult;

	public string CallbackResult => callbackResult;

	internal static string GetCallackArgPrefix(string controlId, ConversionType conversionType, string currencySetting)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}|{1}|{2}|{3}|", CALLBACK_COMMAND_TAG, controlId, Convert.ToInt32(conversionType, CultureInfo.InvariantCulture), currencySetting);
	}

	internal static TextConversionCallbackHandler GetInstance(string eventArgument)
	{
		if (!ParseEventArguments(eventArgument, out var controlId, out var conversionType, out var originalValue, out var currencySetting))
		{
			return null;
		}
		try
		{
			string convertedValue = ConvertValue(conversionType, currencySetting, originalValue);
			return new TextConversionCallbackHandler(controlId, originalValue, convertedValue);
		}
		catch (ArgumentException)
		{
			return null;
		}
	}

	private static string ConvertValue(ConversionType conversionType, string currencySetting, string originalValue)
	{
		TextConverter textConverter = new TextConverter(PJContext.Current);
		textConverter.SetCurrency(currencySetting);
		return textConverter.ToString(conversionType, originalValue);
	}

	private static string ReadNextArgument(ref string arguments)
	{
		string[] array = arguments.Split(new char[1] { '|' }, 2);
		if (array.Length < 2)
		{
			arguments = string.Empty;
		}
		else
		{
			arguments = array[1];
		}
		return array[0];
	}

	private static bool ParseEventArguments(string eventArgument, out string controlId, out ConversionType conversionType, out string originalValue, out string currencySetting)
	{
		if (ReadCommandTagFromArguments(ref eventArgument) && ReadStringFromArguments(ref eventArgument, out controlId) && ReadConversionTypeFromArguments(ref eventArgument, out conversionType) && ReadStringFromArguments(ref eventArgument, out currencySetting))
		{
			originalValue = eventArgument;
			return true;
		}
		controlId = string.Empty;
		conversionType = ConversionType.Invalid;
		originalValue = string.Empty;
		currencySetting = string.Empty;
		return false;
	}

	private static bool ReadCommandTagFromArguments(ref string eventArgument)
	{
		string text = ReadNextArgument(ref eventArgument);
		return CALLBACK_COMMAND_TAG == text;
	}

	private static bool ReadStringFromArguments(ref string eventArgument, out string parameterValue)
	{
		parameterValue = ReadNextArgument(ref eventArgument);
		return !string.IsNullOrEmpty(parameterValue);
	}

	private static bool ReadConversionTypeFromArguments(ref string eventArgument, out ConversionType conversionType)
	{
		if (!ReadStringFromArguments(ref eventArgument, out var parameterValue))
		{
			conversionType = ConversionType.Invalid;
			return false;
		}
		conversionType = (ConversionType)Convert.ToInt32(parameterValue);
		return true;
	}

	private static string EscapeQuotes(string unescapedString)
	{
		return unescapedString.Replace("\\", "\\\\").Replace("\"", "\\\"");
	}

	protected TextConversionCallbackHandler(string controlId, string originalValue, string convertedValue)
	{
		callbackResult = MarshalDictionaryForJavaScript(new Dictionary<string, string>
		{
			{ "controlId", controlId },
			{ "originalValue", originalValue },
			{ "convertedValue", convertedValue }
		});
	}

	private static string MarshalDictionaryForJavaScript(Dictionary<string, string> parameters)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, string> parameter in parameters)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\"{0}\":\"{1}\",", new object[2]
			{
				parameter.Key,
				EscapeQuotes(parameter.Value)
			});
		}
		return $"{{ {stringBuilder.ToString().TrimEnd(',')} }}";
	}
}
