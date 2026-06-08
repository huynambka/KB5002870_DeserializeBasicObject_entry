using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class HttpUrlHelpers
{
	public static bool TryChangeRelativityTo(this HttpUrlBuilder builder, HttpUrlRelativity newRelativity)
	{
		return builder.TryChangeRelativityToInternal(newRelativity, null, null);
	}

	public static bool TryChangeRelativityTo(this HttpUrlBuilder builder, HttpUrlRelativity newRelativity, SPWeb referenceWeb)
	{
		return builder.TryChangeRelativityToInternal(newRelativity, null, referenceWeb);
	}

	public static bool TryChangeRelativityTo(this HttpUrlBuilder builder, HttpUrlRelativity newRelativity, SPSite referenceSite)
	{
		return builder.TryChangeRelativityToInternal(newRelativity, referenceSite, null);
	}

	private static bool TryChangeRelativityToInternal(this HttpUrlBuilder builder, HttpUrlRelativity newRelativity, SPSite site, SPWeb web)
	{
		if (builder.Relativity == newRelativity)
		{
			return true;
		}
		if (!builder.TryGetServerRelativeUrlBuilder(site, web, out var serverRelativeUrlBuilder))
		{
			return false;
		}
		if (serverRelativeUrlBuilder.Relativity != HttpUrlRelativity.ServerRelative)
		{
			return false;
		}
		switch (newRelativity)
		{
		case HttpUrlRelativity.Absolute:
		{
			if (site == null)
			{
				if (web == null)
				{
					return false;
				}
				site = web.Site;
			}
			string url4 = site.MakeFullUrl(serverRelativeUrlBuilder.ToString());
			builder.AssignFrom(url4);
			return true;
		}
		case HttpUrlRelativity.AppRelative:
		{
			string asString = serverRelativeUrlBuilder.Query.AsString;
			serverRelativeUrlBuilder.Query.AsString = string.Empty;
			string fragment = serverRelativeUrlBuilder.Fragment;
			serverRelativeUrlBuilder.Fragment = string.Empty;
			string url3 = VirtualPathUtility.ToAppRelative(serverRelativeUrlBuilder.ToString());
			serverRelativeUrlBuilder.AssignFrom(url3);
			if (serverRelativeUrlBuilder.Relativity != HttpUrlRelativity.AppRelative)
			{
				return false;
			}
			builder.AssignFrom(serverRelativeUrlBuilder);
			builder.Query.AsString = asString;
			builder.Fragment = fragment;
			return true;
		}
		case HttpUrlRelativity.ServerRelative:
			builder.AssignFrom(serverRelativeUrlBuilder);
			return true;
		case HttpUrlRelativity.SiteRelative:
		{
			if (site == null)
			{
				if (web == null)
				{
					return false;
				}
				site = web.Site;
			}
			string text3 = UrlUtility.EnsureTrailingSlash(site.ServerRelativeUrl);
			string text4 = serverRelativeUrlBuilder.ToString();
			if (text4.IndexOf(text3, StringComparison.OrdinalIgnoreCase) != 0)
			{
				return false;
			}
			string url2 = SPUtility.SiteRelativeUrlPrefix + text4.Substring(text3.Length);
			builder.AssignFrom(url2);
			return true;
		}
		case HttpUrlRelativity.WebRelative:
		{
			if (web == null)
			{
				return false;
			}
			string text = UrlUtility.EnsureTrailingSlash(web.ServerRelativeUrl);
			string text2 = serverRelativeUrlBuilder.ToString();
			if (text2.IndexOf(text, StringComparison.OrdinalIgnoreCase) != 0)
			{
				return false;
			}
			string url = SPUtility.WebRelativeUrlPrefix + text2.Substring(text.Length);
			builder.AssignFrom(url);
			return true;
		}
		default:
			return false;
		}
	}

	private static bool TryGetServerRelativeUrlBuilder(this HttpUrlBuilder builder, SPSite site, SPWeb web, out HttpUrlBuilder serverRelativeUrlBuilder)
	{
		serverRelativeUrlBuilder = null;
		if ((builder.Relativity & (HttpUrlRelativity.Absolute | HttpUrlRelativity.ServerRelative | HttpUrlRelativity.SiteRelative | HttpUrlRelativity.WebRelative)) == 0)
		{
			return false;
		}
		if (site != null && web != null)
		{
			return false;
		}
		switch (builder.Relativity)
		{
		case HttpUrlRelativity.Absolute:
		{
			if (site != null || web != null)
			{
				string text3 = builder.ToString();
				if (site != null && text3.IndexOf(site.Url, StringComparison.OrdinalIgnoreCase) != 0)
				{
					return false;
				}
				if (web != null && text3.IndexOf(web.Url, StringComparison.OrdinalIgnoreCase) != 0)
				{
					return false;
				}
			}
			string text4 = builder.Path.AsString.TrimStart('/');
			string url2 = "/" + text4 + builder.Query.AsString + builder.Fragment;
			serverRelativeUrlBuilder = new HttpUrlBuilder(url2);
			break;
		}
		case HttpUrlRelativity.ServerRelative:
			serverRelativeUrlBuilder = new HttpUrlBuilder(builder);
			break;
		case HttpUrlRelativity.SiteRelative:
		{
			if (site == null)
			{
				if (web == null)
				{
					return false;
				}
				site = web.Site;
			}
			string text5 = UrlUtility.EnsureTrailingSlash(site.ServerRelativeUrl);
			string text6 = builder.ToString();
			string url3 = text5 + text6.Substring(SPUtility.SiteRelativeUrlPrefix.Length);
			serverRelativeUrlBuilder = new HttpUrlBuilder(url3);
			break;
		}
		case HttpUrlRelativity.WebRelative:
		{
			if (web == null)
			{
				return false;
			}
			string text = UrlUtility.EnsureTrailingSlash(web.ServerRelativeUrl);
			string text2 = builder.ToString();
			string url = text + text2.Substring(SPUtility.WebRelativeUrlPrefix.Length);
			serverRelativeUrlBuilder = new HttpUrlBuilder(url);
			break;
		}
		}
		return true;
	}
}
