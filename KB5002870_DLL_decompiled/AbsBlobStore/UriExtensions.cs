using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Web;

namespace AbsBlobStore;

public static class UriExtensions
{
	internal const char UriLogSeparator = '|';

	public static string GetAccountName(this Uri uri)
	{
		return uri.Host.Split('.')[0];
	}

	public static string GetResourceName(this Uri uri)
	{
		string text = uri.AbsolutePath.TrimStart('/');
		int num = text.IndexOf('/');
		if (num < 0)
		{
			return text;
		}
		return text.Substring(0, num);
	}

	public static string ForLog(this Uri uri)
	{
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		if (!string.IsNullOrWhiteSpace(uri.Query))
		{
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
			string value = nameValueCollection.Get("se");
			if (!string.IsNullOrWhiteSpace(value))
			{
				text = string.Format(CultureInfo.InvariantCulture, "|{0:yyyy-MM-dd}", new object[1] { Utils.GetSasExpiration(uri.Query) });
			}
			string text4 = nameValueCollection.Get("si");
			if (!string.IsNullOrWhiteSpace(text4))
			{
				text2 = '|' + text4;
			}
			string text5 = nameValueCollection.Get("sp");
			if (!string.IsNullOrWhiteSpace(text5))
			{
				text3 = '|' + text5;
			}
		}
		return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}{4}{5}", uri.GetAccountName(), '|', uri.GetResourceName(), text, text2, text3);
	}
}
