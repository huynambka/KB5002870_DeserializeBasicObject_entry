using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Microsoft.Owin;

public class ResponseCookieCollection
{
	private IHeaderDictionary Headers { get; set; }

	public ResponseCookieCollection(IHeaderDictionary headers)
	{
		if (headers == null)
		{
			throw new ArgumentNullException("headers");
		}
		Headers = headers;
	}

	public void Append(string key, string value)
	{
		Headers.AppendValues("Set-Cookie", Uri.EscapeDataString(key) + "=" + Uri.EscapeDataString(value) + "; path=/");
	}

	public void Append(string key, string value, CookieOptions options)
	{
		if (options == null)
		{
			throw new ArgumentNullException("options");
		}
		bool flag = !string.IsNullOrEmpty(options.Domain);
		bool flag2 = !string.IsNullOrEmpty(options.Path);
		bool hasValue = options.Expires.HasValue;
		string text = Uri.EscapeDataString(key) + "=" + Uri.EscapeDataString(value ?? string.Empty) + ((!flag) ? null : "; domain=") + ((!flag) ? null : options.Domain) + ((!flag2) ? null : "; path=") + ((!flag2) ? null : options.Path) + ((!hasValue) ? null : "; expires=") + ((!hasValue) ? null : (options.Expires.Value.ToString("ddd, dd-MMM-yyyy HH:mm:ss ", CultureInfo.InvariantCulture) + "GMT")) + ((!options.Secure) ? null : "; secure") + ((!options.HttpOnly) ? null : "; HttpOnly");
		Headers.AppendValues("Set-Cookie", text);
	}

	public void Delete(string key)
	{
		Func<string, bool> predicate = (string value) => value.StartsWith(key + "=", StringComparison.OrdinalIgnoreCase);
		string[] array = new string[1] { Uri.EscapeDataString(key) + "=; expires=Thu, 01-Jan-1970 00:00:00 GMT" };
		IList<string> values = Headers.GetValues("Set-Cookie");
		if (values == null || values.Count == 0)
		{
			Headers.SetValues("Set-Cookie", array);
			return;
		}
		Headers.SetValues("Set-Cookie", values.Where((string value) => !predicate(value)).Concat(array).ToArray());
	}

	public void Delete(string key, CookieOptions options)
	{
		if (options == null)
		{
			throw new ArgumentNullException("options");
		}
		bool flag = !string.IsNullOrEmpty(options.Domain);
		bool flag2 = !string.IsNullOrEmpty(options.Path);
		Func<string, bool> rejectPredicate;
		if (flag)
		{
			rejectPredicate = (string value) => value.StartsWith(key + "=", StringComparison.OrdinalIgnoreCase) && value.IndexOf("domain=" + options.Domain, StringComparison.OrdinalIgnoreCase) != -1;
		}
		else if (flag2)
		{
			rejectPredicate = (string value) => value.StartsWith(key + "=", StringComparison.OrdinalIgnoreCase) && value.IndexOf("path=" + options.Path, StringComparison.OrdinalIgnoreCase) != -1;
		}
		else
		{
			rejectPredicate = (string value) => value.StartsWith(key + "=", StringComparison.OrdinalIgnoreCase);
		}
		IList<string> values = Headers.GetValues("Set-Cookie");
		if (values != null)
		{
			Headers.SetValues("Set-Cookie", values.Where((string value) => !rejectPredicate(value)).ToArray());
		}
		Append(key, string.Empty, new CookieOptions
		{
			Path = options.Path,
			Domain = options.Domain,
			Expires = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)
		});
	}
}
