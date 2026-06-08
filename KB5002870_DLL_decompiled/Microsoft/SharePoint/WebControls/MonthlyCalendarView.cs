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
public class MonthlyCalendarView : SPCalendarBase
{
	private class WeekSlot
	{
		internal int MaxCountItems;

		internal Array ColumnItems;

		internal WeekSlot(int c, Array a)
		{
			MaxCountItems = c;
			ColumnItems = a;
		}
	}

	private const string m_tdSingleEvent = "<td class=\"{0}\" >{1}</td>\n\r";

	private const string m_tdEmptyEvent = "<td class=\"{0}\" {1}>&#160;</td>\n\r";

	private const string m_tdStartEvent = "<td class=\"{0}\" {1} {2} >";

	private const string m_tdTopFormat = "<td class=\"{0}\" {1}><div>&#160;</div></td>\n\r";

	private const string m_tdTopNumFormat = "<td class=\"{2}\" onmouseover=\"this.className = '{1}';\" onmouseout=\"this.className = '{2}';\"  onclick=\"MoveToViewDate('{3}','Day');\" _date=\"{5}\"><div><a href=\"javascript:MoveToViewDate('{3}','Day');\" tabindex=\"{4}\" >{0}</a></div></td>\n\r";

	private const string m_topNumNavLink = "{0}{1}";

	private const string m_weekDayNameFormat = "<div align=\"center\" class=\"{0}\">&#160;{1}&#160;</div>";

	private const string m_weekNameFormat = "<td class=\"{0}\" {2}>{1}</td>";

	private const string m_weekNameHeaderFormat = "<th scope=\"col\" class=\"{0}\" >{1}</th>";

	private const string m_weekNavFormat = "<th scope=\"row\" class=\"ms-cal-week{4}\" onmouseover=\"this.className='ms-cal-weekselected{3}';\" onmouseout=\"this.className='ms-cal-week{4}';\" {0} title=\"{7}\" onclick=\"{1}\" ><div class=\"ms-cal-weekbox\"{5}> <a href=\"{1}\" tabindex=\"{6}\" title=\"{7}\" >{2}</a></div></th>\n\r";

	private const string m_weekNavLink = "javascript:MoveToViewDate('{0}','Week');";

	private const string m_NewItemNavLink = " onclick=\"CoreInvoke('NewItemDay','{0}','{1}');\" ";

	private const string m_strOnClickExpandCollapse = "<a href=\"javascript:\" class=\"ms-cal-more\" onclick=\"GetMonthView('{0}');return false;\" tabindex=\"{4}\" ><NOBR><img border=\"0\" src=\"{2}{3}.gif\" width=\"9\" height=\"7\" alt='' /> {1}</NOBR></a>";

	private const string m_expandButton = "expandbttn";

	private const string m_collapseButton = "collapsebttn";

	private const string m_CssClassTopDay = "ms-cal-topday";

	private const string m_CssClassTopDayMouseOver = "ms-cal-topdayover";

	private const string m_CssClassTopDayFocus = "ms-cal-topdayfocus";

	private const string m_CssClassTopDayFocusOver = "ms-cal-topdayfocusover";

	private const string m_CssClassTopDayToday = "ms-cal-topday-today";

	private const string m_CssClassTopDayTodayOver = "ms-cal-topday-todayover";

	private const string m_CssClassWeekName = "ms-cal-weekname";

	private const string m_CssClassWeekEmpty = "ms-cal-weekempty";

	private const string m_CssClassWeekDay = "ms-cal-weekday";

	private const string m_CssClassNoDataLeft = "ms-cal-nodataLeft";

	private const string m_CssClassNoDataMid = "ms-cal-nodataMid";

	private const string m_CssClassNoDataLeftBottom = "ms-cal-nodataLeftBtm";

	private const string m_CssClassNoDataBottom = "ms-cal-nodataBtm";

	private const string m_CssClassMultisDayItem = "ms-cal-muworkitem";

	private const string m_CssClassItem = "ms-cal-workitem";

	private const string m_CssClassSundayItem = "ms-cal-noworkitem";

	private const string m_CssClassTodayItem = "ms-cal-todayitem";

	private const string m_sRTL = "RTL";

	private const string m_sL = "L";

	private const string m_sB = "B";

	private const string m_s2 = "2";

	private bool m_ShowMonthHeader = true;

	private bool m_ShowWeekDaysHeader = true;

	private int m_cchanMin = 3;

	private int m_cchanMaxUser = 3;

	private int m_cchanMax;

	private string m_expandedWeeks;

	private int[] m_WeekRowCount;

	private int[] m_WeekMinChannel;

