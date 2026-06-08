using System;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class TaxonomyNavUrlFixup
{
	private static readonly Regex fixupUrlRegex = new Regex("/_layouts(/[0-9]+)?/FIXUPREDIRECT.ASPX\\?(.*&)?WebId=([0-9a-f\\-]+)&TermSetId=([0-9a-f\\-]+)&TermId=([0-9a-f\\-]+)(&.*)?$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static Regex fixupUrlPretestRegex = new Regex("FIXUPREDIRECT\\.ASPX", RegexOptions.Compiled);

	private static readonly Regex linkReplacerRegex = new Regex("(<a\\s+[^<>]*href=\")([^\"]+)(\"[^<>]*>)", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly char[] SegmentDelimiter = new char[1] { '/' };

	public static string CreateFixupUrl(SPSite contextSite, Guid webId, Guid termSetId, Guid termId, string queryString, string[] remainingUrlSegments)
	{
		HttpUrlBuilder httpUrlBuilder = new HttpUrlBuilder(SPUtility.ConcatUrls(contextSite.ServerRelativeUrl, SPUtility.GetLayoutsFolder(contextSite) + "/FIXUPREDIRECT.ASPX"));
		httpUrlBuilder.Query.AsString = queryString;
		HttpUrlQueryBuilder httpUrlQueryBuilder = new HttpUrlQueryBuilder();
		httpUrlQueryBuilder.AddPair("WebId", webId.ToString());
		httpUrlQueryBuilder.AddPair("TermSetId", termSetId.ToString());
		httpUrlQueryBuilder.AddPair("TermId", termId.ToString());
		if (remainingUrlSegments != null && remainingUrlSegments.Length > 0)
		{
			httpUrlQueryBuilder.AddPair("UrlSuffix", string.Join("/", remainingUrlSegments));
		}
		httpUrlBuilder.Query.MergeFrom(httpUrlQueryBuilder);
		return httpUrlBuilder.ToString();
	}

	public static bool TryParseFixupUrl(string url, out Guid webId, out Guid termSetId, out Guid termId, out string[] remainingUrlSegments, out string queryString)
	{
		webId = Guid.Empty;
		termSetId = Guid.Empty;
		termId = Guid.Empty;
		queryString = string.Empty;
		remainingUrlSegments = null;
		lock (fixupUrlRegex)
		{
			Match match = fixupUrlRegex.Match(url);
			if (match == null || !match.Success)
			{
				return false;
			}
			if (!Guid.TryParse(match.Groups[3].Value, out webId))
			{
				return false;
			}
			if (!Guid.TryParse(match.Groups[4].Value, out termSetId))
			{
				return false;
			}
			if (!Guid.TryParse(match.Groups[5].Value, out termId))
			{
				return false;
			}
			HttpUrlQueryBuilder httpUrlQueryBuilder = new HttpUrlQueryBuilder("?" + match.Groups[2].Value);
			httpUrlQueryBuilder.AppendFrom("?" + match.Groups[6].Value);
			for (int i = 0; i < httpUrlQueryBuilder.Pairs.Count; i = checked(i + 1))
			{
				if (httpUrlQueryBuilder.Pairs[i].Key == "UrlSuffix")
				{
					remainingUrlSegments = httpUrlQueryBuilder.Pairs[i].Value.Split('/');
					httpUrlQueryBuilder.Pairs.RemoveAt(i);
					break;
				}
			}
			queryString = httpUrlQueryBuilder.ToString();
		}
		return true;
	}

	internal static HttpUrlBuilder DecodeRedirectPageUrl(SPSite contextSite, HttpUrlBuilder pageUrl)
	{
		HttpUrlQueryBuilder httpUrlQueryBuilder = new HttpUrlQueryBuilder(pageUrl.Query);
		string pairAndRemove = httpUrlQueryBuilder.GetPairAndRemove("WebId");
		string pairAndRemove2 = httpUrlQueryBuilder.GetPairAndRemove("TermSetId");
		string pairAndRemove3 = httpUrlQueryBuilder.GetPairAndRemove("TermId");
		string pairAndRemove4 = httpUrlQueryBuilder.GetPairAndRemove("UrlSuffix");
		if (string.IsNullOrEmpty(pairAndRemove) || string.IsNullOrEmpty(pairAndRemove2) || string.IsNullOrEmpty(pairAndRemove3))
		{
			return null;
		}
		Guid webId = Guid.Parse(pairAndRemove);
		Guid termSetId = Guid.Parse(pairAndRemove2);
		Guid termId = Guid.Parse(pairAndRemove3);
		string[] remainingUrlSegments = (pairAndRemove4 ?? string.Empty).Split(SegmentDelimiter, StringSplitOptions.RemoveEmptyEntries);
		return DecodeFixupUrl(contextSite, webId, termId, termSetId, httpUrlQueryBuilder.ToString(), remainingUrlSegments);
	}

	internal static bool HtmlContainsFurls(string htmlText)
	{
		return fixupUrlPretestRegex.IsMatch(htmlText);
	}

	public static string RewriteUrlsInHtml(string html, Func<string, string> rewriteUrl)
	{
		return linkReplacerRegex.Replace(html, delegate(Match match)
		{
			try
			{
				string text = SPHttpUtility.HtmlDecode(match.Groups[2].Value);
				string text2 = rewriteUrl(text);
				if (text2 == text)
				{
					return match.Value;
				}
				return match.Groups[1].Value + SPHttpUtility.HtmlEncode(text2) + match.Groups[3].Value;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(641224u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Monitorable, "RewriteUrlsInHtml(): Uncaught exception while parsing URL '{1}': {2}", match.Value, ex.ToString());
				return match.Value;
			}
		});
	}

	public static string EncodeFixupUrlsInHtml(SPSite contextSite, string html)
	{
		html = RewriteUrlsInHtml(html, (string url) => EncodeFixupUrl(contextSite, url));
		return html;
	}

	public static string EncodeFixupUrl(SPSite contextSite, string url)
	{
		try
		{
			if (!HttpUrlBuilder.TryCreate(url, out var builder))
			{
				return url;
			}
			if (builder.Relativity != HttpUrlRelativity.Absolute && builder.Relativity != HttpUrlRelativity.ServerRelative)
			{
				return url;
			}
			if (!TaxonomyNavigation.TryParseFriendlyUrl(contextSite, builder, out var friendlyUrlTerm, out var catalogUrlSegments))
			{
				return url;
			}
			if (friendlyUrlTerm == null)
			{
				return url;
			}
			return CreateFixupUrl(contextSite, friendlyUrlTerm.View.WebId, friendlyUrlTerm.TermSet.Id, friendlyUrlTerm.Id, builder.Query.AsString, catalogUrlSegments);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2154826u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "EncodeFixupUrl(): Uncaught exception while parsing URL '{0}': {1}", url, ex.ToString());
			return url;
		}
	}

	public static string EncodeFixupUrlForContextSite(string url)
	{
		SPSite val = CommonUtility.TryGetCurrentContextSite();
		if (val != null)
		{
			return EncodeFixupUrl(val, url);
		}
		return url;
	}

	public static string DecodeFixupUrlsInHtml(SPSite contextSite, string html)
	{
		if (fixupUrlPretestRegex.IsMatch(html))
		{
			html = RewriteUrlsInHtml(html, (string url) => DecodeFixupUrl(contextSite, url));
		}
		return html;
	}

	public static string DecodeFixupUrl(SPSite contextSite, string url)
	{
		try
		{
			if (!TryParseFixupUrl(url, out var webId, out var termSetId, out var termId, out var remainingUrlSegments, out var queryString))
			{
				return url;
			}
			HttpUrlBuilder httpUrlBuilder = DecodeFixupUrl(contextSite, webId, termId, termSetId, queryString, remainingUrlSegments);
			if (httpUrlBuilder != null)
			{
				return httpUrlBuilder.ToString();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2154827u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "DecodeFixupUrl(): Uncaught exception while parsing URL '{0}': {1}", url, ex.ToString());
		}
		return url;
	}

	private static HttpUrlBuilder DecodeFixupUrl(SPSite contextSite, Guid webId, Guid termId, Guid termSetId, string queryString, string[] remainingUrlSegments)
	{
		CommonUtilities.ConfirmNotNull(contextSite, "contextSite");
		NavigationTerm navigationTermById = TaxonomyNavigation.GetNavigationTermById(contextSite, webId, termSetId, termId, includeInheritedSettings: false, enableExclusions: false);
		if (navigationTermById == null)
		{
			return null;
		}
		HttpUrlBuilder resolvedDisplayUrlBuilder = navigationTermById.GetResolvedDisplayUrlBuilder(HttpUrlQueryBuilder.FromStringWithNull(queryString));
		if (remainingUrlSegments != null && remainingUrlSegments.Length > 0)
		{
			if (string.IsNullOrEmpty(navigationTermById.CatalogTargetUrl.Value))
			{
				return null;
			}
			resolvedDisplayUrlBuilder.Path.Segments.AddRange(remainingUrlSegments);
		}
		return resolvedDisplayUrlBuilder;
	}
}
