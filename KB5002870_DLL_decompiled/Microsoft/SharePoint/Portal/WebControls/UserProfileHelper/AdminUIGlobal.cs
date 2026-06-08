using System;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;

internal class AdminUIGlobal
{
	public static string GetScheduleString(UserProfileApplicationJob job)
	{
		string result = StringResourceManager.GetString((LocStringId)3482);
		try
		{
			using (ServerApplication.BeginSecurityContext())
			{
				if ((SPPersistedObject)(object)job == (SPPersistedObject)null || ((SPJobDefinition)job).IsDisabled)
				{
					result = StringResourceManager.GetString((LocStringId)3483);
				}
				else if (!(((SPJobDefinition)job).Schedule is SPOneTimeSchedule))
				{
					if (((SPJobDefinition)job).Schedule is SPMonthlySchedule)
					{
						SPSchedule schedule = ((SPJobDefinition)job).Schedule;
						SPMonthlySchedule val = (SPMonthlySchedule)(object)((schedule is SPMonthlySchedule) ? schedule : null);
						DateTime dateTimeForSchedule = ScheduledJobHelper.GetDateTimeForSchedule(val.BeginDay, ((SPDailySchedule)val).BeginHour);
						result = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7183), new object[2]
						{
							dateTimeForSchedule.Day.ToString(CultureInfo.InvariantCulture),
							GetHourFormattedString(dateTimeForSchedule.Hour)
						});
					}
					else if (((SPJobDefinition)job).Schedule is SPWeeklySchedule)
					{
						SPSchedule schedule2 = ((SPJobDefinition)job).Schedule;
						SPWeeklySchedule val2 = (SPWeeklySchedule)(object)((schedule2 is SPWeeklySchedule) ? schedule2 : null);
						DateTime dateTimeForSchedule2 = ScheduledJobHelper.GetDateTimeForSchedule(val2.BeginDayOfWeek, ((SPDailySchedule)val2).BeginHour);
						result = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7182), new object[2]
						{
							GetDayOfWeek(dateTimeForSchedule2.DayOfWeek),
							GetHourFormattedString(dateTimeForSchedule2.Hour)
						});
					}
					else if (((SPJobDefinition)job).Schedule is SPDailySchedule)
					{
						SPSchedule schedule3 = ((SPJobDefinition)job).Schedule;
						SPDailySchedule val3 = (SPDailySchedule)(object)((schedule3 is SPDailySchedule) ? schedule3 : null);
						DateTime dateTimeForSchedule3 = ScheduledJobHelper.GetDateTimeForSchedule(val3.BeginHour);
						result = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)7181), new object[1] { GetHourFormattedString(dateTimeForSchedule3.Hour) });
					}
					else
					{
						result = ((object)((SPJobDefinition)job).Schedule).ToString();
					}
				}
			}
		}
		catch
		{
			throw;
		}
		return result;
	}

	private static string GetDayOfWeek(DayOfWeek day)
	{
		return day switch
		{
			DayOfWeek.Sunday => StringResourceManager.GetString((LocStringId)2965), 
			DayOfWeek.Monday => StringResourceManager.GetString((LocStringId)2959), 
			DayOfWeek.Tuesday => StringResourceManager.GetString((LocStringId)2960), 
			DayOfWeek.Wednesday => StringResourceManager.GetString((LocStringId)2961), 
			DayOfWeek.Thursday => StringResourceManager.GetString((LocStringId)2962), 
			DayOfWeek.Friday => StringResourceManager.GetString((LocStringId)2963), 
			DayOfWeek.Saturday => StringResourceManager.GetString((LocStringId)2964), 
			_ => string.Empty, 
		};
	}

	private static string GetHourFormattedString(int hour)
	{
		SiteInfo siteInfo = SiteInfo.GetSiteInfo();
		DateTime dateTime = DateTime.Today.AddHours(hour);
		string text = (siteInfo.Use24HourTime ? "HH:mm" : "hh:mm tt");
		return dateTime.ToString(text, siteInfo.SiteCulture.DateTimeFormat);
	}

	internal static string GetPropertyPrivacyPolicyLocalizedString(PrivacyPolicy policy)
	{
		return policy switch
		{
			PrivacyPolicy.Mandatory => StringResourceManager.GetString((LocStringId)3768), 
			PrivacyPolicy.OptIn => StringResourceManager.GetString((LocStringId)3770), 
			PrivacyPolicy.OptOut => StringResourceManager.GetString((LocStringId)3770), 
			PrivacyPolicy.Disabled => StringResourceManager.GetString((LocStringId)3773), 
			_ => throw new InvalidValueException(StringResourceManager.GetString((LocStringId)7272)), 
		};
	}

	internal static string GetPrivacyPolicyLocalizedStringForProperty(PrivacyPolicy policy)
	{
		return policy switch
		{
			PrivacyPolicy.Mandatory => StringResourceManager.GetString((LocStringId)3768), 
			PrivacyPolicy.OptIn => StringResourceManager.GetString((LocStringId)3771), 
			PrivacyPolicy.OptOut => StringResourceManager.GetString((LocStringId)3772), 
			PrivacyPolicy.Disabled => StringResourceManager.GetString((LocStringId)3773), 
			_ => throw new InvalidValueException(StringResourceManager.GetString((LocStringId)7272)), 
		};
	}

	internal static string GetPrivacyPolicyLocalizedStringNonProperty(PrivacyPolicy policy)
	{
		return policy switch
		{
			PrivacyPolicy.Mandatory => StringResourceManager.GetString((LocStringId)3769), 
			PrivacyPolicy.Disabled => StringResourceManager.GetString((LocStringId)3773), 
			_ => throw new InvalidValueException(StringResourceManager.GetString((LocStringId)7272)), 
		};
	}

	internal static string GetLocalizedDSTypeString(ConnectionType type)
	{
		if (!Enum.IsDefined(typeof(ConnectionType), type))
		{
			throw new InvalidValueException(StringResourceManager.GetString((LocStringId)7273));
		}
		return type switch
		{
			ConnectionType.LdapEdirectory => StringResourceManager.GetString((LocStringId)7836), 
			ConnectionType.ActiveDirectory => StringResourceManager.GetString((LocStringId)3546), 
			ConnectionType.ActiveDirectoryLogon => StringResourceManager.GetString((LocStringId)3547), 
			ConnectionType.ActiveDirectoryResource => StringResourceManager.GetString((LocStringId)3548), 
			ConnectionType.BusinessDataCatalog => StringResourceManager.GetString((LocStringId)3550), 
			ConnectionType.LdapIBMDirectoryServer => StringResourceManager.GetString((LocStringId)7835), 
			ConnectionType.LdapIPlanet => StringResourceManager.GetString((LocStringId)7837), 
			ConnectionType.ActiveDirectoryImport => StringResourceManager.GetString((LocStringId)7838), 
			_ => string.Empty, 
		};
	}

	public static void Redirect(Page pg, string strFileName)
	{
		SPUtility.Redirect(GetPageUrl(strFileName), (SPRedirectFlags)64, HttpContext.Current);
	}

	public static void Redirect(string strFileName)
	{
		SPUtility.RedirectValidate(GetPageUrl(strFileName), HttpContext.Current);
	}

	public static string GetPageUrl(string strFileName)
	{
		string text = null;
		if (PageContext.ServerAdminPage != PageInfo.GetPageInfo().PageContext)
		{
			return ResourceFilePath.LayoutsPageUrlWithSubWebAndTenantCheck(strFileName);
		}
		return ResourceFilePath.GlobalAdminPageUrl(strFileName);
	}

	public static void RenderIMPawn(HtmlTextWriter HtwWriter, string ID, string strEmail, string sipAddress, bool fShowOfflinePawn)
	{
		string text = ((!string.IsNullOrEmpty(sipAddress)) ? ",type=sip" : ",type=smtp");
		sipAddress = (string.IsNullOrEmpty(sipAddress) ? strEmail : sipAddress);
		sipAddress = (string.IsNullOrEmpty(sipAddress) ? string.Empty : sipAddress);
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			sipAddress = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.EcmaScriptStringLiteralEncode(sipAddress));
			HtwWriter.Write(string.Format(CultureInfo.InvariantCulture, "<span class='ms-imnSpan'><a href='#' onclick='IMNImageOnClick(event);return false;' class='ms-imnlink'><span class='ms-spimn-presenceWrapper ms-imnImg ms-spimn-imgSize-10x10'><img title='' alt='' name='imnmark' class='ms-spimn-img ms-spimn-presence-disconnected-10x10x32' src='/{0}/images/spimn.png' showofflinepawn='1' sip='{1}' id='imn_{2}{3}' onload=\"var _This = this; SP.SOD.executeFunc('portal.js', 'QueuePopulateIMNRC', function(){{QueuePopulateIMNRC('{4}',_This);}});\" /></span></a></span>", SPUtility.ContextLayoutsFolder, sipAddress, ID, text, sipAddress));
			return;
		}
		HtwWriter.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		HtwWriter.AddAttribute(HtmlTextWriterAttribute.Width, "12");
		HtwWriter.AddAttribute(HtmlTextWriterAttribute.Height, "12");
		HttpBrowserCapabilities browser = HttpContext.Current.Request.Browser;
		string strImageFileName = (browser.ActiveXControls ? "imnhdr.gif" : "blank.gif");
		HtwWriter.AddAttribute(HtmlTextWriterAttribute.Src, ResourceFilePath.SharedImageUrl(strImageFileName));
		HtwWriter.AddAttribute(HtmlTextWriterAttribute.Alt, string.Empty);
		if (SPControl.GetContextWeb(HttpContext.Current).EffectivePresenceEnabled)
		{
			HtwWriter.AddAttribute("onload", "var _This = this;SP.SOD.executeFunc('portal.js', 'QueuePopulateIMNRC', function(){QueuePopulateIMNRC('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.EcmaScriptStringLiteralEncode(sipAddress)) + "', _This);});");
			HtwWriter.AddAttribute("name", "imnmark");
		}
		HtwWriter.AddAttribute("ShowOfflinePawn", fShowOfflinePawn ? "1" : "0");
		HtwWriter.AddAttribute(HtmlTextWriterAttribute.Id, ID + "_im" + text);
		HtwWriter.RenderBeginTag(HtmlTextWriterTag.Img);
		HtwWriter.RenderEndTag();
	}

	public static void RenderIMPawn(StringBuilder sbIMPawn, string ID, string strEmail, string sipAddress, bool fShowOfflinePawn, bool fAlignLeft)
	{
		string text = ((!string.IsNullOrEmpty(sipAddress)) ? ",type=sip" : ",type=smtp");
		sipAddress = (string.IsNullOrEmpty(sipAddress) ? strEmail : sipAddress);
		sipAddress = (string.IsNullOrEmpty(sipAddress) ? string.Empty : sipAddress);
		if (SPUtility.IsCompatibilityLevel15Up)
		{
			sipAddress = SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.EcmaScriptStringLiteralEncode(sipAddress));
			sbIMPawn.AppendFormat(CultureInfo.InvariantCulture, "<span class='ms-imnSpan'><a href='#' onclick='IMNImageOnClick(event);return false;' class='ms-imnlink'><span class='ms-spimn-presenceWrapper ms-imnImg ms-spimn-imgSize-10x10'><img title='' alt='' name='imnmark' class='ms-spimn-img ms-spimn-presence-disconnected-10x10x32' src='/{0}/images/spimn.png' showofflinepawn='1' sip='{1}' id='imn_{2}{3}' onload=\"var _This = this; SP.SOD.executeFunc('portal.js', 'QueuePopulateIMNRC', function(){{QueuePopulateIMNRC('{4}',_This);}});\" /></span></a></span>", SPUtility.ContextLayoutsFolder, sipAddress, ID, text, sipAddress);
			return;
		}
		sbIMPawn.Append("<img border=\"0\" height=12 width=12 src=\"");
		HttpBrowserCapabilities browser = HttpContext.Current.Request.Browser;
		string strImageFileName = (browser.ActiveXControls ? "imnhdr.gif" : "blank.gif");
		sbIMPawn.Append(SPHttpUtility.HtmlUrlAttributeEncode(ResourceFilePath.SharedImageUrl(strImageFileName)));
		sbIMPawn.Append("\" ");
		sbIMPawn.Append("alt=\"" + StringResourceManager.GetString((LocStringId)7845));
		sbIMPawn.Append("\" ");
		if (fAlignLeft)
		{
			sbIMPawn.Append("align=left ");
		}
		if (SPControl.GetContextWeb(HttpContext.Current).EffectivePresenceEnabled)
		{
			sbIMPawn.Append("onload=\"");
			sbIMPawn.Append("var _This = this; SP.SOD.executeFunc('portal.js', 'QueuePopulateIMNRC', function(){QueuePopulateIMNRC('" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.EcmaScriptStringLiteralEncode(sipAddress)) + "',_This);});");
			sbIMPawn.Append("\" name=\"imnmark\" ");
		}
		sbIMPawn.Append("ShowOfflinePawn=" + (fShowOfflinePawn ? "1" : "0") + " id=\"");
		sbIMPawn.Append(HttpEncodingUtility.HtmlAttributeEncode(ID));
		sbIMPawn.Append("_im");
		sbIMPawn.Append(text);
		sbIMPawn.Append("\" />");
	}

	public static void RenderIMPawn(StringBuilder sbIMPawn, string ID, string strEmail, string sipAddress, bool fShowOfflinePawn)
	{
		RenderIMPawn(sbIMPawn, ID, strEmail, sipAddress, fShowOfflinePawn, fAlignLeft: false);
	}

	public static string RenderIMPawn(string ID, string strEmail, string sipAddress, bool fShowOfflinePawn)
	{
		return RenderIMPawn(ID, strEmail, sipAddress, fShowOfflinePawn, fAlignLeft: false);
	}

	public static string RenderIMPawn(string ID, string strEmail, string sipAddress, bool fShowOfflinePawn, bool fAlignLeft)
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		RenderIMPawn(stringBuilder, ID, strEmail, sipAddress, fShowOfflinePawn, fAlignLeft);
		return stringBuilder.ToString();
	}
}
