using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023C0 RID: 9152
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MonthlyCalendarView : SPCalendarBase
	{
		// Token: 0x17006BB4 RID: 27572
		// (get) Token: 0x0601679C RID: 92060 RVA: 0x008997DB File Offset: 0x008979DB
		// (set) Token: 0x0601679D RID: 92061 RVA: 0x008997E3 File Offset: 0x008979E3
		[DefaultValue(true)]
		[Category("Data")]
		[Description("Show Month and Year header.")]
		[Bindable(true)]
		public bool ShowMonthHeader
		{
			get
			{
				return this.m_ShowMonthHeader;
			}
			set
			{
				this.m_ShowMonthHeader = value;
			}
		}

		// Token: 0x17006BB5 RID: 27573
		// (get) Token: 0x0601679E RID: 92062 RVA: 0x008997EC File Offset: 0x008979EC
		// (set) Token: 0x0601679F RID: 92063 RVA: 0x008997F4 File Offset: 0x008979F4
		[Description("Show Month and Year header.")]
		[DefaultValue(true)]
		[Bindable(true)]
		[Category("Data")]
		public bool ShowWeekDaysHeader
		{
			get
			{
				return this.m_ShowWeekDaysHeader;
			}
			set
			{
				this.m_ShowWeekDaysHeader = value;
			}
		}

		// Token: 0x17006BB6 RID: 27574
		// (get) Token: 0x060167A0 RID: 92064 RVA: 0x008997FD File Offset: 0x008979FD
		// (set) Token: 0x060167A1 RID: 92065 RVA: 0x00899805 File Offset: 0x00897A05
		[Description("Show maximum Events per Day. Minimum is 3.")]
		[Category("Data")]
		[Bindable(true)]
		[DefaultValue(3)]
		public int MaxVisibleEvents
		{
			get
			{
				return this.m_cchanMaxUser;
			}
			set
			{
				if (value < 32 && value > 3)
				{
					this.m_cchanMaxUser = value;
				}
			}
		}

		// Token: 0x17006BB7 RID: 27575
		// (get) Token: 0x060167A2 RID: 92066 RVA: 0x00899817 File Offset: 0x00897A17
		// (set) Token: 0x060167A3 RID: 92067 RVA: 0x0089981F File Offset: 0x00897A1F
		[Bindable(true)]
		[Category("Data")]
		[Description("String represent expanded weeks in monthly view. Minimum is 7 symbols(0 |1) in string. Default : all rows are collapsed ('000000').")]
		[DefaultValue("")]
		public string ExpandedWeeks
		{
			get
			{
				return this.m_expandedWeeks;
			}
			set
			{
				if (((value != null) & (value.Length <= 7)) && SPUtility.IsValidStringInput("^[01]*$", value))
				{
					this.m_expandedWeeks = value;
				}
			}
		}

		// Token: 0x060167A4 RID: 92068 RVA: 0x0089984B File Offset: 0x00897A4B
		protected override void RenderCalendar(HtmlTextWriter output)
		{
			base.InitCalendar();
			this.SetVisibleEventsCount();
			this.m_writer = output;
			this.m_writer.Write(this.BuildDHTMLMonth());
		}

		// Token: 0x060167A5 RID: 92069 RVA: 0x00899871 File Offset: 0x00897A71
		private void SetVisibleEventsCount()
		{
			this.m_cchanMax = ((this.m_cchanMaxUser > this.m_cchanMin) ? this.m_cchanMaxUser : this.m_cchanMin);
		}

		// Token: 0x060167A6 RID: 92070 RVA: 0x00899898 File Offset: 0x00897A98
		private int getFreeChannel(int week, int day)
		{
			for (int i = this.m_WeekMinChannel[week]; i < this.m_WeekRowCount[week] + 1; i++)
			{
				if (this.getValue(week, day, i).CalendarItem == null)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060167A7 RID: 92071 RVA: 0x008998D8 File Offset: 0x00897AD8
		private void bumpItemCount(int week, int day, int pass, bool bAdjustment)
		{
			int num = ((pass == 2 || !this.m_bNeedExpansion[week]) ? this.m_cchanMax : this.m_WeekRowCount[week]);
			TimeSlotItem value = this.getValue(week, day, num);
			value.RowSpan++;
			if (bAdjustment)
			{
				if (this.m_WeekMaxUsedChannel[week] < this.m_WeekRowCount[week] + value.RowSpan)
				{
					this.m_WeekMaxUsedChannel[week] = this.m_WeekRowCount[week] + value.RowSpan;
				}
			}
			else
			{
				int num2 = this.m_WeekMaxUsedChannel[week] - this.m_cchanMax + value.RowSpan;
				if (num2 > this.m_WeekHiddenItems[week])
				{
					this.m_WeekHiddenItems[week] = num2;
				}
			}
			this.setValue(value, week, day, num);
		}

		// Token: 0x060167A8 RID: 92072 RVA: 0x0089998D File Offset: 0x00897B8D
		private bool needExpansion(string weekInfo)
		{
			return !string.IsNullOrEmpty(weekInfo) && SPUtility.IsValidStringInput("[1]", weekInfo);
		}

		// Token: 0x060167A9 RID: 92073 RVA: 0x008999A4 File Offset: 0x00897BA4
		private void initExpansionCheck(int weeks, string weekInfo)
		{
			int num = weeks;
			this.m_bNeedExpansion = new bool[weeks];
			if (this.needExpansion(weekInfo))
			{
				while (num-- > 0)
				{
					this.m_bNeedExpansion[num] = ((num < weekInfo.Length && weekInfo[num] == '1') ? true : false);
				}
				return;
			}
			while (num-- > 0)
			{
				this.m_bNeedExpansion[num] = false;
			}
		}

		// Token: 0x060167AA RID: 92074 RVA: 0x00899A04 File Offset: 0x00897C04
		private void setWeekChannelCount(int weeks)
		{
			int num = weeks;
			if (this.m_WeekRowCount == null)
			{
				this.m_WeekRowCount = new int[weeks];
				while (num-- > 0)
				{
					this.m_WeekRowCount[num] = this.m_cchanMax;
				}
			}
			if (this.m_WeekHiddenItems == null)
			{
				this.m_WeekHiddenItems = new int[weeks];
				while (num-- > 0)
				{
					this.m_WeekHiddenItems[num] = 0;
				}
			}
		}

		// Token: 0x060167AB RID: 92075 RVA: 0x00899A68 File Offset: 0x00897C68
		private void resetWeekMinChannel(int weeks)
		{
			int num = weeks;
			if (this.m_WeekMinChannel == null)
			{
				this.m_WeekMinChannel = new int[weeks];
			}
			while (num-- > 0)
			{
				this.m_WeekMinChannel[num] = 0;
			}
			num = weeks;
			if (this.m_WeekMaxUsedChannel == null)
			{
				this.m_WeekMaxUsedChannel = new int[weeks];
			}
			while (num-- > 0)
			{
				this.m_WeekMaxUsedChannel[num] = -1;
			}
		}

		// Token: 0x060167AC RID: 92076 RVA: 0x00899AC8 File Offset: 0x00897CC8
		private void propagateWeekMinChannels(int weeks)
		{
			int num = weeks;
			while (num-- > 0)
			{
				this.m_WeekMinChannel[num] = this.m_WeekMaxUsedChannel[num] + 1;
				if (this.m_bNeedExpansion[num] && this.m_WeekRowCount[num] < this.m_WeekMaxUsedChannel[num])
				{
					this.m_WeekRowCount[num] = this.m_WeekMaxUsedChannel[num];
				}
			}
		}

		// Token: 0x060167AD RID: 92077 RVA: 0x00899B20 File Offset: 0x00897D20
		private void InitChannelGrid(int weeks, int daysInWeek, int pass)
		{
			if (this.m_ChannelGrid == null)
			{
				this.m_ChannelGrid = Array.CreateInstance(typeof(MonthlyCalendarView.WeekSlot), weeks);
			}
			for (int i = 0; i < weeks; i++)
			{
				if (this.m_bNeedExpansion[i] && this.m_WeekRowCount[i] > this.m_cchanMax)
				{
					this.m_ChannelGrid.SetValue(new MonthlyCalendarView.WeekSlot(this.m_WeekRowCount[i], Array.CreateInstance(typeof(TimeSlotItem), daysInWeek, this.m_WeekRowCount[i] + 1)), i);
				}
				else
				{
					this.m_ChannelGrid.SetValue(new MonthlyCalendarView.WeekSlot(this.m_cchanMax, Array.CreateInstance(typeof(TimeSlotItem), daysInWeek, this.m_cchanMax + 1)), i);
				}
			}
		}

		// Token: 0x060167AE RID: 92078 RVA: 0x00899BDC File Offset: 0x00897DDC
		private void InitMonthRange()
		{
			this.m_startDate = this.m_SelectedDate;
			this.m_startDate.Day = 1;
			int num = SPIntlCal.LocalToJulianDay(this.m_DateOptions.CalendarType, ref this.m_startDate, this.m_DateOptions.HijriAdjustment);
			int num2 = (num + 1) % 7;
			int firstDayOfWeek = this.m_DateOptions.FirstDayOfWeek;
			this.m_preDays = 0;
			this.m_jdayStart = num;
			if (num2 != firstDayOfWeek)
			{
				this.m_preDays = (num2 - firstDayOfWeek + 7) % 7;
				this.m_jdayStart -= this.m_preDays;
				try
				{
					SPIntlCal.JulianDayToLocal(this.m_DateOptions.CalendarType, this.m_jdayStart, ref this.m_startDate, this.m_DateOptions.HijriAdjustment);
				}
				catch (ArgumentOutOfRangeException)
				{
					this.m_startDate.Year = -1;
				}
			}
			this.m_totalDays = 7 * ((this.m_MonthDays + this.m_preDays + 6) / 7);
			this.m_jdayEnd = this.m_jdayStart + this.m_totalDays - 1;
			this.m_endDate = this.m_SelectedDate;
			try
			{
				SPIntlCal.JulianDayToLocal(this.m_DateOptions.CalendarType, this.m_jdayEnd, ref this.m_endDate, this.m_DateOptions.HijriAdjustment);
			}
			catch (ArgumentOutOfRangeException)
			{
				this.m_endDate.Year = -1;
			}
		}

		// Token: 0x060167AF RID: 92079 RVA: 0x00899D30 File Offset: 0x00897F30
		private void InitGrid()
		{
			this.InitMonthRange();
			int num = this.m_totalDays / 7;
			int num2 = 7;
			int i = (this.needExpansion(this.m_expandedWeeks) ? 2 : 1);
			ArrayList arrayList = new ArrayList(3);
			arrayList.Add(this.DayItems);
			arrayList.Add(this.AllDayItems);
			arrayList.Add(this.MultiDaysItems);
			this.initExpansionCheck(num, this.m_expandedWeeks);
			while (i > 0)
			{
				this.setWeekChannelCount(num);
				this.resetWeekMinChannel(num);
				this.InitChannelGrid(num, num2, i);
				int num3 = 3;
				bool flag = true;
				while (num3-- > 0)
				{
					foreach (object obj in ((ArrayList)arrayList[num3]))
					{
						if (obj is SPCalendarItemContainer)
						{
							try
							{
								TimeSlotItem timeSlotItem = default(TimeSlotItem);
								timeSlotItem.CalendarItem = (SPCalendarItemContainer)obj;
								timeSlotItem.ColumnSpan = 0;
								timeSlotItem.RowSpan = 0;
								ISPCalendarItem ispcalendarItem = timeSlotItem.CalendarItem.DataItem as ISPCalendarItem;
								SimpleDate simpleDate = new SimpleDate(ispcalendarItem.StartDate.Year, ispcalendarItem.StartDate.Month, ispcalendarItem.StartDate.Day);
								SimpleDate simpleDate2 = ((ispcalendarItem.EndDate.Year == 1) ? simpleDate : new SimpleDate(ispcalendarItem.EndDate.Year, ispcalendarItem.EndDate.Month, ispcalendarItem.EndDate.Day));
								int num4 = SPIntlCal.LocalToJulianDay((SPCalendarType)ispcalendarItem.CalendarType, ref simpleDate, this.m_DateOptions.HijriAdjustment);
								bool flag2 = base.isMultiDayEvent(ispcalendarItem);
								bool flag3 = num4 >= this.m_jdayStart;
								num4 = ((num4 > this.m_jdayStart) ? num4 : this.m_jdayStart);
								int num5 = SPIntlCal.LocalToJulianDay((SPCalendarType)ispcalendarItem.CalendarType, ref simpleDate2, this.m_DateOptions.HijriAdjustment);
								bool flag4 = num5 <= this.m_jdayEnd;
								num5 = ((num5 < this.m_jdayEnd) ? num5 : this.m_jdayEnd);
								int num6 = num4 - this.m_jdayStart;
								int num7 = num6 / num2;
								int num8 = num6 % num2;
								if (num5 - num4 >= 0)
								{
									int num9 = num5 - num4;
									if (flag2 && !base.isSpecialCaseEndDate(ispcalendarItem))
									{
										num9++;
									}
									num9 += ((num9 > 0) ? 0 : 1);
									int num10 = num9;
									int num11 = num7 - 1;
									TimeSlotItem timeSlotItem2 = timeSlotItem;
									object obj2 = new object();
									SPCalendarItemContainer spcalendarItemContainer = new SPCalendarItemContainer(obj2);
									int num12 = this.getFreeChannel(num7, num8);
									int j = 0;
									while (j < num9)
									{
										int num13 = num7 + (num8 + j) / num2;
										if (num11 >= num13)
										{
											timeSlotItem2.CalendarItem = spcalendarItemContainer;
											timeSlotItem2.ColumnSpan = 0;
											goto IL_0379;
										}
										num11 = num13;
										num12 = this.getFreeChannel(num13, (num8 + j) % num2);
										if (num12 == -1)
										{
											this.bumpItemCount(num13, (num8 + j) % num2, i, flag);
										}
										else
										{
											if (flag2)
											{
												SPCalendarItemContainer spcalendarItemContainer2 = new SPCalendarItemContainer(((SPCalendarItemContainer)obj).DataItem);
												this.ItemMultiDayTemplate.InstantiateIn(spcalendarItemContainer2);
												spcalendarItemContainer2.DataBinding = true;
												timeSlotItem2.CalendarItem = spcalendarItemContainer2;
											}
											else
											{
												timeSlotItem2.CalendarItem = (SPCalendarItemContainer)obj;
											}
											if (num11 > num7)
											{
												num10 = num9 - ((num11 - num7) * num2 - num8);
											}
											if (num10 > 1)
											{
												num6 = num2 - (num8 + j) % num2;
												flag4 = num10 <= num6;
												timeSlotItem2.ColumnSpan = ((num10 > num6) ? num6 : num10);
												goto IL_0379;
											}
											timeSlotItem2.ColumnSpan = num10;
											goto IL_0379;
										}
										IL_03DA:
										j++;
										continue;
										IL_0379:
										if (num12 <= -1)
										{
											this.bumpItemCount(num13, (num8 + j) % num2, i, flag);
											goto IL_03DA;
										}
										if (i == 1)
										{
											base.setCalendarItemProperties(ref timeSlotItem2, flag2, flag3, flag4);
											flag3 = (flag4 = false);
										}
										this.setValue(timeSlotItem2, num11, (num8 + j) % num2, num12);
										if (num12 == this.m_WeekRowCount[num11])
										{
											this.bumpItemCount(num11, (num8 + j) % num2, i, flag);
											goto IL_03DA;
										}
										goto IL_03DA;
									}
								}
							}
							catch (ArgumentException)
							{
							}
						}
					}
					if (flag)
					{
						this.propagateWeekMinChannels(num);
						flag = false;
					}
				}
				if (i == 2)
				{
					this.calculateMaxWeekCount(num, num2);
				}
				i--;
			}
			this.calculateRowSpans(num, num2);
		}

		// Token: 0x060167B0 RID: 92080 RVA: 0x0089A1BC File Offset: 0x008983BC
		private void setValue(TimeSlotItem objItem, int week, int day, int channel)
		{
			MonthlyCalendarView.WeekSlot weekSlot = (MonthlyCalendarView.WeekSlot)this.m_ChannelGrid.GetValue(week);
			weekSlot.ColumnItems.SetValue(objItem, day, channel);
			this.m_ChannelGrid.SetValue(weekSlot, week);
			if (channel > this.m_WeekMaxUsedChannel[week])
			{
				this.m_WeekMaxUsedChannel[week] = channel;
			}
		}

		// Token: 0x060167B1 RID: 92081 RVA: 0x0089A214 File Offset: 0x00898414
		private TimeSlotItem getValue(int week, int day, int channal)
		{
			MonthlyCalendarView.WeekSlot weekSlot = this.m_ChannelGrid.GetValue(week) as MonthlyCalendarView.WeekSlot;
			return (TimeSlotItem)weekSlot.ColumnItems.GetValue(day, channal);
		}

		// Token: 0x060167B2 RID: 92082 RVA: 0x0089A248 File Offset: 0x00898448
		private void calculateMaxWeekCount(int maxWeek, int maxDays)
		{
			for (int i = 0; i < maxWeek; i++)
			{
				if (this.m_bNeedExpansion[i])
				{
					int num = this.m_WeekRowCount[i];
					for (int j = 0; j < maxDays; j++)
					{
						TimeSlotItem value = this.getValue(i, j, this.m_cchanMax);
						try
						{
							if (value.CalendarItem != null && this.m_WeekRowCount[i] + this.m_WeekHiddenItems[i] > num)
							{
								num = this.m_WeekRowCount[i] + this.m_WeekHiddenItems[i];
							}
						}
						catch (ArgumentOutOfRangeException)
						{
						}
					}
					this.m_WeekRowCount[i] = num;
				}
			}
		}

		// Token: 0x060167B3 RID: 92083 RVA: 0x0089A2DC File Offset: 0x008984DC
		private void calculateRowSpans(int maxWeek, int maxDays)
		{
			object obj = new object();
			SPCalendarItemContainer spcalendarItemContainer = new SPCalendarItemContainer(obj);
			for (int i = 0; i < maxWeek; i++)
			{
				for (int j = 0; j < maxDays; j++)
				{
					for (int k = 0; k <= this.m_WeekRowCount[i]; k++)
					{
						TimeSlotItem value = this.getValue(i, j, k);
						try
						{
							if (value.CalendarItem != null && value.CalendarItem.DataItem is ISPCalendarItem)
							{
								if (value.RowSpan == 0)
								{
									if (value.CalendarItem.DataItem != null && k < this.m_WeekRowCount[i] && value.ColumnSpan < 2)
									{
										int l = this.m_WeekRowCount[i] - k - 1;
										while (l > 0 && this.getValue(i, j, k + l).CalendarItem == null)
										{
											l--;
										}
										if (l == 0)
										{
											value.RowSpan = this.m_WeekRowCount[i] - k;
											this.setValue(value, i, j, k);
											for (l = this.m_WeekRowCount[i] - k - 1; l > 0; l--)
											{
												this.setValue(new TimeSlotItem(-1, 0, spcalendarItemContainer), i, j, k + l);
											}
										}
									}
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

		// Token: 0x060167B4 RID: 92084 RVA: 0x0089A444 File Offset: 0x00898644
		private string BuildDHTMLMonth()
		{
			this.InitGrid();
			StringBuilder stringBuilder = new StringBuilder();
			SimpleDate simpleDate = this.m_startDate;
			stringBuilder.AppendFormat("<table width=\"100%\" class=\"ms-cal-gempty\" cellpadding=\"0\" cellspacing=\"0\" summary=\"{0}\">\r", SPResource.GetString("CalendarMonthSummaryText", new object[0]));
			int weekCount = this.WeekCount;
			int num = 7;
			this.RenderWeekDayNames(ref stringBuilder);
			for (int i = 0; i < weekCount; i++)
			{
				this.getCurrentDateInMonth(ref simpleDate, i, 0);
				SimpleDate simpleDate2 = simpleDate;
				this.RenderDayHeader(ref stringBuilder, ref simpleDate2, i, i == weekCount - 1);
				simpleDate2 = simpleDate;
				this.RenderWeekTab(ref stringBuilder, ref simpleDate2, i, i == weekCount - 1);
				for (int j = 0; j <= this.m_WeekRowCount[i] + 1; j++)
				{
					if (j != 0)
					{
						stringBuilder.Append("<tr>\r");
					}
					simpleDate2 = simpleDate;
					for (int k = 0; k < num; k++)
					{
						this.getCurrentDateInMonth(ref simpleDate2, i, k);
						if (j <= this.m_WeekRowCount[i])
						{
							TimeSlotItem value = this.getValue(i, k, j);
							SPCalendarItemContainer calendarItem = value.CalendarItem;
							if (simpleDate2.Year == -1)
							{
								this.AppendEmptyTD(ref stringBuilder, k, simpleDate2);
							}
							else if (j == this.m_WeekRowCount[i])
							{
								int num2 = this.m_WeekRowCount[i] - this.m_cchanMax;
								bool flag = false;
								while (this.m_bNeedExpansion[i] && num2 > 0)
								{
									TimeSlotItem value2 = this.getValue(i, k, j - num2);
									if (value2.CalendarItem != null && value2.RowSpan != -1)
									{
										flag = true;
										break;
									}
									num2--;
								}
								this.AppendLastTD(ref stringBuilder, k, i, value.RowSpan, flag, simpleDate2, (int)this.TabIndex + i * num + k);
							}
							else if (calendarItem != null && value.ColumnSpan != 0)
							{
								this.AppendEventTD(ref stringBuilder, k, calendarItem, value.ColumnSpan, value.RowSpan, simpleDate2, (int)this.TabIndex + i * num + k);
							}
							else if (calendarItem == null && value.RowSpan != -1)
							{
								this.AppendEmptyTD(ref stringBuilder, k, simpleDate2);
							}
						}
						else
						{
							this.AppendBottomTD(ref stringBuilder, k, simpleDate2);
						}
						simpleDate2.Day++;
					}
					stringBuilder.Append("</tr>\r");
				}
				simpleDate = simpleDate2;
			}
			stringBuilder.Append("</table>\r");
			return stringBuilder.ToString();
		}

		// Token: 0x17006BB8 RID: 27576
		// (get) Token: 0x060167B5 RID: 92085 RVA: 0x0089A679 File Offset: 0x00898879
		internal int WeekCount
		{
			get
			{
				return this.m_totalDays / 7;
			}
		}

		// Token: 0x060167B6 RID: 92086 RVA: 0x0089A684 File Offset: 0x00898884
		private void getCurrentDateInMonth(ref SimpleDate dateCur, int iweek, int iday)
		{
			if (7 * iweek + iday == this.m_preDays)
			{
				dateCur = this.m_SelectedDate;
				dateCur.Day = 1;
				return;
			}
			if (7 * iweek + iday == this.m_preDays + this.m_MonthDays)
			{
				dateCur = this.m_endDate;
				dateCur.Day = 1;
			}
		}

		// Token: 0x060167B7 RID: 92087 RVA: 0x0089A6DC File Offset: 0x008988DC
		private void RenderWeekDayNames(ref StringBuilder str)
		{
			if (!this.m_ShowWeekDaysHeader)
			{
				return;
			}
			str.Append("<tr>\r");
			str.AppendFormat("<td class=\"{0}\" {2}>{1}</td>", "ms-cal-weekempty", "&#160;", "");
			str.AppendFormat("<td class=\"{0}\" {2}>{1}</td>", "ms-cal-weekempty", "&#160;", "");
			for (int i = 0; i < 7; i++)
			{
				str.AppendFormat("<th scope=\"col\" class=\"{0}\" >{1}</th>", "ms-cal-weekname", string.Format("<div align=\"center\" class=\"{0}\">&#160;{1}&#160;</div>", "ms-cal-weekday", this.m_FullDayNames[(i + this.m_DateOptions.FirstDayOfWeek) % 7]));
			}
			str.Append("</tr>\r");
		}

		// Token: 0x060167B8 RID: 92088 RVA: 0x0089A788 File Offset: 0x00898988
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

		// Token: 0x060167B9 RID: 92089 RVA: 0x0089A7F4 File Offset: 0x008989F4
		protected virtual string GetDayStyle(int j, SimpleDate currDate, SimpleDate selectedDate, bool lastRow, bool separationRow, bool multiDayEvent)
		{
			string text = "ms-cal-workitem";
			j = (j + this.m_DateOptions.FirstDayOfWeek) % 7;
			if (currDate == selectedDate)
			{
				text = "ms-cal-todayitem";
			}
			else
			{
				if (currDate.Month != selectedDate.Month)
				{
					return this.GetStyleNoData(j == 0, lastRow, separationRow, multiDayEvent);
				}
				if (!this.m_DateOptions.IsWorkDay(j))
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

		// Token: 0x060167BA RID: 92090 RVA: 0x0089A8AC File Offset: 0x00898AAC
		private void RenderWeekTab(ref StringBuilder str, ref SimpleDate currDateInWeek, int week, bool lastWeek)
		{
			SimpleDate simpleDate = currDateInWeek;
			SimpleDate simpleDate2 = currDateInWeek;
			if (currDateInWeek.Year == -1)
			{
				simpleDate = this.m_SelectedDate;
				simpleDate.Day = 1;
				SPIntlCal.JulianDayToLocal(this.m_DateOptions.CalendarType, this.m_jdayStart + 7 - 1, ref simpleDate2, this.m_DateOptions.HijriAdjustment);
			}
			else
			{
				try
				{
					simpleDate2 = this.m_DateOptions.AddDays(currDateInWeek, 6);
				}
				catch (Exception)
				{
					simpleDate2 = this.m_SelectedDate;
					simpleDate2.Day = SPIntlCal.DaysInLocalMonth(this.m_DateOptions.CalendarType, ref this.m_SelectedDate, base.HijriAdjustment);
				}
			}
			string text = string.Format(CultureInfo.InvariantCulture, "{0} - {1}", new object[]
			{
				this.m_DateOptions.GetMonthDayDateString(base.IsCalendarRightToLeft ? simpleDate2 : simpleDate),
				this.m_DateOptions.GetMonthDayDateString(base.IsCalendarRightToLeft ? simpleDate : simpleDate2)
			});
			str.Append("<tr>\r");
			str.AppendFormat("<td class=\"{0}\" {2}>{1}</td>", "ms-cal-weekempty", "&#160;", string.Format(CultureInfo.InvariantCulture, " rowspan=\"{0}\" ", new object[] { this.m_WeekRowCount[week] + 2 }));
			str.AppendFormat("<th scope=\"row\" class=\"ms-cal-week{4}\" onmouseover=\"this.className='ms-cal-weekselected{3}';\" onmouseout=\"this.className='ms-cal-week{4}';\" {0} title=\"{7}\" onclick=\"{1}\" ><div class=\"ms-cal-weekbox\"{5}> <a href=\"{1}\" tabindex=\"{6}\" title=\"{7}\" >{2}</a></div></th>\n\r", new object[]
			{
				string.Format(CultureInfo.InvariantCulture, " rowspan=\"{0}\" ", new object[] { this.m_WeekRowCount[week] + 2 }),
				string.Format(CultureInfo.InvariantCulture, "javascript:MoveToViewDate('{0}','Week');", new object[] { SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_DateOptions.GetShortDateString(simpleDate)) }),
				string.Format(CultureInfo.InvariantCulture, this.m_blankImageForWeekFormat, new object[] { text }),
				base.IsCalendarRightToLeft ? "RTL" : "",
				base.IsCalendarRightToLeft ? (lastWeek ? "RTLB" : "RTL") : (lastWeek ? "B" : ""),
				base.IsCalendarRightToLeft ? "RTL" : "",
				(int)this.TabIndex + week * 7 - 1,
				text
			});
		}

		// Token: 0x060167BB RID: 92091 RVA: 0x0089AB0C File Offset: 0x00898D0C
		private void RenderDayHeader(ref StringBuilder str, ref SimpleDate currDateInWeek, int week, bool lastWeek)
		{
			str.Append("<tr>\r");
			str.Append(string.Format(CultureInfo.InvariantCulture, "<td class=\"{0}\" {2}>{1}</td>", new object[] { "ms-cal-weekempty", "&#160;", "" }));
			str.Append(string.Format(CultureInfo.InvariantCulture, "<td class=\"{0}\" {2}>{1}</td>", new object[] { "ms-cal-weekempty", "&#160;", "" }));
			for (int i = 0; i < 7; i++)
			{
				this.getCurrentDateInMonth(ref currDateInWeek, week, i);
				this.AppendTopTD(ref str, i, week, currDateInWeek);
				currDateInWeek.Day++;
			}
			str.Append("</tr>\r");
		}

		// Token: 0x060167BC RID: 92092 RVA: 0x0089ABD8 File Offset: 0x00898DD8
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
			bool flag = currDateInWeek == this.m_SelectedDate;
			bool flag2 = currDateInWeek == this.m_Today;
			if (currDateInWeek.Year == -1)
			{
				str.AppendFormat("<td class=\"{0}\" {1}><div>&#160;</div></td>\n\r", text, "");
				return;
			}
			string shortDateString = this.m_DateOptions.GetShortDateString(currDateInWeek);
			SimpleDate simpleDate = currDateInWeek;
			if (base.AlternateCalendar != SPCalendarType.None && base.AlternateCalendar != this.m_DateOptions.CalendarType)
			{
				try
				{
					int num = SPIntlCal.LocalToJulianDay(this.m_DateOptions.CalendarType, ref currDateInWeek, this.m_DateOptions.HijriAdjustment);
					SPIntlCal.JulianDayToLocal(base.AlternateCalendar, num, ref simpleDate, this.m_DateOptions.HijriAdjustment, num);
				}
				catch (ArgumentException)
				{
					simpleDate.Year = -1;
				}
			}
			if (!base.ShowAllData && currDateInWeek.Month != this.m_SelectedDate.Month)
			{
				str.AppendFormat("<td class=\"{0}\" {1}><div>&#160;</div></td>\n\r", this.GetStyleNoData(iday == 0, false, false, false), string.Format(CultureInfo.InvariantCulture, " rowspan=\"{0}\" ", new object[] { this.m_WeekRowCount[week] + 2 }));
				return;
			}
			str.AppendFormat("<td class=\"{2}\" onmouseover=\"this.className = '{1}';\" onmouseout=\"this.className = '{2}';\"  onclick=\"MoveToViewDate('{3}','Day');\" _date=\"{5}\"><div><a href=\"javascript:MoveToViewDate('{3}','Day');\" tabindex=\"{4}\" >{0}</a></div></td>\n\r", new object[]
			{
				string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[]
				{
					this.m_DateOptions.GetDayChar(currDateInWeek.Day),
					(base.AlternateCalendar != SPCalendarType.None && simpleDate.Year > -1) ? ("&#160;&#160;(" + this.m_DateOptions.GetDayChar(simpleDate.Day, base.AlternateCalendar) + ")") : ""
				}),
				flag2 ? text6 : (flag ? text4 : text2),
				flag2 ? text5 : (flag ? text3 : text),
				SPHttpUtility.EcmaScriptStringLiteralEncode(shortDateString),
				(int)this.TabIndex + week * 7 + iday,
				SPHttpUtility.HtmlEncode(shortDateString)
			});
		}

		// Token: 0x060167BD RID: 92093 RVA: 0x0089AE74 File Offset: 0x00899074
		protected virtual void AppendEventTD(ref StringBuilder str, int iday, SPCalendarItemContainer oEvent, int colspan, int rowspan, SimpleDate currDateInWeek, int tabIndex)
		{
			if ((!base.ShowAllData && currDateInWeek.Month != this.m_SelectedDate.Month) || currDateInWeek.Year == -1)
			{
				return;
			}
			str.AppendFormat(CultureInfo.InvariantCulture, "<td class=\"{0}\" {1} {2} >", new object[]
			{
				this.GetDayStyle(iday, currDateInWeek, this.m_SelectedDate, false, false, colspan > 1),
				(colspan > 1) ? string.Format(CultureInfo.InvariantCulture, " colspan=\"{0}\" ", new object[] { colspan }) : string.Empty,
				(rowspan > 1) ? string.Format(CultureInfo.InvariantCulture, " rowspan=\"{0}\" ", new object[] { rowspan }) : string.Empty
			});
			oEvent.TabIndex = tabIndex;
			if (oEvent.DataBinding)
			{
				oEvent.DataBind();
			}
			base.OutputCalendarItem(ref str, oEvent);
			str.Append("</td>\r");
		}

		// Token: 0x060167BE RID: 92094 RVA: 0x0089AF68 File Offset: 0x00899168
		protected virtual void AppendEmptyTD(ref StringBuilder str, int iday, SimpleDate currDateInWeek)
		{
			str.Append(((!base.ShowAllData && currDateInWeek.Month != this.m_SelectedDate.Month) || currDateInWeek.Year == -1) ? string.Format(CultureInfo.InvariantCulture, "<td class=\"{0}\" {1}><div>&#160;</div></td>\n\r", new object[]
			{
				this.GetStyleNoData(iday == 0, true, true, false),
				string.Empty
			}) : string.Format(CultureInfo.InvariantCulture, "<td class=\"{0}\" {1}>&#160;</td>\n\r", new object[]
			{
				this.GetDayStyle(iday, currDateInWeek, this.m_SelectedDate, false, false, false),
				string.Empty
			}));
		}

		// Token: 0x060167BF RID: 92095 RVA: 0x0089B008 File Offset: 0x00899208
		protected virtual void AppendBottomTD(ref StringBuilder str, int iday, SimpleDate currDateInWeek)
		{
			str.Append(((!base.ShowAllData && currDateInWeek.Month != this.m_SelectedDate.Month) || currDateInWeek.Year == -1) ? string.Format(CultureInfo.InvariantCulture, "<td class=\"{0}\" {1}><div>&#160;</div></td>\n\r", new object[]
			{
				this.GetStyleNoData(iday == 0, true, true, false),
				string.Empty
			}) : string.Format(CultureInfo.InvariantCulture, "<td class=\"{0}\" {1}>&#160;</td>\n\r", new object[]
			{
				this.GetDayStyle(iday, currDateInWeek, this.m_SelectedDate, true, true, false),
				string.Empty
			}));
		}

		// Token: 0x060167C0 RID: 92096 RVA: 0x0089B0B8 File Offset: 0x008992B8
		protected virtual void AppendLastTD(ref StringBuilder str, int iday, int iweek, int itemCount, bool bNeedCollapseText, SimpleDate currDateInWeek, int tabindex)
		{
			string text = "";
			string text2 = "";
			string text3 = "&#160;";
			char[] array;
			if (!string.IsNullOrEmpty(this.m_expandedWeeks))
			{
				array = this.m_expandedWeeks.ToCharArray();
			}
			else
			{
				RuntimeHelpers.InitializeArray(array = new char[7], fieldof(<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x60160ec-1).FieldHandle);
			}
			char[] array2 = array;
			if (bNeedCollapseText && !string.IsNullOrEmpty(this.m_expandedWeeks) && iweek < array2.Length && array2[iweek] == '1')
			{
				array2[iweek] = '0';
				text2 = "collapsebttn";
				text = SPResource.GetString("Collapse", new object[0]);
			}
			if (itemCount > 0 && (string.IsNullOrEmpty(this.m_expandedWeeks) || iweek > array2.Length || array2[iweek] == '0'))
			{
				array2[iweek] = '1';
				text2 = "expandbttn";
				text = ((itemCount > 1) ? string.Format(CultureInfo.InvariantCulture, SPResource.GetString("TwoMore", new object[0]), new object[] { itemCount }) : SPResource.GetString("OneMore", new object[0]));
			}
			if (!string.IsNullOrEmpty(text))
			{
				text3 = string.Format(CultureInfo.InvariantCulture, "<a href=\"javascript:\" class=\"ms-cal-more\" onclick=\"GetMonthView('{0}');return false;\" tabindex=\"{4}\" ><NOBR><img border=\"0\" src=\"{2}{3}.gif\" width=\"9\" height=\"7\" alt='' /> {1}</NOBR></a>", new object[]
				{
					new string(array2),
					text,
					this.m_imagesDirectory,
					text2,
					tabindex
				});
			}
			str.Append(((!base.ShowAllData && currDateInWeek.Month != this.m_SelectedDate.Month) || currDateInWeek.Year == -1) ? "" : string.Format(CultureInfo.InvariantCulture, "<td class=\"{0}\" >{1}</td>\n\r", new object[]
			{
				this.GetDayStyle(iday, currDateInWeek, this.m_SelectedDate, false, false, false),
				text3
			}));
		}

		// Token: 0x0400E603 RID: 58883
		private const string m_tdSingleEvent = "<td class=\"{0}\" >{1}</td>\n\r";

		// Token: 0x0400E604 RID: 58884
		private const string m_tdEmptyEvent = "<td class=\"{0}\" {1}>&#160;</td>\n\r";

		// Token: 0x0400E605 RID: 58885
		private const string m_tdStartEvent = "<td class=\"{0}\" {1} {2} >";

		// Token: 0x0400E606 RID: 58886
		private const string m_tdTopFormat = "<td class=\"{0}\" {1}><div>&#160;</div></td>\n\r";

		// Token: 0x0400E607 RID: 58887
		private const string m_tdTopNumFormat = "<td class=\"{2}\" onmouseover=\"this.className = '{1}';\" onmouseout=\"this.className = '{2}';\"  onclick=\"MoveToViewDate('{3}','Day');\" _date=\"{5}\"><div><a href=\"javascript:MoveToViewDate('{3}','Day');\" tabindex=\"{4}\" >{0}</a></div></td>\n\r";

		// Token: 0x0400E608 RID: 58888
		private const string m_topNumNavLink = "{0}{1}";

		// Token: 0x0400E609 RID: 58889
		private const string m_weekDayNameFormat = "<div align=\"center\" class=\"{0}\">&#160;{1}&#160;</div>";

		// Token: 0x0400E60A RID: 58890
		private const string m_weekNameFormat = "<td class=\"{0}\" {2}>{1}</td>";

		// Token: 0x0400E60B RID: 58891
		private const string m_weekNameHeaderFormat = "<th scope=\"col\" class=\"{0}\" >{1}</th>";

		// Token: 0x0400E60C RID: 58892
		private const string m_weekNavFormat = "<th scope=\"row\" class=\"ms-cal-week{4}\" onmouseover=\"this.className='ms-cal-weekselected{3}';\" onmouseout=\"this.className='ms-cal-week{4}';\" {0} title=\"{7}\" onclick=\"{1}\" ><div class=\"ms-cal-weekbox\"{5}> <a href=\"{1}\" tabindex=\"{6}\" title=\"{7}\" >{2}</a></div></th>\n\r";

		// Token: 0x0400E60D RID: 58893
		private const string m_weekNavLink = "javascript:MoveToViewDate('{0}','Week');";

		// Token: 0x0400E60E RID: 58894
		private const string m_NewItemNavLink = " onclick=\"CoreInvoke('NewItemDay','{0}','{1}');\" ";

		// Token: 0x0400E60F RID: 58895
		private const string m_strOnClickExpandCollapse = "<a href=\"javascript:\" class=\"ms-cal-more\" onclick=\"GetMonthView('{0}');return false;\" tabindex=\"{4}\" ><NOBR><img border=\"0\" src=\"{2}{3}.gif\" width=\"9\" height=\"7\" alt='' /> {1}</NOBR></a>";

		// Token: 0x0400E610 RID: 58896
		private const string m_expandButton = "expandbttn";

		// Token: 0x0400E611 RID: 58897
		private const string m_collapseButton = "collapsebttn";

		// Token: 0x0400E612 RID: 58898
		private const string m_CssClassTopDay = "ms-cal-topday";

		// Token: 0x0400E613 RID: 58899
		private const string m_CssClassTopDayMouseOver = "ms-cal-topdayover";

		// Token: 0x0400E614 RID: 58900
		private const string m_CssClassTopDayFocus = "ms-cal-topdayfocus";

		// Token: 0x0400E615 RID: 58901
		private const string m_CssClassTopDayFocusOver = "ms-cal-topdayfocusover";

		// Token: 0x0400E616 RID: 58902
		private const string m_CssClassTopDayToday = "ms-cal-topday-today";

		// Token: 0x0400E617 RID: 58903
		private const string m_CssClassTopDayTodayOver = "ms-cal-topday-todayover";

		// Token: 0x0400E618 RID: 58904
		private const string m_CssClassWeekName = "ms-cal-weekname";

		// Token: 0x0400E619 RID: 58905
		private const string m_CssClassWeekEmpty = "ms-cal-weekempty";

		// Token: 0x0400E61A RID: 58906
		private const string m_CssClassWeekDay = "ms-cal-weekday";

		// Token: 0x0400E61B RID: 58907
		private const string m_CssClassNoDataLeft = "ms-cal-nodataLeft";

		// Token: 0x0400E61C RID: 58908
		private const string m_CssClassNoDataMid = "ms-cal-nodataMid";

		// Token: 0x0400E61D RID: 58909
		private const string m_CssClassNoDataLeftBottom = "ms-cal-nodataLeftBtm";

		// Token: 0x0400E61E RID: 58910
		private const string m_CssClassNoDataBottom = "ms-cal-nodataBtm";

		// Token: 0x0400E61F RID: 58911
		private const string m_CssClassMultisDayItem = "ms-cal-muworkitem";

		// Token: 0x0400E620 RID: 58912
		private const string m_CssClassItem = "ms-cal-workitem";

		// Token: 0x0400E621 RID: 58913
		private const string m_CssClassSundayItem = "ms-cal-noworkitem";

		// Token: 0x0400E622 RID: 58914
		private const string m_CssClassTodayItem = "ms-cal-todayitem";

		// Token: 0x0400E623 RID: 58915
		private const string m_sRTL = "RTL";

		// Token: 0x0400E624 RID: 58916
		private const string m_sL = "L";

		// Token: 0x0400E625 RID: 58917
		private const string m_sB = "B";

		// Token: 0x0400E626 RID: 58918
		private const string m_s2 = "2";

		// Token: 0x0400E627 RID: 58919
		private bool m_ShowMonthHeader = true;

		// Token: 0x0400E628 RID: 58920
		private bool m_ShowWeekDaysHeader = true;

		// Token: 0x0400E629 RID: 58921
		private int m_cchanMin = 3;

		// Token: 0x0400E62A RID: 58922
		private int m_cchanMaxUser = 3;

		// Token: 0x0400E62B RID: 58923
		private int m_cchanMax;

		// Token: 0x0400E62C RID: 58924
		private string m_expandedWeeks;

		// Token: 0x0400E62D RID: 58925
		private int[] m_WeekRowCount;

		// Token: 0x0400E62E RID: 58926
		private int[] m_WeekMinChannel;

		// Token: 0x0400E62F RID: 58927
		private int[] m_WeekMaxUsedChannel;

		// Token: 0x0400E630 RID: 58928
		private int[] m_WeekHiddenItems;

		// Token: 0x0400E631 RID: 58929
		private bool[] m_bNeedExpansion;

		// Token: 0x0400E632 RID: 58930
		private string m_blankImageForWeekFormat = "<img border=\"0\" src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" class=\"ms-cal-blankimage\" alt=\"{0}\" />";

		// Token: 0x0400E633 RID: 58931
		private string m_imagesDirectory = "/" + SPUtility.ContextLayoutsFolder + "/images/";

		// Token: 0x020023C1 RID: 9153
		private class WeekSlot
		{
			// Token: 0x060167C2 RID: 92098 RVA: 0x0089B2C7 File Offset: 0x008994C7
			internal WeekSlot(int c, Array a)
			{
				this.MaxCountItems = c;
				this.ColumnItems = a;
			}

			// Token: 0x0400E634 RID: 58932
			internal int MaxCountItems;

			// Token: 0x0400E635 RID: 58933
			internal Array ColumnItems;
		}
	}
}
