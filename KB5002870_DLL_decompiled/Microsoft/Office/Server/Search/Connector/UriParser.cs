using System;
using System.Collections.Specialized;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Connector;

public class UriParser
{
	internal const string CASEENCODINGPARAMETERTOKEN = "&s_ce=";

	private bool lastSegmentContainsSlash;

	private string scheme;

	private string authority;

	private NameValueCollection queryStringParameters;

	private StringCollection segments;

	public string Scheme
	{
		get
		{
			return scheme;
		}
		set
		{
			scheme = value;
		}
	}

	public string Authority
	{
		get
		{
			return authority;
		}
		set
		{
			authority = value;
		}
	}

	public NameValueCollection QueryStringParameters => queryStringParameters;

	public StringCollection Segments => segments;

	public Uri ToUri(bool encodeCase)
	{
		return ToUri(encodeCase, encodeQueryStringParameters: false);
	}

	internal Uri ToUri(bool encodeCase, bool encodeQueryStringParameters)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Scheme);
		stringBuilder.Append("://");
		stringBuilder.Append(Authority);
		StringEnumerator enumerator = Segments.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				stringBuilder.Append("/");
				stringBuilder.Append(SPHttpUtility.UrlPathEncode(SPHttpUtility.UrlKeyValueEncode(current), false, true));
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		if (lastSegmentContainsSlash)
		{
			stringBuilder.Append("/");
		}
		for (int i = 0; i < QueryStringParameters.AllKeys.Length; i++)
		{
			if (i == 0)
			{
				stringBuilder.Append("?");
			}
			else
			{
				stringBuilder.Append("&");
			}
			stringBuilder.Append(QueryStringParameters.AllKeys[i]);
			if (!string.IsNullOrEmpty(QueryStringParameters[i]))
			{
				stringBuilder.Append("=");
				if (encodeQueryStringParameters)
				{
					stringBuilder.Append(SPHttpUtility.UrlPathEncode(QueryStringParameters[i], true));
				}
				else
				{
					stringBuilder.Append(QueryStringParameters[i]);
				}
			}
		}
		string text = stringBuilder.ToString();
		if (encodeCase)
		{
			string text2 = CaseEncoder.CaseEncode(text);
			text = text + "&s_ce=" + text2;
		}
		return new Uri(text);
	}

	internal bool SegmentsContainString(string s, StringComparison comparisonMode)
	{
		StringEnumerator enumerator = Segments.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (current.Equals(s, comparisonMode))
				{
					return true;
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		return false;
	}

	public UriParser()
	{
		queryStringParameters = new NameValueCollection();
		segments = new StringCollection();
	}

	public UriParser(Uri uri)
	{
		parseUri(uri, decodeQueryStringParameters: false);
	}

	internal UriParser(Uri uri, bool decodeQueryStringParameters)
	{
		parseUri(uri, decodeQueryStringParameters);
	}

	internal void parseUri(Uri uri, bool decodeQueryStringParameters)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		string originalString = uri.OriginalString;
		int num = originalString.IndexOf("&s_ce=", StringComparison.OrdinalIgnoreCase);
		if (num > 0 && originalString.Length > num + "&s_ce=".Length)
		{
			string caseEncoding = originalString.Substring(num + "&s_ce=".Length);
			originalString = originalString.Substring(0, num);
			originalString = CaseEncoder.RestoreCase(caseEncoding, originalString);
			uri = new Uri(originalString);
		}
		Scheme = uri.Scheme;
		Authority = uri.Authority;
		segments = new StringCollection();
		if (uri.Segments != null && uri.Segments.Length > 1)
		{
			for (int i = 1; i < uri.Segments.Length; i++)
			{
				string text = SPHttpUtility.UrlPathDecode(uri.Segments[i], false);
				if (text.EndsWith("/", StringComparison.Ordinal))
				{
					text = text.Substring(0, text.Length - 1);
					if (i == uri.Segments.Length - 1)
					{
						lastSegmentContainsSlash = true;
					}
				}
				segments.Add(SPHttpUtility.UrlKeyValueDecode(text));
			}
		}
		queryStringParameters = new NameValueCollection();
		if (string.IsNullOrEmpty(uri.Query))
		{
			return;
		}
		string text2 = uri.Query.Substring(1);
		string[] array = text2.Split(new char[1] { '&' }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text3 in array2)
		{
			string[] array3 = text3.Split(new char[1] { '=' }, StringSplitOptions.RemoveEmptyEntries);
			string name = array3[0];
			string text4 = ((array3.Length > 1) ? text3.Substring(array3[0].Length + 1) : string.Empty);
			if (decodeQueryStringParameters)
			{
				text4 = SPHttpUtility.UrlPathDecode(text4, true);
			}
			queryStringParameters.Add(name, text4);
		}
	}
}
