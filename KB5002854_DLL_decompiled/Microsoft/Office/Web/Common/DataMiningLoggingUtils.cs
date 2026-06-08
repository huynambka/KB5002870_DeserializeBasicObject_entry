using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Script.Serialization;

namespace Microsoft.Office.Web.Common;

public static class DataMiningLoggingUtils
{
	private static readonly JavaScriptSerializer _jsonSerializer = new JavaScriptSerializer();

	private static readonly Dictionary<char, char> _restrictedReplacements = new Dictionary<char, char>
	{
		{ '{', '[' },
		{ '}', ']' }
	};

	private static readonly char[] _restrictedDelimiters = _restrictedReplacements.Keys.ToArray();

	public static string FormatArrayOfValues(string friendlyText, object[] values)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[2]
		{
			NormalizeFriendlyText(friendlyText),
			_jsonSerializer.Serialize(values)
		});
	}

	public static string FormatArrayOfValuesWithoutFriendlyText(object[] values)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { _jsonSerializer.Serialize(values) });
	}

	public static string FormatSingleValue(string friendlyText, string fieldName, object fieldValue)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary[fieldName] = fieldValue;
		return FormatValues(friendlyText, dictionary);
	}

	public static string FormatValues(string friendlyText, Dictionary<string, object> fields)
	{
		return FormatValues(friendlyText, (IDictionary<string, object>)fields);
	}

	public static string FormatValues(string friendlyText, IDictionary<string, object> fields)
	{
		friendlyText = NormalizeFriendlyText(friendlyText);
		return string.Format(CultureInfo.InvariantCulture, "{0}: {1}", new object[2]
		{
			friendlyText,
			_jsonSerializer.Serialize(fields)
		});
	}

	private static string NormalizeFriendlyText(string friendlyText)
	{
		if (friendlyText != null && friendlyText.IndexOfAny(_restrictedDelimiters) != -1)
		{
			foreach (KeyValuePair<char, char> restrictedReplacement in _restrictedReplacements)
			{
				friendlyText = friendlyText.Replace(restrictedReplacement.Key, restrictedReplacement.Value);
			}
		}
		return friendlyText;
	}

	public static string FormatValuesWithoutFriendlyText(Dictionary<string, object> fields)
	{
		return FormatValuesWithoutFriendlyText((IDictionary<string, object>)fields);
	}

	public static string FormatValuesWithoutFriendlyText(IDictionary<string, object> fields)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { _jsonSerializer.Serialize(fields) });
	}

	public static Dictionary<string, string> ParseJSON(string json)
	{
		return ParseJSON<string>(json);
	}

	public static Dictionary<string, object> ParseJSONAsObjectValues(string json)
	{
		return ParseJSON<object>(json);
	}

	private static Dictionary<string, TValue> ParseJSON<TValue>(string json)
	{
		if (string.IsNullOrEmpty(json))
		{
			return null;
		}
		int num = json.IndexOf('{');
		if (num > 0)
		{
			json = json.Substring(num);
		}
		int num2 = json.IndexOf("====== PII KEY LOOKUP TABLE ======", StringComparison.Ordinal);
		if (num2 > 0)
		{
			json = json.Substring(0, num2).TrimEnd();
		}
		return _jsonSerializer.Deserialize<Dictionary<string, TValue>>(json);
	}

	public static Dictionary<string, TValue> ReadJsonString<TValue>(string json)
	{
		if (!string.IsNullOrEmpty(json))
		{
			try
			{
				return ParseJSON<TValue>(json);
			}
			catch (ArgumentException)
			{
				Log.TraceTag(17921043u, (LogCategory)904, Log.Level.Warning, "The JSON contained something unexpected so couldn't be parsed");
			}
			catch (InvalidOperationException)
			{
				Log.TraceTag(17921044u, (LogCategory)904, Log.Level.Warning, "The JSON couldn't be parsed into a string dictionary");
			}
		}
		return null;
	}

	public static void AddToLoggingDataIfNotNullOrEmpty(Dictionary<string, object> loggingData, string name, object value)
	{
		AddToLoggingDataIfNotNullOrEmpty(loggingData, name, value, overwriteIfExisting: true);
	}

	public static void AddToLoggingDataIfNotNullOrEmpty(Dictionary<string, object> loggingData, string name, object value, bool overwriteIfExisting)
	{
		if (value == null || !(value.ToString() != string.Empty))
		{
			return;
		}
		if (loggingData.ContainsKey(name))
		{
			if (overwriteIfExisting)
			{
				loggingData[name] = value;
			}
		}
		else
		{
			loggingData.Add(name, value);
		}
	}

	public static string GetJsonFormattedExceptionInfoForLogging(string context, Exception exception, string additionalDetails = null, bool includeMessage = true, bool includeSource = true, bool includeStackTrace = false)
	{
		if (string.IsNullOrEmpty(context) || exception == null)
		{
			return string.Empty;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("LogType", "ExceptionInfo");
		AddToLoggingDataIfNotNullOrEmpty(dictionary, "Context", context);
		if (includeMessage)
		{
			AddToLoggingDataIfNotNullOrEmpty(dictionary, "Message", exception.Message);
		}
		if (includeSource)
		{
			AddToLoggingDataIfNotNullOrEmpty(dictionary, "Source", exception.Source);
		}
		if (includeStackTrace)
		{
			AddToLoggingDataIfNotNullOrEmpty(dictionary, "Callstack", exception.StackTrace);
		}
		AddToLoggingDataIfNotNullOrEmpty(dictionary, "AdditionalDetails", additionalDetails);
		return FormatValuesWithoutFriendlyText(dictionary);
	}

	public static string GetJsonFormattedWarningOrErrorInfoForLogging(string context, string message, string additionalDetails = null, string callstack = null)
	{
		if (string.IsNullOrEmpty(context) || string.IsNullOrEmpty(message))
		{
			return string.Empty;
		}
		Dictionary<string, object> obj = new Dictionary<string, object> { { "LogType", "WarningOrErrorInfo" } };
		AddToLoggingDataIfNotNullOrEmpty(obj, "Context", context);
		AddToLoggingDataIfNotNullOrEmpty(obj, "Message", message);
		AddToLoggingDataIfNotNullOrEmpty(obj, "AdditionalDetails", additionalDetails);
		AddToLoggingDataIfNotNullOrEmpty(obj, "Callstack", callstack);
		return FormatValuesWithoutFriendlyText(obj);
	}
}
