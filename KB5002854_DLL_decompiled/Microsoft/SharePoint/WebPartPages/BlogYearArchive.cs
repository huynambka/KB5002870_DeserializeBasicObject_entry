using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/ContentEditor")]
public sealed class BlogYearArchive : BlogMonthQuickLaunch
{
	private int m_iNumYears = 3;

	private string prevMonthYear;

	internal new BlogYearArchive WebPartDefault => (BlogYearArchive)base.WebPartDefault;

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public BlogYearArchive()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (m_bHideWebPart)
		{
			return;
		}
		string text = base.Web.ServerRelativeUrl;
		if (!text.EndsWith("/"))
		{
			text += "/";
		}
		SPHttpUtility.UrlPathEncodeEx(text, allowHashParameter: true, encodeUnicodeCharacters: true);
		GetLocalSettings();
		m_dateOptions = new DateOptions(m_lcid.ToString(CultureInfo.InvariantCulture), m_calendar, m_ww, m_fdow.ToString(CultureInfo.InvariantCulture), m_hj.ToString(CultureInfo.InvariantCulture), m_timeZone.ToString(), null);
		m_iNumMonths = SetNumOfMonths();
		InitLocalMonthInfo();
		SetMonthInfo();
		if (base.Web.UIVersion < 15)
		{
			writer.AddAttribute("class", "ms-ArchiveTitle");
			writer.RenderBeginTag(HtmlTextWriterTag.Div);
			writer.WriteEncodedText(WebPartPageResource.GetString("blog_prevmonths_title"));
			writer.RenderEndTag();
		}
		writer.Write("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" >");
		for (int i = 0; i < m_iNumMonths; i++)
		{
			if (string.Compare(m_arrLocalMonthInfo[i].LocalYearName, prevMonthYear, ignoreCase: false, CultureInfo.InvariantCulture) != 0)
			{
				if (base.Web.UIVersion >= 15)
				{
					writer.Write("<tr><td><h1 class=\"ms-accentText\">");
					writer.WriteEncodedText(m_arrLocalMonthInfo[i].LocalYearName);
					writer.Write("</h1>");
				}
				else
				{
					writer.Write("<tr class=\"ms-ArchiveYearRow\"><td class=\"ms-ArchiveYearCell\">");
					writer.WriteEncodedText(m_arrLocalMonthInfo[i].LocalYearName);
				}
				writer.Write("</td></tr>");
				prevMonthYear = m_arrLocalMonthInfo[i].LocalYearName;
			}
			if (base.Web.UIVersion >= 15)
			{
				writer.Write("<tr><td><h2>");
			}
			else
			{
				writer.Write("<tr class=\"ms-ArchiveMonthRow\"><td class=\"ms-ArchiveMonthCell\">");
			}
			writer.AddAttribute("href", ConstructDateUrl(base.DateUrl, i));
			writer.AddAttribute("id", m_arrLocalMonthInfo[i].StartDateUtc);
			writer.RenderBeginTag("a");
			writer.WriteEncodedText(m_arrLocalMonthInfo[i].LocalMonthName);
			writer.RenderEndTag();
			if (base.Web.UIVersion >= 15)
			{
				writer.Write("</h2>");
			}
			writer.Write("</td></tr>");
		}
		writer.Write("</table></div>");
	}

	private int SetNumOfMonths()
	{
		int num = 0;
		SimpleDate di = m_dateOptions.SelectedDate;
		SimpleDate di2 = di;
		int num2 = 0;
		if (m_postList != null)
		{
			DateTime created = m_postList.Created;
			SPContext context = SPContext.GetContext(Context);
			created = context.RegionalSettings.TimeZone.UTCToLocalTime(created);
			SimpleDate di3 = new SimpleDate(created.Year, created.Month, created.Day);
			int jDay = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref di3, m_dateOptions.HijriAdjustment);
			SPIntlCal.JulianDayToLocal(m_dateOptions.CalendarType, jDay, ref di3);
			m_iNumYears = di.Year - di3.Year + 1;
			num2 = di3.Month - 1;
		}
		num += di.Month;
		di.Year--;
		di.Month = 1;
		di.Day = 1;
		int jDay2 = SPIntlCal.LocalToJulianDay(m_dateOptions.CalendarType, ref di2);
		SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, jDay2, ref di2);
		for (int i = 1; i < m_iNumYears; i++)
		{
			try
			{
				int num3 = SPIntlCal.MonthsInLocalYear(m_dateOptions.CalendarType, ref di);
				num += num3;
				di.Year--;
				di.Month = 1;
				di.Day = 1;
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(3441095u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "BlogYearArchive.SetNumberOfMonths Failed to get number of months. {0}", ex);
				throw new SPException(WebPartPageResource.GetString("blog_month_quick_launch_error"), ex);
			}
		}
		return num - num2;
	}
}
