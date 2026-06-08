using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Owin.Infrastructure;

public static class WebUtilities
{
	public static string AddQueryString(string uri, string queryString)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		if (string.IsNullOrEmpty(queryString))
		{
			return uri;
		}
		bool flag = uri.IndexOf('?') != -1;
		return uri + (flag ? "&" : "?") + queryString;
	}

	public static string AddQueryString(string uri, string name, string value)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		bool flag = uri.IndexOf('?') != -1;
		return uri + (flag ? "&" : "?") + Uri.EscapeDataString(name) + "=" + Uri.EscapeDataString(value);
	}

	public static string AddQueryString(string uri, IDictionary<string, string> queryString)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		if (queryString == null)
		{
			throw new ArgumentNullException("queryString");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(uri);
		bool flag = uri.IndexOf('?') != -1;
		foreach (KeyValuePair<string, string> item in queryString)
		{
			stringBuilder.Append(flag ? '&' : '?');
			stringBuilder.Append(Uri.EscapeDataString(item.Key));
			stringBuilder.Append('=');
			stringBuilder.Append(Uri.EscapeDataString(item.Value));
			flag = true;
		}
		return stringBuilder.ToString();
	}
}
