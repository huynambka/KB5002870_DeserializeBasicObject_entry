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

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/ContentEditor")]
public class BlogMonthQuickLaunch : WebPart, IListWebPart
{
	protected bool m_bHideWebPart;

	protected SPList m_postList;

	protected int m_iNumMonths = 4;

	protected DateOptions m_dateOptions;

	protected string[] m_MonthNames;

	protected bool m_bYearChanged;

	internal LocalMonthInfo[] m_arrLocalMonthInfo;

	protected int m_lcid = 1033;

	protected TimeSpan m_timeZone = TimeSpan.MinValue;

	protected SPCalendarType m_calendar = SPCalendarType.Gregorian;

	protected string m_ww = "0111110";

	protected int m_fdow;

	protected int m_hj;

	protected short m_firstWeekOfYear;

	protected int m_tdym = -1;

	protected bool m_showWeekNumber;

	private int viewId;

	private SPViewFlags viewFlags;

	private PAGETYPE pageType = PAGETYPE.PAGE_INVALID;

	private string listName = "";

	private Guid listId = Guid.Empty;

	private string dateUrl = string.Empty;

	private string archiveUrl = string.Empty;

	protected int m_langid = Thread.CurrentThread.CurrentUICulture.LCID;

	internal static readonly Regex TokenReplaceRegex = new Regex("\\{([^\\{]*)\\}", RegexOptions.Compiled);

