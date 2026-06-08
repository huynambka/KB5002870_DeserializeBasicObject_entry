using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities;

internal static class UrlConverter
{
	private static IdnMapping mapping;

	private static IdnMapping Mapping
	{
		get
		{
			if (mapping == null)
			{
				mapping = new IdnMapping();
			}
			return mapping;
		}
	}

	public static string ConvertHostToAscii(string host)
	{
		return ConvertHostToAscii(host, returnHostOnFailure: false);
	}

	public static string ConvertHostToAscii(string host, bool returnHostOnFailure)
	{
		string result = (returnHostOnFailure ? host : null);
		if (!string.IsNullOrEmpty(host))
		{
			try
			{
				result = Mapping.GetAscii(host);
			}
			catch (ArgumentException)
			{
				result = (returnHostOnFailure ? host : null);
			}
		}
		return result;
	}

	public static string ConvertHostToUnicode(string host)
	{
		return ConvertHostToUnicode(host, returnHostOnFailure: false);
	}

	public static string ConvertHostToUnicode(string host, bool returnHostOnFailure)
	{
		string result = (returnHostOnFailure ? host : null);
		if (!string.IsNullOrEmpty(host))
		{
			try
			{
				result = Mapping.GetUnicode(host);
			}
			catch (ArgumentException)
			{
				result = (returnHostOnFailure ? host : null);
			}
		}
		return result;
	}

	public static string ConvertUrlHostPartToAscii(string url)
	{
		return ConvertUrlHostPartToAscii(url, returnUrlOnFailure: false);
	}

	public static string ConvertUrlHostPartToAscii(string url, bool returnUrlOnFailure)
	{
		string result = (returnUrlOnFailure ? url : null);
		Uri uri = ConvertUrlHostPartToAsciiAsUri(url);
		if (uri != null)
		{
			result = uri.AbsoluteUri;
		}
		return result;
	}

	public static Uri ConvertUrlHostPartToAsciiAsUri(string url)
	{
		Uri result = null;
		if (!string.IsNullOrEmpty(url))
		{
			try
			{
				UriBuilder uriBuilder = new UriBuilder(url);
				string host = ConvertHostToAscii(uriBuilder.Host);
				uriBuilder.Host = host;
				result = uriBuilder.Uri;
			}
			catch (UriFormatException)
			{
				result = null;
			}
		}
		return result;
	}

	public static string ConvertUrlHostPartToUnicode(string url)
	{
		return ConvertUrlHostPartToUnicode(url, returnUrlOnFailure: false);
	}

	public static string ConvertUrlHostPartToUnicode(string url, bool returnUrlOnFailure)
	{
		string result = (returnUrlOnFailure ? url : null);
		Uri uri = ConvertUrlHostPartToUnicodeAsUri(url);
		if (uri != null)
		{
			result = uri.AbsoluteUri;
		}
		return result;
	}

	public static Uri ConvertUrlHostPartToUnicodeAsUri(string url)
	{
		Uri result = null;
		if (!string.IsNullOrEmpty(url))
		{
			try
			{
				UriBuilder uriBuilder = new UriBuilder(url);
				string host = ConvertHostToUnicode(uriBuilder.Host);
				uriBuilder.Host = host;
				result = uriBuilder.Uri;
			}
			catch (UriFormatException)
			{
				result = null;
			}
		}
		return result;
	}
}
