using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Owin.Infrastructure;

internal static class OwinHelpers
{
	private static readonly Action<string, string, object> AddCookieCallback = delegate(string name, string value, object state)
	{
		IDictionary<string, string> dictionary = (IDictionary<string, string>)state;
		if (!dictionary.ContainsKey(name))
		{
			dictionary.Add(name, value);
		}
	};

	private static readonly char[] SemicolonAndComma = new char[2] { ';', ',' };

	private static readonly Action<string, string, object> AppendItemCallback = delegate(string name, string value, object state)
	{
		IDictionary<string, List<string>> dictionary = (IDictionary<string, List<string>>)state;
		if (!dictionary.TryGetValue(name, out var value2))
		{
			dictionary.Add(name, new List<string>(1) { value });
		}
		else
		{
			value2.Add(value);
		}
	};

	private static readonly char[] AmpersandAndSemicolon = new char[2] { '&', ';' };

	internal static IDictionary<string, string> GetCookies(IOwinRequest request)
	{
		IDictionary<string, string> dictionary = request.Get<IDictionary<string, string>>("Microsoft.Owin.Cookies#dictionary");
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
			request.Set("Microsoft.Owin.Cookies#dictionary", dictionary);
		}
		string header = GetHeader(request.Headers, "Cookie");
		if (request.Get<string>("Microsoft.Owin.Cookies#text") != header)
		{
			dictionary.Clear();
			ParseDelimited(header, SemicolonAndComma, AddCookieCallback, dictionary);
			request.Set("Microsoft.Owin.Cookies#text", header);
		}
		return dictionary;
	}

	internal static void ParseDelimited(string text, char[] delimiters, Action<string, string, object> callback, object state)
	{
		int length = text.Length;
		int num = text.IndexOf('=');
		if (num == -1)
		{
			num = length;
		}
		int i = 0;
		while (i < length)
		{
			int num2 = text.IndexOfAny(delimiters, i);
			if (num2 == -1)
			{
				num2 = length;
			}
			if (num < num2)
			{
				for (; i != num && char.IsWhiteSpace(text[i]); i++)
				{
				}
				string text2 = text.Substring(i, num - i);
				string text3 = text.Substring(num + 1, num2 - num - 1);
				callback(Uri.UnescapeDataString(text2.Replace('+', ' ')), Uri.UnescapeDataString(text3.Replace('+', ' ')), state);
				num = text.IndexOf('=', num2);
				if (num == -1)
				{
					num = length;
				}
			}
			i = num2 + 1;
		}
	}

	public static string GetHeader(IDictionary<string, string[]> headers, string key)
	{
		string[] headerUnmodified = GetHeaderUnmodified(headers, key);
		if (headerUnmodified != null)
		{
			return string.Join(",", headerUnmodified);
		}
		return null;
	}

	public static IEnumerable<string> GetHeaderSplit(IDictionary<string, string[]> headers, string key)
	{
		string[] headerUnmodified = GetHeaderUnmodified(headers, key);
		if (headerUnmodified != null)
		{
			return GetHeaderSplitImplementation(headerUnmodified);
		}
		return null;
	}

	private static IEnumerable<string> GetHeaderSplitImplementation(string[] values)
	{
		foreach (HeaderSegment segment in new HeaderSegmentCollection(values))
		{
			HeaderSegment headerSegment = segment;
			if (headerSegment.Data.HasValue)
			{
				HeaderSegment headerSegment2 = segment;
				yield return DeQuote(headerSegment2.Data.Value);
			}
		}
	}

	public static string[] GetHeaderUnmodified(IDictionary<string, string[]> headers, string key)
	{
		if (headers == null)
		{
			throw new ArgumentNullException("headers");
		}
		if (!headers.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	public static void SetHeader(IDictionary<string, string[]> headers, string key, string value)
	{
		if (headers == null)
		{
			throw new ArgumentNullException("headers");
		}
		if (string.IsNullOrWhiteSpace(key))
		{
			throw new ArgumentNullException("key");
		}
		if (string.IsNullOrWhiteSpace(value))
		{
			headers.Remove(key);
			return;
		}
		headers[key] = new string[1] { value };
	}

	public static void SetHeaderJoined(IDictionary<string, string[]> headers, string key, params string[] values)
	{
		if (headers == null)
		{
			throw new ArgumentNullException("headers");
		}
		if (string.IsNullOrWhiteSpace(key))
		{
			throw new ArgumentNullException("key");
		}
		if (values == null || values.Length == 0)
		{
			headers.Remove(key);
			return;
		}
		headers[key] = new string[1] { string.Join(",", values.Select((string value) => QuoteIfNeeded(value))) };
	}

	private static string QuoteIfNeeded(string value)
	{
		if (!string.IsNullOrWhiteSpace(value) && value.Contains(',') && (value[0] != '"' || value[value.Length - 1] != '"'))
		{
			value = '"' + value + '"';
		}
		return value;
	}

	private static string DeQuote(string value)
	{
		if (!string.IsNullOrWhiteSpace(value) && value.Length > 1 && value[0] == '"' && value[value.Length - 1] == '"')
		{
			value = value.Substring(1, value.Length - 2);
		}
		return value;
	}

	public static void SetHeaderUnmodified(IDictionary<string, string[]> headers, string key, params string[] values)
	{
		if (headers == null)
		{
			throw new ArgumentNullException("headers");
		}
		if (string.IsNullOrWhiteSpace(key))
		{
			throw new ArgumentNullException("key");
		}
		if (values == null || values.Length == 0)
		{
			headers.Remove(key);
		}
		else
		{
			headers[key] = values;
		}
	}

	public static void SetHeaderUnmodified(IDictionary<string, string[]> headers, string key, IEnumerable<string> values)
	{
		if (headers == null)
		{
			throw new ArgumentNullException("headers");
		}
		headers[key] = values.ToArray();
	}

	public static void AppendHeader(IDictionary<string, string[]> headers, string key, string values)
	{
		if (!string.IsNullOrWhiteSpace(values))
		{
			string header = GetHeader(headers, key);
			if (header == null)
			{
				SetHeader(headers, key, values);
				return;
			}
			headers[key] = new string[1] { header + "," + values };
		}
	}

	public static void AppendHeaderJoined(IDictionary<string, string[]> headers, string key, params string[] values)
	{
		if (values == null || values.Length == 0)
		{
			return;
		}
		string header = GetHeader(headers, key);
		if (header == null)
		{
			SetHeaderJoined(headers, key, values);
			return;
		}
		headers[key] = new string[1] { header + "," + string.Join(",", values.Select((string value) => QuoteIfNeeded(value))) };
	}

	public static void AppendHeaderUnmodified(IDictionary<string, string[]> headers, string key, params string[] values)
	{
		if (values != null && values.Length != 0)
		{
			string[] headerUnmodified = GetHeaderUnmodified(headers, key);
			if (headerUnmodified == null)
			{
				SetHeaderUnmodified(headers, key, values);
			}
			else
			{
				SetHeaderUnmodified(headers, key, headerUnmodified.Concat(values));
			}
		}
	}

	internal static IDictionary<string, string[]> GetQuery(IOwinRequest request)
	{
		IDictionary<string, string[]> dictionary = request.Get<IDictionary<string, string[]>>("Microsoft.Owin.Query#dictionary");
		if (dictionary == null)
		{
			dictionary = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			request.Set("Microsoft.Owin.Query#dictionary", dictionary);
		}
		string value = request.QueryString.Value;
		if (request.Get<string>("Microsoft.Owin.Query#text") != value)
		{
			dictionary.Clear();
			Dictionary<string, List<string>> dictionary2 = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
			ParseDelimited(value, AmpersandAndSemicolon, AppendItemCallback, dictionary2);
			foreach (KeyValuePair<string, List<string>> item in dictionary2)
			{
				dictionary.Add(item.Key, item.Value.ToArray());
			}
			request.Set("Microsoft.Owin.Query#text", value);
		}
		return dictionary;
	}

	internal static IFormCollection GetForm(string text)
	{
		IDictionary<string, string[]> dictionary = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, List<string>> dictionary2 = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
		ParseDelimited(text, new char[1] { '&' }, AppendItemCallback, dictionary2);
		foreach (KeyValuePair<string, List<string>> item in dictionary2)
		{
			dictionary.Add(item.Key, item.Value.ToArray());
		}
		return new FormCollection(dictionary);
	}

	internal static string GetJoinedValue(IDictionary<string, string[]> store, string key)
	{
		string[] unmodifiedValues = GetUnmodifiedValues(store, key);
		if (unmodifiedValues != null)
		{
			return string.Join(",", unmodifiedValues);
		}
		return null;
	}

	internal static string[] GetUnmodifiedValues(IDictionary<string, string[]> store, string key)
	{
		if (store == null)
		{
			throw new ArgumentNullException("store");
		}
		if (!store.TryGetValue(key, out var value))
		{
			return null;
		}
		return value;
	}

	internal static string GetHost(IOwinRequest request)
	{
		IHeaderDictionary headers = request.Headers;
		string header = GetHeader(headers, "Host");
		if (!string.IsNullOrWhiteSpace(header))
		{
			return header;
		}
		string text = request.LocalIpAddress ?? "localhost";
		string text2 = request.Get<string>("server.LocalPort");
		if (!string.IsNullOrWhiteSpace(text2))
		{
			return text + ":" + text2;
		}
		return text;
	}
}
