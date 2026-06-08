using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002262 RID: 8802
	[DefaultProperty("SelectedDate")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPDatePickerControl : Control
	{
		// Token: 0x1700664C RID: 26188
		// (get) Token: 0x060158B2 RID: 88242 RVA: 0x008452D1 File Offset: 0x008434D1
		private string _strCssFileName
		{
			get
			{
				return "datepickerv4.css";
			}
		}

		// Token: 0x1700664D RID: 26189
		// (get) Token: 0x060158B3 RID: 88243 RVA: 0x008452D8 File Offset: 0x008434D8
		// (set) Token: 0x060158B4 RID: 88244 RVA: 0x008452E0 File Offset: 0x008434E0
		[Bindable(true)]
		[DefaultValue("true")]
		[Description("Valid values:true, false")]
		[Category("Data")]
		public bool DateOnly
		{
			get
			{
				return this._dateOnly;
			}
			set
			{
				this._dateOnly = value;
			}
		}

		// Token: 0x1700664E RID: 26190
		// (get) Token: 0x060158B5 RID: 88245 RVA: 0x008452EC File Offset: 0x008434EC
		// (set) Token: 0x060158B6 RID: 88246 RVA: 0x00845319 File Offset: 0x00843519
		[Description(" Use short format of DateTime")]
		[Bindable(true)]
		[Category("Data")]
		[DefaultValue("")]
		public string SelectedDate
		{
			get
			{
				object obj = this.ViewState["SelectedDate"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["SelectedDate"] = value;
			}
		}

		// Token: 0x1700664F RID: 26191
		// (get) Token: 0x060158B7 RID: 88247 RVA: 0x0084532C File Offset: 0x0084352C
		// (set) Token: 0x060158B8 RID: 88248 RVA: 0x00845334 File Offset: 0x00843534
		[Category("Data")]
		[Bindable(true)]
		[DefaultValue("")]
		public string DateFormat
		{
			get
			{
				return this._dateFormat;
			}
			set
			{
				this._dateFormat = value;
			}
		}

		// Token: 0x17006650 RID: 26192
		// (get) Token: 0x060158B9 RID: 88249 RVA: 0x0084533D File Offset: 0x0084353D
		// (set) Token: 0x060158BA RID: 88250 RVA: 0x00845345 File Offset: 0x00843545
		[Bindable(true)]
		[DefaultValue(1033)]
		[Category("Data")]
		public int LocaleId
		{
			get
			{
				return this._lcid;
			}
			set
			{
				this._lcid = value;
			}
		}

		// Token: 0x17006651 RID: 26193
		// (get) Token: 0x060158BB RID: 88251 RVA: 0x0084534E File Offset: 0x0084354E
		// (set) Token: 0x060158BC RID: 88252 RVA: 0x00845356 File Offset: 0x00843556
		public int LangId
		{
			get
			{
				return this._langid;
			}
			set
			{
				this._langid = value;
			}
		}

		// Token: 0x17006652 RID: 26194
		// (get) Token: 0x060158BD RID: 88253 RVA: 0x0084535F File Offset: 0x0084355F
		// (set) Token: 0x060158BE RID: 88254 RVA: 0x00845367 File Offset: 0x00843567
		[Description("Difference between UTC and local time")]
		[Bindable(true)]
		[Category("Data")]
		public TimeSpan TimeZone
		{
			get
			{
				return this._timezone;
			}
			set
			{
				this._timezone = value;
			}
		}

		// Token: 0x17006653 RID: 26195
		// (get) Token: 0x060158BF RID: 88255 RVA: 0x00845370 File Offset: 0x00843570
		// (set) Token: 0x060158C0 RID: 88256 RVA: 0x00845378 File Offset: 0x00843578
		[DefaultValue("1")]
		[Bindable(true)]
		[Category("Data")]
		public SPCalendarType Calendar
		{
			get
			{
				return this._calendar;
			}
			set
			{
				this._calendar = value;
			}
		}

		// Token: 0x17006654 RID: 26196
		// (get) Token: 0x060158C1 RID: 88257 RVA: 0x00845381 File Offset: 0x00843581
		// (set) Token: 0x060158C2 RID: 88258 RVA: 0x00845389 File Offset: 0x00843589
		[DefaultValue("0111110")]
		[Category("Data")]
		[Bindable(true)]
		public string WorkWeek
		{
			get
			{
				return this._ww;
			}
			set
			{
				if (SPUtility.IsValidStringInput("[01]{7}", value))
				{
					this._ww = value;
				}
			}
		}

		// Token: 0x17006655 RID: 26197
		// (get) Token: 0x060158C3 RID: 88259 RVA: 0x0084539F File Offset: 0x0084359F
		// (set) Token: 0x060158C4 RID: 88260 RVA: 0x008453A7 File Offset: 0x008435A7
		[Category("Data")]
		[Description("Valid values: from 0 to 6.")]
		[DefaultValue("0")]
		[Bindable(true)]
		public int FirstDayOfWeek
		{
			get
			{
				return this._fdow;
			}
			set
			{
				if (value >= 0 && value < 7)
				{
					this._fdow = value;
				}
			}
		}

		// Token: 0x17006656 RID: 26198
		// (get) Token: 0x060158C5 RID: 88261 RVA: 0x008453B8 File Offset: 0x008435B8
		// (set) Token: 0x060158C6 RID: 88262 RVA: 0x008453C0 File Offset: 0x008435C0
		[DefaultValue("0")]
		[Bindable(true)]
		[Category("Data")]
		[Description("Valid values: from -3 to 3.")]
		public int HijriAdjustment
		{
			get
			{
				return this._hj;
			}
			set
			{
				if (value > -3 && value < 3)
				{
					this._hj = value;
				}
			}
		}

		// Token: 0x17006657 RID: 26199
		// (get) Token: 0x060158C7 RID: 88263 RVA: 0x008453D2 File Offset: 0x008435D2
		// (set) Token: 0x060158C8 RID: 88264 RVA: 0x008453DA File Offset: 0x008435DA
		[Bindable(true)]
		[Description("Valid values: from 0 to 2.")]
		[Category("Data")]
		[DefaultValue("0")]
		public short FirstWeekOfYear
		{
			get
			{
				return this._firstWeekOfYear;
			}
			set
			{
				if (value > -1 && value < 3)
				{
					this._firstWeekOfYear = value;
				}
			}
		}

		// Token: 0x17006658 RID: 26200
		// (get) Token: 0x060158C9 RID: 88265 RVA: 0x008453EB File Offset: 0x008435EB
		// (set) Token: 0x060158CA RID: 88266 RVA: 0x008453FE File Offset: 0x008435FE
		[Bindable(true)]
		[Category("Visibility")]
		[DefaultValue(true)]
		public bool ShowNotThisMonthDays
		{
			get
			{
				this.InitDatePicker();
				return this._datePicker.ShowNotThisMonthDays;
			}
			set
			{
				this.InitDatePicker();
				this._datePicker.ShowNotThisMonthDays = value;
			}
		}

		// Token: 0x17006659 RID: 26201
		// (get) Token: 0x060158CB RID: 88267 RVA: 0x00845412 File Offset: 0x00843612
		// (set) Token: 0x060158CC RID: 88268 RVA: 0x00845425 File Offset: 0x00843625
		[DefaultValue(true)]
		[Bindable(true)]
		[Category("Visibility")]
		public bool ShowFooter
		{
			get
			{
				this.InitDatePicker();
				return this._datePicker.ShowFooter;
			}
			set
			{
				this.InitDatePicker();
				this._datePicker.ShowFooter = value;
			}
		}

		// Token: 0x1700665A RID: 26202
		// (get) Token: 0x060158CD RID: 88269 RVA: 0x00845439 File Offset: 0x00843639
		// (set) Token: 0x060158CE RID: 88270 RVA: 0x0084544C File Offset: 0x0084364C
		[DefaultValue(false)]
		[Category("Visibility")]
		[Bindable(true)]
		public bool ShowWeekNumber
		{
			get
			{
				this.InitDatePicker();
				return this._datePicker.ShowWeekNumber;
			}
			set
			{
				this.InitDatePicker();
				this._datePicker.ShowWeekNumber = value;
			}
		}

		// Token: 0x1700665B RID: 26203
		// (get) Token: 0x060158CF RID: 88271 RVA: 0x00845460 File Offset: 0x00843660
		// (set) Token: 0x060158D0 RID: 88272 RVA: 0x00845473 File Offset: 0x00843673
		[Category("Visibility")]
		[DefaultValue(true)]
		[Bindable(true)]
		public bool ShowNextPrevNavigation
		{
			get
			{
				this.InitDatePicker();
				return this._datePicker.ShowNextPrevNavigation;
			}
			set
			{
				this.InitDatePicker();
				this._datePicker.ShowNextPrevNavigation = value;
			}
		}

		// Token: 0x1700665C RID: 26204
		// (get) Token: 0x060158D1 RID: 88273 RVA: 0x00845487 File Offset: 0x00843687
		// (set) Token: 0x060158D2 RID: 88274 RVA: 0x0084549A File Offset: 0x0084369A
		[Bindable(true)]
		[Category("Picker")]
		[DefaultValue(-1)]
		[Description("Value betweeen -12 and 0")]
		public int StartOffset
		{
			get
			{
				this.InitDatePicker();
				return this._datePicker.StartMonthOffset;
			}
			set
			{
				this.InitDatePicker();
				if (value > -13 && value <= 0)
				{
					this._datePicker.StartMonthOffset = value;
				}
			}
		}

		// Token: 0x1700665D RID: 26205
		// (get) Token: 0x060158D3 RID: 88275 RVA: 0x008454B7 File Offset: 0x008436B7
		// (set) Token: 0x060158D4 RID: 88276 RVA: 0x008454CA File Offset: 0x008436CA
		[Description("Value betweeen 0 and 12")]
		[DefaultValue(3)]
		[Category("Picker")]
		[Bindable(true)]
		public int EndOffset
		{
			get
			{
				this.InitDatePicker();
				return this._datePicker.EndMonthOffset;
			}
			set
			{
				this.InitDatePicker();
				if (value >= 0 && value < 13)
				{
					this._datePicker.EndMonthOffset = value;
				}
			}
		}

		// Token: 0x1700665E RID: 26206
		// (get) Token: 0x060158D5 RID: 88277 RVA: 0x008454E7 File Offset: 0x008436E7
		// (set) Token: 0x060158D6 RID: 88278 RVA: 0x008454EF File Offset: 0x008436EF
		[Bindable(true)]
		[DefaultValue(-1)]
		[Category("Picker")]
		[Description("")]
		public int TwoDigitYearMax
		{
			get
			{
				return this._tdym;
			}
			set
			{
				if (value >= 0)
				{
					this._tdym = value;
				}
			}
		}

		// Token: 0x1700665F RID: 26207
		// (get) Token: 0x060158D7 RID: 88279 RVA: 0x008454FC File Offset: 0x008436FC
		// (set) Token: 0x060158D8 RID: 88280 RVA: 0x00845549 File Offset: 0x00843749
		[Category("Picker")]
		[DefaultValue(0)]
		[Bindable(true)]
		[Description("Full or web relative path to images location. ")]
		public Uri ImageUrl
		{
			get
			{
				if (!(this._imageDirName == null) && !string.IsNullOrEmpty(this._imageDirName.ToString()))
				{
					return this._imageDirName;
				}
				return new Uri("/" + SPUtility.ContextLayoutsFolder + "/images/");
			}
			set
			{
				this._imageDirName = value;
			}
		}

		// Token: 0x17006660 RID: 26208
		// (get) Token: 0x060158D9 RID: 88281 RVA: 0x00845552 File Offset: 0x00843752
		// (set) Token: 0x060158DA RID: 88282 RVA: 0x0084555F File Offset: 0x0084375F
		[Bindable(true)]
		[Category("Picker")]
		[Description("Name of javascipt function used as onClick event handler. ")]
		[DefaultValue("")]
		public string OnClickScriptHandler
		{
			get
			{
				return this._datePicker.OnClickScriptHandler;
			}
			set
			{
				this._datePicker.OnClickScriptHandler = value;
			}
		}

		// Token: 0x17006661 RID: 26209
		// (get) Token: 0x060158DB RID: 88283 RVA: 0x0084556D File Offset: 0x0084376D
		// (set) Token: 0x060158DC RID: 88284 RVA: 0x00845580 File Offset: 0x00843780
		public int MinJDay
		{
			get
			{
				this.InitDatePicker();
				return this._datePicker.MinJDay;
			}
			set
			{
				this.InitDatePicker();
				this._datePicker.MinJDay = value;
			}
		}

		// Token: 0x17006662 RID: 26210
		// (get) Token: 0x060158DD RID: 88285 RVA: 0x00845594 File Offset: 0x00843794
		// (set) Token: 0x060158DE RID: 88286 RVA: 0x008455A7 File Offset: 0x008437A7
		public int MaxJDay
		{
			get
			{
				this.InitDatePicker();
				return this._datePicker.MaxJDay;
			}
			set
			{
				this.InitDatePicker();
				this._datePicker.MaxJDay = value;
			}
		}

		// Token: 0x17006663 RID: 26211
		// (get) Token: 0x060158DF RID: 88287 RVA: 0x008455BB File Offset: 0x008437BB
		// (set) Token: 0x060158E0 RID: 88288 RVA: 0x008455CE File Offset: 0x008437CE
		[DefaultValue(false)]
		public bool Time24
		{
			get
			{
				this.InitDatePicker();
				return this._datePicker.Time24;
			}
			set
			{
				this.InitDatePicker();
				this._datePicker.Time24 = value;
			}
		}

		// Token: 0x060158E1 RID: 88289 RVA: 0x008455E2 File Offset: 0x008437E2
		protected virtual void InitDatePicker()
		{
			if (this._datePicker == null)
			{
				this._datePicker = new DatePicker(this);
			}
		}

		// Token: 0x060158E2 RID: 88290 RVA: 0x008455F8 File Offset: 0x008437F8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				CssRegistration.Register(this, this._strCssFileName);
			}
		}

		// Token: 0x060158E3 RID: 88291 RVA: 0x00845614 File Offset: 0x00843814
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.InitDatePicker();
			this._datePicker.PreRender();
			base.OnPreRender(e);
		}

		// Token: 0x060158E4 RID: 88292 RVA: 0x00845630 File Offset: 0x00843830
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			SPContext spcontext = null;
			try
			{
				spcontext = SPContext.Current;
			}
			catch
			{
			}
			this._dateOptions = new DateOptions(this._lcid.ToString(CultureInfo.InvariantCulture), this._calendar, this._ww, this._fdow.ToString(CultureInfo.InvariantCulture), this._hj.ToString(CultureInfo.InvariantCulture), (this._timezone != TimeSpan.MinValue) ? this._timezone.ToString() : null, (this._tdym == -1) ? null : this._tdym.ToString(CultureInfo.InvariantCulture), this.DateFormat == "iso", this.SelectedDate);
			this.InitDatePicker();
			this._datePicker.DateTimeOptions = this._dateOptions;
			this._datePicker.LangId = this.LangId;
			this._datePicker.DateOnly = this.DateOnly;
			if (!this.DateOnly)
			{
				SPWeb web = SPContext.Current.Web;
				if (web != null)
				{
					this._datePicker.DateTime = SPFieldDateTime.GetFieldValueInternal(web, this.SelectedDate, SPDateFormat.DateTime, false);
				}
			}
			if (spcontext != null && spcontext.IsDesignTime)
			{
				CssLink.RenderSingleCssLinkFromCssRef(output, null, this._strCssFileName, true);
			}
			this._datePicker.ImageDirName = ((this._imageDirName == null || string.IsNullOrEmpty(this._imageDirName.ToString())) ? ("/" + SPUtility.ContextLayoutsFolder + "/images/") : this._imageDirName.ToString());
			this._datePicker.FirstWeekOfYear = this._firstWeekOfYear;
			StringBuilder stringBuilder = new StringBuilder();
			this._datePicker.RenderAsHtml(stringBuilder);
			output.Write(stringBuilder.ToString());
		}

		// Token: 0x0400DEB4 RID: 57012
		protected DateOptions _dateOptions;

		// Token: 0x0400DEB5 RID: 57013
		internal DatePicker _datePicker;

		// Token: 0x0400DEB6 RID: 57014
		private int _lcid = 1033;

		// Token: 0x0400DEB7 RID: 57015
		private TimeSpan _timezone = TimeSpan.MinValue;

		// Token: 0x0400DEB8 RID: 57016
		private SPCalendarType _calendar = SPCalendarType.Gregorian;

		// Token: 0x0400DEB9 RID: 57017
		private string _ww = "0111110";

		// Token: 0x0400DEBA RID: 57018
		private int _fdow;

		// Token: 0x0400DEBB RID: 57019
		private int _hj;

		// Token: 0x0400DEBC RID: 57020
		private short _firstWeekOfYear;

		// Token: 0x0400DEBD RID: 57021
		private int _tdym = -1;

		// Token: 0x0400DEBE RID: 57022
		private string _dateFormat;

		// Token: 0x0400DEBF RID: 57023
		private Uri _imageDirName;

		// Token: 0x0400DEC0 RID: 57024
		private int _langid = Thread.CurrentThread.CurrentUICulture.LCID;

		// Token: 0x0400DEC1 RID: 57025
		private bool _dateOnly = true;
	}
}
