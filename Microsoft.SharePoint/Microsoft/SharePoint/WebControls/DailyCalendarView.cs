using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023BD RID: 9149
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class DailyCalendarView : SPCalendarBase
	{
		// Token: 0x17006B9A RID: 27546
		// (get) Token: 0x0601675E RID: 91998 RVA: 0x0089716C File Offset: 0x0089536C
		// (set) Token: 0x0601675F RID: 91999 RVA: 0x00897174 File Offset: 0x00895374
		public int ConcurrentEventsPerDay
		{
			get
			{
				return this.m_maxEventsPerDay;
			}
			set
			{
				if (value > 0 && value < 1025)
				{
					this.m_maxEventsPerDay = value;
				}
			}
		}

		// Token: 0x17006B9B RID: 27547
		// (get) Token: 0x06016760 RID: 92000 RVA: 0x0089718C File Offset: 0x0089538C
		// (set) Token: 0x06016761 RID: 92001 RVA: 0x008971B2 File Offset: 0x008953B2
		protected int VisibleStartHour
		{
			get
			{
				int? visibleStartHour = this.m_VisibleStartHour;
				if (visibleStartHour == null)
				{
					return 0;
				}
				return visibleStartHour.GetValueOrDefault();
			}
			set
			{
				this.m_VisibleStartHour = new int?(value);
			}
		}

		// Token: 0x17006B9C RID: 27548
		// (get) Token: 0x06016762 RID: 92002 RVA: 0x008971C0 File Offset: 0x008953C0
		// (set) Token: 0x06016763 RID: 92003 RVA: 0x008971E7 File Offset: 0x008953E7
		protected int VisibleEndHour
		{
			get
			{
				int? visibleEndHour = this.m_VisibleEndHour;
				if (visibleEndHour == null)
				{
					return 23;
				}
				return visibleEndHour.GetValueOrDefault();
			}
			set
			{
				this.m_VisibleEndHour = new int?(value);
			}
		}

		// Token: 0x17006B9D RID: 27549
		// (get) Token: 0x06016764 RID: 92004 RVA: 0x008971F5 File Offset: 0x008953F5
		// (set) Token: 0x06016765 RID: 92005 RVA: 0x008971FD File Offset: 0x008953FD
		public bool ShowDayHeader
		{
			get
			{
				return this.m_bShowDayHeader;
			}
			set
			{
				this.m_bShowDayHeader = value;
			}
		}

		// Token: 0x17006B9E RID: 27550
		// (get) Token: 0x06016766 RID: 92006 RVA: 0x00897206 File Offset: 0x00895406
		// (set) Token: 0x06016767 RID: 92007 RVA: 0x0089720E File Offset: 0x0089540E
		public bool ShowAllDayEvents
		{
			get
			{
				return this.m_bShowAllDayEvents;
			}
			set
			{
				this.m_bShowAllDayEvents = value;
			}
		}

		// Token: 0x06016768 RID: 92008 RVA: 0x00897217 File Offset: 0x00895417
		protected override void RenderCalendar(HtmlTextWriter output)
		{
			this.m_Suffix = (base.IsCalendarRightToLeft ? "RTL" : "");
			base.InitCalendar();
			this.m_writer = output;
			this.m_writer.Write(this.BuildDayDHTML());
		}

		// Token: 0x17006B9F RID: 27551
		// (get) Token: 0x06016769 RID: 92009 RVA: 0x00897251 File Offset: 0x00895451
		protected int SlotsPerHour
		{
			get
			{
				return this.m_iSlotsPerHour;
			}
		}

		// Token: 0x17006BA0 RID: 27552
		// (get) Token: 0x0601676A RID: 92010 RVA: 0x00897259 File Offset: 0x00895459
		protected IList ListAllDayEvents
		{
			get
			{
				return this.m_ListAllDayEvents;
			}
		}

		// Token: 0x17006BA1 RID: 27553
		// (get) Token: 0x0601676B RID: 92011 RVA: 0x00897261 File Offset: 0x00895461
		protected IList ListMultiDaysEvents
		{
			get
			{
				return this.m_ListMultiDaysEvents;
			}
		}

		// Token: 0x17006BA2 RID: 27554
		// (get) Token: 0x0601676C RID: 92012 RVA: 0x00897269 File Offset: 0x00895469
		protected int MaxColumnsInGrid
		{
			get
			{
				return this.m_iMaxColumnsInGrid;
			}
		}

		// Token: 0x0601676D RID: 92013 RVA: 0x00897271 File Offset: 0x00895471
		protected void InitGrid()
		{
			this.InitGrid(true);
		}

		// Token: 0x0601676E RID: 92014 RVA: 0x0089727C File Offset: 0x0089547C
		internal void InitGrid(bool bAllEvents)
		{
			this.m_iMaxColumnsInGrid = 1;
			if (this.m_VisibleStartHour == null)
			{
				this.m_VisibleStartHour = new int?((int)((base.WorkDayStartHour > 0) ? (base.WorkDayStartHour - 1) : base.WorkDayStartHour));
			}
			if (this.m_VisibleEndHour == null)
			{
				this.m_VisibleEndHour = new int?((int)((base.WorkDayEndHour < 23) ? (base.WorkDayEndHour + 1) : base.WorkDayEndHour));
			}
			this.m_iHalfLineSlot = this.m_iSlotsPerHour / 2;
			this.m_iSlotSize = 60 / this.m_iSlotsPerHour;
			this.m_iTimeSlots = 24 * this.m_iSlotsPerHour;
			this.m_ChannelGrid = Array.CreateInstance(typeof(DailyTimeSlotRow), this.m_iTimeSlots);
			TimeSlotItem timeSlotItem = new TimeSlotItem(0, 0, null);
			this.InitDate();
			foreach (object obj in this.Controls)
			{
				Control control = (Control)obj;
				if (control is SPCalendarItemContainer)
				{
					SPCalendarItemContainer spcalendarItemContainer = (SPCalendarItemContainer)control;
					ISPCalendarItem ispcalendarItem = (ISPCalendarItem)spcalendarItemContainer.DataItem;
					SimpleDate simpleDate = new SimpleDate(ispcalendarItem.StartDate.Year, ispcalendarItem.StartDate.Month, ispcalendarItem.StartDate.Day);
					SimpleDate simpleDate2 = ((ispcalendarItem.EndDate.Year == 1) ? simpleDate : new SimpleDate(ispcalendarItem.EndDate.Year, ispcalendarItem.EndDate.Month, ispcalendarItem.EndDate.Day));
					bool flag = base.isMultiDayEvent(ispcalendarItem);
					bool flag2 = base.isSpecialMultidayCase(ispcalendarItem);
					bool flag3 = base.isSpecialCaseEndDate(ispcalendarItem);
					int num = SPIntlCal.LocalToJulianDay((SPCalendarType)ispcalendarItem.CalendarType, ref simpleDate, this.m_DateOptions.HijriAdjustment);
					int num2 = SPIntlCal.LocalToJulianDay((SPCalendarType)ispcalendarItem.CalendarType, ref simpleDate2, this.m_DateOptions.HijriAdjustment);
					if (num <= this.m_jdayStart && this.m_jdayEnd <= num2 && (!flag3 || num2 != this.m_jdayEnd) && (bAllEvents || (!ispcalendarItem.IsAllDayEvent && !flag)))
					{
						TimeSlotItem timeSlotItem2 = new TimeSlotItem(1, 1, spcalendarItemContainer);
						base.setCalendarItemProperties(ref timeSlotItem2, base.isMultiDayEvent(ispcalendarItem), this.m_jdayStart == num, this.m_jdayEnd == num2);
						if (ispcalendarItem.IsAllDayEvent)
						{
							this.m_ListAllDayEvents.Add(spcalendarItemContainer);
							if (spcalendarItemContainer.DataBinding)
							{
								spcalendarItemContainer.DataBind();
							}
						}
						else if (flag)
						{
							this.m_ListMultiDaysEvents.Add(timeSlotItem2.CalendarItem);
							if (spcalendarItemContainer.DataBinding)
							{
								spcalendarItemContainer.DataBind();
							}
						}
						else
						{
							this.m_VisibleStartHour = ((this.m_VisibleStartHour > ispcalendarItem.StartDate.Hour) ? new int?(ispcalendarItem.StartDate.Hour) : this.m_VisibleStartHour);
							DateTime dateTime;
							DateTime dateTime2;
							if (flag2 && num2 == this.m_jdayEnd)
							{
								this.m_VisibleEndHour = ((this.m_VisibleEndHour < ispcalendarItem.EndDate.Hour) ? new int?(ispcalendarItem.EndDate.Hour) : this.m_VisibleEndHour);
								this.m_VisibleStartHour = new int?(0);
								dateTime = new DateTime(ispcalendarItem.EndDate.Year, ispcalendarItem.EndDate.Month, ispcalendarItem.EndDate.Day, 0, 0, 0, new GregorianCalendar());
								dateTime2 = ispcalendarItem.EndDate;
							}
							else if (flag3 || flag2)
							{
								this.m_VisibleEndHour = new int?(23);
								dateTime = ispcalendarItem.StartDate;
								dateTime2 = new DateTime(ispcalendarItem.StartDate.Year, ispcalendarItem.StartDate.Month, ispcalendarItem.StartDate.Day, 23, 59, 0, new GregorianCalendar());
							}
							else
							{
								this.m_VisibleEndHour = ((this.m_VisibleEndHour < ispcalendarItem.EndDate.Hour) ? new int?(ispcalendarItem.EndDate.Hour) : this.m_VisibleEndHour);
								dateTime2 = ispcalendarItem.EndDate;
								dateTime = ispcalendarItem.StartDate;
							}
							int num3 = dateTime.Hour * this.m_iSlotsPerHour + dateTime.Minute / this.m_iSlotSize;
							TimeSpan timeSpan = dateTime2 - dateTime;
							int num4 = (int)(timeSpan.TotalMinutes / (double)this.m_iSlotSize + (double)((timeSpan.TotalMinutes % (double)this.m_iSlotSize > 0.0) ? 1 : 0));
							if (num4 == 0)
							{
								num4 = 1;
							}
							spcalendarItemContainer.MultiLineBreak = ((num4 > 1) ? "<br />" : "");
							timeSlotItem2 = new TimeSlotItem(num4, 1, spcalendarItemContainer);
							for (int i = 0; i < num4; i++)
							{
								int num5 = num3 + i;
								DailyTimeSlotRow dailyTimeSlotRow = (DailyTimeSlotRow)this.m_ChannelGrid.GetValue(num5);
								if (dailyTimeSlotRow == null)
								{
									dailyTimeSlotRow = new DailyTimeSlotRow(0, new ArrayList());
								}
								if (dailyTimeSlotRow.CountItems + 1 <= this.m_maxEventsPerDay)
								{
									dailyTimeSlotRow.CountItems++;
									if (this.m_iMaxColumnsInGrid < dailyTimeSlotRow.CountItems)
									{
										this.m_iMaxColumnsInGrid = dailyTimeSlotRow.CountItems;
									}
									dailyTimeSlotRow.ColumnItems.Add(timeSlotItem2);
									this.m_ChannelGrid.SetValue(dailyTimeSlotRow, num5);
									timeSlotItem2 = timeSlotItem;
								}
							}
						}
					}
				}
			}
			if (this.m_iMaxColumnsInGrid > 1)
			{
				foreach (object obj2 in this.m_ChannelGrid)
				{
					DailyTimeSlotRow dailyTimeSlotRow2 = (DailyTimeSlotRow)obj2;
					if (dailyTimeSlotRow2 != null)
					{
						TimeSlotItem timeSlotItem2 = (TimeSlotItem)dailyTimeSlotRow2.ColumnItems[dailyTimeSlotRow2.ColumnItems.Count - 1];
						if (timeSlotItem2.CalendarItem != null)
						{
							timeSlotItem2.ColumnSpan = this.m_iMaxColumnsInGrid - dailyTimeSlotRow2.ColumnItems.Count + 1;
						}
					}
				}
			}
		}

		// Token: 0x0601676F RID: 92015 RVA: 0x00897920 File Offset: 0x00895B20
		private void InitDate()
		{
			this.m_startDate = this.m_SelectedDate;
			this.m_endDate = this.m_startDate;
			this.m_jdayStart = ((this.m_startDate.Year == -1) ? (-1) : SPIntlCal.LocalToJulianDay(this.m_DateOptions.CalendarType, ref this.m_startDate, this.m_DateOptions.HijriAdjustment));
			this.m_jdayEnd = this.m_jdayStart;
		}

		// Token: 0x17006BA3 RID: 27555
		// (get) Token: 0x06016770 RID: 92016 RVA: 0x00897989 File Offset: 0x00895B89
		private bool IsWorkDay
		{
			get
			{
				return this.m_SelectedDate.Year != -1 && this.m_DateOptions.IsWorkDay((this.m_jdayStart + 1) % 7);
			}
		}

		// Token: 0x06016771 RID: 92017 RVA: 0x008979B0 File Offset: 0x00895BB0
		internal override string AjaxTable(DateOptions dateOpt, string newFormUrl)
		{
			this.InitRenderTable(dateOpt, newFormUrl, 0, 23);
			return this.RenderEmptyTable();
		}

		// Token: 0x06016772 RID: 92018 RVA: 0x008979C4 File Offset: 0x00895BC4
		private string RenderEmptyTable()
		{
			this.InitGrid();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("<table _date=\"{1}\" width=\"100%\" class=\"ms-cal-gempty\" cellpadding=\"0\" cellspacing=\"0\" summary=\"{0}\">\r", SPResource.GetString("CalendarDailySummaryText", new object[0]), SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_DateOptions.GetShortDateString(this.m_SelectedDate)));
			this.RenderAllDayRow(stringBuilder);
			this.RenderEvents(ref stringBuilder);
			stringBuilder.Append("</table>\r");
			return stringBuilder.ToString();
		}

		// Token: 0x06016773 RID: 92019 RVA: 0x00897A30 File Offset: 0x00895C30
		private void InitRenderTable(DateOptions dateOpt, string newItemFormUrl, int visibleStartHour, int visibleEndHour)
		{
			this.VisibleStartHour = visibleStartHour;
			this.VisibleEndHour = visibleEndHour;
			base.NewItemFormUrl = newItemFormUrl;
			this.m_DateOptions = dateOpt;
			this.m_Today = this.m_DateOptions.Today;
			this.m_SelectedDate = this.m_DateOptions.SelectedDate;
			this.m_FullDayNames = this.m_DateOptions.DayNames;
			this.m_DayNames = this.m_DateOptions.GetShortDayAbbreviation();
			this.m_ShortDayNames = this.m_DateOptions.GetDaysSuperShortAbbreviation();
			this.m_MonthDays = SPIntlCal.DaysInLocalMonth(this.m_DateOptions.CalendarType, ref this.m_SelectedDate, this.m_DateOptions.HijriAdjustment);
		}

		// Token: 0x06016774 RID: 92020 RVA: 0x00897AD8 File Offset: 0x00895CD8
		private string BuildDayDHTML()
		{
			this.InitGrid();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("<table width=\"100%\" class=\"ms-cal-gempty\" cellpadding=\"0\" cellspacing=\"0\" summary=\"{0}\">\r", SPResource.GetString("CalendarDailySummaryText", new object[0]));
			this.RenderAllDayEvents(ref stringBuilder);
			this.RenderEvents(ref stringBuilder);
			stringBuilder.Append("</table>\r");
			return stringBuilder.ToString();
		}

		// Token: 0x17006BA4 RID: 27556
		// (get) Token: 0x06016775 RID: 92021 RVA: 0x00897B2F File Offset: 0x00895D2F
		protected string StyleTime
		{
			get
			{
				return "ms-cal-time" + this.m_Suffix;
			}
		}

		// Token: 0x17006BA5 RID: 27557
		// (get) Token: 0x06016776 RID: 92022 RVA: 0x00897B41 File Offset: 0x00895D41
		protected string StyleAllDayEvent
		{
			get
			{
				return "ms-cal-alldayevent" + this.m_Suffix;
			}
		}

		// Token: 0x17006BA6 RID: 27558
		// (get) Token: 0x06016777 RID: 92023 RVA: 0x00897B53 File Offset: 0x00895D53
		protected string AllDayTimeGridCellFormat
		{
			get
			{
				return "<td class=\"{0}\">&#160;</td>";
			}
		}

		// Token: 0x06016778 RID: 92024 RVA: 0x00897B5C File Offset: 0x00895D5C
		private void RenderAllDayRow(StringBuilder str)
		{
			string text = "<tr style=\"display:none;\"><td class=\"ms-cal-weekedge\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"5\" height=\"1\" alt='' /></td>{0}";
			string text2 = "<td class=\"ms-cal-wemptycell\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"1\" height=\"1\" alt='' />";
			str.AppendFormat(CultureInfo.InvariantCulture, text, new object[] { string.Format(CultureInfo.InvariantCulture, "<td class=\"{0}\">&#160;</td>", new object[] { "ms-cal-time" + this.m_Suffix }) });
			str.Append(text2);
			str.Append("</td></tr>\r");
		}

		// Token: 0x06016779 RID: 92025 RVA: 0x00897BEC File Offset: 0x00895DEC
		protected virtual void RenderAllDayEvents(ref StringBuilder str)
		{
			if (!this.m_bShowAllDayEvents || this.m_ListAllDayEvents.Count + this.m_ListMultiDaysEvents.Count == 0)
			{
				return;
			}
			int count = this.m_ListAllDayEvents.Count;
			int count2 = this.m_ListMultiDaysEvents.Count;
			int num = 2;
			string text = "<tr><td class=\"ms-cal-weekedge\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"5\" height=\"1\" alt='' /></td>{0}<td class=\"{1}\" {2}>";
			ArrayList arrayList = new ArrayList(2);
			arrayList.Add(this.m_ListAllDayEvents);
			arrayList.Add(this.m_ListMultiDaysEvents);
			while (num-- > 0)
			{
				foreach (object obj in ((ArrayList)arrayList[num]))
				{
					str.AppendFormat(text, string.Format("<td class=\"{0}\">&#160;</td>", "ms-cal-time" + this.m_Suffix), "ms-cal-alldayevent" + this.m_Suffix, string.Format(" colspan=\"{0}\" ", this.m_iMaxColumnsInGrid + 2));
					base.OutputCalendarItem(ref str, (SPCalendarItemContainer)obj);
					str.Append("</td></tr>\r");
				}
			}
		}

		// Token: 0x17006BA7 RID: 27559
		// (get) Token: 0x0601677A RID: 92026 RVA: 0x00897D2C File Offset: 0x00895F2C
		protected string ClickTime
		{
			get
			{
				return " onclick=\"javascript:CoreInvoke('ClickTime','{2}','{0}:{1}');return false;\" target=\"_self\"";
			}
		}

		// Token: 0x0601677B RID: 92027 RVA: 0x00897D34 File Offset: 0x00895F34
		protected void GetFormatStyleLine(out string format, out string style, out string hour, int row, int slotRow, bool bEventRow)
		{
			format = "";
			style = "";
			hour = "";
			bool flag = row % this.m_iSlotsPerHour == this.m_iHalfLineSlot;
			this.m_Suffix = (base.IsCalendarRightToLeft ? "RTL" : "");
			if (!bEventRow)
			{
				hour = "&#160;";
				int num = this.VisibleStartHour + slotRow;
				if (!flag)
				{
					if (base.Time24)
					{
						hour = num.ToString() + "&#160;&#160;";
					}
					else
					{
						hour = this.m_DateOptions.Get12Hours()[num] + "&#160;";
						string text = null;
						if (num == 12 || (num == this.m_VisibleStartHour && num > 12))
						{
							text = this.m_DateOptions.PMDesignator;
						}
						else if (num == this.m_VisibleStartHour && num < 12)
						{
							text = this.m_DateOptions.AMDesignator;
						}
						if (!string.IsNullOrEmpty(text))
						{
							bool flag2 = this.m_DateOptions.TimePattern12Hour != null && this.m_DateOptions.TimePattern12Hour[0] == 't';
							if (flag2)
							{
								hour = text + hour;
							}
							else
							{
								hour += text;
							}
						}
					}
				}
			}
			if (row % this.m_iSlotsPerHour == 0)
			{
				format = (bEventRow ? "<td class=\"{0}\" {3} ><div class=\"{1}\">{2}</div></td>\r" : this.m_firstHourFormat);
				style = (bEventRow ? "ms-cal-dayhour" : "");
			}
			else if (flag)
			{
				format = (bEventRow ? "<td class=\"{0}\" {3} ><div class=\"{1}\">{2}</div></td>\r" : this.m_firstHourFormat);
				style = (bEventRow ? "ms-cal-dayhalfhour" : "halfhour");
			}
			else
			{
				format = (bEventRow ? "<td class=\"{0}\" {3} ><div class=\"{1}\">{2}</div></td>\r" : this.m_QuarterHourFormat);
				style = (bEventRow ? "ms-cal-dayhalfhour" : "halfhour");
			}
			style += (bEventRow ? this.m_Suffix : "");
		}

		// Token: 0x0601677C RID: 92028 RVA: 0x00897F2C File Offset: 0x0089612C
		protected virtual void RenderEvent(ref StringBuilder str, string className, string classNameTime, string classNameTimeGrid, int slotRow, int row, string url)
		{
			string text = "";
			str.Append("<tr>\r");
			string text2;
			string text3;
			this.GetFormatStyleLine(out text2, out text3, out text, row, slotRow, false);
			str.AppendFormat(text2, new object[]
			{
				classNameTimeGrid + ((slotRow + row == 0) ? "F" : "") + text3,
				string.Empty,
				text,
				(!string.IsNullOrEmpty(url)) ? string.Format(CultureInfo.InvariantCulture, " onclick=\"javascript:CoreInvoke('ClickTime','{2}','{0}:{1}');return false;\" target=\"_self\"", new object[]
				{
					this.m_VisibleStartHour + slotRow,
					"00",
					SPHttpUtility.UrlPathEncodeEx(url, true)
				}) : string.Empty,
				url,
				classNameTimeGrid + ((slotRow + row == 0) ? "F" : "")
			});
			this.AppendEvents(ref str, className + ((slotRow + row == 0) ? "F" : ""), slotRow, row, this.m_ChannelGrid, this.m_iMaxColumnsInGrid, 1);
			str.Append("</tr>\r");
		}

		// Token: 0x0601677D RID: 92029 RVA: 0x00898074 File Offset: 0x00896274
		private void RenderEvents(ref StringBuilder str)
		{
			string text = base.NewItemFormUrl;
			if (!string.IsNullOrEmpty(text) && text[0] != '/')
			{
				text = "/" + text;
			}
			int num = this.VisibleEndHour - this.VisibleStartHour + 1;
			string text2 = this.m_WorkHourClass + this.m_Suffix;
			for (int i = 0; i < num; i++)
			{
				string text3;
				string text4;
				if (this.IsInsideWorkHour(i))
				{
					text3 = this.m_NonWorkHourClass + this.m_Suffix;
					text4 = this.m_NonWorkHourClassEvent + this.m_Suffix;
				}
				else
				{
					text3 = this.m_WorkHourClass + this.m_Suffix;
					text4 = this.WorkHourEventClass + this.m_Suffix;
				}
				for (int j = 0; j < this.m_iSlotsPerHour; j++)
				{
					if (i == num - 1 && j == this.m_iSlotsPerHour - 1)
					{
						text3 += this.m_BottomSuffix;
						text4 += this.m_BottomSuffix;
						text2 += this.m_BottomSuffix;
					}
					this.RenderEvent(ref str, text4, text3, text2, i, j, text);
				}
			}
		}

		// Token: 0x17006BA8 RID: 27560
		// (get) Token: 0x0601677E RID: 92030 RVA: 0x00898197 File Offset: 0x00896397
		private string WorkHourEventClass
		{
			get
			{
				if (this.IsWorkDay)
				{
					return this.m_WorkHourClassEventMonday;
				}
				return this.m_WorkHourClassEventSunday;
			}
		}

		// Token: 0x0601677F RID: 92031 RVA: 0x008981B0 File Offset: 0x008963B0
		private bool IsInsideWorkHour(int iSlotRow)
		{
			return this.m_VisibleStartHour + iSlotRow < (int)base.WorkDayStartHour || this.m_VisibleStartHour + iSlotRow >= (int)base.WorkDayEndHour;
		}

		// Token: 0x06016780 RID: 92032 RVA: 0x00898258 File Offset: 0x00896458
		protected void AppendEvents(ref StringBuilder str, string className, int slot, int row, Array channels, int maxColumns, int tabIndex)
		{
			if (maxColumns > this.m_maxEventsPerDay)
			{
				maxColumns = this.m_maxEventsPerDay;
			}
			string text = "";
			string text2;
			string text3;
			this.GetFormatStyleLine(out text2, out text3, out text, row, slot, true);
			DailyTimeSlotRow dailyTimeSlotRow = (DailyTimeSlotRow)channels.GetValue((this.VisibleStartHour + slot) * this.m_iSlotsPerHour + row);
			str.AppendFormat(text2, new object[]
			{
				className,
				text3 + "F",
				this.m_strheightImage,
				string.Empty
			});
			if (dailyTimeSlotRow == null)
			{
				for (int i = 0; i < maxColumns + 1; i++)
				{
					str.AppendFormat(text2, new object[]
					{
						className,
						text3,
						this.m_strheightImage,
						string.Empty
					});
				}
				return;
			}
			ArrayList columnItems = dailyTimeSlotRow.ColumnItems;
			if (columnItems != null)
			{
				int i = 0;
				while (i < maxColumns + 1)
				{
					if (i < columnItems.Count)
					{
						TimeSlotItem timeSlotItem = (TimeSlotItem)columnItems[i];
						if (timeSlotItem.CalendarItem != null)
						{
							this.AppendTDWithEvent(ref str, ref timeSlotItem, ref i, className, tabIndex);
						}
						else
						{
							i++;
						}
					}
					else
					{
						str.AppendFormat(text2, new object[]
						{
							className,
							text3,
							this.m_strheightImage,
							string.Empty
						});
						i++;
					}
				}
			}
		}

		// Token: 0x17006BA9 RID: 27561
		// (get) Token: 0x06016781 RID: 92033 RVA: 0x008983AF File Offset: 0x008965AF
		protected string CalEventFormat
		{
			get
			{
				return "<td class=\"{0}\" {1} {2} > ";
			}
		}

		// Token: 0x06016782 RID: 92034 RVA: 0x008983B8 File Offset: 0x008965B8
		protected virtual void AppendTDWithEvent(ref StringBuilder str, ref TimeSlotItem ItemSlot, ref int nextColumn, string style, int tabIndex)
		{
			nextColumn += ItemSlot.ColumnSpan;
			str.AppendFormat(CultureInfo.InvariantCulture, "<td class=\"{0}\" {1} {2} > ", new object[]
			{
				style,
				(ItemSlot.RowSpan > 1) ? string.Format(CultureInfo.InvariantCulture, " rowspan=\"{0}\" ", new object[] { ItemSlot.RowSpan }) : "",
				(ItemSlot.ColumnSpan > 1) ? string.Format(CultureInfo.InvariantCulture, " colspan=\"{0}\" ", new object[] { ItemSlot.ColumnSpan }) : ""
			});
			ItemSlot.CalendarItem.TabIndex = tabIndex;
			if (ItemSlot.CalendarItem.DataBinding)
			{
				ItemSlot.CalendarItem.DataBind();
			}
			base.OutputCalendarItem(ref str, ItemSlot.CalendarItem);
			str.Append("</td>\r");
		}

		// Token: 0x0400E5C1 RID: 58817
		private const int c_iVisibleHours = 24;

		// Token: 0x0400E5C2 RID: 58818
		private const string m_tdSingleEvent = "<td class=\"{0}\" {1} >{2}</td>\r";

		// Token: 0x0400E5C3 RID: 58819
		private const string m_tdStartEvent = "<td class=\"{0}\" {1} {2} >\r";

		// Token: 0x0400E5C4 RID: 58820
		private const string m_tdTopFormat = "<td class=\"ms-calTop\" {0} >&#160;{1}&#160;</td>\r";

		// Token: 0x0400E5C5 RID: 58821
		private const string m_daySpanFormat = "<span style=\"cursor:hand;\" onmouseover=\"HighlightText(this, 'red');\" onmouseout=\"HighlightText(this, '');\" {0}  >{1}</span>\r";

		// Token: 0x0400E5C6 RID: 58822
		private const string m_tdTableEnd = "</table></td>\r";

		// Token: 0x0400E5C7 RID: 58823
		private const string m_openGridTD = "<td class=\"{0}\" >\r";

		// Token: 0x0400E5C8 RID: 58824
		private const string m_openTDUpperBorder = "ms-cal-upper-border";

		// Token: 0x0400E5C9 RID: 58825
		private const string m_tableOpenWithDate = "<table _date=\"{1}\" width=\"100%\" class=\"ms-cal-gempty\" cellpadding=\"0\" cellspacing=\"0\" summary=\"{0}\">\r";

		// Token: 0x0400E5CA RID: 58826
		private const string m_daythformat = " <td class=\"{0}\" ><span nowrap=\"nowrap\">{1}</span></td>\r";

		// Token: 0x0400E5CB RID: 58827
		private const string m_startTRwTable = "<tr><td><table cellpadding=\"0\" cellspacing=\"0\"><tr>";

		// Token: 0x0400E5CC RID: 58828
		private const string m_startTRTable = "<tr><td><table cellpadding=\"0\" cellspacing=\"0\" >";

		// Token: 0x0400E5CD RID: 58829
		private const string m_endTRwTable = "</tr></table></td></tr>";

		// Token: 0x0400E5CE RID: 58830
		private const string m_endTRTable = "</tr></table></td></tr>";

		// Token: 0x0400E5CF RID: 58831
		private const string m_styleTime = "ms-cal-time";

		// Token: 0x0400E5D0 RID: 58832
		private const string m_styleAllDayEvent = "ms-cal-alldayevent";

		// Token: 0x0400E5D1 RID: 58833
		private const string m_allDayTimeGridCellFormat = "<td class=\"{0}\">&#160;</td>";

		// Token: 0x0400E5D2 RID: 58834
		private const string m_allDayFormat = "<tr >{0}<td class=\"{1}\" {3}>{2}</td></tr>";

		// Token: 0x0400E5D3 RID: 58835
		private const string m_eHourFormat = "<td class=\"{0}\" {3} ><div class=\"{1}\">{2}</div></td>\r";

		// Token: 0x0400E5D4 RID: 58836
		private const string m_clicktime = " onclick=\"javascript:CoreInvoke('ClickTime','{2}','{0}:{1}');return false;\" target=\"_self\"";

		// Token: 0x0400E5D5 RID: 58837
		private const string m_clickdaytime = " onclick=\"CoreInvoke('NewItemDT','{2}','{3}','{0}:{1}');return false;\" target=\"_self\"";

		// Token: 0x0400E5D6 RID: 58838
		private const string m_styleHourEvent = "ms-cal-dayhour";

		// Token: 0x0400E5D7 RID: 58839
		private const string m_styleHalfHourEvent = "ms-cal-dayhalfhour";

		// Token: 0x0400E5D8 RID: 58840
		private const string m_calEventFormat = "<td class=\"{0}\" {1} {2} > ";

		// Token: 0x0400E5D9 RID: 58841
		private string m_Suffix = string.Empty;

		// Token: 0x0400E5DA RID: 58842
		private string m_BottomSuffix = "B";

		// Token: 0x0400E5DB RID: 58843
		private int m_maxEventsPerDay = 29;

		// Token: 0x0400E5DC RID: 58844
		private int? m_VisibleStartHour;

		// Token: 0x0400E5DD RID: 58845
		private int? m_VisibleEndHour;

		// Token: 0x0400E5DE RID: 58846
		internal string m_NonWorkHourClass = "ms-cal-noworkhour";

		// Token: 0x0400E5DF RID: 58847
		internal string m_WorkHourClass = "ms-cal-workhour";

		// Token: 0x0400E5E0 RID: 58848
		internal string m_NonWorkHourClassEvent = "ms-cal-enoworkhour";

		// Token: 0x0400E5E1 RID: 58849
		internal string m_WorkHourClassEvent = "ms-cal-eworkhour";

		// Token: 0x0400E5E2 RID: 58850
		internal string m_WorkHourClassEventSunday = "ms-cal-enoworkday";

		// Token: 0x0400E5E3 RID: 58851
		internal string m_WorkHourClassEventMonday = "ms-cal-eworkday";

		// Token: 0x0400E5E4 RID: 58852
		private bool m_bShowAllDayEvents = true;

		// Token: 0x0400E5E5 RID: 58853
		private bool m_bShowDayHeader = true;

		// Token: 0x0400E5E6 RID: 58854
		private int m_iSlotsPerHour = 2;

		// Token: 0x0400E5E7 RID: 58855
		private ArrayList m_ListAllDayEvents = new ArrayList();

		// Token: 0x0400E5E8 RID: 58856
		private ArrayList m_ListMultiDaysEvents = new ArrayList();

		// Token: 0x0400E5E9 RID: 58857
		private int m_iSlotSize;

		// Token: 0x0400E5EA RID: 58858
		private int m_iHalfLineSlot;

		// Token: 0x0400E5EB RID: 58859
		private int m_iMaxColumnsInGrid;

		// Token: 0x0400E5EC RID: 58860
		private int m_iTimeSlots;

		// Token: 0x0400E5ED RID: 58861
		private string m_firstHourFormat = "<td class=\"ms-cal-weekedge\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"5\" height=\"1\" alt='' /></td><th scope=\"row\" class=\"{0}\"  onmouseover=\"this.className = '{0}over';\" onmouseout=\"this.className = '{0}';\" {3} ><nobr>{2}</nobr></th>";

		// Token: 0x0400E5EE RID: 58862
		private string m_QuarterHourFormat = "<td class=\"ms-cal-weekedge\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"5\" height=\"1\" alt='' /></td><th scope=\"row\" class=\"{0}\"  onmouseover=\"this.className = '{0}over';\" onmouseout=\"this.className = '{0}';\" >&#160;</th>\r";

		// Token: 0x0400E5EF RID: 58863
		private string m_strheightImage = "<img border=\"0\" src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"1\" height=\"25\" alt='' />";
	}
}
