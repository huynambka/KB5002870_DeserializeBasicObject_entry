using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x02003551 RID: 13649
	public static class MobileAppBanner
	{
		// Token: 0x0601FC3B RID: 130107 RVA: 0x00B00A0C File Offset: 0x00AFEC0C
		public static void InjectMobileAppBanner(Page page)
		{
			try
			{
				HtmlControl htmlControl;
				if (!SPKillSwitch.IsActivated(MobileAppBanner.AndroidAppBannerKillSwitch, "2/27/2017", "AndroidAppBanner") && page.Header != null && HttpContext.Current != null && !HttpContext.Current.Items.Contains(MobileAppBanner.androidSharePointAppBannerKey) && MobileAppBanner.TryGenerateAndroidAppBannerControl(HttpContext.Current.Request.Url, out htmlControl))
				{
					page.Header.Controls.Add(htmlControl);
					HttpContext.Current.Items.Add(MobileAppBanner.androidSharePointAppBannerKey, "true");
				}
				HtmlControl htmlControl2;
				if (!SPKillSwitch.IsActivated(MobileAppBanner.AppleAppBannerKillSwitch, "2/27/2017", "AppleAppBanner") && page.Header != null && HttpContext.Current != null && !HttpContext.Current.Items.Contains(MobileAppBanner.appleSharePointAppBannerKey) && MobileAppBanner.TryGenerateAppleAppBannerControl(HttpContext.Current.Request.Url, out htmlControl2))
				{
					page.Header.Controls.Add(htmlControl2);
					HttpContext.Current.Items.Add(MobileAppBanner.appleSharePointAppBannerKey, "true");
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(TaggingUtilities.ReserveTag(22819533U), ULSCat.msoulscat_WSS_General, ex, "Exception during InjectMobileAppBanner", new object[0]);
			}
		}

		// Token: 0x0601FC3C RID: 130108 RVA: 0x00B00B48 File Offset: 0x00AFED48
		internal static bool TryGenerateAppleAppBannerControl(Uri referrer, out HtmlControl control)
		{
			bool flag = false;
			control = null;
			try
			{
				if (referrer == null)
				{
					return false;
				}
				control = new HtmlMeta
				{
					Name = "apple-itunes-app",
					Content = string.Format("app-id={0}, app-argument={1}, affiliate-data=ct={2}&pt={3}", new object[] { "1091505266", referrer.AbsoluteUri, "smartbanner", "80423" })
				};
				flag = true;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(TaggingUtilities.ReserveTag(22819534U), ULSCat.msoulscat_WSS_General, ex, "Unexpected Exception during TryGenerateAppleAppBannerControl", new object[0]);
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601FC3D RID: 130109 RVA: 0x00B00BF8 File Offset: 0x00AFEDF8
		internal static bool TryGenerateAppleAppBannerString(Uri referrer, out string htmlElement)
		{
			bool flag = false;
			htmlElement = null;
			try
			{
				HtmlControl htmlControl;
				if (MobileAppBanner.TryGenerateAppleAppBannerControl(referrer, out htmlControl))
				{
					htmlElement = MobileAppBanner.RenderControlAsString(htmlControl);
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(TaggingUtilities.ReserveTag(22819535U), ULSCat.msoulscat_WSS_General, ex, "Unexpected Exception during TryGenerateAppleAppBannerString", new object[0]);
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601FC3E RID: 130110 RVA: 0x00B00C58 File Offset: 0x00AFEE58
		internal static bool TryGenerateAndroidAppBannerControl(Uri referrer, out HtmlControl control)
		{
			bool flag = false;
			control = null;
			try
			{
				if (referrer == null || SPContext.Current == null)
				{
					return false;
				}
				StringBuilder stringBuilder = new StringBuilder();
				Uri uri = new Uri(SPContext.Current.Site.PrimaryUri, SPUtility.LAYOUTS_LATESTVERSION);
				stringBuilder.Append(SPUrlUtility.CombineUrl(uri.AbsoluteUri, "SPAndroidAppManifest.aspx"));
				stringBuilder.Append("?ReferrerUrl=");
				stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(referrer.AbsoluteUri));
				HtmlLink htmlLink = new HtmlLink();
				htmlLink.Attributes.Add("rel", "manifest");
				htmlLink.Href = stringBuilder.ToString();
				control = htmlLink;
				flag = true;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(TaggingUtilities.ReserveTag(22819536U), ULSCat.msoulscat_WSS_General, ex, "Unexpected Exception during TryGenerateAndroidAppBannerControl", new object[0]);
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601FC3F RID: 130111 RVA: 0x00B00D40 File Offset: 0x00AFEF40
		internal static bool TryGenerateAndroidAppBannerString(Uri referrer, out string htmlElement)
		{
			bool flag = false;
			htmlElement = null;
			try
			{
				HtmlControl htmlControl;
				if (MobileAppBanner.TryGenerateAndroidAppBannerControl(referrer, out htmlControl))
				{
					htmlElement = MobileAppBanner.RenderControlAsString(htmlControl);
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(TaggingUtilities.ReserveTag(22819537U), ULSCat.msoulscat_WSS_General, ex, "Unexpected Exception during TryGenerateAndroidAppBannerString", new object[0]);
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601FC40 RID: 130112 RVA: 0x00B00DA0 File Offset: 0x00AFEFA0
		private static string RenderControlAsString(HtmlControl control)
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)))
			{
				control.RenderControl(htmlTextWriter);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04019F3A RID: 106298
		private static Guid AndroidAppBannerKillSwitch = new Guid("F7B8A2C8-6CEC-4805-8517-F7667176DFFA");

		// Token: 0x04019F3B RID: 106299
		private static Guid AppleAppBannerKillSwitch = new Guid("BE45D47E-653B-4E1E-97E7-BC5F771763E3");

		// Token: 0x04019F3C RID: 106300
		private static readonly string androidSharePointAppBannerKey = "androidSharePointAppBannerKey";

		// Token: 0x04019F3D RID: 106301
		private static readonly string appleSharePointAppBannerKey = "appleSharePointAppBannerKey";
	}
}
