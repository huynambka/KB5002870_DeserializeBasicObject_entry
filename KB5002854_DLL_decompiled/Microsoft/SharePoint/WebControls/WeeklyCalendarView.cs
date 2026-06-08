using System;
using System.Collections;
using System.ComponentModel;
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
public class WeeklyCalendarView : DailyCalendarView
{
	private const string m_styleTime = "ms-cal-time";

	private const string m_styleEmptyCell = "ms-cal-wemptycell";

	private const string m_sRTL = "RTL";

	private const string m_sL = "L";

	private const string m_startWeeklyHeader = "<tr><td><table width=\"100%\" cellpadding=\"0\" cellspacing=\"0\">\r";

	private const string m_formatWeeklyHeader = "<td class=\"{0}\"  nowrap=\"nowrap\"> {1} - {2} </td>\r";

	private const string m_endWeeklyHeader = "</table></td></tr>\r";

	private Array m_FullGrid;

	private bool m_bWorkWeek;

	private bool m_bShowWeekHeader = true;

	private Array m_AllDayEvents;

	private int m_AllDayEventsCounter;

	internal Array m_WeekDaysArray;

	private string m_Suffix = string.Empty;

	private string m_BottomSuffix = "B";

	protected Array FullGrid => m_FullGrid;

	protected IList AllDayEvents => m_AllDayEvents;

	protected int AllDayEventsCounter => m_AllDayEventsCounter;

