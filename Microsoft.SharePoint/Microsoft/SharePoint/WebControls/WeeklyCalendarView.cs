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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023BF RID: 9151
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WeeklyCalendarView : DailyCalendarView
	{
		// Token: 0x17006BAE RID: 27566
		// (get) Token: 0x06016789 RID: 92041 RVA: 0x00898508 File Offset: 0x00896708
		protected Array FullGrid
		{
			get
			{
				return this.m_FullGrid;
			}
		}

		// Token: 0x17006BAF RID: 27567
		// (get) Token: 0x0601678A RID: 92042 RVA: 0x00898510 File Offset: 0x00896710
		protected IList AllDayEvents
		{
			get
			{
				return this.m_AllDayEvents;
			}
		}

		// Token: 0x17006BB0 RID: 27568
		// (get) Token: 0x0601678B RID: 92043 RVA: 0x00898518 File Offset: 0x00896718
		protected int AllDayEventsCounter
		{
			get
			{
				return this.m_AllDayEventsCounter;
			}
		}

		// Token: 0x17006BB1 RID: 27569
		// (get) Token: 0x0601678C RID: 92044 RVA: 0x00898520 File Offset: 0x00896720
		protected IList WeekDaysArray
		{
			get
			{
				return this.m_WeekDaysArray;
			}
		}

		// Token: 0x0601678D RID: 92045 RVA: 0x00898528 File Offset: 0x00896728
		private void InitEmptyTable(DateOptions dateOpt, string newItemFormUrl, int visibleStartHour, int visibleEndHour)
		{
			this.m_Suffix = (base.IsCalendarRightToLeft ? "RTL" : "");
			base.VisibleStartHour = visibleStartHour;
			base.VisibleEndHour = visibleEndHour;
			base.NewItemFormUrl = newItemFormUrl;
			this.m_DateOptions = dateOpt;
			this.m_Today = this.m_DateOptions.Today;
			this.m_SelectedDate = this.m_DateOptions.SelectedDate;
			this.m_FullDayNames = this.m_DateOptions.DayNames;
			this.m_DayNames = this.m_DateOptions.GetShortDayAbbreviation();
			this.m_ShortDayNames = this.m_DateOptions.GetDaysSuperShortAbbreviation();
			this.m_MonthDays = SPIntlCal.DaysInLocalMonth(this.m_DateOptions.CalendarType, ref this.m_SelectedDate, this.m_DateOptions.HijriAdjustment);
			this.InitWeekRange();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("<table width=\"100%\" class=\"ms-cal-gempty\" cellpadding=\"0\" cellspacing=\"0\" summary=\"{0}\">\r", SPResource.GetString("CalendarWeekSummaryText", new object[0]));
			this.CreateFullGrid();
			SimpleDate selectedDate = this.m_SelectedDate;
			for (int i = 0; i < this.m_totalDays; i++)
			{
				this.m_SelectedDate = (SimpleDate)this.m_WeekDaysArray.GetValue(i);
				bool flag = this.m_SelectedDate.Year == -1;
				int num = (flag ? (-1) : SPIntlCal.LocalToJulianDay(this.m_DateOptions.CalendarType, ref this.m_SelectedDate, this.m_DateOptions.HijriAdjustment));
				base.InitGrid(false);
				this.m_FullGrid.SetValue(new WeeklyDaySlot(base.MaxColumnsInGrid, this.m_ChannelGrid, selectedDate == this.m_SelectedDate, !flag && this.m_DateOptions.IsWorkDay((num + 1) % 7)), i);
			}
			this.m_SelectedDate = selectedDate;
			base.VisibleStartHour = visibleStartHour;
			base.VisibleEndHour = visibleEndHour;
		}

		// Token: 0x0601678E RID: 92046 RVA: 0x008986E0 File Offset: 0x008968E0
		internal override string AjaxTable(DateOptions dateOpt, string newFormUrl)
		{
			this.InitEmptyTable(dateOpt, newFormUrl, 0, 23);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("<table width=\"100%\" class=\"ms-cal-gempty\" cellpadding=\"0\" cellspacing=\"0\" summary=\"{0}\">\r", SPResource.GetString("CalendarWeekSummaryText", new object[0]));
			this.RenderDaysHeader(stringBuilder);
			this.RenderEmptyAllWeekEventsRow(stringBuilder);
			this.BuildWeekDHTML(ref stringBuilder);
			stringBuilder.Append("</table>\r");
			return stringBuilder.ToString();
		}

		// Token: 0x0601678F RID: 92047 RVA: 0x00898744 File Offset: 0x00896944
		private void RenderEmptyAllWeekEventsRow(StringBuilder str)
		{
			string text = "<tr style=\"display:none;\"><td class=\"ms-cal-weekedge\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"5\" height=\"1\" alt='' /></td><td class=\"{0}\">&#160;</td>\r";
			string text2 = "<img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"1\" height=\"1\"/>";
			str.AppendFormat(CultureInfo.InvariantCulture, text, new object[] { "ms-cal-time" + this.m_Suffix });
			for (int i = 0; i < this.m_totalDays; i++)
			{
				str.AppendFormat(CultureInfo.InvariantCulture, "<td class=\"{0}\" {1}>{2}&#160;</td>\r", new object[]
				{
					"ms-cal-wemptycell" + ((i == 0) ? "L" : ""),
					string.Format(CultureInfo.InvariantCulture, " colspan=\"{0}\" ", new object[] { 3 }),
					text2
				});
			}
			str.Append("</tr>\r");
		}

		// Token: 0x17006BB2 RID: 27570
		// (get) Token: 0x06016790 RID: 92048 RVA: 0x00898824 File Offset: 0x00896A24
		// (set) Token: 0x06016791 RID: 92049 RVA: 0x0089882C File Offset: 0x00896A2C
		[Bindable(true)]
		[DefaultValue(false)]
		[Category("Data")]
		[Description("When WorkWeek property is set to true - this indicates 5 days view")]
		public bool IsWorkWeek
		{
			get
			{
				return this.m_bWorkWeek;
			}
			set
			{
				this.m_bWorkWeek = value;
			}
		}

		// Token: 0x17006BB3 RID: 27571
		// (get) Token: 0x06016792 RID: 92050 RVA: 0x00898835 File Offset: 0x00896A35
		// (set) Token: 0x06016793 RID: 92051 RVA: 0x0089883D File Offset: 0x00896A3D
		[Description("Show header with Weekly Date's range.")]
		[Category("Data")]
		[DefaultValue(true)]
		[Bindable(true)]
		public bool ShowWeekHeader
		{
			get
			{
				return this.m_bShowWeekHeader;
			}
			set
			{
				this.m_bShowWeekHeader = value;
			}
		}

		// Token: 0x06016794 RID: 92052 RVA: 0x00898846 File Offset: 0x00896A46
		protected void CreateFullGrid()
		{
			this.m_FullGrid = Array.CreateInstance(typeof(WeeklyDaySlot), this.m_totalDays);
		}

		// Token: 0x06016795 RID: 92053 RVA: 0x00898864 File Offset: 0x00896A64
		protected override void RenderCalendar(HtmlTextWriter output)
		{
			this.m_writer = output;
			this.m_Suffix = (base.IsCalendarRightToLeft ? "RTL" : "");
			base.InitCalendar();
			this.InitWeekRange();
			this.InitAllWeekEventArray();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("<table width=\"100%\" class=\"ms-cal-gempty\" cellpadding=\"0\" cellspacing=\"0\" summary=\"{0}\">\r", SPResource.GetString("CalendarWeekSummaryText", new object[0]));
			this.CreateFullGrid();
			SimpleDate selectedDate = this.m_SelectedDate;
			int num = (int)((base.WorkDayStartHour > 0) ? (base.WorkDayStartHour - 1) : base.WorkDayStartHour);
			int num2 = (int)((base.WorkDayEndHour < 23) ? (base.WorkDayEndHour + 1) : base.WorkDayEndHour);
			for (int i = 0; i < this.m_totalDays; i++)
			{
				this.m_SelectedDate = (SimpleDate)this.m_WeekDaysArray.GetValue(i);
				bool flag = this.m_SelectedDate.Year == -1;
				int num3 = (flag ? (-1) : SPIntlCal.LocalToJulianDay(this.m_DateOptions.CalendarType, ref this.m_SelectedDate, this.m_DateOptions.HijriAdjustment));
				base.InitGrid(false);
				num = ((base.VisibleStartHour < num) ? base.VisibleStartHour : num);
				num2 = ((base.VisibleEndHour > num2) ? base.VisibleEndHour : num2);
				this.m_FullGrid.SetValue(new WeeklyDaySlot(base.MaxColumnsInGrid, this.m_ChannelGrid, selectedDate == this.m_SelectedDate, !flag && this.m_DateOptions.IsWorkDay((num3 + 1) % 7)), i);
			}
			this.m_SelectedDate = selectedDate;
			base.VisibleStartHour = num;
			base.VisibleEndHour = num2;
			this.RenderDaysHeader(stringBuilder);
			this.RenderAllWeekEvents(stringBuilder);
			this.BuildWeekDHTML(ref stringBuilder);
			stringBuilder.Append("</table>\r");
			this.m_writer.Write(stringBuilder);
		}

		// Token: 0x06016796 RID: 92054 RVA: 0x00898A28 File Offset: 0x00896C28
		protected void InitWeekRange()
		{
			this.m_startDate = this.m_SelectedDate;
			int num = SPIntlCal.LocalToJulianDay(this.m_DateOptions.CalendarType, ref this.m_startDate, this.m_DateOptions.HijriAdjustment);
			int num2 = (num + 1) % 7;
			int firstDayOfWeek = this.m_DateOptions.FirstDayOfWeek;
			this.m_preDays = 0;
			this.m_jdayStart = num;
			if (num2 != firstDayOfWeek)
			{
				this.m_preDays = (num2 - firstDayOfWeek + 7) % 7;
				this.m_jdayStart -= this.m_preDays;
			}
			if (this.IsWorkWeek)
			{
				num2 = (this.m_jdayStart + 1) % 7;
				if (num2 != 1)
				{
					this.m_jdayStart += num2 - 1;
				}
				this.m_totalDays = 5;
			}
			else
			{
				this.m_totalDays = 7;
			}
			try
			{
				SPIntlCal.JulianDayToLocal(this.m_DateOptions.CalendarType, this.m_jdayStart, ref this.m_startDate, this.m_DateOptions.HijriAdjustment);
			}
			catch
			{
				this.m_startDate.Year = -1;
			}
			this.m_jdayEnd = this.m_jdayStart + this.m_totalDays - 1;
			this.m_endDate = this.m_SelectedDate;
			try
			{
				SPIntlCal.JulianDayToLocal(this.m_DateOptions.CalendarType, this.m_jdayEnd, ref this.m_endDate, this.m_DateOptions.HijriAdjustment);
			}
			catch
			{
				this.m_endDate.Year = -1;
			}
			if (this.m_WeekDaysArray == null)
			{
				this.m_WeekDaysArray = Array.CreateInstance(typeof(SimpleDate), this.m_totalDays);
			}
			SimpleDate startDate = this.m_startDate;
			for (int i = 0; i < this.m_totalDays; i++)
			{
				try
				{
					if (this.m_startDate.Year > -1)
					{
						this.m_WeekDaysArray.SetValue(this.m_DateOptions.AddDays(this.m_startDate, i), i);
					}
					else
					{
						SPIntlCal.JulianDayToLocal(this.m_DateOptions.CalendarType, this.m_jdayStart + i, ref startDate, this.m_DateOptions.HijriAdjustment);
						this.m_WeekDaysArray.SetValue(startDate, i);
					}
				}
				catch (Exception)
				{
					startDate.Year = -1;
					this.m_WeekDaysArray.SetValue(startDate, i);
				}
			}
		}

		// Token: 0x06016797 RID: 92055 RVA: 0x00898C6C File Offset: 0x00896E6C
		protected void InitAllWeekEventArray()
		{
			int num = 2;
			this.m_AllDayEvents = Array.CreateInstance(typeof(ArrayList), this.m_totalDays);
			ArrayList arrayList = new ArrayList(2);
			arrayList.Add(this.AllDayItems);
			arrayList.Add(this.MultiDaysItems);
			while (num-- > 0)
			{
				foreach (object obj in ((ArrayList)arrayList[num]))
				{
					if (obj is SPCalendarItemContainer)
					{
						SPCalendarItemContainer spcalendarItemContainer = (SPCalendarItemContainer)obj;
						ISPCalendarItem ispcalendarItem = (ISPCalendarItem)spcalendarItemContainer.DataItem;
						SimpleDate simpleDate = new SimpleDate(ispcalendarItem.StartDate.Year, ispcalendarItem.StartDate.Month, ispcalendarItem.StartDate.Day);
						SimpleDate simpleDate2 = ((ispcalendarItem.EndDate.Year == 1) ? simpleDate : new SimpleDate(ispcalendarItem.EndDate.Year, ispcalendarItem.EndDate.Month, ispcalendarItem.EndDate.Day));
						bool flag = base.isMultiDayEvent(ispcalendarItem);
						bool flag2 = base.isSpecialCaseEndDate(ispcalendarItem);
						int num2 = SPIntlCal.LocalToJulianDay((SPCalendarType)ispcalendarItem.CalendarType, ref simpleDate, this.m_DateOptions.HijriAdjustment);
						int num3 = SPIntlCal.LocalToJulianDay((SPCalendarType)ispcalendarItem.CalendarType, ref simpleDate2, this.m_DateOptions.HijriAdjustment);
						if (num2 <= this.m_jdayEnd && this.m_jdayStart <= num3)
						{
							flag2 = flag2 && num3 <= this.m_jdayEnd;
							num2 = ((num2 > this.m_jdayStart) ? num2 : this.m_jdayStart);
							num3 = ((num3 < this.m_jdayEnd) ? num3 : this.m_jdayEnd);
							int num4 = num3 - num2;
							if (num4 >= 0 && (num4 != 0 || !flag2))
							{
								if (flag && !flag2)
								{
									num4++;
								}
								num4 += ((num4 > 0) ? 0 : 1);
								ArrayList arrayList2 = (ArrayList)this.m_AllDayEvents.GetValue(num2 - this.m_jdayStart);
								if (arrayList2 == null)
								{
									arrayList2 = new ArrayList();
								}
								if (ispcalendarItem.CalendarType != (int)this.m_DateOptions.CalendarType)
								{
									int num5 = SPIntlCal.LocalToJulianDay((SPCalendarType)ispcalendarItem.CalendarType, ref simpleDate, this.m_DateOptions.HijriAdjustment);
									SPIntlCal.JulianDayToLocal(this.m_DateOptions.CalendarType, num5, ref simpleDate, this.m_DateOptions.HijriAdjustment, num5);
									num5 = SPIntlCal.LocalToJulianDay((SPCalendarType)ispcalendarItem.CalendarType, ref simpleDate2, this.m_DateOptions.HijriAdjustment);
									SPIntlCal.JulianDayToLocal(this.m_DateOptions.CalendarType, num5, ref simpleDate2, this.m_DateOptions.HijriAdjustment, num5);
								}
								TimeSlotItem timeSlotItem = new TimeSlotItem(0, num4, spcalendarItemContainer);
								base.setCalendarItemProperties(ref timeSlotItem, flag, simpleDate >= (SimpleDate)this.m_WeekDaysArray.GetValue(0), simpleDate2 <= (SimpleDate)this.m_WeekDaysArray.GetValue(6));
								arrayList2.Add(timeSlotItem);
								if (spcalendarItemContainer.DataBinding)
								{
									spcalendarItemContainer.DataBind();
								}
								this.m_AllDayEvents.SetValue(arrayList2, num2 - this.m_jdayStart);
								this.m_AllDayEventsCounter++;
							}
						}
					}
				}
			}
		}

		// Token: 0x06016798 RID: 92056 RVA: 0x00898FE0 File Offset: 0x008971E0
		private void RenderDaysHeader(StringBuilder str)
		{
			string text = "<td class=\"ms-cal-weekedge\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"5\" height=\"1\" alt='' /></td><td class=\"{0}\" >{1}</td>";
			str.Append("<tr>\r");
			str.AppendFormat(text, "ms-cal-weekempty" + this.m_Suffix, "&#160;");
			string text2 = "ms-cal-wtopday" + this.m_Suffix;
			string text3 = "ms-cal-wtopdayfocus" + this.m_Suffix;
			string text4 = "ms-cal-wtopday-today" + this.m_Suffix;
			for (int i = 0; i < this.m_totalDays; i++)
			{
				SimpleDate simpleDate = (SimpleDate)this.m_WeekDaysArray.GetValue(i);
				SimpleDate simpleDate2 = simpleDate;
				if (base.AlternateCalendar != SPCalendarType.None && base.AlternateCalendar != this.m_DateOptions.CalendarType)
				{
					try
					{
						int num = SPIntlCal.LocalToJulianDay(this.m_DateOptions.CalendarType, ref simpleDate, this.m_DateOptions.HijriAdjustment);
						SPIntlCal.JulianDayToLocal(base.AlternateCalendar, num, ref simpleDate2, this.m_DateOptions.HijriAdjustment, num);
					}
					catch (ArgumentException)
					{
						simpleDate2.Year = -1;
					}
				}
				if (simpleDate.Year > -1)
				{
					string shortDateString = this.m_DateOptions.GetShortDateString(simpleDate);
					bool flag = simpleDate == this.m_Today;
					str.Append(string.Format((simpleDate == this.m_SelectedDate) ? "<th scope=\"col\" nowrap=\"nowrap\" {4} class=\"{1}\"  onmouseover=\"this.className = '{1}over';\" onmouseout=\"this.className = '{1}';\" onclick=\"javascript:MoveToViewDate('{2}','Day');\" _date=\"{5}\">{0}</th>\n\r" : "<th scope=\"col\" nowrap=\"nowrap\" {4} class=\"{3}\" onmouseover=\"this.className = '{3}over';\" onmouseout=\"this.className = '{3}';\"  onclick=\"javascript:MoveToViewDate('{2}','Day');\" _date=\"{5}\">{0}</th>\n\r", new object[]
					{
						string.Format("<div><div class=\"{5}\"><a href=\"javascript:MoveToViewDate('{3}','Day');\"  tabindex=\"{4}\" >{0}&#160;<span>{1}{2}</span></a></div></div>", new object[]
						{
							this.m_DateOptions.GetDayChar(simpleDate.Day),
							this.m_FullDayNames[(i + this.m_DateOptions.FirstDayOfWeek) % 7],
							(base.AlternateCalendar != SPCalendarType.None && simpleDate2.Year > -1) ? ("(" + this.m_DateOptions.GetDayChar(simpleDate2.Day, base.AlternateCalendar) + ")") : "",
							SPHttpUtility.EcmaScriptStringLiteralEncode(shortDateString),
							(int)this.TabIndex + i,
							"ms-cal-header-spacer"
						}),
						flag ? text4 : ((i != 0) ? text3 : (text3 + "L")),
						SPHttpUtility.EcmaScriptStringLiteralEncode(shortDateString),
						flag ? text4 : ((i != 0) ? text2 : (text2 + "L")),
						string.Format(" colspan=\"{0}\" ", 2 + ((WeeklyDaySlot)this.m_FullGrid.GetValue(i)).MaxCountItems),
						SPHttpUtility.HtmlEncode(shortDateString)
					}));
				}
				else
				{
					str.AppendFormat("<td {1} class=\"{0}\" >&#160;{2}&#160;</td>", text2, string.Format(" colspan=\"{0}\" ", 2 + ((WeeklyDaySlot)this.m_FullGrid.GetValue(i)).MaxCountItems), this.m_FullDayNames[(i + this.m_DateOptions.FirstDayOfWeek) % 7]);
				}
			}
			str.Append("</tr>\r");
		}

		// Token: 0x06016799 RID: 92057 RVA: 0x008992EC File Offset: 0x008974EC
		private void RenderAllWeekEvents(StringBuilder str)
		{
			if (this.m_AllDayEventsCounter < 1)
			{
				return;
			}
			string text = "<tr><td class=\"ms-cal-weekedge\"><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" width=\"5\" height=\"1\" alt='' /></td><td class=\"{0}\">&#160;</td>\r";
			int num = this.m_totalDays;
			while (this.m_AllDayEventsCounter > 0)
			{
				num = 0;
				str.AppendFormat(text, "ms-cal-time" + this.m_Suffix);
				for (;;)
				{
					bool flag = false;
					if (num >= this.m_AllDayEvents.Length)
					{
						break;
					}
					ArrayList arrayList = (ArrayList)this.m_AllDayEvents.GetValue(num);
					if (arrayList != null && arrayList.Count > 0)
					{
						flag = this.processItem(str, arrayList[0], ref num);
					}
					if (!flag)
					{
						str.AppendFormat("<td class=\"{0}\" {1}>&#160;</td>\r", "ms-cal-wemptycell" + ((num == 0) ? "L" : ""), string.Format(" colspan=\"{0}\" ", 2 + ((WeeklyDaySlot)this.m_FullGrid.GetValue(num)).MaxCountItems));
						num++;
					}
					else
					{
						arrayList.RemoveAt(0);
						this.m_AllDayEventsCounter--;
					}
				}
				str.Append("</tr>\r");
			}
		}

		// Token: 0x0601679A RID: 92058 RVA: 0x0089940C File Offset: 0x0089760C
		private bool processItem(StringBuilder str, object obj, ref int idx)
		{
			if (obj == null)
			{
				return false;
			}
			string text = this.m_Suffix + ((idx == 0) ? "L" : "");
			TimeSlotItem timeSlotItem = (TimeSlotItem)obj;
			int columnSpan = timeSlotItem.ColumnSpan;
			int num = 0;
			if (timeSlotItem.CalendarItem.DataItem is ISPCalendarItem)
			{
				while (columnSpan-- > 0)
				{
					num += ((WeeklyDaySlot)this.m_FullGrid.GetValue(idx + columnSpan)).MaxCountItems;
					num += 2;
				}
				ISPCalendarItem ispcalendarItem = (ISPCalendarItem)timeSlotItem.CalendarItem.DataItem;
				str.AppendFormat("<td class=\"{0}\" {1} >\r", "ms-cal-walldayevent" + text, (timeSlotItem.ColumnSpan > 1) ? string.Format(" colspan=\"{0}\" ", num) : string.Format(" colspan=\"{0}\" ", 2 + ((WeeklyDaySlot)this.m_FullGrid.GetValue(idx)).MaxCountItems));
				timeSlotItem.CalendarItem.TabIndex = (int)this.TabIndex + idx;
				base.OutputCalendarItem(ref str, timeSlotItem.CalendarItem);
				str.Append("</td>\r");
				idx += timeSlotItem.ColumnSpan;
				return true;
			}
			return false;
		}

		// Token: 0x0601679B RID: 92059 RVA: 0x00899538 File Offset: 0x00897738
		protected virtual void BuildWeekDHTML(ref StringBuilder str)
		{
			string text = string.Empty;
			string text2 = "";
			string text3 = string.Empty;
			string text4 = string.Empty;
			string text5 = base.NewItemFormUrl;
			if (!string.IsNullOrEmpty(text5) && text5[0] != '/')
			{
				text5 = "/" + text5;
			}
			int num = base.VisibleEndHour - base.VisibleStartHour + 1;
			text4 = this.m_WorkHourClass + this.m_Suffix;
			for (int i = 0; i < num; i++)
			{
				for (int j = 0; j < base.SlotsPerHour; j++)
				{
					str.Append("<tr>\r");
					string text6;
					string text7;
					base.GetFormatStyleLine(out text6, out text7, out text2, j, i, false);
					if (i == num - 1 && j == base.SlotsPerHour - 1)
					{
						text4 += this.m_BottomSuffix;
					}
					str.AppendFormat(text6, new object[]
					{
						text4 + ((i + j == 0) ? "F" : "") + text7,
						string.Empty,
						text2,
						(!string.IsNullOrEmpty(base.ClickTime)) ? string.Format(CultureInfo.InvariantCulture, base.ClickTime, new object[]
						{
							base.VisibleStartHour + i,
							"00",
							SPHttpUtility.UrlPathEncodeEx(text5, true)
						}) : string.Empty,
						text5,
						text4 + ((i + j == 0) ? "F" : "")
					});
					for (int k = 0; k < this.m_FullGrid.Length; k++)
					{
						WeeklyDaySlot weeklyDaySlot = (WeeklyDaySlot)this.m_FullGrid.GetValue(k);
						if (base.VisibleStartHour + i < (int)base.WorkDayStartHour || base.VisibleStartHour + i >= (int)base.WorkDayEndHour)
						{
							text3 = this.m_NonWorkHourClass + this.m_Suffix;
							text = this.m_NonWorkHourClassEvent + this.m_Suffix;
						}
						else
						{
							text = (weeklyDaySlot.IsWorkDay ? this.m_WorkHourClassEventMonday : this.m_WorkHourClassEventSunday) + this.m_Suffix;
						}
						if (i == num - 1 && j == base.SlotsPerHour - 1)
						{
							text3 += this.m_BottomSuffix;
							text += this.m_BottomSuffix;
						}
						base.AppendEvents(ref str, text + ((i + j == 0) ? "F" : ""), i, j, weeklyDaySlot.ColumnItems, weeklyDaySlot.MaxCountItems, (int)this.TabIndex + k);
					}
					str.Append("</tr>\r");
				}
			}
		}

		// Token: 0x0400E5F4 RID: 58868
		private const string m_styleTime = "ms-cal-time";

		// Token: 0x0400E5F5 RID: 58869
		private const string m_styleEmptyCell = "ms-cal-wemptycell";

		// Token: 0x0400E5F6 RID: 58870
		private const string m_sRTL = "RTL";

		// Token: 0x0400E5F7 RID: 58871
		private const string m_sL = "L";

		// Token: 0x0400E5F8 RID: 58872
		private const string m_startWeeklyHeader = "<tr><td><table width=\"100%\" cellpadding=\"0\" cellspacing=\"0\">\r";

		// Token: 0x0400E5F9 RID: 58873
		private const string m_formatWeeklyHeader = "<td class=\"{0}\"  nowrap=\"nowrap\"> {1} - {2} </td>\r";

		// Token: 0x0400E5FA RID: 58874
		private const string m_endWeeklyHeader = "</table></td></tr>\r";

		// Token: 0x0400E5FB RID: 58875
		private Array m_FullGrid;

		// Token: 0x0400E5FC RID: 58876
		private bool m_bWorkWeek;

		// Token: 0x0400E5FD RID: 58877
		private bool m_bShowWeekHeader = true;

		// Token: 0x0400E5FE RID: 58878
		private Array m_AllDayEvents;

		// Token: 0x0400E5FF RID: 58879
		private int m_AllDayEventsCounter;

		// Token: 0x0400E600 RID: 58880
		internal Array m_WeekDaysArray;

		// Token: 0x0400E601 RID: 58881
		private string m_Suffix = string.Empty;

		// Token: 0x0400E602 RID: 58882
		private string m_BottomSuffix = "B";
	}
}