	private int[] m_WeekMaxUsedChannel;

	private int[] m_WeekHiddenItems;

	private bool[] m_bNeedExpansion;

	private string m_blankImageForWeekFormat = "<img border=\"0\" src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" class=\"ms-cal-blankimage\" alt=\"{0}\" />";

	private string m_imagesDirectory = "/" + SPUtility.ContextLayoutsFolder + "/images/";

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue(true)]
	[Description("Show Month and Year header.")]
	public bool ShowMonthHeader
	{
		get
		{
			return m_ShowMonthHeader;
		}
		set
		{
			m_ShowMonthHeader = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue(true)]
	[Description("Show Month and Year header.")]
	public bool ShowWeekDaysHeader
	{
		get
		{
			return m_ShowWeekDaysHeader;
		}
		set
		{
			m_ShowWeekDaysHeader = value;
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue(3)]
	[Description("Show maximum Events per Day. Minimum is 3.")]
	public int MaxVisibleEvents
	{
		get
		{
			return m_cchanMaxUser;
		}
		set
		{
			if (value < 32 && value > 3)
			{
				m_cchanMaxUser = value;
			}
		}
	}

	[Bindable(true)]
	[Category("Data")]
	[DefaultValue("")]
	[Description("String represent expanded weeks in monthly view. Minimum is 7 symbols(0 |1) in string. Default : all rows are collapsed ('000000').")]
	public string ExpandedWeeks
	{
		get
		{
			return m_expandedWeeks;
		}
		set
		{
			if (((value != null) & (value.Length <= 7)) && SPUtility.IsValidStringInput("^[01]*$", value))
			{
				m_expandedWeeks = value;
			}
		}
	}

	internal int WeekCount => m_totalDays / 7;

	protected override void RenderCalendar(HtmlTextWriter output)
	{
		InitCalendar();
		SetVisibleEventsCount();
		m_writer = output;
		m_writer.Write(BuildDHTMLMonth());
	}

	private void SetVisibleEventsCount()
	{
		m_cchanMax = ((m_cchanMaxUser > m_cchanMin) ? m_cchanMaxUser : m_cchanMin);
	}

	private int getFreeChannel(int week, int day)
	{
		for (int i = m_WeekMinChannel[week]; i < m_WeekRowCount[week] + 1; i++)
		{
			if (getValue(week, day, i).CalendarItem == null)
			{
				return i;
			}
		}
		return -1;
	}

	private void bumpItemCount(int week, int day, int pass, bool bAdjustment)
	{
		int num = ((pass == 2 || !m_bNeedExpansion[week]) ? m_cchanMax : m_WeekRowCount[week]);
		int num2 = 0;
		TimeSlotItem value = getValue(week, day, num);
		value.RowSpan++;
		if (bAdjustment)
		{
			if (m_WeekMaxUsedChannel[week] < m_WeekRowCount[week] + value.RowSpan)
			{
				m_WeekMaxUsedChannel[week] = m_WeekRowCount[week] + value.RowSpan;
			}
		}
		else
		{
			num2 = m_WeekMaxUsedChannel[week] - m_cchanMax + value.RowSpan;
			if (num2 > m_WeekHiddenItems[week])
			{
				m_WeekHiddenItems[week] = num2;
			}
		}
		setValue(value, week, day, num);
	}

	private bool needExpansion(string weekInfo)
	{
		if (string.IsNullOrEmpty(weekInfo))
		{
			return false;
		}
		return SPUtility.IsValidStringInput("[1]", weekInfo);
	}

	private void initExpansionCheck(int weeks, string weekInfo)
	{
		int num = weeks;
		m_bNeedExpansion = new bool[weeks];
		if (needExpansion(weekInfo))
		{
			while (num-- > 0)
			{
				m_bNeedExpansion[num] = ((num < weekInfo.Length && weekInfo[num] == '1') ? true : false);
			}
		}
		else
		{
			while (num-- > 0)
			{
				m_bNeedExpansion[num] = false;
			}
		}
	}

	private void setWeekChannelCount(int weeks)
	{
		int num = weeks;
		if (m_WeekRowCount == null)
		{
			m_WeekRowCount = new int[weeks];
			while (num-- > 0)
			{
				m_WeekRowCount[num] = m_cchanMax;
			}
		}
		if (m_WeekHiddenItems == null)
		{
			m_WeekHiddenItems = new int[weeks];
			while (num-- > 0)
			{
				m_WeekHiddenItems[num] = 0;
			}
		}
	}

	private void resetWeekMinChannel(int weeks)
	{
		int num = weeks;
		if (m_WeekMinChannel == null)
		{
			m_WeekMinChannel = new int[weeks];
		}
		while (num-- > 0)
		{
			m_WeekMinChannel[num] = 0;
		}
		num = weeks;
		if (m_WeekMaxUsedChannel == null)
		{
			m_WeekMaxUsedChannel = new int[weeks];
		}
		while (num-- > 0)
		{
			m_WeekMaxUsedChannel[num] = -1;
		}
	}

	private void propagateWeekMinChannels(int weeks)
	{
		int num = weeks;
		while (num-- > 0)
		{
			m_WeekMinChannel[num] = m_WeekMaxUsedChannel[num] + 1;
			if (m_bNeedExpansion[num] && m_WeekRowCount[num] < m_WeekMaxUsedChannel[num])
			{
				m_WeekRowCount[num] = m_WeekMaxUsedChannel[num];
			}
		}
	}

	private void InitChannelGrid(int weeks, int daysInWeek, int pass)
	{
		if (m_ChannelGrid == null)
		{
			m_ChannelGrid = Array.CreateInstance(typeof(WeekSlot), weeks);
		}
		for (int i = 0; i < weeks; i++)
		{
			if (m_bNeedExpansion[i] && m_WeekRowCount[i] > m_cchanMax)
			{
				m_ChannelGrid.SetValue(new WeekSlot(m_WeekRowCount[i], Array.CreateInstance(typeof(TimeSlotItem), daysInWeek, m_WeekRowCount[i] + 1)), i);
			}
			else
			{
				m_ChannelGrid.SetValue(new WeekSlot(m_cchanMax, Array.CreateInstance(typeof(TimeSlotItem), daysInWeek, m_cchanMax + 1)), i);
			}
		}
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
			catch (ArgumentOutOfRangeException)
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
		catch (ArgumentOutOfRangeException)
		{
			m_endDate.Year = -1;
		}
	}

	private void InitGrid()
	{
		InitMonthRange();
		int num = m_totalDays / 7;
		int num2 = 7;
		int num3 = ((!needExpansion(m_expandedWeeks)) ? 1 : 2);
		ArrayList arrayList = new ArrayList(3);
		arrayList.Add(DayItems);
		arrayList.Add(AllDayItems);
		arrayList.Add(MultiDaysItems);
		initExpansionCheck(num, m_expandedWeeks);
		while (num3 > 0)
		{
			setWeekChannelCount(num);
			resetWeekMinChannel(num);
			InitChannelGrid(num, num2, num3);
			int index = 3;
			bool flag = true;
			while (index-- > 0)
			{
				foreach (object item in (ArrayList)arrayList[index])
				{
					if (!(item is SPCalendarItemContainer))
					{
						continue;
					}
					try
					{
						TimeSlotItem timeSlotItem = new TimeSlotItem
						{
							CalendarItem = (SPCalendarItemContainer)item,
							ColumnSpan = 0,
							RowSpan = 0
						};
						bool flag3;
						bool flag2 = (flag3 = false);
						ISPCalendarItem iSPCalendarItem = timeSlotItem.CalendarItem.DataItem as ISPCalendarItem;
						SimpleDate di = new SimpleDate(iSPCalendarItem.StartDate.Year, iSPCalendarItem.StartDate.Month, iSPCalendarItem.StartDate.Day);
						SimpleDate di2 = ((iSPCalendarItem.EndDate.Year == 1) ? di : new SimpleDate(iSPCalendarItem.EndDate.Year, iSPCalendarItem.EndDate.Month, iSPCalendarItem.EndDate.Day));
						int num4 = SPIntlCal.LocalToJulianDay((SPCalendarType)iSPCalendarItem.CalendarType, ref di, m_DateOptions.HijriAdjustment);
						flag3 = isMultiDayEvent(iSPCalendarItem);
						bool bFirstDay = num4 >= m_jdayStart;
						num4 = ((num4 > m_jdayStart) ? num4 : m_jdayStart);
						int num5 = SPIntlCal.LocalToJulianDay((SPCalendarType)iSPCalendarItem.CalendarType, ref di2, m_DateOptions.HijriAdjustment);
						flag2 = num5 <= m_jdayEnd;
						num5 = ((num5 < m_jdayEnd) ? num5 : m_jdayEnd);
						int num6 = num4 - m_jdayStart;
						int num7 = num6 / num2;
						int num8 = num6 % num2;
						if (num5 - num4 < 0)
						{
							continue;
						}
						int num9 = num5 - num4;
						if (flag3 && !isSpecialCaseEndDate(iSPCalendarItem))
						{
							num9++;
						}
						num9 += ((num9 <= 0) ? 1 : 0);
						int num10 = num9;
						int num11 = num7 - 1;
						TimeSlotItem obj = timeSlotItem;
						object obj2 = new object();
						SPCalendarItemContainer calendarItem = new SPCalendarItemContainer(obj2);
						int freeChannel = getFreeChannel(num7, num8);
						for (int i = 0; i < num9; i++)
						{
							int num12 = num7 + (num8 + i) / num2;
							if (num11 < num12)
							{
								num11 = num12;
								freeChannel = getFreeChannel(num12, (num8 + i) % num2);
								if (freeChannel == -1)
								{
									bumpItemCount(num12, (num8 + i) % num2, num3, flag);
									continue;
								}
								if (flag3)
								{
									SPCalendarItemContainer sPCalendarItemContainer = new SPCalendarItemContainer(((SPCalendarItemContainer)item).DataItem);
									ItemMultiDayTemplate.InstantiateIn(sPCalendarItemContainer);
									sPCalendarItemContainer.DataBinding = true;
									obj.CalendarItem = sPCalendarItemContainer;
								}
								else
								{
									obj.CalendarItem = (SPCalendarItemContainer)item;
								}
								if (num11 > num7)
								{
									num10 = num9 - ((num11 - num7) * num2 - num8);
								}
								if (num10 > 1)
								{
									num6 = num2 - (num8 + i) % num2;
									flag2 = ((num10 <= num6) ? true : false);
									obj.ColumnSpan = ((num10 > num6) ? num6 : num10);
								}
								else
								{
									obj.ColumnSpan = num10;
								}
							}
							else
							{
								obj.CalendarItem = calendarItem;
								obj.ColumnSpan = 0;
							}
							if (freeChannel > -1)
							{
								if (num3 == 1)
								{
									setCalendarItemProperties(ref obj, flag3, bFirstDay, flag2);
									flag2 = (bFirstDay = false);
								}
								setValue(obj, num11, (num8 + i) % num2, freeChannel);
								if (freeChannel == m_WeekRowCount[num11])
								{
									bumpItemCount(num11, (num8 + i) % num2, num3, flag);
								}
							}
							else
							{
								bumpItemCount(num12, (num8 + i) % num2, num3, flag);
							}
						}
					}
					catch (ArgumentException)
					{
					}
				}
				if (flag)
				{
					propagateWeekMinChannels(num);
					flag = false;
				}
			}
			if (num3 == 2)
			{
				calculateMaxWeekCount(num, num2);
			}
			num3--;
		}
		calculateRowSpans(num, num2);
	}

	private void setValue(TimeSlotItem objItem, int week, int day, int channel)
	{
		WeekSlot weekSlot = (WeekSlot)m_ChannelGrid.GetValue(week);
		weekSlot.ColumnItems.SetValue(objItem, day, channel);
		m_ChannelGrid.SetValue(weekSlot, week);
		if (channel > m_WeekMaxUsedChannel[week])
		{
			m_WeekMaxUsedChannel[week] = channel;
		}
	}

	private TimeSlotItem getValue(int week, int day, int channal)
	{
		WeekSlot weekSlot = m_ChannelGrid.GetValue(week) as WeekSlot;
		return (TimeSlotItem)weekSlot.ColumnItems.GetValue(day, channal);
	}

	private void calculateMaxWeekCount(int maxWeek, int maxDays)
	{
		for (int i = 0; i < maxWeek; i++)
		{
			if (!m_bNeedExpansion[i])
			{
				continue;
			}
			int num = m_WeekRowCount[i];
			for (int j = 0; j < maxDays; j++)
			{
				TimeSlotItem value = getValue(i, j, m_cchanMax);
				try
				{
					if (value.CalendarItem != null && m_WeekRowCount[i] + m_WeekHiddenItems[i] > num)
					{
						num = m_WeekRowCount[i] + m_WeekHiddenItems[i];
					}
				}
				catch (ArgumentOutOfRangeException)
				{
				}
			}
			m_WeekRowCount[i] = num;
		}
	}

	private void calculateRowSpans(int maxWeek, int maxDays)
	{
		object obj = new object();
		SPCalendarItemContainer calendarItem = new SPCalendarItemContainer(obj);
		for (int i = 0; i < maxWeek; i++)
		{
			for (int j = 0; j < maxDays; j++)
			{
				for (int k = 0; k <= m_WeekRowCount[i]; k++)
				{
					TimeSlotItem value = getValue(i, j, k);
					try
					{
						if (value.CalendarItem == null || !(value.CalendarItem.DataItem is ISPCalendarItem) || value.RowSpan != 0 || value.CalendarItem.DataItem == null || k >= m_WeekRowCount[i] || value.ColumnSpan >= 2)
						{
							continue;
						}
						int num = m_WeekRowCount[i] - k - 1;
						while (num > 0 && getValue(i, j, k + num).CalendarItem == null)
						{
							num--;
						}
						if (num == 0)
						{
							value.RowSpan = m_WeekRowCount[i] - k;
							setValue(value, i, j, k);
							for (num = m_WeekRowCount[i] - k - 1; num > 0; num--)
							{
								setValue(new TimeSlotItem(-1, 0, calendarItem), i, j, k + num);
							}
						}
					}
					catch (ArgumentException)
					{
					}
					catch (InvalidCastException)
					{
					}
				}
			}
		}
	}

	private string BuildDHTMLMonth()
	{
		InitGrid();
		StringBuilder str = new StringBuilder();
		SimpleDate dateCur = m_startDate;
		str.AppendFormat("<table width=\"100%\" class=\"ms-cal-gempty\" cellpadding=\"0\" cellspacing=\"0\" summary=\"{0}\">\r", SPResource.GetString("CalendarMonthSummaryText"));
		int weekCount = WeekCount;
		int num = 7;
		SPCalendarItemContainer sPCalendarItemContainer = null;
		RenderWeekDayNames(ref str);
		for (int i = 0; i < weekCount; i++)
		{
			getCurrentDateInMonth(ref dateCur, i, 0);
			SimpleDate currDateInWeek = dateCur;
			RenderDayHeader(ref str, ref currDateInWeek, i, i == weekCount - 1);
			currDateInWeek = dateCur;
			RenderWeekTab(ref str, ref currDateInWeek, i, i == weekCount - 1);
			for (int j = 0; j <= m_WeekRowCount[i] + 1; j++)
			{
				if (j != 0)
				{
					str.Append("<tr>\r");
				}
				currDateInWeek = dateCur;
				for (int k = 0; k < num; k++)
				{
					getCurrentDateInMonth(ref currDateInWeek, i, k);
					if (j <= m_WeekRowCount[i])
					{
						TimeSlotItem value = getValue(i, k, j);
						sPCalendarItemContainer = value.CalendarItem;
						if (currDateInWeek.Year == -1)
						{
							AppendEmptyTD(ref str, k, currDateInWeek);
						}
						else if (j == m_WeekRowCount[i])
						{
							int num2 = m_WeekRowCount[i] - m_cchanMax;
							bool bNeedCollapseText = false;
							while (m_bNeedExpansion[i] && num2 > 0)
							{
								TimeSlotItem value2 = getValue(i, k, j - num2);
								if (value2.CalendarItem != null && value2.RowSpan != -1)
								{
									bNeedCollapseText = true;
									break;
								}
								num2--;
							}
							AppendLastTD(ref str, k, i, value.RowSpan, bNeedCollapseText, currDateInWeek, TabIndex + i * num + k);
						}
						else if (sPCalendarItemContainer != null && value.ColumnSpan != 0)
						{
							AppendEventTD(ref str, k, sPCalendarItemContainer, value.ColumnSpan, value.RowSpan, currDateInWeek, TabIndex + i * num + k);
						}
						else if (sPCalendarItemContainer == null && value.RowSpan != -1)
						{
							AppendEmptyTD(ref str, k, currDateInWeek);
						}
					}
					else
					{
						AppendBottomTD(ref str, k, currDateInWeek);
					}
					currDateInWeek.Day++;
				}
				str.Append("</tr>\r");
			}
			dateCur = currDateInWeek;
		}
		str.Append("</table>\r");
		return str.ToString();
	}

	private void getCurrentDateInMonth(ref SimpleDate dateCur, int iweek, int iday)
	{
		if (7 * iweek + iday == m_preDays)
		{
			dateCur = m_SelectedDate;
			dateCur.Day = 1;
		}
		else if (7 * iweek + iday == m_preDays + m_MonthDays)
		{
			dateCur = m_endDate;
			dateCur.Day = 1;
		}
	}

	private void RenderWeekDayNames(ref StringBuilder str)
	{
		if (m_ShowWeekDaysHeader)
		{
			str.Append("<tr>\r");
			str.AppendFormat("<td class=\"{0}\" {2}>{1}</td>", "ms-cal-weekempty", "&#160;", "");
			str.AppendFormat("<td class=\"{0}\" {2}>{1}</td>", "ms-cal-weekempty", "&#160;", "");
			for (int i = 0; i < 7; i++)
			{
				str.AppendFormat("<th scope=\"col\" class=\"{0}\" >{1}</th>", "ms-cal-weekname", string.Format("<div align=\"center\" class=\"{0}\">&#160;{1}&#160;</div>", "ms-cal-weekday", m_FullDayNames[(i + m_DateOptions.FirstDayOfWeek) % 7]));
			}
			str.Append("</tr>\r");
		}
	}

	protected virtual string GetStyleNoData(bool firstInRow, bool lastRow, bool separationRow, bool MultiDayEvent)
	{
		string text = "ms-cal-nodataMid";
		if (lastRow)
		{
			text = "ms-cal-nodataBtm";
		}
		if (MultiDayEvent)
		{
			text = "ms-cal-muworkitem";
			text += (base.IsCalendarRightToLeft ? "RTL" : "");
			text += (firstInRow ? "L" : "");
		}
		return separationRow ? (text + "2") : text;
	}

	protected virtual string GetDayStyle(int j, SimpleDate currDate, SimpleDate selectedDate, bool lastRow, bool separationRow, bool multiDayEvent)
	{
		string text = "ms-cal-workitem";
		j = (j + m_DateOptions.FirstDayOfWeek) % 7;
		if (currDate == selectedDate)
		{
			text = "ms-cal-todayitem";
		}
		else
		{
			if (currDate.Month != selectedDate.Month)
			{
				return GetStyleNoData(j == 0, lastRow, separationRow, multiDayEvent);
			}
			if (!m_DateOptions.IsWorkDay(j))
			{
				text = "ms-cal-noworkitem";
			}
		}
		if (multiDayEvent)
		{
			text = "ms-cal-muworkitem";
		}
		text = ((j == 0 && base.IsCalendarRightToLeft) ? (text + "RTL") : text);
		text = (separationRow ? (text + "2") : text);
		return lastRow ? (text + "B") : text;
	}

	private void RenderWeekTab(ref StringBuilder str, ref SimpleDate currDateInWeek, int week, bool lastWeek)
	{
		SimpleDate simpleDate = currDateInWeek;
		SimpleDate di = currDateInWeek;
		if (currDateInWeek.Year == -1)
		{
			simpleDate = m_SelectedDate;
			simpleDate.Day = 1;
			SPIntlCal.JulianDayToLocal(m_DateOptions.CalendarType, m_jdayStart + 7 - 1, ref di, m_DateOptions.HijriAdjustment);
		}
		else
		{
			try
			{
				di = m_DateOptions.AddDays(currDateInWeek, 6);
			}
			catch (Exception)
			{
				di = m_SelectedDate;
				di.Day = SPIntlCal.DaysInLocalMonth(m_DateOptions.CalendarType, ref m_SelectedDate, base.HijriAdjustment);
			}
		}
		string text = string.Format(CultureInfo.InvariantCulture, "{0} - {1}", new object[2]
		{
			m_DateOptions.GetMonthDayDateString(base.IsCalendarRightToLeft ? di : simpleDate),
			m_DateOptions.GetMonthDayDateString(base.IsCalendarRightToLeft ? simpleDate : di)
		});
		str.Append("<tr>\r");
		str.AppendFormat("<td class=\"{0}\" {2}>{1}</td>", "ms-cal-weekempty", "&#160;", string.Format(CultureInfo.InvariantCulture, " rowspan=\"{0}\" ", new object[1] { m_WeekRowCount[week] + 2 }));
		str.AppendFormat("<th scope=\"row\" class=\"ms-cal-week{4}\" onmouseover=\"this.className='ms-cal-weekselected{3}';\" onmouseout=\"this.className='ms-cal-week{4}';\" {0} title=\"{7}\" onclick=\"{1}\" ><div class=\"ms-cal-weekbox\"{5}> <a href=\"{1}\" tabindex=\"{6}\" title=\"{7}\" >{2}</a></div></th>\n\r", string.Format(CultureInfo.InvariantCulture, " rowspan=\"{0}\" ", new object[1] { m_WeekRowCount[week] + 2 }), string.Format(CultureInfo.InvariantCulture, "javascript:MoveToViewDate('{0}','Week');", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(m_DateOptions.GetShortDateString(simpleDate)) }), string.Format(CultureInfo.InvariantCulture, m_blankImageForWeekFormat, new object[1] { text }), base.IsCalendarRightToLeft ? "RTL" : "", (!base.IsCalendarRightToLeft) ? (lastWeek ? "B" : "") : (lastWeek ? "RTLB" : "RTL"), base.IsCalendarRightToLeft ? "RTL" : "", TabIndex + week * 7 - 1, text);
	}

	private void RenderDayHeader(ref StringBuilder str, ref SimpleDate currDateInWeek, int week, bool lastWeek)
	{
		str.Append("<tr>\r");
		str.Append(string.Format(CultureInfo.InvariantCulture, "<td class=\"{0}\" {2}>{1}</td>", new object[3] { "ms-cal-weekempty", "&#160;", "" }));
		str.Append(string.Format(CultureInfo.InvariantCulture, "<td class=\"{0}\" {2}>{1}</td>", new object[3] { "ms-cal-weekempty", "&#160;", "" }));
		int num = 0;
		for (num = 0; num < 7; num++)
		{
			getCurrentDateInMonth(ref currDateInWeek, week, num);
			AppendTopTD(ref str, num, week, currDateInWeek);
			currDateInWeek.Day++;
		}
		str.Append("</tr>\r");
	}

	protected virtual void AppendTopTD(ref StringBuilder str, int iday, int week, SimpleDate currDateInWeek)
	{
		if (week > 5)
		{
			week = 5;
		}
		string text = (base.IsCalendarRightToLeft ? "ms-cal-topdayRTL" : "ms-cal-topday");
		string text2 = (base.IsCalendarRightToLeft ? "ms-cal-topdayoverRTL" : "ms-cal-topdayover");
		string text3 = (base.IsCalendarRightToLeft ? "ms-cal-topdayfocusRTL" : "ms-cal-topdayfocus");
		string text4 = (base.IsCalendarRightToLeft ? "ms-cal-topdayfocusoverRTL" : "ms-cal-topdayfocusover");
		string text5 = (base.IsCalendarRightToLeft ? "ms-cal-topday-todayRTL" : "ms-cal-topday-today");
		string text6 = (base.IsCalendarRightToLeft ? "ms-cal-topday-todayoverRTL" : "ms-cal-topday-todayover");
		bool flag = currDateInWeek == m_SelectedDate;
		bool flag2 = currDateInWeek == m_Today;
		if (currDateInWeek.Year == -1)
		{
			str.AppendFormat("<td class=\"{0}\" {1}><div>&#160;</div></td>\n\r", text, "");
			return;
		}
		string shortDateString = m_DateOptions.GetShortDateString(currDateInWeek);
		SimpleDate di = currDateInWeek;
		if (base.AlternateCalendar != SPCalendarType.None && base.AlternateCalendar != m_DateOptions.CalendarType)
		{
			try
			{
				int num = SPIntlCal.LocalToJulianDay(m_DateOptions.CalendarType, ref currDateInWeek, m_DateOptions.HijriAdjustment);
				SPIntlCal.JulianDayToLocal(base.AlternateCalendar, num, ref di, m_DateOptions.HijriAdjustment, num);
			}
			catch (ArgumentException)
			{
				di.Year = -1;
			}
		}
		if (!base.ShowAllData && currDateInWeek.Month != m_SelectedDate.Month)
		{
			str.AppendFormat("<td class=\"{0}\" {1}><div>&#160;</div></td>\n\r", GetStyleNoData(iday == 0, lastRow: false, separationRow: false, MultiDayEvent: false), string.Format(CultureInfo.InvariantCulture, " rowspan=\"{0}\" ", new object[1] { m_WeekRowCount[week] + 2 }));
			return;
		}
		str.AppendFormat("<td class=\"{2}\" onmouseover=\"this.className = '{1}';\" onmouseout=\"this.className = '{2}';\"  onclick=\"MoveToViewDate('{3}','Day');\" _date=\"{5}\"><div><a href=\"javascript:MoveToViewDate('{3}','Day');\" tabindex=\"{4}\" >{0}</a></div></td>\n\r", string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2]
		{
			m_DateOptions.GetDayChar(currDateInWeek.Day),
			(base.AlternateCalendar != SPCalendarType.None && di.Year > -1) ? ("&#160;&#160;(" + m_DateOptions.GetDayChar(di.Day, base.AlternateCalendar) + ")") : ""
		}), flag2 ? text6 : (flag ? text4 : text2), flag2 ? text5 : (flag ? text3 : text), SPHttpUtility.EcmaScriptStringLiteralEncode(shortDateString), TabIndex + week * 7 + iday, SPHttpUtility.HtmlEncode(shortDateString));
	}

	protected virtual void AppendEventTD(ref StringBuilder str, int iday, SPCalendarItemContainer oEvent, int colspan, int rowspan, SimpleDate currDateInWeek, int tabIndex)
	{
		if ((base.ShowAllData || currDateInWeek.Month == m_SelectedDate.Month) && currDateInWeek.Year != -1)
		{
			str.AppendFormat(CultureInfo.InvariantCulture, "<td class=\"{0}\" {1} {2} >", new object[3]
			{
				GetDayStyle(iday, currDateInWeek, m_SelectedDate, lastRow: false, separationRow: false, colspan > 1),
				(colspan > 1) ? string.Format(CultureInfo.InvariantCulture, " colspan=\"{0}\" ", new object[1] { colspan }) : string.Empty,
				(rowspan > 1) ? string.Format(CultureInfo.InvariantCulture, " rowspan=\"{0}\" ", new object[1] { rowspan }) : string.Empty
			});
			oEvent.TabIndex = tabIndex;
			if (oEvent.DataBinding)
			{
				oEvent.DataBind();
			}
			OutputCalendarItem(ref str, oEvent);
			str.Append("</td>\r");
		}
	}

	protected virtual void AppendEmptyTD(ref StringBuilder str, int iday, SimpleDate currDateInWeek)
	{
		str.Append(((!base.ShowAllData && currDateInWeek.Month != m_SelectedDate.Month) || currDateInWeek.Year == -1) ? string.Format(CultureInfo.InvariantCulture, "<td class=\"{0}\" {1}><div>&#160;</div></td>\n\r", new object[2]
		{
			GetStyleNoData(iday == 0, lastRow: true, separationRow: true, MultiDayEvent: false),
			string.Empty
		}) : string.Format(CultureInfo.InvariantCulture, "<td class=\"{0}\" {1}>&#160;</td>\n\r", new object[2]
		{
			GetDayStyle(iday, currDateInWeek, m_SelectedDate, lastRow: false, separationRow: false, multiDayEvent: false),
			string.Empty
		}));
	}

	protected virtual void AppendBottomTD(ref StringBuilder str, int iday, SimpleDate currDateInWeek)
	{
		str.Append(((!base.ShowAllData && currDateInWeek.Month != m_SelectedDate.Month) || currDateInWeek.Year == -1) ? string.Format(CultureInfo.InvariantCulture, "<td class=\"{0}\" {1}><div>&#160;</div></td>\n\r", new object[2]
		{
			GetStyleNoData(iday == 0, lastRow: true, separationRow: true, MultiDayEvent: false),
			string.Empty
		}) : string.Format(CultureInfo.InvariantCulture, "<td class=\"{0}\" {1}>&#160;</td>\n\r", new object[2]
		{
			GetDayStyle(iday, currDateInWeek, m_SelectedDate, lastRow: true, separationRow: true, multiDayEvent: false),
			string.Empty
		}));
	}

	protected virtual void AppendLastTD(ref StringBuilder str, int iday, int iweek, int itemCount, bool bNeedCollapseText, SimpleDate currDateInWeek, int tabindex)
	{
		string text = "";
		string text2 = "";
		string text3 = "&#160;";
		char[] array = ((!string.IsNullOrEmpty(m_expandedWeeks)) ? m_expandedWeeks.ToCharArray() : new char[7] { '0', '0', '0', '0', '0', '0', '0' });
		if (bNeedCollapseText && !string.IsNullOrEmpty(m_expandedWeeks) && iweek < array.Length && array[iweek] == '1')
		{
			array[iweek] = '0';
			text2 = "collapsebttn";
			text = SPResource.GetString("Collapse");
		}
		if (itemCount > 0 && (string.IsNullOrEmpty(m_expandedWeeks) || iweek > array.Length || array[iweek] == '0'))
		{
			array[iweek] = '1';
			text2 = "expandbttn";
			text = ((itemCount > 1) ? string.Format(CultureInfo.InvariantCulture, SPResource.GetString("TwoMore"), new object[1] { itemCount }) : SPResource.GetString("OneMore"));
		}
		if (!string.IsNullOrEmpty(text))
		{
			text3 = string.Format(CultureInfo.InvariantCulture, "<a href=\"javascript:\" class=\"ms-cal-more\" onclick=\"GetMonthView('{0}');return false;\" tabindex=\"{4}\" ><NOBR><img border=\"0\" src=\"{2}{3}.gif\" width=\"9\" height=\"7\" alt='' /> {1}</NOBR></a>", new string(array), text, m_imagesDirectory, text2, tabindex);
		}
		str.Append(((!base.ShowAllData && currDateInWeek.Month != m_SelectedDate.Month) || currDateInWeek.Year == -1) ? "" : string.Format(CultureInfo.InvariantCulture, "<td class=\"{0}\" >{1}</td>\n\r", new object[2]
		{
			GetDayStyle(iday, currDateInWeek, m_SelectedDate, lastRow: false, separationRow: false, multiDayEvent: false),
			text3
		}));
	}
}
