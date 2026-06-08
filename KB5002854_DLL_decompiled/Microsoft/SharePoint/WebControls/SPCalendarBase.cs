using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPCalendarBase : DataBoundControl, IDesignTimeHtmlProvider
{
	protected enum SPCellBorder
	{
		BottomFormat,
		TopFormat,
		SidesFormat
	}

	protected new enum ItemType
	{
		Item,
		AllDay,
		MultiDays
	}

	private const string m_strCssFileName = "calendar.css";

	protected const string m_tr = "<tr>\r";

	protected const string m_trend = "</tr>\r";

	protected const string m_tableend = "</table>\r";

	protected const string m_tdend = "</td>\r";

	protected const string m_td = "<td>\r";

	protected const string m_tableOpen = "<table width=\"100%\" class=\"ms-cal-gempty\" cellpadding=\"0\" cellspacing=\"0\" summary=\"{0}\">\r";

	protected const string m_tableClose = "</table>\r";

	protected const string m_trTableBegin = "<tr><td><table width=\"100%\" class=\"ms-cal-empty\" cellpadding=\"0\" cellspacing=\"0\">\r";

	protected const string m_trTableEnd = "</table></td></tr>\r";

	protected const string m_colspanFormat = " colspan=\"{0}\" ";

	protected const string m_rowspanFormat = " rowspan=\"{0}\" ";

	protected const string m_prevnextformat = " <td class=\"{0}\" style=\"cursor:hand;\" onmouseover=\"HighlightText(this, 'red');\" onmouseout=\"HighlightText(this, '');\" >{1}</td>\r";

	protected const string m_prevnextLinkformat = " <a class=\"{0}\" TARGET=\"_self\"  onclick=\"{1}\"><B>{2}</B></a>";

	protected const string m_monthformat = " <td class=\"{0}\" colspan=\"6\"><span nowrap=\"nowrap\">{1}</span></td>\r";

	protected const string m_monthrowformat = "<tr>\r{0}{1}{2}</tr>\r";

	protected const string m_movedateformat = "javascript:MoveToDate('{0}');";

	protected const string m_weekHeaderFormat = "<tr height=\"20\">\r";

	private const string m_dlFormatTable = "<table cellpadding=\"2\" cellspacing=\"0\" width=\"100%\" border=\"1\">";

	private const string m_dlFormatHeaderTD = "<td class=\"{0}\" colspan=\"5\"><span nowrap=\"nowrap\">{1}</span></td>";

	private const string m_dlFormatDayNameTD = "<td class=\"{0}\" height=\"20\" width=\"14%\">&#160;{1}&#160;</td>";

	private const string m_dlFormatDayTD = "<td class=\"{0}\" height=\"80\" width=\"14%\" {1}>&#160;<b>{2}</b>&#160;<br/>";

	private const string m_dlFormatNoDay = " <td  class=\"{0}\" height=\"80\" width=\"14%\" {1}>&#160;</td>\r";

	private ITemplate m_ItemTemplate;

	private string m_ItemTemplateName = "CalendarViewItemTemplate";

	private ITemplate m_ItemAllDayTemplate;

	private string m_ItemAllDayTemplateName = "CalendarViewItemTemplate";

	private ITemplate m_ItemMultiDayTemplate;

	private string m_ItemMultiDayTemplateName = "CalendarViewItemTemplate";

	private string m_newFormUrl;

	private string m_editFormUrl;

	private string m_displayFormUrl;

	private string m_formDialogUrl;

	private IEnumerable m_dataSet;

	private bool m_bShowNonMonthData = true;

	private bool m_bNeedDirection;

	protected HtmlTextWriter m_writer;

	private string m_viewGuid;

	private int m_lcid = 1033;

	private bool m_bLcidInit;

	private SPCalendarType m_calendar;

	private bool m_bCalendarInit;

	private SPCalendarType m_alternatecalendar;

	private bool m_bAlternateCalendarInit;

	private string m_workweek = "0111110";

	private bool m_bWorkWeekInit;

	private int m_firstDayOfWeek;

	private bool m_bFirstDayOfWeekInit;

	private TimeSpan m_timeZoneSpan;

	private bool m_bTimeSpanInit;

	private bool m_bTime24;

	private bool m_bTime24Init;

	private short m_workDayStartHour = 8;

	private bool m_bworkDayStartHourInit;

	private short m_workDayEndHour = 17;

	private bool m_bworkDayEndHourInit;

	private int m_HijriAdjustment;

	private bool m_bHijriAdjustmentInit;

	private bool m_DownLevelRendering;

	private string m_strUserSelectedDate;

	private bool m_bUserSelectedDateInit;

	internal ArrayList MultiDaysItems = new ArrayList();

	internal ArrayList AllDayItems = new ArrayList();

	internal ArrayList DayItems = new ArrayList();

	private bool m_bInit;

	protected Array m_ChannelGrid;

	protected DateOptions m_DateOptions;

	protected int m_totalDays;

	protected SimpleDate m_Today;

	protected SimpleDate m_SelectedDate;

	protected SimpleDate m_startDate;

	protected SimpleDate m_endDate;

	protected int m_preDays;

	protected int m_jdayStart;

	protected int m_jdayEnd;

	internal string[] m_FullDayNames;

	protected string[] m_DayNames;

	protected string[] m_ShortDayNames;

	protected string m_nonWorkBGColor = "#D3DDBF";

	protected string m_nonMonthBGColor = "#e6e6e6";

	protected int m_MonthDays;

	private bool m_bShowNotThisMonthDays = true;

	protected string m_selectedDayBorderColor = "#FFD275";

	protected string m_selectedDayBorderSize = "2pt";

	private string m_cssClassDay = "ms-caldown";

	private string m_cssClassSelectedDay = "ms-selecteddaydown";

	private string m_cssClassNonMonthDay = "ms-nonmonthdown";

	private string m_cssClassNonWorkDay = "ms-noworkdaydown";

	private string m_cssClassNonWorkNonMonthDay = "ms-nonmonthnoworkdaydown";

	private string m_cssClassWeekDayName = "ms-caldowdown";

	private string m_cssClassMonthName = "ms-calhead";

	private string m_cssClassPrevNextNavigation = "ms-nextprev";

	protected string m_prevNavHtml = "<";

	protected string m_nextNavHtml = ">";

	protected string m_styleHeader = "ms-calhead";

	private string m_dlStyleDOW = "ms-calDOWDown";

	protected IList MultiDaysItemList => MultiDaysItems;

	protected IList AllDayItemList => AllDayItems;

	protected IList DayItemList => DayItems;

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(SPCalendarItemContainer))]
	public virtual ITemplate ItemTemplate
	{
		get
		{
			return m_ItemTemplate;
		}
		set
		{
			m_ItemTemplate = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("CalendarViewItemTemplate")]
	[Description("Name for custom ItemTemplate.")]
	public string ItemTemplateName
	{
		get
		{
			return m_ItemTemplateName;
		}
		set
		{
			m_ItemTemplateName = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(SPCalendarItemContainer))]
	public virtual ITemplate ItemAllDayTemplate
	{
		get
		{
			return m_ItemAllDayTemplate;
		}
		set
		{
			m_ItemAllDayTemplate = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("CalendarViewItemTemplate")]
	[Description("Name for custom AllDay ItemTemplate.")]
	public string ItemAllDayTemplateName
	{
		get
		{
			return m_ItemAllDayTemplateName;
		}
		set
		{
			m_ItemAllDayTemplateName = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(SPCalendarItemContainer))]
	public virtual ITemplate ItemMultiDayTemplate
	{
		get
		{
			return m_ItemMultiDayTemplate;
		}
		set
		{
			m_ItemMultiDayTemplate = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("CalendarViewItemTemplate")]
	[Description("Name for custom MultiDay ItemTemplate.")]
	public string ItemMultiDayTemplateName
	{
		get
		{
			return m_ItemMultiDayTemplateName;
		}
		set
		{
			m_ItemMultiDayTemplateName = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("DispForm.aspx")]
	[Description("Name for custom Display Form Name.")]
	public string NewItemFormUrl
	{
		get
		{
			return m_newFormUrl;
		}
		set
		{
			m_newFormUrl = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("DispForm.aspx")]
	[Description("Name for custom Display Form Name.")]
	public string EditItemFormUrl
	{
		get
		{
			return m_editFormUrl;
		}
		set
		{
			m_editFormUrl = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("DispForm.aspx")]
	[Description("Name for custom Display Form Name.")]
	public string DisplayItemFormUrl
	{
		get
		{
			return m_displayFormUrl;
		}
		set
		{
			m_displayFormUrl = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("")]
	[Description("Form url for this Calendar.")]
	public string FormDialogUrl
	{
		get
		{
			return m_formDialogUrl;
		}
		set
		{
			m_formDialogUrl = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue(false)]
	[Description("Force rendering for downlevel browsers.")]
	public bool DownLevelRendering
	{
		get
		{
			return m_DownLevelRendering;
		}
		set
		{
			m_DownLevelRendering = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue(null)]
	[Description("View Name as string.")]
	public string ViewName
	{
		get
		{
			return m_viewGuid;
		}
		set
		{
			m_viewGuid = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue(1033)]
	[Description("Locale ID")]
	public int LocaleId
	{
		get
		{
			return m_lcid;
		}
		set
		{
			m_lcid = value;
			m_bLcidInit = true;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("SPCalendarType.None")]
	[Description("SPCalendarType as string. Default is SPCalendarType.None")]
	public SPCalendarType Calendar
	{
		get
		{
			return m_calendar;
		}
		set
		{
			m_calendar = value;
			m_bCalendarInit = true;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("SPCalendarType.None")]
	[Description("SPCalendarType as string. Default is SPCalendarType.None")]
	public SPCalendarType AlternateCalendar
	{
		get
		{
			return m_alternatecalendar;
		}
		set
		{
			m_alternatecalendar = value;
			m_bAlternateCalendarInit = true;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("0111110")]
	[Description("Work week : '0111110'. ")]
	public string WorkWeek
	{
		get
		{
			return m_workweek;
		}
		set
		{
			if (SPUtility.IsValidStringInput("[01]{7}", value))
			{
				m_workweek = value;
				m_bWorkWeekInit = true;
			}
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue(0)]
	[Description("First day of the week : '0'-'6'. ")]
	public int FirstDayOfWeek
	{
		get
		{
			return m_firstDayOfWeek;
		}
		set
		{
			if (value >= 0 && value < 7)
			{
				m_firstDayOfWeek = value;
				m_bFirstDayOfWeekInit = true;
			}
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue(null)]
	[Description("String representation for TimeSpan for current TimeZone. ")]
	public TimeSpan TimeZoneSpan
	{
		get
		{
			return m_timeZoneSpan;
		}
		set
		{
			m_timeZoneSpan = value;
			m_bTimeSpanInit = true;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue(false)]
	[Description("Indicate what format should be used for time lines. ")]
	public bool Time24
	{
		get
		{
			return m_bTime24;
		}
		set
		{
			m_bTime24 = value;
			m_bTime24Init = true;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("8")]
	[Description("Work day start hour :0-23. ")]
	public short WorkDayStartHour
	{
		get
		{
			return m_workDayStartHour;
		}
		set
		{
			if (value <= m_workDayEndHour && value > -1)
			{
				m_workDayStartHour = value;
				m_bworkDayStartHourInit = true;
			}
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("17")]
	[Description("Work day end hour :0-23. ")]
	public short WorkDayEndHour
	{
		get
		{
			return m_workDayEndHour;
		}
		set
		{
			if (m_workDayStartHour <= value && value < 24)
			{
				m_workDayEndHour = value;
				m_bworkDayEndHourInit = true;
			}
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue(null)]
	[Description("DateTime as string for rendering point in Local Time, Langauge and Calendar. ")]
	public string SelectedDate
	{
		set
		{
			m_strUserSelectedDate = value;
			m_bUserSelectedDateInit = true;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("0")]
	public int HijriAdjustment
	{
		get
		{
			return m_HijriAdjustment;
		}
		set
		{
			m_HijriAdjustment = value;
			m_bHijriAdjustmentInit = true;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue(true)]
	[Description("Show All Data.")]
	public bool ShowAllData
	{
		get
		{
			return m_bShowNonMonthData;
		}
		set
		{
			m_bShowNonMonthData = value;
		}
	}

	protected IEnumerable EventDataSet => m_dataSet;

	public string NonWorkDayColor
	{
		get
		{
			return m_nonWorkBGColor;
		}
		set
		{
			m_nonWorkBGColor = value;
		}
	}

	public string NonCurrentMonthColor
	{
		get
		{
			return m_nonMonthBGColor;
		}
		set
		{
			m_nonMonthBGColor = value;
		}
	}

	public string SelectedDayBorderColor
	{
		get
		{
			return m_selectedDayBorderColor;
		}
		set
		{
			m_selectedDayBorderColor = value;
		}
	}

	public string SelectedDayBorderSize
	{
		get
		{
			return m_selectedDayBorderSize;
		}
		set
		{
			m_selectedDayBorderSize = value;
		}
	}

	public string CssClassDay
	{
		get
		{
			return m_cssClassDay;
		}
		set
		{
			m_cssClassDay = value;
		}
	}

	public string CssClassSelectedDay
	{
		get
		{
			return m_cssClassSelectedDay;
		}
		set
		{
			m_cssClassSelectedDay = value;
		}
	}

	public string CssClassNonMonthDay
	{
		get
		{
			return m_cssClassNonMonthDay;
		}
		set
		{
			m_cssClassNonMonthDay = value;
		}
	}

	public string CssClassNonWorkDay
	{
		get
		{
			return m_cssClassNonWorkDay;
		}
		set
		{
			m_cssClassNonWorkDay = value;
		}
	}

	public string CssClassNonWorkNonMonthDay
	{
		get
		{
			return m_cssClassNonWorkNonMonthDay;
		}
		set
		{
			m_cssClassNonWorkNonMonthDay = value;
		}
	}

	public string CssClassWeekDayName
	{
		get
		{
			return m_cssClassWeekDayName;
		}
		set
		{
			m_cssClassWeekDayName = value;
		}
	}

	public string CssClassMonthName
	{
		get
		{
			return m_cssClassMonthName;
		}
		set
		{
			m_cssClassMonthName = value;
		}
	}

	public string CssClassPrevNextNavigation
	{
		get
		{
			return m_cssClassPrevNextNavigation;
		}
		set
		{
			m_cssClassPrevNextNavigation = value;
		}
	}

	public bool IsCalendarRightToLeft => m_bNeedDirection;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (SPKillSwitch.IsActivated(new Guid("656D365D-BD65-48D6-8A1F-E710D92EECA3"), "11/07/2015", "Remove reference to an unnecessary and non-existent old css file") || !SPUtility.IsCompatibilityLevel15Up)
		{
			SPContext current = SPContext.Current;
			if (current != null)
			{
				CssRegistration.Register(this, "calendar.css");
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		EnsureChildControls();
		if ((SPKillSwitch.IsActivated(new Guid("656D365D-BD65-48D6-8A1F-E710D92EECA3"), "11/07/2015", "Remove reference to an unnecessary and non-existent old css file") || !SPUtility.IsCompatibilityLevel15Up) && SPContext.Current != null && SPContext.Current.IsDesignTime)
		{
			SPWeb web = SPContext.Current.Web;
			if (web != null)
			{
				CssLink.RenderSingleCssLinkFromCssRef(output, web, "calendar.css", bInDesign: true);
			}
		}
		if (DownLevelRendering)
		{
			StringBuilder st = new StringBuilder();
			output.Write(BuildHtmlForDownlLevelBrowsers(st));
		}
		else
		{
			RenderCalendar(output);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetDesignTimeHtml()
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		if (SPKillSwitch.IsActivated(new Guid("656D365D-BD65-48D6-8A1F-E710D92EECA3"), "11/07/2015", "Remove reference to an unnecessary and non-existent old css file") || !SPUtility.IsCompatibilityLevel15Up)
		{
			CssLink.RenderSingleCssLinkFromCssRef(htmlTextWriter, null, "calendar.css", bInDesign: true);
		}
		Render(htmlTextWriter);
		return stringWriter.ToString();
	}

	protected abstract void RenderCalendar(HtmlTextWriter output);

	protected string GetSelectedDate()
	{
		if (!m_bUserSelectedDateInit)
		{
			return "";
		}
		return m_strUserSelectedDate;
	}

	internal void InitRegionalSettings(SPRegionalSettings settings)
	{
		InitRegionalSettings((int)settings.LocaleId, (SPCalendarType)settings.CalendarType, (SPCalendarType)settings.AlternateCalendarType, settings.Time24, settings.AdjustHijriDays, (int)settings.FirstDayOfWeek, settings.WorkDays, settings.WorkDayStartHour, settings.WorkDayEndHour, SPUtility.GetTimeSpanFromTimeZone(settings.TimeZone));
	}

	internal virtual string AjaxTable(DateOptions dateOpt, string newFormUrl)
	{
		return string.Empty;
	}

	internal void InitRegionalSettings(int localeId, SPCalendarType calType, SPCalendarType alternateCal, bool time24, int hijriAdjustment, int firstDayOfWeek, short workWeekBits, short workDayStartByMinutes, short workDayEndByMinutes, TimeSpan timeZoneSpan)
	{
		LocaleId = localeId;
		Calendar = calType;
		AlternateCalendar = alternateCal;
		Time24 = time24;
		HijriAdjustment = hijriAdjustment;
		WorkDayStartHour = (short)(workDayStartByMinutes / 60);
		WorkDayEndHour = (short)(workDayEndByMinutes / 60);
		TimeZoneSpan = timeZoneSpan;
		WorkWeek = SPUtility.BitsToString(workWeekBits, 7);
		FirstDayOfWeek = firstDayOfWeek;
	}

	protected void InitCalendar()
	{
		if (!m_bInit)
		{
			InitCalendarSettings();
			if (m_DateOptions == null)
			{
				m_DateOptions = new DateOptions(m_lcid.ToString(), m_calendar, m_workweek, m_firstDayOfWeek.ToString(), m_HijriAdjustment.ToString(), m_timeZoneSpan.ToString(), m_strUserSelectedDate);
			}
			m_Today = m_DateOptions.Today;
			m_SelectedDate = m_DateOptions.SelectedDate;
			m_FullDayNames = m_DateOptions.DayNames;
			m_DayNames = m_DateOptions.GetShortDayAbbreviation();
			m_ShortDayNames = m_DateOptions.GetDaysSuperShortAbbreviation();
			m_MonthDays = SPIntlCal.DaysInLocalMonth(m_DateOptions.CalendarType, ref m_SelectedDate, m_HijriAdjustment);
			m_bNeedDirection = string.Compare(SPResource.GetString("DirectionDirValue"), "rtl", StringComparison.OrdinalIgnoreCase) == 0;
			m_bInit = true;
		}
	}

	private void InitCalendarSettings()
	{
		Control parentControl = SPUtility.GetParentControl(this, Type.GetType("Microsoft.SharePoint.WebControls.ISPCalendarSettings"));
		if (parentControl != null)
		{
			if (m_viewGuid == null)
			{
				m_viewGuid = ((ISPCalendarSettings)parentControl).ViewName;
			}
			if (!m_bUserSelectedDateInit)
			{
				m_strUserSelectedDate = ((ISPCalendarSettings)parentControl).SelectedDate;
			}
			if (m_newFormUrl == null)
			{
				m_newFormUrl = ((ISPCalendarSettings)parentControl).NewItemFormUrl;
			}
			if (m_editFormUrl == null)
			{
				m_editFormUrl = ((ISPCalendarSettings)parentControl).EditItemFormUrl;
			}
			if (m_displayFormUrl == null)
			{
				m_displayFormUrl = ((ISPCalendarSettings)parentControl).DisplayItemFormUrl;
			}
			if (!m_bLcidInit)
			{
				m_lcid = ((ISPCalendarSettings)parentControl).LocaleId;
			}
			if (!m_bCalendarInit)
			{
				m_calendar = ((ISPCalendarSettings)parentControl).CalendarType;
			}
			if (!m_bAlternateCalendarInit)
			{
				m_alternatecalendar = ((ISPCalendarSettings)parentControl).AlternateCalendarType;
			}
			if (!m_bTime24Init)
			{
				m_bTime24 = ((ISPCalendarSettings)parentControl).Time24;
			}
			if (!m_bFirstDayOfWeekInit)
			{
				m_firstDayOfWeek = ((ISPCalendarSettings)parentControl).FirstDayOfWeek;
			}
			if (!m_bWorkWeekInit)
			{
				m_workweek = ((ISPCalendarSettings)parentControl).WorkWeek;
			}
			if (!m_bHijriAdjustmentInit)
			{
				m_HijriAdjustment = ((ISPCalendarSettings)parentControl).HijriAdjustment;
			}
			if (!m_bTimeSpanInit)
			{
				m_timeZoneSpan = ((ISPCalendarSettings)parentControl).TimeZoneSpan;
			}
			if (!m_bworkDayStartHourInit)
			{
				m_workDayStartHour = ((((ISPCalendarSettings)parentControl).WorkDayStartHour > -1) ? ((ISPCalendarSettings)parentControl).WorkDayStartHour : m_workDayStartHour);
			}
			if (!m_bworkDayEndHourInit)
			{
				m_workDayEndHour = ((ISPCalendarSettings)parentControl).WorkDayEndHour;
			}
			if (m_workDayEndHour < m_workDayStartHour)
			{
				m_workDayEndHour = m_workDayStartHour;
			}
		}
	}

	public bool isMultiDayEvent(ISPCalendarItem calItem)
	{
		if (calItem == null)
		{
			return false;
		}
		SimpleDate di = new SimpleDate(calItem.StartDate.Year, calItem.StartDate.Month, calItem.StartDate.Day);
		SimpleDate di2 = ((calItem.EndDate.Year == 1) ? di : new SimpleDate(calItem.EndDate.Year, calItem.EndDate.Month, calItem.EndDate.Day));
		int num = SPIntlCal.LocalToJulianDay((SPCalendarType)calItem.CalendarType, ref di, m_DateOptions.HijriAdjustment);
		int num2 = SPIntlCal.LocalToJulianDay((SPCalendarType)calItem.CalendarType, ref di2, m_DateOptions.HijriAdjustment);
		return 0 < num2 - num - ((isSpecialCaseEndDate(calItem) || isSpecialMultidayCase(calItem)) ? 1 : 0);
	}

	internal bool isSpecialCaseEndDate(ISPCalendarItem calItem)
	{
		if (calItem.EndDate.Hour + calItem.EndDate.Minute == 0)
		{
			if (calItem.StartDate.Day == calItem.EndDate.Day && calItem.StartDate.Month == calItem.EndDate.Month)
			{
				return calItem.StartDate.Year != calItem.EndDate.Year;
			}
			return true;
		}
		return false;
	}

	internal bool isSpecialMultidayCase(ISPCalendarItem calItem)
	{
		TimeSpan timeSpan = calItem.EndDate.Subtract(calItem.StartDate);
		if (calItem.StartDate.Day != calItem.EndDate.Day)
		{
			return timeSpan.TotalMinutes < 1440.0;
		}
		return false;
	}

	internal void setCalendarItemProperties(ref TimeSlotItem obj, bool bMultiDayEvent, bool bFirstDay, bool bLastDay)
	{
		if (!(obj.CalendarItem.DataItem is ISPCalendarItem iSPCalendarItem))
		{
			return;
		}
		if (bMultiDayEvent)
		{
			string text = "cont";
			if (bFirstDay && !bLastDay)
			{
				text += (m_bNeedDirection ? "R" : "L");
			}
			else if (!bFirstDay && bLastDay)
			{
				text += (m_bNeedDirection ? "L" : "R");
			}
			else if (bFirstDay && bLastDay)
			{
				text += "B";
			}
			obj.CalendarItem.DivClass = text;
		}
		else if (iSPCalendarItem.IsAllDayEvent)
		{
			obj.CalendarItem.DivClass = "contB";
		}
		obj.CalendarItem.DateTimeString = m_DateOptions.GetTimeString(m_bTime24, iSPCalendarItem.StartDate, iSPCalendarItem.EndDate, SPResource.GetString("StartDayTime"));
		if (bMultiDayEvent)
		{
			if (bFirstDay && !bLastDay)
			{
				obj.CalendarItem.DateTimeString = m_DateOptions.GetTimeString(m_bTime24, iSPCalendarItem.StartDate, iSPCalendarItem.EndDate, SPResource.GetString("MultiDayTimeStart"));
			}
			if (!bFirstDay && !bLastDay)
			{
				obj.CalendarItem.DateTimeString = m_DateOptions.GetTimeString(m_bTime24, iSPCalendarItem.StartDate, iSPCalendarItem.EndDate, SPResource.GetString("MultiDayTimeEnd"));
			}
			if (!bFirstDay && !bLastDay)
			{
				obj.CalendarItem.DateTimeString = m_DateOptions.GetTimeString(m_bTime24, iSPCalendarItem.StartDate, iSPCalendarItem.EndDate, SPResource.GetString("MultiDayMidTime"));
			}
		}
	}

	internal void RenderMonthHeader(StringBuilder str)
	{
		string scriptLiteralToEncode = null;
		string scriptLiteralToEncode2 = null;
		bool flag = true;
		bool flag2 = true;
		try
		{
			scriptLiteralToEncode = m_DateOptions.GetShortDateString(m_DateOptions.AddMonths(m_SelectedDate, -1));
		}
		catch (ArgumentException)
		{
			flag = false;
		}
		try
		{
			scriptLiteralToEncode2 = m_DateOptions.GetShortDateString(m_DateOptions.AddMonths(m_SelectedDate, 1));
		}
		catch (ArgumentException)
		{
			flag2 = false;
		}
		string arg = string.Format(" <td class=\"{0}\" style=\"cursor:hand;\" onmouseover=\"HighlightText(this, 'red');\" onmouseout=\"HighlightText(this, '');\" >{1}</td>\r", m_styleHeader, flag ? $" <a class=\"{m_styleHeader}\" TARGET=\"_self\"  onclick=\"{$"javascript:MoveToDate('{SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode)}');"}\"><B>{SPHttpUtility.HtmlEncode(m_prevNavHtml)}</B></a>" : "&#160;");
		string arg2 = string.Format(" <td class=\"{0}\" style=\"cursor:hand;\" onmouseover=\"HighlightText(this, 'red');\" onmouseout=\"HighlightText(this, '');\" >{1}</td>\r", m_styleHeader, flag2 ? $" <a class=\"{m_styleHeader}\" TARGET=\"_self\"  onclick=\"{$"javascript:MoveToDate('{SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode2)}');"}\"><B>{SPHttpUtility.HtmlEncode(m_nextNavHtml)}</B></a>" : "&#160;");
		string monthYearString = m_DateOptions.GetMonthYearString(m_SelectedDate);
		string arg3 = string.Format(m_DownLevelRendering ? "<td class=\"{0}\" colspan=\"5\"><span nowrap=\"nowrap\">{1}</span></td>" : " <td class=\"{0}\" colspan=\"6\"><span nowrap=\"nowrap\">{1}</span></td>\r", m_styleHeader, monthYearString);
		str.AppendFormat("<tr>\r{0}{1}{2}</tr>\r", arg, arg3, arg2);
	}

	protected virtual void AddToItems()
	{
		if (m_dataSet == null)
		{
			return;
		}
		Controls.Clear();
		foreach (object item in m_dataSet)
		{
			bool flag = false;
			ITemplate template = null;
			ItemType itemType = ItemType.Item;
			if (item is ISPCalendarItem)
			{
				ISPCalendarItem iSPCalendarItem = item as ISPCalendarItem;
				iSPCalendarItem.EndDate.Subtract(iSPCalendarItem.StartDate);
				if (isMultiDayEvent(iSPCalendarItem) && !m_DownLevelRendering && m_ItemMultiDayTemplate != null)
				{
					template = m_ItemMultiDayTemplate;
					flag = true;
					itemType = ItemType.MultiDays;
				}
				else if (iSPCalendarItem.IsAllDayEvent && !m_DownLevelRendering && m_ItemAllDayTemplate != null)
				{
					template = m_ItemAllDayTemplate;
					flag = true;
					itemType = ItemType.AllDay;
				}
				else if (!m_DownLevelRendering && m_ItemTemplate != null)
				{
					template = m_ItemTemplate;
					flag = true;
				}
				SPCalendarItemContainer sPCalendarItemContainer = new SPCalendarItemContainer(item);
				Controls.Add(sPCalendarItemContainer);
				switch (itemType)
				{
				case ItemType.MultiDays:
					MultiDaysItems.Add(sPCalendarItemContainer);
					break;
				case ItemType.AllDay:
					AllDayItems.Add(sPCalendarItemContainer);
					break;
				default:
					DayItems.Add(sPCalendarItemContainer);
					break;
				}
				if (flag && template != null)
				{
					template.InstantiateIn(sPCalendarItemContainer);
					sPCalendarItemContainer.DataBinding = true;
				}
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		InitCalendar();
		DataMember = m_viewGuid;
		if (DataSourceID.Length == 0 && DataSource == null)
		{
			Control parentControl = SPUtility.GetParentControl(this, Type.GetType("Microsoft.SharePoint.WebControls.SPCalendarView"));
			if (parentControl != null)
			{
				DataSource = ((SPCalendarView)parentControl).DataSource;
			}
		}
		DataSourceView dataSourceView;
		if (DataSourceID.Length == 0 && DataSource != null && DataSource is IDataSource)
		{
			IDataSource dataSource = DataSource as IDataSource;
			dataSourceView = dataSource.GetView(DataMember);
		}
		else
		{
			try
			{
				dataSourceView = GetData();
			}
			catch (InvalidOperationException)
			{
				return;
			}
		}
		DataSourceSelectArguments selectArguments = base.SelectArguments;
		dataSourceView?.Select(selectArguments, OnDataSourceViewSelectCallback);
		if (!m_DownLevelRendering && m_ItemTemplate == null)
		{
			try
			{
				m_ItemTemplate = SPControlTemplateManager.GetTemplateByName(m_ItemTemplateName);
			}
			catch (Exception)
			{
				throw new Exception(string.Format(SPResource.GetString("CannotFindControlTemplate"), m_ItemTemplateName));
			}
		}
		if (!m_DownLevelRendering && m_ItemAllDayTemplate == null)
		{
			try
			{
				m_ItemAllDayTemplate = SPControlTemplateManager.GetTemplateByName(m_ItemAllDayTemplateName);
			}
			catch (Exception)
			{
				throw new Exception(string.Format(SPResource.GetString("CannotFindControlTemplate"), m_ItemAllDayTemplateName));
			}
		}
		if (!m_DownLevelRendering && m_ItemMultiDayTemplate == null)
		{
			try
			{
				m_ItemMultiDayTemplate = SPControlTemplateManager.GetTemplateByName(m_ItemMultiDayTemplateName);
			}
			catch (Exception)
			{
				throw new Exception(string.Format(SPResource.GetString("CannotFindControlTemplate"), m_ItemMultiDayTemplateName));
			}
		}
		AddToItems();
	}

	internal void OnDataSourceViewSelectCallback(IEnumerable data)
	{
		m_dataSet = data;
	}

	protected void OutputCalendarItem(ref StringBuilder str, SPCalendarItemContainer oEvent)
	{
		m_writer.Write(str.ToString());
		str.Length = 0;
		oEvent.RenderControl(m_writer);
	}

	private void InitMonthRange()
	{
		m_startDate = m_SelectedDate;
		m_startDate.Day = 1;
		int num = SPIntlCal.LocalToJulianDay(m_DateOptions.CalendarType, ref m_startDate, m_DateOptions.HijriAdjustment);
		int num2 = (num + 1) % 7;
		int firstDayOfWeek = m_DateOptions.FirstDayOfWeek;
		m_preDays = 0;
		m_jdayStart = num;
		if (num2 != firstDayOfWeek)
		{
			m_preDays = (num2 - firstDayOfWeek + 7) % 7;
			m_jdayStart -= m_preDays;
			try
			{
				SPIntlCal.JulianDayToLocal(m_DateOptions.CalendarType, m_jdayStart, ref m_startDate, m_DateOptions.HijriAdjustment);
			}
			catch (Exception)
			{
				m_startDate.Year = -1;
			}
		}
		m_totalDays = 7 * ((m_MonthDays + m_preDays + 6) / 7);
		m_jdayEnd = m_jdayStart + m_totalDays - 1;
		m_endDate = m_SelectedDate;
		try
		{
			SPIntlCal.JulianDayToLocal(m_DateOptions.CalendarType, m_jdayEnd, ref m_endDate, m_DateOptions.HijriAdjustment);
		}
		catch (Exception)
		{
			m_endDate.Year = -1;
		}
	}

	private string GetLinkString(ISPCalendarItem obj)
	{
		string format = "<a href=\"{0}\" ><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/mtgicnhd.gif\" width=\"16\" height=\"16\" border=\"0\">";
		string text = "<img src='/" + SPUtility.ContextLayoutsFolder + "/images/recur.gif' />";
		string text2 = "<img src='/" + SPUtility.ContextLayoutsFolder + "/images/recurEx.gif' />";
		bool flag = obj.WorkSpaceLink != null && obj.WorkSpaceLink.Length != 0;
		TextWriter textWriter = new StringWriter();
		SPHttpUtility.UrlPathEncode(SPAlternateUrl.ContextUri.ToString(), allowHashParameter: true, encodeUnicodeCharacters: true, textWriter);
		string text3 = textWriter.ToString();
		textWriter.Dispose();
		TextWriter textWriter2 = new StringWriter();
		SPHttpUtility.UrlPathEncodeEx(m_displayFormUrl, allowHashParameter: true, encodeUnicodeCharacters: true, textWriter2);
		string text4 = textWriter2.ToString();
		textWriter2.Dispose();
		return string.Format("{3}&#160;{4}&#160;<a href='{6}?id={0}&Source={5} '  title='{1}' >{2}</a>", obj.ItemID, SPHttpUtility.HtmlEncode(BuildTip(obj.StartDate, obj.EndDate, obj.Title)), SPHttpUtility.HtmlEncode(SPHttpUtility.HtmlDecode(obj.Title)), (!obj.IsRecurrence) ? "" : (obj.IsRecurrenceException ? text2 : text), flag ? string.Format(format, obj.WorkSpaceLink) : "", text3, text4);
	}

	protected string BuildTip(DateTime startDate, DateTime endDate, string tipTitle)
	{
		SimpleDate simpleDate = new SimpleDate(startDate.Year, startDate.Month, startDate.Day);
		string shortDateString = m_DateOptions.GetShortDateString(simpleDate);
		shortDateString += " ";
		shortDateString += startDate.ToShortTimeString();
		simpleDate = new SimpleDate(endDate.Year, endDate.Month, endDate.Day);
		string text = null;
		if (endDate.Year != 1)
		{
			text = m_DateOptions.GetShortDateString(simpleDate);
			text += " ";
			text += endDate.ToShortTimeString();
		}
		return string.Format((text == null) ? "{0} {2}" : "{0} - {1} {2}", shortDateString, text, tipTitle.Replace("'", "'"));
	}

	private string getDayStyleClass(bool inMonth, bool isWorkday, bool isSelected)
	{
		if (isSelected)
		{
			return m_cssClassSelectedDay;
		}
		if (!isWorkday && !inMonth)
		{
			return m_cssClassNonWorkNonMonthDay;
		}
		if (!isWorkday)
		{
			return m_cssClassNonWorkDay;
		}
		if (!inMonth)
		{
			return m_cssClassNonMonthDay;
		}
		return m_cssClassDay;
	}

	private void InitDownLevel()
	{
		EnsureChildControls();
		InitCalendar();
		InitMonthRange();
		m_ChannelGrid = Array.CreateInstance(typeof(ArrayList), m_totalDays);
		foreach (Control control in Controls)
		{
			if (!(control is SPCalendarItemContainer))
			{
				continue;
			}
			try
			{
				SPCalendarItemContainer sPCalendarItemContainer = control as SPCalendarItemContainer;
				if (!(sPCalendarItemContainer.DataItem is ISPCalendarItem))
				{
					continue;
				}
				ISPCalendarItem iSPCalendarItem = sPCalendarItemContainer.DataItem as ISPCalendarItem;
				SimpleDate di = new SimpleDate(iSPCalendarItem.StartDate.Year, iSPCalendarItem.StartDate.Month, iSPCalendarItem.StartDate.Day);
				SimpleDate di2 = new SimpleDate(iSPCalendarItem.EndDate.Year, iSPCalendarItem.EndDate.Month, iSPCalendarItem.EndDate.Day);
				int num = SPIntlCal.LocalToJulianDay((SPCalendarType)iSPCalendarItem.CalendarType, ref di, m_DateOptions.HijriAdjustment);
				int num2 = SPIntlCal.LocalToJulianDay((SPCalendarType)iSPCalendarItem.CalendarType, ref di2, m_DateOptions.HijriAdjustment);
				int num3 = num2 - num + 1;
				for (int i = 0; i < num3; i++)
				{
					int num4 = num - m_jdayStart + i;
					if (num4 >= 0)
					{
						if (num4 >= m_totalDays)
						{
							break;
						}
						ArrayList arrayList = (ArrayList)m_ChannelGrid.GetValue(num4);
						if (arrayList == null)
						{
							arrayList = new ArrayList();
						}
						arrayList.Add(GetLinkString(iSPCalendarItem));
						m_ChannelGrid.SetValue(arrayList, num4);
					}
				}
			}
			catch (ArgumentOutOfRangeException)
			{
			}
		}
	}

	public string BuildHtmlForDownlLevelBrowsers(StringBuilder st)
	{
		if (st == null)
		{
			return null;
		}
		InitDownLevel();
		st.Append("<table cellpadding=\"2\" cellspacing=\"0\" width=\"100%\" border=\"1\">");
		st.Append("<tr>\r");
		RenderMonthHeader(st);
		st.Append("</tr>\r");
		st.Append("<tr>\r");
		for (int i = 0; i < 7; i++)
		{
			st.Append($"<td class=\"{m_dlStyleDOW}\" height=\"20\" width=\"14%\">&#160;{m_DayNames[(i + m_DateOptions.FirstDayOfWeek) % 7]}&#160;</td>");
		}
		st.Append("</tr>\r");
		SimpleDate simpleDate = m_startDate;
		for (int j = 0; j < m_totalDays / 7; j++)
		{
			st.Append("<tr>\r");
			for (int i = 0; i < 7; i++)
			{
				bool flag = simpleDate.Month == m_SelectedDate.Month;
				bool isWorkday = m_DateOptions.IsWorkDay(i);
				bool isSelected = simpleDate == m_SelectedDate;
				if (!m_bShowNotThisMonthDays && !flag)
				{
					st.AppendFormat(" <td  class=\"{0}\" height=\"80\" width=\"14%\" {1}>&#160;</td>\r", getDayStyleClass(flag, isWorkday, isSelected), string.Empty);
				}
				else
				{
					st.AppendFormat("<td class=\"{0}\" height=\"80\" width=\"14%\" {1}>&#160;<b>{2}</b>&#160;<br/>", getDayStyleClass(flag, isWorkday, isSelected), string.Empty, simpleDate.Day);
				}
				simpleDate.Day++;
				if (7 * j + i == m_preDays - 1)
				{
					simpleDate = m_SelectedDate;
					simpleDate.Day = 1;
				}
				else if (7 * j + i == m_preDays + m_MonthDays - 1)
				{
					simpleDate = m_endDate;
					simpleDate.Day = 1;
				}
				FillDayWithEvents(ref st, 7 * j + i);
				st.Append("</td>\r");
			}
			st.Append("</tr>\r");
		}
		st.Append("</table>\r");
		return st.ToString();
	}

	private void FillDayWithEvents(ref StringBuilder str, int indexOfDay)
	{
		if (m_ChannelGrid == null)
		{
			return;
		}
		object value = m_ChannelGrid.GetValue(indexOfDay);
		if (value != null)
		{
			ArrayList arrayList = (ArrayList)value;
			for (int i = 0; i < arrayList.Count; i++)
			{
				str.Append((string)arrayList[i]);
				str.Append("<br/>");
			}
		}
	}
}
