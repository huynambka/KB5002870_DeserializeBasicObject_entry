using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FE4 RID: 8164
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class DateOptions
	{
		// Token: 0x060141C1 RID: 82369 RVA: 0x007C867C File Offset: 0x007C687C
		public DateOptions(string localeId, SPCalendarType calendar, string workWeek, string firstDayOfWeek, string hijriAdjustment, string timeZoneSpan, string selectedDate)
			: this(localeId, calendar, workWeek, firstDayOfWeek, hijriAdjustment, timeZoneSpan, null, false, selectedDate)
		{
		}

		// Token: 0x060141C2 RID: 82370 RVA: 0x007C869C File Offset: 0x007C689C
		public DateOptions(string localeId, SPCalendarType calendar, string workWeek, string firstDayOfWeek, string hijriAdjustment, string timeZoneSpan, string twoDigitYearMax, string selectedDate)
			: this(localeId, calendar, workWeek, firstDayOfWeek, hijriAdjustment, timeZoneSpan, twoDigitYearMax, false, selectedDate)
		{
		}

		// Token: 0x060141C3 RID: 82371 RVA: 0x007C8738 File Offset: 0x007C6938
		public DateOptions(string localeId, SPCalendarType calendar, string workWeek, string firstDayOfWeek, string hijriAdjustment, string timeZoneSpan, string twoDigitYearMax, bool isoDate, string selectedDate)
		{
			if (localeId != null && localeId.Length != 0)
			{
				try
				{
					this.m_Lcid = int.Parse(localeId, CultureInfo.InvariantCulture);
					this.m_CultureInfo = new CultureInfo(this.m_Lcid, false);
					this.m_Lang = this.m_CultureInfo.Name;
				}
				catch (ArgumentException)
				{
				}
			}
			if (this.m_CultureInfo == null)
			{
				this.m_CultureInfo = new CultureInfo("en-US");
				this.m_Lang = this.m_CultureInfo.Name;
				this.m_Lcid = this.m_CultureInfo.LCID;
			}
			this.m_LocaleCultureInfo = this.m_CultureInfo;
			if (calendar != SPCalendarType.None)
			{
				this.SetCalendarTypeFromName(calendar);
			}
			else
			{
				this.SetCalendarTypeFromCulture();
			}
			this.m_TimeFormatPatterns = this.m_LocaleCultureInfo.DateTimeFormat.GetAllDateTimePatterns('t');
			this.m_bSecondsInAllTimePatterns = true;
			foreach (string text in this.m_TimeFormatPatterns)
			{
				if (text.IndexOf('s') == -1)
				{
					this.m_bSecondsInAllTimePatterns = false;
					if (this.m_TimePattern12Hour == null && text.IndexOf('t') != -1)
					{
						this.m_TimePattern12Hour = text;
					}
					if (this.m_TimePattern24Hour == null && text.IndexOf('t') == -1)
					{
						this.m_TimePattern24Hour = text;
					}
				}
			}
			this.m_AMDesignator = this.m_LocaleCultureInfo.DateTimeFormat.AMDesignator;
			this.m_PMDesignator = this.m_LocaleCultureInfo.DateTimeFormat.PMDesignator;
			SPWeb spweb = SPControl.TryGetContextWeb(HttpContext.Current);
			if (spweb != null && spweb.InternalRegionalSettingsAccess != null)
			{
				this.m_TimeSeparator = spweb.InternalRegionalSettingsAccess.TimeSeparator;
			}
			else
			{
				this.m_TimeSeparator = this.m_LocaleCultureInfo.DateTimeFormat.TimeSeparator;
			}
			bool flag = this.m_TimePattern12Hour != null && this.m_TimePattern12Hour[0] == 't';
			if (this.m_bSecondsInAllTimePatterns || this.m_TimePattern24Hour == null || this.m_TimePattern12Hour == null)
			{
				string text2 = this.m_LocaleCultureInfo.DateTimeFormat.ShortTimePattern;
				if (text2.IndexOf('s') != -1)
				{
					text2 = Regex.Replace(text2, this.m_TimeSeparator + "?s+", "", RegexOptions.Compiled);
				}
				if (this.m_TimePattern24Hour == null)
				{
					this.m_TimePattern24Hour = text2;
				}
				if (this.m_TimePattern12Hour == null)
				{
					this.m_TimePattern12Hour = text2;
				}
			}
			for (int j = 0; j < 24; j++)
			{
				this.m_24HoursWithMinutes[j] = this.m_24Hours[j] + this.m_TimeSeparator + "00";
				this.m_24Hours[j] = this.m_24Hours[j] + this.m_TimeSeparator;
				if (j < 12)
				{
					this.m_TimeMarkHoursWithMinutes[j] = (flag ? string.Concat(new string[]
					{
						this.m_AMDesignator,
						" ",
						this.m_TimeMarkHours[j],
						this.m_TimeSeparator,
						"00"
					}) : (this.m_TimeMarkHours[j] + this.m_TimeSeparator + "00 " + this.m_AMDesignator));
					this.m_TimeMarkHours[j] = (flag ? (this.m_AMDesignator + " " + this.m_TimeMarkHours[j]) : (this.m_TimeMarkHours[j] + " " + this.m_AMDesignator));
				}
				else
				{
					this.m_TimeMarkHoursWithMinutes[j] = (flag ? string.Concat(new string[]
					{
						this.m_PMDesignator,
						" ",
						this.m_TimeMarkHours[j],
						this.m_TimeSeparator,
						"00"
					}) : (this.m_TimeMarkHours[j] + this.m_TimeSeparator + "00 " + this.m_PMDesignator));
					this.m_TimeMarkHours[j] = (flag ? (this.m_PMDesignator + " " + this.m_TimeMarkHours[j]) : (this.m_TimeMarkHours[j] + " " + this.m_PMDesignator));
				}
			}
			this.m_DateSeparator = this.m_CultureInfo.DateTimeFormat.DateSeparator;
			if (this.m_CalendarType == SPCalendarType.Hebrew)
			{
				this.m_MonthNames = new string[12];
				this.m_AbbrMonthNames = new string[12];
				this.m_LeapMonthNames = new string[13];
				this.m_LeapAbbrMonthNames = new string[13];
				for (int k = 0; k < 12; k++)
				{
					DateTime dateTime = new DateTime(5764, k + 1, 1, this.m_CultureInfo.DateTimeFormat.Calendar);
					this.m_MonthNames[k] = dateTime.ToString("MMMM", this.m_CultureInfo.DateTimeFormat).Trim();
					this.m_AbbrMonthNames[k] = dateTime.ToString("MMM", this.m_CultureInfo.DateTimeFormat).Trim();
				}
				for (int l = 0; l < 13; l++)
				{
					DateTime dateTime = new DateTime(5765, l + 1, 1, this.m_CultureInfo.DateTimeFormat.Calendar);
					this.m_LeapMonthNames[l] = dateTime.ToString("MMMM", this.m_CultureInfo.DateTimeFormat).Trim();
					this.m_LeapAbbrMonthNames[l] = dateTime.ToString("MMM", this.m_CultureInfo.DateTimeFormat).Trim();
				}
			}
			else if (this.m_CalendarType == SPCalendarType.SakaEra)
			{
				this.m_MonthNames = this.m_HindiSakaMonthNames;
				this.m_AbbrMonthNames = this.m_HindiSakaMonthNames;
			}
			else
			{
				this.m_MonthNames = this.m_CultureInfo.DateTimeFormat.MonthNames;
				this.m_AbbrMonthNames = this.m_CultureInfo.DateTimeFormat.AbbreviatedMonthNames;
			}
			this.m_MonthGenitiveNames = this.m_CultureInfo.DateTimeFormat.MonthGenitiveNames;
			this.m_DayNames = this.m_CultureInfo.DateTimeFormat.DayNames;
			this.m_WorkWeek = new bool[] { false, true, true, true, true, true, false };
			if (workWeek != null && workWeek.Length == 7)
			{
				for (int m = 0; m < 7; m++)
				{
					this.m_WorkWeek[m] = ((workWeek[m] == '1') ? true : false);
				}
			}
			this.m_FirstDayOfWeek = (int)this.m_CultureInfo.DateTimeFormat.FirstDayOfWeek;
			if (firstDayOfWeek != null && firstDayOfWeek.Length != 0)
			{
				try
				{
					this.m_FirstDayOfWeek = int.Parse(firstDayOfWeek, CultureInfo.InvariantCulture);
					if (this.m_FirstDayOfWeek < 0 || this.m_FirstDayOfWeek >= 7)
					{
						throw SPUtility.GetStandardArgumentException("firstDayOfWeek");
					}
				}
				catch (Exception)
				{
					throw SPUtility.GetStandardArgumentException("firstDayOfWeek");
				}
			}
			if (hijriAdjustment != null && hijriAdjustment.Length != 0)
			{
				try
				{
					this.m_HijriAdjustment = int.Parse(hijriAdjustment, CultureInfo.InvariantCulture);
					if (this.m_HijriAdjustment <= -3 || this.m_HijriAdjustment >= 3)
					{
						throw SPUtility.GetStandardArgumentException("hijriAdjustment");
					}
				}
				catch (Exception)
				{
					throw SPUtility.GetStandardArgumentException("hijriAdjustment");
				}
			}
			if (this.m_Lang.Length > 2 && this.m_Lang.Substring(0, 2) != "en")
			{
				this.m_AbbrDayNames = this.m_CultureInfo.DateTimeFormat.AbbreviatedDayNames;
				this.m_SuperShortAbbrDayNames = this.m_CultureInfo.DateTimeFormat.ShortestDayNames;
			}
			else
			{
				this.m_AbbrDayNames = this.m_ArrEngDays;
				this.m_SuperShortAbbrDayNames = this.m_ArrEngDays;
			}
			this.m_ShortAbbrDayNames = this.m_CultureInfo.DateTimeFormat.AbbreviatedDayNames;
			if (this.m_CalendarType == SPCalendarType.Hijri || this.m_CalendarType == SPCalendarType.UmAlQura || this.m_CalendarType == SPCalendarType.GregorianMEFrench || this.m_CalendarType == SPCalendarType.GregorianArabic || this.m_CalendarType == SPCalendarType.GregorianXLITEnglish || this.m_CalendarType == SPCalendarType.GregorianXLITFrench)
			{
				this.m_ShortDatePattern = "dd/MM/yyyy";
				this.m_DateSeparator = "/";
			}
			else if (this.m_CalendarType == SPCalendarType.Hebrew)
			{
				this.m_ShortDatePattern = "dd MMMM yyyy";
				this.m_DateSeparator = " ";
			}
			else
			{
				this.m_ShortDatePattern = this.m_CultureInfo.DateTimeFormat.ShortDatePattern;
			}
			this.m_DowLongDatePattern = this.m_CultureInfo.DateTimeFormat.LongDatePattern;
			this.m_MonthDayPattern = this.m_CultureInfo.DateTimeFormat.MonthDayPattern;
			this.m_TwoDigitYearMax = this.m_CultureInfo.DateTimeFormat.Calendar.TwoDigitYearMax;
			this.m_Eras = this.m_CultureInfo.DateTimeFormat.Calendar.Eras.Length;
			this.m_EraName = new string[this.m_Eras + 1];
			this.m_AbbrEraName = new string[this.m_Eras + 1];
			this.m_EraName[0] = "";
			this.m_AbbrEraName[0] = "";
			for (int n = 1; n <= this.m_Eras; n++)
			{
				this.m_EraName[n] = this.m_CultureInfo.DateTimeFormat.GetEraName(n);
				this.m_AbbrEraName[n] = this.m_CultureInfo.DateTimeFormat.GetAbbreviatedEraName(n);
			}
			DateTime dateTime2 = DateTime.UtcNow;
			if (timeZoneSpan != null && timeZoneSpan.Length != 0)
			{
				try
				{
					TimeSpan timeSpan = new TimeSpan(0L);
					timeSpan = TimeSpan.Parse(timeZoneSpan);
					dateTime2 += timeSpan;
					goto IL_0F22;
				}
				catch (Exception)
				{
					throw SPUtility.GetStandardArgumentException("timeZoneSpan");
				}
			}
			dateTime2 = DateTime.Now;
			IL_0F22:
			this.m_Today = new SimpleDate(dateTime2.Year, dateTime2.Month, dateTime2.Day);
			if (this.m_CalendarType != SPCalendarType.Gregorian)
			{
				int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref this.m_Today);
				SPIntlCal.JulianDayToLocal(this.m_CalendarType, num, ref this.m_Today, this.m_HijriAdjustment, num);
			}
			if (twoDigitYearMax != null && twoDigitYearMax.Length != 0)
			{
				try
				{
					this.m_TwoDigitYearMax = int.Parse(twoDigitYearMax, CultureInfo.InvariantCulture);
					goto IL_0FCE;
				}
				catch (ArgumentException)
				{
					this.m_TwoDigitYearMax = this.m_CultureInfo.DateTimeFormat.Calendar.TwoDigitYearMax;
					goto IL_0FCE;
				}
			}
			this.m_TwoDigitYearMax = this.m_CultureInfo.DateTimeFormat.Calendar.TwoDigitYearMax;
			IL_0FCE:
			this.m_bIsoDate = isoDate;
			this.ParseSelectedDate(selectedDate);
		}

		// Token: 0x060141C4 RID: 82372 RVA: 0x007C9764 File Offset: 0x007C7964
		private void ParseSelectedDate(string strDate)
		{
			this.m_SelectedDate = this.m_Today;
			SimpleDate simpleDate;
			if (this.m_bIsoDate)
			{
				if (DateOptions.ParseISO8601Date(strDate, out simpleDate))
				{
					if (this.m_CalendarType != SPCalendarType.Gregorian)
					{
						int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate);
						SPIntlCal.JulianDayToLocal(this.m_CalendarType, num, ref simpleDate, this.m_HijriAdjustment, num);
					}
					if (SPIntlCal.IsLocalDateValid(this.m_CalendarType, ref simpleDate, this.m_HijriAdjustment))
					{
						this.m_SelectedDate = simpleDate;
						return;
					}
				}
			}
			else if ((this.ParseShortDate(strDate, true, out simpleDate) || this.ParseDateWithDotNet(strDate, out simpleDate)) && SPIntlCal.IsLocalDateValid(this.m_CalendarType, ref simpleDate, this.m_HijriAdjustment))
			{
				this.m_SelectedDate = simpleDate;
			}
		}

		// Token: 0x060141C5 RID: 82373 RVA: 0x007C9808 File Offset: 0x007C7A08
		internal static bool SupportsJapaneseEmperorNewEra2019()
		{
			if (DateOptions.g_bSupportsJapaneseEmptrorNewEra2019 == null)
			{
				DateOptions.CalendarFactory calendarFactory;
				if (DateOptions.SPCalendarTypeLookupTable.TryGetValue(SPCalendarType.Japan, out calendarFactory))
				{
					Calendar calendar = calendarFactory.CreateCalendar();
					DateOptions.g_bSupportsJapaneseEmptrorNewEra2019 = new bool?(calendar.Eras.Length >= 5);
				}
				else
				{
					DateOptions.g_bSupportsJapaneseEmptrorNewEra2019 = new bool?(false);
				}
			}
			return DateOptions.g_bSupportsJapaneseEmptrorNewEra2019.Value;
		}

		// Token: 0x060141C6 RID: 82374 RVA: 0x007C9884 File Offset: 0x007C7A84
		private void SetCalendarTypeFromName(SPCalendarType calendarType)
		{
			if (calendarType == SPCalendarType.Hebrew)
			{
				this.initializeHebrewNumberDict();
			}
			Calendar calendar;
			DateOptions.CalendarFactory calendarFactory;
			if (DateOptions.SPCalendarTypeLookupTable.TryGetValue(calendarType, out calendarFactory))
			{
				calendar = calendarFactory.CreateCalendar();
				this.m_CalendarType = calendarType;
			}
			else
			{
				calendar = new GregorianCalendar();
				this.m_CalendarType = SPCalendarType.Gregorian;
			}
			CultureInfo cultureInfo = this.m_CultureInfo;
			CultureInfo cultureInfo2 = ((cultureInfo.OptionalCalendars.Any<Calendar>((Calendar c) => c.Equals(calendar)) || calendarFactory == null) ? cultureInfo : calendarFactory.CreateCulture());
			cultureInfo2.DateTimeFormat.Calendar = calendar;
			this.m_CultureInfo = cultureInfo2;
			this.m_Lang = cultureInfo2.Name;
		}

		// Token: 0x060141C7 RID: 82375 RVA: 0x007C9930 File Offset: 0x007C7B30
		private void SetCalendarTypeFromCulture()
		{
			Type type = this.m_CultureInfo.Calendar.GetType();
			if (type == typeof(GregorianCalendar))
			{
				this.m_CalendarType = SPCalendarType.Gregorian;
			}
			else if (type == typeof(JapaneseCalendar))
			{
				this.m_CalendarType = SPCalendarType.Japan;
			}
			else if (type == typeof(TaiwanCalendar))
			{
				this.m_CalendarType = SPCalendarType.Taiwan;
			}
			else if (type == typeof(KoreanCalendar))
			{
				this.m_CalendarType = SPCalendarType.Korea;
			}
			else if (type == typeof(HijriCalendar))
			{
				this.m_CalendarType = SPCalendarType.Hijri;
			}
			else if (type == typeof(HebrewCalendar))
			{
				this.m_CalendarType = SPCalendarType.Hebrew;
			}
			else if (type == typeof(ThaiBuddhistCalendar))
			{
				this.m_CalendarType = SPCalendarType.Thai;
			}
			else if (type == typeof(UmAlQuraCalendar))
			{
				this.m_CalendarType = SPCalendarType.UmAlQura;
			}
			else
			{
				this.m_CalendarType = SPCalendarType.Gregorian;
			}
			this.m_CultureInfo.DateTimeFormat.Calendar = this.m_CultureInfo.Calendar;
		}

		// Token: 0x170060A4 RID: 24740
		// (get) Token: 0x060141C8 RID: 82376 RVA: 0x007C9A52 File Offset: 0x007C7C52
		public string Lang
		{
			get
			{
				return this.m_Lang;
			}
		}

		// Token: 0x170060A5 RID: 24741
		// (get) Token: 0x060141C9 RID: 82377 RVA: 0x007C9A5A File Offset: 0x007C7C5A
		public Calendar Calendar
		{
			get
			{
				return this.m_CultureInfo.DateTimeFormat.Calendar;
			}
		}

		// Token: 0x170060A6 RID: 24742
		// (get) Token: 0x060141CA RID: 82378 RVA: 0x007C9A6C File Offset: 0x007C7C6C
		public DateTimeFormatInfo DateTimeFormat
		{
			get
			{
				return this.m_CultureInfo.DateTimeFormat;
			}
		}

		// Token: 0x170060A7 RID: 24743
		// (get) Token: 0x060141CB RID: 82379 RVA: 0x007C9A79 File Offset: 0x007C7C79
		public SPCalendarType CalendarType
		{
			get
			{
				return this.m_CalendarType;
			}
		}

		// Token: 0x170060A8 RID: 24744
		// (get) Token: 0x060141CC RID: 82380 RVA: 0x007C9A81 File Offset: 0x007C7C81
		public string AMDesignator
		{
			get
			{
				return this.m_AMDesignator;
			}
		}

		// Token: 0x170060A9 RID: 24745
		// (get) Token: 0x060141CD RID: 82381 RVA: 0x007C9A89 File Offset: 0x007C7C89
		public string PMDesignator
		{
			get
			{
				return this.m_PMDesignator;
			}
		}

		// Token: 0x170060AA RID: 24746
		// (get) Token: 0x060141CE RID: 82382 RVA: 0x007C9A91 File Offset: 0x007C7C91
		public string DateSeparator
		{
			get
			{
				return this.m_DateSeparator;
			}
		}

		// Token: 0x170060AB RID: 24747
		// (get) Token: 0x060141CF RID: 82383 RVA: 0x007C9A99 File Offset: 0x007C7C99
		public string TimeSeparator
		{
			get
			{
				return this.m_TimeSeparator;
			}
		}

		// Token: 0x170060AC RID: 24748
		// (get) Token: 0x060141D0 RID: 82384 RVA: 0x007C9AA1 File Offset: 0x007C7CA1
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public SimpleDate Today
		{
			get
			{
				return this.m_Today;
			}
		}

		// Token: 0x170060AD RID: 24749
		// (get) Token: 0x060141D1 RID: 82385 RVA: 0x007C9AA9 File Offset: 0x007C7CA9
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public SimpleDate SelectedDate
		{
			get
			{
				return this.m_SelectedDate;
			}
		}

		// Token: 0x170060AE RID: 24750
		// (get) Token: 0x060141D2 RID: 82386 RVA: 0x007C9AB1 File Offset: 0x007C7CB1
		public string[] DayNames
		{
			get
			{
				return this.m_DayNames;
			}
		}

		// Token: 0x060141D3 RID: 82387 RVA: 0x007C9AB9 File Offset: 0x007C7CB9
		public bool IsWorkDay(int iDay)
		{
			return this.m_WorkWeek[iDay % 7];
		}

		// Token: 0x170060AF RID: 24751
		// (get) Token: 0x060141D4 RID: 82388 RVA: 0x007C9AC5 File Offset: 0x007C7CC5
		public int FirstDayOfWeek
		{
			get
			{
				return this.m_FirstDayOfWeek;
			}
		}

		// Token: 0x170060B0 RID: 24752
		// (get) Token: 0x060141D5 RID: 82389 RVA: 0x007C9ACD File Offset: 0x007C7CCD
		public int HijriAdjustment
		{
			get
			{
				return this.m_HijriAdjustment;
			}
		}

		// Token: 0x170060B1 RID: 24753
		// (get) Token: 0x060141D6 RID: 82390 RVA: 0x007C9AD5 File Offset: 0x007C7CD5
		public string ShortDatePattern
		{
			get
			{
				return this.m_ShortDatePattern;
			}
		}

		// Token: 0x170060B2 RID: 24754
		// (get) Token: 0x060141D7 RID: 82391 RVA: 0x007C9ADD File Offset: 0x007C7CDD
		public string LongDatePattern
		{
			get
			{
				return this.m_DowLongDatePattern;
			}
		}

		// Token: 0x170060B3 RID: 24755
		// (get) Token: 0x060141D8 RID: 82392 RVA: 0x007C9AE5 File Offset: 0x007C7CE5
		// (set) Token: 0x060141D9 RID: 82393 RVA: 0x007C9AED File Offset: 0x007C7CED
		public string MonthDayPattern
		{
			get
			{
				return this.m_MonthDayPattern;
			}
			internal set
			{
				if (!string.IsNullOrEmpty(value))
				{
					this.m_MonthDayPattern = value;
				}
			}
		}

		// Token: 0x170060B4 RID: 24756
		// (get) Token: 0x060141DA RID: 82394 RVA: 0x007C9AFE File Offset: 0x007C7CFE
		internal int EraCount
		{
			get
			{
				return this.m_Eras;
			}
		}

		// Token: 0x170060B5 RID: 24757
		// (get) Token: 0x060141DB RID: 82395 RVA: 0x007C9B08 File Offset: 0x007C7D08
		internal ArrayList JsonEraList
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				for (int i = 1; i <= this.EraCount; i++)
				{
					int num = SPIntlCal.EraOffset(this.CalendarType, i);
					string text = this.m_EraName[i];
					string text2 = this.m_AbbrEraName[i];
					arrayList.Add(i);
					arrayList.Add(text);
					arrayList.Add(text2);
					arrayList.Add(num);
				}
				return arrayList;
			}
		}

		// Token: 0x170060B6 RID: 24758
		// (get) Token: 0x060141DC RID: 82396 RVA: 0x007C9B78 File Offset: 0x007C7D78
		public string TimePattern12Hour
		{
			get
			{
				return this.m_TimePattern12Hour;
			}
		}

		// Token: 0x170060B7 RID: 24759
		// (get) Token: 0x060141DD RID: 82397 RVA: 0x007C9B80 File Offset: 0x007C7D80
		public string TimePattern24Hour
		{
			get
			{
				return this.m_TimePattern24Hour;
			}
		}

		// Token: 0x170060B8 RID: 24760
		// (get) Token: 0x060141DE RID: 82398 RVA: 0x007C9B88 File Offset: 0x007C7D88
		internal bool HasIsoDateValue
		{
			get
			{
				return this.m_bIsoDate;
			}
		}

		// Token: 0x060141DF RID: 82399 RVA: 0x007C9B90 File Offset: 0x007C7D90
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public string GetDowLongDateString(SimpleDate dt)
		{
			this.m_UseMonthGenitiveNames = true;
			return this.GetDateString(dt, this.m_DowLongDatePattern);
		}

		// Token: 0x060141E0 RID: 82400 RVA: 0x007C9BA6 File Offset: 0x007C7DA6
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public string GetMonthDayDateString(SimpleDate dt)
		{
			this.m_UseMonthGenitiveNames = true;
			return this.GetDateString(dt, this.m_MonthDayPattern);
		}

		// Token: 0x060141E1 RID: 82401 RVA: 0x007C9BBC File Offset: 0x007C7DBC
		public string GetTimeString(bool hoursMode24, DateTime startDate, DateTime endDate, string format)
		{
			return string.Format(format, this.GetTimeStringFromPattern(startDate, hoursMode24), this.GetTimeStringFromPattern(endDate, hoursMode24));
		}

		// Token: 0x060141E2 RID: 82402 RVA: 0x007C9BD5 File Offset: 0x007C7DD5
		public string[] GetHoursString(bool hoursMode24, bool hasMinutes)
		{
			if (hasMinutes)
			{
				if (!hoursMode24)
				{
					return this.m_TimeMarkHoursWithMinutes;
				}
				return this.m_24HoursWithMinutes;
			}
			else
			{
				if (!hoursMode24)
				{
					return this.m_TimeMarkHours;
				}
				return this.m_24Hours;
			}
		}

		// Token: 0x060141E3 RID: 82403 RVA: 0x007C9BFB File Offset: 0x007C7DFB
		public string[] Get12Hours()
		{
			return this.m_12Hours;
		}

		// Token: 0x060141E4 RID: 82404 RVA: 0x007C9C04 File Offset: 0x007C7E04
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public string GetMonthYearString(SimpleDate simpleDate)
		{
			string yearMonthPattern = this.m_CultureInfo.DateTimeFormat.YearMonthPattern;
			return this.GetDateString(simpleDate, yearMonthPattern);
		}

		// Token: 0x060141E5 RID: 82405 RVA: 0x007C9C2C File Offset: 0x007C7E2C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public string GetYearString(SimpleDate simpleDate)
		{
			string text;
			switch (this.m_CalendarType)
			{
			case SPCalendarType.Gregorian:
				if (this.m_Lcid == 1041)
				{
					text = "y'年'";
					goto IL_00CA;
				}
				if (this.m_Lcid == 1028 || this.m_Lcid == 2052 || this.m_Lcid == 4100 || this.m_Lcid == 5124 || this.m_Lcid == 3076)
				{
					text = "yy'年'";
					goto IL_00CA;
				}
				if (this.m_Lcid == 1042)
				{
					text = "yyyy'년'";
					goto IL_00CA;
				}
				text = "yyyy";
				goto IL_00CA;
			case SPCalendarType.Japan:
				text = "gg y'年'";
				goto IL_00CA;
			case SPCalendarType.Taiwan:
				text = "gg yy'年'";
				goto IL_00CA;
			case SPCalendarType.Korea:
				text = "gg yyyy'년'";
				goto IL_00CA;
			}
			text = "yyyy";
			IL_00CA:
			return this.GetDateString(simpleDate, text);
		}

		// Token: 0x060141E6 RID: 82406 RVA: 0x007C9D0B File Offset: 0x007C7F0B
		public string GetDayChar(int day)
		{
			return this.GetDayChar(day, this.m_CalendarType);
		}

		// Token: 0x060141E7 RID: 82407 RVA: 0x007C9D1A File Offset: 0x007C7F1A
		public string GetDayChar(int day, SPCalendarType calendartype)
		{
			if (calendartype != SPCalendarType.Hebrew)
			{
				return day.ToString(CultureInfo.InvariantCulture);
			}
			if (day > 0 && day < 31)
			{
				return this.m_HebrewDayChars[day];
			}
			return " ";
		}

		// Token: 0x060141E8 RID: 82408 RVA: 0x007C9D44 File Offset: 0x007C7F44
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public string GetShortDateString(SimpleDate simpleDate)
		{
			string shortDatePattern = this.m_ShortDatePattern;
			return this.GetDateString(simpleDate, shortDatePattern);
		}

		// Token: 0x060141E9 RID: 82409 RVA: 0x007C9D60 File Offset: 0x007C7F60
		internal string GetISO8601DateString(SimpleDate simpleDate)
		{
			if (this.m_CalendarType != SPCalendarType.Gregorian)
			{
				int num = SPIntlCal.LocalToJulianDay(this.m_CalendarType, ref simpleDate);
				SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, num, ref simpleDate, this.m_HijriAdjustment);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(simpleDate.Year.ToString("0000", CultureInfo.InvariantCulture));
			stringBuilder.Append('-');
			stringBuilder.Append(simpleDate.Month.ToString("00", CultureInfo.InvariantCulture));
			stringBuilder.Append('-');
			stringBuilder.Append(simpleDate.Day.ToString("00", CultureInfo.InvariantCulture));
			return stringBuilder.ToString();
		}

		// Token: 0x060141EA RID: 82410 RVA: 0x007C9E14 File Offset: 0x007C8014
		public string GetTimeStringFromPattern(DateTime dt, bool hoursMode24)
		{
			string text = (hoursMode24 ? this.m_TimePattern24Hour : this.m_TimePattern12Hour);
			return dt.ToString(text, this.m_LocaleCultureInfo);
		}

		// Token: 0x060141EB RID: 82411 RVA: 0x007C9E41 File Offset: 0x007C8041
		public string GetShortTimePattern(bool hoursMode24)
		{
			return this.GetTimePattern(this.m_LocaleCultureInfo.DateTimeFormat.ShortTimePattern, hoursMode24);
		}

		// Token: 0x060141EC RID: 82412 RVA: 0x007C9E5A File Offset: 0x007C805A
		public string GetLongTimePattern(bool hoursMode24)
		{
			return this.GetTimePattern(this.m_LocaleCultureInfo.DateTimeFormat.LongTimePattern, hoursMode24);
		}

		// Token: 0x060141ED RID: 82413 RVA: 0x007C9E74 File Offset: 0x007C8074
		private string GetTimePattern(string dotNetTimePattern, bool hoursMode24)
		{
			string text = Regex.Replace(dotNetTimePattern, "'((?<=\\\\)'|[^'])*'", string.Empty, RegexOptions.ExplicitCapture);
			string text2;
			if (!hoursMode24)
			{
				if (text.Contains("h"))
				{
					return dotNetTimePattern;
				}
				if ((text2 = this.TimePattern12Hour) == null)
				{
					return this.TimePattern24Hour;
				}
			}
			else if (!text.Contains("H"))
			{
				if ((text2 = this.TimePattern24Hour) == null)
				{
					return this.TimePattern12Hour;
				}
			}
			else
			{
				text2 = dotNetTimePattern;
			}
			return text2;
		}

		// Token: 0x060141EE RID: 82414 RVA: 0x007C9ED8 File Offset: 0x007C80D8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public string GetDateString(SimpleDate simpleDate, string format)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			bool flag = this.m_CalendarType == SPCalendarType.Hebrew;
			bool flag2 = this.m_CalendarType == SPCalendarType.Taiwan;
			bool flag3 = SPIntlCal.IsLocalYearLeap(this.m_CalendarType, simpleDate.Year);
			bool flag4 = false;
			simpleDate = this.fixYear(simpleDate);
			for (int i = 0; i < format.Length; i++)
			{
				char c = format[i];
				if (c == '\'')
				{
					flag4 = !flag4;
				}
				else if (flag4)
				{
					stringWriter.Write(c);
				}
				else if (c == 'g')
				{
					int num = 1;
					while (++i < format.Length && format[i] == 'g')
					{
						num++;
					}
					if (num == 2)
					{
						stringWriter.Write(this.m_EraName[simpleDate.Era]);
					}
					i--;
				}
				else if (c == 'y')
				{
					int num2 = 1;
					while (++i < format.Length && format[i] == 'y')
					{
						num2++;
					}
					if (num2 == 4)
					{
						stringWriter.Write(flag ? this.integerToHebrewYear(simpleDate.Year) : simpleDate.Year.ToString("0000", CultureInfo.InvariantCulture));
					}
					else if (num2 == 2)
					{
						if (flag2)
						{
							stringWriter.Write(simpleDate.Year.ToString("##", CultureInfo.InvariantCulture));
						}
						else if (flag)
						{
							stringWriter.Write(this.integerToHebrewYear(simpleDate.Year));
						}
						else
						{
							stringWriter.Write((simpleDate.Year % 100).ToString("00", CultureInfo.InvariantCulture));
						}
					}
					else if (num2 == 1)
					{
						if (DateOptions.SupportsJapaneseEmperorNewEra2019() && simpleDate.Year == 1 && simpleDate.Era == SPJapaneseCalendar.japaneseEraJulianDays.Length && i < format.Length && format[i] == '\'')
						{
							stringWriter.Write("元");
						}
						else
						{
							stringWriter.Write(simpleDate.Year.ToString("##", CultureInfo.InvariantCulture));
						}
					}
					i--;
				}
				else if (c == 'M')
				{
					int num3 = 1;
					while (++i < format.Length && format[i] == 'M')
					{
						num3++;
					}
					if (num3 == 4)
					{
						stringWriter.Write((flag3 && this.m_LeapMonthNames != null) ? this.m_LeapMonthNames[simpleDate.Month - 1] : ((this.m_UseMonthGenitiveNames && !flag) ? this.m_MonthGenitiveNames[simpleDate.Month - 1] : this.m_MonthNames[simpleDate.Month - 1]));
					}
					else if (num3 == 3)
					{
						stringWriter.Write((flag3 && this.m_LeapAbbrMonthNames != null) ? this.m_LeapAbbrMonthNames[simpleDate.Month - 1] : this.m_AbbrMonthNames[simpleDate.Month - 1]);
					}
					else if (num3 == 2)
					{
						stringWriter.Write(simpleDate.Month.ToString("00", CultureInfo.InvariantCulture));
					}
					else if (num3 == 1)
					{
						stringWriter.Write(simpleDate.Month.ToString("##", CultureInfo.InvariantCulture));
					}
					i--;
				}
				else if (c == 'd')
				{
					int num4 = 1;
					while (++i < format.Length && format[i] == 'd')
					{
						num4++;
					}
					if (num4 == 4)
					{
						if (!flag)
						{
							int num5 = SPIntlCal.LocalToJulianDay(this.m_CalendarType, ref simpleDate);
							int num6 = (num5 + 1) % 7;
							stringWriter.Write(this.m_DayNames[num6]);
						}
						else
						{
							i++;
						}
					}
					else if (num4 == 3)
					{
						if (!flag)
						{
							int num7 = SPIntlCal.LocalToJulianDay(this.m_CalendarType, ref simpleDate);
							int num8 = (num7 + 1) % 7;
							stringWriter.Write(this.m_AbbrDayNames[num8]);
						}
						else
						{
							i++;
						}
					}
					else if (num4 == 2)
					{
						stringWriter.Write(flag ? this.m_HebrewDayChars[simpleDate.Day] : simpleDate.Day.ToString("00", CultureInfo.InvariantCulture));
					}
					else if (num4 == 1)
					{
						stringWriter.Write(simpleDate.Day.ToString("##", CultureInfo.InvariantCulture));
					}
					i--;
				}
				else if (c != 'H' && c != 'h' && c != 'm' && c != 's' && c != 'f' && c != 'z' && c != 't' && c != ':')
				{
					if (c == '/')
					{
						stringWriter.Write(this.m_DateSeparator);
					}
					else if (c != '\n')
					{
						stringWriter.Write(c);
					}
				}
			}
			this.m_UseMonthGenitiveNames = false;
			string text = stringWriter.ToString();
			stringWriter.Dispose();
			return text;
		}

		// Token: 0x060141EF RID: 82415 RVA: 0x007CA3A2 File Offset: 0x007C85A2
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		internal bool ParseDateTimeWithDotNet(string inputDate, out DateTime dt)
		{
			if (DateTime.TryParse(inputDate, this.m_CultureInfo.DateTimeFormat, DateTimeStyles.NoCurrentDateDefault | DateTimeStyles.AssumeLocal, out dt))
			{
				return true;
			}
			dt = DateTime.MinValue;
			return false;
		}

		// Token: 0x060141F0 RID: 82416 RVA: 0x007CA3C8 File Offset: 0x007C85C8
		private bool ParseDateWithDotNet(string inputDate, out SimpleDate selectedDate)
		{
			DateTime dateTime;
			if (DateTime.TryParse(inputDate, this.m_CultureInfo.DateTimeFormat, DateTimeStyles.NoCurrentDateDefault | DateTimeStyles.AssumeLocal, out dateTime))
			{
				selectedDate = new SimpleDate(dateTime.Year, dateTime.Month, dateTime.Day);
				return true;
			}
			selectedDate = default(SimpleDate);
			return false;
		}

		// Token: 0x060141F1 RID: 82417 RVA: 0x007CA418 File Offset: 0x007C8618
		private bool ParseShortDate(string inputDate, bool bCanHaveTime, out SimpleDate selectedDate)
		{
			string shortDatePattern = this.m_ShortDatePattern;
			return this.ParseDate(inputDate, shortDatePattern, bCanHaveTime, out selectedDate);
		}

		// Token: 0x060141F2 RID: 82418 RVA: 0x007CA438 File Offset: 0x007C8638
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public bool ParseShortDate(string inputDate, out SimpleDate selectedDate)
		{
			string shortDatePattern = this.m_ShortDatePattern;
			return this.ParseDate(inputDate, shortDatePattern, out selectedDate);
		}

		// Token: 0x060141F3 RID: 82419 RVA: 0x007CA458 File Offset: 0x007C8658
		private static bool ParseISO8601Date(string inputDate, out SimpleDate selectedDate)
		{
			bool flag = false;
			selectedDate = new SimpleDate(9999, 12, 31);
			try
			{
				int num = 0;
				int num2 = inputDate.IndexOf('-');
				if (num2 - num != 4)
				{
					return false;
				}
				int num3 = int.Parse(inputDate.Substring(num, 4), CultureInfo.InvariantCulture);
				num = num2 + 1;
				num2 = inputDate.IndexOf('-', num);
				if (num2 - num != 2)
				{
					return false;
				}
				int num4 = int.Parse(inputDate.Substring(num, 2), CultureInfo.InvariantCulture);
				num = num2 + 1;
				if (num != inputDate.Length - 2)
				{
					return false;
				}
				int num5 = int.Parse(inputDate.Substring(num, 2), CultureInfo.InvariantCulture);
				selectedDate.Year = num3;
				selectedDate.Month = num4;
				selectedDate.Day = num5;
				flag = true;
			}
			catch (FormatException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060141F4 RID: 82420 RVA: 0x007CA530 File Offset: 0x007C8730
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public bool ParseMonthDayDate(string inputDate, out SimpleDate selectedDate)
		{
			string text = this.m_MonthDayPattern;
			if (!this.ParseDate(inputDate, text, out selectedDate))
			{
				text = this.m_ShortDatePattern;
				return this.ParseDate(inputDate, text, out selectedDate);
			}
			return true;
		}

		// Token: 0x060141F5 RID: 82421 RVA: 0x007CA564 File Offset: 0x007C8764
		private void ParseDateHelper(string inputDate, ref int position, out int num)
		{
			num = 0;
			bool flag = true;
			while (position < inputDate.Length && flag)
			{
				char c = inputDate[position];
				if (char.IsDigit(c))
				{
					int digitValue = CharUnicodeInfo.GetDigitValue(c);
					num = num * 10 + digitValue;
					position++;
				}
				else
				{
					flag = false;
				}
			}
		}

		// Token: 0x060141F6 RID: 82422 RVA: 0x007CA5B4 File Offset: 0x007C87B4
		private bool ParseDate(string inputDate, string format, bool bCanHaveTime, out SimpleDate selectedDate)
		{
			selectedDate = new SimpleDate(this.m_Today.Year, this.m_Today.Month, this.m_Today.Day);
			bool flag = this.m_CalendarType == SPCalendarType.Hebrew;
			bool flag2 = this.m_CalendarType == SPCalendarType.Taiwan;
			bool flag3 = false;
			int num = -1;
			bool flag4 = this.m_Lcid == 1028 || this.m_Lcid == 1041 || this.m_Lcid == 1042 || this.m_Lcid == 2052 || this.m_Lcid == 3076 || this.m_Lcid == 5124 || this.m_Lcid == 0 || this.m_Lcid == 4100;
			if (inputDate == null)
			{
				return false;
			}
			inputDate = inputDate.Replace("\u3000", " ");
			inputDate = inputDate.Trim();
			bool flag5 = false;
			int i = 0;
			int j;
			for (j = 0; j < format.Length; j++)
			{
				char c = format[j];
				if (i < inputDate.Length)
				{
					char c2 = inputDate[i];
					while (char.IsWhiteSpace(c2) && !char.IsWhiteSpace(c) && !flag5 && c != '\'')
					{
						i++;
						c2 = inputDate[i];
					}
				}
				if (c == '\'')
				{
					flag5 = !flag5;
				}
				else if (flag5)
				{
					if (j >= format.Length || i >= inputDate.Length || inputDate[i++] != c)
					{
						return false;
					}
				}
				else if (c == 'g')
				{
					int num2 = 1;
					while (++j < format.Length && format[j] == 'g')
					{
						num2++;
					}
					j--;
					if (num2 != 2)
					{
						return false;
					}
					int k;
					for (k = 1; k <= this.m_Eras; k++)
					{
						if (string.Compare(this.m_EraName[k], 0, inputDate, i, this.m_EraName[k].Length, true, this.m_CultureInfo) == 0)
						{
							i += this.m_EraName[k].Length;
							selectedDate.Era = k;
							break;
						}
						if (string.Compare(this.m_AbbrEraName[k], 0, inputDate, i, this.m_AbbrEraName[k].Length, true, this.m_CultureInfo) == 0)
						{
							i += this.m_AbbrEraName[k].Length;
							selectedDate.Era = k;
							break;
						}
					}
					if (k > this.m_Eras)
					{
						return false;
					}
				}
				else if (c == 'y')
				{
					int num3 = 1;
					while (++j < format.Length && format[j] == 'y')
					{
						num3++;
					}
					j--;
					int num4 = i;
					int num5 = 0;
					if (flag)
					{
						num5 = this.hebrewYearToInteger(inputDate.Substring(i, inputDate.Length - i));
						if (num5 == -1)
						{
							return false;
						}
						i += inputDate.Length - i;
					}
					else
					{
						this.ParseDateHelper(inputDate, ref i, out num5);
						int num6 = i - num4;
						if (num6 < 1 || num6 > 4)
						{
							return false;
						}
						if (num3 == 4 && (num6 == 3 || num6 == 1))
						{
							return false;
						}
						if (num3 == 2 && num6 > 2 && !flag2 && num6 != 4)
						{
							return false;
						}
						if (num6 <= 2)
						{
							num5 += 100 * (this.m_TwoDigitYearMax / 100);
							if (num5 > this.m_TwoDigitYearMax)
							{
								num5 -= 100;
							}
						}
					}
					selectedDate.Year = num5;
				}
				else if (c == 'M')
				{
					int num7 = 1;
					while (++j < format.Length && format[j] == 'M')
					{
						num7++;
					}
					j--;
					int num8 = -1;
					string[] array = null;
					string[] array2 = null;
					bool flag6 = false;
					if (num7 == 4)
					{
						flag6 = true;
						array = this.m_MonthNames;
						array2 = this.m_LeapMonthNames;
					}
					else if (num7 == 3)
					{
						flag6 = true;
						array = this.m_AbbrMonthNames;
						array2 = this.m_LeapAbbrMonthNames;
					}
					else
					{
						if (num7 != 2 && num7 != 1)
						{
							return false;
						}
						int num9 = 0;
						int num10 = i;
						this.ParseDateHelper(inputDate, ref i, out num9);
						if (num9 == 0)
						{
							return false;
						}
						int num11 = i - num10;
						if (num11 < 1 || num11 > 2)
						{
							return false;
						}
						selectedDate.Month = num9;
					}
					if (flag6)
					{
						int num12 = this.checkStringList(array, inputDate, i);
						if (array2 != null)
						{
							num8 = this.checkStringList(array2, inputDate, i);
						}
						if (num12 >= 0 && num8 >= 0)
						{
							if (array2[num8].Length > array[num12].Length)
							{
								num12 = -1;
							}
							else if (array[num12].Length > array2[num8].Length)
							{
								num8 = -1;
							}
						}
						else if (num12 < 0 && num8 < 0)
						{
							return false;
						}
						if (num12 >= 0)
						{
							selectedDate.Month = num12 + 1;
							i += array[num12].Length;
						}
						if (num8 >= 0)
						{
							num = num8 + 1;
							if (num12 < 0)
							{
								i += array2[num8].Length;
								flag3 = true;
							}
						}
					}
				}
				else if (c == 'd')
				{
					int num13 = 1;
					while (++j < format.Length && format[j] == 'd')
					{
						num13++;
					}
					j--;
					if (num13 == 4 || num13 == 3)
					{
						if (flag)
						{
							inputDate = inputDate.Replace("\u00a0", " ");
							while (i < inputDate.Length && inputDate.Substring(i, this.m_DateSeparator.Length) != this.m_DateSeparator)
							{
								i++;
							}
							for (i++; i < inputDate.Length; i++)
							{
								if (!(inputDate.Substring(i, this.m_DateSeparator.Length) != this.m_DateSeparator))
								{
									break;
								}
							}
						}
					}
					else
					{
						if (num13 != 2 && num13 != 1)
						{
							return false;
						}
						int num14 = i;
						if (flag)
						{
							inputDate = inputDate.Replace("\u00a0", " ");
							while (i < inputDate.Length && inputDate.Substring(i, this.m_DateSeparator.Length) != this.m_DateSeparator && inputDate.Substring(i, this.m_DateSeparator.Length) != "/" && inputDate.Substring(i, this.m_DateSeparator.Length) != "-" && inputDate.Substring(i, this.m_DateSeparator.Length) != "." && inputDate.Substring(i, this.m_DateSeparator.Length) != "／" && inputDate.Substring(i, this.m_DateSeparator.Length) != "－" && inputDate.Substring(i, this.m_DateSeparator.Length) != "．")
							{
								i++;
							}
							int num15 = i - num14;
							if (num15 < 2 || num15 > 3)
							{
								return false;
							}
							inputDate = inputDate.Replace("\"", "״").Replace("'", "׳");
							selectedDate.Day = this.checkStringList(this.m_HebrewDayChars, inputDate, num14);
						}
						else
						{
							int num16 = 0;
							this.ParseDateHelper(inputDate, ref i, out num16);
							if (num16 == 0)
							{
								return false;
							}
							int num17 = i - num14;
							if (num17 < 1 || num17 > 2)
							{
								return false;
							}
							selectedDate.Day = num16;
						}
					}
				}
				else if (c != '\'')
				{
					if (i < inputDate.Length && inputDate[i] != format[j] && inputDate[i] != '/' && inputDate[i] != '-' && inputDate[i] != '.' && inputDate[i] != '／' && inputDate[i] != '－' && inputDate[i] != '．')
					{
						if (i <= 0)
						{
							return false;
						}
						bool flag7 = false;
						if (format[j - 1] == 'y' && ((inputDate[i] == '年' && flag4) || (inputDate[i] == '년' && this.m_Lcid == 1042)))
						{
							flag7 = true;
						}
						if (format[j - 1] == 'M' && ((inputDate[i] == '月' && flag4) || (inputDate[i] == '월' && this.m_Lcid == 1042)))
						{
							flag7 = true;
						}
						if (format[j - 1] == 'd' && ((inputDate[i] == '日' && flag4) || (inputDate[i] == '일' && this.m_Lcid == 1042)))
						{
							flag7 = true;
						}
						if (!flag7)
						{
							return false;
						}
					}
					else
					{
						if (i > inputDate.Length)
						{
							return false;
						}
						if (i == inputDate.Length)
						{
							break;
						}
					}
					i++;
				}
			}
			if (i < inputDate.Length && !bCanHaveTime)
			{
				if (i <= 0)
				{
					return false;
				}
				bool flag8 = false;
				if (format[j - 1] == 'y' && ((inputDate[i] == '年' && flag4) || (inputDate[i] == '년' && this.m_Lcid == 1042)))
				{
					flag8 = true;
				}
				if (format[j - 1] == 'M' && ((inputDate[i] == '月' && flag4) || (inputDate[i] == '월' && this.m_Lcid == 1042)))
				{
					flag8 = true;
				}
				if (format[j - 1] == 'd' && ((inputDate[i] == '日' && flag4) || (inputDate[i] == '일' && this.m_Lcid == 1042)))
				{
					flag8 = true;
				}
				if (!flag8)
				{
					return false;
				}
			}
			if (this.m_LeapMonthNames != null && num > 0)
			{
				if (SPIntlCal.IsLocalYearLeap(this.m_CalendarType, selectedDate.Year))
				{
					selectedDate.Month = num;
				}
				else if (flag3)
				{
					selectedDate.Month = -1;
				}
			}
			return selectedDate.Month > 0;
		}

		// Token: 0x060141F7 RID: 82423 RVA: 0x007CAFA8 File Offset: 0x007C91A8
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public bool ParseDate(string inputDate, string format, out SimpleDate selectedDate)
		{
			return this.ParseDate(inputDate, format, false, out selectedDate);
		}

		// Token: 0x060141F8 RID: 82424 RVA: 0x007CAFB4 File Offset: 0x007C91B4
		public bool ParseTime(string stTime, string format, ref DateTime dtTime)
		{
			stTime = stTime.Trim();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			bool flag = true;
			bool flag2 = false;
			for (int i = 0; i < format.Length; i++)
			{
				char c = format[i];
				int num5 = num;
				if (c == 'h')
				{
					while (++i < format.Length && format[i] == 'h')
					{
					}
					i--;
					while (num < stTime.Length && "0123456789".IndexOf(stTime[num]) >= 0)
					{
						num++;
					}
					int num6 = num - num5;
					num2 = int.Parse(stTime.Substring(num5, num6), CultureInfo.InvariantCulture);
					if (num2 > 12 || num2 < 1)
					{
						return false;
					}
					flag = true;
				}
				else if (c == 'H')
				{
					while (++i < format.Length && format[i] == 'H')
					{
					}
					i--;
					while (num < stTime.Length && "0123456789".IndexOf(stTime[num]) >= 0)
					{
						num++;
					}
					int num7 = num - num5;
					num2 = int.Parse(stTime.Substring(num5, num7), CultureInfo.InvariantCulture);
					if (num2 > 23 || num2 < 0)
					{
						return false;
					}
					flag = false;
				}
				else if (c == 'm')
				{
					while (++i < format.Length && format[i] == 'm')
					{
					}
					i--;
					while (num < stTime.Length && "0123456789".IndexOf(stTime[num]) >= 0)
					{
						num++;
					}
					int num8 = num - num5;
					num3 = int.Parse(stTime.Substring(num5, num8), CultureInfo.InvariantCulture);
					if (num3 > 59 || num3 < 0)
					{
						return false;
					}
				}
				else if (c == 's')
				{
					while (++i < format.Length && format[i] == 's')
					{
					}
					i--;
					while (num < stTime.Length && "0123456789".IndexOf(stTime[num]) >= 0)
					{
						num++;
					}
					int num9 = num - num5;
					num4 = int.Parse(stTime.Substring(num5, num9), CultureInfo.InvariantCulture);
					if (num4 > 59 || num4 < 0)
					{
						return false;
					}
				}
				else if (c == 't')
				{
					while (++i < format.Length && format[i] == 't')
					{
					}
					i--;
					while (num < stTime.Length && stTime[num] != ' ')
					{
						num++;
					}
					int num10 = num - num5;
					if ((num5 <= stTime.Length && this.m_AMDesignator == stTime.Substring(num5, num10)) || (num5 > stTime.Length && string.IsNullOrEmpty(this.m_AMDesignator)))
					{
						flag2 = false;
					}
					else
					{
						if (num5 > stTime.Length || !(this.m_PMDesignator == stTime.Substring(num5, num10)))
						{
							return false;
						}
						flag2 = true;
					}
				}
				else
				{
					num++;
				}
			}
			if (flag)
			{
				if (flag2 && num2 < 12)
				{
					num2 += 12;
				}
				else if (!flag2 && num2 == 12)
				{
					num2 -= 12;
				}
			}
			dtTime = new DateTime(dtTime.Year, dtTime.Month, dtTime.Day, num2, num3, num4);
			return true;
		}

		// Token: 0x060141F9 RID: 82425 RVA: 0x007CB2B4 File Offset: 0x007C94B4
		private int checkStringList(string[] list, string str, int off)
		{
			int num = -1;
			int num2 = 0;
			for (int i = 0; i < list.Length; i++)
			{
				int length = list[i].Length;
				if (string.Compare(list[i], 0, str, off, length, true, this.m_CultureInfo) == 0 && length > num2)
				{
					num = i;
					num2 = length;
				}
			}
			return num;
		}

		// Token: 0x060141FA RID: 82426 RVA: 0x007CB2FC File Offset: 0x007C94FC
		private void initializeHebrewNumberDict()
		{
			if (this.m_HebrewNumberToIntDict != null && this.m_IntToHebrewNumberDict != null)
			{
				return;
			}
			this.m_HebrewNumberToIntDict = new Hashtable();
			this.m_IntToHebrewNumberDict = new Hashtable();
			int num = 0;
			foreach (string text in this.m_HebrewNumbers)
			{
				this.m_HebrewNumberToIntDict[text] = this.m_HebrewNumbersToInt[num];
				this.m_IntToHebrewNumberDict[this.m_HebrewNumbersToInt[num]] = text;
				num++;
			}
		}

		// Token: 0x060141FB RID: 82427 RVA: 0x007CB384 File Offset: 0x007C9584
		private int hebrewYearToInteger(string str)
		{
			int num = 5000;
			for (int i = 0; i < str.Length; i++)
			{
				string text = str.Substring(i, 1);
				if (!(text == " ") && !(text == "״") && !(text == "׳") && !(text == "“") && !(text == "‘") && !(text == "\"") && !(text == "'"))
				{
					object obj = this.m_HebrewNumberToIntDict[text];
					if (obj == null)
					{
						return -1;
					}
					num += (int)obj;
				}
			}
			return num;
		}

		// Token: 0x060141FC RID: 82428 RVA: 0x007CB488 File Offset: 0x007C9688
		private string integerToHebrewYear(int num)
		{
			int[] array = new int[]
			{
				400, 300, 200, 100, 90, 80, 70, 60, 50, 40,
				30, 20, 10, 9, 8, 7, 6, 5, 4, 3,
				2, 1
			};
			string text = "";
			num -= 5000;
			foreach (int num2 in array)
			{
				if (num <= 0)
				{
					break;
				}
				while (num - num2 >= 0)
				{
					if (num == 15)
					{
						text = text + this.m_IntToHebrewNumberDict[9] + this.m_IntToHebrewNumberDict[6];
						num -= 15;
						break;
					}
					if (num == 16)
					{
						text = text + this.m_IntToHebrewNumberDict[9] + this.m_IntToHebrewNumberDict[7];
						num -= 16;
						break;
					}
					text += this.m_IntToHebrewNumberDict[num2];
					num -= num2;
				}
			}
			if (text.Length - 1 >= 0)
			{
				text = text.Insert(text.Length - 1, "\"");
			}
			return text;
		}

		// Token: 0x060141FD RID: 82429 RVA: 0x007CB596 File Offset: 0x007C9796
		public string[] GetDaysAbbreviation()
		{
			return this.m_AbbrDayNames;
		}

		// Token: 0x060141FE RID: 82430 RVA: 0x007CB5A0 File Offset: 0x007C97A0
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public SimpleDate fixYear(SimpleDate cDate)
		{
			SimpleDate simpleDate = cDate;
			if (this.CalendarType == SPCalendarType.Japan)
			{
				if (simpleDate.Year == 0 && simpleDate.Era > 1)
				{
					simpleDate.Year = SPIntlCal.EraOffset(this.CalendarType, simpleDate.Era) - SPIntlCal.EraOffset(this.CalendarType, simpleDate.Era - 1);
					simpleDate.Era--;
				}
				else if (simpleDate.Era >= 1 && simpleDate.Era <= 3 && simpleDate.Year == SPIntlCal.EraOffset(this.CalendarType, simpleDate.Era + 1) - SPIntlCal.EraOffset(this.CalendarType, simpleDate.Era) + 1)
				{
					int num = SPIntlCal.LocalToJulianDay(this.CalendarType, ref simpleDate);
					int eraJulianDay = SPIntlCal.GetEraJulianDay(this.CalendarType, simpleDate.Era);
					if (num >= eraJulianDay)
					{
						simpleDate.Era++;
						simpleDate.Year = 1;
					}
				}
				else if (simpleDate.Year == 1 && simpleDate.Era >= 2 && simpleDate.Era <= SPJapaneseCalendar.japaneseEraJulianDays.Length)
				{
					int num2 = SPIntlCal.LocalToJulianDay(this.CalendarType, ref simpleDate);
					int eraJulianDay2 = SPIntlCal.GetEraJulianDay(this.CalendarType, simpleDate.Era - 1);
					if (num2 < eraJulianDay2)
					{
						simpleDate.Era--;
						simpleDate.Year = SPIntlCal.EraOffset(this.CalendarType, simpleDate.Era + 1) - SPIntlCal.EraOffset(this.CalendarType, simpleDate.Era) + 1;
					}
				}
				else if (DateOptions.SupportsJapaneseEmperorNewEra2019() && simpleDate.Year >= 31 && simpleDate.Era == 4)
				{
					int num3 = SPIntlCal.LocalToJulianDay(this.CalendarType, ref simpleDate);
					int eraJulianDay3 = SPIntlCal.GetEraJulianDay(this.CalendarType, simpleDate.Era);
					if (num3 >= eraJulianDay3)
					{
						simpleDate.Era++;
						simpleDate.Year -= 30;
					}
				}
				try
				{
					SPIntlCal.MonthsInLocalYear(this.CalendarType, ref simpleDate);
				}
				catch (ArgumentOutOfRangeException)
				{
					simpleDate.Year = -1;
				}
			}
			return simpleDate;
		}

		// Token: 0x060141FF RID: 82431 RVA: 0x007CB7C8 File Offset: 0x007C99C8
		private SimpleDate fixMonth(SimpleDate cDate)
		{
			SimpleDate simpleDate = cDate;
			for (;;)
			{
				int num = SPIntlCal.MonthsInLocalYear(this.CalendarType, ref simpleDate);
				if (num == -1)
				{
					break;
				}
				if (simpleDate.Month > num)
				{
					simpleDate.Month -= num;
					simpleDate.Year++;
				}
				else
				{
					if (simpleDate.Month >= 1)
					{
						break;
					}
					simpleDate.Year--;
					num = SPIntlCal.MonthsInLocalYear(this.CalendarType, ref simpleDate);
					simpleDate.Month += num;
				}
				simpleDate = this.fixYear(simpleDate);
			}
			return simpleDate;
		}

		// Token: 0x06014200 RID: 82432 RVA: 0x007CB854 File Offset: 0x007C9A54
		private SimpleDate fixDays(SimpleDate cDate)
		{
			SimpleDate simpleDate = cDate;
			int num = SPIntlCal.DaysInLocalMonth(this.CalendarType, ref simpleDate, this.HijriAdjustment);
			if (simpleDate.Day > num)
			{
				simpleDate.Day = num;
			}
			return simpleDate;
		}

		// Token: 0x06014201 RID: 82433 RVA: 0x007CB88C File Offset: 0x007C9A8C
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public SimpleDate AddDays(SimpleDate cDate, int nDays)
		{
			SimpleDate simpleDate = cDate;
			int num = nDays;
			for (;;)
			{
				int num2 = SPIntlCal.DaysInLocalMonth(this.CalendarType, ref simpleDate, this.HijriAdjustment);
				int day = simpleDate.Day;
				simpleDate.Day += num;
				if (simpleDate.Day > num2)
				{
					num -= num2 - day + 1;
					simpleDate.Day = 1;
					simpleDate.Month++;
					simpleDate = this.fixMonth(simpleDate);
					if (num < 1)
					{
						break;
					}
				}
				else
				{
					if (simpleDate.Day >= 1)
					{
						break;
					}
					num += day;
					simpleDate.Month--;
					simpleDate.Day = 1;
					simpleDate = this.fixMonth(simpleDate);
					num2 = SPIntlCal.DaysInLocalMonth(this.CalendarType, ref simpleDate, this.HijriAdjustment);
					simpleDate.Day = num2;
					if (num >= 0)
					{
						break;
					}
				}
			}
			return simpleDate;
		}

		// Token: 0x06014202 RID: 82434 RVA: 0x007CB950 File Offset: 0x007C9B50
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public SimpleDate AddMonths(SimpleDate cDate, int nMonths)
		{
			SimpleDate simpleDate = cDate;
			int num = nMonths;
			for (;;)
			{
				int num2 = SPIntlCal.MonthsInLocalYear(this.CalendarType, ref simpleDate);
				int month = simpleDate.Month;
				simpleDate.Month += num;
				if (simpleDate.Month > num2)
				{
					num -= num2 - month + 1;
					simpleDate.Month = 1;
					simpleDate.Year++;
					simpleDate = this.fixYear(simpleDate);
					if (num < 1)
					{
						break;
					}
				}
				else
				{
					if (simpleDate.Month >= 1)
					{
						goto IL_00AC;
					}
					num += month;
					simpleDate.Month = 1;
					simpleDate.Year--;
					simpleDate = this.fixYear(simpleDate);
					num2 = SPIntlCal.MonthsInLocalYear(this.CalendarType, ref simpleDate);
					simpleDate.Month = num2;
					if (num >= 0)
					{
						break;
					}
				}
			}
			goto IL_00B4;
			IL_00AC:
			simpleDate = this.fixYear(simpleDate);
			IL_00B4:
			return this.fixDays(simpleDate);
		}

		// Token: 0x06014203 RID: 82435 RVA: 0x007CBA18 File Offset: 0x007C9C18
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public SimpleDate AddYears(SimpleDate cDate, int nYears)
		{
			SimpleDate simpleDate = cDate;
			while (nYears != 0)
			{
				if (nYears > 0)
				{
					simpleDate.Year++;
					nYears--;
				}
				else
				{
					simpleDate.Year--;
					nYears++;
				}
				simpleDate = this.fixYear(simpleDate);
			}
			int num = SPIntlCal.MonthsInLocalYear(this.CalendarType, ref simpleDate);
			if (simpleDate.Month > num)
			{
				simpleDate.Month = num;
			}
			return this.fixDays(simpleDate);
		}

		// Token: 0x06014204 RID: 82436 RVA: 0x007CBA89 File Offset: 0x007C9C89
		public string[] GetShortDayAbbreviation()
		{
			return this.m_ShortAbbrDayNames;
		}

		// Token: 0x06014205 RID: 82437 RVA: 0x007CBA91 File Offset: 0x007C9C91
		public string[] GetDaysSuperShortAbbreviation()
		{
			return this.m_SuperShortAbbrDayNames;
		}

		// Token: 0x06014206 RID: 82438 RVA: 0x007CBA99 File Offset: 0x007C9C99
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public string[] GetMonthNamesAbbreviation(SimpleDate dt)
		{
			if (this.m_CalendarType == SPCalendarType.Hebrew && SPIntlCal.IsLocalYearLeap(this.m_CalendarType, dt.Year) && this.m_LeapMonthNames != null)
			{
				return this.m_LeapAbbrMonthNames;
			}
			return this.m_AbbrMonthNames;
		}

		// Token: 0x06014207 RID: 82439 RVA: 0x007CBACD File Offset: 0x007C9CCD
		public string[] GetMonthNamesAbbreviation()
		{
			return this.m_AbbrMonthNames;
		}

		// Token: 0x06014208 RID: 82440 RVA: 0x007CBAD5 File Offset: 0x007C9CD5
		public string[] GetLeapMonthNamesAbbreviation()
		{
			return this.m_LeapAbbrMonthNames;
		}

		// Token: 0x06014209 RID: 82441 RVA: 0x007CBAE0 File Offset: 0x007C9CE0
		internal bool isEastAsiaCalendar()
		{
			return this.m_CalendarType == SPCalendarType.Japan || this.m_CalendarType == SPCalendarType.Taiwan || this.m_CalendarType == SPCalendarType.Korea || (this.m_CalendarType == SPCalendarType.Gregorian && (this.m_Lcid == 1041 || this.m_Lcid == 1042 || this.m_Lcid == 1028 || this.m_Lcid == 2052 || this.m_Lcid == 4100 || this.m_Lcid == 5124 || this.m_Lcid == 3076));
		}

		// Token: 0x0601420A RID: 82442 RVA: 0x007CBB72 File Offset: 0x007C9D72
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
		public string[] GetMonthNames(SimpleDate dt)
		{
			if (this.m_CalendarType == SPCalendarType.Hebrew && SPIntlCal.IsLocalYearLeap(this.m_CalendarType, dt.Year) && this.m_LeapMonthNames != null)
			{
				return this.m_LeapMonthNames;
			}
			return this.m_MonthNames;
		}

		// Token: 0x0601420B RID: 82443 RVA: 0x007CBBA6 File Offset: 0x007C9DA6
		public string[] GetMonthNames()
		{
			return this.m_MonthNames;
		}

		// Token: 0x0601420C RID: 82444 RVA: 0x007CBBAE File Offset: 0x007C9DAE
		public string[] GetLeapMonthNames()
		{
			return this.m_LeapMonthNames;
		}

		// Token: 0x0601420D RID: 82445 RVA: 0x007CBC2C File Offset: 0x007C9E2C
		// Note: this type is marked as 'beforefieldinit'.
		static DateOptions()
		{
			Dictionary<SPCalendarType, DateOptions.CalendarFactory> dictionary = new Dictionary<SPCalendarType, DateOptions.CalendarFactory>();
			dictionary.Add(SPCalendarType.Japan, new DateOptions.CalendarFactory("ja-JP", () => new JapaneseCalendar()));
			dictionary.Add(SPCalendarType.Taiwan, new DateOptions.CalendarFactory("zh-TW", () => new TaiwanCalendar()));
			dictionary.Add(SPCalendarType.Korea, new DateOptions.CalendarFactory("ko-KR", () => new KoreanCalendar()));
			dictionary.Add(SPCalendarType.Hijri, new DateOptions.CalendarFactory("ar-SA", () => new HijriCalendar()));
			dictionary.Add(SPCalendarType.Thai, new DateOptions.CalendarFactory("th-TH", () => new ThaiBuddhistCalendar()));
			dictionary.Add(SPCalendarType.Hebrew, new DateOptions.CalendarFactory("he-IL", () => new HebrewCalendar()));
			dictionary.Add(SPCalendarType.GregorianMEFrench, new DateOptions.CalendarFactory("ar-SA", () => new GregorianCalendar(GregorianCalendarTypes.MiddleEastFrench)));
			dictionary.Add(SPCalendarType.GregorianArabic, new DateOptions.CalendarFactory("ar-SA", () => new GregorianCalendar(GregorianCalendarTypes.Arabic)));
			dictionary.Add(SPCalendarType.GregorianXLITEnglish, new DateOptions.CalendarFactory("ar-JO", () => new GregorianCalendar(GregorianCalendarTypes.TransliteratedEnglish)));
			dictionary.Add(SPCalendarType.GregorianXLITFrench, new DateOptions.CalendarFactory("ar-SA", () => new GregorianCalendar(GregorianCalendarTypes.TransliteratedFrench)));
			dictionary.Add(SPCalendarType.SakaEra, new DateOptions.CalendarFactory("hi-IN", () => new GregorianCalendar
			{
				TwoDigitYearMax = 1960
			}));
			dictionary.Add(SPCalendarType.UmAlQura, new DateOptions.CalendarFactory("ar-SA", () => new UmAlQuraCalendar()));
			DateOptions.SPCalendarTypeLookupTable = dictionary;
		}

		// Token: 0x0400D2B1 RID: 53937
		private const char quote = '\'';

		// Token: 0x0400D2B2 RID: 53938
		private string m_Lang;

		// Token: 0x0400D2B3 RID: 53939
		private int m_Lcid;

		// Token: 0x0400D2B4 RID: 53940
		internal CultureInfo m_CultureInfo;

		// Token: 0x0400D2B5 RID: 53941
		private CultureInfo m_LocaleCultureInfo;

		// Token: 0x0400D2B6 RID: 53942
		private SPCalendarType m_CalendarType;

		// Token: 0x0400D2B7 RID: 53943
		private int m_FirstDayOfWeek;

		// Token: 0x0400D2B8 RID: 53944
		private int m_HijriAdjustment;

		// Token: 0x0400D2B9 RID: 53945
		private bool m_UseMonthGenitiveNames;

		// Token: 0x0400D2BA RID: 53946
		private bool m_bIsoDate;

		// Token: 0x0400D2BB RID: 53947
		private bool m_bSecondsInAllTimePatterns;

		// Token: 0x0400D2BC RID: 53948
		private SimpleDate m_Today;

		// Token: 0x0400D2BD RID: 53949
		private SimpleDate m_SelectedDate;

		// Token: 0x0400D2BE RID: 53950
		private bool[] m_WorkWeek;

		// Token: 0x0400D2BF RID: 53951
		private Hashtable m_HebrewNumberToIntDict;

		// Token: 0x0400D2C0 RID: 53952
		private Hashtable m_IntToHebrewNumberDict;

		// Token: 0x0400D2C1 RID: 53953
		private string m_DateSeparator;

		// Token: 0x0400D2C2 RID: 53954
		private string m_TimeSeparator;

		// Token: 0x0400D2C3 RID: 53955
		private string m_AMDesignator;

		// Token: 0x0400D2C4 RID: 53956
		private string m_PMDesignator;

		// Token: 0x0400D2C5 RID: 53957
		private string m_TimePattern12Hour;

		// Token: 0x0400D2C6 RID: 53958
		private string m_TimePattern24Hour;

		// Token: 0x0400D2C7 RID: 53959
		private string[] m_TimeFormatPatterns;

		// Token: 0x0400D2C8 RID: 53960
		private string[] m_MonthNames;

		// Token: 0x0400D2C9 RID: 53961
		private string[] m_MonthGenitiveNames;

		// Token: 0x0400D2CA RID: 53962
		private string[] m_AbbrMonthNames;

		// Token: 0x0400D2CB RID: 53963
		private string[] m_LeapMonthNames;

		// Token: 0x0400D2CC RID: 53964
		private string[] m_LeapAbbrMonthNames;

		// Token: 0x0400D2CD RID: 53965
		private string[] m_DayNames;

		// Token: 0x0400D2CE RID: 53966
		private string[] m_SuperShortAbbrDayNames;

		// Token: 0x0400D2CF RID: 53967
		private string[] m_ShortAbbrDayNames;

		// Token: 0x0400D2D0 RID: 53968
		private string[] m_AbbrDayNames;

		// Token: 0x0400D2D1 RID: 53969
		private string[] m_ArrEngDays = new string[] { "S", "M", "T", "W", "T", "F", "S" };

		// Token: 0x0400D2D2 RID: 53970
		private string m_ShortDatePattern;

		// Token: 0x0400D2D3 RID: 53971
		private string m_DowLongDatePattern;

		// Token: 0x0400D2D4 RID: 53972
		private string m_MonthDayPattern;

		// Token: 0x0400D2D5 RID: 53973
		private int m_TwoDigitYearMax;

		// Token: 0x0400D2D6 RID: 53974
		private string[] m_EraName;

		// Token: 0x0400D2D7 RID: 53975
		private string[] m_AbbrEraName;

		// Token: 0x0400D2D8 RID: 53976
		private int m_Eras;

		// Token: 0x0400D2D9 RID: 53977
		private string[] m_TimeMarkHours = new string[]
		{
			"12", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "1", "2", "3", "4", "5", "6", "7",
			"8", "9", "10", "11"
		};

		// Token: 0x0400D2DA RID: 53978
		private string[] m_TimeMarkHoursWithMinutes = new string[24];

		// Token: 0x0400D2DB RID: 53979
		private string[] m_12Hours = new string[]
		{
			"12", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "1", "2", "3", "4", "5", "6", "7",
			"8", "9", "10", "11"
		};

		// Token: 0x0400D2DC RID: 53980
		private string[] m_24Hours = new string[]
		{
			"00", "01", "02", "03", "04", "05", "06", "07", "08", "09",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20", "21", "22", "23"
		};

		// Token: 0x0400D2DD RID: 53981
		private string[] m_24HoursWithMinutes = new string[24];

		// Token: 0x0400D2DE RID: 53982
		private string[] m_HebrewDayChars = new string[]
		{
			" ", "א׳", "ב׳", "ג׳", "ד׳", "ה׳", "ו׳", "ז׳", "ח׳", "ט׳",
			"י׳", "י״א", "י״ב", "י״ג", "י״ד", "ט״ו", "ט״ז", "י״ז", "י״ח", "י״ט",
			"כ׳", "כ״א", "כ״ב", "כ״ג", "כ״ד", "כ״ה", "כ״ו", "כ״ז", "כ״ח", "כ״ט",
			"ל׳"
		};

		// Token: 0x0400D2DF RID: 53983
		private string[] m_HebrewNumbers = new string[]
		{
			"א", "ב", "ג", "ד", "ה", "ו", "ז", "ח", "ט", "י",
			"כ", "ך", "ל", "מ", "ם", "נ", "ן", "ס", "ע", "פ",
			"ף", "צ", "ץ", "ק", "ר", "ש", "ת"
		};

		// Token: 0x0400D2E0 RID: 53984
		private int[] m_HebrewNumbersToInt = new int[]
		{
			1, 2, 3, 4, 5, 6, 7, 8, 9, 10,
			20, 20, 30, 40, 40, 50, 50, 60, 70, 80,
			80, 90, 90, 100, 200, 300, 400
		};

		// Token: 0x0400D2E1 RID: 53985
		private string[] m_HindiSakaMonthNames = new string[]
		{
			"च\u0948त\u094dर", "व\u0948श\u093eख", "ज\u094dय\u0947ष\u094dट", "आष\u093eढ़", "श\u094dर\u093eवण", "भ\u093eद\u094dर", "आश\u094dव\u0940न", "क़\u093eर\u094dत\u0940क", "अग\u094dरह\u093eयन", "प\u094cस\u093e",
			"म\u093eघ", "फल\u094dग\u0941ण"
		};

		// Token: 0x0400D2E2 RID: 53986
		private static bool? g_bSupportsJapaneseEmptrorNewEra2019;

		// Token: 0x0400D2E3 RID: 53987
		private static readonly Dictionary<SPCalendarType, DateOptions.CalendarFactory> SPCalendarTypeLookupTable;

		// Token: 0x02001FE5 RID: 8165
		private class CalendarFactory
		{
			// Token: 0x170060B9 RID: 24761
			// (get) Token: 0x0601421A RID: 82458 RVA: 0x007CBE73 File Offset: 0x007CA073
			// (set) Token: 0x0601421B RID: 82459 RVA: 0x007CBE7B File Offset: 0x007CA07B
			public Func<Calendar> CreateCalendar { get; private set; }

			// Token: 0x0601421C RID: 82460 RVA: 0x007CBE84 File Offset: 0x007CA084
			public CalendarFactory(string cultureName, Func<Calendar> calendarCreationDelegate)
			{
				this.cultureName = cultureName;
				this.CreateCalendar = calendarCreationDelegate;
			}

			// Token: 0x0601421D RID: 82461 RVA: 0x007CBE9A File Offset: 0x007CA09A
			public CultureInfo CreateCulture()
			{
				return new CultureInfo(this.cultureName, false);
			}

			// Token: 0x0400D2F0 RID: 54000
			private string cultureName;
		}
	}
}
