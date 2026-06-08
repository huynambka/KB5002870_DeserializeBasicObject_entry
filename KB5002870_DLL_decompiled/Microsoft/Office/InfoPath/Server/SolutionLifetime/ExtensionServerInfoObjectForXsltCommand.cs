using System;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ExtensionServerInfoObjectForXsltCommand
{
	internal ExtensionServerInfoObjectForXsltCommand()
	{
	}

	public object get_sharepointserverrooturl()
	{
		return GetSharePointServerRootUrlInternal();
	}

	public object get_sharepointsiteurl()
	{
		return GetSharePointSiteUrlInternal();
	}

	public object get_sharepointlisturl()
	{
		return GetSharePointListUrlInternal();
	}

	public object get_sharepointsitecollectionurl()
	{
		return GetSharePointSiteCollectionUrlInternal();
	}

	internal static string GetSharePointServerRootUrlInternal()
	{
		XmlFormHost item = GlobalStorage.GetItem<XmlFormHost>(GlobalItems.XmlForm);
		if (item == null)
		{
			return null;
		}
		Uri uri = new Uri(UrlUtils.EnsureTrailingSlash(item.MainDocument.ServerUrl));
		return uri.AbsoluteUri;
	}

	internal static string GetSharePointSiteUrlInternal()
	{
		XmlFormHost item = GlobalStorage.GetItem<XmlFormHost>(GlobalItems.XmlForm);
		if (item == null)
		{
			return null;
		}
		Uri uri = new Uri(UrlUtils.EnsureTrailingSlash(item.MainDocument.WebUrl));
		return uri.AbsoluteUri;
	}

	internal static string GetSharePointListUrlInternal()
	{
		XmlFormHost item = GlobalStorage.GetItem<XmlFormHost>(GlobalItems.XmlForm);
		if (item == null)
		{
			return null;
		}
		if (!string.IsNullOrEmpty(item.MainDocument.ListUrl))
		{
			Uri uri = new Uri(UrlUtils.EnsureTrailingSlash(item.MainDocument.ListUrl));
			return uri.AbsoluteUri;
		}
		return string.Empty;
	}

	internal static string GetSharePointSiteCollectionUrlInternal()
	{
		XmlFormHost item = GlobalStorage.GetItem<XmlFormHost>(GlobalItems.XmlForm);
		if (item == null)
		{
			return null;
		}
		SPSite contextSite = item.MainDocument.ContextSite;
		string uriString = UrlUtils.EnsureTrailingSlash(contextSite.Url);
		Uri uri = new Uri(uriString);
		return uri.AbsoluteUri;
	}
}
