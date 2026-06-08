using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities;

internal static class SPHybridUtility
{
	private static string CreateLinkOpenTag(string url)
	{
		return string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">", new object[1] { url });
	}

	internal static string GetHybridContextLink()
	{
		StringBuilder stringBuilder = new StringBuilder("http://go.microsoft.com/fwlink?LinkId=517629");
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		SPRegionalSettings sPRegionalSettings = ((contextWeb.CurrentUser != null) ? contextWeb.CurrentUser.RegionalSettings : null);
		if (sPRegionalSettings == null)
		{
			sPRegionalSettings = contextWeb.RegionalSettings;
		}
		if (sPRegionalSettings != null)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "0x{0:x}", new object[1] { sPRegionalSettings.CollationLCID });
			if (!string.IsNullOrEmpty(text))
			{
				stringBuilder.Append("&region=");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(text));
			}
		}
		stringBuilder.Append("&spbuild=");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(SPFarm.Local.BuildVersion.ToString()));
		return string.Format(CultureInfo.CurrentUICulture, SPHttpUtility.HtmlEncode(SPResource.GetString("CloudConfiguration_MoreInfo_Link")), new object[2]
		{
			CreateLinkOpenTag(stringBuilder.ToString()),
			"</a>"
		});
	}
}
