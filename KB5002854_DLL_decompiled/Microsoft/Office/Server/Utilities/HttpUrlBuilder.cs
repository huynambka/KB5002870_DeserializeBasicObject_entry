using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class HttpUrlBuilder : IMonitoredCollectionOwner<string>, HttpUrlPathBuilder.IOwner
{
	private enum UrlScheme
	{
		None,
		Http,
		Https
	}

	private UrlScheme scheme;

	private string userInfo;

	private string host;

	private int port;

	private string prefixIfRelative;

	private string pathAsString;

	private List<string> internalPathSegments;

	private readonly MonitoredCollection<string> pathSegments;

	private readonly HttpUrlPathBuilder pathBuilder;

	private readonly HttpUrlQueryBuilder queryBuilder;

	private string fragment;

	private HttpUrlRelativity? relativity;

	private string fullUrl;

	private HttpUrlEncoding fullUrlEncoding;

	private static readonly Guid FurlSpecialCharFixKillSwitch = new Guid("a9ddfb98-aa8a-4076-a2db-e264bed3d43a");

	private static Regex parserRegex = new Regex("^\r\n(?:\r\n  (?:\r\n    # Ex:  http://user:pass@example.com///abcd/efg\r\n    #      |---------------A-------------||--B---|\r\n    (?<AbsolutePart>\r\n      https?:// [^/?#]+ /?\r\n    )\r\n\t/*\r\n    (?<Path> [^?#]* )\r\n  )\r\n  |\r\n  (?:\r\n    # Ex:  /abcd/efg\r\n    #      A|--B---|\r\n    (?<Prefix> / )\r\n    (?<Path> \r\n\t  # avoid matching //abcd/efg\r\n\t  (?: [^/?#] [^?#]* )?\r\n\t)\r\n  )\r\n  |\r\n  (?:\r\n    # Ex:  ~site///abcd/efg\r\n    #      |-A-|   |--B---|\r\n    (?<Prefix> ~ [^:/?#]* /? )\r\n\t/*\r\n    (?<Path> [^?#]* )?\r\n  )\r\n  |\r\n  (?<Path>\r\n    # Ex:  pages/ab:cd/def\r\n    # avoid matching mailto:user@example.com\r\n    (?:\r\n\t  [^:/?#]+\r\n      (?:\t/ [^?#]* )?\r\n\t)?\r\n  )\r\n)\r\n(?<Query> \\? [^#]* )?\r\n(?<Fragment> \\# .* )?\r\n$", RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);

	private static readonly int parserRegex_AbsolutePart = parserRegex.GroupNumberFromName("AbsolutePart");

	private static readonly int parserRegex_Prefix = parserRegex.GroupNumberFromName("Prefix");

	private static readonly int parserRegex_Path = parserRegex.GroupNumberFromName("Path");

	private static readonly int parserRegex_Query = parserRegex.GroupNumberFromName("Query");

	private static readonly int parserRegex_Fragment = parserRegex.GroupNumberFromName("Fragment");

	public HttpUrlRelativity Relativity
	{
		get
		{
			if (!relativity.HasValue)
			{
				if (IsAbsolute)
				{
					relativity = HttpUrlRelativity.Absolute;
				}
				else if (prefixIfRelative == "/")
				{
					relativity = HttpUrlRelativity.ServerRelative;
				}
				else if (prefixIfRelative.Equals(SPUtility.SiteRelativeUrlPrefix, StringComparison.OrdinalIgnoreCase))
				{
					relativity = HttpUrlRelativity.SiteRelative;
				}
				else if (prefixIfRelative.Equals(SPUtility.WebRelativeUrlPrefix, StringComparison.OrdinalIgnoreCase))
				{
					relativity = HttpUrlRelativity.WebRelative;
				}
				else if (prefixIfRelative.Equals("~/", StringComparison.OrdinalIgnoreCase))
				{
					relativity = HttpUrlRelativity.AppRelative;
				}
				else if (prefixIfRelative.StartsWith("~", StringComparison.Ordinal))
				{
					relativity = HttpUrlRelativity.UnknownTildeRelative;
				}
				else
				{
					relativity = HttpUrlRelativity.PageRelative;
				}
			}
			return relativity.Value;
		}
	}

	public string Host => host;

	public int Port => port;

	public string Scheme => scheme switch
	{
		UrlScheme.Http => "http", 
		UrlScheme.Https => "https", 
		UrlScheme.None => string.Empty, 
		_ => throw new InvalidOperationException(StringResourceManager.GetString("GeneralInvalidObjectState")), 
	};

	public string UserInfo => userInfo;

	public bool IsAbsolute => prefixIfRelative == null;

	public HttpUrlPathBuilder Path => pathBuilder;

	public HttpUrlQueryBuilder Query => queryBuilder;

	public string Fragment
	{
		get
		{
			return fragment;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (value.Length > 1 && value[0] != '#')
			{
				throw new ArgumentException(StringResourceManager.GetString("HttpUrlFragmentMissingHash"));
			}
			fragment = HttpUrlEncoder.ConvertUrlPart(value, HttpUrlEncoder.UrlPart.Fragment, HttpUrlEncoder.UrlConversion.IriToLax);
			fullUrl = null;
		}
	}

	string HttpUrlPathBuilder.IOwner.AsString
	{
		get
		{
			if (pathAsString == null)
			{
				if (internalPathSegments == null)
				{
					throw new InvalidOperationException(StringResourceManager.GetString("GeneralInvalidObjectState"));
				}
				string[] array = new string[internalPathSegments.Count];
				for (int i = 0; i < array.Length; i = checked(i + 1))
				{
					array[i] = HttpUrlEncoder.ConvertUrlPart(internalPathSegments[i], HttpUrlEncoder.UrlPart.Path, HttpUrlEncoder.UrlConversion.NoneToLax);
				}
				pathAsString = string.Join("/", array);
			}
			return pathAsString;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			value = value.TrimStart('/');
			pathAsString = HttpUrlEncoder.ConvertUrlPart(value, HttpUrlEncoder.UrlPart.Path, HttpUrlEncoder.UrlConversion.IriToLax);
			internalPathSegments = null;
			fullUrl = null;
		}
	}

	MonitoredCollection<string> HttpUrlPathBuilder.IOwner.Segments => pathSegments;

	IList<string> IMonitoredCollectionOwner<string>.InternalList
	{
		get
		{
			if (internalPathSegments == null)
			{
				if (pathAsString == null)
				{
					throw new InvalidOperationException(StringResourceManager.GetString("GeneralInvalidObjectState"));
				}
				if (pathAsString.Length > 0)
				{
					string[] array = pathAsString.Split('/');
					for (int i = 0; i < array.Length; i = checked(i + 1))
					{
						array[i] = HttpUrlEncoder.ConvertUrlPart(array[i], HttpUrlEncoder.UrlPart.Path, HttpUrlEncoder.UrlConversion.LaxToNone);
					}
					internalPathSegments = new List<string>(array);
				}
				else
				{
					internalPathSegments = new List<string>(0);
				}
			}
			return internalPathSegments;
		}
	}

	private HttpUrlBuilder(UrlScheme scheme, string userInfo, string host, int port, string prefixIfRelative, string pathAsString, string query, string fragment, HttpUrlRelativity? relativity)
	{
		this.scheme = scheme;
		this.userInfo = userInfo;
		this.host = host;
		this.port = port;
		this.prefixIfRelative = prefixIfRelative;
		this.pathAsString = pathAsString;
		internalPathSegments = null;
		pathSegments = new MonitoredCollection<string>(this);
		pathBuilder = new HttpUrlPathBuilder(this);
		queryBuilder = new HttpUrlQueryBuilder(this, query);
		this.fragment = fragment;
		this.relativity = relativity;
		fullUrl = null;
		fullUrlEncoding = HttpUrlEncoding.None;
	}

	public HttpUrlBuilder()
		: this(UrlScheme.None, string.Empty, string.Empty, 0, string.Empty, string.Empty, string.Empty, string.Empty, HttpUrlRelativity.PageRelative)
	{
	}

	public HttpUrlBuilder(string url)
		: this()
	{
		AssignFrom(url);
	}

	public HttpUrlBuilder(Uri uri)
		: this()
	{
		AssignFrom(uri);
	}

	public HttpUrlBuilder(HttpUrlBuilder source)
		: this()
	{
		AssignFrom(source);
	}

	public static bool TryCreate(string url, out HttpUrlBuilder builder, out Exception parseException)
	{
		builder = null;
		parseException = null;
		CommonUtility.ConfirmNotNull(url, "url");
		Match match = parserRegex.Match(url);
		if (!match.Success)
		{
			parseException = new UriFormatException(StringResourceManager.GetString("HttpUrlUnsupportedSyntax"));
			return false;
		}
		string value = match.Groups[parserRegex_Path].Value;
		if (!HttpUrlEncoder.TryConvertUrlPart(value, HttpUrlEncoder.UrlPart.Path, HttpUrlEncoder.UrlConversion.IriToLax, out var result, out parseException))
		{
			return false;
		}
		string value2 = match.Groups[parserRegex_AbsolutePart].Value;
		HttpUrlRelativity? httpUrlRelativity;
		UrlScheme urlScheme;
		string result3;
		string empty;
		int num;
		string text;
		if (value2.Length > 0)
		{
			httpUrlRelativity = HttpUrlRelativity.Absolute;
			if (!Uri.TryCreate(value2, UriKind.Absolute, out var result2))
			{
				parseException = new UriFormatException(StringResourceManager.GetString("HttpUrlGeneralSyntaxError"));
				return false;
			}
			if (StringComparer.OrdinalIgnoreCase.Equals(result2.Scheme, "http"))
			{
				urlScheme = UrlScheme.Http;
			}
			else
			{
				if (!StringComparer.OrdinalIgnoreCase.Equals(result2.Scheme, "https"))
				{
					parseException = new UriFormatException(StringResourceManager.GetString("HttpUrlWrongScheme"));
					return false;
				}
				urlScheme = UrlScheme.Https;
			}
			if (!HttpUrlEncoder.TryConvertUrlPart(result2.UserInfo, HttpUrlEncoder.UrlPart.UserInfo, HttpUrlEncoder.UrlConversion.IriToLax, out result3, out parseException))
			{
				return false;
			}
			empty = result2.Host;
			num = result2.Port;
			text = null;
		}
		else
		{
			text = match.Groups[parserRegex_Prefix].Value;
			urlScheme = UrlScheme.None;
			result3 = string.Empty;
			empty = string.Empty;
			num = 0;
			httpUrlRelativity = null;
		}
		string value3 = match.Groups[parserRegex_Query].Value;
		if (!HttpUrlEncoder.TryConvertUrlPart(value3, HttpUrlEncoder.UrlPart.Query, HttpUrlEncoder.UrlConversion.IriToLax, out var result4, out parseException))
		{
			return false;
		}
		string value4 = match.Groups[parserRegex_Fragment].Value;
		if (!HttpUrlEncoder.TryConvertUrlPart(value4, HttpUrlEncoder.UrlPart.Fragment, HttpUrlEncoder.UrlConversion.IriToLax, out var result5, out parseException))
		{
			return false;
		}
		builder = new HttpUrlBuilder(urlScheme, result3, empty, num, text, result, result4, result5, httpUrlRelativity);
		return true;
	}

	public static bool TryCreate(string url, out HttpUrlBuilder builder)
	{
		Exception parseException;
		return TryCreate(url, out builder, out parseException);
	}

	public static bool TryCreate(Uri uri, out HttpUrlBuilder builder, out Exception parseException)
	{
		if (!SPKillSwitch.IsActivated(FurlSpecialCharFixKillSwitch, "8/17/2017", "DisableAbsoluteUriFURL"))
		{
			return TryCreate(uri.AbsoluteUri, out builder, out parseException);
		}
		return TryCreate(uri.ToString(), out builder, out parseException);
	}

	public static bool TryCreate(Uri uri, out HttpUrlBuilder builder)
	{
		Exception parseException;
		return TryCreate(uri, out builder, out parseException);
	}

	public static HttpUrlBuilder CreateRelativeUrlFromPath(HttpUrlRelativity relativity, string urlPath)
	{
		HttpUrlRelativity httpUrlRelativity = HttpUrlRelativity.PageRelative;
		string text;
		switch (relativity)
		{
		case HttpUrlRelativity.SiteRelative:
			text = SPUtility.SiteRelativeUrlPrefix;
			break;
		case HttpUrlRelativity.WebRelative:
			text = SPUtility.WebRelativeUrlPrefix;
			break;
		case HttpUrlRelativity.ServerRelative:
			httpUrlRelativity |= HttpUrlRelativity.ServerRelative;
			text = "/";
			break;
		case HttpUrlRelativity.AppRelative:
			text = "~/";
			break;
		case HttpUrlRelativity.PageRelative:
			text = string.Empty;
			break;
		default:
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("HttpUrlUnsupportedOperationForType"), new object[1] { relativity.ToString() }));
		}
		HttpUrlBuilder httpUrlBuilder = new HttpUrlBuilder(urlPath);
		httpUrlBuilder.RequireRelativity(httpUrlRelativity);
		return new HttpUrlBuilder(text + httpUrlBuilder.Path.AsString);
	}

	public void AssignFrom(string url)
	{
		if (!TryCreate(url, out var builder, out var parseException))
		{
			throw parseException;
		}
		AssignFrom(builder);
	}

	public void AssignFrom(Uri uri)
	{
		if (!TryCreate(uri, out var builder, out var parseException))
		{
			throw parseException;
		}
		AssignFrom(builder);
	}

	public void AssignFrom(HttpUrlBuilder source)
	{
		scheme = source.scheme;
		userInfo = source.userInfo;
		host = source.host;
		port = source.port;
		prefixIfRelative = source.prefixIfRelative;
		pathAsString = source.pathAsString;
		if (source.internalPathSegments != null)
		{
			internalPathSegments = source.internalPathSegments.ToList();
		}
		else
		{
			internalPathSegments = null;
		}
		queryBuilder.AssignFrom(source.queryBuilder);
		fragment = source.fragment;
		relativity = source.relativity;
		fullUrl = source.fullUrl;
		fullUrlEncoding = source.fullUrlEncoding;
	}

	public Uri GetAsUri()
	{
		if (!IsAbsolute)
		{
			return new Uri(ToString(), UriKind.Relative);
		}
		return new Uri(ToString(), UriKind.Absolute);
	}

	void IMonitoredCollectionOwner<string>.OnMonitoredCollectionChanged(IList<string> list)
	{
		if (internalPathSegments == null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString("GeneralInvalidObjectState"));
		}
		pathAsString = null;
		fullUrl = null;
		while (list.Count > 0 && list[0].Length == 0)
		{
			list.RemoveAt(0);
		}
	}

	void IMonitoredCollectionOwner<string>.OnMonitoredCollectionValidateItem(IList<string> list, string item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
	}

	internal void OnQueryStringBuilderChanged()
	{
		fullUrl = null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return ToString(HttpUrlEncoding.Iri);
	}

	public string ToString(HttpUrlEncoding encoding)
	{
		if (fullUrl == null || fullUrlEncoding != encoding)
		{
			HttpUrlEncoder.UrlConversion conversion = encoding switch
			{
				HttpUrlEncoding.Iri => HttpUrlEncoder.UrlConversion.LaxToIri, 
				HttpUrlEncoding.Uri => HttpUrlEncoder.UrlConversion.LaxToUri, 
				HttpUrlEncoding.Lax => HttpUrlEncoder.UrlConversion.None, 
				_ => throw new NotSupportedException(StringResourceManager.GetString("HttpUrlEncodingNotSupported")), 
			};
			string text = HttpUrlEncoder.ConvertUrlPart(Query.AsString, HttpUrlEncoder.UrlPart.Query, conversion);
			string text2 = string.Empty;
			if (fragment.Length > 0)
			{
				text2 = HttpUrlEncoder.ConvertUrlPart(Fragment, HttpUrlEncoder.UrlPart.Fragment, conversion);
			}
			if (IsAbsolute)
			{
				string ascii = host;
				if (encoding == HttpUrlEncoding.Uri && HttpUrlEncoder.IsNonAsciiString(ascii))
				{
					IdnMapping idnMapping = new IdnMapping();
					ascii = idnMapping.GetAscii(ascii);
				}
				int portNumber = ((port == GetDefaultPortForScheme(scheme)) ? (-1) : port);
				UriBuilder uriBuilder = new UriBuilder(Scheme, ascii, portNumber);
				if (userInfo.Length > 0)
				{
					int num = userInfo.IndexOf(':');
					string stringToEscape;
					string stringToEscape2;
					if (num != -1)
					{
						stringToEscape = userInfo.Substring(0, num);
						stringToEscape2 = userInfo.Substring(checked(num + 1));
					}
					else
					{
						stringToEscape = userInfo;
						stringToEscape2 = string.Empty;
					}
					uriBuilder.UserName = Uri.EscapeDataString(stringToEscape);
					uriBuilder.Password = Uri.EscapeDataString(stringToEscape2);
				}
				fullUrl = uriBuilder.ToString() + HttpUrlEncoder.ConvertUrlPart(Path.AsString, HttpUrlEncoder.UrlPart.Path, conversion) + text + text2;
			}
			else
			{
				fullUrl = prefixIfRelative + HttpUrlEncoder.ConvertUrlPart(Path.AsString, HttpUrlEncoder.UrlPart.Path, conversion) + text + text2;
			}
			fullUrlEncoding = encoding;
		}
		return fullUrl;
	}

	private static int? GetDefaultPortForScheme(UrlScheme scheme)
	{
		return scheme switch
		{
			UrlScheme.Http => 80, 
			UrlScheme.Https => 443, 
			_ => null, 
		};
	}

	public void RequireRelativity(HttpUrlRelativity allowedRelativityFlags)
	{
		if ((allowedRelativityFlags & Relativity) == 0)
		{
			throw new NotSupportedException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("HttpUrlUnsupportedOperationForType"), new object[1] { Relativity.ToString() }));
		}
	}

	public void RemoveTrailingSlashes()
	{
		IList<string> segments = Path.Segments;
		checked
		{
			int num = segments.Count - 1;
			while (num >= 0 && segments[num].Length <= 0)
			{
				segments.RemoveAt(num);
				num--;
			}
		}
	}

	public void RemoveExtraSlashes()
	{
		IList<string> segments = Path.Segments;
		checked
		{
			for (int num = segments.Count - 1; num >= 0; num--)
			{
				if (segments[num].Length == 0)
				{
					segments.RemoveAt(num);
				}
			}
		}
	}
}