	protected IList WeekDaysArray => m_WeekDaysArray;

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue(false)]
	[Description("When WorkWeek property is set to true - this indicates 5 days view")]
	public bool IsWorkWeek
	{
		get
		{
			return m_bWorkWeek;
		}
		set
		{
			m_bWorkWeek = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue(true)]
	[Description("Show header with Weekly Date's range.")]
	public bool ShowWeekHeader
	{
		get
		{
			return m_bShowWeekHeader;
		}
		set
		{
			m_bShowWeekHeader = value;
		}
	}

	private void InitEmptyTable(DateOptions dateOpt, string newItemFormUrl, int visibleStartHour, int visibleEndHour)
	{
		m_Suffix = (base.IsCalendarRightToLeft ? "RTL" : "");
		base.VisibleStartHour = visibleStartHour;
		base.VisibleEndHour = visibleEndHour;
		base.NewItemFormUrl = newItemFormUrl;
		m_DateOptions = dateOpt;
		m_Today = m_DateOptions.Today;
		m_SelectedDate = m_DateOptions.SelectedDate;
		m_FullDayNames = m_DateOptions.DayNames;
		m_DayNames = m_DateOptions.GetShortDayAbbreviation();
		m_ShortDayNames = m_DateOptions.GetDaysSuperShortAbbreviation();
		m_MonthDays = SPIntlCal.DaysInLocalMonth(m_DateOptions.CalendarType, ref m_SelectedDate, m_DateOptions.HijriAdjustment);
		InitWeekRange();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("<table width=\"100%\" class=\"ms-cal-gempty\" cellpadding=\"0\" cellspacing=\"0\" summary=\"{0}\">\r", SPResource.GetString("CalendarWeekSummaryText"));
		CreateFullGrid();
		SimpleDate selectedDate = m_SelectedDate;
		for (int i = 0; i < m_totalDays; i++)
		{
			m_SelectedDate = (SimpleDate)m_WeekDaysArray.GetValue(i);
			bool flag = m_SelectedDate.Year == -1;
			int num = (flag ? (-1) : SPIntlCal.LocalToJulianDay(m_DateOptions.CalendarType, ref m_SelectedDate, m_DateOptions.HijriAdjustment));
			InitGrid(bAllEvents: false);
			m_FullGrid.SetValue(new WeeklyDaySlot(base.MaxColumnsInGrid, m_ChannelGrid, selectedDate == m_SelectedDate, !flag && m_DateOptions.IsWorkDay((num + 1) % 7)), i);
		}
		m_SelectedDate = selectedDate;
		base.VisibleStartHour = visibleStartHour;
		base.VisibleEndHour = visibleEndHour;
	}

	internal override string AjaxTable(DateOptions dateOpt, string newFormUrl)
	{
		InitEmptyTable(dateOpt, newFormUrl, 0, 23);
		StringBuilder str = new StringBuilder();
		str.AppendFormat("<table width=\"100%\" class=\"ms-cal-gempty\" cellpadding=\"0\" cellspacing=\"0\" summary=\"{0}\">\r", SPResource.GetString("CalendarWeekSummaryText"));
		RenderDaysHeader(str);
		RenderEmptyAllWeekEventsRow(str);
		BuildWeekDHTML(ref str);
		str.Append("</table>\r");
		return str.ToString();
	}

	private void RenderEmptyAllWeekEventsRow(StringBuilder str)
	{
		string format = "<tr style=\"display:none;\"><td class=\"ms-cal-weekedge\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"5\" height=\"1\" alt='' /></td><td class=\"{0}\">&#160;</td>\r";
		string text = "<img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"1\" height=\"1\"/>";
		str.AppendFormat(CultureInfo.InvariantCulture, format, new object[1] { "ms-cal-time" + m_Suffix });
		for (int i = 0; i < m_totalDays; i++)
		{
			str.AppendFormat(CultureInfo.InvariantCulture, "<td class=\"{0}\" {1}>{2}&#160;</td>\r", new object[3]
			{
				"ms-cal-wemptycell" + ((i == 0) ? "L" : ""),
				string.Format(CultureInfo.InvariantCulture, " colspan=\"{0}\" ", new object[1] { 3 }),
				text
			});
		}
		str.Append("</tr>\r");
	}

	protected void CreateFullGrid()
	{
		m_FullGrid = Array.CreateInstance(typeof(WeeklyDaySlot), m_totalDays);
	}

	protected override void RenderCalendar(HtmlTextWriter output)
	{
		m_writer = output;
		m_Suffix = (base.IsCalendarRightToLeft ? "RTL" : "");
		InitCalendar();
		InitWeekRange();
		InitAllWeekEventArray();
		StringBuilder str = new StringBuilder();
		str.AppendFormat("<table width=\"100%\" class=\"ms-cal-gempty\" cellpadding=\"0\" cellspacing=\"0\" summary=\"{0}\">\r", SPResource.GetString("CalendarWeekSummaryText"));
		CreateFullGrid();
		SimpleDate selectedDate = m_SelectedDate;
		int num = ((base.WorkDayStartHour > 0) ? (base.WorkDayStartHour - 1) : base.WorkDayStartHour);
		int num2 = ((base.WorkDayEndHour < 23) ? (base.WorkDayEndHour + 1) : base.WorkDayEndHour);
		for (int i = 0; i < m_totalDays; i++)
		{
			m_SelectedDate = (SimpleDate)m_WeekDaysArray.GetValue(i);
			bool flag = m_SelectedDate.Year == -1;
			int num3 = (flag ? (-1) : SPIntlCal.LocalToJulianDay(m_DateOptions.CalendarType, ref m_SelectedDate, m_DateOptions.HijriAdjustment));
			InitGrid(bAllEvents: false);
			num = ((base.VisibleStartHour < num) ? base.VisibleStartHour : num);
			num2 = ((base.VisibleEndHour > num2) ? base.VisibleEndHour : num2);
			m_FullGrid.SetValue(new WeeklyDaySlot(base.MaxColumnsInGrid, m_ChannelGrid, selectedDate == m_SelectedDate, !flag && m_DateOptions.IsWorkDay((num3 + 1) % 7)), i);
		}
		m_SelectedDate = selectedDate;
		base.VisibleStartHour = num;
		base.VisibleEndHour = num2;
		RenderDaysHeader(str);
		RenderAllWeekEvents(str);
		BuildWeekDHTML(ref str);
		str.Append("</table>\r");
		m_writer.Write(str);
	}

	protected void InitWeekRange()
	{
		m_startDate = m_SelectedDate;
		int num = SPIntlCal.LocalToJulianDay(m_DateOptions.CalendarType, ref m_startDate, m_DateOptions.HijriAdjustment);
		int num2 = (num + 1) % 7;
		int firstDayOfWeek = m_DateOptions.FirstDayOfWeek;
		m_preDays = 0;
		m_jdayStart = num;
		if (num2 != firstDayOfWeek)
		{
			m_preDays = (num2 - firstDayOfWeek + 7) % 7;
			m_jdayStart -= m_preDays;
		}
		if (IsWorkWeek)
		{
			num2 = (m_jdayStart + 1) % 7;
			if (num2 != 1)
			{
				m_jdayStart += num2 - 1;
			}
			m_totalDays = 5;
		}
		else
		{
			m_totalDays = 7;
		}
		try
		{
			SPIntlCal.JulianDayToLocal(m_DateOptions.CalendarType, m_jdayStart, ref m_startDate, m_DateOptions.HijriAdjustment);
		}
		catch
		{
			m_startDate.Year = -1;
		}
		m_jdayEnd = m_jdayStart + m_totalDays - 1;
		m_endDate = m_SelectedDate;
		try
		{
			SPIntlCal.JulianDayToLocal(m_DateOptions.CalendarType, m_jdayEnd, ref m_endDate, m_DateOptions.HijriAdjustment);
		}
		catch
		{
			m_endDate.Year = -1;
		}
		if (m_WeekDaysArray == null)
		{
			m_WeekDaysArray = Array.CreateInstance(typeof(SimpleDate), m_totalDays);
		}
		SimpleDate di = m_startDate;
		for (int i = 0; i < m_totalDays; i++)
		{
			try
			{
				if (m_startDate.Year > -1)
				{
					m_WeekDaysArray.SetValue(m_DateOptions.AddDays(m_startDate, i), i);
					continue;
				}
				SPIntlCal.JulianDayToLocal(m_DateOptions.CalendarType, m_jdayStart + i, ref di, m_DateOptions.HijriAdjustment);
				m_WeekDaysArray.SetValue(di, i);
			}
			catch (Exception)
			{
				di.Year = -1;
				m_WeekDaysArray.SetValue(di, i);
			}
		}
	}

	protected void InitAllWeekEventArray()
	{
		int index = 2;
		m_AllDayEvents = Array.CreateInstance(typeof(ArrayList), m_totalDays);
		ArrayList arrayList = new ArrayList(2);
		arrayList.Add(AllDayItems);
		arrayList.Add(MultiDaysItems);
		while (index-- > 0)
		{
			foreach (object item in (ArrayList)arrayList[index])
			{
				if (!(item is SPCalendarItemContainer))
				{
					continue;
				}
				SPCalendarItemContainer sPCalendarItemContainer = (SPCalendarItemContainer)item;
				ISPCalendarItem iSPCalendarItem = (ISPCalendarItem)sPCalendarItemContainer.DataItem;
				SimpleDate di = new SimpleDate(iSPCalendarItem.StartDate.Year, iSPCalendarItem.StartDate.Month, iSPCalendarItem.StartDate.Day);
				SimpleDate di2 = ((iSPCalendarItem.EndDate.Year == 1) ? di : new SimpleDate(iSPCalendarItem.EndDate.Year, iSPCalendarItem.EndDate.Month, iSPCalendarItem.EndDate.Day));
				bool flag = isMultiDayEvent(iSPCalendarItem);
				bool flag2 = isSpecialCaseEndDate(iSPCalendarItem);
				int num = SPIntlCal.LocalToJulianDay((SPCalendarType)iSPCalendarItem.CalendarType, ref di, m_DateOptions.HijriAdjustment);
				int num2 = SPIntlCal.LocalToJulianDay((SPCalendarType)iSPCalendarItem.CalendarType, ref di2, m_DateOptions.HijriAdjustment);
				if (num > m_jdayEnd || m_jdayStart > num2)
				{
					continue;
				}
				flag2 = flag2 && num2 <= m_jdayEnd;
				num = ((num > m_jdayStart) ? num : m_jdayStart);
				num2 = ((num2 < m_jdayEnd) ? num2 : m_jdayEnd);
				int num3 = num2 - num;
				if (num3 >= 0 && (num3 != 0 || !flag2))
				{
					if (flag && !flag2)
					{
						num3++;
					}
					num3 += ((num3 <= 0) ? 1 : 0);
					ArrayList arrayList2 = (ArrayList)m_AllDayEvents.GetValue(num - m_jdayStart);
					if (arrayList2 == null)
					{
						arrayList2 = new ArrayList();
					}
					if (iSPCalendarItem.CalendarType != (int)m_DateOptions.CalendarType)
					{
						int num4 = SPIntlCal.LocalToJulianDay((SPCalendarType)iSPCalendarItem.CalendarType, ref di, m_DateOptions.HijriAdjustment);
						SPIntlCal.JulianDayToLocal(m_DateOptions.CalendarType, num4, ref di, m_DateOptions.HijriAdjustment, num4);
						num4 = SPIntlCal.LocalToJulianDay((SPCalendarType)iSPCalendarItem.CalendarType, ref di2, m_DateOptions.HijriAdjustment);
						SPIntlCal.JulianDayToLocal(m_DateOptions.CalendarType, num4, ref di2, m_DateOptions.HijriAdjustment, num4);
					}
					TimeSlotItem obj = new TimeSlotItem(0, num3, sPCalendarItemContainer);
					setCalendarItemProperties(ref obj, flag, di >= (SimpleDate)m_WeekDaysArray.GetValue(0), di2 <= (SimpleDate)m_WeekDaysArray.GetValue(6));
					arrayList2.Add(obj);
					if (sPCalendarItemContainer.DataBinding)
					{
						sPCalendarItemContainer.DataBind();
					}
					m_AllDayEvents.SetValue(arrayList2, num - m_jdayStart);
					m_AllDayEventsCounter++;
				}
			}
		}
	}

	private void RenderDaysHeader(StringBuilder str)
	{
		string format = "<td class=\"ms-cal-weekedge\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"5\" height=\"1\" alt='' /></td><td class=\"{0}\" >{1}</td>";
		str.Append("<tr>\r");
		str.AppendFormat(format, "ms-cal-weekempty" + m_Suffix, "&#160;");
		string text = "ms-cal-wtopday" + m_Suffix;
		string text2 = "ms-cal-wtopdayfocus" + m_Suffix;
		string text3 = "ms-cal-wtopday-today" + m_Suffix;
		for (int i = 0; i < m_totalDays; i++)
		{
			SimpleDate di = (SimpleDate)m_WeekDaysArray.GetValue(i);
			SimpleDate di2 = di;
			if (base.AlternateCalendar != SPCalendarType.None && base.AlternateCalendar != m_DateOptions.CalendarType)
			{
				try
				{
					int num = SPIntlCal.LocalToJulianDay(m_DateOptions.CalendarType, ref di, m_DateOptions.HijriAdjustment);
					SPIntlCal.JulianDayToLocal(base.AlternateCalendar, num, ref di2, m_DateOptions.HijriAdjustment, num);
				}
				catch (ArgumentException)
				{
					di2.Year = -1;
				}
			}
			if (di.Year > -1)
			{
				string shortDateString = m_DateOptions.GetShortDateString(di);
				bool flag = di == m_Today;
				str.Append(string.Format((di == m_SelectedDate) ? "<th scope=\"col\" nowrap=\"nowrap\" {4} class=\"{1}\"  onmouseover=\"this.className = '{1}over';\" onmouseout=\"this.className = '{1}';\" onclick=\"javascript:MoveToViewDate('{2}','Day');\" _date=\"{5}\">{0}</th>\n\r" : "<th scope=\"col\" nowrap=\"nowrap\" {4} class=\"{3}\" onmouseover=\"this.className = '{3}over';\" onmouseout=\"this.className = '{3}';\"  onclick=\"javascript:MoveToViewDate('{2}','Day');\" _date=\"{5}\">{0}</th>\n\r", string.Format("<div><div class=\"{5}\"><a href=\"javascript:MoveToViewDate('{3}','Day');\"  tabindex=\"{4}\" >{0}&#160;<span>{1}{2}</span></a></div></div>", m_DateOptions.GetDayChar(di.Day), m_FullDayNames[(i + m_DateOptions.FirstDayOfWeek) % 7], (base.AlternateCalendar != SPCalendarType.None && di2.Year > -1) ? ("(" + m_DateOptions.GetDayChar(di2.Day, base.AlternateCalendar) + ")") : "", SPHttpUtility.EcmaScriptStringLiteralEncode(shortDateString), TabIndex + i, "ms-cal-header-spacer"), flag ? text3 : ((i != 0) ? text2 : (text2 + "L")), SPHttpUtility.EcmaScriptStringLiteralEncode(shortDateString), flag ? text3 : ((i != 0) ? text : (text + "L")), $" colspan=\"{2 + ((WeeklyDaySlot)m_FullGrid.GetValue(i)).MaxCountItems}\" ", SPHttpUtility.HtmlEncode(shortDateString)));
			}
			else
			{
				str.AppendFormat("<td {1} class=\"{0}\" >&#160;{2}&#160;</td>", text, $" colspan=\"{2 + ((WeeklyDaySlot)m_FullGrid.GetValue(i)).MaxCountItems}\" ", m_FullDayNames[(i + m_DateOptions.FirstDayOfWeek) % 7]);
			}
		}
		str.Append("</tr>\r");
	}

	private void RenderAllWeekEvents(StringBuilder str)
	{
		if (m_AllDayEventsCounter < 1)
		{
			return;
		}
		string format = "<tr><td class=\"ms-cal-weekedge\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"5\" height=\"1\" alt='' /></td><td class=\"{0}\">&#160;</td>\r";
		int totalDays = m_totalDays;
		while (m_AllDayEventsCounter > 0)
		{
			totalDays = 0;
			str.AppendFormat(format, "ms-cal-time" + m_Suffix);
			while (true)
			{
				bool flag = false;
				if (totalDays >= m_AllDayEvents.Length)
				{
					break;
				}
				ArrayList arrayList = (ArrayList)m_AllDayEvents.GetValue(totalDays);
				if (arrayList != null && arrayList.Count > 0)
				{
					flag = processItem(str, arrayList[0], ref totalDays);
				}
				if (!flag)
				{
					str.AppendFormat("<td class=\"{0}\" {1}>&#160;</td>\r", "ms-cal-wemptycell" + ((totalDays == 0) ? "L" : ""), $" colspan=\"{2 + ((WeeklyDaySlot)m_FullGrid.GetValue(totalDays)).MaxCountItems}\" ");
					totalDays++;
				}
				else
				{
					arrayList.RemoveAt(0);
					m_AllDayEventsCounter--;
				}
			}
			str.Append("</tr>\r");
		}
	}

	private bool processItem(StringBuilder str, object obj, ref int idx)
	{
		if (obj == null)
		{
			return false;
		}
		string text = m_Suffix + ((idx == 0) ? "L" : "");
		TimeSlotItem timeSlotItem = (TimeSlotItem)obj;
		int columnSpan = timeSlotItem.ColumnSpan;
		int num = 0;
		if (timeSlotItem.CalendarItem.DataItem is ISPCalendarItem)
		{
			while (columnSpan-- > 0)
			{
				num += ((WeeklyDaySlot)m_FullGrid.GetValue(idx + columnSpan)).MaxCountItems;
				num += 2;
			}
			_ = (ISPCalendarItem)timeSlotItem.CalendarItem.DataItem;
			str.AppendFormat("<td class=\"{0}\" {1} >\r", "ms-cal-walldayevent" + text, (timeSlotItem.ColumnSpan > 1) ? $" colspan=\"{num}\" " : $" colspan=\"{2 + ((WeeklyDaySlot)m_FullGrid.GetValue(idx)).MaxCountItems}\" ");
			timeSlotItem.CalendarItem.TabIndex = TabIndex + idx;
			OutputCalendarItem(ref str, timeSlotItem.CalendarItem);
			str.Append("</td>\r");
			idx += timeSlotItem.ColumnSpan;
			return true;
		}
		return false;
	}

	protected virtual void BuildWeekDHTML(ref StringBuilder str)
	{
		string empty = string.Empty;
		string hour = "";
		string text = string.Empty;
		string empty2 = string.Empty;
		string text2 = base.NewItemFormUrl;
		if (!string.IsNullOrEmpty(text2) && text2[0] != '/')
		{
			text2 = "/" + text2;
		}
		int num = base.VisibleEndHour - base.VisibleStartHour + 1;
		empty2 = m_WorkHourClass + m_Suffix;
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < base.SlotsPerHour; j++)
			{
				str.Append("<tr>\r");
				GetFormatStyleLine(out var format, out var style, out hour, j, i, bEventRow: false);
				if (i == num - 1 && j == base.SlotsPerHour - 1)
				{
					empty2 += m_BottomSuffix;
				}
				str.AppendFormat(format, empty2 + ((i + j == 0) ? "F" : "") + style, string.Empty, hour, (!string.IsNullOrEmpty(base.ClickTime)) ? string.Format(CultureInfo.InvariantCulture, base.ClickTime, new object[3]
				{
					base.VisibleStartHour + i,
					"00",
					SPHttpUtility.UrlPathEncodeEx(text2, allowHashParameter: true)
				}) : string.Empty, text2, empty2 + ((i + j == 0) ? "F" : ""));
				for (int k = 0; k < m_FullGrid.Length; k++)
				{
					WeeklyDaySlot weeklyDaySlot = (WeeklyDaySlot)m_FullGrid.GetValue(k);
					if (base.VisibleStartHour + i < base.WorkDayStartHour || base.VisibleStartHour + i >= base.WorkDayEndHour)
					{
						text = m_NonWorkHourClass + m_Suffix;
						empty = m_NonWorkHourClassEvent + m_Suffix;
					}
					else
					{
						empty = (weeklyDaySlot.IsWorkDay ? m_WorkHourClassEventMonday : m_WorkHourClassEventSunday) + m_Suffix;
					}
					if (i == num - 1 && j == base.SlotsPerHour - 1)
					{
						text += m_BottomSuffix;
						empty += m_BottomSuffix;
					}
					AppendEvents(ref str, empty + ((i + j == 0) ? "F" : ""), i, j, weeklyDaySlot.ColumnItems, weeklyDaySlot.MaxCountItems, TabIndex + k);
				}
				str.Append("</tr>\r");
			}
		}
	}
}
