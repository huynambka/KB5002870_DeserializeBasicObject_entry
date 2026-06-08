using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D63 RID: 11619
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/ContentEditor")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class BlogYearArchive : BlogMonthQuickLaunch
	{
		// Token: 0x0601C2A2 RID: 115362 RVA: 0x0099978A File Offset: 0x0099798A
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public BlogYearArchive()
		{
		}

		// Token: 0x170092AD RID: 37549
		// (get) Token: 0x0601C2A3 RID: 115363 RVA: 0x00999799 File Offset: 0x00997999
		internal new BlogYearArchive WebPartDefault
		{
			get
			{
				return (BlogYearArchive)base.WebPartDefault;
			}
		}

		// Token: 0x0601C2A4 RID: 115364 RVA: 0x009997A8 File Offset: 0x009979A8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter writer)
		{
			if (!this.m_bHideWebPart)
			{
				string text = base.Web.ServerRelativeUrl;
				if (!text.EndsWith("/"))
				{
					text += "/";
				}
				SPHttpUtility.UrlPathEncodeEx(text, true, true);
				base.GetLocalSettings();
				this.m_dateOptions = new DateOptions(this.m_lcid.ToString(CultureInfo.InvariantCulture), this.m_calendar, this.m_ww, this.m_fdow.ToString(CultureInfo.InvariantCulture), this.m_hj.ToString(CultureInfo.InvariantCulture), this.m_timeZone.ToString(), null);
				this.m_iNumMonths = this.SetNumOfMonths();
				base.InitLocalMonthInfo();
				this.SetMonthInfo();
				if (base.Web.UIVersion < 15)
				{
					writer.AddAttribute("class", "ms-ArchiveTitle");
					writer.RenderBeginTag(HtmlTextWriterTag.Div);
					writer.WriteEncodedText(WebPartPageResource.GetString("blog_prevmonths_title"));
					writer.RenderEndTag();
				}
				writer.Write("<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" >");
				for (int i = 0; i < this.m_iNumMonths; i++)
				{
					if (string.Compare(this.m_arrLocalMonthInfo[i].LocalYearName, this.prevMonthYear, false, CultureInfo.InvariantCulture) != 0)
					{
						if (base.Web.UIVersion >= 15)
						{
							writer.Write("<tr><td><h1 class=\"ms-accentText\">");
							writer.WriteEncodedText(this.m_arrLocalMonthInfo[i].LocalYearName);
							writer.Write("</h1>");
						}
						else
						{
							writer.Write("<tr class=\"ms-ArchiveYearRow\"><td class=\"ms-ArchiveYearCell\">");
							writer.WriteEncodedText(this.m_arrLocalMonthInfo[i].LocalYearName);
						}
						writer.Write("</td></tr>");
						this.prevMonthYear = this.m_arrLocalMonthInfo[i].LocalYearName;
					}
					if (base.Web.UIVersion >= 15)
					{
						writer.Write("<tr><td><h2>");
					}
					else
					{
						writer.Write("<tr class=\"ms-ArchiveMonthRow\"><td class=\"ms-ArchiveMonthCell\">");
					}
					writer.AddAttribute("href", base.ConstructDateUrl(base.DateUrl, i));
					writer.AddAttribute("id", this.m_arrLocalMonthInfo[i].StartDateUtc);
					writer.RenderBeginTag("a");
					writer.WriteEncodedText(this.m_arrLocalMonthInfo[i].LocalMonthName);
					writer.RenderEndTag();
					if (base.Web.UIVersion >= 15)
					{
						writer.Write("</h2>");
					}
					writer.Write("</td></tr>");
				}
				writer.Write("</table></div>");
			}
		}

		// Token: 0x0601C2A5 RID: 115365 RVA: 0x00999A08 File Offset: 0x00997C08
		private int SetNumOfMonths()
		{
			int num = 0;
			SimpleDate selectedDate = this.m_dateOptions.SelectedDate;
			SimpleDate simpleDate = selectedDate;
			int num2 = 0;
			if (this.m_postList != null)
			{
				DateTime dateTime = this.m_postList.Created;
				SPContext context = SPContext.GetContext(this.Context);
				dateTime = context.RegionalSettings.TimeZone.UTCToLocalTime(dateTime);
				SimpleDate simpleDate2 = new SimpleDate(dateTime.Year, dateTime.Month, dateTime.Day);
				int num3 = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate2, this.m_dateOptions.HijriAdjustment);
				SPIntlCal.JulianDayToLocal(this.m_dateOptions.CalendarType, num3, ref simpleDate2);
				this.m_iNumYears = selectedDate.Year - simpleDate2.Year + 1;
				num2 = simpleDate2.Month - 1;
			}
			num += selectedDate.Month;
			selectedDate.Year--;
			selectedDate.Month = 1;
			selectedDate.Day = 1;
			int num4 = SPIntlCal.LocalToJulianDay(this.m_dateOptions.CalendarType, ref simpleDate);
			SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, num4, ref simpleDate);
			for (int i = 1; i < this.m_iNumYears; i++)
			{
				try
				{
					int num5 = SPIntlCal.MonthsInLocalYear(this.m_dateOptions.CalendarType, ref selectedDate);
					num += num5;
					selectedDate.Year--;
					selectedDate.Month = 1;
					selectedDate.Day = 1;
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(3441095U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "BlogYearArchive.SetNumberOfMonths Failed to get number of months. {0}", new object[] { ex });
					throw new SPException(WebPartPageResource.GetString("blog_month_quick_launch_error"), ex);
				}
			}
			return num - num2;
		}

		// Token: 0x040177BB RID: 96187
		private int m_iNumYears = 3;

		// Token: 0x040177BC RID: 96188
		private string prevMonthYear;
	}
}
