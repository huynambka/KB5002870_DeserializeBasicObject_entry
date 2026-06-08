using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D62 RID: 11618
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/ContentEditor")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class BlogMonthQuickLaunch : WebPart, IListWebPart
	{
		// Token: 0x170092A5 RID: 37541
		// (get) Token: 0x0601C289 RID: 115337 RVA: 0x00998757 File Offset: 0x00996957
		// (set) Token: 0x0601C288 RID: 115336 RVA: 0x0099874E File Offset: 0x0099694E
		[DefaultValue(0)]
		[WebBrowsable(false)]
		[WebPartStorage(Storage.None)]
		[Browsable(false)]
		int IListWebPart.ViewId
		{
			get
			{
				return this.viewId;
			}
			set
			{
				this.viewId = value;
			}
		}

		// Token: 0x170092A6 RID: 37542
		// (get) Token: 0x0601C28B RID: 115339 RVA: 0x00998768 File Offset: 0x00996968
		// (set) Token: 0x0601C28A RID: 115338 RVA: 0x0099875F File Offset: 0x0099695F
		[Browsable(false)]
		[DefaultValue(0)]
		[WebPartStorage(Storage.None)]
		[WebBrowsable(false)]
		SPViewFlags IListWebPart.ViewFlags
		{
			get
			{
				return this.viewFlags;
			}
			set
			{
				this.viewFlags = value;
			}
		}

		// Token: 0x170092A7 RID: 37543
		// (get) Token: 0x0601C28D RID: 115341 RVA: 0x00998779 File Offset: 0x00996979
		// (set) Token: 0x0601C28C RID: 115340 RVA: 0x00998770 File Offset: 0x00996970
		[WebPartStorage(Storage.None)]
		[Browsable(false)]
		[DefaultValue(PAGETYPE.PAGE_INVALID)]
		[WebBrowsable(false)]
		PAGETYPE IListWebPart.PageType
		{
			get
			{
				return this.pageType;
			}
			set
			{
				this.pageType = value;
			}
		}

		// Token: 0x170092A8 RID: 37544
		// (get) Token: 0x0601C28F RID: 115343 RVA: 0x009987FC File Offset: 0x009969FC
		// (set) Token: 0x0601C28E RID: 115342 RVA: 0x00998784 File Offset: 0x00996984
		[WebPartStorage(Storage.None)]
		[Browsable(false)]
		Guid IListWebPart.ListId
		{
			get
			{
				return this.listId;
			}
			set
			{
				if (value == Guid.Empty)
				{
					this.listId = Guid.Empty;
					this.listName = string.Empty;
					return;
				}
				this.listId = value;
				this.listName = value.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				SPContext spcontext = SPContext.Current;
				if (spcontext != null)
				{
					spcontext.ItemFromPage.Add(new SPDemotedFieldKey("PostList"), this.listName);
				}
			}
		}

		// Token: 0x170092A9 RID: 37545
		// (get) Token: 0x0601C291 RID: 115345 RVA: 0x009988AE File Offset: 0x00996AAE
		// (set) Token: 0x0601C290 RID: 115344 RVA: 0x00998804 File Offset: 0x00996A04
		[WebPartStorage(Storage.Shared)]
		[Browsable(false)]
		[DefaultValue("")]
		public string ListName
		{
			get
			{
				return Utility.GetMemberString(this.listName);
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.listName = string.Empty;
					this.listId = Guid.Empty;
					return;
				}
				Guid empty = Guid.Empty;
				if (!SPUtility.TryParseGuid(value, out empty))
				{
					ULS.SendTraceTag(3441092U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "BlogMonthQuickLaunch.ListName: Could not parse guid: {0}; {1}", new object[]
					{
						value,
						SPResource.GetString("ListIdMustBeValidGuidFormat", new object[0])
					});
					throw new SPException(SPResource.GetString("ListIdMustBeValidGuidFormat", new object[0]));
				}
				this.listId = empty;
				this.listName = empty.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x170092AA RID: 37546
		// (get) Token: 0x0601C292 RID: 115346 RVA: 0x009988BC File Offset: 0x00996ABC
		// (set) Token: 0x0601C293 RID: 115347 RVA: 0x00998938 File Offset: 0x00996B38
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(false)]
		public string DateUrl
		{
			get
			{
				if (string.IsNullOrEmpty(this.dateUrl))
				{
					this.dateUrl = ((base.Web == null) ? string.Empty : (CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder", new object[0]) + "/" + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder", new object[0]) + "/Date.aspx?StartDateTime={StartDateTime}&EndDateTime={EndDateTime}&LMY={LMY}"));
				}
				return this.dateUrl;
			}
			set
			{
				this.dateUrl = value;
			}
		}

		// Token: 0x170092AB RID: 37547
		// (get) Token: 0x0601C294 RID: 115348 RVA: 0x00998944 File Offset: 0x00996B44
		// (set) Token: 0x0601C295 RID: 115349 RVA: 0x009989C0 File Offset: 0x00996BC0
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(false)]
		public string ArchiveUrl
		{
			get
			{
				if (string.IsNullOrEmpty(this.archiveUrl))
				{
					this.archiveUrl = ((base.Web == null) ? string.Empty : (CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder", new object[0]) + "/" + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder", new object[0]) + "/Monthlyarchive.aspx?"));
				}
				return this.archiveUrl;
			}
			set
			{
				this.archiveUrl = value;
			}
		}

		// Token: 0x0601C296 RID: 115350 RVA: 0x009989CC File Offset: 0x00996BCC
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public BlogMonthQuickLaunch()
		{
		}

		// Token: 0x170092AC RID: 37548
		// (get) Token: 0x0601C297 RID: 115351 RVA: 0x00998A5D File Offset: 0x00996C5D
		internal new BlogMonthQuickLaunch WebPartDefault
		{
			get
			{
				return (BlogMonthQuickLaunch)base.WebPartDefault;
			}
		}

		// Token: 0x0601C298 RID: 115352 RVA: 0x00998A6C File Offset: 0x00996C6C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			try
			{
				try
				{
					if (!string.IsNullOrEmpty(this.ListName))
					{
						this.m_postList = base.Web.Lists.ItemByInternalName(this.ListName, true);
					}
					else
					{
						this.m_postList = base.Web.Lists[CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "PostsListTitle", new object[0])];
					}
				}
				catch
				{
					foreach (object obj in base.Web.Lists)
					{
						SPList splist = (SPList)obj;
						if (splist.BaseTemplate == SPListTemplateType.Posts)
						{
							this.m_postList = splist;
							break;
						}
					}
				}
				if (this.m_postList != null)
				{
					this.m_bHideWebPart = !this.m_postList.DoesUserHavePermissionsForUI(SPBasePermissions.ViewListItems);
				}
			}
			catch (ArgumentException ex)
			{
				this.m_bHideWebPart = false;
				ULS.SendTraceTag(3441093U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "BlogMonthQuickLaunch.OnInit: Could not find posts list: {0}", new object[] { ex });
			}
		}

		// Token: 0x0601C299 RID: 115353 RVA: 0x00998BAC File Offset: 0x00996DAC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
		}

		// Token: 0x0601C29A RID: 115354 RVA: 0x00998BB5 File Offset: 0x00996DB5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!this.m_bHideWebPart)
			{
				this.Visible = true;
				this.Hidden = false;
				return;
			}
			if (base.IsStandalone)
			{
				this.Visible = false;
				return;
			}
			this.Hidden = true;
		}

		// Token: 0x0601C29B RID: 115355 RVA: 0x00998BEC File Offset: 0x00996DEC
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
				this.GetLocalSettings();
				this.m_dateOptions = new DateOptions(this.m_lcid.ToString(CultureInfo.InvariantCulture), this.m_calendar, this.m_ww, this.m_fdow.ToString(CultureInfo.InvariantCulture), this.m_hj.ToString(CultureInfo.InvariantCulture), this.m_timeZone.ToString(), null);
				this.InitLocalMonthInfo();
				this.SetMonthInfo();
				if (base.Web.UIVersion >= 15)
				{
					writer.Write("<div class=\"ms-core-listMenu-verticalBox ms-noList\">");
					writer.Write("<ul class=\"root ms-core-listMenu-root static\"><li>");
					writer.AddAttribute("href", this.PreprocessUrl(this.archiveUrl));
					writer.AddAttribute("id", "monthlyarchiveviewtitle");
					writer.AddAttribute("class", "ms-core-listMenu-item ms-blog-quickLinksTitle");
					writer.RenderBeginTag("a");
					writer.WriteEncodedText(CoreResource.GetString(Thread.CurrentThread.CurrentUICulture, ResourceGroup.WebPartPage, "blog_prevmonths_title", new object[0]));
					writer.RenderEndTag();
					writer.Write("<ul class=\"static\">");
				}
				else
				{
					writer.Write("<div class=\"s4-ql menu vertical\">");
					writer.Write("<ul class=\"root static\">");
					writer.Write("<li class=\"static\">");
					writer.AddAttribute("href", string.Concat(new string[]
					{
						text,
						CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder", new object[0]),
						"/",
						CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder", new object[0]),
						"/Monthlyarchive.aspx?"
					}));
					writer.AddAttribute("id", "monthlyarchiveviewtitle");
					writer.AddAttribute("class", "static menu-item");
					writer.RenderBeginTag("a");
					writer.Write("<span class=\"additional-background\"><span class=\"menu-item-text\">");
					writer.WriteEncodedText(CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blog_prevmonths_title", new object[0]));
					writer.Write("</span></span>");
					writer.RenderEndTag();
					writer.Write("<ul class=\"static\" style=\"margin: 0px; width: 145px;\">");
				}
				for (int i = 0; i < this.m_iNumMonths; i++)
				{
					writer.Write("<li class=\"static\">");
					string text2 = this.ConstructDateUrl(this.dateUrl, i);
					writer.AddAttribute("href", text2);
					writer.AddAttribute("id", this.m_arrLocalMonthInfo[i].StartDateUtc);
					if (base.Web.UIVersion >= 15)
					{
						writer.AddAttribute("class", "ms-core-listMenu-item ms-blog-quickLinksEntry");
					}
					else
					{
						writer.AddAttribute("class", "static menu-item");
					}
					writer.RenderBeginTag("a");
					writer.WriteEncodedText(this.m_arrLocalMonthInfo[i].LocalMonthName);
					writer.RenderEndTag();
					writer.Write("</li>");
				}
				if (base.Web.UIVersion >= 15)
				{
					writer.Write("<li class=\"static\">");
				}
				else
				{
					writer.Write("</ul>");
					writer.Write("</li>");
					writer.Write("</ul>");
				}
				writer.AddAttribute("href", this.PreprocessUrl(this.archiveUrl));
				writer.AddAttribute("id", "monthlyarchiveview");
				if (base.Web.UIVersion >= 15)
				{
					writer.AddAttribute("class", "static ms-core-listMenu-item ms-commandLink ms-blog-quickLinksEntry");
				}
				else
				{
					writer.AddAttribute("class", "static menu-item ms-blog-addnew");
				}
				writer.RenderBeginTag("a");
				if (base.Web.UIVersion >= 15)
				{
					writer.Write(CoreResource.GetString(Thread.CurrentThread.CurrentUICulture, ResourceGroup.WebPartPage, "blog_month_archive_v15", new object[0]));
				}
				else
				{
					writer.Write("<span class=\"additional-background\"><span class=\"menu-item-text\">");
					writer.Write(CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blog_month_archive", new object[0]));
					writer.Write("</span></span>");
				}
				writer.RenderEndTag();
				if (base.Web.UIVersion >= 15)
				{
					writer.Write("</li></ul></li></ul>");
				}
				writer.Write("</div>");
			}
		}

		// Token: 0x0601C29C RID: 115356 RVA: 0x00999028 File Offset: 0x00997228
		protected void GetLocalSettings()
		{
			SPContext context = SPContext.GetContext(this.Context);
			this.m_fdow = (int)context.RegionalSettings.FirstDayOfWeek;
			this.m_lcid = (int)context.RegionalSettings.LocaleId;
			this.m_calendar = (SPCalendarType)context.RegionalSettings.CalendarType;
			this.m_hj = (int)context.RegionalSettings.AdjustHijriDays;
			this.m_firstWeekOfYear = context.RegionalSettings.FirstWeekOfYear;
			this.m_ww = SPUtility.BitsToString(context.RegionalSettings.WorkDays, 7);
			this.m_showWeekNumber = context.RegionalSettings.ShowWeeks;
			this.m_timeZone = SPUtility.GetTimeSpanFromTimeZone(context.RegionalSettings.TimeZone);
		}

		// Token: 0x0601C29D RID: 115357 RVA: 0x009990D4 File Offset: 0x009972D4
		protected void InitLocalMonthInfo()
		{
			this.m_arrLocalMonthInfo = new LocalMonthInfo[this.m_iNumMonths];
			for (int i = 0; i < this.m_iNumMonths; i++)
			{
				this.m_arrLocalMonthInfo[i] = new LocalMonthInfo();
			}
		}

		// Token: 0x0601C29E RID: 115358 RVA: 0x00999110 File Offset: 0x00997310
		protected virtual void SetMonthInfo()
		{
			SimpleDate selectedDate = this.m_dateOptions.SelectedDate;
			SimpleDate simpleDate = selectedDate;
			SPContext context = SPContext.GetContext(this.Context);
			DateTime utcNow = DateTime.UtcNow;
			SimpleDate simpleDate2 = selectedDate;
			if (this.m_postList != null)
			{
				DateTime dateTime = this.m_postList.Created;
				dateTime = context.RegionalSettings.TimeZone.UTCToLocalTime(dateTime);
				simpleDate2 = new SimpleDate(dateTime.Year, dateTime.Month, dateTime.Day);
				int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate2, this.m_dateOptions.HijriAdjustment);
				SPIntlCal.JulianDayToLocal(this.m_dateOptions.CalendarType, num, ref simpleDate2);
			}
			int num2 = 0;
			int num3 = 0;
			while (num3 < this.m_iNumMonths && (simpleDate2.Year < selectedDate.Year || (simpleDate2.Year == selectedDate.Year && simpleDate2.Month <= selectedDate.Month)))
			{
				num2++;
				int num5;
				try
				{
					int num4 = SPIntlCal.DaysInLocalMonth(this.m_dateOptions.CalendarType, ref selectedDate);
					if (selectedDate.Day > num4)
					{
						selectedDate.Day = 1;
					}
					int num = SPIntlCal.LocalToJulianDay(this.m_dateOptions.CalendarType, ref selectedDate);
					num5 = SPIntlCal.MonthsInLocalYear(this.m_dateOptions.CalendarType, ref selectedDate);
				}
				catch (ArgumentException ex)
				{
					ULS.SendTraceTag(3441094U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "SetMonthInfo. Failed to get local date/time. {0}", new object[] { ex });
					throw new SPException(CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blog_month_quick_launch_error", new object[0]), ex);
				}
				if (num3 == 0)
				{
					selectedDate.Day = 1;
				}
				simpleDate.Year = selectedDate.Year;
				simpleDate.Month = selectedDate.Month;
				simpleDate.Day = 1;
				if (simpleDate.Month >= num5)
				{
					simpleDate.Year++;
					simpleDate.Month = 1;
				}
				else
				{
					simpleDate.Month++;
				}
				SimpleDate simpleDate3 = selectedDate;
				SimpleDate simpleDate4 = simpleDate;
				if (1 != context.RegionalSettings.CalendarType)
				{
					int num = SPIntlCal.LocalToJulianDay(this.m_dateOptions.CalendarType, ref selectedDate, this.m_dateOptions.HijriAdjustment);
					SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, num, ref simpleDate3);
					num = SPIntlCal.LocalToJulianDay(this.m_dateOptions.CalendarType, ref simpleDate, this.m_dateOptions.HijriAdjustment);
					SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, num, ref simpleDate4);
				}
				DateTime dateTime2 = new DateTime(simpleDate3.Year, simpleDate3.Month, simpleDate3.Day, 0, 0, 0, new GregorianCalendar());
				DateTime dateTime3 = context.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime2);
				this.m_arrLocalMonthInfo[num3].StartDateUtc = SPUtility.CreateISO8601DateTimeFromSystemDateTime(dateTime3);
				dateTime2 = new DateTime(simpleDate4.Year, simpleDate4.Month, simpleDate4.Day, 0, 0, 0, new GregorianCalendar());
				dateTime3 = context.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime2);
				if (num3 == 0 && DateTime.Compare(utcNow, dateTime3) <= 0)
				{
					dateTime3 = utcNow;
				}
				this.m_arrLocalMonthInfo[num3].EndDateUtc = SPUtility.CreateISO8601DateTimeFromSystemDateTime(dateTime3);
				if (num3 == 0 || this.m_bYearChanged)
				{
					this.m_MonthNames = this.m_dateOptions.GetMonthNames(selectedDate);
				}
				if (selectedDate.Month <= this.m_MonthNames.Length)
				{
					this.m_arrLocalMonthInfo[num3].LocalMonthName = this.m_MonthNames[selectedDate.Month - 1];
				}
				this.m_arrLocalMonthInfo[num3].LocalMonthNumber = selectedDate.Month;
				this.m_arrLocalMonthInfo[num3].LocalYearName = this.m_dateOptions.GetYearString(selectedDate);
				this.m_arrLocalMonthInfo[num3].LocalYearNumber = selectedDate.Year;
				this.m_arrLocalMonthInfo[num3].LocalMonthYearString = this.m_dateOptions.GetMonthYearString(selectedDate);
				if (selectedDate.Month > 1)
				{
					this.m_bYearChanged = false;
					selectedDate.Day = 1;
					selectedDate.Month--;
				}
				else
				{
					this.m_bYearChanged = true;
					selectedDate.Day = 1;
					selectedDate.Month = 1;
					selectedDate.Year--;
					num5 = SPIntlCal.MonthsInLocalYear(this.m_dateOptions.CalendarType, ref selectedDate);
					selectedDate.Month = num5;
				}
				num3++;
			}
			if (this.m_iNumMonths > num2)
			{
				this.m_iNumMonths = num2;
			}
		}

		// Token: 0x0601C29F RID: 115359 RVA: 0x009996F0 File Offset: 0x009978F0
		internal string ConstructDateUrl(string urlToBuild, int monthInfoIndex)
		{
			if (string.IsNullOrEmpty(urlToBuild))
			{
				return urlToBuild;
			}
			urlToBuild = this.PreprocessUrl(urlToBuild);
			return BlogMonthQuickLaunch.TokenReplaceRegex.Replace(urlToBuild.Trim(), delegate(Match match)
			{
				string value = match.Groups[1].Value;
				string text = string.Empty;
				string text2;
				switch (text2 = value)
				{
				case "StartDateTime":
					text = this.m_arrLocalMonthInfo[monthInfoIndex].StartDateUtc;
					goto IL_0179;
				case "EndDateTime":
					text = this.m_arrLocalMonthInfo[monthInfoIndex].EndDateUtc;
					goto IL_0179;
				case "LMY":
					text = this.m_arrLocalMonthInfo[monthInfoIndex].LocalMonthYearString;
					goto IL_0179;
				case "Name":
					text = this.m_arrLocalMonthInfo[monthInfoIndex].LocalMonthName;
					goto IL_0179;
				case "Year":
					text = this.m_arrLocalMonthInfo[monthInfoIndex].LocalYearNumber.ToString(CultureInfo.InvariantCulture);
					goto IL_0179;
				case "Month":
					text = this.m_arrLocalMonthInfo[monthInfoIndex].LocalMonthNumber.ToString(CultureInfo.InvariantCulture);
					goto IL_0179;
				}
				text = string.Empty;
				IL_0179:
				return SPHttpUtility.UrlKeyValueEncode(text);
			});
		}

		// Token: 0x0601C2A0 RID: 115360 RVA: 0x00999742 File Offset: 0x00997942
		private string PreprocessUrl(string urlToProcess)
		{
			if (!urlToProcess.StartsWith("http:", StringComparison.OrdinalIgnoreCase) && !urlToProcess.StartsWith("https:", StringComparison.OrdinalIgnoreCase))
			{
				urlToProcess = SPUrlUtility.CombineUrl(SPContext.Current.Web.Url, urlToProcess);
			}
			return urlToProcess;
		}

		// Token: 0x040177A2 RID: 96162
		protected bool m_bHideWebPart;

		// Token: 0x040177A3 RID: 96163
		protected SPList m_postList;

		// Token: 0x040177A4 RID: 96164
		protected int m_iNumMonths = 4;

		// Token: 0x040177A5 RID: 96165
		protected DateOptions m_dateOptions;

		// Token: 0x040177A6 RID: 96166
		protected string[] m_MonthNames;

		// Token: 0x040177A7 RID: 96167
		protected bool m_bYearChanged;

		// Token: 0x040177A8 RID: 96168
		internal LocalMonthInfo[] m_arrLocalMonthInfo;

		// Token: 0x040177A9 RID: 96169
		protected int m_lcid = 1033;

		// Token: 0x040177AA RID: 96170
		protected TimeSpan m_timeZone = TimeSpan.MinValue;

		// Token: 0x040177AB RID: 96171
		protected SPCalendarType m_calendar = SPCalendarType.Gregorian;

		// Token: 0x040177AC RID: 96172
		protected string m_ww = "0111110";

		// Token: 0x040177AD RID: 96173
		protected int m_fdow;

		// Token: 0x040177AE RID: 96174
		protected int m_hj;

		// Token: 0x040177AF RID: 96175
		protected short m_firstWeekOfYear;

		// Token: 0x040177B0 RID: 96176
		protected int m_tdym = -1;

		// Token: 0x040177B1 RID: 96177
		protected bool m_showWeekNumber;

		// Token: 0x040177B2 RID: 96178
		private int viewId;

		// Token: 0x040177B3 RID: 96179
		private SPViewFlags viewFlags;

		// Token: 0x040177B4 RID: 96180
		private PAGETYPE pageType = PAGETYPE.PAGE_INVALID;

		// Token: 0x040177B5 RID: 96181
		private string listName = "";

		// Token: 0x040177B6 RID: 96182
		private Guid listId = Guid.Empty;

		// Token: 0x040177B7 RID: 96183
		private string dateUrl = string.Empty;

		// Token: 0x040177B8 RID: 96184
		private string archiveUrl = string.Empty;

		// Token: 0x040177B9 RID: 96185
		protected int m_langid = Thread.CurrentThread.CurrentUICulture.LCID;

		// Token: 0x040177BA RID: 96186
		internal static readonly Regex TokenReplaceRegex = new Regex("\\{([^\\{]*)\\}", RegexOptions.Compiled);
	}
}
