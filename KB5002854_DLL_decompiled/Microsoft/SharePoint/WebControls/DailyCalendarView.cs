using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DailyCalendarView : SPCalendarBase
{
	private const int c_iVisibleHours = 24;

	private const string m_tdSingleEvent = "<td class=\"{0}\" {1} >{2}</td>\r";

	private const string m_tdStartEvent = "<td class=\"{0}\" {1} {2} >\r";

	private const string m_tdTopFormat = "<td class=\"ms-calTop\" {0} >&#160;{1}&#160;</td>\r";

	private const string m_daySpanFormat = "<span style=\"cursor:hand;\" onmouseover=\"HighlightText(this, 'red');\" onmouseout=\"HighlightText(this, '');\" {0}  >{1}</span>\r";

	private const string m_tdTableEnd = "</table></td>\r";

	private const string m_openGridTD = "<td class=\"{0}\" >\r";

	private const string m_openTDUpperBorder = "ms-cal-upper-border";

	private const string m_tableOpenWithDate = "<table _date=\"{1}\" width=\"100%\" class=\"ms-cal-gempty\" cellpadding=\"0\" cellspacing=\"0\" summary=\"{0}\">\r";

	private const string m_daythformat = " <td class=\"{0}\" ><span nowrap=\"nowrap\">{1}</span></td>\r";

	private const string m_startTRwTable = "<tr><td><table cellpadding=\"0\" cellspacing=\"0\"><tr>";

	private const string m_startTRTable = "<tr><td><table cellpadding=\"0\" cellspacing=\"0\" >";

	private const string m_endTRwTable = "</tr></table></td></tr>";

	private const string m_endTRTable = "</tr></table></td></tr>";

	private const string m_styleTime = "ms-cal-time";

	private const string m_styleAllDayEvent = "ms-cal-alldayevent";

	private const string m_allDayTimeGridCellFormat = "<td class=\"{0}\">&#160;</td>";

	private const string m_allDayFormat = "<tr >{0}<td class=\"{1}\" {3}>{2}</td></tr>";

	private const string m_eHourFormat = "<td class=\"{0}\" {3} ><div class=\"{1}\">{2}</div></td>\r";

	private const string m_clicktime = " onclick=\"javascript:CoreInvoke('ClickTime','{2}','{0}:{1}');return false;\" target=\"_self\"";

	private const string m_clickdaytime = " onclick=\"CoreInvoke('NewItemDT','{2}','{3}','{0}:{1}');return false;\" target=\"_self\"";

	private const string m_styleHourEvent = "ms-cal-dayhour";

	private const string m_styleHalfHourEvent = "ms-cal-dayhalfhour";

	private const string m_calEventFormat = "<td class=\"{0}\" {1} {2} > ";

	private string m_Suffix = string.Empty;

	private string m_BottomSuffix = "B";

	private int m_maxEventsPerDay = 29;

	private int? m_VisibleStartHour;

	private int? m_VisibleEndHour;

	internal string m_NonWorkHourClass = "ms-cal-noworkhour";

	internal string m_WorkHourClass = "ms-cal-workhour";

	internal string m_NonWorkHourClassEvent = "ms-cal-enoworkhour";

	internal string m_WorkHourClassEvent = "ms-cal-eworkhour";

	internal string m_WorkHourClassEventSunday = "ms-cal-enoworkday";

	internal string m_WorkHourClassEventMonday = "ms-cal-eworkday";

	private bool m_bShowAllDayEvents = true;

	private bool m_bShowDayHeader = true;

	private int m_iSlotsPerHour = 2;

	private ArrayList m_ListAllDayEvents = new ArrayList();

	private ArrayList m_ListMultiDaysEvents = new ArrayList();

	private int m_iSlotSize;

	private int m_iHalfLineSlot;

	private int m_iMaxColumnsInGrid;

	private int m_iTimeSlots;

	private string m_firstHourFormat = "<td class=\"ms-cal-weekedge\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"5\" height=\"1\" alt='' /></td><th scope=\"row\" class=\"{0}\"  onmouseover=\"this.className = '{0}over';\" onmouseout=\"this.className = '{0}';\" {3} ><nobr>{2}</nobr></th>";

	private string m_QuarterHourFormat = "<td class=\"ms-cal-weekedge\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"5\" height=\"1\" alt='' /></td><th scope=\"row\" class=\"{0}\"  onmouseover=\"this.className = '{0}over';\" onmouseout=\"this.className = '{0}';\" >&#160;</th>\r";

	private string m_strheightImage = "<img border=\"0\" src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"1\" height=\"25\" alt='' />";

	public int ConcurrentEventsPerDay
	{
		get
		{
			return m_maxEventsPerDay;
		}
		set
		{
			if (value > 0 && value < 1025)
			{
				m_maxEventsPerDay = value;
			}
		}
	}

	protected int VisibleStartHour
	{
		get
		{
			return m_VisibleStartHour ?? 0;
		}
		set
		{
			m_VisibleStartHour = value;
		}
	}

	protected int VisibleEndHour
	{
		get
		{
			return m_VisibleEndHour ?? 23;
		}
		set
		{
			m_VisibleEndHour = value;
		}
	}

	public bool ShowDayHeader
	{
		get
		{
			return m_bShowDayHeader;
		}
		set
		{
			m_bShowDayHeader = value;
		}
	}

	public bool ShowAllDayEvents
	{
		get
		{
			return m_bShowAllDayEvents;
		}
		set
		{
			m_bShowAllDayEvents = value;
		}
	}

	protected int SlotsPerHour => m_iSlotsPerHour;

	protected IList ListAllDayEvents => m_ListAllDayEvents;

	protected IList ListMultiDaysEvents => m_ListMultiDaysEvents;

	protected int MaxColumnsInGrid => m_iMaxColumnsInGrid;

	private bool IsWorkDay
	{
		get
		{
			if (m_SelectedDate.Year == -1)
			{
				return false;
			}
			return m_DateOptions.IsWorkDay((m_jdayStart + 1) % 7);
		}
	}

	protected string StyleTime => "ms-cal-time" + m_Suffix;

	protected string StyleAllDayEvent => "ms-cal-alldayevent" + m_Suffix;

	protected string AllDayTimeGridCellFormat => "<td class=\"{0}\">&#160;</td>";

	protected string ClickTime => " onclick=\"javascript:CoreInvoke('ClickTime','{2}','{0}:{1}');return false;\" target=\"_self\"";

	private string WorkHourEventClass
	{
		get
		{
			if (IsWorkDay)
			{
				return m_WorkHourClassEventMonday;
			}
			return m_WorkHourClassEventSunday;
		}
	}

	protected string CalEventFormat => "<td class=\"{0}\" {1} {2} > ";

	protected override void RenderCalendar(HtmlTextWriter output)
	{
		m_Suffix = (base.IsCalendarRightToLeft ? "RTL" : "");
		InitCalendar();
		m_writer = output;
		m_writer.Write(BuildDayDHTML());
	}

	protected void InitGrid()
	{
		InitGrid(bAllEvents: true);
	}

	internal void InitGrid(bool bAllEvents)
	{
		m_iMaxColumnsInGrid = 1;
		if (!m_VisibleStartHour.HasValue)
		{
			m_VisibleStartHour = ((base.WorkDayStartHour > 0) ? (base.WorkDayStartHour - 1) : base.WorkDayStartHour);
		}
		if (!m_VisibleEndHour.HasValue)
		{
			m_VisibleEndHour = ((base.WorkDayEndHour < 23) ? (base.WorkDayEndHour + 1) : base.WorkDayEndHour);
		}
		m_iHalfLineSlot = m_iSlotsPerHour / 2;
		m_iSlotSize = 60 / m_iSlotsPerHour;
		m_iTimeSlots = 24 * m_iSlotsPerHour;
		m_ChannelGrid = Array.CreateInstance(typeof(DailyTimeSlotRow), m_iTimeSlots);
		TimeSlotItem timeSlotItem = new TimeSlotItem(0, 0, null);
		InitDate();
		foreach (Control control in Controls)
		{
			if (!(control is SPCalendarItemContainer))
			{
				continue;
			}
			SPCalendarItemContainer sPCalendarItemContainer = (SPCalendarItemContainer)control;
			ISPCalendarItem iSPCalendarItem = (ISPCalendarItem)sPCalendarItemContainer.DataItem;
			SimpleDate di = new SimpleDate(iSPCalendarItem.StartDate.Year, iSPCalendarItem.StartDate.Month, iSPCalendarItem.StartDate.Day);
			SimpleDate di2 = ((iSPCalendarItem.EndDate.Year == 1) ? di : new SimpleDate(iSPCalendarItem.EndDate.Year, iSPCalendarItem.EndDate.Month, iSPCalendarItem.EndDate.Day));
			bool flag = isMultiDayEvent(iSPCalendarItem);
			bool flag2 = isSpecialMultidayCase(iSPCalendarItem);
			bool flag3 = isSpecialCaseEndDate(iSPCalendarItem);
			int num = SPIntlCal.LocalToJulianDay((SPCalendarType)iSPCalendarItem.CalendarType, ref di, m_DateOptions.HijriAdjustment);
			int num2 = SPIntlCal.LocalToJulianDay((SPCalendarType)iSPCalendarItem.CalendarType, ref di2, m_DateOptions.HijriAdjustment);
			if (num > m_jdayStart || m_jdayEnd > num2 || (flag3 && num2 == m_jdayEnd) || (!bAllEvents && (iSPCalendarItem.IsAllDayEvent || flag)))
			{
				continue;
			}
			TimeSlotItem obj = new TimeSlotItem(1, 1, sPCalendarItemContainer);
			setCalendarItemProperties(ref obj, isMultiDayEvent(iSPCalendarItem), m_jdayStart == num, m_jdayEnd == num2);
			if (iSPCalendarItem.IsAllDayEvent)
			{
				m_ListAllDayEvents.Add(sPCalendarItemContainer);
				if (sPCalendarItemContainer.DataBinding)
				{
					sPCalendarItemContainer.DataBind();
				}
				continue;
			}
			if (flag)
			{
				m_ListMultiDaysEvents.Add(obj.CalendarItem);
				if (sPCalendarItemContainer.DataBinding)
				{
					sPCalendarItemContainer.DataBind();
				}
				continue;
			}
			m_VisibleStartHour = ((m_VisibleStartHour > iSPCalendarItem.StartDate.Hour) ? new int?(iSPCalendarItem.StartDate.Hour) : m_VisibleStartHour);
			DateTime dateTime;
			DateTime dateTime2;
			if (flag2 && num2 == m_jdayEnd)
			{
				m_VisibleEndHour = ((m_VisibleEndHour < iSPCalendarItem.EndDate.Hour) ? new int?(iSPCalendarItem.EndDate.Hour) : m_VisibleEndHour);
				m_VisibleStartHour = 0;
				dateTime = new DateTime(iSPCalendarItem.EndDate.Year, iSPCalendarItem.EndDate.Month, iSPCalendarItem.EndDate.Day, 0, 0, 0, new GregorianCalendar());
				dateTime2 = iSPCalendarItem.EndDate;
			}
			else if (flag3 || flag2)
			{
				m_VisibleEndHour = 23;
				dateTime = iSPCalendarItem.StartDate;
				dateTime2 = new DateTime(iSPCalendarItem.StartDate.Year, iSPCalendarItem.StartDate.Month, iSPCalendarItem.StartDate.Day, 23, 59, 0, new GregorianCalendar());
			}
			else
			{
				m_VisibleEndHour = ((m_VisibleEndHour < iSPCalendarItem.EndDate.Hour) ? new int?(iSPCalendarItem.EndDate.Hour) : m_VisibleEndHour);
				dateTime2 = iSPCalendarItem.EndDate;
				dateTime = iSPCalendarItem.StartDate;
			}
			int num3 = dateTime.Hour * m_iSlotsPerHour + dateTime.Minute / m_iSlotSize;
			TimeSpan timeSpan = dateTime2 - dateTime;
			int num4 = (int)(timeSpan.TotalMinutes / (double)m_iSlotSize + (double)((timeSpan.TotalMinutes % (double)m_iSlotSize > 0.0) ? 1 : 0));
			if (num4 == 0)
			{
				num4 = 1;
			}
			sPCalendarItemContainer.MultiLineBreak = ((num4 > 1) ? "<br />" : "");
			obj = new TimeSlotItem(num4, 1, sPCalendarItemContainer);
			for (int i = 0; i < num4; i++)
			{
				int index = num3 + i;
				DailyTimeSlotRow dailyTimeSlotRow = (DailyTimeSlotRow)m_ChannelGrid.GetValue(index);
				if (dailyTimeSlotRow == null)
				{
					dailyTimeSlotRow = new DailyTimeSlotRow(0, new ArrayList());
				}
				if (dailyTimeSlotRow.CountItems + 1 <= m_maxEventsPerDay)
				{
					dailyTimeSlotRow.CountItems++;
					if (m_iMaxColumnsInGrid < dailyTimeSlotRow.CountItems)
					{
						m_iMaxColumnsInGrid = dailyTimeSlotRow.CountItems;
					}
					dailyTimeSlotRow.ColumnItems.Add(obj);
					m_ChannelGrid.SetValue(dailyTimeSlotRow, index);
					obj = timeSlotItem;
				}
			}
		}
		if (m_iMaxColumnsInGrid <= 1)
		{
			return;
		}
		foreach (DailyTimeSlotRow item in m_ChannelGrid)
		{
			if (item != null)
			{
				TimeSlotItem obj = (TimeSlotItem)item.ColumnItems[item.ColumnItems.Count - 1];
				if (obj.CalendarItem != null)
				{
					obj.ColumnSpan = m_iMaxColumnsInGrid - item.ColumnItems.Count + 1;
				}
			}
		}
	}

	private void InitDate()
	{
		m_startDate = m_SelectedDate;
		m_endDate = m_startDate;
		m_jdayStart = ((m_startDate.Year == -1) ? (-1) : SPIntlCal.LocalToJulianDay(m_DateOptions.CalendarType, ref m_startDate, m_DateOptions.HijriAdjustment));
		m_jdayEnd = m_jdayStart;
	}

	internal override string AjaxTable(DateOptions dateOpt, string newFormUrl)
	{
		InitRenderTable(dateOpt, newFormUrl, 0, 23);
		return RenderEmptyTable();
	}

	private string RenderEmptyTable()
	{
		InitGrid();
		StringBuilder str = new StringBuilder();
		str.AppendFormat("<table _date=\"{1}\" width=\"100%\" class=\"ms-cal-gempty\" cellpadding=\"0\" cellspacing=\"0\" summary=\"{0}\">\r", SPResource.GetString("CalendarDailySummaryText"), SPHttpUtility.EcmaScriptStringLiteralEncode(m_DateOptions.GetShortDateString(m_SelectedDate)));
		RenderAllDayRow(str);
		RenderEvents(ref str);
		str.Append("</table>\r");
		return str.ToString();
	}

	private void InitRenderTable(DateOptions dateOpt, string newItemFormUrl, int visibleStartHour, int visibleEndHour)
	{
		VisibleStartHour = visibleStartHour;
		VisibleEndHour = visibleEndHour;
		base.NewItemFormUrl = newItemFormUrl;
		m_DateOptions = dateOpt;
		m_Today = m_DateOptions.Today;
		m_SelectedDate = m_DateOptions.SelectedDate;
		m_FullDayNames = m_DateOptions.DayNames;
		m_DayNames = m_DateOptions.GetShortDayAbbreviation();
		m_ShortDayNames = m_DateOptions.GetDaysSuperShortAbbreviation();
		m_MonthDays = SPIntlCal.DaysInLocalMonth(m_DateOptions.CalendarType, ref m_SelectedDate, m_DateOptions.HijriAdjustment);
	}

	private string BuildDayDHTML()
	{
		InitGrid();
		StringBuilder str = new StringBuilder();
		str.AppendFormat("<table width=\"100%\" class=\"ms-cal-gempty\" cellpadding=\"0\" cellspacing=\"0\" summary=\"{0}\">\r", SPResource.GetString("CalendarDailySummaryText"));
		RenderAllDayEvents(ref str);
		RenderEvents(ref str);
		str.Append("</table>\r");
		return str.ToString();
	}

	private void RenderAllDayRow(StringBuilder str)
	{
		string format = "<tr style=\"display:none;\"><td class=\"ms-cal-weekedge\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"5\" height=\"1\" alt='' /></td>{0}";
		string value = "<td class=\"ms-cal-wemptycell\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"1\" height=\"1\" alt='' />";
		str.AppendFormat(CultureInfo.InvariantCulture, format, new object[1] { string.Format(CultureInfo.InvariantCulture, "<td class=\"{0}\">&#160;</td>", new object[1] { "ms-cal-time" + m_Suffix }) });
		str.Append(value);
		str.Append("</td></tr>\r");
	}

	protected virtual void RenderAllDayEvents(ref StringBuilder str)
	{
		if (!m_bShowAllDayEvents || m_ListAllDayEvents.Count + m_ListMultiDaysEvents.Count == 0)
		{
			return;
		}
		_ = m_ListAllDayEvents.Count;
		_ = m_ListMultiDaysEvents.Count;
		int index = 2;
		string format = "<tr><td class=\"ms-cal-weekedge\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"5\" height=\"1\" alt='' /></td>{0}<td class=\"{1}\" {2}>";
		ArrayList arrayList = new ArrayList(2);
		arrayList.Add(m_ListAllDayEvents);
		arrayList.Add(m_ListMultiDaysEvents);
		while (index-- > 0)
		{
			foreach (object item in (ArrayList)arrayList[index])
			{
				str.AppendFormat(format, string.Format("<td class=\"{0}\">&#160;</td>", "ms-cal-time" + m_Suffix), "ms-cal-alldayevent" + m_Suffix, $" colspan=\"{m_iMaxColumnsInGrid + 2}\" ");
				OutputCalendarItem(ref str, (SPCalendarItemContainer)item);
				str.Append("</td></tr>\r");
			}
		}
	}

	protected void GetFormatStyleLine(out string format, out string style, out string hour, int row, int slotRow, bool bEventRow)
	{
		format = "";
		style = "";
		hour = "";
		bool flag = row % m_iSlotsPerHour == m_iHalfLineSlot;
		m_Suffix = (base.IsCalendarRightToLeft ? "RTL" : "");
		string text;
		if (!bEventRow)
		{
			hour = "&#160;";
			int num = VisibleStartHour + slotRow;
			if (!flag)
			{
				if (!base.Time24)
				{
					hour = m_DateOptions.Get12Hours()[num] + "&#160;";
					text = null;
					if (num != 12)
					{
						int num2 = num;
						int? visibleStartHour = m_VisibleStartHour;
						if (num2 != visibleStartHour.GetValueOrDefault() || !visibleStartHour.HasValue || num <= 12)
						{
							int num3 = num;
							int? visibleStartHour2 = m_VisibleStartHour;
							if (num3 == visibleStartHour2.GetValueOrDefault() && visibleStartHour2.HasValue && num < 12)
							{
								text = m_DateOptions.AMDesignator;
							}
							goto IL_0107;
						}
					}
					text = m_DateOptions.PMDesignator;
					goto IL_0107;
				}
				hour = num + "&#160;&#160;";
			}
		}
		goto IL_014e;
		IL_0107:
		if (!string.IsNullOrEmpty(text))
		{
			if (m_DateOptions.TimePattern12Hour != null && m_DateOptions.TimePattern12Hour[0] == 't')
			{
				hour = text + hour;
			}
			else
			{
				hour += text;
			}
		}
		goto IL_014e;
		IL_014e:
		if (row % m_iSlotsPerHour == 0)
		{
			format = (bEventRow ? "<td class=\"{0}\" {3} ><div class=\"{1}\">{2}</div></td>\r" : m_firstHourFormat);
			style = (bEventRow ? "ms-cal-dayhour" : "");
		}
		else if (flag)
		{
			format = (bEventRow ? "<td class=\"{0}\" {3} ><div class=\"{1}\">{2}</div></td>\r" : m_firstHourFormat);
			style = (bEventRow ? "ms-cal-dayhalfhour" : "halfhour");
		}
		else
		{
			format = (bEventRow ? "<td class=\"{0}\" {3} ><div class=\"{1}\">{2}</div></td>\r" : m_QuarterHourFormat);
			style = (bEventRow ? "ms-cal-dayhalfhour" : "halfhour");
		}
		style += (bEventRow ? m_Suffix : "");
	}

	protected virtual void RenderEvent(ref StringBuilder str, string className, string classNameTime, string classNameTimeGrid, int slotRow, int row, string url)
	{
		string hour = "";
		str.Append("<tr>\r");
		GetFormatStyleLine(out var format, out var style, out hour, row, slotRow, bEventRow: false);
		str.AppendFormat(format, classNameTimeGrid + ((slotRow + row == 0) ? "F" : "") + style, string.Empty, hour, (!string.IsNullOrEmpty(url)) ? string.Format(CultureInfo.InvariantCulture, " onclick=\"javascript:CoreInvoke('ClickTime','{2}','{0}:{1}');return false;\" target=\"_self\"", new object[3]
		{
			m_VisibleStartHour + slotRow,
			"00",
			SPHttpUtility.UrlPathEncodeEx(url, allowHashParameter: true)
		}) : string.Empty, url, classNameTimeGrid + ((slotRow + row == 0) ? "F" : ""));
		AppendEvents(ref str, className + ((slotRow + row == 0) ? "F" : ""), slotRow, row, m_ChannelGrid, m_iMaxColumnsInGrid, 1);
		str.Append("</tr>\r");
	}

	private void RenderEvents(ref StringBuilder str)
	{
		string text = "";
		string text2 = base.NewItemFormUrl;
		if (!string.IsNullOrEmpty(text2) && text2[0] != '/')
		{
			text2 = "/" + text2;
		}
		int num = VisibleEndHour - VisibleStartHour + 1;
		string text3 = m_WorkHourClass + m_Suffix;
		for (int i = 0; i < num; i++)
		{
			string text4;
			if (IsInsideWorkHour(i))
			{
				text4 = m_NonWorkHourClass + m_Suffix;
				text = m_NonWorkHourClassEvent + m_Suffix;
			}
			else
			{
				text4 = m_WorkHourClass + m_Suffix;
				text = WorkHourEventClass + m_Suffix;
			}
			for (int j = 0; j < m_iSlotsPerHour; j++)
			{
				if (i == num - 1 && j == m_iSlotsPerHour - 1)
				{
					text4 += m_BottomSuffix;
					text += m_BottomSuffix;
					text3 += m_BottomSuffix;
				}
				RenderEvent(ref str, text, text4, text3, i, j, text2);
			}
		}
	}

	private bool IsInsideWorkHour(int iSlotRow)
	{
		if (!(m_VisibleStartHour + iSlotRow < base.WorkDayStartHour))
		{
			return m_VisibleStartHour + iSlotRow >= base.WorkDayEndHour;
		}
		return true;
	}

	protected void AppendEvents(ref StringBuilder str, string className, int slot, int row, Array channels, int maxColumns, int tabIndex)
	{
		if (maxColumns > m_maxEventsPerDay)
		{
			maxColumns = m_maxEventsPerDay;
		}
		string hour = "";
		GetFormatStyleLine(out var format, out var style, out hour, row, slot, bEventRow: true);
		DailyTimeSlotRow dailyTimeSlotRow = (DailyTimeSlotRow)channels.GetValue((VisibleStartHour + slot) * m_iSlotsPerHour + row);
		str.AppendFormat(format, className, style + "F", m_strheightImage, string.Empty);
		int i;
		if (dailyTimeSlotRow == null)
		{
			for (i = 0; i < maxColumns + 1; i++)
			{
				str.AppendFormat(format, className, style, m_strheightImage, string.Empty);
			}
			return;
		}
		ArrayList columnItems = dailyTimeSlotRow.ColumnItems;
		if (columnItems == null)
		{
			return;
		}
		i = 0;
		while (i < maxColumns + 1)
		{
			if (i < columnItems.Count)
			{
				TimeSlotItem ItemSlot = (TimeSlotItem)columnItems[i];
				if (ItemSlot.CalendarItem != null)
				{
					AppendTDWithEvent(ref str, ref ItemSlot, ref i, className, tabIndex);
				}
				else
				{
					i++;
				}
			}
			else
			{
				str.AppendFormat(format, className, style, m_strheightImage, string.Empty);
				i++;
			}
		}
	}

	protected virtual void AppendTDWithEvent(ref StringBuilder str, ref TimeSlotItem ItemSlot, ref int nextColumn, string style, int tabIndex)
	{
		nextColumn += ItemSlot.ColumnSpan;
		str.AppendFormat(CultureInfo.InvariantCulture, "<td class=\"{0}\" {1} {2} > ", new object[3]
		{
			style,
			(ItemSlot.RowSpan > 1) ? string.Format(CultureInfo.InvariantCulture, " rowspan=\"{0}\" ", new object[1] { ItemSlot.RowSpan }) : "",
			(ItemSlot.ColumnSpan > 1) ? string.Format(CultureInfo.InvariantCulture, " colspan=\"{0}\" ", new object[1] { ItemSlot.ColumnSpan }) : ""
		});
		ItemSlot.CalendarItem.TabIndex = tabIndex;
		if (ItemSlot.CalendarItem.DataBinding)
		{
			ItemSlot.CalendarItem.DataBind();
		}
		OutputCalendarItem(ref str, ItemSlot.CalendarItem);
		str.Append("</td>\r");
	}
}
