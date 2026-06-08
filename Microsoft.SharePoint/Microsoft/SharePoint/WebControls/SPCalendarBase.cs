using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D2F RID: 3375
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public abstract class SPCalendarBase : DataBoundControl, IDesignTimeHtmlProvider
	{
		// Token: 0x17002B16 RID: 11030
		// (get) Token: 0x06008FC9 RID: 36809 RVA: 0x003E60A3 File Offset: 0x003E42A3
		protected IList MultiDaysItemList
		{
			get
			{
				return this.MultiDaysItems;
			}
		}

		// Token: 0x17002B17 RID: 11031
		// (get) Token: 0x06008FCA RID: 36810 RVA: 0x003E60AB File Offset: 0x003E42AB
		protected IList AllDayItemList
		{
			get
			{
				return this.AllDayItems;
			}
		}

		// Token: 0x17002B18 RID: 11032
		// (get) Token: 0x06008FCB RID: 36811 RVA: 0x003E60B3 File Offset: 0x003E42B3
		protected IList DayItemList
		{
			get
			{
				return this.DayItems;
			}
		}

		// Token: 0x06008FCC RID: 36812 RVA: 0x003E60BC File Offset: 0x003E42BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (SPKillSwitch.IsActivated(new Guid("656D365D-BD65-48D6-8A1F-E710D92EECA3"), "11/07/2015", "Remove reference to an unnecessary and non-existent old css file") || !SPUtility.IsCompatibilityLevel15Up)
			{
				SPContext spcontext = SPContext.Current;
				if (spcontext != null)
				{
					CssRegistration.Register(this, "calendar.css");
				}
			}
		}

		// Token: 0x06008FCD RID: 36813 RVA: 0x003E6108 File Offset: 0x003E4308
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			this.EnsureChildControls();
			if ((SPKillSwitch.IsActivated(new Guid("656D365D-BD65-48D6-8A1F-E710D92EECA3"), "11/07/2015", "Remove reference to an unnecessary and non-existent old css file") || !SPUtility.IsCompatibilityLevel15Up) && SPContext.Current != null && SPContext.Current.IsDesignTime)
			{
				SPWeb web = SPContext.Current.Web;
				if (web != null)
				{
					CssLink.RenderSingleCssLinkFromCssRef(output, web, "calendar.css", true);
				}
			}
			if (this.DownLevelRendering)
			{
				StringBuilder stringBuilder = new StringBuilder();
				output.Write(this.BuildHtmlForDownlLevelBrowsers(stringBuilder));
				return;
			}
			this.RenderCalendar(output);
		}

		// Token: 0x06008FCE RID: 36814 RVA: 0x003E6190 File Offset: 0x003E4390
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetDesignTimeHtml()
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			if (SPKillSwitch.IsActivated(new Guid("656D365D-BD65-48D6-8A1F-E710D92EECA3"), "11/07/2015", "Remove reference to an unnecessary and non-existent old css file") || !SPUtility.IsCompatibilityLevel15Up)
			{
				CssLink.RenderSingleCssLinkFromCssRef(htmlTextWriter, null, "calendar.css", true);
			}
			this.Render(htmlTextWriter);
			return stringWriter.ToString();
		}

		// Token: 0x06008FCF RID: 36815
		protected abstract void RenderCalendar(HtmlTextWriter output);

		// Token: 0x17002B19 RID: 11033
		// (get) Token: 0x06008FD0 RID: 36816 RVA: 0x003E61EB File Offset: 0x003E43EB
		// (set) Token: 0x06008FD1 RID: 36817 RVA: 0x003E61F3 File Offset: 0x003E43F3
		[TemplateContainer(typeof(SPCalendarItemContainer))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public virtual ITemplate ItemTemplate
		{
			get
			{
				return this.m_ItemTemplate;
			}
			set
			{
				this.m_ItemTemplate = value;
			}
		}

		// Token: 0x17002B1A RID: 11034
		// (get) Token: 0x06008FD2 RID: 36818 RVA: 0x003E61FC File Offset: 0x003E43FC
		// (set) Token: 0x06008FD3 RID: 36819 RVA: 0x003E6204 File Offset: 0x003E4404
		[Description("Name for custom ItemTemplate.")]
		[DefaultValue("CalendarViewItemTemplate")]
		[Category("Data")]
		[Bindable(true)]
		public string ItemTemplateName
		{
			get
			{
				return this.m_ItemTemplateName;
			}
			set
			{
				this.m_ItemTemplateName = value;
			}
		}

		// Token: 0x17002B1B RID: 11035
		// (get) Token: 0x06008FD4 RID: 36820 RVA: 0x003E620D File Offset: 0x003E440D
		// (set) Token: 0x06008FD5 RID: 36821 RVA: 0x003E6215 File Offset: 0x003E4415
		[TemplateContainer(typeof(SPCalendarItemContainer))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public virtual ITemplate ItemAllDayTemplate
		{
			get
			{
				return this.m_ItemAllDayTemplate;
			}
			set
			{
				this.m_ItemAllDayTemplate = value;
			}
		}

		// Token: 0x17002B1C RID: 11036
		// (get) Token: 0x06008FD6 RID: 36822 RVA: 0x003E621E File Offset: 0x003E441E
		// (set) Token: 0x06008FD7 RID: 36823 RVA: 0x003E6226 File Offset: 0x003E4426
		[Category("Data")]
		[DefaultValue("CalendarViewItemTemplate")]
		[Bindable(true)]
		[Description("Name for custom AllDay ItemTemplate.")]
		public string ItemAllDayTemplateName
		{
			get
			{
				return this.m_ItemAllDayTemplateName;
			}
			set
			{
				this.m_ItemAllDayTemplateName = value;
			}
		}

		// Token: 0x17002B1D RID: 11037
		// (get) Token: 0x06008FD8 RID: 36824 RVA: 0x003E622F File Offset: 0x003E442F
		// (set) Token: 0x06008FD9 RID: 36825 RVA: 0x003E6237 File Offset: 0x003E4437
		[TemplateContainer(typeof(SPCalendarItemContainer))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public virtual ITemplate ItemMultiDayTemplate
		{
			get
			{
				return this.m_ItemMultiDayTemplate;
			}
			set
			{
				this.m_ItemMultiDayTemplate = value;
			}
		}

		// Token: 0x17002B1E RID: 11038
		// (get) Token: 0x06008FDA RID: 36826 RVA: 0x003E6240 File Offset: 0x003E4440
		// (set) Token: 0x06008FDB RID: 36827 RVA: 0x003E6248 File Offset: 0x003E4448
		[DefaultValue("CalendarViewItemTemplate")]
		[Bindable(true)]
		[Category("Data")]
		[Description("Name for custom MultiDay ItemTemplate.")]
		public string ItemMultiDayTemplateName
		{
			get
			{
				return this.m_ItemMultiDayTemplateName;
			}
			set
			{
				this.m_ItemMultiDayTemplateName = value;
			}
		}

		// Token: 0x17002B1F RID: 11039
		// (get) Token: 0x06008FDC RID: 36828 RVA: 0x003E6251 File Offset: 0x003E4451
		// (set) Token: 0x06008FDD RID: 36829 RVA: 0x003E6259 File Offset: 0x003E4459
		[Description("Name for custom Display Form Name.")]
		[Bindable(true)]
		[DefaultValue("DispForm.aspx")]
		[Category("Data")]
		public string NewItemFormUrl
		{
			get
			{
				return this.m_newFormUrl;
			}
			set
			{
				this.m_newFormUrl = value;
			}
		}

		// Token: 0x17002B20 RID: 11040
		// (get) Token: 0x06008FDE RID: 36830 RVA: 0x003E6262 File Offset: 0x003E4462
		// (set) Token: 0x06008FDF RID: 36831 RVA: 0x003E626A File Offset: 0x003E446A
		[DefaultValue("DispForm.aspx")]
		[Description("Name for custom Display Form Name.")]
		[Category("Data")]
		[Bindable(true)]
		public string EditItemFormUrl
		{
			get
			{
				return this.m_editFormUrl;
			}
			set
			{
				this.m_editFormUrl = value;
			}
		}

		// Token: 0x17002B21 RID: 11041
		// (get) Token: 0x06008FE0 RID: 36832 RVA: 0x003E6273 File Offset: 0x003E4473
		// (set) Token: 0x06008FE1 RID: 36833 RVA: 0x003E627B File Offset: 0x003E447B
		[DefaultValue("DispForm.aspx")]
		[Bindable(true)]
		[Category("Data")]
		[Description("Name for custom Display Form Name.")]
		public string DisplayItemFormUrl
		{
			get
			{
				return this.m_displayFormUrl;
			}
			set
			{
				this.m_displayFormUrl = value;
			}
		}

		// Token: 0x17002B22 RID: 11042
		// (get) Token: 0x06008FE2 RID: 36834 RVA: 0x003E6284 File Offset: 0x003E4484
		// (set) Token: 0x06008FE3 RID: 36835 RVA: 0x003E628C File Offset: 0x003E448C
		[DefaultValue("")]
		[Bindable(true)]
		[Description("Form url for this Calendar.")]
		[Category("Data")]
		public string FormDialogUrl
		{
			get
			{
				return this.m_formDialogUrl;
			}
			set
			{
				this.m_formDialogUrl = value;
			}
		}

		// Token: 0x17002B23 RID: 11043
		// (get) Token: 0x06008FE4 RID: 36836 RVA: 0x003E6295 File Offset: 0x003E4495
		// (set) Token: 0x06008FE5 RID: 36837 RVA: 0x003E629D File Offset: 0x003E449D
		[Description("Force rendering for downlevel browsers.")]
		[Category("Data")]
		[DefaultValue(false)]
		[Bindable(true)]
		public bool DownLevelRendering
		{
			get
			{
				return this.m_DownLevelRendering;
			}
			set
			{
				this.m_DownLevelRendering = value;
			}
		}

		// Token: 0x17002B24 RID: 11044
		// (get) Token: 0x06008FE6 RID: 36838 RVA: 0x003E62A6 File Offset: 0x003E44A6
		// (set) Token: 0x06008FE7 RID: 36839 RVA: 0x003E62AE File Offset: 0x003E44AE
		[Description("View Name as string.")]
		[DefaultValue(null)]
		[Bindable(true)]
		[Category("Data")]
		public string ViewName
		{
			get
			{
				return this.m_viewGuid;
			}
			set
			{
				this.m_viewGuid = value;
			}
		}

		// Token: 0x17002B25 RID: 11045
		// (get) Token: 0x06008FE8 RID: 36840 RVA: 0x003E62B7 File Offset: 0x003E44B7
		// (set) Token: 0x06008FE9 RID: 36841 RVA: 0x003E62BF File Offset: 0x003E44BF
		[Description("Locale ID")]
		[Bindable(true)]
		[Category("Data")]
		[DefaultValue(1033)]
		public int LocaleId
		{
			get
			{
				return this.m_lcid;
			}
			set
			{
				this.m_lcid = value;
				this.m_bLcidInit = true;
			}
		}

		// Token: 0x17002B26 RID: 11046
		// (get) Token: 0x06008FEA RID: 36842 RVA: 0x003E62CF File Offset: 0x003E44CF
		// (set) Token: 0x06008FEB RID: 36843 RVA: 0x003E62D7 File Offset: 0x003E44D7
		[DefaultValue("SPCalendarType.None")]
		[Bindable(true)]
		[Category("Data")]
		[Description("SPCalendarType as string. Default is SPCalendarType.None")]
		public SPCalendarType Calendar
		{
			get
			{
				return this.m_calendar;
			}
			set
			{
				this.m_calendar = value;
				this.m_bCalendarInit = true;
			}
		}

		// Token: 0x17002B27 RID: 11047
		// (get) Token: 0x06008FEC RID: 36844 RVA: 0x003E62E7 File Offset: 0x003E44E7
		// (set) Token: 0x06008FED RID: 36845 RVA: 0x003E62EF File Offset: 0x003E44EF
		[Category("Data")]
		[Bindable(true)]
		[DefaultValue("SPCalendarType.None")]
		[Description("SPCalendarType as string. Default is SPCalendarType.None")]
		public SPCalendarType AlternateCalendar
		{
			get
			{
				return this.m_alternatecalendar;
			}
			set
			{
				this.m_alternatecalendar = value;
				this.m_bAlternateCalendarInit = true;
			}
		}

		// Token: 0x17002B28 RID: 11048
		// (get) Token: 0x06008FEE RID: 36846 RVA: 0x003E62FF File Offset: 0x003E44FF
		// (set) Token: 0x06008FEF RID: 36847 RVA: 0x003E6307 File Offset: 0x003E4507
		[Bindable(true)]
		[Category("Data")]
		[Description("Work week : '0111110'. ")]
		[DefaultValue("0111110")]
		public string WorkWeek
		{
			get
			{
				return this.m_workweek;
			}
			set
			{
				if (SPUtility.IsValidStringInput("[01]{7}", value))
				{
					this.m_workweek = value;
					this.m_bWorkWeekInit = true;
				}
			}
		}

		// Token: 0x17002B29 RID: 11049
		// (get) Token: 0x06008FF0 RID: 36848 RVA: 0x003E6324 File Offset: 0x003E4524
		// (set) Token: 0x06008FF1 RID: 36849 RVA: 0x003E632C File Offset: 0x003E452C
		[DefaultValue(0)]
		[Category("Data")]
		[Description("First day of the week : '0'-'6'. ")]
		[Bindable(true)]
		public int FirstDayOfWeek
		{
			get
			{
				return this.m_firstDayOfWeek;
			}
			set
			{
				if (value >= 0 && value < 7)
				{
					this.m_firstDayOfWeek = value;
					this.m_bFirstDayOfWeekInit = true;
				}
			}
		}

		// Token: 0x17002B2A RID: 11050
		// (get) Token: 0x06008FF2 RID: 36850 RVA: 0x003E6344 File Offset: 0x003E4544
		// (set) Token: 0x06008FF3 RID: 36851 RVA: 0x003E634C File Offset: 0x003E454C
		[Description("String representation for TimeSpan for current TimeZone. ")]
		[Bindable(true)]
		[Category("Data")]
		[DefaultValue(null)]
		public TimeSpan TimeZoneSpan
		{
			get
			{
				return this.m_timeZoneSpan;
			}
			set
			{
				this.m_timeZoneSpan = value;
				this.m_bTimeSpanInit = true;
			}
		}

		// Token: 0x17002B2B RID: 11051
		// (get) Token: 0x06008FF4 RID: 36852 RVA: 0x003E635C File Offset: 0x003E455C
		// (set) Token: 0x06008FF5 RID: 36853 RVA: 0x003E6364 File Offset: 0x003E4564
		[Bindable(true)]
		[DefaultValue(false)]
		[Category("Data")]
		[Description("Indicate what format should be used for time lines. ")]
		public bool Time24
		{
			get
			{
				return this.m_bTime24;
			}
			set
			{
				this.m_bTime24 = value;
				this.m_bTime24Init = true;
			}
		}

		// Token: 0x17002B2C RID: 11052
		// (get) Token: 0x06008FF6 RID: 36854 RVA: 0x003E6374 File Offset: 0x003E4574
		// (set) Token: 0x06008FF7 RID: 36855 RVA: 0x003E637C File Offset: 0x003E457C
		[DefaultValue("8")]
		[Bindable(true)]
		[Category("Data")]
		[Description("Work day start hour :0-23. ")]
		public short WorkDayStartHour
		{
			get
			{
				return this.m_workDayStartHour;
			}
			set
			{
				if (value <= this.m_workDayEndHour && value > -1)
				{
					this.m_workDayStartHour = value;
					this.m_bworkDayStartHourInit = true;
				}
			}
		}

		// Token: 0x17002B2D RID: 11053
		// (get) Token: 0x06008FF8 RID: 36856 RVA: 0x003E6399 File Offset: 0x003E4599
		// (set) Token: 0x06008FF9 RID: 36857 RVA: 0x003E63A1 File Offset: 0x003E45A1
		[Bindable(true)]
		[DefaultValue("17")]
		[Category("Data")]
		[Description("Work day end hour :0-23. ")]
		public short WorkDayEndHour
		{
			get
			{
				return this.m_workDayEndHour;
			}
			set
			{
				if (this.m_workDayStartHour <= value && value < 24)
				{
					this.m_workDayEndHour = value;
					this.m_bworkDayEndHourInit = true;
				}
			}
		}

		// Token: 0x17002B2E RID: 11054
		// (set) Token: 0x06008FFA RID: 36858 RVA: 0x003E63BF File Offset: 0x003E45BF
		[DefaultValue(null)]
		[Bindable(true)]
		[Category("Data")]
		[Description("DateTime as string for rendering point in Local Time, Langauge and Calendar. ")]
		public string SelectedDate
		{
			set
			{
				this.m_strUserSelectedDate = value;
				this.m_bUserSelectedDateInit = true;
			}
		}

		// Token: 0x06008FFB RID: 36859 RVA: 0x003E63CF File Offset: 0x003E45CF
		protected string GetSelectedDate()
		{
			if (!this.m_bUserSelectedDateInit)
			{
				return "";
			}
			return this.m_strUserSelectedDate;
		}

		// Token: 0x17002B2F RID: 11055
		// (get) Token: 0x06008FFC RID: 36860 RVA: 0x003E63E5 File Offset: 0x003E45E5
		// (set) Token: 0x06008FFD RID: 36861 RVA: 0x003E63ED File Offset: 0x003E45ED
		[Category("Data")]
		[DefaultValue("0")]
		[Bindable(true)]
		public int HijriAdjustment
		{
			get
			{
				return this.m_HijriAdjustment;
			}
			set
			{
				this.m_HijriAdjustment = value;
				this.m_bHijriAdjustmentInit = true;
			}
		}

		// Token: 0x06008FFE RID: 36862 RVA: 0x003E6400 File Offset: 0x003E4600
		internal void InitRegionalSettings(SPRegionalSettings settings)
		{
			this.InitRegionalSettings((int)settings.LocaleId, (SPCalendarType)settings.CalendarType, (SPCalendarType)settings.AlternateCalendarType, settings.Time24, (int)settings.AdjustHijriDays, (int)settings.FirstDayOfWeek, settings.WorkDays, settings.WorkDayStartHour, settings.WorkDayEndHour, SPUtility.GetTimeSpanFromTimeZone(settings.TimeZone));
		}

		// Token: 0x06008FFF RID: 36863 RVA: 0x003E6454 File Offset: 0x003E4654
		internal virtual string AjaxTable(DateOptions dateOpt, string newFormUrl)
		{
			return string.Empty;
		}

		// Token: 0x06009000 RID: 36864 RVA: 0x003E645C File Offset: 0x003E465C
		internal void InitRegionalSettings(int localeId, SPCalendarType calType, SPCalendarType alternateCal, bool time24, int hijriAdjustment, int firstDayOfWeek, short workWeekBits, short workDayStartByMinutes, short workDayEndByMinutes, TimeSpan timeZoneSpan)
		{
			this.LocaleId = localeId;
			this.Calendar = calType;
			this.AlternateCalendar = alternateCal;
			this.Time24 = time24;
			this.HijriAdjustment = hijriAdjustment;
			this.WorkDayStartHour = workDayStartByMinutes / 60;
			this.WorkDayEndHour = workDayEndByMinutes / 60;
			this.TimeZoneSpan = timeZoneSpan;
			this.WorkWeek = SPUtility.BitsToString(workWeekBits, 7);
			this.FirstDayOfWeek = firstDayOfWeek;
		}

		// Token: 0x17002B30 RID: 11056
		// (get) Token: 0x06009001 RID: 36865 RVA: 0x003E64C4 File Offset: 0x003E46C4
		// (set) Token: 0x06009002 RID: 36866 RVA: 0x003E64CC File Offset: 0x003E46CC
		[Description("Show All Data.")]
		[Bindable(true)]
		[Category("Data")]
		[DefaultValue(true)]
		public bool ShowAllData
		{
			get
			{
				return this.m_bShowNonMonthData;
			}
			set
			{
				this.m_bShowNonMonthData = value;
			}
		}

		// Token: 0x17002B31 RID: 11057
		// (get) Token: 0x06009003 RID: 36867 RVA: 0x003E64D5 File Offset: 0x003E46D5
		protected IEnumerable EventDataSet
		{
			get
			{
				return this.m_dataSet;
			}
		}

		// Token: 0x17002B32 RID: 11058
		// (get) Token: 0x06009004 RID: 36868 RVA: 0x003E64DD File Offset: 0x003E46DD
		// (set) Token: 0x06009005 RID: 36869 RVA: 0x003E64E5 File Offset: 0x003E46E5
		public string NonWorkDayColor
		{
			get
			{
				return this.m_nonWorkBGColor;
			}
			set
			{
				this.m_nonWorkBGColor = value;
			}
		}

		// Token: 0x17002B33 RID: 11059
		// (get) Token: 0x06009006 RID: 36870 RVA: 0x003E64EE File Offset: 0x003E46EE
		// (set) Token: 0x06009007 RID: 36871 RVA: 0x003E64F6 File Offset: 0x003E46F6
		public string NonCurrentMonthColor
		{
			get
			{
				return this.m_nonMonthBGColor;
			}
			set
			{
				this.m_nonMonthBGColor = value;
			}
		}

		// Token: 0x17002B34 RID: 11060
		// (get) Token: 0x06009008 RID: 36872 RVA: 0x003E64FF File Offset: 0x003E46FF
		// (set) Token: 0x06009009 RID: 36873 RVA: 0x003E6507 File Offset: 0x003E4707
		public string SelectedDayBorderColor
		{
			get
			{
				return this.m_selectedDayBorderColor;
			}
			set
			{
				this.m_selectedDayBorderColor = value;
			}
		}

		// Token: 0x17002B35 RID: 11061
		// (get) Token: 0x0600900A RID: 36874 RVA: 0x003E6510 File Offset: 0x003E4710
		// (set) Token: 0x0600900B RID: 36875 RVA: 0x003E6518 File Offset: 0x003E4718
		public string SelectedDayBorderSize
		{
			get
			{
				return this.m_selectedDayBorderSize;
			}
			set
			{
				this.m_selectedDayBorderSize = value;
			}
		}

		// Token: 0x17002B36 RID: 11062
		// (get) Token: 0x0600900C RID: 36876 RVA: 0x003E6521 File Offset: 0x003E4721
		// (set) Token: 0x0600900D RID: 36877 RVA: 0x003E6529 File Offset: 0x003E4729
		public string CssClassDay
		{
			get
			{
				return this.m_cssClassDay;
			}
			set
			{
				this.m_cssClassDay = value;
			}
		}

		// Token: 0x17002B37 RID: 11063
		// (get) Token: 0x0600900E RID: 36878 RVA: 0x003E6532 File Offset: 0x003E4732
		// (set) Token: 0x0600900F RID: 36879 RVA: 0x003E653A File Offset: 0x003E473A
		public string CssClassSelectedDay
		{
			get
			{
				return this.m_cssClassSelectedDay;
			}
			set
			{
				this.m_cssClassSelectedDay = value;
			}
		}

		// Token: 0x17002B38 RID: 11064
		// (get) Token: 0x06009010 RID: 36880 RVA: 0x003E6543 File Offset: 0x003E4743
		// (set) Token: 0x06009011 RID: 36881 RVA: 0x003E654B File Offset: 0x003E474B
		public string CssClassNonMonthDay
		{
			get
			{
				return this.m_cssClassNonMonthDay;
			}
			set
			{
				this.m_cssClassNonMonthDay = value;
			}
		}

		// Token: 0x17002B39 RID: 11065
		// (get) Token: 0x06009012 RID: 36882 RVA: 0x003E6554 File Offset: 0x003E4754
		// (set) Token: 0x06009013 RID: 36883 RVA: 0x003E655C File Offset: 0x003E475C
		public string CssClassNonWorkDay
		{
			get
			{
				return this.m_cssClassNonWorkDay;
			}
			set
			{
				this.m_cssClassNonWorkDay = value;
			}
		}

		// Token: 0x17002B3A RID: 11066
		// (get) Token: 0x06009014 RID: 36884 RVA: 0x003E6565 File Offset: 0x003E4765
		// (set) Token: 0x06009015 RID: 36885 RVA: 0x003E656D File Offset: 0x003E476D
		public string CssClassNonWorkNonMonthDay
		{
			get
			{
				return this.m_cssClassNonWorkNonMonthDay;
			}
			set
			{
				this.m_cssClassNonWorkNonMonthDay = value;
			}
		}

		// Token: 0x17002B3B RID: 11067
		// (get) Token: 0x06009016 RID: 36886 RVA: 0x003E6576 File Offset: 0x003E4776
		// (set) Token: 0x06009017 RID: 36887 RVA: 0x003E657E File Offset: 0x003E477E
		public string CssClassWeekDayName
		{
			get
			{
				return this.m_cssClassWeekDayName;
			}
			set
			{
				this.m_cssClassWeekDayName = value;
			}
		}

		// Token: 0x17002B3C RID: 11068
		// (get) Token: 0x06009018 RID: 36888 RVA: 0x003E6587 File Offset: 0x003E4787
		// (set) Token: 0x06009019 RID: 36889 RVA: 0x003E658F File Offset: 0x003E478F
		public string CssClassMonthName
		{
			get
			{
				return this.m_cssClassMonthName;
			}
			set
			{
				this.m_cssClassMonthName = value;
			}
		}

		// Token: 0x17002B3D RID: 11069
		// (get) Token: 0x0600901A RID: 36890 RVA: 0x003E6598 File Offset: 0x003E4798
		// (set) Token: 0x0600901B RID: 36891 RVA: 0x003E65A0 File Offset: 0x003E47A0
		public string CssClassPrevNextNavigation
		{
			get
			{
				return this.m_cssClassPrevNextNavigation;
			}
			set
			{
				this.m_cssClassPrevNextNavigation = value;
			}
		}

		// Token: 0x17002B3E RID: 11070
		// (get) Token: 0x0600901C RID: 36892 RVA: 0x003E65A9 File Offset: 0x003E47A9
		public bool IsCalendarRightToLeft
		{
			get
			{
				return this.m_bNeedDirection;
			}
		}

		// Token: 0x0600901D RID: 36893 RVA: 0x003E65B4 File Offset: 0x003E47B4
		protected void InitCalendar()
		{
			if (this.m_bInit)
			{
				return;
			}
			this.InitCalendarSettings();
			if (this.m_DateOptions == null)
			{
				this.m_DateOptions = new DateOptions(this.m_lcid.ToString(), this.m_calendar, this.m_workweek, this.m_firstDayOfWeek.ToString(), this.m_HijriAdjustment.ToString(), this.m_timeZoneSpan.ToString(), this.m_strUserSelectedDate);
			}
			this.m_Today = this.m_DateOptions.Today;
			this.m_SelectedDate = this.m_DateOptions.SelectedDate;
			this.m_FullDayNames = this.m_DateOptions.DayNames;
			this.m_DayNames = this.m_DateOptions.GetShortDayAbbreviation();
			this.m_ShortDayNames = this.m_DateOptions.GetDaysSuperShortAbbreviation();
			this.m_MonthDays = SPIntlCal.DaysInLocalMonth(this.m_DateOptions.CalendarType, ref this.m_SelectedDate, this.m_HijriAdjustment);
			this.m_bNeedDirection = string.Compare(SPResource.GetString("DirectionDirValue", new object[0]), "rtl", StringComparison.OrdinalIgnoreCase) == 0;
			this.m_bInit = true;
		}

		// Token: 0x0600901E RID: 36894 RVA: 0x003E66CC File Offset: 0x003E48CC
		private void InitCalendarSettings()
		{
			Control parentControl = SPUtility.GetParentControl(this, Type.GetType("Microsoft.SharePoint.WebControls.ISPCalendarSettings"));
			if (parentControl == null)
			{
				return;
			}
			if (this.m_viewGuid == null)
			{
				this.m_viewGuid = ((ISPCalendarSettings)parentControl).ViewName;
			}
			if (!this.m_bUserSelectedDateInit)
			{
				this.m_strUserSelectedDate = ((ISPCalendarSettings)parentControl).SelectedDate;
			}
			if (this.m_newFormUrl == null)
			{
				this.m_newFormUrl = ((ISPCalendarSettings)parentControl).NewItemFormUrl;
			}
			if (this.m_editFormUrl == null)
			{
				this.m_editFormUrl = ((ISPCalendarSettings)parentControl).EditItemFormUrl;
			}
			if (this.m_displayFormUrl == null)
			{
				this.m_displayFormUrl = ((ISPCalendarSettings)parentControl).DisplayItemFormUrl;
			}
			if (!this.m_bLcidInit)
			{
				this.m_lcid = ((ISPCalendarSettings)parentControl).LocaleId;
			}
			if (!this.m_bCalendarInit)
			{
				this.m_calendar = ((ISPCalendarSettings)parentControl).CalendarType;
			}
			if (!this.m_bAlternateCalendarInit)
			{
				this.m_alternatecalendar = ((ISPCalendarSettings)parentControl).AlternateCalendarType;
			}
			if (!this.m_bTime24Init)
			{
				this.m_bTime24 = ((ISPCalendarSettings)parentControl).Time24;
			}
			if (!this.m_bFirstDayOfWeekInit)
			{
				this.m_firstDayOfWeek = ((ISPCalendarSettings)parentControl).FirstDayOfWeek;
			}
			if (!this.m_bWorkWeekInit)
			{
				this.m_workweek = ((ISPCalendarSettings)parentControl).WorkWeek;
			}
			if (!this.m_bHijriAdjustmentInit)
			{
				this.m_HijriAdjustment = ((ISPCalendarSettings)parentControl).HijriAdjustment;
			}
			if (!this.m_bTimeSpanInit)
			{
				this.m_timeZoneSpan = ((ISPCalendarSettings)parentControl).TimeZoneSpan;
			}
			if (!this.m_bworkDayStartHourInit)
			{
				this.m_workDayStartHour = ((((ISPCalendarSettings)parentControl).WorkDayStartHour > -1) ? ((ISPCalendarSettings)parentControl).WorkDayStartHour : this.m_workDayStartHour);
			}
			if (!this.m_bworkDayEndHourInit)
			{
				this.m_workDayEndHour = ((ISPCalendarSettings)parentControl).WorkDayEndHour;
			}
			if (this.m_workDayEndHour < this.m_workDayStartHour)
			{
				this.m_workDayEndHour = this.m_workDayStartHour;
			}
		}

		// Token: 0x0600901F RID: 36895 RVA: 0x003E6898 File Offset: 0x003E4A98
		public bool isMultiDayEvent(ISPCalendarItem calItem)
		{
			if (calItem == null)
			{
				return false;
			}
			SimpleDate simpleDate = new SimpleDate(calItem.StartDate.Year, calItem.StartDate.Month, calItem.StartDate.Day);
			SimpleDate simpleDate2 = ((calItem.EndDate.Year == 1) ? simpleDate : new SimpleDate(calItem.EndDate.Year, calItem.EndDate.Month, calItem.EndDate.Day));
			int num = SPIntlCal.LocalToJulianDay((SPCalendarType)calItem.CalendarType, ref simpleDate, this.m_DateOptions.HijriAdjustment);
			int num2 = SPIntlCal.LocalToJulianDay((SPCalendarType)calItem.CalendarType, ref simpleDate2, this.m_DateOptions.HijriAdjustment);
			return 0 < num2 - num - ((this.isSpecialCaseEndDate(calItem) || this.isSpecialMultidayCase(calItem)) ? 1 : 0);
		}

		// Token: 0x06009020 RID: 36896 RVA: 0x003E697C File Offset: 0x003E4B7C
		internal bool isSpecialCaseEndDate(ISPCalendarItem calItem)
		{
			return calItem.EndDate.Hour + calItem.EndDate.Minute == 0 && (calItem.StartDate.Day != calItem.EndDate.Day || calItem.StartDate.Month != calItem.EndDate.Month || calItem.StartDate.Year != calItem.EndDate.Year);
		}

		// Token: 0x06009021 RID: 36897 RVA: 0x003E6A10 File Offset: 0x003E4C10
		internal bool isSpecialMultidayCase(ISPCalendarItem calItem)
		{
			TimeSpan timeSpan = calItem.EndDate.Subtract(calItem.StartDate);
			return calItem.StartDate.Day != calItem.EndDate.Day && timeSpan.TotalMinutes < 1440.0;
		}

		// Token: 0x06009022 RID: 36898 RVA: 0x003E6A64 File Offset: 0x003E4C64
		internal void setCalendarItemProperties(ref TimeSlotItem obj, bool bMultiDayEvent, bool bFirstDay, bool bLastDay)
		{
			ISPCalendarItem ispcalendarItem = obj.CalendarItem.DataItem as ISPCalendarItem;
			if (ispcalendarItem == null)
			{
				return;
			}
			if (bMultiDayEvent)
			{
				string text = "cont";
				if (bFirstDay && !bLastDay)
				{
					text += (this.m_bNeedDirection ? "R" : "L");
				}
				else if (!bFirstDay && bLastDay)
				{
					text += (this.m_bNeedDirection ? "L" : "R");
				}
				else if (bFirstDay && bLastDay)
				{
					text += "B";
				}
				obj.CalendarItem.DivClass = text;
			}
			else if (ispcalendarItem.IsAllDayEvent)
			{
				obj.CalendarItem.DivClass = "contB";
			}
			obj.CalendarItem.DateTimeString = this.m_DateOptions.GetTimeString(this.m_bTime24, ispcalendarItem.StartDate, ispcalendarItem.EndDate, SPResource.GetString("StartDayTime", new object[0]));
			if (bMultiDayEvent)
			{
				if (bFirstDay && !bLastDay)
				{
					obj.CalendarItem.DateTimeString = this.m_DateOptions.GetTimeString(this.m_bTime24, ispcalendarItem.StartDate, ispcalendarItem.EndDate, SPResource.GetString("MultiDayTimeStart", new object[0]));
				}
				if (!bFirstDay && !bLastDay)
				{
					obj.CalendarItem.DateTimeString = this.m_DateOptions.GetTimeString(this.m_bTime24, ispcalendarItem.StartDate, ispcalendarItem.EndDate, SPResource.GetString("MultiDayTimeEnd", new object[0]));
				}
				if (!bFirstDay && !bLastDay)
				{
					obj.CalendarItem.DateTimeString = this.m_DateOptions.GetTimeString(this.m_bTime24, ispcalendarItem.StartDate, ispcalendarItem.EndDate, SPResource.GetString("MultiDayMidTime", new object[0]));
				}
			}
		}

		// Token: 0x06009023 RID: 36899 RVA: 0x003E6C0C File Offset: 0x003E4E0C
		internal void RenderMonthHeader(StringBuilder str)
		{
			string text = null;
			string text2 = null;
			bool flag = true;
			bool flag2 = true;
			try
			{
				text = this.m_DateOptions.GetShortDateString(this.m_DateOptions.AddMonths(this.m_SelectedDate, -1));
			}
			catch (ArgumentException)
			{
				flag = false;
			}
			try
			{
				text2 = this.m_DateOptions.GetShortDateString(this.m_DateOptions.AddMonths(this.m_SelectedDate, 1));
			}
			catch (ArgumentException)
			{
				flag2 = false;
			}
			string text3 = string.Format(" <td class=\"{0}\" style=\"cursor:hand;\" onmouseover=\"HighlightText(this, 'red');\" onmouseout=\"HighlightText(this, '');\" >{1}</td>\r", this.m_styleHeader, flag ? string.Format(" <a class=\"{0}\" TARGET=\"_self\"  onclick=\"{1}\"><B>{2}</B></a>", this.m_styleHeader, string.Format("javascript:MoveToDate('{0}');", SPHttpUtility.EcmaScriptStringLiteralEncode(text)), SPHttpUtility.HtmlEncode(this.m_prevNavHtml)) : "&#160;");
			string text4 = string.Format(" <td class=\"{0}\" style=\"cursor:hand;\" onmouseover=\"HighlightText(this, 'red');\" onmouseout=\"HighlightText(this, '');\" >{1}</td>\r", this.m_styleHeader, flag2 ? string.Format(" <a class=\"{0}\" TARGET=\"_self\"  onclick=\"{1}\"><B>{2}</B></a>", this.m_styleHeader, string.Format("javascript:MoveToDate('{0}');", SPHttpUtility.EcmaScriptStringLiteralEncode(text2)), SPHttpUtility.HtmlEncode(this.m_nextNavHtml)) : "&#160;");
			string monthYearString = this.m_DateOptions.GetMonthYearString(this.m_SelectedDate);
			string text5 = string.Format(this.m_DownLevelRendering ? "<td class=\"{0}\" colspan=\"5\"><span nowrap=\"nowrap\">{1}</span></td>" : " <td class=\"{0}\" colspan=\"6\"><span nowrap=\"nowrap\">{1}</span></td>\r", this.m_styleHeader, monthYearString);
			str.AppendFormat("<tr>\r{0}{1}{2}</tr>\r", text3, text5, text4);
		}

		// Token: 0x06009024 RID: 36900 RVA: 0x003E6D60 File Offset: 0x003E4F60
		protected virtual void AddToItems()
		{
			if (this.m_dataSet == null)
			{
				return;
			}
			this.Controls.Clear();
			foreach (object obj in this.m_dataSet)
			{
				bool flag = false;
				ITemplate template = null;
				SPCalendarBase.ItemType itemType = SPCalendarBase.ItemType.Item;
				if (obj is ISPCalendarItem)
				{
					ISPCalendarItem ispcalendarItem = obj as ISPCalendarItem;
					ispcalendarItem.EndDate.Subtract(ispcalendarItem.StartDate);
					if (this.isMultiDayEvent(ispcalendarItem) && !this.m_DownLevelRendering && this.m_ItemMultiDayTemplate != null)
					{
						template = this.m_ItemMultiDayTemplate;
						flag = true;
						itemType = SPCalendarBase.ItemType.MultiDays;
					}
					else if (ispcalendarItem.IsAllDayEvent && !this.m_DownLevelRendering && this.m_ItemAllDayTemplate != null)
					{
						template = this.m_ItemAllDayTemplate;
						flag = true;
						itemType = SPCalendarBase.ItemType.AllDay;
					}
					else if (!this.m_DownLevelRendering && this.m_ItemTemplate != null)
					{
						template = this.m_ItemTemplate;
						flag = true;
					}
					SPCalendarItemContainer spcalendarItemContainer = new SPCalendarItemContainer(obj);
					this.Controls.Add(spcalendarItemContainer);
					switch (itemType)
					{
					case SPCalendarBase.ItemType.AllDay:
						this.AllDayItems.Add(spcalendarItemContainer);
						break;
					case SPCalendarBase.ItemType.MultiDays:
						this.MultiDaysItems.Add(spcalendarItemContainer);
						break;
					default:
						this.DayItems.Add(spcalendarItemContainer);
						break;
					}
					if (flag && template != null)
					{
						template.InstantiateIn(spcalendarItemContainer);
						spcalendarItemContainer.DataBinding = true;
					}
				}
			}
		}

		// Token: 0x06009025 RID: 36901 RVA: 0x003E6EE0 File Offset: 0x003E50E0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.InitCalendar();
			this.DataMember = this.m_viewGuid;
			if (this.DataSourceID.Length == 0 && this.DataSource == null)
			{
				Control parentControl = SPUtility.GetParentControl(this, Type.GetType("Microsoft.SharePoint.WebControls.SPCalendarView"));
				if (parentControl != null)
				{
					this.DataSource = ((SPCalendarView)parentControl).DataSource;
				}
			}
			DataSourceView dataSourceView;
			if (this.DataSourceID.Length == 0 && this.DataSource != null && this.DataSource is IDataSource)
			{
				IDataSource dataSource = this.DataSource as IDataSource;
				dataSourceView = dataSource.GetView(this.DataMember);
			}
			else
			{
				try
				{
					dataSourceView = this.GetData();
				}
				catch (InvalidOperationException)
				{
					return;
				}
			}
			DataSourceSelectArguments selectArguments = base.SelectArguments;
			if (dataSourceView != null)
			{
				dataSourceView.Select(selectArguments, new DataSourceViewSelectCallback(this.OnDataSourceViewSelectCallback));
			}
			if (!this.m_DownLevelRendering && this.m_ItemTemplate == null)
			{
				try
				{
					this.m_ItemTemplate = SPControlTemplateManager.GetTemplateByName(this.m_ItemTemplateName);
				}
				catch (Exception)
				{
					throw new Exception(string.Format(SPResource.GetString("CannotFindControlTemplate", new object[0]), this.m_ItemTemplateName));
				}
			}
			if (!this.m_DownLevelRendering && this.m_ItemAllDayTemplate == null)
			{
				try
				{
					this.m_ItemAllDayTemplate = SPControlTemplateManager.GetTemplateByName(this.m_ItemAllDayTemplateName);
				}
				catch (Exception)
				{
					throw new Exception(string.Format(SPResource.GetString("CannotFindControlTemplate", new object[0]), this.m_ItemAllDayTemplateName));
				}
			}
			if (!this.m_DownLevelRendering && this.m_ItemMultiDayTemplate == null)
			{
				try
				{
					this.m_ItemMultiDayTemplate = SPControlTemplateManager.GetTemplateByName(this.m_ItemMultiDayTemplateName);
				}
				catch (Exception)
				{
					throw new Exception(string.Format(SPResource.GetString("CannotFindControlTemplate", new object[0]), this.m_ItemMultiDayTemplateName));
				}
			}
			this.AddToItems();
		}

		// Token: 0x06009026 RID: 36902 RVA: 0x003E70AC File Offset: 0x003E52AC
		internal void OnDataSourceViewSelectCallback(IEnumerable data)
		{
			this.m_dataSet = data;
		}

		// Token: 0x06009027 RID: 36903 RVA: 0x003E70B5 File Offset: 0x003E52B5
		protected void OutputCalendarItem(ref StringBuilder str, SPCalendarItemContainer oEvent)
		{
			this.m_writer.Write(str.ToString());
			str.Length = 0;
			oEvent.RenderControl(this.m_writer);
		}

		// Token: 0x06009028 RID: 36904 RVA: 0x003E70E0 File Offset: 0x003E52E0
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
				catch (Exception)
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
			catch (Exception)
			{
				this.m_endDate.Year = -1;
			}
		}

		// Token: 0x06009029 RID: 36905 RVA: 0x003E7234 File Offset: 0x003E5434
		private string GetLinkString(ISPCalendarItem obj)
		{
			string text = "<a href=\"{0}\" ><img src=\"/" + SPUtility.ContextLayoutsFolder + "/images/mtgicnhd.gif\" width=\"16\" height=\"16\" border=\"0\">";
			string text2 = "<img src='/" + SPUtility.ContextLayoutsFolder + "/images/recur.gif' />";
			string text3 = "<img src='/" + SPUtility.ContextLayoutsFolder + "/images/recurEx.gif' />";
			bool flag = obj.WorkSpaceLink != null && obj.WorkSpaceLink.Length != 0;
			TextWriter textWriter = new StringWriter();
			SPHttpUtility.UrlPathEncode(SPAlternateUrl.ContextUri.ToString(), true, true, textWriter);
			string text4 = textWriter.ToString();
			textWriter.Dispose();
			TextWriter textWriter2 = new StringWriter();
			SPHttpUtility.UrlPathEncodeEx(this.m_displayFormUrl, true, true, textWriter2);
			string text5 = textWriter2.ToString();
			textWriter2.Dispose();
			return string.Format("{3}&#160;{4}&#160;<a href='{6}?id={0}&Source={5} '  title='{1}' >{2}</a>", new object[]
			{
				obj.ItemID,
				SPHttpUtility.HtmlEncode(this.BuildTip(obj.StartDate, obj.EndDate, obj.Title)),
				SPHttpUtility.HtmlEncode(SPHttpUtility.HtmlDecode(obj.Title)),
				obj.IsRecurrence ? (obj.IsRecurrenceException ? text3 : text2) : "",
				flag ? string.Format(text, obj.WorkSpaceLink) : "",
				text4,
				text5
			});
		}

		// Token: 0x0600902A RID: 36906 RVA: 0x003E7388 File Offset: 0x003E5588
		protected string BuildTip(DateTime startDate, DateTime endDate, string tipTitle)
		{
			SimpleDate simpleDate = new SimpleDate(startDate.Year, startDate.Month, startDate.Day);
			string text = this.m_DateOptions.GetShortDateString(simpleDate);
			text += " ";
			text += startDate.ToShortTimeString();
			simpleDate = new SimpleDate(endDate.Year, endDate.Month, endDate.Day);
			string text2 = null;
			if (endDate.Year != 1)
			{
				text2 = this.m_DateOptions.GetShortDateString(simpleDate);
				text2 += " ";
				text2 += endDate.ToShortTimeString();
			}
			return string.Format((text2 == null) ? "{0} {2}" : "{0} - {1} {2}", text, text2, tipTitle.Replace("'", "'"));
		}

		// Token: 0x0600902B RID: 36907 RVA: 0x003E744D File Offset: 0x003E564D
		private string getDayStyleClass(bool inMonth, bool isWorkday, bool isSelected)
		{
			if (isSelected)
			{
				return this.m_cssClassSelectedDay;
			}
			if (!isWorkday && !inMonth)
			{
				return this.m_cssClassNonWorkNonMonthDay;
			}
			if (!isWorkday)
			{
				return this.m_cssClassNonWorkDay;
			}
			if (!inMonth)
			{
				return this.m_cssClassNonMonthDay;
			}
			return this.m_cssClassDay;
		}

		// Token: 0x0600902C RID: 36908 RVA: 0x003E7480 File Offset: 0x003E5680
		private void InitDownLevel()
		{
			this.EnsureChildControls();
			this.InitCalendar();
			this.InitMonthRange();
			this.m_ChannelGrid = Array.CreateInstance(typeof(ArrayList), this.m_totalDays);
			foreach (object obj in this.Controls)
			{
				Control control = (Control)obj;
				if (control is SPCalendarItemContainer)
				{
					try
					{
						SPCalendarItemContainer spcalendarItemContainer = control as SPCalendarItemContainer;
						if (spcalendarItemContainer.DataItem is ISPCalendarItem)
						{
							ISPCalendarItem ispcalendarItem = spcalendarItemContainer.DataItem as ISPCalendarItem;
							SimpleDate simpleDate = new SimpleDate(ispcalendarItem.StartDate.Year, ispcalendarItem.StartDate.Month, ispcalendarItem.StartDate.Day);
							SimpleDate simpleDate2 = new SimpleDate(ispcalendarItem.EndDate.Year, ispcalendarItem.EndDate.Month, ispcalendarItem.EndDate.Day);
							int num = SPIntlCal.LocalToJulianDay((SPCalendarType)ispcalendarItem.CalendarType, ref simpleDate, this.m_DateOptions.HijriAdjustment);
							int num2 = SPIntlCal.LocalToJulianDay((SPCalendarType)ispcalendarItem.CalendarType, ref simpleDate2, this.m_DateOptions.HijriAdjustment);
							int num3 = num2 - num + 1;
							for (int i = 0; i < num3; i++)
							{
								int num4 = num - this.m_jdayStart + i;
								if (num4 >= 0)
								{
									if (num4 >= this.m_totalDays)
									{
										break;
									}
									ArrayList arrayList = (ArrayList)this.m_ChannelGrid.GetValue(num4);
									if (arrayList == null)
									{
										arrayList = new ArrayList();
									}
									arrayList.Add(this.GetLinkString(ispcalendarItem));
									this.m_ChannelGrid.SetValue(arrayList, num4);
								}
							}
						}
					}
					catch (ArgumentOutOfRangeException)
					{
					}
				}
			}
		}

		// Token: 0x0600902D RID: 36909 RVA: 0x003E767C File Offset: 0x003E587C
		public string BuildHtmlForDownlLevelBrowsers(StringBuilder st)
		{
			if (st == null)
			{
				return null;
			}
			this.InitDownLevel();
			st.Append("<table cellpadding=\"2\" cellspacing=\"0\" width=\"100%\" border=\"1\">");
			st.Append("<tr>\r");
			this.RenderMonthHeader(st);
			st.Append("</tr>\r");
			st.Append("<tr>\r");
			for (int i = 0; i < 7; i++)
			{
				st.Append(string.Format("<td class=\"{0}\" height=\"20\" width=\"14%\">&#160;{1}&#160;</td>", this.m_dlStyleDOW, this.m_DayNames[(i + this.m_DateOptions.FirstDayOfWeek) % 7]));
			}
			st.Append("</tr>\r");
			SimpleDate simpleDate = this.m_startDate;
			for (int j = 0; j < this.m_totalDays / 7; j++)
			{
				st.Append("<tr>\r");
				for (int i = 0; i < 7; i++)
				{
					bool flag = simpleDate.Month == this.m_SelectedDate.Month;
					bool flag2 = this.m_DateOptions.IsWorkDay(i);
					bool flag3 = simpleDate == this.m_SelectedDate;
					if (!this.m_bShowNotThisMonthDays & !flag)
					{
						st.AppendFormat(" <td  class=\"{0}\" height=\"80\" width=\"14%\" {1}>&#160;</td>\r", this.getDayStyleClass(flag, flag2, flag3), string.Empty);
					}
					else
					{
						st.AppendFormat("<td class=\"{0}\" height=\"80\" width=\"14%\" {1}>&#160;<b>{2}</b>&#160;<br/>", this.getDayStyleClass(flag, flag2, flag3), string.Empty, simpleDate.Day);
					}
					simpleDate.Day++;
					if (7 * j + i == this.m_preDays - 1)
					{
						simpleDate = this.m_SelectedDate;
						simpleDate.Day = 1;
					}
					else if (7 * j + i == this.m_preDays + this.m_MonthDays - 1)
					{
						simpleDate = this.m_endDate;
						simpleDate.Day = 1;
					}
					this.FillDayWithEvents(ref st, 7 * j + i);
					st.Append("</td>\r");
				}
				st.Append("</tr>\r");
			}
			st.Append("</table>\r");
			return st.ToString();
		}

		// Token: 0x0600902E RID: 36910 RVA: 0x003E7860 File Offset: 0x003E5A60
		private void FillDayWithEvents(ref StringBuilder str, int indexOfDay)
		{
			if (this.m_ChannelGrid != null)
			{
				object value = this.m_ChannelGrid.GetValue(indexOfDay);
				if (value == null)
				{
					return;
				}
				ArrayList arrayList = (ArrayList)value;
				for (int i = 0; i < arrayList.Count; i++)
				{
					str.Append((string)arrayList[i]);
					str.Append("<br/>");
				}
			}
		}

		// Token: 0x04005056 RID: 20566
		private const string m_strCssFileName = "calendar.css";

		// Token: 0x04005057 RID: 20567
		protected const string m_tr = "<tr>\r";

		// Token: 0x04005058 RID: 20568
		protected const string m_trend = "</tr>\r";

		// Token: 0x04005059 RID: 20569
		protected const string m_tableend = "</table>\r";

		// Token: 0x0400505A RID: 20570
		protected const string m_tdend = "</td>\r";

		// Token: 0x0400505B RID: 20571
		protected const string m_td = "<td>\r";

		// Token: 0x0400505C RID: 20572
		protected const string m_tableOpen = "<table width=\"100%\" class=\"ms-cal-gempty\" cellpadding=\"0\" cellspacing=\"0\" summary=\"{0}\">\r";

		// Token: 0x0400505D RID: 20573
		protected const string m_tableClose = "</table>\r";

		// Token: 0x0400505E RID: 20574
		protected const string m_trTableBegin = "<tr><td><table width=\"100%\" class=\"ms-cal-empty\" cellpadding=\"0\" cellspacing=\"0\">\r";

		// Token: 0x0400505F RID: 20575
		protected const string m_trTableEnd = "</table></td></tr>\r";

		// Token: 0x04005060 RID: 20576
		protected const string m_colspanFormat = " colspan=\"{0}\" ";

		// Token: 0x04005061 RID: 20577
		protected const string m_rowspanFormat = " rowspan=\"{0}\" ";

		// Token: 0x04005062 RID: 20578
		protected const string m_prevnextformat = " <td class=\"{0}\" style=\"cursor:hand;\" onmouseover=\"HighlightText(this, 'red');\" onmouseout=\"HighlightText(this, '');\" >{1}</td>\r";

		// Token: 0x04005063 RID: 20579
		protected const string m_prevnextLinkformat = " <a class=\"{0}\" TARGET=\"_self\"  onclick=\"{1}\"><B>{2}</B></a>";

		// Token: 0x04005064 RID: 20580
		protected const string m_monthformat = " <td class=\"{0}\" colspan=\"6\"><span nowrap=\"nowrap\">{1}</span></td>\r";

		// Token: 0x04005065 RID: 20581
		protected const string m_monthrowformat = "<tr>\r{0}{1}{2}</tr>\r";

		// Token: 0x04005066 RID: 20582
		protected const string m_movedateformat = "javascript:MoveToDate('{0}');";

		// Token: 0x04005067 RID: 20583
		protected const string m_weekHeaderFormat = "<tr height=\"20\">\r";

		// Token: 0x04005068 RID: 20584
		private const string m_dlFormatTable = "<table cellpadding=\"2\" cellspacing=\"0\" width=\"100%\" border=\"1\">";

		// Token: 0x04005069 RID: 20585
		private const string m_dlFormatHeaderTD = "<td class=\"{0}\" colspan=\"5\"><span nowrap=\"nowrap\">{1}</span></td>";

		// Token: 0x0400506A RID: 20586
		private const string m_dlFormatDayNameTD = "<td class=\"{0}\" height=\"20\" width=\"14%\">&#160;{1}&#160;</td>";

		// Token: 0x0400506B RID: 20587
		private const string m_dlFormatDayTD = "<td class=\"{0}\" height=\"80\" width=\"14%\" {1}>&#160;<b>{2}</b>&#160;<br/>";

		// Token: 0x0400506C RID: 20588
		private const string m_dlFormatNoDay = " <td  class=\"{0}\" height=\"80\" width=\"14%\" {1}>&#160;</td>\r";

		// Token: 0x0400506D RID: 20589
		private ITemplate m_ItemTemplate;

		// Token: 0x0400506E RID: 20590
		private string m_ItemTemplateName = "CalendarViewItemTemplate";

		// Token: 0x0400506F RID: 20591
		private ITemplate m_ItemAllDayTemplate;

		// Token: 0x04005070 RID: 20592
		private string m_ItemAllDayTemplateName = "CalendarViewItemTemplate";

		// Token: 0x04005071 RID: 20593
		private ITemplate m_ItemMultiDayTemplate;

		// Token: 0x04005072 RID: 20594
		private string m_ItemMultiDayTemplateName = "CalendarViewItemTemplate";

		// Token: 0x04005073 RID: 20595
		private string m_newFormUrl;

		// Token: 0x04005074 RID: 20596
		private string m_editFormUrl;

		// Token: 0x04005075 RID: 20597
		private string m_displayFormUrl;

		// Token: 0x04005076 RID: 20598
		private string m_formDialogUrl;

		// Token: 0x04005077 RID: 20599
		private IEnumerable m_dataSet;

		// Token: 0x04005078 RID: 20600
		private bool m_bShowNonMonthData = true;

		// Token: 0x04005079 RID: 20601
		private bool m_bNeedDirection;

		// Token: 0x0400507A RID: 20602
		protected HtmlTextWriter m_writer;

		// Token: 0x0400507B RID: 20603
		private string m_viewGuid;

		// Token: 0x0400507C RID: 20604
		private int m_lcid = 1033;

		// Token: 0x0400507D RID: 20605
		private bool m_bLcidInit;

		// Token: 0x0400507E RID: 20606
		private SPCalendarType m_calendar;

		// Token: 0x0400507F RID: 20607
		private bool m_bCalendarInit;

		// Token: 0x04005080 RID: 20608
		private SPCalendarType m_alternatecalendar;

		// Token: 0x04005081 RID: 20609
		private bool m_bAlternateCalendarInit;

		// Token: 0x04005082 RID: 20610
		private string m_workweek = "0111110";

		// Token: 0x04005083 RID: 20611
		private bool m_bWorkWeekInit;

		// Token: 0x04005084 RID: 20612
		private int m_firstDayOfWeek;

		// Token: 0x04005085 RID: 20613
		private bool m_bFirstDayOfWeekInit;

		// Token: 0x04005086 RID: 20614
		private TimeSpan m_timeZoneSpan;

		// Token: 0x04005087 RID: 20615
		private bool m_bTimeSpanInit;

		// Token: 0x04005088 RID: 20616
		private bool m_bTime24;

		// Token: 0x04005089 RID: 20617
		private bool m_bTime24Init;

		// Token: 0x0400508A RID: 20618
		private short m_workDayStartHour = 8;

		// Token: 0x0400508B RID: 20619
		private bool m_bworkDayStartHourInit;

		// Token: 0x0400508C RID: 20620
		private short m_workDayEndHour = 17;

		// Token: 0x0400508D RID: 20621
		private bool m_bworkDayEndHourInit;

		// Token: 0x0400508E RID: 20622
		private int m_HijriAdjustment;

		// Token: 0x0400508F RID: 20623
		private bool m_bHijriAdjustmentInit;

		// Token: 0x04005090 RID: 20624
		private bool m_DownLevelRendering;

		// Token: 0x04005091 RID: 20625
		private string m_strUserSelectedDate;

		// Token: 0x04005092 RID: 20626
		private bool m_bUserSelectedDateInit;

		// Token: 0x04005093 RID: 20627
		internal ArrayList MultiDaysItems = new ArrayList();

		// Token: 0x04005094 RID: 20628
		internal ArrayList AllDayItems = new ArrayList();

		// Token: 0x04005095 RID: 20629
		internal ArrayList DayItems = new ArrayList();

		// Token: 0x04005096 RID: 20630
		private bool m_bInit;

		// Token: 0x04005097 RID: 20631
		protected Array m_ChannelGrid;

		// Token: 0x04005098 RID: 20632
		protected DateOptions m_DateOptions;

		// Token: 0x04005099 RID: 20633
		protected int m_totalDays;

		// Token: 0x0400509A RID: 20634
		protected SimpleDate m_Today;

		// Token: 0x0400509B RID: 20635
		protected SimpleDate m_SelectedDate;

		// Token: 0x0400509C RID: 20636
		protected SimpleDate m_startDate;

		// Token: 0x0400509D RID: 20637
		protected SimpleDate m_endDate;

		// Token: 0x0400509E RID: 20638
		protected int m_preDays;

		// Token: 0x0400509F RID: 20639
		protected int m_jdayStart;

		// Token: 0x040050A0 RID: 20640
		protected int m_jdayEnd;

		// Token: 0x040050A1 RID: 20641
		internal string[] m_FullDayNames;

		// Token: 0x040050A2 RID: 20642
		protected string[] m_DayNames;

		// Token: 0x040050A3 RID: 20643
		protected string[] m_ShortDayNames;

		// Token: 0x040050A4 RID: 20644
		protected string m_nonWorkBGColor = "#D3DDBF";

		// Token: 0x040050A5 RID: 20645
		protected string m_nonMonthBGColor = "#e6e6e6";

		// Token: 0x040050A6 RID: 20646
		protected int m_MonthDays;

		// Token: 0x040050A7 RID: 20647
		private bool m_bShowNotThisMonthDays = true;

		// Token: 0x040050A8 RID: 20648
		protected string m_selectedDayBorderColor = "#FFD275";

		// Token: 0x040050A9 RID: 20649
		protected string m_selectedDayBorderSize = "2pt";

		// Token: 0x040050AA RID: 20650
		private string m_cssClassDay = "ms-caldown";

		// Token: 0x040050AB RID: 20651
		private string m_cssClassSelectedDay = "ms-selecteddaydown";

		// Token: 0x040050AC RID: 20652
		private string m_cssClassNonMonthDay = "ms-nonmonthdown";

		// Token: 0x040050AD RID: 20653
		private string m_cssClassNonWorkDay = "ms-noworkdaydown";

		// Token: 0x040050AE RID: 20654
		private string m_cssClassNonWorkNonMonthDay = "ms-nonmonthnoworkdaydown";

		// Token: 0x040050AF RID: 20655
		private string m_cssClassWeekDayName = "ms-caldowdown";

		// Token: 0x040050B0 RID: 20656
		private string m_cssClassMonthName = "ms-calhead";

		// Token: 0x040050B1 RID: 20657
		private string m_cssClassPrevNextNavigation = "ms-nextprev";

		// Token: 0x040050B2 RID: 20658
		protected string m_prevNavHtml = "<";

		// Token: 0x040050B3 RID: 20659
		protected string m_nextNavHtml = ">";

		// Token: 0x040050B4 RID: 20660
		protected string m_styleHeader = "ms-calhead";

		// Token: 0x040050B5 RID: 20661
		private string m_dlStyleDOW = "ms-calDOWDown";

		// Token: 0x02000D30 RID: 3376
		protected enum SPCellBorder
		{
			// Token: 0x040050B7 RID: 20663
			BottomFormat,
			// Token: 0x040050B8 RID: 20664
			TopFormat,
			// Token: 0x040050B9 RID: 20665
			SidesFormat
		}

		// Token: 0x02000D31 RID: 3377
		protected new enum ItemType
		{
			// Token: 0x040050BB RID: 20667
			Item,
			// Token: 0x040050BC RID: 20668
			AllDay,
			// Token: 0x040050BD RID: 20669
			MultiDays
		}
	}
}
