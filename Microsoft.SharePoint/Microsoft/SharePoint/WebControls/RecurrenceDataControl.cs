using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200232A RID: 9002
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class RecurrenceDataControl : SPCompositeControl
	{
		// Token: 0x17006958 RID: 26968
		// (get) Token: 0x06016169 RID: 90473 RVA: 0x008715D6 File Offset: 0x0086F7D6
		protected string DefaultTemplateName
		{
			get
			{
				return "RecurrenceData";
			}
		}

		// Token: 0x17006959 RID: 26969
		// (get) Token: 0x0601616A RID: 90474 RVA: 0x008715DD File Offset: 0x0086F7DD
		// (set) Token: 0x0601616B RID: 90475 RVA: 0x008715F9 File Offset: 0x0086F7F9
		public string TemplateName
		{
			get
			{
				if (this.m_TemplateName == null)
				{
					this.m_TemplateName = this.DefaultTemplateName;
				}
				return this.m_TemplateName;
			}
			set
			{
				this.m_TemplateName = value;
			}
		}

		// Token: 0x1700695A RID: 26970
		// (get) Token: 0x0601616C RID: 90476 RVA: 0x00871602 File Offset: 0x0086F802
		// (set) Token: 0x0601616D RID: 90477 RVA: 0x0087162B File Offset: 0x0086F82B
		[TemplateContainer(typeof(FormComponent))]
		public ITemplate Template
		{
			get
			{
				if (this.m_Template == null && this.TemplateName != null)
				{
					this.m_Template = SPControlTemplateManager.GetTemplateByName(this.TemplateName);
				}
				return this.m_Template;
			}
			set
			{
				this.m_Template = value;
			}
		}

		// Token: 0x1700695B RID: 26971
		// (get) Token: 0x0601616E RID: 90478 RVA: 0x00871634 File Offset: 0x0086F834
		// (set) Token: 0x0601616F RID: 90479 RVA: 0x00871648 File Offset: 0x0086F848
		public string Value
		{
			get
			{
				this.EnsureChildControls();
				this.regenerateXMLData();
				return this.m_RecurrenceXML;
			}
			set
			{
				this.m_RecurrenceXML = value;
				base.ChildControlsCreated = false;
			}
		}

		// Token: 0x1700695C RID: 26972
		// (get) Token: 0x06016170 RID: 90480 RVA: 0x00871658 File Offset: 0x0086F858
		// (set) Token: 0x06016171 RID: 90481 RVA: 0x00871660 File Offset: 0x0086F860
		public SPContext ItemContext
		{
			get
			{
				return this.m_spContext;
			}
			set
			{
				this.m_spContext = value;
				base.ChildControlsCreated = false;
			}
		}

		// Token: 0x1700695D RID: 26973
		// (get) Token: 0x06016172 RID: 90482 RVA: 0x00871670 File Offset: 0x0086F870
		// (set) Token: 0x06016173 RID: 90483 RVA: 0x00871678 File Offset: 0x0086F878
		public SPCalendarType Calendar
		{
			get
			{
				return this.m_CalendarType;
			}
			set
			{
				this.m_CalendarType = value;
				base.ChildControlsCreated = false;
			}
		}

		// Token: 0x1700695E RID: 26974
		// (get) Token: 0x06016174 RID: 90484 RVA: 0x00871688 File Offset: 0x0086F888
		// (set) Token: 0x06016175 RID: 90485 RVA: 0x00871690 File Offset: 0x0086F890
		public int TimeZoneID
		{
			get
			{
				return this.m_TimeZoneID;
			}
			set
			{
				this.m_TimeZoneID = value;
				base.ChildControlsCreated = false;
			}
		}

		// Token: 0x1700695F RID: 26975
		// (get) Token: 0x06016176 RID: 90486 RVA: 0x008716A0 File Offset: 0x0086F8A0
		// (set) Token: 0x06016177 RID: 90487 RVA: 0x00871732 File Offset: 0x0086F932
		public DateTime StartDate
		{
			get
			{
				this.EnsureChildControls();
				if (!this.m_windowStart_DateTimeControl.IsDateEmpty)
				{
					this.m_StartDate = this.m_windowStart_DateTimeControl.SelectedDate;
				}
				SPTimeZone sptimeZone = ((this.m_spContext != null) ? this.m_spContext.RegionalSettings.TimeZone : null);
				if (this.m_StartDate == DateTime.MinValue && !this.m_bHasStartDate)
				{
					if (sptimeZone == null)
					{
						return DateTime.UtcNow;
					}
					return sptimeZone.UTCToLocalTime(DateTime.UtcNow);
				}
				else
				{
					if (sptimeZone == null)
					{
						return this.m_StartDate;
					}
					return sptimeZone.UTCToLocalTime(this.m_StartDate);
				}
			}
			set
			{
				this.m_bHasStartDate = true;
				this.m_StartDate = value;
			}
		}

		// Token: 0x17006960 RID: 26976
		// (get) Token: 0x06016178 RID: 90488 RVA: 0x00871744 File Offset: 0x0086F944
		// (set) Token: 0x06016179 RID: 90489 RVA: 0x008717D8 File Offset: 0x0086F9D8
		public DateTime EndDate
		{
			get
			{
				this.EnsureChildControls();
				if (!this.m_windowEnd_DateTimeControl.IsDateEmpty)
				{
					this.m_EndDate = this.m_windowEnd_DateTimeControl.SelectedDate;
				}
				SPTimeZone sptimeZone = ((this.m_spContext != null) ? this.m_spContext.RegionalSettings.TimeZone : null);
				if (this.m_EndDate == DateTime.MinValue && !this.m_bHasEndDate)
				{
					if (sptimeZone == null)
					{
						return this.m_StartDate;
					}
					return sptimeZone.UTCToLocalTime(this.m_StartDate);
				}
				else
				{
					if (sptimeZone == null)
					{
						return this.m_EndDate;
					}
					return sptimeZone.UTCToLocalTime(this.m_EndDate);
				}
			}
			set
			{
				this.m_bHasEndDate = true;
				this.m_EndDate = value;
				SPTimeZone sptimeZone = ((this.m_spContext != null) ? this.m_spContext.RegionalSettings.TimeZone : null);
				if (sptimeZone != null)
				{
					this.m_EndDate = sptimeZone.LocalTimeToUTC(this.m_EndDate);
				}
			}
		}

		// Token: 0x17006961 RID: 26977
		// (get) Token: 0x0601617A RID: 90490 RVA: 0x00871824 File Offset: 0x0086FA24
		public bool EndDateSetByUser
		{
			get
			{
				this.EnsureChildControls();
				return this.m_endDateRangeType2_RadioButton.Checked;
			}
		}

		// Token: 0x17006962 RID: 26978
		// (get) Token: 0x0601617B RID: 90491 RVA: 0x00871837 File Offset: 0x0086FA37
		public int EndDateRangeType
		{
			get
			{
				this.EnsureChildControls();
				if (this.m_endDateRangeType2_RadioButton.Checked)
				{
					return 2;
				}
				if (this.m_endDateRangeType1_RadioButton.Checked)
				{
					return 1;
				}
				return 0;
			}
		}

		// Token: 0x17006963 RID: 26979
		// (get) Token: 0x0601617C RID: 90492 RVA: 0x0087185E File Offset: 0x0086FA5E
		// (set) Token: 0x0601617D RID: 90493 RVA: 0x00871866 File Offset: 0x0086FA66
		public bool AllDayEvent
		{
			get
			{
				return this.m_bAllDayEvent;
			}
			set
			{
				this.m_bAllDayEvent = value;
			}
		}

		// Token: 0x17006964 RID: 26980
		// (get) Token: 0x0601617E RID: 90494 RVA: 0x0087186F File Offset: 0x0086FA6F
		public bool IsValid
		{
			get
			{
				this.EnsureChildControls();
				return this.Validate();
			}
		}

		// Token: 0x17006965 RID: 26981
		// (get) Token: 0x0601617F RID: 90495 RVA: 0x0087187D File Offset: 0x0086FA7D
		public string ErrorMessage
		{
			get
			{
				return this.m_errorMessage;
			}
		}

		// Token: 0x06016180 RID: 90496 RVA: 0x00871888 File Offset: 0x0086FA88
		private bool Validate()
		{
			if (!this.m_bIsValid)
			{
				return this.m_bIsValid;
			}
			if (this.m_windowStart_DateTimeControl.IsRequiredField && this.m_windowStart_DateTimeControl.IsDateEmpty)
			{
				this.m_bIsValid = false;
				this.m_errorMessage = SPResource.GetString("StartDateIsEmpty", new object[0]);
				return this.m_bIsValid;
			}
			try
			{
				switch (this.getRecurType())
				{
				case RecurrenceDataControl.RuleData.RecurType.Daily:
					this.m_bIsValid = this.ValidateNumber(this.m_daily_dayFrequency_TextBox.Text, this.m_minValue, this.m_maxFrequencyValue);
					if (!this.m_bIsValid)
					{
						this.m_errorMessage = SPResource.GetString("WrongNumberRecurrences", new object[0]);
						return this.m_bIsValid;
					}
					break;
				case RecurrenceDataControl.RuleData.RecurType.Weekly:
				{
					this.m_bIsValid = this.ValidateNumber(this.m_weekly_weekFrequency_TextBox.Text, this.m_minValue, this.m_maxFrequencyValue);
					if (!this.m_bIsValid)
					{
						this.m_errorMessage = SPResource.GetString("WrongNumberRecurrences", new object[0]);
						return this.m_bIsValid;
					}
					int count = this.m_weekly_multiDays_CheckBoxList.Items.Count;
					int num = 0;
					while (count-- > 0)
					{
						if (this.m_weekly_multiDays_CheckBoxList.Items[count].Selected)
						{
							num++;
						}
					}
					if (num == 0)
					{
						this.m_bIsValid = false;
						this.m_errorMessage = SPResource.GetString("WrongWeekRecurrence", new object[0]);
						return this.m_bIsValid;
					}
					break;
				}
				case RecurrenceDataControl.RuleData.RecurType.Monthly:
					if (this.m_monthlyRecurType0_RadioButton.Checked)
					{
						this.m_bIsValid = this.ValidateNumber(this.m_monthly_day_TextBox.Text, this.m_minValue, this.m_maxDaysValue);
						if (!this.m_bIsValid)
						{
							this.m_errorMessage = SPResource.GetString("WrongMonthDayRecurrence", new object[0]);
							return this.m_bIsValid;
						}
						this.m_bIsValid = this.ValidateNumber(this.m_monthly_monthFrequency_TextBox.Text, this.m_minValue, this.m_maxMonthsValue);
						if (!this.m_bIsValid)
						{
							this.m_errorMessage = SPResource.GetString("WrongMonthRecurrence", new object[0]);
							return this.m_bIsValid;
						}
					}
					else if (this.m_monthlyRecurType1_RadioButton.Checked)
					{
						this.m_bIsValid = this.ValidateNumber(this.m_monthlyByDay_monthFrequency_TextBox.Text, this.m_minValue, this.m_maxMonthsValue);
						if (!this.m_bIsValid)
						{
							this.m_errorMessage = SPResource.GetString("WrongMonthRecurrence", new object[0]);
							return this.m_bIsValid;
						}
					}
					break;
				}
				this.m_bIsValid = this.ValidateDateTimeControl(this.m_windowStart_DateTimeControl);
				if (!this.m_bIsValid)
				{
					return this.m_bIsValid;
				}
				if (this.m_endDateRangeType1_RadioButton.Checked)
				{
					this.m_bIsValid = this.ValidateNumber(this.m_repeatInstances_TextBox.Text, this.m_minValue, this.m_maxTimesValue);
					if (!this.m_bIsValid)
					{
						this.m_errorMessage = SPResource.GetString("WrongNumberOfTimesRecurrence", new object[0]);
					}
				}
				else if (this.m_endDateRangeType2_RadioButton.Checked)
				{
					if (this.m_windowEnd_DateTimeControl.IsDateEmpty)
					{
						this.m_bIsValid = false;
					}
					else
					{
						this.m_bIsValid = this.ValidateDateTimeControl(this.m_windowEnd_DateTimeControl);
					}
					if (this.m_bIsValid && this.m_windowStart_DateTimeControl.SelectedDate > this.m_windowEnd_DateTimeControl.SelectedDate)
					{
						this.m_bIsValid = false;
						this.m_errorMessage = SPResource.GetString("StartDateAfterEndDate", new object[0]);
					}
				}
			}
			catch
			{
				this.m_bIsValid = false;
				this.m_errorMessage = SPResource.GetString("InvalidFieldValue", new object[0]);
			}
			return this.m_bIsValid;
		}

		// Token: 0x06016181 RID: 90497 RVA: 0x00871C58 File Offset: 0x0086FE58
		private bool ValidateDateTimeControl(DateTimeControl control)
		{
			control.Validate();
			if (!control.IsValid)
			{
				this.m_errorMessage = control.ErrorMessage;
			}
			return control.IsValid;
		}

		// Token: 0x06016182 RID: 90498 RVA: 0x00871C7C File Offset: 0x0086FE7C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			base.CreateChildControls();
			this.m_templateContainer = new TemplateContainer();
			if (this.m_Template == null)
			{
				try
				{
					this.m_Template = SPControlTemplateManager.GetTemplateByName("RecurrenceData");
				}
				catch
				{
				}
			}
			if (this.m_Template == null)
			{
				return;
			}
			this.m_Template.InstantiateIn(this.m_templateContainer);
			this.Controls.Add(this.m_templateContainer);
			this.arr_RecurType.Clear();
			this.m_recurrencePatternType2_RadioButton = (RadioButton)this.m_templateContainer.FindControl("recurrencePatternType2");
			if (this.m_recurrencePatternType2_RadioButton == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.arr_RecurType.Add(this.m_recurrencePatternType2_RadioButton);
			this.m_recurrencePatternType3_RadioButton = (RadioButton)this.m_templateContainer.FindControl("recurrencePatternType3");
			if (this.m_recurrencePatternType3_RadioButton == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.arr_RecurType.Add(this.m_recurrencePatternType3_RadioButton);
			this.m_recurrencePatternType4_RadioButton = (RadioButton)this.m_templateContainer.FindControl("recurrencePatternType4");
			if (this.m_recurrencePatternType4_RadioButton == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.arr_RecurType.Add(this.m_recurrencePatternType4_RadioButton);
			this.m_recurrencePatternType5_RadioButton = (RadioButton)this.m_templateContainer.FindControl("recurrencePatternType5");
			if (this.m_recurrencePatternType5_RadioButton == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.arr_RecurType.Add(this.m_recurrencePatternType5_RadioButton);
			this.m_recurrencePatternType6_RadioButton = (RadioButton)this.m_templateContainer.FindControl("recurrencePatternType6");
			if (this.m_recurrencePatternType6_RadioButton == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.arr_RecurType.Add(this.m_recurrencePatternType6_RadioButton);
			this.m_daily_dayFrequency_TextBox = (TextBox)this.m_templateContainer.FindControl("daily_dayFrequency");
			if (this.m_daily_dayFrequency_TextBox == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_dailyRecurType0_RadioButton = (RadioButton)this.m_templateContainer.FindControl("dailyRecurType0");
			if (this.m_dailyRecurType0_RadioButton == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_dailyRecurType1_RadioButton = (RadioButton)this.m_templateContainer.FindControl("dailyRecurType1");
			if (this.m_dailyRecurType1_RadioButton == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_weekly_weekFrequency_TextBox = (TextBox)this.m_templateContainer.FindControl("weekly_weekFrequency");
			if (this.m_weekly_weekFrequency_TextBox == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_weekly_multiDays_CheckBoxList = (CheckBoxList)this.m_templateContainer.FindControl("weekly_multiDays");
			if (this.m_weekly_multiDays_CheckBoxList == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_monthlyRecurType0_RadioButton = (RadioButton)this.m_templateContainer.FindControl("monthlyRecurType0");
			if (this.m_monthlyRecurType0_RadioButton == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_monthlyRecurType1_RadioButton = (RadioButton)this.m_templateContainer.FindControl("monthlyRecurType1");
			if (this.m_monthlyRecurType1_RadioButton == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_monthly_day_TextBox = (TextBox)this.m_templateContainer.FindControl("monthly_day");
			if (this.m_monthly_day_TextBox == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_monthly_monthFrequency_TextBox = (TextBox)this.m_templateContainer.FindControl("monthly_monthFrequency");
			if (this.m_monthly_monthFrequency_TextBox == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_monthlyByDay_weekDayOfMonth_ListBox = (ListBox)this.m_templateContainer.FindControl("monthlyByDay_weekOfMonth");
			if (this.m_monthlyByDay_weekDayOfMonth_ListBox == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_monthlyByDay_day_ListBox = (ListBox)this.m_templateContainer.FindControl("monthlyByDay_day");
			if (this.m_monthlyByDay_day_ListBox == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_monthlyByDay_monthFrequency_TextBox = (TextBox)this.m_templateContainer.FindControl("monthlyByDay_monthFrequency");
			if (this.m_monthlyByDay_monthFrequency_TextBox == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_yearlyRecurType0_RadioButton = (RadioButton)this.m_templateContainer.FindControl("yearlyRecurType0");
			if (this.m_yearlyRecurType0_RadioButton == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_yearlyRecurType1_RadioButton = (RadioButton)this.m_templateContainer.FindControl("yearlyRecurType1");
			if (this.m_yearlyRecurType1_RadioButton == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_yearly_day_TextBox = (TextBox)this.m_templateContainer.FindControl("yearly_day");
			if (this.m_yearly_day_TextBox == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_yearly_month_ListBox = (ListBox)this.m_templateContainer.FindControl("yearly_month");
			if (this.m_yearly_month_ListBox == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_yearlyByDay_month_ListBox = (ListBox)this.m_templateContainer.FindControl("yearlyByDay_month");
			if (this.m_yearlyByDay_month_ListBox == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_yearlyByDay_weekDayOfMonth_ListBox = (ListBox)this.m_templateContainer.FindControl("yearlyByDay_weekOfMonth");
			if (this.m_yearlyByDay_weekDayOfMonth_ListBox == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_yearlyByDay_day_ListBox = (ListBox)this.m_templateContainer.FindControl("yearlyByDay_day");
			if (this.m_yearlyByDay_day_ListBox == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_windowStart_DateTimeControl = (DateTimeControl)this.m_templateContainer.FindControl("windowStart");
			if (this.m_windowStart_DateTimeControl == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_windowEnd_DateTimeControl = (DateTimeControl)this.m_templateContainer.FindControl("windowEnd");
			if (this.m_windowEnd_DateTimeControl == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			if (this.Calendar != SPCalendarType.None)
			{
				this.m_windowStart_DateTimeControl.Calendar = this.Calendar;
			}
			else
			{
				this.m_windowStart_DateTimeControl.Calendar = (SPCalendarType)((this.m_spContext == null) ? 1 : this.m_spContext.RegionalSettings.CalendarType);
			}
			this.m_windowEnd_DateTimeControl.Calendar = this.m_windowStart_DateTimeControl.Calendar;
			this.m_windowStart_DateTimeControl.LocaleId = (int)((this.m_spContext == null) ? 1033U : this.m_spContext.RegionalSettings.LocaleId);
			this.m_windowStart_DateTimeControl.UseTimeZoneAdjustment = true;
			this.m_windowStart_DateTimeControl.HijriAdjustment = (int)((this.m_spContext == null) ? 0 : this.m_spContext.RegionalSettings.AdjustHijriDays);
			this.m_windowStart_DateTimeControl.HoursMode24 = this.m_spContext != null && this.m_spContext.RegionalSettings.Time24;
			this.m_windowStart_DateTimeControl.FirstDayOfWeek = (int)((this.m_spContext == null) ? 0U : this.m_spContext.RegionalSettings.FirstDayOfWeek);
			this.m_windowStart_DateTimeControl.FirstWeekOfYear = ((this.m_spContext == null) ? 0 : this.m_spContext.RegionalSettings.FirstWeekOfYear);
			this.m_windowStart_DateTimeControl.ShowWeekNumber = this.m_spContext != null && this.m_spContext.RegionalSettings.ShowWeeks;
			this.m_windowEnd_DateTimeControl.LocaleId = this.m_windowStart_DateTimeControl.LocaleId;
			this.m_windowEnd_DateTimeControl.UseTimeZoneAdjustment = true;
			this.m_windowEnd_DateTimeControl.HijriAdjustment = this.m_windowStart_DateTimeControl.HijriAdjustment;
			this.m_windowEnd_DateTimeControl.HoursMode24 = this.m_windowStart_DateTimeControl.HoursMode24;
			this.m_windowEnd_DateTimeControl.FirstDayOfWeek = this.m_windowStart_DateTimeControl.FirstDayOfWeek;
			this.m_windowEnd_DateTimeControl.FirstWeekOfYear = this.m_windowStart_DateTimeControl.FirstWeekOfYear;
			this.m_windowEnd_DateTimeControl.ShowWeekNumber = this.m_windowStart_DateTimeControl.ShowWeekNumber;
			if (this.m_TimeZoneID == -1)
			{
				this.m_TimeZoneID = (int)((this.m_spContext == null) ? 0 : this.m_spContext.RegionalSettings.TimeZone.ID);
			}
			this.m_windowStart_DateTimeControl.TimeZoneID = this.TimeZoneID;
			this.m_windowEnd_DateTimeControl.TimeZoneID = this.TimeZoneID;
			if (this.m_spContext != null && this.m_spContext.Web != null && this.m_spContext.Web.ServerRelativeUrl != "/")
			{
				this.m_windowStart_DateTimeControl.DatePickerFrameUrl = this.m_spContext.Web.ServerRelativeUrl + this.m_windowStart_DateTimeControl.DatePickerFrameUrl;
				this.m_windowEnd_DateTimeControl.DatePickerFrameUrl = this.m_spContext.Web.ServerRelativeUrl + this.m_windowEnd_DateTimeControl.DatePickerFrameUrl;
			}
			this.m_endDateRangeType0_RadioButton = (RadioButton)this.m_templateContainer.FindControl("endDateRangeType0");
			if (this.m_endDateRangeType0_RadioButton == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_endDateRangeType1_RadioButton = (RadioButton)this.m_templateContainer.FindControl("endDateRangeType1");
			if (this.m_endDateRangeType1_RadioButton == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_endDateRangeType2_RadioButton = (RadioButton)this.m_templateContainer.FindControl("endDateRangeType2");
			if (this.m_endDateRangeType2_RadioButton == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			this.m_repeatInstances_TextBox = (TextBox)this.m_templateContainer.FindControl("repeatInstances");
			if (this.m_repeatInstances_TextBox == null)
			{
				throw new ArgumentException(this.m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
		}

		// Token: 0x06016183 RID: 90499 RVA: 0x00872598 File Offset: 0x00870798
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			RecurrenceDataControl.RuleData.RecurType recurType = RecurrenceDataControl.RuleData.RecurType.None;
			string text = "block";
			string text2 = "";
			int num = -1;
			RecurrenceDataControl.RuleData ruleData = new RecurrenceDataControl.RuleData();
			int num2 = 0;
			if (!this.parseXMLData(ref ruleData) || (!string.IsNullOrEmpty(this.m_RecurrenceXML) && !ruleData.Validate()))
			{
				ruleData.Reset();
				ruleData.RecurrencePatternType = RecurrenceDataControl.RuleData.RecurType.Custom;
			}
			string text3 = this.GetDivName(ruleData);
			if (this.Page.IsPostBack)
			{
				if (this.m_recurrencePatternType2_RadioButton.Checked)
				{
					recurType = RecurrenceDataControl.RuleData.RecurType.Daily;
					text3 = "recurDailyDiv";
				}
				else if (this.m_recurrencePatternType3_RadioButton.Checked)
				{
					recurType = RecurrenceDataControl.RuleData.RecurType.Weekly;
					text3 = "recurWeeklyDiv";
				}
				else if (this.m_recurrencePatternType4_RadioButton.Checked)
				{
					recurType = RecurrenceDataControl.RuleData.RecurType.Monthly;
					text3 = "recurMonthlyDiv";
				}
				else if (this.m_recurrencePatternType5_RadioButton.Checked)
				{
					recurType = RecurrenceDataControl.RuleData.RecurType.Yearly;
					text3 = "recurYearlyDiv";
				}
				else if (this.m_recurrencePatternType6_RadioButton.Checked)
				{
					recurType = RecurrenceDataControl.RuleData.RecurType.Custom;
					text3 = "recurCustomDiv";
					text = "none";
				}
				if (this.m_endDateRangeType0_RadioButton.Checked)
				{
					num = 0;
				}
				else if (this.m_endDateRangeType1_RadioButton.Checked)
				{
					num = 1;
				}
				else if (this.m_endDateRangeType2_RadioButton.Checked)
				{
					num = 2;
				}
			}
			if (ruleData.RecurrencePatternType != RecurrenceDataControl.RuleData.RecurType.None)
			{
				this.SetRecurType((int)ruleData.RecurrencePatternType);
				switch (ruleData.RecurrencePatternType)
				{
				case RecurrenceDataControl.RuleData.RecurType.Daily:
					if (recurType != RecurrenceDataControl.RuleData.RecurType.Daily)
					{
						if (ruleData.DailyRecurType == 1)
						{
							this.m_dailyRecurType1_RadioButton.Checked = true;
						}
						else
						{
							this.m_dailyRecurType0_RadioButton.Checked = true;
							this.m_daily_dayFrequency_TextBox.Text = ruleData.Daily_dayFrequency.ToString();
						}
					}
					break;
				case RecurrenceDataControl.RuleData.RecurType.Weekly:
					if (recurType != RecurrenceDataControl.RuleData.RecurType.Weekly)
					{
						this.m_weekly_weekFrequency_TextBox.Text = ruleData.Weekly_weekFrequency.ToString();
						int count = ruleData.Weekly_multiDays.Count;
						if (count > 0)
						{
							while (count-- > 0)
							{
								num2 = Array.IndexOf<string>(RecurrenceDataControl.RuleData.Array_weekDayNames, (string)ruleData.Weekly_multiDays[count]);
								if (num2 > -1)
								{
									this.m_weekly_multiDays_CheckBoxList.Items[num2].Selected = true;
								}
							}
						}
					}
					break;
				case RecurrenceDataControl.RuleData.RecurType.Monthly:
					if (recurType != RecurrenceDataControl.RuleData.RecurType.Monthly)
					{
						if (ruleData.MonthlyRecurType == 0)
						{
							this.m_monthlyRecurType0_RadioButton.Checked = true;
							this.m_monthly_day_TextBox.Text = ruleData.Monthly_day.ToString();
							this.m_monthly_monthFrequency_TextBox.Text = ruleData.Monthly_monthFrequency.ToString();
						}
						else
						{
							this.m_monthlyRecurType1_RadioButton.Checked = true;
							num2 = Array.IndexOf<string>(RecurrenceDataControl.RuleData.Array_dayOfWeek, ruleData.MonthlyByDay_weekdayOfMonth);
							if (num2 <= -1)
							{
								throw new ArgumentException();
							}
							this.m_monthlyByDay_weekDayOfMonth_ListBox.SelectedValue = ruleData.MonthlyByDay_weekdayOfMonth;
							num2 = Array.IndexOf<string>(RecurrenceDataControl.RuleData.Array_weekDayNamesExtended, ruleData.MonthlyByDay_day);
							if (num2 <= -1)
							{
								throw new ArgumentException();
							}
							this.m_monthlyByDay_day_ListBox.SelectedValue = ruleData.MonthlyByDay_day;
							this.m_monthlyByDay_monthFrequency_TextBox.Text = ruleData.MonthlyByDay_monthFrequency.ToString();
						}
					}
					break;
				case RecurrenceDataControl.RuleData.RecurType.Yearly:
					if (recurType != RecurrenceDataControl.RuleData.RecurType.Yearly)
					{
						if (ruleData.YearlyRecurType == 1)
						{
							this.m_yearlyRecurType1_RadioButton.Checked = true;
							num2 = Array.IndexOf<string>(RecurrenceDataControl.RuleData.Array_dayOfWeek, ruleData.YearlyByDay_weekdayOfMonth);
							if (num2 <= -1)
							{
								throw new ArgumentException();
							}
							this.m_yearlyByDay_weekDayOfMonth_ListBox.SelectedValue = ruleData.YearlyByDay_weekdayOfMonth;
							num2 = Array.IndexOf<string>(RecurrenceDataControl.RuleData.Array_weekDayNamesExtended, ruleData.YearlyByDay_day);
							if (num2 <= -1)
							{
								throw new ArgumentException();
							}
							this.m_yearlyByDay_day_ListBox.SelectedValue = ruleData.YearlyByDay_day;
							this.m_yearlyByDay_month_ListBox.SelectedValue = ruleData.YearlyByDay_month.ToString(CultureInfo.InvariantCulture);
						}
						else
						{
							this.m_yearlyRecurType0_RadioButton.Checked = true;
							this.m_yearly_day_TextBox.Text = ruleData.YearDay.ToString();
							this.m_yearly_month_ListBox.SelectedValue = ruleData.YearMonth.ToString(CultureInfo.InvariantCulture);
						}
					}
					break;
				case RecurrenceDataControl.RuleData.RecurType.Custom:
					if (recurType != RecurrenceDataControl.RuleData.RecurType.Custom)
					{
						text = "none";
						text2 = "g_warnonce=0;";
					}
					break;
				}
			}
			else if (recurType == RecurrenceDataControl.RuleData.RecurType.None)
			{
				this.SetRecurType(2);
			}
			else
			{
				this.SetRecurType((int)recurType);
			}
			num2 = (int)this.m_spContext.RegionalSettings.FirstDayOfWeek;
			SPTimeZone sptimeZone = new SPTimeZone((ushort)this.TimeZoneID);
			DateTime dateTime = this.m_StartDate;
			string text4;
			string text5;
			if (this.m_bHasStartDate)
			{
				this.m_StartDate = sptimeZone.LocalTimeToUTC(this.m_StartDate);
				text4 = dateTime.Day.ToString(CultureInfo.InvariantCulture);
				text5 = dateTime.Month.ToString(CultureInfo.InvariantCulture);
				SimpleDate simpleDate = new SimpleDate(dateTime.Year, dateTime.Month, dateTime.Day);
				try
				{
					num2 = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref simpleDate);
					SPCalendarType spcalendarType = SPCalendarType.Gregorian;
					if (this.Calendar != SPCalendarType.None)
					{
						spcalendarType = this.Calendar;
					}
					else if (this.m_spContext != null)
					{
						spcalendarType = (SPCalendarType)this.m_spContext.RegionalSettings.CalendarType;
					}
					if (spcalendarType != SPCalendarType.Gregorian)
					{
						SPIntlCal.JulianDayToLocal(spcalendarType, num2, ref simpleDate);
						text4 = simpleDate.Day.ToString(CultureInfo.InvariantCulture);
						text5 = simpleDate.Month.ToString(CultureInfo.InvariantCulture);
					}
				}
				catch (Exception)
				{
				}
				num2 = (num2 + 1) % 7;
			}
			else
			{
				dateTime = sptimeZone.UTCToLocalTime(DateTime.UtcNow);
				text4 = dateTime.Day.ToString(CultureInfo.InvariantCulture);
				text5 = dateTime.Month.ToString(CultureInfo.InvariantCulture);
			}
			string text6 = RecurrenceDataControl.RuleData.Array_weekDayNames[num2];
			if (this.m_windowStart_DateTimeControl.IsDateEmpty)
			{
				this.m_windowStart_DateTimeControl.SelectedDate = this.m_StartDate;
			}
			switch (ruleData.RecurrencePatternType)
			{
			case RecurrenceDataControl.RuleData.RecurType.None:
			case RecurrenceDataControl.RuleData.RecurType.Custom:
				if (recurType != RecurrenceDataControl.RuleData.RecurType.Weekly)
				{
					this.m_weekly_multiDays_CheckBoxList.Items[num2].Selected = true;
				}
				if (recurType != RecurrenceDataControl.RuleData.RecurType.Monthly)
				{
					this.m_monthly_day_TextBox.Text = text4;
					this.m_monthlyByDay_day_ListBox.SelectedValue = text6;
				}
				if (recurType != RecurrenceDataControl.RuleData.RecurType.Yearly)
				{
					this.m_yearly_day_TextBox.Text = text4;
					this.m_yearly_month_ListBox.SelectedValue = text5;
					this.m_yearlyByDay_day_ListBox.SelectedValue = text6;
					this.m_yearlyByDay_month_ListBox.SelectedValue = text5;
				}
				break;
			case RecurrenceDataControl.RuleData.RecurType.Daily:
				if (recurType != RecurrenceDataControl.RuleData.RecurType.Weekly)
				{
					this.m_weekly_multiDays_CheckBoxList.Items[num2].Selected = true;
				}
				if (recurType != RecurrenceDataControl.RuleData.RecurType.Monthly)
				{
					this.m_monthly_day_TextBox.Text = text4;
					this.m_monthlyByDay_day_ListBox.SelectedValue = text6;
				}
				if (recurType != RecurrenceDataControl.RuleData.RecurType.Yearly)
				{
					this.m_yearly_day_TextBox.Text = text4;
					this.m_yearly_month_ListBox.SelectedValue = text5;
					this.m_yearlyByDay_day_ListBox.SelectedValue = text6;
					this.m_yearlyByDay_month_ListBox.SelectedValue = text5;
				}
				break;
			case RecurrenceDataControl.RuleData.RecurType.Weekly:
				if (recurType != RecurrenceDataControl.RuleData.RecurType.Monthly)
				{
					this.m_monthly_day_TextBox.Text = text4;
					this.m_monthlyByDay_day_ListBox.SelectedValue = text6;
				}
				if (recurType != RecurrenceDataControl.RuleData.RecurType.Yearly)
				{
					this.m_yearly_day_TextBox.Text = text4;
					this.m_yearly_month_ListBox.SelectedValue = text5;
					this.m_yearlyByDay_day_ListBox.SelectedValue = text6;
					this.m_yearlyByDay_month_ListBox.SelectedValue = text5;
				}
				break;
			case RecurrenceDataControl.RuleData.RecurType.Monthly:
				if (recurType != RecurrenceDataControl.RuleData.RecurType.Weekly)
				{
					this.m_weekly_multiDays_CheckBoxList.Items[num2].Selected = true;
				}
				if (recurType != RecurrenceDataControl.RuleData.RecurType.Yearly)
				{
					this.m_yearly_day_TextBox.Text = text4;
					this.m_yearly_month_ListBox.SelectedValue = text5;
					this.m_yearlyByDay_day_ListBox.SelectedValue = text6;
					this.m_yearlyByDay_month_ListBox.SelectedValue = text5;
				}
				break;
			case RecurrenceDataControl.RuleData.RecurType.Yearly:
				if (recurType != RecurrenceDataControl.RuleData.RecurType.Weekly)
				{
					this.m_weekly_multiDays_CheckBoxList.Items[num2].Selected = true;
				}
				if (recurType != RecurrenceDataControl.RuleData.RecurType.Monthly)
				{
					this.m_monthly_day_TextBox.Text = text4;
					this.m_monthlyByDay_day_ListBox.SelectedValue = text6;
				}
				break;
			}
			if (num == -1)
			{
				switch (ruleData.EndDateRangeType)
				{
				case 1:
					this.m_endDateRangeType1_RadioButton.Checked = true;
					this.m_repeatInstances_TextBox.Text = ruleData.RepeatInstances.ToString(CultureInfo.InvariantCulture);
					break;
				case 2:
					this.m_endDateRangeType2_RadioButton.Checked = true;
					if (ruleData.HasEndDate)
					{
						this.m_windowEnd_DateTimeControl.SelectedDate = ruleData.EndDate;
					}
					break;
				default:
					this.m_endDateRangeType0_RadioButton.Checked = true;
					break;
				}
			}
			string text7 = this.BuildStartScript(text3, text, text2);
			string text8 = this.BuildBlockScript(ruleData);
			SPPageContentManager.RegisterStartupScript(this.Page, typeof(RecurrenceDataControl), "RecurrenceItemStartup_wssv3", text7);
			SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(RecurrenceDataControl), "RecurrenceItemBlock_wssv3", text8);
		}

		// Token: 0x06016184 RID: 90500 RVA: 0x00872E28 File Offset: 0x00871028
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			base.Render(output);
			output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[]
			{
				this.m_dailyRecurType0_RadioButton.ClientID,
				SPResource.GetString("DayFrequencyLabelText", new object[0])
			}));
			output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[]
			{
				this.m_dailyRecurType1_RadioButton.ClientID,
				SPResource.GetString("Day1FrequencyLabelText", new object[0])
			}));
			output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[]
			{
				this.m_monthlyRecurType0_RadioButton.ClientID,
				SPResource.GetString("MonthFrequency0LabelText", new object[0])
			}));
			output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[]
			{
				this.m_monthlyRecurType1_RadioButton.ClientID,
				SPResource.GetString("MonthFrequency1LabelText", new object[0])
			}));
			output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[]
			{
				this.m_yearlyRecurType0_RadioButton.ClientID,
				SPResource.GetString("DayFrequencyLabelText", new object[0])
			}));
			output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[]
			{
				this.m_yearlyRecurType1_RadioButton.ClientID,
				SPResource.GetString("MonthFrequency1LabelText", new object[0])
			}));
			output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[]
			{
				this.m_endDateRangeType0_RadioButton.ClientID,
				SPResource.GetString("endDateRange0LabelText", new object[0])
			}));
			output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[]
			{
				this.m_endDateRangeType1_RadioButton.ClientID,
				SPResource.GetString("endDateRange1LabelText", new object[0])
			}));
			output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[]
			{
				this.m_endDateRangeType2_RadioButton.ClientID,
				SPResource.GetString("endDateRange2LabelText", new object[0])
			}));
		}

		// Token: 0x06016185 RID: 90501 RVA: 0x00873080 File Offset: 0x00871280
		private RecurrenceDataControl.RuleData.RecurType getRecurType()
		{
			foreach (object obj in this.arr_RecurType)
			{
				RadioButton radioButton = (RadioButton)obj;
				if (radioButton.Checked)
				{
					return (RecurrenceDataControl.RuleData.RecurType)int.Parse(radioButton.Attributes["Value"]);
				}
			}
			return RecurrenceDataControl.RuleData.RecurType.None;
		}

		// Token: 0x06016186 RID: 90502 RVA: 0x008730F8 File Offset: 0x008712F8
		private void SetRecurType(int typeid)
		{
			string text = "recurrencePatternType" + typeid.ToString();
			foreach (object obj in this.arr_RecurType)
			{
				RadioButton radioButton = (RadioButton)obj;
				if (radioButton.ID == text)
				{
					radioButton.Checked = true;
					if (!radioButton.Visible)
					{
						radioButton.Visible = true;
						break;
					}
					break;
				}
			}
		}

		// Token: 0x06016187 RID: 90503 RVA: 0x00873184 File Offset: 0x00871384
		private string GetDivName(RecurrenceDataControl.RuleData xmlData)
		{
			if (xmlData.RecurrencePatternType != RecurrenceDataControl.RuleData.RecurType.None)
			{
				switch (xmlData.RecurrencePatternType)
				{
				case RecurrenceDataControl.RuleData.RecurType.Weekly:
					return "recurWeeklyDiv";
				case RecurrenceDataControl.RuleData.RecurType.Monthly:
					return "recurMonthlyDiv";
				case RecurrenceDataControl.RuleData.RecurType.Yearly:
					return "recurYearlyDiv";
				case RecurrenceDataControl.RuleData.RecurType.Custom:
					return "recurCustomDiv";
				}
			}
			return "recurDailyDiv";
		}

		// Token: 0x06016188 RID: 90504 RVA: 0x008731D8 File Offset: 0x008713D8
		private string BuildStartScript(string divName, string strDisplayType, string strWarning)
		{
			if (!string.IsNullOrEmpty(divName))
			{
				return string.Format(CultureInfo.InvariantCulture, "document.getElementById('{0}').style.display='{1}';\n{2}\n", new object[] { divName, strDisplayType, strWarning });
			}
			return null;
		}

		// Token: 0x06016189 RID: 90505 RVA: 0x00873214 File Offset: 0x00871414
		private string BuildBlockScript(RecurrenceDataControl.RuleData xmlData)
		{
			return null;
		}

		// Token: 0x0601618A RID: 90506 RVA: 0x00873218 File Offset: 0x00871418
		private bool ValidateNumber(string strNumber, int minValue, int maxValue)
		{
			if (string.IsNullOrEmpty(strNumber))
			{
				return false;
			}
			double num;
			try
			{
				num = (double)Convert.ToInt32(strNumber, CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
				return false;
			}
			catch (OverflowException)
			{
				return false;
			}
			return num >= (double)minValue && num <= (double)maxValue;
		}

		// Token: 0x0601618B RID: 90507 RVA: 0x00873274 File Offset: 0x00871474
		private void regenerateXMLData()
		{
			string text = null;
			StringWriter stringWriter = new StringWriter();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
			try
			{
				xmlTextWriter.WriteStartElement("recurrence");
				xmlTextWriter.WriteStartElement("rule");
				xmlTextWriter.WriteStartElement("firstDayOfWeek");
				xmlTextWriter.WriteString(RecurrenceDataControl.RuleData.Array_weekDayNames[(int)((UIntPtr)this.m_spContext.RegionalSettings.FirstDayOfWeek)]);
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteStartElement("repeat");
				switch (this.getRecurType())
				{
				case RecurrenceDataControl.RuleData.RecurType.None:
				case RecurrenceDataControl.RuleData.RecurType.Custom:
					throw new ArgumentException();
				case RecurrenceDataControl.RuleData.RecurType.Daily:
					xmlTextWriter.WriteStartElement("daily");
					if (this.m_dailyRecurType0_RadioButton.Checked)
					{
						xmlTextWriter.WriteAttributeString("dayFrequency", int.Parse(this.m_daily_dayFrequency_TextBox.Text, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
					}
					else
					{
						if (!this.m_dailyRecurType1_RadioButton.Checked)
						{
							throw new ArgumentException();
						}
						xmlTextWriter.WriteAttributeString("weekday", "TRUE");
					}
					xmlTextWriter.WriteEndElement();
					break;
				case RecurrenceDataControl.RuleData.RecurType.Weekly:
				{
					xmlTextWriter.WriteStartElement("weekly");
					int count = this.m_weekly_multiDays_CheckBoxList.Items.Count;
					for (int i = 0; i < count; i++)
					{
						if (this.m_weekly_multiDays_CheckBoxList.Items[i].Selected)
						{
							xmlTextWriter.WriteAttributeString(this.m_weekly_multiDays_CheckBoxList.Items[i].Value, "TRUE");
						}
					}
					xmlTextWriter.WriteAttributeString("weekFrequency", int.Parse(this.m_weekly_weekFrequency_TextBox.Text, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
					xmlTextWriter.WriteEndElement();
					break;
				}
				case RecurrenceDataControl.RuleData.RecurType.Monthly:
					if (this.m_monthlyRecurType0_RadioButton.Checked)
					{
						xmlTextWriter.WriteStartElement("monthly");
						xmlTextWriter.WriteAttributeString("monthFrequency", int.Parse(this.m_monthly_monthFrequency_TextBox.Text, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
						xmlTextWriter.WriteAttributeString("day", int.Parse(this.m_monthly_day_TextBox.Text, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
						xmlTextWriter.WriteEndElement();
					}
					else
					{
						if (!this.m_monthlyRecurType1_RadioButton.Checked)
						{
							throw new ArgumentException();
						}
						xmlTextWriter.WriteStartElement("monthlyByDay");
						xmlTextWriter.WriteAttributeString(this.m_monthlyByDay_day_ListBox.SelectedValue, "TRUE");
						xmlTextWriter.WriteAttributeString("weekdayOfMonth", this.m_monthlyByDay_weekDayOfMonth_ListBox.SelectedValue);
						xmlTextWriter.WriteAttributeString("monthFrequency", int.Parse(this.m_monthlyByDay_monthFrequency_TextBox.Text, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
						xmlTextWriter.WriteEndElement();
					}
					break;
				case RecurrenceDataControl.RuleData.RecurType.Yearly:
					if (this.m_yearlyRecurType0_RadioButton.Checked)
					{
						xmlTextWriter.WriteStartElement("yearly");
						xmlTextWriter.WriteAttributeString("yearFrequency", "1");
						xmlTextWriter.WriteAttributeString("month", int.Parse(this.m_yearly_month_ListBox.SelectedValue, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
						xmlTextWriter.WriteAttributeString("day", int.Parse(this.m_yearly_day_TextBox.Text, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
						xmlTextWriter.WriteEndElement();
					}
					else
					{
						if (!this.m_yearlyRecurType1_RadioButton.Checked)
						{
							throw new ArgumentException();
						}
						xmlTextWriter.WriteStartElement("yearlyByDay");
						xmlTextWriter.WriteAttributeString("yearFrequency", "1");
						xmlTextWriter.WriteAttributeString(this.m_yearlyByDay_day_ListBox.SelectedValue, "TRUE");
						xmlTextWriter.WriteAttributeString("weekdayOfMonth", this.m_yearlyByDay_weekDayOfMonth_ListBox.SelectedValue);
						xmlTextWriter.WriteAttributeString("month", this.m_yearlyByDay_month_ListBox.SelectedValue);
						xmlTextWriter.WriteEndElement();
					}
					break;
				}
				xmlTextWriter.WriteEndElement();
				if (this.m_endDateRangeType0_RadioButton.Checked)
				{
					xmlTextWriter.WriteStartElement("repeatForever");
					xmlTextWriter.WriteString("FALSE");
					xmlTextWriter.WriteEndElement();
				}
				else if (this.m_endDateRangeType1_RadioButton.Checked)
				{
					xmlTextWriter.WriteStartElement("repeatInstances");
					xmlTextWriter.WriteString(int.Parse(this.m_repeatInstances_TextBox.Text, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
					xmlTextWriter.WriteEndElement();
				}
				else
				{
					if (!this.m_endDateRangeType2_RadioButton.Checked)
					{
						throw new ArgumentException();
					}
					xmlTextWriter.WriteStartElement("windowEnd");
					DateTime dateTime = this.m_EndDate;
					if (this.m_EndDate == DateTime.MinValue)
					{
						dateTime = this.m_windowEnd_DateTimeControl.SelectedDate;
					}
					SPTimeZone sptimeZone = ((this.m_spContext != null) ? this.m_spContext.RegionalSettings.TimeZone : null);
					if (sptimeZone != null)
					{
						dateTime = sptimeZone.UTCToLocalTime(dateTime);
					}
					if (!this.m_bAllDayEvent && dateTime.Hour + dateTime.Minute == 0)
					{
						dateTime = dateTime.AddDays(1.0);
					}
					else if (!this.m_bAllDayEvent && sptimeZone != null)
					{
						dateTime = sptimeZone.LocalTimeToUTC(dateTime);
					}
					xmlTextWriter.WriteString(SPUtility.CreateISO8601DateTimeFromSystemDateTime(dateTime));
					xmlTextWriter.WriteEndElement();
				}
				xmlTextWriter.WriteEndElement();
				xmlTextWriter.WriteEndElement();
				text = stringWriter.ToString();
			}
			catch (ArgumentException)
			{
				text = null;
			}
			if (!string.IsNullOrEmpty(text))
			{
				this.m_RecurrenceXML = text;
			}
		}

		// Token: 0x0601618C RID: 90508 RVA: 0x008737CC File Offset: 0x008719CC
		private RecurrenceDataControl.ParseState MoveToNextState(RecurrenceDataControl.ParseState currState)
		{
			switch (currState)
			{
			case RecurrenceDataControl.ParseState.None:
				return RecurrenceDataControl.ParseState.Rule;
			case RecurrenceDataControl.ParseState.Rule:
				return RecurrenceDataControl.ParseState.Repeat;
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x0601618D RID: 90509 RVA: 0x008737F4 File Offset: 0x008719F4
		private RecurrenceDataControl.ParseState MoveToPreviousState(RecurrenceDataControl.ParseState currState, string closeTagName)
		{
			switch (currState)
			{
			case RecurrenceDataControl.ParseState.Rule:
				return RecurrenceDataControl.ParseState.Done;
			case RecurrenceDataControl.ParseState.Repeat:
				if (!(closeTagName == "repeat"))
				{
					return RecurrenceDataControl.ParseState.Repeat;
				}
				return RecurrenceDataControl.ParseState.Rule;
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x0601618E RID: 90510 RVA: 0x00873830 File Offset: 0x00871A30
		private bool parseXMLData(ref RecurrenceDataControl.RuleData xmlData)
		{
			if (string.IsNullOrEmpty(this.m_RecurrenceXML))
			{
				return true;
			}
			this.m_state = RecurrenceDataControl.ParseState.None;
			this.m_stateRepeatProcessed = false;
			this.m_stateDateRangeProcessed = false;
			this.m_stateFirstDayOfWeek = false;
			StringReader stringReader = new StringReader(this.m_RecurrenceXML);
			this.m_xmlReader = new XmlTextReader(stringReader);
			this.m_xmlReader.DtdProcessing = DtdProcessing.Prohibit;
			try
			{
				this.m_xmlReader.MoveToContent();
				while (this.m_xmlReader.Read())
				{
					if (((XmlNodeType.Element != this.m_xmlReader.NodeType || this.m_state != RecurrenceDataControl.ParseState.None) && (XmlNodeType.EndElement != this.m_xmlReader.NodeType || this.m_state != RecurrenceDataControl.ParseState.Done)) || !("recurrence" == this.m_xmlReader.Name))
					{
						if (XmlNodeType.Element == this.m_xmlReader.NodeType && this.m_state == RecurrenceDataControl.ParseState.None && "rule" == this.m_xmlReader.Name)
						{
							this.m_state = this.MoveToNextState(this.m_state);
						}
						else if (XmlNodeType.Element == this.m_xmlReader.NodeType && this.m_state == RecurrenceDataControl.ParseState.Rule && "firstDayOfWeek" == this.m_xmlReader.Name)
						{
							if (this.m_stateFirstDayOfWeek)
							{
								throw new ArgumentException();
							}
							this.m_stateFirstDayOfWeek = true;
							if (!this.m_xmlReader.Read())
							{
								throw new ArgumentException();
							}
							if (Array.IndexOf<string>(RecurrenceDataControl.RuleData.Array_weekDayNames, this.m_xmlReader.Value) < 0)
							{
								throw new ArgumentException();
							}
							if (!this.m_xmlReader.Read())
							{
								throw new ArgumentException();
							}
							if (XmlNodeType.EndElement != this.m_xmlReader.NodeType)
							{
								throw new ArgumentException();
							}
						}
						else if (XmlNodeType.Element == this.m_xmlReader.NodeType && this.m_state == RecurrenceDataControl.ParseState.Rule && "repeat" == this.m_xmlReader.Name)
						{
							this.m_state = this.MoveToNextState(this.m_state);
							this.parseRepeatTag(ref xmlData);
						}
						else if (XmlNodeType.Element == this.m_xmlReader.NodeType && this.m_state == RecurrenceDataControl.ParseState.Rule)
						{
							this.parseDateRange(ref xmlData, this.m_xmlReader.Name);
						}
						else
						{
							if (XmlNodeType.EndElement != this.m_xmlReader.NodeType)
							{
								throw new ArgumentException();
							}
							this.m_state = this.MoveToPreviousState(this.m_state, this.m_xmlReader.Name);
						}
					}
				}
			}
			catch
			{
			}
			finally
			{
				if (this.m_xmlReader != null)
				{
					this.m_xmlReader.Close();
				}
			}
			return this.m_state == RecurrenceDataControl.ParseState.Done && this.m_stateFirstDayOfWeek && this.m_stateDateRangeProcessed && this.m_stateRepeatProcessed;
		}

		// Token: 0x0601618F RID: 90511 RVA: 0x00873AF8 File Offset: 0x00871CF8
		private void parseDateRange(ref RecurrenceDataControl.RuleData xmlData, string name)
		{
			if (this.m_stateDateRangeProcessed)
			{
				throw new ArgumentException();
			}
			this.m_stateDateRangeProcessed = true;
			if (name != null)
			{
				if (!(name == "windowEnd"))
				{
					if (!(name == "repeatForever"))
					{
						if (!(name == "repeatInstances"))
						{
							goto IL_0170;
						}
						xmlData.EndDateRangeType = 1;
						if (!this.m_xmlReader.Read())
						{
							throw new ArgumentException();
						}
						xmlData.RepeatInstances = int.Parse(this.m_xmlReader.Value);
						if (!this.m_xmlReader.Read())
						{
							throw new ArgumentException();
						}
						if (XmlNodeType.EndElement != this.m_xmlReader.NodeType)
						{
							throw new ArgumentException();
						}
					}
					else
					{
						xmlData.EndDateRangeType = 0;
						if (!this.m_xmlReader.Read())
						{
							throw new ArgumentException();
						}
						if (this.m_xmlReader.Value.ToUpperInvariant() != "FALSE")
						{
							throw new ArgumentException();
						}
						if (!this.m_xmlReader.Read())
						{
							throw new ArgumentException();
						}
						if (XmlNodeType.EndElement != this.m_xmlReader.NodeType)
						{
							throw new ArgumentException();
						}
					}
				}
				else
				{
					xmlData.EndDateRangeType = 2;
					xmlData.HasEndDate = true;
					if (!this.m_xmlReader.Read())
					{
						throw new ArgumentException();
					}
					xmlData.EndDate = SPUtility.CreateDateTimeFromISO8601DateTimeString(this.m_xmlReader.Value);
					if (!this.m_xmlReader.Read())
					{
						throw new ArgumentException();
					}
					if (XmlNodeType.EndElement != this.m_xmlReader.NodeType)
					{
						throw new ArgumentException();
					}
				}
				return;
			}
			IL_0170:
			throw new ArgumentException();
		}

		// Token: 0x06016190 RID: 90512 RVA: 0x00873C7C File Offset: 0x00871E7C
		private void parseRepeatTag(ref RecurrenceDataControl.RuleData xmlData)
		{
			bool flag = false;
			bool flag2 = false;
			if (!this.m_xmlReader.Read())
			{
				throw new ArgumentException();
			}
			if (this.m_state != RecurrenceDataControl.ParseState.Repeat || this.m_stateRepeatProcessed)
			{
				throw new ArgumentException();
			}
			this.m_stateRepeatProcessed = true;
			if (!this.m_xmlReader.HasAttributes)
			{
				throw new ArgumentException();
			}
			string name;
			switch (name = this.m_xmlReader.Name)
			{
			case "daily":
				xmlData.RecurrencePatternType = RecurrenceDataControl.RuleData.RecurType.Daily;
				while (this.m_xmlReader.MoveToNextAttribute())
				{
					string name2;
					if ((name2 = this.m_xmlReader.Name) != null)
					{
						if (name2 == "dayFrequency")
						{
							xmlData.Daily_dayFrequency = int.Parse(this.m_xmlReader.Value);
							xmlData.DailyRecurType = 0;
							continue;
						}
						if (name2 == "weekday")
						{
							xmlData.DailyRecurType = 1;
							continue;
						}
					}
					throw new ArgumentException();
				}
				return;
			case "weekly":
				xmlData.RecurrencePatternType = RecurrenceDataControl.RuleData.RecurType.Weekly;
				while (this.m_xmlReader.MoveToNextAttribute())
				{
					string name3;
					if ((name3 = this.m_xmlReader.Name) != null && name3 == "weekFrequency")
					{
						xmlData.Weekly_weekFrequency = int.Parse(this.m_xmlReader.Value);
					}
					else
					{
						if (Array.IndexOf<string>(RecurrenceDataControl.RuleData.Array_weekDayNames, this.m_xmlReader.Name) < 0 || !("TRUE" == this.m_xmlReader.Value.ToUpperInvariant()))
						{
							throw new ArgumentException();
						}
						xmlData.Weekly_multiDays.Add(this.m_xmlReader.Name);
					}
				}
				return;
			case "monthly":
				xmlData.RecurrencePatternType = RecurrenceDataControl.RuleData.RecurType.Monthly;
				xmlData.MonthlyRecurType = 0;
				while (this.m_xmlReader.MoveToNextAttribute())
				{
					string name4;
					if ((name4 = this.m_xmlReader.Name) != null)
					{
						if (name4 == "monthFrequency")
						{
							xmlData.Monthly_monthFrequency = int.Parse(this.m_xmlReader.Value);
							continue;
						}
						if (name4 == "day")
						{
							xmlData.Monthly_day = int.Parse(this.m_xmlReader.Value);
							continue;
						}
					}
					throw new ArgumentException();
				}
				return;
			case "monthlyByDay":
				xmlData.RecurrencePatternType = RecurrenceDataControl.RuleData.RecurType.Monthly;
				xmlData.MonthlyRecurType = 1;
				while (this.m_xmlReader.MoveToNextAttribute())
				{
					string name5;
					if ((name5 = this.m_xmlReader.Name) != null)
					{
						if (name5 == "weekdayOfMonth")
						{
							xmlData.MonthlyByDay_weekdayOfMonth = this.m_xmlReader.Value;
							continue;
						}
						if (name5 == "monthFrequency")
						{
							xmlData.MonthlyByDay_monthFrequency = int.Parse(this.m_xmlReader.Value);
							continue;
						}
					}
					if (Array.IndexOf<string>(RecurrenceDataControl.RuleData.Array_weekDayNamesExtended, this.m_xmlReader.Name) < 0 || !("TRUE" == this.m_xmlReader.Value.ToUpperInvariant()) || flag)
					{
						throw new ArgumentException();
					}
					xmlData.MonthlyByDay_day = this.m_xmlReader.Name;
					flag = true;
				}
				return;
			case "yearly":
				xmlData.RecurrencePatternType = RecurrenceDataControl.RuleData.RecurType.Yearly;
				xmlData.YearlyRecurType = 0;
				while (this.m_xmlReader.MoveToNextAttribute())
				{
					string name6;
					if ((name6 = this.m_xmlReader.Name) != null)
					{
						if (name6 == "yearFrequency")
						{
							xmlData.YearFrequency = int.Parse(this.m_xmlReader.Value);
							continue;
						}
						if (name6 == "month")
						{
							xmlData.YearMonth = int.Parse(this.m_xmlReader.Value);
							continue;
						}
						if (name6 == "day")
						{
							xmlData.YearDay = int.Parse(this.m_xmlReader.Value);
							continue;
						}
					}
					throw new ArgumentException();
				}
				return;
			case "yearlyByDay":
				xmlData.RecurrencePatternType = RecurrenceDataControl.RuleData.RecurType.Yearly;
				xmlData.YearlyRecurType = 1;
				while (this.m_xmlReader.MoveToNextAttribute())
				{
					string name7;
					if ((name7 = this.m_xmlReader.Name) != null)
					{
						if (name7 == "yearFrequency")
						{
							xmlData.YearFrequency = int.Parse(this.m_xmlReader.Value);
							continue;
						}
						if (name7 == "weekdayOfMonth")
						{
							xmlData.YearlyByDay_weekdayOfMonth = this.m_xmlReader.Value;
							continue;
						}
						if (name7 == "month")
						{
							xmlData.YearlyByDay_month = int.Parse(this.m_xmlReader.Value);
							continue;
						}
					}
					if (Array.IndexOf<string>(RecurrenceDataControl.RuleData.Array_weekDayNamesExtended, this.m_xmlReader.Name) < 0 || !("TRUE" == this.m_xmlReader.Value.ToUpperInvariant()) || flag2)
					{
						throw new ArgumentException();
					}
					xmlData.YearlyByDay_day = this.m_xmlReader.Name;
					flag2 = true;
				}
				return;
			}
			throw new ArgumentException();
		}

		// Token: 0x0400E26D RID: 57965
		private string m_RecurrenceXML;

		// Token: 0x0400E26E RID: 57966
		private SPCalendarType m_CalendarType;

		// Token: 0x0400E26F RID: 57967
		private int m_TimeZoneID = -1;

		// Token: 0x0400E270 RID: 57968
		private string m_ArgumentException_CorruptedRecurrenceDataTemplate = SPResource.GetString("CorruptedRecurrenceDataTemplate", new object[0]);

		// Token: 0x0400E271 RID: 57969
		private SPContext m_spContext;

		// Token: 0x0400E272 RID: 57970
		private TemplateContainer m_templateContainer;

		// Token: 0x0400E273 RID: 57971
		private DateTime m_StartDate = DateTime.MinValue;

		// Token: 0x0400E274 RID: 57972
		private bool m_bHasStartDate;

		// Token: 0x0400E275 RID: 57973
		private DateTime m_EndDate = DateTime.MinValue;

		// Token: 0x0400E276 RID: 57974
		private bool m_bHasEndDate;

		// Token: 0x0400E277 RID: 57975
		private bool m_bAllDayEvent;

		// Token: 0x0400E278 RID: 57976
		private RadioButton m_recurrencePatternType2_RadioButton;

		// Token: 0x0400E279 RID: 57977
		private RadioButton m_recurrencePatternType3_RadioButton;

		// Token: 0x0400E27A RID: 57978
		private RadioButton m_recurrencePatternType4_RadioButton;

		// Token: 0x0400E27B RID: 57979
		private RadioButton m_recurrencePatternType5_RadioButton;

		// Token: 0x0400E27C RID: 57980
		private RadioButton m_recurrencePatternType6_RadioButton;

		// Token: 0x0400E27D RID: 57981
		private ArrayList arr_RecurType = new ArrayList();

		// Token: 0x0400E27E RID: 57982
		private TextBox m_daily_dayFrequency_TextBox;

		// Token: 0x0400E27F RID: 57983
		private RadioButton m_dailyRecurType0_RadioButton;

		// Token: 0x0400E280 RID: 57984
		private RadioButton m_dailyRecurType1_RadioButton;

		// Token: 0x0400E281 RID: 57985
		private TextBox m_weekly_weekFrequency_TextBox;

		// Token: 0x0400E282 RID: 57986
		private CheckBoxList m_weekly_multiDays_CheckBoxList;

		// Token: 0x0400E283 RID: 57987
		private RadioButton m_monthlyRecurType0_RadioButton;

		// Token: 0x0400E284 RID: 57988
		private RadioButton m_monthlyRecurType1_RadioButton;

		// Token: 0x0400E285 RID: 57989
		private TextBox m_monthly_day_TextBox;

		// Token: 0x0400E286 RID: 57990
		private TextBox m_monthly_monthFrequency_TextBox;

		// Token: 0x0400E287 RID: 57991
		private ListBox m_monthlyByDay_weekDayOfMonth_ListBox;

		// Token: 0x0400E288 RID: 57992
		private ListBox m_monthlyByDay_day_ListBox;

		// Token: 0x0400E289 RID: 57993
		private TextBox m_monthlyByDay_monthFrequency_TextBox;

		// Token: 0x0400E28A RID: 57994
		private RadioButton m_yearlyRecurType0_RadioButton;

		// Token: 0x0400E28B RID: 57995
		private RadioButton m_yearlyRecurType1_RadioButton;

		// Token: 0x0400E28C RID: 57996
		private TextBox m_yearly_day_TextBox;

		// Token: 0x0400E28D RID: 57997
		private ListBox m_yearly_month_ListBox;

		// Token: 0x0400E28E RID: 57998
		private ListBox m_yearlyByDay_day_ListBox;

		// Token: 0x0400E28F RID: 57999
		private ListBox m_yearlyByDay_weekDayOfMonth_ListBox;

		// Token: 0x0400E290 RID: 58000
		private ListBox m_yearlyByDay_month_ListBox;

		// Token: 0x0400E291 RID: 58001
		private DateTimeControl m_windowStart_DateTimeControl;

		// Token: 0x0400E292 RID: 58002
		private DateTimeControl m_windowEnd_DateTimeControl;

		// Token: 0x0400E293 RID: 58003
		private RadioButton m_endDateRangeType0_RadioButton;

		// Token: 0x0400E294 RID: 58004
		private RadioButton m_endDateRangeType1_RadioButton;

		// Token: 0x0400E295 RID: 58005
		private RadioButton m_endDateRangeType2_RadioButton;

		// Token: 0x0400E296 RID: 58006
		private TextBox m_repeatInstances_TextBox;

		// Token: 0x0400E297 RID: 58007
		private string m_TemplateName;

		// Token: 0x0400E298 RID: 58008
		private ITemplate m_Template;

		// Token: 0x0400E299 RID: 58009
		private string m_errorMessage;

		// Token: 0x0400E29A RID: 58010
		private bool m_bIsValid = true;

		// Token: 0x0400E29B RID: 58011
		private int m_minValue = 1;

		// Token: 0x0400E29C RID: 58012
		private int m_maxFrequencyValue = 255;

		// Token: 0x0400E29D RID: 58013
		private int m_maxDaysValue = 31;

		// Token: 0x0400E29E RID: 58014
		private int m_maxMonthsValue = 12;

		// Token: 0x0400E29F RID: 58015
		private int m_maxTimesValue = 999;

		// Token: 0x0400E2A0 RID: 58016
		private RecurrenceDataControl.ParseState m_state;

		// Token: 0x0400E2A1 RID: 58017
		private bool m_stateRepeatProcessed;

		// Token: 0x0400E2A2 RID: 58018
		private bool m_stateDateRangeProcessed;

		// Token: 0x0400E2A3 RID: 58019
		private bool m_stateFirstDayOfWeek;

		// Token: 0x0400E2A4 RID: 58020
		private XmlTextReader m_xmlReader;

		// Token: 0x0200232B RID: 9003
		private enum ParseState
		{
			// Token: 0x0400E2A6 RID: 58022
			None,
			// Token: 0x0400E2A7 RID: 58023
			Rule,
			// Token: 0x0400E2A8 RID: 58024
			Repeat,
			// Token: 0x0400E2A9 RID: 58025
			Done
		}

		// Token: 0x0200232C RID: 9004
		internal class RuleData
		{
			// Token: 0x06016192 RID: 90514 RVA: 0x00874230 File Offset: 0x00872430
			public void Reset()
			{
				this.RecurrencePatternType = RecurrenceDataControl.RuleData.RecurType.None;
				this.Daily_dayFrequency = -1;
				this.Weekly_weekFrequency = -1;
				this.Weekly_multiDays = null;
				this.MonthlyRecurType = -1;
				this.Monthly_day = -1;
				this.Monthly_monthFrequency = -1;
				this.MonthlyByDay_monthFrequency = -1;
				this.MonthlyByDay_day = string.Empty;
				this.YearlyRecurType = -1;
				this.YearFrequency = -1;
				this.YearMonth = -1;
				this.YearDay = -1;
				this.YearlyByDay_weekdayOfMonth = string.Empty;
				this.YearlyByDay_day = string.Empty;
				this.YearlyByDay_month = -1;
				this.EndDateRangeType = -1;
				this.RepeatInstances = -1;
				this.EndDate = DateTime.MinValue;
				this.HasEndDate = false;
			}

			// Token: 0x06016193 RID: 90515 RVA: 0x008742DC File Offset: 0x008724DC
			public bool Validate()
			{
				bool flag = false;
				switch (this.EndDateRangeType)
				{
				case 0:
					flag = !this.HasEndDate && this.RepeatInstances == -1;
					break;
				case 1:
					flag = !this.HasEndDate && this.RepeatInstances > 0;
					break;
				case 2:
					flag = this.HasEndDate && this.RepeatInstances == -1;
					break;
				}
				switch (this.RecurrencePatternType)
				{
				case RecurrenceDataControl.RuleData.RecurType.Daily:
					switch (this.DailyRecurType)
					{
					case 0:
						return flag && this.Daily_dayFrequency > 0;
					case 1:
						return flag;
					default:
						return false;
					}
					break;
				case RecurrenceDataControl.RuleData.RecurType.Weekly:
					return flag && this.Weekly_weekFrequency > 0 && this.Weekly_multiDays.Count > 0;
				case RecurrenceDataControl.RuleData.RecurType.Monthly:
					switch (this.MonthlyRecurType)
					{
					case 0:
						return flag && this.Monthly_day > 0 && this.Monthly_day < 32 && this.Monthly_monthFrequency > 0;
					case 1:
						return flag && Array.IndexOf<string>(RecurrenceDataControl.RuleData.Array_dayOfWeek, this.MonthlyByDay_weekdayOfMonth) >= 0 && Array.IndexOf<string>(RecurrenceDataControl.RuleData.Array_weekDayNamesExtended, this.MonthlyByDay_day) >= 0 && this.MonthlyByDay_monthFrequency > 0;
					default:
						return false;
					}
					break;
				case RecurrenceDataControl.RuleData.RecurType.Yearly:
					switch (this.YearlyRecurType)
					{
					case 0:
						return flag && this.YearFrequency > 0 && this.YearMonth > 0 && this.YearMonth < 13 && this.YearDay > 0 && this.YearDay < 367;
					case 1:
						return flag && Array.IndexOf<string>(RecurrenceDataControl.RuleData.Array_dayOfWeek, this.YearlyByDay_weekdayOfMonth) >= 0 && this.YearlyByDay_month > 0 && this.YearlyByDay_month < 13 && Array.IndexOf<string>(RecurrenceDataControl.RuleData.Array_weekDayNamesExtended, this.YearlyByDay_day) >= 0;
					default:
						return false;
					}
					break;
				default:
					return false;
				}
			}

			// Token: 0x0400E2AA RID: 58026
			public static string[] Array_dayOfWeek = new string[] { "first", "second", "third", "fourth", "last" };

			// Token: 0x0400E2AB RID: 58027
			public static string[] Array_weekDayNames = new string[] { "su", "mo", "tu", "we", "th", "fr", "sa" };

			// Token: 0x0400E2AC RID: 58028
			public static string[] Array_weekDayNamesExtended = new string[] { "su", "mo", "tu", "we", "th", "fr", "sa", "day", "weekday", "weekend_day" };

			// Token: 0x0400E2AD RID: 58029
			public RecurrenceDataControl.RuleData.RecurType RecurrencePatternType = RecurrenceDataControl.RuleData.RecurType.None;

			// Token: 0x0400E2AE RID: 58030
			public int DailyRecurType = -1;

			// Token: 0x0400E2AF RID: 58031
			public int Daily_dayFrequency = -1;

			// Token: 0x0400E2B0 RID: 58032
			public int Weekly_weekFrequency = -1;

			// Token: 0x0400E2B1 RID: 58033
			public ArrayList Weekly_multiDays = new ArrayList();

			// Token: 0x0400E2B2 RID: 58034
			public int MonthlyRecurType = -1;

			// Token: 0x0400E2B3 RID: 58035
			public int Monthly_day = -1;

			// Token: 0x0400E2B4 RID: 58036
			public int Monthly_monthFrequency = -1;

			// Token: 0x0400E2B5 RID: 58037
			public string MonthlyByDay_weekdayOfMonth;

			// Token: 0x0400E2B6 RID: 58038
			public string MonthlyByDay_day;

			// Token: 0x0400E2B7 RID: 58039
			public int MonthlyByDay_monthFrequency = -1;

			// Token: 0x0400E2B8 RID: 58040
			public int YearlyRecurType = -1;

			// Token: 0x0400E2B9 RID: 58041
			public int YearFrequency = -1;

			// Token: 0x0400E2BA RID: 58042
			public int YearMonth = -1;

			// Token: 0x0400E2BB RID: 58043
			public int YearDay = -1;

			// Token: 0x0400E2BC RID: 58044
			public string YearlyByDay_weekdayOfMonth;

			// Token: 0x0400E2BD RID: 58045
			public string YearlyByDay_day;

			// Token: 0x0400E2BE RID: 58046
			public int YearlyByDay_month = -1;

			// Token: 0x0400E2BF RID: 58047
			public int EndDateRangeType = -1;

			// Token: 0x0400E2C0 RID: 58048
			public int RepeatInstances = -1;

			// Token: 0x0400E2C1 RID: 58049
			public DateTime StartDate = DateTime.MinValue;

			// Token: 0x0400E2C2 RID: 58050
			public bool HasStartDate;

			// Token: 0x0400E2C3 RID: 58051
			public DateTime EndDate = DateTime.MinValue;

			// Token: 0x0400E2C4 RID: 58052
			public bool HasEndDate;

			// Token: 0x0200232D RID: 9005
			public enum RecurType
			{
				// Token: 0x0400E2C6 RID: 58054
				None = -1,
				// Token: 0x0400E2C7 RID: 58055
				Daily = 2,
				// Token: 0x0400E2C8 RID: 58056
				Weekly,
				// Token: 0x0400E2C9 RID: 58057
				Monthly,
				// Token: 0x0400E2CA RID: 58058
				Yearly,
				// Token: 0x0400E2CB RID: 58059
				Custom
			}
		}
	}
}