	[Browsable(false)]
	[DefaultValue(0)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.None)]
	int IListWebPart.ViewId
	{
		get
		{
			return viewId;
		}
		set
		{
			viewId = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(0)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.None)]
	SPViewFlags IListWebPart.ViewFlags
	{
		get
		{
			return viewFlags;
		}
		set
		{
			viewFlags = value;
		}
	}

	[Browsable(false)]
	[DefaultValue(PAGETYPE.PAGE_INVALID)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.None)]
	PAGETYPE IListWebPart.PageType
	{
		get
		{
			return pageType;
		}
		set
		{
			pageType = value;
		}
	}

	[Browsable(false)]
	[WebPartStorage(Storage.None)]
	Guid IListWebPart.ListId
	{
		get
		{
			return listId;
		}
		set
		{
			if (value == Guid.Empty)
			{
				listId = Guid.Empty;
				listName = string.Empty;
			}
			else
			{
				listId = value;
				listName = value.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				SPContext.Current?.ItemFromPage.Add(new SPDemotedFieldKey("PostList"), listName);
			}
		}
	}

	[Browsable(false)]
	[DefaultValue("")]
	[WebPartStorage(Storage.Shared)]
	public string ListName
	{
		get
		{
			return Utility.GetMemberString(listName);
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				listName = string.Empty;
				listId = Guid.Empty;
				return;
			}
			Guid guid = Guid.Empty;
			if (!SPUtility.TryParseGuid(value, out guid))
			{
				ULS.SendTraceTag(3441092u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "BlogMonthQuickLaunch.ListName: Could not parse guid: {0}; {1}", value, SPResource.GetString("ListIdMustBeValidGuidFormat"));
				throw new SPException(SPResource.GetString("ListIdMustBeValidGuidFormat"));
			}
			listId = guid;
			listName = guid.ToString("B").ToUpper(CultureInfo.InvariantCulture);
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string DateUrl
	{
		get
		{
			if (string.IsNullOrEmpty(dateUrl))
			{
				dateUrl = ((base.Web == null) ? string.Empty : (CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder") + "/" + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder") + "/Date.aspx?StartDateTime={StartDateTime}&EndDateTime={EndDateTime}&LMY={LMY}"));
			}
			return dateUrl;
		}
		set
		{
			dateUrl = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string ArchiveUrl
	{
		get
		{
			if (string.IsNullOrEmpty(archiveUrl))
			{
				archiveUrl = ((base.Web == null) ? string.Empty : (CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder") + "/" + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder") + "/Monthlyarchive.aspx?"));
			}
			return archiveUrl;
		}
		set
		{
			archiveUrl = value;
		}
	}

	internal new BlogMonthQuickLaunch WebPartDefault => (BlogMonthQuickLaunch)base.WebPartDefault;

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public BlogMonthQuickLaunch()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		try
		{
			try
			{
				if (!string.IsNullOrEmpty(ListName))
				{
					m_postList = base.Web.Lists.ItemByInternalName(ListName, bThrowException: true);
				}
				else
				{
					m_postList = base.Web.Lists[CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "PostsListTitle")];
				}
			}
			catch
			{
				foreach (SPList list in base.Web.Lists)
				{
					if (list.BaseTemplate == SPListTemplateType.Posts)
					{
						m_postList = list;
						break;
					}
				}
			}
			if (m_postList != null)
			{
				m_bHideWebPart = !m_postList.DoesUserHavePermissionsForUI(SPBasePermissions.ViewListItems);
			}
		}
		catch (ArgumentException ex)
		{
			m_bHideWebPart = false;
			ULS.SendTraceTag(3441093u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "BlogMonthQuickLaunch.OnInit: Could not find posts list: {0}", ex);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (m_bHideWebPart)
		{
			if (base.IsStandalone)
			{
				Visible = false;
			}
			else
			{
				Hidden = true;
			}
		}
		else
		{
			Visible = true;
			Hidden = false;
		}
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
		InitLocalMonthInfo();
		SetMonthInfo();
		if (base.Web.UIVersion >= 15)
		{
			writer.Write("<div class=\"ms-core-listMenu-verticalBox ms-noList\">");
			writer.Write("<ul class=\"root ms-core-listMenu-root static\"><li>");
			writer.AddAttribute("href", PreprocessUrl(archiveUrl));
			writer.AddAttribute("id", "monthlyarchiveviewtitle");
			writer.AddAttribute("class", "ms-core-listMenu-item ms-blog-quickLinksTitle");
			writer.RenderBeginTag("a");
			writer.WriteEncodedText(CoreResource.GetString(Thread.CurrentThread.CurrentUICulture, ResourceGroup.WebPartPage, "blog_prevmonths_title"));
			writer.RenderEndTag();
			writer.Write("<ul class=\"static\">");
		}
		else
		{
			writer.Write("<div class=\"s4-ql menu vertical\">");
			writer.Write("<ul class=\"root static\">");
			writer.Write("<li class=\"static\">");
			writer.AddAttribute("href", text + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "lists_Folder") + "/" + CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blogpost_Folder") + "/Monthlyarchive.aspx?");
			writer.AddAttribute("id", "monthlyarchiveviewtitle");
			writer.AddAttribute("class", "static menu-item");
			writer.RenderBeginTag("a");
			writer.Write("<span class=\"additional-background\"><span class=\"menu-item-text\">");
			writer.WriteEncodedText(CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blog_prevmonths_title"));
			writer.Write("</span></span>");
			writer.RenderEndTag();
			writer.Write("<ul class=\"static\" style=\"margin: 0px; width: 145px;\">");
		}
		for (int i = 0; i < m_iNumMonths; i++)
		{
			writer.Write("<li class=\"static\">");
			string value = ConstructDateUrl(dateUrl, i);
			writer.AddAttribute("href", value);
			writer.AddAttribute("id", m_arrLocalMonthInfo[i].StartDateUtc);
			if (base.Web.UIVersion >= 15)
			{
				writer.AddAttribute("class", "ms-core-listMenu-item ms-blog-quickLinksEntry");
			}
			else
			{
				writer.AddAttribute("class", "static menu-item");
			}
			writer.RenderBeginTag("a");
			writer.WriteEncodedText(m_arrLocalMonthInfo[i].LocalMonthName);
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
		writer.AddAttribute("href", PreprocessUrl(archiveUrl));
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
			writer.Write(CoreResource.GetString(Thread.CurrentThread.CurrentUICulture, ResourceGroup.WebPartPage, "blog_month_archive_v15"));
		}
		else
		{
			writer.Write("<span class=\"additional-background\"><span class=\"menu-item-text\">");
			writer.Write(CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blog_month_archive"));
			writer.Write("</span></span>");
		}
		writer.RenderEndTag();
		if (base.Web.UIVersion >= 15)
		{
			writer.Write("</li></ul></li></ul>");
		}
		writer.Write("</div>");
	}

	protected void GetLocalSettings()
	{
		SPContext context = SPContext.GetContext(Context);
		m_fdow = (int)context.RegionalSettings.FirstDayOfWeek;
		m_lcid = (int)context.RegionalSettings.LocaleId;
		m_calendar = (SPCalendarType)context.RegionalSettings.CalendarType;
		m_hj = context.RegionalSettings.AdjustHijriDays;
		m_firstWeekOfYear = context.RegionalSettings.FirstWeekOfYear;
		m_ww = SPUtility.BitsToString(context.RegionalSettings.WorkDays, 7);
		m_showWeekNumber = context.RegionalSettings.ShowWeeks;
		m_timeZone = SPUtility.GetTimeSpanFromTimeZone(context.RegionalSettings.TimeZone);
	}

	protected void InitLocalMonthInfo()
	{
		m_arrLocalMonthInfo = new LocalMonthInfo[m_iNumMonths];
		for (int i = 0; i < m_iNumMonths; i++)
		{
			m_arrLocalMonthInfo[i] = new LocalMonthInfo();
		}
	}

	protected virtual void SetMonthInfo()
	{
		SimpleDate di = m_dateOptions.SelectedDate;
		SimpleDate di2 = di;
		SPContext context = SPContext.GetContext(Context);
		DateTime utcNow = DateTime.UtcNow;
		SimpleDate di3 = di;
		if (m_postList != null)
		{
			DateTime created = m_postList.Created;
			created = context.RegionalSettings.TimeZone.UTCToLocalTime(created);
			di3 = new SimpleDate(created.Year, created.Month, created.Day);
			int jDay = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref di3, m_dateOptions.HijriAdjustment);
			SPIntlCal.JulianDayToLocal(m_dateOptions.CalendarType, jDay, ref di3);
		}
		int num = 0;
		for (int i = 0; i < m_iNumMonths; i++)
		{
			if (di3.Year >= di.Year && (di3.Year != di.Year || di3.Month > di.Month))
			{
				break;
			}
			num++;
			int num3;
			try
			{
				int num2 = SPIntlCal.DaysInLocalMonth(m_dateOptions.CalendarType, ref di);
				if (di.Day > num2)
				{
					di.Day = 1;
				}
				int jDay = SPIntlCal.LocalToJulianDay(m_dateOptions.CalendarType, ref di);
				num3 = SPIntlCal.MonthsInLocalYear(m_dateOptions.CalendarType, ref di);
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(3441094u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "SetMonthInfo. Failed to get local date/time. {0}", ex);
				throw new SPException(CoreResource.GetString(base.Web.UICulture, ResourceGroup.WebPartPage, "blog_month_quick_launch_error"), ex);
			}
			if (i == 0)
			{
				di.Day = 1;
			}
			di2.Year = di.Year;
			di2.Month = di.Month;
			di2.Day = 1;
			if (di2.Month >= num3)
			{
				di2.Year++;
				di2.Month = 1;
			}
			else
			{
				di2.Month++;
			}
			SimpleDate di4 = di;
			SimpleDate di5 = di2;
			if (1 != context.RegionalSettings.CalendarType)
			{
				int jDay = SPIntlCal.LocalToJulianDay(m_dateOptions.CalendarType, ref di, m_dateOptions.HijriAdjustment);
				SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, jDay, ref di4);
				jDay = SPIntlCal.LocalToJulianDay(m_dateOptions.CalendarType, ref di2, m_dateOptions.HijriAdjustment);
				SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, jDay, ref di5);
			}
			DateTime date = new DateTime(di4.Year, di4.Month, di4.Day, 0, 0, 0, new GregorianCalendar());
			DateTime dtValue = context.RegionalSettings.TimeZone.LocalTimeToUTC(date);
			m_arrLocalMonthInfo[i].StartDateUtc = SPUtility.CreateISO8601DateTimeFromSystemDateTime(dtValue);
			date = new DateTime(di5.Year, di5.Month, di5.Day, 0, 0, 0, new GregorianCalendar());
			dtValue = context.RegionalSettings.TimeZone.LocalTimeToUTC(date);
			if (i == 0 && DateTime.Compare(utcNow, dtValue) <= 0)
			{
				dtValue = utcNow;
			}
			m_arrLocalMonthInfo[i].EndDateUtc = SPUtility.CreateISO8601DateTimeFromSystemDateTime(dtValue);
			if (i == 0 || m_bYearChanged)
			{
				m_MonthNames = m_dateOptions.GetMonthNames(di);
			}
			if (di.Month <= m_MonthNames.Length)
			{
				m_arrLocalMonthInfo[i].LocalMonthName = m_MonthNames[di.Month - 1];
			}
			m_arrLocalMonthInfo[i].LocalMonthNumber = di.Month;
			m_arrLocalMonthInfo[i].LocalYearName = m_dateOptions.GetYearString(di);
			m_arrLocalMonthInfo[i].LocalYearNumber = di.Year;
			m_arrLocalMonthInfo[i].LocalMonthYearString = m_dateOptions.GetMonthYearString(di);
			if (di.Month > 1)
			{
				m_bYearChanged = false;
				di.Day = 1;
				di.Month--;
				continue;
			}
			m_bYearChanged = true;
			di.Day = 1;
			di.Month = 1;
			di.Year--;
			num3 = SPIntlCal.MonthsInLocalYear(m_dateOptions.CalendarType, ref di);
			di.Month = num3;
		}
		if (m_iNumMonths > num)
		{
			m_iNumMonths = num;
		}
	}

	internal string ConstructDateUrl(string urlToBuild, int monthInfoIndex)
	{
		if (string.IsNullOrEmpty(urlToBuild))
		{
			return urlToBuild;
		}
		urlToBuild = PreprocessUrl(urlToBuild);
		return TokenReplaceRegex.Replace(urlToBuild.Trim(), delegate(Match match)
		{
			string value = match.Groups[1].Value;
			string empty = string.Empty;
			return SPHttpUtility.UrlKeyValueEncode(value switch
			{
				"StartDateTime" => m_arrLocalMonthInfo[monthInfoIndex].StartDateUtc, 
				"EndDateTime" => m_arrLocalMonthInfo[monthInfoIndex].EndDateUtc, 
				"LMY" => m_arrLocalMonthInfo[monthInfoIndex].LocalMonthYearString, 
				"Name" => m_arrLocalMonthInfo[monthInfoIndex].LocalMonthName, 
				"Year" => m_arrLocalMonthInfo[monthInfoIndex].LocalYearNumber.ToString(CultureInfo.InvariantCulture), 
				"Month" => m_arrLocalMonthInfo[monthInfoIndex].LocalMonthNumber.ToString(CultureInfo.InvariantCulture), 
				_ => string.Empty, 
			});
		});
	}

	private string PreprocessUrl(string urlToProcess)
	{
		if (!urlToProcess.StartsWith("http:", StringComparison.OrdinalIgnoreCase) && !urlToProcess.StartsWith("https:", StringComparison.OrdinalIgnoreCase))
		{
			urlToProcess = SPUrlUtility.CombineUrl(SPContext.Current.Web.Url, urlToProcess);
		}
		return urlToProcess;
	}
}
