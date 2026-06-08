using System;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FAB RID: 8107
	internal static class SPHybridUtility
	{
		// Token: 0x06014010 RID: 81936 RVA: 0x007BE43C File Offset: 0x007BC63C
		private static string CreateLinkOpenTag(string url)
		{
			return string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">", new object[] { url });
		}

		// Token: 0x06014011 RID: 81937 RVA: 0x007BE464 File Offset: 0x007BC664
		internal static string GetHybridContextLink()
		{
			StringBuilder stringBuilder = new StringBuilder("http://go.microsoft.com/fwlink?LinkId=517629");
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			SPRegionalSettings spregionalSettings = ((contextWeb.CurrentUser != null) ? contextWeb.CurrentUser.RegionalSettings : null);
			if (spregionalSettings == null)
			{
				spregionalSettings = contextWeb.RegionalSettings;
			}
			if (spregionalSettings != null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "0x{0:x}", new object[] { spregionalSettings.CollationLCID });
				if (!string.IsNullOrEmpty(text))
				{
					stringBuilder.Append("&region=");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(text));
				}
			}
			stringBuilder.Append("&spbuild=");
			stringBuilder.Append(SPHttpUtility.HtmlEncode(SPFarm.Local.BuildVersion.ToString()));
			return string.Format(CultureInfo.CurrentUICulture, SPHttpUtility.HtmlEncode(SPResource.GetString("CloudConfiguration_MoreInfo_Link", new object[0])), new object[]
			{
				SPHybridUtility.CreateLinkOpenTag(stringBuilder.ToString()),
				"</a>"
			});
		}
	}
}
