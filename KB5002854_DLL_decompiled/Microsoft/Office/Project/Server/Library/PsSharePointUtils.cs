using System.Globalization;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.Library;

internal static class PsSharePointUtils
{
	public static string GetWssLayoutsFolder(SPSite site)
	{
		return "_layouts/15";
	}

	public static string GetWssLayoutsFolder(SPWeb web)
	{
		return GetWssLayoutsFolder(web.Site);
	}

	public static string GetPwaImagePath(SPSite site, string imageFileName = "")
	{
		return string.Format(CultureInfo.InvariantCulture, "/{0}/inc/pwa/images/{1}", new object[2]
		{
			GetWssLayoutsFolder(site),
			imageFileName
		});
	}

	public static string GetWssImagePath(SPSite site, string imageFileName = "")
	{
		return string.Format(CultureInfo.InvariantCulture, "/{0}/images/{1}", new object[2]
		{
			GetWssLayoutsFolder(site),
			imageFileName
		});
	}
}
