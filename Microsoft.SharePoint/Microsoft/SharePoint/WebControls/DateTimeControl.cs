using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002266 RID: 8806
	[Designer(typeof(SPControlDesigner))]
	[PersistChildren(false)]
	[ParseChildren(true)]
	[DefaultProperty("Text")]
	[ToolboxData("<{0}:DateTimeControl runat=server></{0}:DateTimeControl>")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class DateTimeControl : SPCompositeControl, IValidator, IPostBackDataHandler, IDesignerEventAccessor
	{
		// Token: 0x17006665 RID: 26213
		// (get) Token: 0x060158F1 RID: 88305 RVA: 0x00845F12 File Offset: 0x00844112
		private static string CalendarGifPath
		{
			get
			{
				if (SPUtility.ContextCompatibilityLevel < 15)
				{
					return "/images/calendar.gif";
				}
				return "/images/calendar_25.gif";
			}
		}

		// Token: 0x060158F2 RID: 88306 RVA: 0x00845F28 File Offset: 0x00844128
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return false;
		}

		// Token: 0x060158F3 RID: 88307 RVA: 0x00845F2B File Offset: 0x0084412B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.OnDateChanged(EventArgs.Empty);
		}

		// Token: 0x060158F4 RID: 88308 RVA: 0x00845F38 File Offset: 0x00844138
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
		{
			this.OnLoad(e);
		}

		// Token: 0x060158F5 RID: 88309 RVA: 0x00845F41 File Offset: 0x00844141
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
		{
			this.EnsureChildControls();
			this.OnPreRender(e);
		}

		// Token: 0x17006666 RID: 26214
		// (get) Token: 0x060158F6 RID: 88310 RVA: 0x00845F50 File Offset: 0x00844150
		// (set) Token: 0x060158F7 RID: 88311 RVA: 0x00845F58 File Offset: 0x00844158
		public bool AutoPostBack
		{
			get
			{
				return this.autoPostBack;
			}
			set
			{
				this.autoPostBack = value;
			}
		}

		// Token: 0x17006667 RID: 26215
		// (get) Token: 0x060158F8 RID: 88312 RVA: 0x00845F61 File Offset: 0x00844161
		// (set) Token: 0x060158F9 RID: 88313 RVA: 0x00845F77 File Offset: 0x00844177
		public bool RequireInput
		{
			get
			{
				return !SPFarm.CheckFlag(ServerDebugFlags.DisableOfficeMain2517855Fix) && this.requireInput;
			}
			set
			{
				this.requireInput = value;
			}
		}

		// Token: 0x17006668 RID: 26216
		// (get) Token: 0x060158FA RID: 88314 RVA: 0x00845F80 File Offset: 0x00844180
		// (set) Token: 0x060158FB RID: 88315 RVA: 0x00845F88 File Offset: 0x00844188
		public string OnValueChangeClientScript
		{
			get
			{
				return this.onValueChangeClientScript;
			}
			set
			{
				this.onValueChangeClientScript = value;
			}
		}

		// Token: 0x060158FC RID: 88316 RVA: 0x00845F94 File Offset: 0x00844194
		protected virtual void OnDateChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[DateTimeControl.EventDateChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x060158FD RID: 88317 RVA: 0x00845FC2 File Offset: 0x008441C2
		// (remove) Token: 0x060158FE RID: 88318 RVA: 0x00845FD5 File Offset: 0x008441D5
		public event EventHandler DateChanged
		{
			add
			{
				base.Events.AddHandler(DateTimeControl.EventDateChanged, value);
			}
			remove
			{
				base.Events.RemoveHandler(DateTimeControl.EventDateChanged, value);
			}
		}

		// Token: 0x060158FF RID: 88319 RVA: 0x00845FE8 File Offset: 0x008441E8
		private bool ValidateDateTimeRange(DateTime dt)
		{
			this.EnsureErrorStrings();
			if (dt >= this.MinDate && (dt.Year < this.MaxDate.Year || (dt.Year == this.MaxDate.Year && (dt.Month < this.MaxDate.Month || (dt.Month == this.MaxDate.Month && dt.Day <= this.MaxDate.Day)))))
			{
				return true;
			}
			this.m_errorMessage = string.Format(CultureInfo.InvariantCulture, this.m_errorMessage_validatorRange, new object[] { this.m_minDateString, this.m_maxDateString });
			return false;
		}

		// Token: 0x06015900 RID: 88320 RVA: 0x008460B4 File Offset: 0x008442B4
		private DateTime GetDateTimeFromTextBox()
		{
			SimpleDate simpleDate;
			if (this.m_dateOptions.ParseShortDate(this.m_dateTextBox.Text, out simpleDate) && SPIntlCal.IsLocalDateValid(this.m_dateOptions.CalendarType, ref simpleDate, this.HijriAdjustment))
			{
				if (this.m_dateOptions.CalendarType != SPCalendarType.Gregorian)
				{
					int num = SPIntlCal.LocalToJulianDay(this.m_dateOptions.CalendarType, ref simpleDate, this.HijriAdjustment);
					SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, num, ref simpleDate);
				}
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				if (!this.DateOnly)
				{
					num2 = this.m_hoursDropDown.SelectedIndex;
					num3 = ((this.m_minutesDropDown.SelectedItem == null) ? 0 : int.Parse(this.m_minutesDropDown.SelectedItem.Value, CultureInfo.InvariantCulture));
					if (this.HonorSecondsAndMilliseconds)
					{
						if (!int.TryParse(this.m_secsTextBox.Text, NumberStyles.None, CultureInfo.InvariantCulture, out num4))
						{
							num4 = 0;
						}
						if (!int.TryParse(this.m_msecsTextBox.Text, NumberStyles.None, CultureInfo.InvariantCulture, out num5))
						{
							num5 = 0;
						}
					}
				}
				DateTime dateTime = new DateTime(simpleDate.Year, simpleDate.Month, simpleDate.Day, num2, num3, num4, num5, this.defaultCalendar);
				if (this.ValidateDateTimeRange(dateTime))
				{
					return dateTime;
				}
			}
			return DateTime.MaxValue;
		}

		// Token: 0x06015901 RID: 88321 RVA: 0x008461F0 File Offset: 0x008443F0
		private void ChangesByUser(object sender, EventArgs e)
		{
			if (this.m_bChangesByUserProccessed)
			{
				return;
			}
			if (this.IsDateEmpty && !this.RequireInput)
			{
				if (this.m_selectedDate == DateTime.MinValue)
				{
					this.m_bHasSelectedDate = false;
				}
				this.m_bChangesByUserProccessed = true;
				return;
			}
			this.EnsureDateOptions();
			DateTime dateTime = this.GetDateTimeFromTextBox();
			if (dateTime != DateTime.MaxValue)
			{
				dateTime = this.GetSelectedDate(dateTime);
				if (this.SelectedDate.Equals(dateTime))
				{
					this.OnDateChanged(EventArgs.Empty);
				}
				this.SelectedDate = dateTime;
				this.m_bDateValid = true;
			}
			else
			{
				this.EnsureErrorStrings();
				this.m_errorMessage = string.Format(CultureInfo.InvariantCulture, this.m_errorMessage_validatorRange, new object[] { this.m_minDateString, this.m_maxDateString });
				this.SelectedDate = DateTime.MaxValue;
				this.m_bDateValid = false;
			}
			this.m_bChangesByUserProccessed = true;
		}

		// Token: 0x17006669 RID: 26217
		// (get) Token: 0x06015902 RID: 88322 RVA: 0x008462D4 File Offset: 0x008444D4
		internal bool HasSelectedDate
		{
			get
			{
				return this.m_bHasSelectedDate;
			}
		}

		// Token: 0x1700666A RID: 26218
		// (get) Token: 0x06015903 RID: 88323 RVA: 0x008462DC File Offset: 0x008444DC
		// (set) Token: 0x06015904 RID: 88324 RVA: 0x00846307 File Offset: 0x00844507
		[Category("Data")]
		[DefaultValue("")]
		[Bindable(false)]
		public DateTime SelectedDate
		{
			get
			{
				this.SetSelectedDate(false);
				if (this.m_bHasSelectedDate)
				{
					return this.m_selectedDate;
				}
				if (!this.m_bUseTimeZoneAdjustment)
				{
					return DateTime.Now;
				}
				return DateTime.UtcNow;
			}
			set
			{
				this.m_bHasSelectedDate = true;
				this.m_selectedDate = value;
			}
		}

		// Token: 0x1700666B RID: 26219
		// (get) Token: 0x06015905 RID: 88325 RVA: 0x00846317 File Offset: 0x00844517
		// (set) Token: 0x06015906 RID: 88326 RVA: 0x0084631F File Offset: 0x0084451F
		[DefaultValue("")]
		[Bindable(false)]
		[Category("Data")]
		public DateTime MinDate
		{
			get
			{
				return this.m_minDate;
			}
			set
			{
				this.m_minDate = value;
				this.m_minJDay = SPSharedDateUtils.LocalDateToJulianDay(this.m_minDate);
			}
		}

		// Token: 0x1700666C RID: 26220
		// (get) Token: 0x06015907 RID: 88327 RVA: 0x00846339 File Offset: 0x00844539
		// (set) Token: 0x06015908 RID: 88328 RVA: 0x00846341 File Offset: 0x00844541
		[Bindable(false)]
		[Category("Data")]
		[DefaultValue("")]
		public DateTime MaxDate
		{
			get
			{
				return this.m_maxDate;
			}
			set
			{
				this.m_maxDate = value;
				this.m_maxJDay = SPSharedDateUtils.LocalDateToJulianDay(this.m_maxDate);
			}
		}

		// Token: 0x1700666D RID: 26221
		// (get) Token: 0x06015909 RID: 88329 RVA: 0x0084635B File Offset: 0x0084455B
		[Bindable(true)]
		[DefaultValue("true")]
		[Category("Data")]
		public bool IsDateEmpty
		{
			get
			{
				this.EnsureChildControls();
				return this.m_dateTextBox == null || string.IsNullOrEmpty(this.m_dateTextBox.Text);
			}
		}

		// Token: 0x1700666E RID: 26222
		// (get) Token: 0x0601590A RID: 88330 RVA: 0x0084637D File Offset: 0x0084457D
		// (set) Token: 0x0601590B RID: 88331 RVA: 0x00846385 File Offset: 0x00844585
		[Bindable(true)]
		[DefaultValue("true")]
		[Category("Data")]
		public bool Enabled
		{
			get
			{
				return this.m_enabled;
			}
			set
			{
				this.m_enabled = value;
			}
		}

		// Token: 0x1700666F RID: 26223
		// (get) Token: 0x0601590C RID: 88332 RVA: 0x0084638E File Offset: 0x0084458E
		// (set) Token: 0x0601590D RID: 88333 RVA: 0x008463C0 File Offset: 0x008445C0
		[Bindable(true)]
		[DefaultValue("false")]
		[Category("Data")]
		public bool HoursMode24
		{
			get
			{
				if (this.m_bnullInitHoursMode24 == null)
				{
					this.m_hoursMode24 = SPRegionalSettings.GetDefaultTime24Static((uint)this.LocaleId);
					this.m_bnullInitHoursMode24 = new bool?(false);
				}
				return this.m_hoursMode24;
			}
			set
			{
				this.m_hoursMode24 = value;
				this.m_bnullInitHoursMode24 = new bool?(true);
			}
		}

		// Token: 0x17006670 RID: 26224
		// (get) Token: 0x0601590E RID: 88334 RVA: 0x008463D5 File Offset: 0x008445D5
		// (set) Token: 0x0601590F RID: 88335 RVA: 0x008463FB File Offset: 0x008445FB
		[DefaultValue("false")]
		[Category("Data")]
		[Bindable(true)]
		public bool HonorSecondsAndMilliseconds
		{
			get
			{
				if (this.m_bnullHonorSecsMSecs == null)
				{
					this.m_bnullHonorSecsMSecs = new bool?(false);
				}
				return this.m_bnullHonorSecsMSecs.Value;
			}
			set
			{
				this.m_bnullHonorSecsMSecs = new bool?(value);
			}
		}

		// Token: 0x17006671 RID: 26225
		// (get) Token: 0x06015910 RID: 88336 RVA: 0x00846409 File Offset: 0x00844609
		// (set) Token: 0x06015911 RID: 88337 RVA: 0x00846411 File Offset: 0x00844611
		[DefaultValue("false")]
		[Category("Data")]
		[Bindable(true)]
		public bool IsRequiredField
		{
			get
			{
				return this.m_requiredField;
			}
			set
			{
				this.m_requiredField = value;
			}
		}

		// Token: 0x17006672 RID: 26226
		// (get) Token: 0x06015912 RID: 88338 RVA: 0x0084641A File Offset: 0x0084461A
		// (set) Token: 0x06015913 RID: 88339 RVA: 0x00846422 File Offset: 0x00844622
		[Category("Data")]
		[Bindable(true)]
		[DefaultValue("false")]
		public bool DateOnly
		{
			get
			{
				return this.m_dateOnly;
			}
			set
			{
				if (this.TimeOnly && value)
				{
					return;
				}
				this.m_dateOnly = value;
			}
		}

		// Token: 0x17006673 RID: 26227
		// (get) Token: 0x06015914 RID: 88340 RVA: 0x00846437 File Offset: 0x00844637
		// (set) Token: 0x06015915 RID: 88341 RVA: 0x0084643F File Offset: 0x0084463F
		[Bindable(true)]
		[Category("Data")]
		[DefaultValue("false")]
		public bool TimeOnly
		{
			get
			{
				return this.m_timeOnly;
			}
			set
			{
				if (this.DateOnly && value)
				{
					return;
				}
				this.m_timeOnly = value;
			}
		}

		// Token: 0x17006674 RID: 26228
		// (get) Token: 0x06015916 RID: 88342 RVA: 0x00846454 File Offset: 0x00844654
		// (set) Token: 0x06015917 RID: 88343 RVA: 0x0084645C File Offset: 0x0084465C
		[Bindable(true)]
		[DefaultValue("false")]
		[Category("Data")]
		public bool UseTimeZoneAdjustment
		{
			get
			{
				return this.m_bUseTimeZoneAdjustment;
			}
			set
			{
				this.m_bUseTimeZoneAdjustment = value;
			}
		}

		// Token: 0x17006675 RID: 26229
		// (get) Token: 0x06015918 RID: 88344 RVA: 0x00846465 File Offset: 0x00844665
		// (set) Token: 0x06015919 RID: 88345 RVA: 0x00846484 File Offset: 0x00844684
		[Bindable(true)]
		[Category("Data")]
		public int LocaleId
		{
			get
			{
				if (this.m_localeId == -1)
				{
					return SPGlobal.ServerCulture.LCID;
				}
				return this.m_localeId;
			}
			set
			{
				this.m_localeId = value;
				if (this.m_bnullInitHoursMode24 != true)
				{
					this.m_bnullInitHoursMode24 = null;
				}
			}
		}

		// Token: 0x17006676 RID: 26230
		// (get) Token: 0x0601591A RID: 88346 RVA: 0x008464C3 File Offset: 0x008446C3
		// (set) Token: 0x0601591B RID: 88347 RVA: 0x008464CB File Offset: 0x008446CB
		[DefaultValue("-1")]
		[Bindable(true)]
		[Category("Data")]
		public int FirstDayOfWeek
		{
			get
			{
				return this.m_firstDayOfWeek;
			}
			set
			{
				this.m_firstDayOfWeek = value;
			}
		}

		// Token: 0x17006677 RID: 26231
		// (get) Token: 0x0601591C RID: 88348 RVA: 0x008464D4 File Offset: 0x008446D4
		// (set) Token: 0x0601591D RID: 88349 RVA: 0x008464DC File Offset: 0x008446DC
		[Category("Data")]
		[Bindable(true)]
		[DefaultValue("0111110")]
		public string WorkWeek
		{
			get
			{
				return this.m_workWeek;
			}
			set
			{
				this.m_workWeek = value;
			}
		}

		// Token: 0x17006678 RID: 26232
		// (get) Token: 0x0601591E RID: 88350 RVA: 0x008464E5 File Offset: 0x008446E5
		// (set) Token: 0x0601591F RID: 88351 RVA: 0x008464ED File Offset: 0x008446ED
		[DefaultValue("-1")]
		[Bindable(true)]
		[Category("Data")]
		public int TimeZoneID
		{
			get
			{
				return this.m_timeZoneID;
			}
			set
			{
				this.DropTimeZone();
				this.m_timeZoneID = value;
			}
		}

		// Token: 0x17006679 RID: 26233
		// (get) Token: 0x06015920 RID: 88352 RVA: 0x008464FC File Offset: 0x008446FC
		// (set) Token: 0x06015921 RID: 88353 RVA: 0x00846504 File Offset: 0x00844704
		[Bindable(true)]
		[DefaultValue("1")]
		[Category("Data")]
		public SPCalendarType Calendar
		{
			get
			{
				return this.m_calendar;
			}
			set
			{
				this.m_calendar = value;
			}
		}

		// Token: 0x1700667A RID: 26234
		// (get) Token: 0x06015922 RID: 88354 RVA: 0x0084650D File Offset: 0x0084470D
		// (set) Token: 0x06015923 RID: 88355 RVA: 0x00846515 File Offset: 0x00844715
		[DefaultValue("0")]
		[Bindable(true)]
		[Category("Data")]
		public int HijriAdjustment
		{
			get
			{
				return this.m_hijriAdjustment;
			}
			set
			{
				this.m_hijriAdjustment = value;
			}
		}

		// Token: 0x1700667B RID: 26235
		// (get) Token: 0x06015924 RID: 88356 RVA: 0x0084651E File Offset: 0x0084471E
		// (set) Token: 0x06015925 RID: 88357 RVA: 0x00846526 File Offset: 0x00844726
		[Category("Data")]
		[Bindable(true)]
		[DefaultValue("0")]
		public short FirstWeekOfYear
		{
			get
			{
				return this.m_firstWeekOfYear;
			}
			set
			{
				this.m_firstWeekOfYear = value;
			}
		}

		// Token: 0x1700667C RID: 26236
		// (get) Token: 0x06015926 RID: 88358 RVA: 0x0084652F File Offset: 0x0084472F
		// (set) Token: 0x06015927 RID: 88359 RVA: 0x00846537 File Offset: 0x00844737
		[Category("Data")]
		[Bindable(true)]
		[DefaultValue("true")]
		public bool ShowWeekNumber
		{
			get
			{
				return this.m_bShowWeekNumber;
			}
			set
			{
				this.m_bShowWeekNumber = value;
			}
		}

		// Token: 0x1700667D RID: 26237
		// (get) Token: 0x06015928 RID: 88360 RVA: 0x00846540 File Offset: 0x00844740
		// (set) Token: 0x06015929 RID: 88361 RVA: 0x00846548 File Offset: 0x00844748
		[Bindable(true)]
		[Category("Data")]
		[DefaultValue("-1")]
		public short TabIndex
		{
			get
			{
				return this.m_tabIndex;
			}
			set
			{
				this.m_tabIndex = value;
			}
		}

		// Token: 0x1700667E RID: 26238
		// (get) Token: 0x0601592A RID: 88362 RVA: 0x00846551 File Offset: 0x00844751
		// (set) Token: 0x0601592B RID: 88363 RVA: 0x00846559 File Offset: 0x00844759
		[DefaultValue("")]
		[Bindable(true)]
		[Category("Data")]
		public string ToolTip
		{
			get
			{
				return this.m_ToolTip;
			}
			set
			{
				this.m_ToolTip = value;
			}
		}

		// Token: 0x1700667F RID: 26239
		// (get) Token: 0x0601592C RID: 88364 RVA: 0x00846562 File Offset: 0x00844762
		// (set) Token: 0x0601592D RID: 88365 RVA: 0x00846572 File Offset: 0x00844772
		[Bindable(false)]
		[Category("Links")]
		[DefaultValue("calendar.gif")]
		public string CalendarImageUrl
		{
			get
			{
				return this.getUrlString(this.m_calendarImageUrl, null, null);
			}
			set
			{
				this.m_calendarImageUrl = value;
			}
		}

		// Token: 0x17006680 RID: 26240
		// (get) Token: 0x0601592E RID: 88366 RVA: 0x0084657B File Offset: 0x0084477B
		// (set) Token: 0x0601592F RID: 88367 RVA: 0x00846583 File Offset: 0x00844783
		[Bindable(false)]
		[DefaultValue("iframe.aspx")]
		[Category("Links")]
		public string DatePickerFrameUrl
		{
			get
			{
				return this.m_urlDatePickerFrame;
			}
			set
			{
				this.m_urlDatePickerFrame = value;
			}
		}

		// Token: 0x17006681 RID: 26241
		// (get) Token: 0x06015930 RID: 88368 RVA: 0x0084658C File Offset: 0x0084478C
		// (set) Token: 0x06015931 RID: 88369 RVA: 0x00846594 File Offset: 0x00844794
		[Bindable(false)]
		[DefaultValue("DatePicker.js")]
		[Category("Links")]
		public string DatePickerJavaScriptUrl
		{
			get
			{
				return this.m_urlDatePickerJavaScript;
			}
			set
			{
				this.m_urlDatePickerJavaScript = value;
			}
		}

		// Token: 0x17006682 RID: 26242
		// (get) Token: 0x06015932 RID: 88370 RVA: 0x0084659D File Offset: 0x0084479D
		// (set) Token: 0x06015933 RID: 88371 RVA: 0x008465A5 File Offset: 0x008447A5
		[DefaultValue("ms-formdescription")]
		[Bindable(false)]
		[Category("Appearance")]
		public string CssClassDescription
		{
			get
			{
				return this.m_cssClassDescription;
			}
			set
			{
				this.m_cssClassDescription = value;
			}
		}

		// Token: 0x17006683 RID: 26243
		// (get) Token: 0x06015934 RID: 88372 RVA: 0x008465AE File Offset: 0x008447AE
		// (set) Token: 0x06015935 RID: 88373 RVA: 0x008465B6 File Offset: 0x008447B6
		[DefaultValue("ms-formbody")]
		[Category("Appearance")]
		[Bindable(false)]
		public string CssClassTextBox
		{
			get
			{
				return this.m_cssClassTextBox;
			}
			set
			{
				this.m_cssClassTextBox = value;
			}
		}

		// Token: 0x17006684 RID: 26244
		// (get) Token: 0x06015936 RID: 88374 RVA: 0x008465BF File Offset: 0x008447BF
		// (set) Token: 0x06015937 RID: 88375 RVA: 0x008465C7 File Offset: 0x008447C7
		public bool IsValid
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_fIsValid;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.m_fIsValid = value;
			}
		}

		// Token: 0x17006685 RID: 26245
		// (get) Token: 0x06015938 RID: 88376 RVA: 0x008465D0 File Offset: 0x008447D0
		// (set) Token: 0x06015939 RID: 88377 RVA: 0x008465D8 File Offset: 0x008447D8
		public string ErrorMessage
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_errorMessage;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.m_errorMessage = value;
			}
		}

		// Token: 0x0601593A RID: 88378 RVA: 0x008465E1 File Offset: 0x008447E1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Validate()
		{
			this.SetSelectedDate(true);
			this.IsValid = this.m_bDateValid;
		}

		// Token: 0x0601593B RID: 88379 RVA: 0x008465F6 File Offset: 0x008447F6
		private void DropTimeZone()
		{
			this.m_timeZone = null;
			this.m_bTimeSpanInit = false;
		}

		// Token: 0x0601593C RID: 88380 RVA: 0x00846608 File Offset: 0x00844808
		private SPTimeZone GetTimeZone()
		{
			if (this.m_timeZone == null && this.m_bUseTimeZoneAdjustment)
			{
				if (this.TimeZoneID == -1)
				{
					this.m_timeZone = SPContext.GetContext(this.Context).RegionalSettings.TimeZone;
				}
				else
				{
					this.m_timeZone = new SPTimeZone((ushort)this.TimeZoneID);
				}
			}
			return this.m_timeZone;
		}

		// Token: 0x0601593D RID: 88381 RVA: 0x00846664 File Offset: 0x00844864
		private TimeSpan GetTimeSpanFromTimeZone()
		{
			if (this.m_bTimeSpanInit)
			{
				return this.m_timespan;
			}
			if (this.m_bUseTimeZoneAdjustment)
			{
				SPTimeZone timeZone = this.GetTimeZone();
				DateTime utcNow = DateTime.UtcNow;
				this.m_timespan = timeZone.UTCToLocalTime(utcNow).Subtract(utcNow);
				this.m_bTimeSpanInit = true;
			}
			else
			{
				this.m_timespan = new TimeSpan(0L);
				this.m_bTimeSpanInit = true;
			}
			return this.m_timespan;
		}

		// Token: 0x0601593E RID: 88382 RVA: 0x008466D0 File Offset: 0x008448D0
		private DateTime GetLocalDate()
		{
			if (this.m_bUseTimeZoneAdjustment)
			{
				SPTimeZone timeZone = this.GetTimeZone();
				return timeZone.UTCToLocalTime(this.SelectedDate);
			}
			return this.SelectedDate;
		}

		// Token: 0x0601593F RID: 88383 RVA: 0x00846700 File Offset: 0x00844900
		private DateTime GetSelectedDate(DateTime someLocalDate)
		{
			if (this.m_bUseTimeZoneAdjustment)
			{
				SPTimeZone timeZone = this.GetTimeZone();
				return timeZone.LocalTimeToUTC(someLocalDate);
			}
			return someLocalDate;
		}

		// Token: 0x06015940 RID: 88384 RVA: 0x00846728 File Offset: 0x00844928
		private string BuildQueryString()
		{
			string text = null;
			using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
			{
				stringWriter.Write("\"");
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_urlDatePickerFrame, stringWriter);
				stringWriter.Write("?&amp;cal=");
				stringWriter.Write((int)this.Calendar);
				stringWriter.Write("&amp;lcid=");
				stringWriter.Write(this.LocaleId.ToString(CultureInfo.InvariantCulture));
				stringWriter.Write("&amp;langid=");
				stringWriter.Write(Thread.CurrentThread.CurrentUICulture.LCID);
				if (this.UseTimeZoneAdjustment)
				{
					stringWriter.Write("&amp;tz=");
					stringWriter.Write(this.GetTimeSpanFromTimeZone().ToString());
				}
				stringWriter.Write("&amp;ww=");
				stringWriter.Write(this.WorkWeek);
				stringWriter.Write("&amp;fdow=");
				stringWriter.Write((this.FirstDayOfWeek >= 0) ? this.FirstDayOfWeek : this.m_dateOptions.FirstDayOfWeek);
				stringWriter.Write("&amp;fwoy=");
				stringWriter.Write((int)this.FirstWeekOfYear);
				stringWriter.Write("&amp;hj=");
				stringWriter.Write(this.HijriAdjustment);
				stringWriter.Write("&amp;swn=");
				stringWriter.Write(this.ShowWeekNumber);
				stringWriter.Write("&amp;minjday=");
				stringWriter.Write(this.m_minJDay.ToString(CultureInfo.InvariantCulture));
				stringWriter.Write("&amp;maxjday=");
				stringWriter.Write(this.m_maxJDay.ToString(CultureInfo.InvariantCulture));
				stringWriter.Write("&amp;date=\"");
				text = stringWriter.ToString();
			}
			return text;
		}

		// Token: 0x06015941 RID: 88385 RVA: 0x008468E8 File Offset: 0x00844AE8
		private void EnsureDateOptions()
		{
			if (this.m_dateOptions == null)
			{
				this.m_dateOptions = new DateOptions(this.LocaleId.ToString(CultureInfo.InvariantCulture), this.Calendar, this.WorkWeek, (this.FirstDayOfWeek >= 0) ? this.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture) : null, this.HijriAdjustment.ToString(CultureInfo.InvariantCulture), (this.TimeZoneID >= 0) ? this.GetTimeSpanFromTimeZone().ToString() : null, null);
			}
		}

		// Token: 0x06015942 RID: 88386 RVA: 0x0084697A File Offset: 0x00844B7A
		private string getUrlString(string strMember, string strFormat, string strData)
		{
			if (strMember == null && strFormat != null && strData != null)
			{
				return string.Format(strFormat, strData);
			}
			if (strMember != null)
			{
				return strMember;
			}
			return string.Empty;
		}

		// Token: 0x06015943 RID: 88387 RVA: 0x00846997 File Offset: 0x00844B97
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.Validators.Add(this);
		}

		// Token: 0x06015944 RID: 88388 RVA: 0x008469B1 File Offset: 0x00844BB1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.EnsureChildControls();
		}

		// Token: 0x06015945 RID: 88389 RVA: 0x008469C0 File Offset: 0x00844BC0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.EnsureChildControls();
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(DateTimeControl), "_DATETIMECONTROLID_", "var g_strDateTimeControlIDs = new Array();");
			string text;
			if (this.Parent.Parent is DateTimeField)
			{
				text = "SP" + ((DateTimeField)this.Parent.Parent).Field.InternalName;
			}
			else
			{
				text = this.ID;
			}
			SPPageContentManager.RegisterStartupScript(DeltaPage.FilterControl(this), typeof(DateTimeControl), this.ClientID, string.Concat(new string[]
			{
				"g_strDateTimeControlIDs[\"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(text),
				"\"] = \"",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.m_dateTextBox.ClientID),
				"\";"
			}));
			this.EnsureErrorStrings();
			this.m_validatorRequired.Visible = this.IsRequiredField && !this.m_timeOnly;
			this.m_validatorRequired.EnableClientScript = this.IsRequiredField && !this.m_timeOnly;
			if (this.m_urlDatePickerJavaScript.Equals("/" + SPUtility.ContextLayoutsFolder + "/datepicker.js", StringComparison.OrdinalIgnoreCase))
			{
				ScriptLink.Register(this, this.Page, "datepicker.js", false, false);
			}
			else
			{
				ScriptManager.RegisterClientScriptBlock(this.Page, typeof(DateTimeControl), "datepicker_js", "<script type=\"text/javascript\" src='" + SPHttpUtility.HtmlUrlAttributeEncode(this.m_urlDatePickerJavaScript) + "'></script>", false);
			}
			this.m_validatorRequired.Enabled = this.m_enabled;
			this.m_dateTextBox.Enabled = this.m_enabled;
			if (this.m_dateTextBox.Enabled)
			{
				this.m_dateTextBox.ToolTip = this.m_ToolTip;
			}
			this.m_dateTextBox.Visible = !this.m_timeOnly;
			this.m_hoursDropDown.Enabled = this.m_enabled;
			this.m_minutesDropDown.Enabled = this.m_enabled;
			this.m_secsTextBox.Enabled = this.m_enabled;
			this.m_msecsTextBox.Enabled = this.m_enabled;
			this.m_secsTextBox.Visible = false;
			this.m_msecsTextBox.Visible = false;
			((IControlDesignerAccessor)this.m_hoursDropDown).GetDesignModeState()["EnableDesignTimeDataBinding"] = true;
			((IControlDesignerAccessor)this.m_minutesDropDown).GetDesignModeState()["EnableDesignTimeDataBinding"] = true;
			this.m_hoursDropDown.DataSource = this.m_dateOptions.GetHoursString(this.HoursMode24, false);
			this.m_hoursDropDown.DataBind();
			if (this.SelectedDate != DateTime.MaxValue)
			{
				DateTime localDate = this.GetLocalDate();
				SimpleDate simpleDate = new SimpleDate(localDate.Year, localDate.Month, localDate.Day);
				if (this.m_dateOptions.CalendarType != SPCalendarType.Gregorian)
				{
					try
					{
						int num = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate);
						SPIntlCal.JulianDayToLocal(this.m_dateOptions.CalendarType, num, ref simpleDate, this.HijriAdjustment);
					}
					catch (ArgumentException)
					{
						this.m_bHasSelectedDate = false;
					}
				}
				string text2 = string.Empty;
				try
				{
					if ((this.m_bHasSelectedDate && this.m_bDateValid) || this.m_timeOnly)
					{
						text2 = this.m_dateOptions.GetShortDateString(simpleDate);
					}
				}
				catch
				{
				}
				this.m_dateTextBox.Text = text2;
				if (this.m_bHasSelectedDate)
				{
					this.m_secsTextBox.Text = this.SelectedDate.Second.ToString(CultureInfo.InvariantCulture);
					this.m_msecsTextBox.Text = this.SelectedDate.Millisecond.ToString(CultureInfo.InvariantCulture);
				}
				else
				{
					this.m_secsTextBox.Text = "0";
					this.m_msecsTextBox.Text = "0";
				}
				this.m_hoursDropDown.SelectedIndex = ((this.m_bHasSelectedDate && this.m_bDateValid) ? localDate.Hour : 0);
				int num2 = 0;
				if (this.m_bHasSelectedDate && this.m_bDateValid)
				{
					if (localDate.Minute % 5 > 0)
					{
						num2 = 12;
						this.m_minutesExt.SetValue((localDate.Minute < 10) ? ("0" + localDate.Minute.ToString(CultureInfo.InvariantCulture)) : localDate.Minute.ToString(CultureInfo.InvariantCulture), num2);
						this.m_minutes = this.m_minutesExt;
					}
					else
					{
						num2 = localDate.Minute / 5;
					}
				}
				this.m_minutesDropDown.DataSource = this.m_minutes;
				this.m_minutesDropDown.DataBind();
				this.m_minutesDropDown.SelectedIndex = num2;
			}
			SimpleDate simpleDate2 = new SimpleDate(2005, 10, 22);
			if (this.m_dateOptions.CalendarType != SPCalendarType.Gregorian)
			{
				try
				{
					int num3 = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate2);
					SPIntlCal.JulianDayToLocal(this.m_dateOptions.CalendarType, num3, ref simpleDate2, this.HijriAdjustment);
				}
				catch (ArgumentException)
				{
				}
			}
			this.m_dateTextBox.AutoPostBack = this.autoPostBack;
			if (!string.IsNullOrEmpty(this.OnValueChangeClientScript))
			{
				this.m_dateTextBox.Attributes.Add("onchange", this.OnValueChangeClientScript);
				this.m_dateTextBox.Attributes.Add("onvaluesetfrompicker", this.OnValueChangeClientScript);
			}
			this.m_dateTextBox.Attributes.Add("AutoPostBack", this.autoPostBack ? "1" : "0");
			base.OnPreRender(e);
		}

		// Token: 0x06015946 RID: 88390 RVA: 0x00846F58 File Offset: 0x00845158
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (base.DesignMode && !base.ChildControlsCreated)
			{
				this.OnPreRender(EventArgs.Empty);
			}
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			this.EnsureDateOptions();
			string text = "iframe id=\"{0}\" src=\"/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif\" frameborder=\"0\" scrolling=\"no\" style=\"DISPLAY:none;POSITION:absolute; width:200px; Z-INDEX:101;\" title=\"{1}\"";
			string text2 = "a href=\"#\" onclick='clickDatePicker(\"{0}\", {1}, \"{2}\", event);return false;' ";
			if (this.TabIndex > 0)
			{
				object obj = text2;
				text2 = string.Concat(new object[] { obj, " tabindex=\"", this.TabIndex, "\"" });
			}
			string text3 = "img id=\"{0}\" src=\"{1}\" border=\"0\" alt=\"{2}\"";
			string text4 = string.Empty;
			SimpleDate simpleDate;
			if (this.m_dateOptions.ParseShortDate(this.m_dateTextBox.Text, out simpleDate) && SPIntlCal.IsLocalDateValid(this.m_dateOptions.CalendarType, ref simpleDate, this.HijriAdjustment))
			{
				text4 = this.m_dateOptions.GetISO8601DateString(simpleDate);
			}
			output.WriteLine("<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\"><tr>");
			if (this.m_dateTextBox.Visible)
			{
				output.WriteLine("<td class=\"ms-dtinput\" >");
				output.WriteLine(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[]
				{
					this.m_dateTextBox.ClientID,
					SPHttpUtility.HtmlEncode(this.m_ToolTip + " " + this.m_dateTextBoxLabel)
				}));
				this.m_dateTextBox.RenderControl(output);
				output.WriteLine("</td>");
			}
			this.m_currentBrowser = Utility.GetBrowserType(this.Context);
			Control control = this.Parent;
			while (control != null)
			{
				XsltListViewWebPart xsltListViewWebPart = control as XsltListViewWebPart;
				if (xsltListViewWebPart != null)
				{
					if (!xsltListViewWebPart.AutoMode)
					{
						control = null;
						break;
					}
					break;
				}
				else
				{
					control = control.Parent;
				}
			}
			if (!this.m_timeOnly && control == null)
			{
				output.WriteLine("<td class=\"ms-dtinput\" >");
				output.WriteFullBeginTag(string.Format(text2, this.m_dateTextBox.ClientID, this.BuildQueryString(), SPHttpUtility.EcmaScriptStringLiteralEncode(text4)));
				output.WriteFullBeginTag(string.Format(text3, this.m_dateTextBox.ClientID + this.m_datepickerImageID, SPHttpUtility.HtmlUrlAttributeEncode(this.getUrlString(this.m_calendarImageUrl, null, null)), SPHttpUtility.HtmlEncode(this.m_calendariconAltText)));
				output.WriteEndTag("img");
				output.WriteEndTag("a");
				output.WriteLine("</td>");
				output.WriteLine("<td>");
				output.WriteFullBeginTag(string.Format(text, this.m_dateTextBox.ClientID + this.m_datepickerFrameID, SPHttpUtility.HtmlEncode(this.m_calendariconAltText)));
				output.WriteEndTag("iframe");
				output.WriteLine("</td>");
			}
			if (!this.DateOnly)
			{
				output.WriteLine("<td class=\"ms-dttimeinput\" nowrap=\"nowrap\">");
				output.WriteLine(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[]
				{
					this.m_hoursDropDown.ClientID,
					SPHttpUtility.HtmlEncode(this.m_ToolTip + " " + this.m_hoursDropDownLabel)
				}));
				if (!this.m_hoursMode24)
				{
					this.m_hoursDropDown.Attributes["dir"] = this.m_PageDirection;
				}
				this.m_hoursDropDown.RenderControl(output);
				output.WriteLine("&nbsp;");
				output.WriteLine(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[]
				{
					this.m_minutesDropDown.ClientID,
					SPHttpUtility.HtmlEncode(this.m_ToolTip + " " + this.m_minutesDropDownLabel)
				}));
				if (!this.m_hoursMode24)
				{
					this.m_minutesDropDown.Attributes["dir"] = this.m_PageDirection;
				}
				this.m_minutesDropDown.RenderControl(output);
				output.WriteLine("</td>");
			}
			output.WriteLine("</tr></table>");
			if (!this.IsValid)
			{
				output.Write("<span id=\"" + this.ID + "ErrorMessage\" class=\"ms-formvalidation\">");
				if (this.m_errorMessage != null)
				{
					SPHttpUtility.HtmlEncode(this.ErrorMessage, output);
				}
				else
				{
					output.Write(string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(this.m_errorMessage_validatorRange), new object[]
					{
						"<nobr>" + SPHttpUtility.HtmlEncode(this.m_minDateString) + "</nobr>",
						"<nobr>" + SPHttpUtility.HtmlEncode(this.m_maxDateString) + "</nobr>"
					}));
				}
				output.Write("</span><br/>");
			}
			if (this.IsRequiredField && !this.TimeOnly)
			{
				this.m_validatorRequired.RenderControl(output);
			}
		}

		// Token: 0x06015947 RID: 88391 RVA: 0x008473F4 File Offset: 0x008455F4
		private void SetSelectedDate(bool validating)
		{
			if (this.m_bChangesByUserProccessed)
			{
				return;
			}
			if (this.IsDateEmpty && (!this.RequireInput || !this.Enabled || !validating))
			{
				if (this.m_selectedDate == DateTime.MinValue)
				{
					this.m_bHasSelectedDate = false;
				}
				return;
			}
			if (this.Page != null && !this.Page.IsPostBack)
			{
				return;
			}
			this.EnsureChildControls();
			this.EnsureDateOptions();
			DateTime dateTimeFromTextBox = this.GetDateTimeFromTextBox();
			if (dateTimeFromTextBox != DateTime.MaxValue)
			{
				this.SelectedDate = this.GetSelectedDate(dateTimeFromTextBox);
				this.m_bDateValid = true;
			}
			else
			{
				this.EnsureErrorStrings();
				this.m_errorMessage = string.Format(CultureInfo.InvariantCulture, this.m_errorMessage_validatorRange, new object[] { this.m_minDateString, this.m_maxDateString });
				this.SelectedDate = DateTime.MaxValue;
				this.m_bDateValid = false;
			}
			this.m_bChangesByUserProccessed = true;
		}

		// Token: 0x06015948 RID: 88392 RVA: 0x008474DC File Offset: 0x008456DC
		internal DateTime GetSelectedTime()
		{
			this.EnsureChildControls();
			this.EnsureDateOptions();
			DateTime localDate = this.GetLocalDate();
			return new DateTime(localDate.Year, localDate.Month, localDate.Day, (this.m_hoursDropDown.SelectedIndex < 0) ? localDate.Hour : this.m_hoursDropDown.SelectedIndex, (this.m_minutesDropDown.SelectedIndex < 0) ? localDate.Minute : int.Parse(this.m_minutesDropDown.SelectedItem.Value, CultureInfo.InvariantCulture), 0, 0, this.defaultCalendar);
		}

		// Token: 0x06015949 RID: 88393 RVA: 0x00847571 File Offset: 0x00845771
		public void ClearSelection()
		{
			this.EnsureChildControls();
			this.m_dateTextBox.Text = string.Empty;
			this.m_selectedDate = DateTime.MinValue;
			this.m_bHasSelectedDate = false;
		}

		// Token: 0x0601594A RID: 88394 RVA: 0x0084759C File Offset: 0x0084579C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			this.m_dateTextBox = new TextBox();
			this.m_dateTextBox.ID = this.ID + "Date";
			this.m_dateTextBox.MaxLength = 45;
			this.m_dateTextBox.CssClass = this.CssClassTextBox;
			if (this.TabIndex > 0)
			{
				this.m_dateTextBox.TabIndex = this.TabIndex;
			}
			this.m_hoursDropDown = new DropDownList();
			this.m_hoursDropDown.ID = this.ID + "DateHours";
			if (this.TabIndex > 0)
			{
				this.m_hoursDropDown.TabIndex = this.TabIndex;
			}
			this.m_minutesDropDown = new DropDownList();
			this.m_minutesDropDown.ID = this.ID + "DateMinutes";
			if (this.TabIndex > 0)
			{
				this.m_minutesDropDown.TabIndex = this.TabIndex;
			}
			this.m_secsTextBox = new TextBox();
			this.m_secsTextBox.ID = this.ID + "Secs";
			this.m_msecsTextBox = new TextBox();
			this.m_msecsTextBox.ID = this.ID + "MSecs";
			this.Controls.Add(this.m_dateTextBox);
			this.Controls.Add(this.m_hoursDropDown);
			this.Controls.Add(this.m_minutesDropDown);
			this.Controls.Add(this.m_secsTextBox);
			this.Controls.Add(this.m_msecsTextBox);
			this.m_validatorRequired = new RequiredFieldValidator();
			this.m_validatorRequired.Display = ValidatorDisplay.Dynamic;
			this.m_validatorRequired.ErrorMessage = this.m_errorMessage_validatorRequired;
			this.m_validatorRequired.ControlToValidate = this.m_dateTextBox.ID;
			this.m_validatorRequired.Visible = this.IsRequiredField && !this.m_timeOnly;
			this.m_validatorRequired.EnableClientScript = this.IsRequiredField && !this.m_timeOnly;
			this.Controls.Add(this.m_validatorRequired);
			this.m_dateTextBox.TextChanged += this.ChangesByUser;
			this.m_hoursDropDown.SelectedIndexChanged += this.ChangesByUser;
			this.m_minutesDropDown.SelectedIndexChanged += this.ChangesByUser;
		}

		// Token: 0x0601594B RID: 88395 RVA: 0x00847805 File Offset: 0x00845A05
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			this.EnsureChildControls();
			this.m_dateTextBox.Focus();
		}

		// Token: 0x0601594C RID: 88396 RVA: 0x00847818 File Offset: 0x00845A18
		private void EnsureErrorStrings()
		{
			this.EnsureDateOptions();
			DateTime minDate = this.MinDate;
			DateTime maxDate = this.MaxDate;
			SPSharedDateUtils.ComputeMinMaxDateTime(ref minDate, ref maxDate, this.Calendar);
			this.MinDate = minDate;
			this.MaxDate = maxDate;
			this.m_minDateString = SPSharedDateUtils.ComputeDateRangeString(this.m_dateOptions, this.MinDate);
			this.m_maxDateString = SPSharedDateUtils.ComputeDateRangeString(this.m_dateOptions, this.MaxDate);
		}

		// Token: 0x0400DECB RID: 57035
		private static readonly object EventDateChanged = new object();

		// Token: 0x0400DECC RID: 57036
		private bool m_bChangesByUserProccessed;

		// Token: 0x0400DECD RID: 57037
		private DateOptions m_dateOptions;

		// Token: 0x0400DECE RID: 57038
		private SPTimeZone m_timeZone;

		// Token: 0x0400DECF RID: 57039
		private TimeSpan m_timespan;

		// Token: 0x0400DED0 RID: 57040
		private bool m_bTimeSpanInit;

		// Token: 0x0400DED1 RID: 57041
		private bool m_bHasSelectedDate;

		// Token: 0x0400DED2 RID: 57042
		private bool m_bUseTimeZoneAdjustment;

		// Token: 0x0400DED3 RID: 57043
		private GregorianCalendar defaultCalendar = new GregorianCalendar();

		// Token: 0x0400DED4 RID: 57044
		private string m_calendarImageUrl = "/" + SPUtility.ContextLayoutsFolder + DateTimeControl.CalendarGifPath;

		// Token: 0x0400DED5 RID: 57045
		private string m_urlDatePickerFrame = "/" + SPUtility.ContextLayoutsFolder + "/iframe.aspx";

		// Token: 0x0400DED6 RID: 57046
		private string m_urlDatePickerJavaScript = "/" + SPUtility.ContextLayoutsFolder + "/datepicker.js";

		// Token: 0x0400DED7 RID: 57047
		private uint m_langId = (uint)Thread.CurrentThread.CurrentUICulture.LCID;

		// Token: 0x0400DED8 RID: 57048
		private string m_labelText_format = SPResource.GetString("EnterDateFormat", new object[0]);

		// Token: 0x0400DED9 RID: 57049
		private string m_datepickerFrameID = "DatePickerFrame";

		// Token: 0x0400DEDA RID: 57050
		private string m_datepickerImageID = "DatePickerImage";

		// Token: 0x0400DEDB RID: 57051
		private BrowserType m_currentBrowser = BrowserType.Type3;

		// Token: 0x0400DEDC RID: 57052
		private string m_errorMessage_validatorRequired = SPResource.GetString("MissingRequiredField", new object[0]);

		// Token: 0x0400DEDD RID: 57053
		private string m_errorMessage_validatorRange = SPResource.GetString("ErrorMessageValidatorRange", new object[0]);

		// Token: 0x0400DEDE RID: 57054
		private string m_calendariconAltText = SPResource.GetString("CalendariconAltText", new object[0]);

		// Token: 0x0400DEDF RID: 57055
		private string m_calendargreyiconAltText = SPResource.GetString("CalendarGreyiconAltText", new object[0]);

		// Token: 0x0400DEE0 RID: 57056
		private string m_dateTextBoxLabel = SPResource.GetString("DateLabel", new object[0]);

		// Token: 0x0400DEE1 RID: 57057
		private string m_hoursDropDownLabel = SPResource.GetString("HoursLabel", new object[0]);

		// Token: 0x0400DEE2 RID: 57058
		private string m_minutesDropDownLabel = SPResource.GetString("MinutesLabel", new object[0]);

		// Token: 0x0400DEE3 RID: 57059
		private string m_PageDirection = SPResource.GetString("DirectionDirValue", new object[0]);

		// Token: 0x0400DEE4 RID: 57060
		private string m_ToolTip;

		// Token: 0x0400DEE5 RID: 57061
		private TextBox m_dateTextBox;

		// Token: 0x0400DEE6 RID: 57062
		private DropDownList m_hoursDropDown;

		// Token: 0x0400DEE7 RID: 57063
		private DropDownList m_minutesDropDown;

		// Token: 0x0400DEE8 RID: 57064
		private TextBox m_secsTextBox;

		// Token: 0x0400DEE9 RID: 57065
		private TextBox m_msecsTextBox;

		// Token: 0x0400DEEA RID: 57066
		protected RequiredFieldValidator m_validatorRequired;

		// Token: 0x0400DEEB RID: 57067
		private string m_cssClassDescription = "ms-formdescription";

		// Token: 0x0400DEEC RID: 57068
		private string m_cssClassTextBox = "ms-input";

		// Token: 0x0400DEED RID: 57069
		private string[] m_minutes = new string[]
		{
			"00", "05", "10", "15", "20", "25", "30", "35", "40", "45",
			"50", "55"
		};

		// Token: 0x0400DEEE RID: 57070
		private string[] m_minutesExt = new string[]
		{
			"00", "05", "10", "15", "20", "25", "30", "35", "40", "45",
			"50", "55", ""
		};

		// Token: 0x0400DEEF RID: 57071
		private DateTime m_selectedDate = DateTime.MinValue;

		// Token: 0x0400DEF0 RID: 57072
		private DateTime m_minDate = DateTime.MinValue;

		// Token: 0x0400DEF1 RID: 57073
		private DateTime m_maxDate = DateTime.MaxValue;

		// Token: 0x0400DEF2 RID: 57074
		private bool m_hoursMode24;

		// Token: 0x0400DEF3 RID: 57075
		private bool? m_bnullInitHoursMode24;

		// Token: 0x0400DEF4 RID: 57076
		private bool? m_bnullHonorSecsMSecs;

		// Token: 0x0400DEF5 RID: 57077
		private bool m_requiredField;

		// Token: 0x0400DEF6 RID: 57078
		private bool m_dateOnly;

		// Token: 0x0400DEF7 RID: 57079
		private bool m_enabled = true;

		// Token: 0x0400DEF8 RID: 57080
		private bool m_timeOnly;

		// Token: 0x0400DEF9 RID: 57081
		private int m_localeId = -1;

		// Token: 0x0400DEFA RID: 57082
		private int m_firstDayOfWeek = -1;

		// Token: 0x0400DEFB RID: 57083
		private short m_firstWeekOfYear;

		// Token: 0x0400DEFC RID: 57084
		private string m_workWeek = "0111110";

		// Token: 0x0400DEFD RID: 57085
		private int m_timeZoneID = -1;

		// Token: 0x0400DEFE RID: 57086
		private SPCalendarType m_calendar = SPCalendarType.Gregorian;

		// Token: 0x0400DEFF RID: 57087
		private int m_hijriAdjustment;

		// Token: 0x0400DF00 RID: 57088
		private bool m_bDateValid = true;

		// Token: 0x0400DF01 RID: 57089
		private bool m_bShowWeekNumber;

		// Token: 0x0400DF02 RID: 57090
		private short m_tabIndex = -1;

		// Token: 0x0400DF03 RID: 57091
		private string m_minDateString;

		// Token: 0x0400DF04 RID: 57092
		private string m_maxDateString;

		// Token: 0x0400DF05 RID: 57093
		private bool autoPostBack;

		// Token: 0x0400DF06 RID: 57094
		private bool requireInput;

		// Token: 0x0400DF07 RID: 57095
		private string onValueChangeClientScript;

		// Token: 0x0400DF08 RID: 57096
		private int m_minJDay;

		// Token: 0x0400DF09 RID: 57097
		private int m_maxJDay;

		// Token: 0x0400DF0A RID: 57098
		private bool m_fIsValid = true;

		// Token: 0x0400DF0B RID: 57099
		private string m_errorMessage;
	}
}
