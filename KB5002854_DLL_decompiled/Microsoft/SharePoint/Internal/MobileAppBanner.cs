using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Internal;

public static class MobileAppBanner
{
	private static Guid AndroidAppBannerKillSwitch = new Guid("F7B8A2C8-6CEC-4805-8517-F7667176DFFA");

	private static Guid AppleAppBannerKillSwitch = new Guid("BE45D47E-653B-4E1E-97E7-BC5F771763E3");

	private static readonly string androidSharePointAppBannerKey = "androidSharePointAppBannerKey";

	private static readonly string appleSharePointAppBannerKey = "appleSharePointAppBannerKey";

	public static void InjectMobileAppBanner(Page page)
	{
		try
		{
			if (!SPKillSwitch.IsActivated(AndroidAppBannerKillSwitch, "2/27/2017", "AndroidAppBanner") && page.Header != null && HttpContext.Current != null && !HttpContext.Current.Items.Contains(androidSharePointAppBannerKey) && TryGenerateAndroidAppBannerControl(HttpContext.Current.Request.Url, out var control))
			{
				page.Header.Controls.Add(control);
				HttpContext.Current.Items.Add(androidSharePointAppBannerKey, "true");
			}
			if (!SPKillSwitch.IsActivated(AppleAppBannerKillSwitch, "2/27/2017", "AppleAppBanner") && page.Header != null && HttpContext.Current != null && !HttpContext.Current.Items.Contains(appleSharePointAppBannerKey) && TryGenerateAppleAppBannerControl(HttpContext.Current.Request.Url, out var control2))
			{
				page.Header.Controls.Add(control2);
				HttpContext.Current.Items.Add(appleSharePointAppBannerKey, "true");
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(TaggingUtilities.ReserveTag(22819533u), ULSCat.msoulscat_WSS_General, ex, "Exception during InjectMobileAppBanner");
		}
	}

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
			HtmlMeta htmlMeta = new HtmlMeta();
			htmlMeta.Name = "apple-itunes-app";
			htmlMeta.Content = string.Format("app-id={0}, app-argument={1}, affiliate-data=ct={2}&pt={3}", "1091505266", referrer.AbsoluteUri, "smartbanner", "80423");
			control = htmlMeta;
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(TaggingUtilities.ReserveTag(22819534u), ULSCat.msoulscat_WSS_General, ex, "Unexpected Exception during TryGenerateAppleAppBannerControl");
			return false;
		}
	}

	internal static bool TryGenerateAppleAppBannerString(Uri referrer, out string htmlElement)
	{
		bool result = false;
		htmlElement = null;
		try
		{
			if (TryGenerateAppleAppBannerControl(referrer, out var control))
			{
				htmlElement = RenderControlAsString(control);
				result = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(TaggingUtilities.ReserveTag(22819535u), ULSCat.msoulscat_WSS_General, ex, "Unexpected Exception during TryGenerateAppleAppBannerString");
			result = false;
		}
		return result;
	}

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
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(TaggingUtilities.ReserveTag(22819536u), ULSCat.msoulscat_WSS_General, ex, "Unexpected Exception during TryGenerateAndroidAppBannerControl");
			return false;
		}
	}

	internal static bool TryGenerateAndroidAppBannerString(Uri referrer, out string htmlElement)
	{
		bool result = false;
		htmlElement = null;
		try
		{
			if (TryGenerateAndroidAppBannerControl(referrer, out var control))
			{
				htmlElement = RenderControlAsString(control);
				result = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(TaggingUtilities.ReserveTag(22819537u), ULSCat.msoulscat_WSS_General, ex, "Unexpected Exception during TryGenerateAndroidAppBannerString");
			result = false;
		}
		return result;
	}

	private static string RenderControlAsString(HtmlControl control)
	{
		StringBuilder stringBuilder = new StringBuilder();
		using (HtmlTextWriter writer = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture)))
		{
			control.RenderControl(writer);
		}
		return stringBuilder.ToString();
	}
}
