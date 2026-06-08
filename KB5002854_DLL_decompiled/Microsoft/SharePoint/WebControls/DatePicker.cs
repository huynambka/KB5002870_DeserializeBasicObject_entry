using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal class DatePicker
{
	private const string m_sRTL = "RTL";

	protected const string m_divopen = "\r<div id=\"{0}\" style=\"display:{1} {2} \" >\r";

	protected const string m_dirrtl = "; direction:rtl ";

	protected const string m_dirltr = "; direction:ltr ";

	protected const string m_divclose = "</div>\r";

	protected const string m_tableopen_begin = "<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" class=\"{0}\">\r";

	protected const string m_tableclose = "</table>\r";

	protected const string m_emptyformatTD = "<td>&#160;</td>";

	protected const string m_cellformatTD = "<td class=\"{0}\" onmouseover=\"this.className='{1}';\" onmouseout=\"this.className='{0}';\"  onclick=\"javascript:{5}('{2}')\" {6} ><a href=\"javascript:{5}('{2}')\" role=\"button\" id=\"{3}\" ><span class=\"{9}\">{7}</span>{4}<span class=\"{9}\">{8}</span></a></td>\r";

	protected const string m_cellformatTDTime = "<td class=\"{0}\" onmouseover=\"DatePickerMouse(this, '{1}');\" onmouseout=\"DatePickerMouse(this, '{0}');\"  onmousedown=\"javascript:{5}('{2}', this)\" {6} ><a href=\"javascript:void(0);\" id=\"{3}\" ><span class=\"{9}\">{7}</span>{4}<span class=\"{9}\">{8}</span></a></td>\r";

	protected const string m_cellformatTDAjax = "<td class=\"{0}\" onmouseover=\"this.className='{1}';\" onmouseout=\"this.className='{0}';\"  onclick=\"javascript:{5}('{2}')\" {6} ><a href=\"javascript:void(0);\" id=\"{3}\" ><span class=\"{9}\">{7}</span>{4}<span class=\"{9}\">{8}</span></a></td>\r";

	protected const string m_cellformatTDDisabled = "<td class=\"{0}\">{4}</td>\r";

	protected const string m_nextprevformat = " <td align=\"center\"><a href=\"javascript:{0}\" role=\"button\" accesskey=\"{2}\" title=\"{3}\" class=\"{4}\">{1}</a></td>\r";

	protected const string m_opendivs = "<div class='ms-datepickerouter'> <div class='ms-quickLaunch'>";

	protected const string m_closedivs = "</div></div>";

	protected const string m_firstrowformat = "<div class='ms-picker-header'><table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" class=\"{3}\" ><tr>{0}{1}{2}</tr></table></div><div class='ms-picker-body'>";

	protected const string m_hideunhideformat = "HideUnhide('{0}','{1}','{2}');";

	protected const string m_dayabbr = " \"{0}\" ";

	private const string m_weeknumberformatTD = "<td scope=\"row\" class=\"{0}\" onmouseover=\"this.className='{1}';\" onmouseout=\"this.className='{0}';\">{2}</td>\r";

	private const string m_weeknumberacronym = "<acronym title=\"{0}\" >{1}</acronym>";

	private const string m_monthformat = " <td align=\"center\" class=\"{0}\"  nowrap=\"nowrap\" ><a href='#' role=\"text\" onclick='MoveToViewDate(\"\",\"month\");return false;'>{1}</a></td>\r";

	private const string m_weekdayheader = " <th scope=\"col\" class=\"{0}\" nowrap=\"nowrap\"><abbr aria-label={3} title={3}>&#160;{1}{2}</abbr></th>\r";

	protected int m_StartMonthOffset = -1;

	protected int m_EndMonthOffset = 3;

	protected DateOptions m_dopt;

	protected SimpleDate m_SelectedDate;

	protected SimpleDate m_Today;

	protected SimpleDate[] m_MonthInfo;

	protected bool m_bNeedDirections;

	protected string m_invisibleImage = "/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif";

	protected string m_backImage = "/" + SPUtility.ContextLayoutsFolder + "/images/pickback.gif";

	protected string m_forwardImage = "/" + SPUtility.ContextLayoutsFolder + "/images/pickforward.gif";

	protected string m_clusterImage;

	protected string m_forwardstr;

	protected string m_backstr;

	private string m_acronymstr;

	private string[] m_DayNames;

	private string[] m_DayFullNames;

	private string m_imageDirName;

	private bool m_bShowNextPrevNavigation = true;

	private bool m_bShowFooter = true;

	private bool m_bShowWeekNumber;

	private bool m_bShowNotThisMonthDays = true;

	private bool m_bTime24;

	private short m_FirstWeekOfYear;

	private int m_minJDay;

	private int m_maxJDay = 2666269;

	private string m_defaultPrevNavText = "<img border=\"0\" alt=\"{0}\" src=\"{1}\" class=\"{2}\"/>";

	private string m_defaultNextNavText = "<img border=\"0\" alt=\"{0}\" src=\"{1}\" class=\"{2}\"/>";

	private string m_prevNavText;

	private string m_nextNavText;

	private string m_cssClassDatePicker = "ms-picker-table";

	private string m_cssClassDayCenter = "ms-picker-daycenter";

	private string m_cssClassDayCenterOn = "ms-picker-daycenterOn";

	private string m_cssClassDayOtherMonth = "ms-picker-dayother";

	private string m_cssClassDayToday = "ms-picker-today";

	private string m_cssClassWeekSelected = "ms-picker-weekselected";

	private string m_cssClassWeek = "ms-picker-week";

	private string m_cssClassWeekDayName = "ms-picker-dayheader";

	private string m_cssClassMonthName = "ms-picker-month";

	private string m_cssClassFooter = "ms-picker-footer";

	private string m_cssClassTFooter = "ms-tpicker-footer";

	private string m_cssClassWeekBox = "ms-picker-weekbox";

	private string m_cssClassTextSmall = "ms-textSmall";

	private bool m_bInit;

	private string m_dayScriptName = "ClickDay";

	private string m_setDayScriptName = "SetSelectedDate";

	private int m_langId = Thread.CurrentThread.CurrentUICulture.LCID;

	private CultureInfo m_LanguageCulture;

	private DropDownList m_hoursDropDown;

	private DropDownList m_minutesDropDown;

	private Button m_DoneButton;

	private string m_hoursDropDownID = "DateHours";

	private string m_minutesDropDownID = "DateMinutes";

	private string m_cssClassButton = "ms-picker-button";

	private string m_cssClassEmphaisButton = "ms-button-emphasize";

	private bool m_dateOnly = true;

	private string[] m_minutes = new string[12]
	{
		"00", "05", "10", "15", "20", "25", "30", "35", "40", "45",
		"50", "55"
	};

	private Control m_parentControl;

	protected string m_headerformat = "&#160;{0}&#160;";

	private bool m_suppressPostbackScript;

	public bool DateOnly
	{
		get
		{
			return m_dateOnly;
		}
		set
		{
			m_dateOnly = value;
		}
	}

	public int LangId
	{
		get
		{
			return m_langId;
		}
		set
		{
			m_langId = value;
		}
	}

	internal CultureInfo LanguageCulture
	{
		get
		{
			if (m_LanguageCulture == null)
			{
				m_LanguageCulture = new CultureInfo(LangId, useUserOverride: false);
			}
			return m_LanguageCulture;
		}
	}

	public string ImageDirName
	{
		set
		{
			m_imageDirName = SPHttpUtility.UrlPathEncode(value, allowHashParameter: true);
			m_invisibleImage = m_imageDirName + "blank.gif";
			m_backImage = m_imageDirName + "pickback.gif";
			m_forwardImage = m_imageDirName + "pickforward.gif";
		}
	}

	public string OnClickScriptHandler
	{
		get
		{
			return m_dayScriptName;
		}
		set
		{
			string text = SPStringUtility.RemoveNonAlphaNumericChars(value);
			if (!string.IsNullOrEmpty(text))
			{
				m_dayScriptName = text;
			}
		}
	}

	public string PrevMonthText
	{
		get
		{
			return m_prevNavText;
		}
		set
		{
			m_prevNavText = value;
		}
	}

	public string NextMonthText
	{
		get
		{
			return m_nextNavText;
		}
		set
		{
			m_nextNavText = value;
		}
	}

	public int StartMonthOffset
	{
		get
		{
			return m_StartMonthOffset;
		}
		set
		{
			if (value > -13 && value <= 0)
			{
				m_StartMonthOffset = value;
			}
		}
	}

	public int EndMonthOffset
	{
		get
		{
			return m_EndMonthOffset;
		}
		set
		{
			if (value >= 0 && value < 13)
			{
				m_EndMonthOffset = value;
			}
		}
	}

	public int MinJDay
	{
		get
		{
			return m_minJDay;
		}
		set
		{
			m_minJDay = value;
		}
	}

	public int MaxJDay
	{
		get
		{
			return m_maxJDay;
		}
		set
		{
			m_maxJDay = value;
		}
	}

	public bool ShowNextPrevNavigation
	{
		get
		{
			return m_bShowNextPrevNavigation;
		}
		set
		{
			m_bShowNextPrevNavigation = value;
		}
	}

	public bool ShowFooter
	{
		get
		{
			return m_bShowFooter;
		}
		set
		{
			m_bShowFooter = value;
		}
	}

	public bool ShowWeekNumber
	{
		get
		{
			return m_bShowWeekNumber;
		}
		set
		{
			m_bShowWeekNumber = value;
		}
	}

	public bool ShowNotThisMonthDays
	{
		get
		{
			return m_bShowNotThisMonthDays;
		}
		set
		{
			m_bShowNotThisMonthDays = value;
		}
	}

	internal string CssClassDatePicker => m_cssClassDatePicker;

	internal string CssClassMonthName => m_cssClassMonthName;

	internal DateTime DateTime { get; set; }

	public DateOptions DateTimeOptions
	{
		get
		{
			return m_dopt;
		}
		set
		{
			m_dopt = value;
			m_bInit = false;
		}
	}

	public short FirstWeekOfYear
	{
		get
		{
			return m_FirstWeekOfYear;
		}
		set
		{
			m_FirstWeekOfYear = value;
		}
	}

	public bool Time24
	{
		get
		{
			return m_bTime24;
		}
		set
		{
			m_bTime24 = value;
		}
	}

	private static string WeekNumberSelectedLink => "<div class=\"{0}\"><a href=\"javascript:" + GetMoveToDateFormat("{2}") + "\">{1}</a></div>";

	private static string AccessibleClass14 => "ms-offscreen";

	private static string AccessibleClass15 => "ms-accessible";

	protected string CellFormatTD
	{
		get
		{
			if (m_suppressPostbackScript)
			{
				return "<td class=\"{0}\" onmouseover=\"this.className='{1}';\" onmouseout=\"this.className='{0}';\"  onclick=\"javascript:{5}('{2}')\" {6} ><a href=\"javascript:void(0);\" id=\"{3}\" ><span class=\"{9}\">{7}</span>{4}<span class=\"{9}\">{8}</span></a></td>\r";
			}
			if (m_dateOnly)
			{
				return "<td class=\"{0}\" onmouseover=\"this.className='{1}';\" onmouseout=\"this.className='{0}';\"  onclick=\"javascript:{5}('{2}')\" {6} ><a href=\"javascript:{5}('{2}')\" role=\"button\" id=\"{3}\" ><span class=\"{9}\">{7}</span>{4}<span class=\"{9}\">{8}</span></a></td>\r";
			}
			return "<td class=\"{0}\" onmouseover=\"DatePickerMouse(this, '{1}');\" onmouseout=\"DatePickerMouse(this, '{0}');\"  onmousedown=\"javascript:{5}('{2}', this)\" {6} ><a href=\"javascript:void(0);\" id=\"{3}\" ><span class=\"{9}\">{7}</span>{4}<span class=\"{9}\">{8}</span></a></td>\r";
		}
	}

	protected string CellAccessibleClass
	{
		get
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				return AccessibleClass15;
			}
			return AccessibleClass14;
		}
	}

	internal bool SuppressPostbackScript
	{
		set
		{
			m_suppressPostbackScript = value;
		}
	}

	internal string SelectedDayStyle { get; set; }

	public DatePicker()
	{
		SelectedDayStyle = m_cssClassDayCenter;
		m_clusterImage = SPUtility.GetThemedImageUrl(SPUtility.ContextImagesRoot + "spcommon.png", "spcommon");
	}

	public DatePicker(Control parentControl)
		: this()
	{
		m_parentControl = parentControl;
	}

	protected void Init()
	{
		if (!m_bInit)
		{
			if (m_dopt == null)
			{
				m_dopt = new DateOptions(null, SPCalendarType.None, null, null, null, null, null);
			}
			m_Today = m_dopt.Today;
			m_SelectedDate = m_dopt.SelectedDate;
			m_DayNames = m_dopt.GetDaysSuperShortAbbreviation();
			m_DayFullNames = m_dopt.DayNames;
			m_bNeedDirections = string.Compare(SPResource.GetString(LanguageCulture, "DirectionDirValue"), "rtl", StringComparison.OrdinalIgnoreCase) == 0;
			m_forwardstr = SPResource.GetString(LanguageCulture, "DatePickerNextMonth");
			m_backstr = SPResource.GetString(LanguageCulture, "DatePickerPreviousMonth");
			m_acronymstr = SPResource.GetString(LanguageCulture, "DatePickerWeekAcronym");
			m_bInit = true;
		}
	}

	private static string GetMoveToDateFormat(string formatPlaceholder)
	{
		if (ScriptLink.IsRegistered("datepicker.js", localizable: false, defer: false))
		{
			return "DP_MoveToDate('" + formatPlaceholder + "');";
		}
		return "MoveToDate('" + formatPlaceholder + "');";
	}

	public virtual void RenderAsHtml(StringBuilder st)
	{
		Init();
		m_MonthInfo = new SimpleDate[m_EndMonthOffset - m_StartMonthOffset + 3];
		SimpleDate selectedDate = m_SelectedDate;
		for (int num = -1; num >= m_StartMonthOffset - 1; num--)
		{
			selectedDate = m_SelectedDate;
			try
			{
				selectedDate = m_dopt.AddMonths(selectedDate, num);
				if (!SPIntlCal.IsLocalDateValid(m_dopt.CalendarType, ref selectedDate, m_dopt.HijriAdjustment))
				{
					selectedDate.Year = -1;
				}
			}
			catch (ArgumentOutOfRangeException)
			{
				selectedDate.Year = -1;
			}
			m_MonthInfo[num - m_StartMonthOffset + 1] = selectedDate;
		}
		for (int num = 0; num <= m_EndMonthOffset + 1; num++)
		{
			selectedDate = m_SelectedDate;
			try
			{
				selectedDate = m_dopt.AddMonths(selectedDate, num);
				if (!SPIntlCal.IsLocalDateValid(m_dopt.CalendarType, ref selectedDate, m_dopt.HijriAdjustment))
				{
					selectedDate.Year = -1;
				}
			}
			catch (ArgumentOutOfRangeException)
			{
				selectedDate.Year = -1;
			}
			m_MonthInfo[num - m_StartMonthOffset + 1] = selectedDate;
		}
		for (int num = m_StartMonthOffset; num <= m_EndMonthOffset; num++)
		{
			if (m_MonthInfo[num - m_StartMonthOffset + 1].Year > 0)
			{
				RenderMonthAsHtml(st, num);
			}
		}
	}

	private void RenderMonthAsHtml(StringBuilder st, int offset)
	{
		SimpleDate di = m_MonthInfo[offset - m_StartMonthOffset + 1];
		if (di.Year < 0)
		{
			return;
		}
		int monthDays = SPIntlCal.DaysInLocalMonth(m_dopt.CalendarType, ref di, m_dopt.HijriAdjustment);
		if (offset == 0 && !m_suppressPostbackScript)
		{
			string script = "g_currentID=\"" + m_SelectedDate.Year.ToString("0000", CultureInfo.InvariantCulture) + m_SelectedDate.Month.ToString("00", CultureInfo.InvariantCulture) + m_SelectedDate.Day.ToString("00", CultureInfo.InvariantCulture) + "\";";
			if (m_parentControl != null)
			{
				SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(m_parentControl), GetType(), "__datepicker__", script);
			}
			else
			{
				SPPageContentManager.RegisterStartupScript(HttpContext.Current.Handler as Page, GetType(), "__datepicker__", script);
			}
		}
		st.AppendFormat("\r<div id=\"{0}\" style=\"display:{1} {2} \" >\r", GetDivName(offset), (offset == 0) ? "block" : "none", m_bNeedDirections ? "; direction:rtl " : "; direction:ltr ");
		st.Append("<div class='ms-datepickerouter'> <div class='ms-quickLaunch'>");
		string headerstring = string.Format(CultureInfo.InvariantCulture, " <td align=\"center\" class=\"{0}\"  nowrap=\"nowrap\" ><a href='#' role=\"text\" onclick='MoveToViewDate(\"\",\"month\");return false;'>{1}</a></td>\r", new object[2]
		{
			m_cssClassMonthName,
			string.Format(CultureInfo.InvariantCulture, m_headerformat, new object[1] { m_dopt.GetMonthYearString(di) })
		});
		RenderPickerHeaderAsHtml(st, offset, headerstring, "datepicker");
		st.Append(string.Format(CultureInfo.InvariantCulture, "<table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" class=\"{0}\">\r", new object[1] { m_cssClassDatePicker }));
		RenderDaysAsHtml(st, ref di, monthDays);
		RenderFooterAsHtml(st, m_bShowWeekNumber ? 9 : 8);
		if (!m_dateOnly)
		{
			RenderTimeAsHtml(st, m_bShowWeekNumber ? 9 : 8, offset);
		}
		st.Append("</table>\r");
		st.Append("</div></div>");
		st.Append("</div></div>");
	}

	protected string GetDivName(int offset)
	{
		string text = "DatePickerDiv";
		if (offset < 0)
		{
			text = text + "M" + (-offset).ToString(CultureInfo.InvariantCulture);
		}
		else if (offset > 0)
		{
			text = text + "P" + offset.ToString(CultureInfo.InvariantCulture);
		}
		return text;
	}

	public void PreRender()
	{
		m_hoursDropDown = new DropDownList();
		m_hoursDropDown.CssClass = m_cssClassButton;
		m_minutesDropDown = new DropDownList();
		m_minutesDropDown.CssClass = m_cssClassButton;
		m_minutesDropDown.DataSource = m_minutes;
		m_minutesDropDown.DataBind();
		m_DoneButton = new Button();
		m_DoneButton.CssClass = m_cssClassEmphaisButton;
		m_DoneButton.Text = SPResource.GetString(LanguageCulture, "PageStateOkButton");
	}

	protected void RenderPickerHeaderAsHtml(StringBuilder str, int offset, string headerstring, string picker)
	{
		SimpleDate simpleDate = m_MonthInfo[offset - m_StartMonthOffset];
		string text4;
		if (simpleDate.Year > -1 && m_bShowNextPrevNavigation)
		{
			SPContext current = SPContext.Current;
			bool flag = false;
			if (current != null && current.Web != null && current.Web.UIVersion >= 15)
			{
				flag = true;
			}
			string text = m_backstr + " " + ((picker == "datepicker") ? m_dopt.GetMonthYearString(simpleDate) : m_dopt.GetYearString(simpleDate));
			string text2 = ((!flag) ? "" : (m_bNeedDirections ? "ms-pagearrow-right" : "ms-pagearrow-left"));
			string text3 = ((!flag) ? "" : (m_bNeedDirections ? "ms-pagearrow-right-icon" : "ms-pagearrow-left-icon"));
			if (offset == m_StartMonthOffset)
			{
				int day = m_SelectedDate.Day;
				if (day > simpleDate.Day)
				{
					day = simpleDate.Day;
				}
				text4 = string.Format(CultureInfo.InvariantCulture, " <td align=\"center\"><a href=\"javascript:{0}\" role=\"button\" accesskey=\"{2}\" title=\"{3}\" class=\"{4}\">{1}</a></td>\r", string.Format(CultureInfo.InvariantCulture, GetMoveToDateFormat("{0}"), new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(GetSerializedDayString(simpleDate)) }), string.IsNullOrEmpty(m_prevNavText) ? string.Format(CultureInfo.InvariantCulture, m_defaultPrevNavText, new object[3]
				{
					text,
					flag ? m_clusterImage : (m_bNeedDirections ? m_forwardImage : m_backImage),
					text3
				}) : SPHttpUtility.HtmlEncode(m_prevNavText), "&lt;", text, text2);
			}
			else
			{
				string text5 = simpleDate.Year.ToString("0000", CultureInfo.InvariantCulture) + simpleDate.Month.ToString("00", CultureInfo.InvariantCulture) + "01";
				text4 = string.Format(CultureInfo.InvariantCulture, " <td align=\"center\"><a href=\"javascript:{0}\" role=\"button\" accesskey=\"{2}\" title=\"{3}\" class=\"{4}\">{1}</a></td>\r", string.Format(CultureInfo.InvariantCulture, "HideUnhide('{0}','{1}','{2}');", new object[3]
				{
					GetDivName(offset),
					GetDivName(offset - 1),
					text5
				}), string.IsNullOrEmpty(m_prevNavText) ? string.Format(CultureInfo.InvariantCulture, m_defaultPrevNavText, new object[3]
				{
					text,
					flag ? m_clusterImage : (m_bNeedDirections ? m_forwardImage : m_backImage),
					text3
				}) : SPHttpUtility.HtmlEncode(m_prevNavText), "&lt;", text, text2);
			}
		}
		else
		{
			text4 = "<td>&#160;</td>";
		}
		SimpleDate simpleDate2 = m_MonthInfo[offset - m_StartMonthOffset + 2];
		string text9;
		if (simpleDate2.Year > -1 && m_bShowNextPrevNavigation)
		{
			SPContext current2 = SPContext.Current;
			bool flag2 = false;
			if (current2 != null && current2.Web != null && current2.Web.UIVersion >= 15)
			{
				flag2 = true;
			}
			string text6 = m_forwardstr + " " + ((picker == "datepicker") ? m_dopt.GetMonthYearString(simpleDate2) : m_dopt.GetYearString(simpleDate2));
			string text7 = ((!flag2) ? "" : (m_bNeedDirections ? "ms-pagearrow-left" : "ms-pagearrow-right"));
			string text8 = ((!flag2) ? "" : (m_bNeedDirections ? "ms-pagearrow-left-icon" : "ms-pagearrow-right-icon"));
			if (offset == m_EndMonthOffset)
			{
				int day2 = m_SelectedDate.Day;
				if (day2 > simpleDate2.Day)
				{
					day2 = simpleDate2.Day;
				}
				text9 = string.Format(CultureInfo.InvariantCulture, " <td align=\"center\"><a href=\"javascript:{0}\" role=\"button\" accesskey=\"{2}\" title=\"{3}\" class=\"{4}\">{1}</a></td>\r", string.Format(CultureInfo.InvariantCulture, GetMoveToDateFormat("{0}"), new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(GetSerializedDayString(simpleDate2)) }), string.IsNullOrEmpty(m_nextNavText) ? string.Format(CultureInfo.InvariantCulture, m_defaultNextNavText, new object[3]
				{
					text6,
					flag2 ? m_clusterImage : (m_bNeedDirections ? m_backImage : m_forwardImage),
					text8
				}) : SPHttpUtility.HtmlEncode(m_nextNavText), "&gt;", text6, text7);
			}
			else
			{
				string text5 = simpleDate2.Year.ToString("0000", CultureInfo.InvariantCulture) + simpleDate2.Month.ToString("00", CultureInfo.InvariantCulture) + "01";
				text9 = string.Format(CultureInfo.InvariantCulture, " <td align=\"center\"><a href=\"javascript:{0}\" role=\"button\" accesskey=\"{2}\" title=\"{3}\" class=\"{4}\">{1}</a></td>\r", string.Format(CultureInfo.InvariantCulture, "HideUnhide('{0}','{1}','{2}');", new object[3]
				{
					GetDivName(offset),
					GetDivName(offset + 1),
					text5
				}), string.IsNullOrEmpty(m_nextNavText) ? string.Format(CultureInfo.InvariantCulture, m_defaultNextNavText, new object[3]
				{
					text6,
					flag2 ? m_clusterImage : (m_bNeedDirections ? m_backImage : m_forwardImage),
					text8
				}) : SPHttpUtility.HtmlEncode(m_nextNavText), "&gt;", text6, text7);
			}
		}
		else
		{
			text9 = "<td>&#160;</td>";
		}
		str.AppendFormat("<div class='ms-picker-header'><table cellpadding=\"0\" cellspacing=\"0\" border=\"0\" class=\"{3}\" ><tr>{0}{1}{2}</tr></table></div><div class='ms-picker-body'>", text4, headerstring, text9, m_cssClassDatePicker);
	}

	private bool RenderWeekHeaderAsHtml(StringBuilder st)
	{
		st.Append("<tr>\r");
		if (m_bShowWeekNumber)
		{
			st.AppendFormat(" <th scope=\"col\" class=\"{0}\" nowrap=\"nowrap\"><abbr aria-label={3} title={3}>&#160;{1}{2}</abbr></th>\r", m_cssClassWeekDayName, "", "", "");
		}
		int num = 0;
		for (int i = 0; i < 7; i++)
		{
			num = (i + m_dopt.FirstDayOfWeek) % 7;
			st.AppendFormat(" <th scope=\"col\" class=\"{0}\" nowrap=\"nowrap\"><abbr aria-label={3} title={3}>&#160;{1}{2}</abbr></th>\r", m_cssClassWeekDayName, m_DayNames[num], "&#160;", string.Format(CultureInfo.InvariantCulture, " \"{0}\" ", new object[1] { m_DayFullNames[num] }));
		}
		st.Append("</tr>\r");
		return true;
	}

	private bool RenderDaysAsHtml(StringBuilder st, ref SimpleDate selectedDate, int monthDays)
	{
		SimpleDate di = selectedDate;
		di.Day = 1;
		bool flag = false;
		int num = SPIntlCal.LocalToJulianDay(m_dopt.CalendarType, ref di, m_dopt.HijriAdjustment);
		int num2 = (num + 1) % 7;
		int firstDayOfWeek = m_dopt.FirstDayOfWeek;
		int num3 = 0;
		int num4 = num;
		if (num2 != firstDayOfWeek)
		{
			num3 = (num2 - firstDayOfWeek + 7) % 7;
			num4 -= num3;
			if (!SPIntlCal.IsSupportedLocalJulianDay(m_dopt.CalendarType, num4))
			{
				di.Year = -1;
			}
			else
			{
				SPIntlCal.JulianDayToLocal(m_dopt.CalendarType, num4, ref di, m_dopt.HijriAdjustment);
			}
		}
		int num5 = 7 * ((monthDays + num3 + 7 - 1) / 7);
		int jDay = num4 + num5 - 1;
		SimpleDate di2 = selectedDate;
		if (!SPIntlCal.IsSupportedLocalJulianDay(m_dopt.CalendarType, jDay))
		{
			di2.Year = -1;
		}
		else
		{
			SPIntlCal.JulianDayToLocal(m_dopt.CalendarType, jDay, ref di2, m_dopt.HijriAdjustment);
		}
		SimpleDate simpleDate = di;
		RenderWeekHeaderAsHtml(st);
		for (int i = 0; i < num5 / 7; i++)
		{
			st.Append("<tr>\r");
			if (m_bShowWeekNumber)
			{
				string dayString;
				int num6;
				if (simpleDate.Year > -1)
				{
					simpleDate = m_dopt.fixYear(simpleDate);
					dayString = GetDayString(simpleDate);
					SimpleDate di3;
					try
					{
						di3 = m_dopt.AddDays(simpleDate, 6);
					}
					catch (ArgumentOutOfRangeException)
					{
						di3 = simpleDate;
					}
					num6 = SPIntlCal.GetWeekNumber(m_dopt.CalendarType, di3, m_dopt.FirstDayOfWeek, m_FirstWeekOfYear);
					if (num6 <= 0)
					{
						SimpleDate di4 = simpleDate;
						di4.Day--;
						num6 = 1 + SPIntlCal.GetWeekNumber(m_dopt.CalendarType, di4, m_dopt.FirstDayOfWeek, m_FirstWeekOfYear);
					}
				}
				else
				{
					SimpleDate di3 = selectedDate;
					di3.Day = 1;
					di3 = m_dopt.fixYear(di3);
					num6 = SPIntlCal.GetWeekNumber(m_dopt.CalendarType, di3, m_dopt.FirstDayOfWeek, m_FirstWeekOfYear);
					dayString = GetDayString(di3);
				}
				st.AppendFormat("<td scope=\"row\" class=\"{0}\" onmouseover=\"this.className='{1}';\" onmouseout=\"this.className='{0}';\">{2}</td>\r", (!flag) ? (m_bNeedDirections ? (m_cssClassWeek + "RTL") : m_cssClassWeek) : (m_bNeedDirections ? (m_cssClassWeekSelected + "RTL") : m_cssClassWeekSelected), m_bNeedDirections ? (m_cssClassWeekSelected + "RTL") : m_cssClassWeekSelected, string.Format(CultureInfo.InvariantCulture, WeekNumberSelectedLink, new object[3]
				{
					m_bNeedDirections ? (m_cssClassWeekBox + "RTL") : m_cssClassWeekBox,
					string.Format(CultureInfo.InvariantCulture, "<acronym title=\"{0}\" >{1}</acronym>", new object[2]
					{
						string.Format(CultureInfo.InvariantCulture, m_acronymstr, new object[1] { num6 }),
						num6
					}),
					SPHttpUtility.EcmaScriptStringLiteralEncode(dayString)
				}));
			}
			for (int j = 0; j < 7; j++)
			{
				simpleDate = m_dopt.fixYear(simpleDate);
				bool flag2 = simpleDate.Month == selectedDate.Month;
				bool isSelected = simpleDate.Year == selectedDate.Year && simpleDate.Month == selectedDate.Month && simpleDate.Day == selectedDate.Day;
				bool flag3 = num4 <= m_maxJDay && num4 >= m_minJDay;
				if ((!m_bShowNotThisMonthDays && !flag2) || simpleDate.Year <= 0)
				{
					st.AppendFormat("<td>&#160;</td>");
				}
				else
				{
					string dayString = GetSerializedDayString(simpleDate);
					string dayChar = m_dopt.GetDayChar(simpleDate.Day);
					string valueToEncode = (flag2 ? (simpleDate.Year.ToString("0000", CultureInfo.InvariantCulture) + simpleDate.Month.ToString("00", CultureInfo.InvariantCulture) + simpleDate.Day.ToString("00", CultureInfo.InvariantCulture)) : "");
					st.AppendFormat(flag3 ? CellFormatTD : "<td class=\"{0}\">{4}</td>\r", GetDayStyle(isSelected, flag2 && flag3, m_Today == simpleDate), m_cssClassDayCenterOn, SPHttpUtility.EcmaScriptStringLiteralEncode(dayString), SPHttpUtility.HtmlEncode(valueToEncode), SPHttpUtility.HtmlEncode(dayChar), m_dateOnly ? m_dayScriptName : m_setDayScriptName, "", m_dopt.GetMonthNames(simpleDate)[simpleDate.Month - 1], " " + m_dopt.GetYearString(simpleDate), CellAccessibleClass);
				}
				simpleDate.Day++;
				if (7 * i + j == num3 - 1)
				{
					simpleDate = selectedDate;
					simpleDate.Day = 1;
				}
				else if (7 * i + j == num3 + monthDays - 1)
				{
					simpleDate = di2;
					simpleDate.Day = 1;
				}
				num4++;
			}
			st.Append("</tr>\r");
		}
		return true;
	}

	private string GetTodayDayString(string todayDate)
	{
		string format = SPResource.GetString(LanguageCulture, "TodayDate");
		return string.Format(CultureInfo.InvariantCulture, format, new object[1] { todayDate });
	}

	private string GetDayStyle(bool isSelected, bool inMonth, bool isToday)
	{
		if (isToday)
		{
			return m_cssClassDayToday;
		}
		if (isSelected)
		{
			return SelectedDayStyle;
		}
		if (!inMonth)
		{
			return m_cssClassDayOtherMonth;
		}
		return m_cssClassDayCenter;
	}

	protected string GetDayString(SimpleDate di)
	{
		return m_dopt.GetShortDateString(di);
	}

	protected string GetISO8601DayString(SimpleDate di)
	{
		return m_dopt.GetISO8601DateString(di);
	}

	protected string GetSerializedDayString(SimpleDate di)
	{
		if (m_dopt.HasIsoDateValue)
		{
			return GetISO8601DayString(di);
		}
		return GetDayString(di);
	}

	private bool RenderTimeAsHtml(StringBuilder st, int colspan, int offset)
	{
		st.AppendFormat(CultureInfo.InvariantCulture, "<tr><td colspan=\"{2}\" class=\"{0}\" dir=\"{3}\"><div>", m_cssClassTFooter, "Pick Time", colspan, SPResource.GetString(LanguageCulture, "DirectionDirValue"));
		StringWriter writer = new StringWriter(st, CultureInfo.InvariantCulture);
		HtmlTextWriter writer2 = new HtmlTextWriter(writer);
		m_hoursDropDown.DataSource = m_dopt.GetHoursString(m_bTime24, hasMinutes: false);
		m_hoursDropDown.SelectedIndex = DateTime.Hour;
		m_hoursDropDown.DataBind();
		m_hoursDropDown.ID = m_hoursDropDownID + offset.ToString(CultureInfo.InvariantCulture);
		m_hoursDropDown.RenderControl(writer2);
		m_hoursDropDown.Visible = false;
		m_minutesDropDown.ID = m_minutesDropDownID + offset.ToString(CultureInfo.InvariantCulture);
		m_minutesDropDown.RenderControl(writer2);
		m_minutesDropDown.SelectedIndex = DateTime.Minute / 5;
		m_hoursDropDown.Visible = true;
		m_DoneButton.OnClientClick = "ClickDayTime(\"" + GetSerializedDayString(m_SelectedDate) + "\"," + offset + "); return false;";
		m_DoneButton.RenderControl(writer2);
		st.Append("</div></td></tr>");
		return true;
	}

	protected bool RenderFooterAsHtml(StringBuilder st, int colspan)
	{
		if (!m_bShowFooter)
		{
			return true;
		}
		string text = "";
		SPContext current = SPContext.Current;
		text = ((current == null || current.Web == null || current.Web.UIVersion > 3) ? "<a" : "<a style=\"text-decoration: none\"");
		text = text + " href=\"#\" onclick=\"var ifrm = GetIframe(); if (ifrm != null) ifrm.firstUp = true; " + GetMoveToDateFormat("{0}") + " return false;\">{1}</a>";
		string serializedDayString = GetSerializedDayString(m_Today);
		string todayDate = string.Format(CultureInfo.InvariantCulture, text, new object[2]
		{
			SPHttpUtility.EcmaScriptStringLiteralEncode(serializedDayString),
			SPHttpUtility.HtmlEncode(m_dopt.GetDowLongDateString(m_Today))
		});
		st.AppendFormat("<tr><td colspan=\"{2}\" class=\"{0}\" dir=\"{3}\"><div>{1}</div></td></tr>", m_cssClassFooter + " " + m_cssClassTextSmall, GetTodayDayString(todayDate), colspan, SPResource.GetString(LanguageCulture, "DirectionDirValue"));
		return true;
	}
}
