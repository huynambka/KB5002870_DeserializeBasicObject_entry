using System;
using System.Text;

namespace Microsoft.SharePoint.Utilities.Syndication;

[Serializable]
internal class RssDefault
{
	public const string String = "";

	public const int Int = -1;

	public static string Copyright = string.Empty;

	public static string WebMaster = string.Empty;

	public static string ManagingEditor = string.Empty;

	public static int TimeToLive = 60;

	public static string Contributors = string.Empty;

	public static uint ItemLimit = 25u;

	public static int LimitDescriptionLength = 0;

	public static uint DayLimit = 7u;

	public static readonly DateTime DateTime = DateTime.MinValue;

	public static readonly Uri Uri = new Uri("http://defaulturi");

	public static string Generator = SPResource.GetString("RssGeneratorTitle");

	public static string ImageUrl(SPWeb spWeb)
	{
		StringBuilder stringBuilder = new StringBuilder(spWeb.ServerRelativeUrl);
		if (!spWeb.ServerRelativeUrl.EndsWith("/"))
		{
			stringBuilder.Append("/");
		}
		stringBuilder.Append(SPUtility.GetLayoutsFolder(spWeb) + "/images/siteIcon.png");
		return stringBuilder.ToString();
	}

	public static string ListChannelDescription(SPWeb spWeb, SPList spList)
	{
		return SPResource.GetString("ListRssChannelDescription", spList.Title);
	}

	public static string ListChannelTitle(SPWeb spWeb, SPList spList)
	{
		return SPResource.GetString("ListRssChannelTitle", spWeb.Title, spList.Title);
	}

	public static string ListChannelCategory(SPWeb spWeb, SPList spList)
	{
		return spList.Title;
	}

	public static string SiteChannelDescription(SPWeb spWeb)
	{
		return SPResource.GetString("SiteRssChannelDescription", spWeb.Title);
	}

	public static string SiteChannelTitle(SPWeb spWeb)
	{
		return spWeb.Title;
	}
}
