using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023B3 RID: 9139
	internal class SPCalendarNavigationProperty
	{
		// Token: 0x060166C0 RID: 91840 RVA: 0x0089472A File Offset: 0x0089292A
		public SPCalendarNavigationProperty(DateOptions dateOptions, DateOptions alternateDateOptions, SPCalendarType calendarType, SPCalendarType alternateCalendarType, string direction, string viewType, string selectedDate)
		{
			this.m_DateOptions = dateOptions;
			this.m_AlternateDateOptions = alternateDateOptions;
			this.m_alternateCalendarType = alternateCalendarType;
			this.m_calendarType = calendarType;
			this.m_direction = direction;
			this.m_viewType = viewType;
			this.m_selectedDate = selectedDate;
		}

		// Token: 0x17006B5C RID: 27484
		// (get) Token: 0x060166C1 RID: 91841 RVA: 0x00894767 File Offset: 0x00892967
		private SPCalendarType AlternateCalendarType
		{
			get
			{
				return this.m_alternateCalendarType;
			}
		}

		// Token: 0x17006B5D RID: 27485
		// (get) Token: 0x060166C2 RID: 91842 RVA: 0x0089476F File Offset: 0x0089296F
		private SPCalendarType CalendarType
		{
			get
			{
				return this.m_calendarType;
			}
		}

		// Token: 0x17006B5E RID: 27486
		// (get) Token: 0x060166C3 RID: 91843 RVA: 0x00894777 File Offset: 0x00892977
		private string Direction
		{
			get
			{
				return this.m_direction;
			}
		}

		// Token: 0x17006B5F RID: 27487
		// (get) Token: 0x060166C4 RID: 91844 RVA: 0x0089477F File Offset: 0x0089297F
		private string ViewType
		{
			get
			{
				return this.m_viewType;
			}
		}

		// Token: 0x060166C5 RID: 91845 RVA: 0x00894787 File Offset: 0x00892987
		private DateOptions getAlternateDateOptions()
		{
			return this.m_AlternateDateOptions;
		}

		// Token: 0x060166C6 RID: 91846 RVA: 0x0089478F File Offset: 0x0089298F
		private DateOptions getDateOptions()
		{
			return this.m_DateOptions;
		}

		// Token: 0x17006B60 RID: 27488
		// (get) Token: 0x060166C7 RID: 91847 RVA: 0x00894798 File Offset: 0x00892998
		public string HeaderDate
		{
			get
			{
				DateOptions dateOptions = this.getDateOptions();
				DateOptions alternateDateOptions = this.getAlternateDateOptions();
				bool flag = this.AlternateCalendarType != SPCalendarType.None;
				bool flag2 = dateOptions.isEastAsiaCalendar();
				bool flag3 = flag && alternateDateOptions.isEastAsiaCalendar();
				SimpleDate selectedDate = dateOptions.SelectedDate;
				string text;
				string text2;
				if (string.IsNullOrEmpty(this.Direction))
				{
					text = "<span dir=\"rtl\">";
					text2 = "</span>";
				}
				else
				{
					text = "";
					text2 = "";
				}
				if (this.AlternateCalendarType != SPCalendarType.None && this.AlternateCalendarType != this.CalendarType)
				{
					try
					{
						int num = SPIntlCal.LocalToJulianDay(this.m_DateOptions.CalendarType, ref selectedDate, this.m_DateOptions.HijriAdjustment);
						SPIntlCal.JulianDayToLocal(this.AlternateCalendarType, num, ref selectedDate, this.m_DateOptions.HijriAdjustment, num);
					}
					catch (ArgumentException)
					{
						flag = false;
					}
				}
				string viewType;
				if ((viewType = this.ViewType) != null)
				{
					if (viewType == "day" || viewType == "daygroup")
					{
						return SPHttpUtility.NoEncode(dateOptions.GetDowLongDateString(dateOptions.SelectedDate) + (flag ? string.Concat(new string[]
						{
							" ",
							text,
							"(",
							alternateDateOptions.GetDowLongDateString(selectedDate),
							")",
							text2
						}) : ""));
					}
					if (viewType == "week" || viewType == "weekgroup")
					{
						SimpleDate selectedDate2 = dateOptions.SelectedDate;
						SimpleDate selectedDate3 = dateOptions.SelectedDate;
						int num2 = SPIntlCal.LocalToJulianDay(this.m_DateOptions.CalendarType, ref selectedDate2, this.m_DateOptions.HijriAdjustment);
						int num3 = (num2 + 1) % 7;
						int firstDayOfWeek = this.m_DateOptions.FirstDayOfWeek;
						int num4 = num2;
						if (num3 != firstDayOfWeek)
						{
							int num5 = (num3 - firstDayOfWeek + 7) % 7;
							num4 -= num5;
						}
						try
						{
							SPIntlCal.JulianDayToLocal(this.m_DateOptions.CalendarType, num4, ref selectedDate2, this.m_DateOptions.HijriAdjustment);
						}
						catch
						{
						}
						int num6 = num4 + 7 - 1;
						SimpleDate selectedDate4 = dateOptions.SelectedDate;
						SimpleDate selectedDate5 = dateOptions.SelectedDate;
						try
						{
							SPIntlCal.JulianDayToLocal(this.m_DateOptions.CalendarType, num6, ref selectedDate4, this.m_DateOptions.HijriAdjustment);
						}
						catch
						{
						}
						if (flag)
						{
							try
							{
								SPIntlCal.JulianDayToLocal(this.AlternateCalendarType, num4, ref selectedDate3, this.m_DateOptions.HijriAdjustment);
								SPIntlCal.JulianDayToLocal(this.AlternateCalendarType, num6, ref selectedDate5, this.m_DateOptions.HijriAdjustment);
							}
							catch (ArgumentException)
							{
								flag = false;
							}
						}
						bool flag4 = selectedDate2.Year != selectedDate4.Year;
						string text3;
						if (flag2)
						{
							text3 = (flag4 ? "{2} {0} - {3} {1}" : "{3} {0} - {1}");
						}
						else
						{
							text3 = (flag4 ? "{0} {2} - {1} {3}" : "{0} - {1} {3}");
						}
						string text4;
						if (flag3)
						{
							text4 = (flag4 ? "{2} {0} - {3} {1}" : "{3} {0} - {1}");
						}
						else
						{
							text4 = (flag4 ? "{0} {2} - {1} {3}" : "{0} - {1} {3}");
						}
						return SPHttpUtility.NoEncode(string.Format(CultureInfo.InvariantCulture, text3, new object[]
						{
							dateOptions.GetMonthDayDateString(selectedDate2),
							dateOptions.GetMonthDayDateString(selectedDate4),
							dateOptions.GetYearString(selectedDate2),
							dateOptions.GetYearString(selectedDate4)
						}) + (flag ? string.Concat(new string[]
						{
							" ",
							text,
							"(",
							string.Format(CultureInfo.InvariantCulture, text4, new object[]
							{
								alternateDateOptions.GetMonthDayDateString(selectedDate3),
								alternateDateOptions.GetMonthDayDateString(selectedDate5),
								alternateDateOptions.GetYearString(selectedDate3),
								alternateDateOptions.GetYearString(selectedDate5)
							}),
							")",
							text2
						}) : ""));
					}
				}
				return SPHttpUtility.NoEncode(dateOptions.GetMonthYearString(dateOptions.SelectedDate) + (flag ? string.Concat(new string[]
				{
					" ",
					text,
					"(",
					alternateDateOptions.GetMonthYearString(selectedDate),
					")",
					text
				}) : ""));
			}
		}

		// Token: 0x17006B61 RID: 27489
		// (get) Token: 0x060166C8 RID: 91848 RVA: 0x00894BEC File Offset: 0x00892DEC
		public string PreviousDate
		{
			get
			{
				return this.getNavigationDate(!string.IsNullOrEmpty(this.Direction));
			}
		}

		// Token: 0x17006B62 RID: 27490
		// (get) Token: 0x060166C9 RID: 91849 RVA: 0x00894C05 File Offset: 0x00892E05
		public string NextDate
		{
			get
			{
				return this.getNavigationDate(string.IsNullOrEmpty(this.Direction));
			}
		}

		// Token: 0x060166CA RID: 91850 RVA: 0x00894C20 File Offset: 0x00892E20
		private string getNavigationDate(bool bNext)
		{
			int num = (bNext ? 1 : (-1));
			DateOptions dateOptions = this.getDateOptions();
			string text = string.Empty;
			string viewType;
			if ((viewType = this.ViewType) != null)
			{
				if (!(viewType == "day") && !(viewType == "daygroup"))
				{
					if (!(viewType == "week") && !(viewType == "weekgroup"))
					{
						goto IL_00B0;
					}
				}
				else
				{
					try
					{
						return dateOptions.GetShortDateString(dateOptions.AddDays(dateOptions.SelectedDate, string.IsNullOrEmpty(this.Direction) ? num : (-num)));
					}
					catch
					{
						return text;
					}
				}
				try
				{
					return dateOptions.GetShortDateString(dateOptions.AddDays(dateOptions.SelectedDate, string.IsNullOrEmpty(this.Direction) ? (num * 7) : (-num * 7)));
				}
				catch
				{
					return text;
				}
			}
			try
			{
				IL_00B0:
				text = dateOptions.GetShortDateString(dateOptions.AddMonths(dateOptions.SelectedDate, string.IsNullOrEmpty(this.Direction) ? num : (-num)));
			}
			catch
			{
			}
			return text;
		}

		// Token: 0x0400E57F RID: 58751
		private DateOptions m_DateOptions;

		// Token: 0x0400E580 RID: 58752
		private DateOptions m_AlternateDateOptions;

		// Token: 0x0400E581 RID: 58753
		private SPCalendarType m_alternateCalendarType;

		// Token: 0x0400E582 RID: 58754
		private SPCalendarType m_calendarType;

		// Token: 0x0400E583 RID: 58755
		private string m_direction;

		// Token: 0x0400E584 RID: 58756
		private string m_viewType;

		// Token: 0x0400E585 RID: 58757
		private string m_selectedDate;
	}
}
