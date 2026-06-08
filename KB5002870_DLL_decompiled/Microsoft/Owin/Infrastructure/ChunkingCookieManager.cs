using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.Owin.Infrastructure;

public class ChunkingCookieManager : ICookieManager
{
	public int? ChunkSize { get; set; }

	public bool ThrowForPartialCookies { get; set; }

	public ChunkingCookieManager()
	{
		ChunkSize = 4090;
		ThrowForPartialCookies = true;
	}

	private static int ParseChunksCount(string value)
	{
		if (value != null && value.StartsWith("chunks:", StringComparison.Ordinal))
		{
			string s = value.Substring("chunks:".Length);
			if (int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out var result))
			{
				return result;
			}
		}
		return 0;
	}

	public string GetRequestCookie(IOwinContext context, string key)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		RequestCookieCollection cookies = context.Request.Cookies;
		string text = cookies[key];
		int num = ParseChunksCount(text);
		if (num > 0)
		{
			bool flag = false;
			string[] array = new string[num];
			for (int i = 1; i <= num; i++)
			{
				string text2 = cookies[key + "C" + i.ToString(CultureInfo.InvariantCulture)];
				if (text2 == null)
				{
					if (ThrowForPartialCookies)
					{
						int num2 = 0;
						for (int j = 0; j < i - 1; j++)
						{
							num2 += array[j].Length;
						}
						throw new FormatException(string.Format(CultureInfo.CurrentCulture, Resources.Exception_ImcompleteChunkedCookie, new object[3]
						{
							i - 1,
							num,
							num2
						}));
					}
					return text;
				}
				if (IsQuoted(text2))
				{
					flag = true;
					text2 = RemoveQuotes(text2);
				}
				array[i - 1] = text2;
			}
			string text3 = string.Join(string.Empty, array);
			if (flag)
			{
				text3 = Quote(text3);
			}
			return text3;
		}
		return text;
	}

	public void AppendResponseCookie(IOwinContext context, string key, string value, CookieOptions options)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (options == null)
		{
			throw new ArgumentNullException("options");
		}
		bool flag = !string.IsNullOrEmpty(options.Domain);
		bool flag2 = !string.IsNullOrEmpty(options.Path);
		bool hasValue = options.Expires.HasValue;
		string text = Uri.EscapeDataString(key);
		string text2 = text + "=";
		string text3 = ((!flag) ? null : "; domain=") + ((!flag) ? null : options.Domain) + ((!flag2) ? null : "; path=") + ((!flag2) ? null : options.Path) + ((!hasValue) ? null : "; expires=") + ((!hasValue) ? null : (options.Expires.Value.ToString("ddd, dd-MMM-yyyy HH:mm:ss ", CultureInfo.InvariantCulture) + "GMT")) + ((!options.Secure) ? null : "; secure") + ((!options.HttpOnly) ? null : "; HttpOnly");
		value = value ?? string.Empty;
		bool flag3 = false;
		if (IsQuoted(value))
		{
			flag3 = true;
			value = RemoveQuotes(value);
		}
		string text4 = Uri.EscapeDataString(value);
		IHeaderDictionary headers = context.Response.Headers;
		if (!ChunkSize.HasValue || ChunkSize.Value > text2.Length + text4.Length + text3.Length + (flag3 ? 2 : 0))
		{
			string text5 = text2 + (flag3 ? Quote(text4) : text4) + text3;
			headers.AppendValues("Set-Cookie", text5);
			return;
		}
		if (ChunkSize.Value < text2.Length + text3.Length + (flag3 ? 2 : 0) + 10)
		{
			throw new InvalidOperationException(Resources.Exception_CookieLimitTooSmall);
		}
		int num = ChunkSize.Value - text2.Length - text3.Length - (flag3 ? 2 : 0) - 3;
		int num2 = (int)Math.Ceiling((double)text4.Length * 1.0 / (double)num);
		headers.AppendValues("Set-Cookie", text2 + "chunks:" + num2.ToString(CultureInfo.InvariantCulture) + text3);
		string[] array = new string[num2];
		int num3 = 0;
		for (int i = 1; i <= num2; i++)
		{
			int val = text4.Length - num3;
			int num4 = Math.Min(num, val);
			string text6 = text4.Substring(num3, num4);
			num3 += num4;
			array[i - 1] = text + "C" + i.ToString(CultureInfo.InvariantCulture) + "=" + (flag3 ? "\"" : string.Empty) + text6 + (flag3 ? "\"" : string.Empty) + text3;
		}
		headers.AppendValues("Set-Cookie", array);
	}

	public void DeleteCookie(IOwinContext context, string key, CookieOptions options)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (options == null)
		{
			throw new ArgumentNullException("options");
		}
		string text = Uri.EscapeDataString(key);
		List<string> keys = new List<string>();
		keys.Add(text + "=");
		string value = context.Request.Cookies[key];
		int num = ParseChunksCount(value);
		if (num > 0)
		{
			for (int i = 1; i <= num + 1; i++)
			{
				string text2 = text + "C" + i.ToString(CultureInfo.InvariantCulture);
				keys.Add(text2 + "=");
			}
		}
		bool flag = !string.IsNullOrEmpty(options.Domain);
		bool flag2 = !string.IsNullOrEmpty(options.Path);
		Func<string, bool> predicate = (string text3) => keys.Any((string k) => text3.StartsWith(k, StringComparison.OrdinalIgnoreCase));
		Func<string, bool> rejectPredicate;
		if (flag)
		{
			rejectPredicate = (string text3) => predicate(text3) && text3.IndexOf("domain=" + options.Domain, StringComparison.OrdinalIgnoreCase) != -1;
		}
		else if (flag2)
		{
			rejectPredicate = (string text3) => predicate(text3) && text3.IndexOf("path=" + options.Path, StringComparison.OrdinalIgnoreCase) != -1;
		}
		else
		{
			rejectPredicate = (string arg) => predicate(arg);
		}
		IHeaderDictionary headers = context.Response.Headers;
		IList<string> values = headers.GetValues("Set-Cookie");
		if (values != null)
		{
			headers.SetValues("Set-Cookie", values.Where((string arg) => !rejectPredicate(arg)).ToArray());
		}
		AppendResponseCookie(context, key, string.Empty, new CookieOptions
		{
			Path = options.Path,
			Domain = options.Domain,
			Expires = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)
		});
		for (int num2 = 1; num2 <= num; num2++)
		{
			AppendResponseCookie(context, key + "C" + num2.ToString(CultureInfo.InvariantCulture), string.Empty, new CookieOptions
			{
				Path = options.Path,
				Domain = options.Domain,
				Expires = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)
			});
		}
	}

	private static bool IsQuoted(string value)
	{
		if (value.Length >= 2 && value[0] == '"')
		{
			return value[value.Length - 1] == '"';
		}
		return false;
	}

	private static string RemoveQuotes(string value)
	{
		return value.Substring(1, value.Length - 2);
	}

	private static string Quote(string value)
	{
		return '"' + value + '"';
	}
}
