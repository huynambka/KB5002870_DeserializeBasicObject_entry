using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.REST.SearchResult;

internal static class FieldExtensions
{
	public static string ExtractStringField(this IEnumerable<KeyValue> keyValues, string key, bool safeExtract)
	{
		KeyValue keyValue = keyValues.FirstOrDefault((KeyValue x) => x.Key == key);
		if (safeExtract && keyValue == null)
		{
			return null;
		}
		if (keyValue != null)
		{
			return RemoveQuotes(keyValue.Value);
		}
		throw new KeyNotFoundException(key);
	}

	public static bool TryExtractStringField(this IEnumerable<KeyValue> keyValues, string key, out string value)
	{
		KeyValue keyValue = keyValues.FirstOrDefault((KeyValue x) => x.Key == key);
		if (keyValue != null)
		{
			value = keyValue.Value;
			return true;
		}
		value = null;
		return false;
	}

	public static bool TryExtractObjectField(this IEnumerable<KeyValue> keyValues, string key, out object value, StringComparison keyComparison = StringComparison.InvariantCulture)
	{
		KeyValue keyValue = keyValues.FirstOrDefault((KeyValue x) => string.Equals(x.Key, key, keyComparison));
		if (keyValue != null)
		{
			value = keyValue.Value;
			return true;
		}
		value = null;
		return false;
	}

	public static bool TryExtractDateTimeField(this IEnumerable<KeyValue> keyValues, string key, out DateTime value)
	{
		KeyValue keyValue = keyValues.FirstOrDefault((KeyValue x) => x.Key == key);
		if (keyValue != null)
		{
			return DateTime.TryParse(keyValue.Value, out value);
		}
		value = default(DateTime);
		return false;
	}

	public static int ExtractIntField(this IEnumerable<KeyValue> keyValues, string key)
	{
		KeyValue keyValue = keyValues.FirstOrDefault((KeyValue x) => x.Key == key);
		if (keyValue != null)
		{
			string value = keyValue.Value;
			if (!string.IsNullOrWhiteSpace(value) && int.TryParse(value, out var result))
			{
				return result;
			}
		}
		return 0;
	}

	public static long ExtractLongField(this IEnumerable<KeyValue> keyValues, string key)
	{
		KeyValue keyValue = keyValues.FirstOrDefault((KeyValue x) => x.Key == key);
		if (keyValue != null)
		{
			string value = keyValue.Value;
			if (!string.IsNullOrWhiteSpace(value) && long.TryParse(value, out var result))
			{
				return result;
			}
		}
		return 0L;
	}

	public static ulong ExtractULongField(this IEnumerable<KeyValue> keyValues, string key)
	{
		KeyValue keyValue = keyValues.FirstOrDefault((KeyValue x) => x.Key == key);
		if (keyValue != null)
		{
			string value = keyValue.Value;
			if (!string.IsNullOrWhiteSpace(value) && ulong.TryParse(value, out var result))
			{
				return result;
			}
		}
		return 0uL;
	}

	public static DateTime ExtractDateTimeField(this IEnumerable<KeyValue> keyValues, string key)
	{
		KeyValue keyValue = keyValues.FirstOrDefault((KeyValue x) => x.Key == key);
		if (keyValue != null && DateTime.TryParse(keyValue.Value, out var result))
		{
			return result;
		}
		return DateTime.MinValue;
	}

	public static bool TryExtractIntField(this IEnumerable<KeyValue> keyValues, string key, out int value)
	{
		KeyValue keyValue = keyValues.FirstOrDefault((KeyValue x) => x.Key == key);
		if (keyValue != null)
		{
			return int.TryParse(keyValue.Value, out value);
		}
		value = 0;
		return false;
	}

	public static bool TryExtractUlongField(this IEnumerable<KeyValue> keyValues, string key, out ulong value)
	{
		KeyValue keyValue = keyValues.FirstOrDefault((KeyValue x) => x.Key == key);
		if (keyValue != null)
		{
			return ulong.TryParse(keyValue.Value, out value);
		}
		value = 0uL;
		return false;
	}

	public static bool TryExtractBooleanField(this IEnumerable<KeyValue> keyValues, string key, out bool value)
	{
		KeyValue keyValue = keyValues.FirstOrDefault((KeyValue x) => x.Key == key);
		if (keyValue != null)
		{
			return bool.TryParse(keyValue.Value, out value);
		}
		value = false;
		return false;
	}

	private static string RemoveQuotes(string s)
	{
		if (s == null)
		{
			return null;
		}
		int length = s.Length;
		if (length < 2 || s[0] != '\'' || s[length - 1] != '\'')
		{
			return s;
		}
		return s.Substring(1, length - 2);
	}

	[Conditional("DEBUG")]
	private static void CheckArguments(IEnumerable<KeyValue> keyValues, string key)
	{
		if (keyValues == null)
		{
			throw new ArgumentNullException("keyValues", "Null keyValues not allowed");
		}
		if (key == null)
		{
			throw new ArgumentNullException("key", "Null key not allowed");
		}
		if (string.IsNullOrWhiteSpace(key))
		{
			throw new ArgumentException("Empty key not allowed", "key");
		}
	}
}
