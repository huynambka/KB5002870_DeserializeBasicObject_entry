using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022A5 RID: 8869
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class DateTimeField : BaseFieldControl
	{
		// Token: 0x17006791 RID: 26513
		// (get) Token: 0x06015C6D RID: 89197 RVA: 0x00856FB4 File Offset: 0x008551B4
		// (set) Token: 0x06015C6E RID: 89198 RVA: 0x00857048 File Offset: 0x00855248
		public override object Value
		{
			get
			{
				this.EnsureChildControls();
				SPTimeZone timeZone = base.ItemContext.RegionalSettings.TimeZone;
				if (this.m_dateTimeControl == null || (this.m_dateTimeControl.IsDateEmpty && !this.m_dateTimeControl.HasSelectedDate))
				{
					return null;
				}
				if (this.TimeOnly)
				{
					return this.m_dateTimeControl.GetSelectedTime();
				}
				if (this.m_dateTimeControl.SelectedDate == DateTime.MaxValue)
				{
					return null;
				}
				DateTime selectedDate = this.m_dateTimeControl.SelectedDate;
				return timeZone.UTCToLocalTime(selectedDate);
			}
			set
			{
				if (value != null)
				{
					this.EnsureChildControls();
					SPTimeZone timeZone = base.ItemContext.RegionalSettings.TimeZone;
					DateTime dateTime = timeZone.LocalTimeToUTC((DateTime)value);
					this.m_dateTimeControl.SelectedDate = dateTime;
					if ((this.Page == null || (this.Page != null && !this.Page.IsPostBack)) && base.ControlMode == SPControlMode.New && base.List != null && base.List.BaseTemplate == SPListTemplateType.Events)
					{
						this.m_dateTimeControl.SelectedDate = this.GetNewDateTime(dateTime);
					}
				}
			}
		}

		// Token: 0x17006792 RID: 26514
		// (get) Token: 0x06015C6F RID: 89199 RVA: 0x008570D8 File Offset: 0x008552D8
		public RecurrenceField RecurrenceField
		{
			get
			{
				if (this.m_RecurrenceField != null)
				{
					return this.m_RecurrenceField;
				}
				foreach (object obj in base.FieldControlCollection)
				{
					Control control = (Control)obj;
					this.m_RecurrenceField = control as RecurrenceField;
					if (this.m_RecurrenceField != null)
					{
						break;
					}
				}
				return this.m_RecurrenceField;
			}
		}

		// Token: 0x17006793 RID: 26515
		// (get) Token: 0x06015C70 RID: 89200 RVA: 0x00857154 File Offset: 0x00855354
		private bool IsRecurrence
		{
			get
			{
				if (this.m_isRecurrence == null)
				{
					this.m_isRecurrence = new bool?(false);
					foreach (object obj in base.FieldControlCollection)
					{
						Control control = (Control)obj;
						RecurrenceField recurrenceField = control as RecurrenceField;
						if (recurrenceField != null)
						{
							recurrenceField.UpdateFieldValueInItem();
							RecurrenceDataControl recurrenceDataControl = (RecurrenceDataControl)recurrenceField.TemplateContainer.FindControl("RecurrenceDataField");
							if (recurrenceDataControl.Visible)
							{
								this.m_isRecurrence = new bool?(true);
								break;
							}
							break;
						}
					}
				}
				return this.m_isRecurrence.GetValueOrDefault();
			}
		}

		// Token: 0x06015C71 RID: 89201 RVA: 0x0085720C File Offset: 0x0085540C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			this.Validate(false);
		}

		// Token: 0x06015C72 RID: 89202 RVA: 0x00857218 File Offset: 0x00855418
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Validate(bool validateMemberControl)
		{
			if (base.ControlMode == SPControlMode.Display || !base.IsValid)
			{
				return;
			}
			base.Validate();
			if (validateMemberControl && this.m_dateTimeControl != null)
			{
				this.m_dateTimeControl.Validate();
			}
			if (base.List != null && base.List.BaseTemplate == SPListTemplateType.Events && this.Field.Id == SPBuiltInFieldId.EndDate && base.IsValid && !this.IsRecurrence)
			{
				DateTime? dateTime = null;
				DateTime dateValue = this.GetDateValue(this);
				foreach (object obj in base.FieldControlCollection)
				{
					Control control = (Control)obj;
					DateTimeField dateTimeField = control as DateTimeField;
					if (dateTimeField != null && dateTimeField.Field.Id == SPBuiltInFieldId.StartDate)
					{
						dateTime = new DateTime?(this.GetDateValue(dateTimeField));
					}
				}
				if (dateTime != null && dateValue < dateTime)
				{
					base.IsValid = false;
					base.ErrorMessage = SPResource.GetString("StartDateAfterEndDate", new object[0]);
				}
			}
		}

		// Token: 0x06015C73 RID: 89203 RVA: 0x00857374 File Offset: 0x00855574
		private DateTime GetDateValue(DateTimeField fieldControl)
		{
			object obj = null;
			if (this.Page != null && this.Page.IsPostBack)
			{
				obj = fieldControl.Value;
			}
			if (obj == null)
			{
				obj = fieldControl.ItemFieldValue;
			}
			if (obj != null && !(obj is DateTime))
			{
				throw new ArgumentException(SPResource.GetString("DateTimeFieldInvalidValue", new object[0]));
			}
			return (DateTime)obj;
		}

		// Token: 0x06015C74 RID: 89204 RVA: 0x008573D0 File Offset: 0x008555D0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (base.ControlMode != SPControlMode.Display && base.List.BaseTemplate == SPListTemplateType.Events)
			{
				bool flag = !this.Page.IsPostBack && base.ControlMode == SPControlMode.New;
				ScriptLink.RegisterOnDemand(this.Page, "SP.UI.ApplicationPages.Calendar.js", false);
				string text = "function _spAttachDateTimeFields(a1, a2, a3, a4){var fn = function(){SP.UI.ApplicationPages.DateTimeFields.ensureInstance();" + (flag ? "SP.UI.ApplicationPages.DateTimeFields.init(a1, a2, a3, a4);" : string.Empty) + "};var defd;try {defd = typeof(SP.UI.ApplicationPages.DateTimeFields);} catch (e) {defd = 'undefined'}EnsureScript('SP.UI.ApplicationPages.Calendar.js', defd, fn );}_spBodyOnLoadFunctionNames.push('_spAttachDateTimeFields');";
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(DateTimeField), "DateTimeField_Script", text);
			}
			if (!this.Page.IsPostBack)
			{
				DateTime dateTime = SPUtility.ComputeUniqueFieldDateTime(base.List, this.Field, base.ItemContext.ListItem, base.ControlMode, base.ItemContext.RegionalSettings);
				if (dateTime != DateTime.MinValue)
				{
					this.m_dateTimeControl.SelectedDate = dateTime;
				}
			}
		}

		// Token: 0x17006794 RID: 26516
		// (get) Token: 0x06015C75 RID: 89205 RVA: 0x008574B5 File Offset: 0x008556B5
		// (set) Token: 0x06015C76 RID: 89206 RVA: 0x008574C8 File Offset: 0x008556C8
		public bool TimeOnly
		{
			get
			{
				this.EnsureChildControls();
				return this.m_dateTimeControl.TimeOnly;
			}
			set
			{
				this.EnsureChildControls();
				this.m_dateTimeControl.TimeOnly = value;
			}
		}

		// Token: 0x17006795 RID: 26517
		// (get) Token: 0x06015C77 RID: 89207 RVA: 0x008574DC File Offset: 0x008556DC
		// (set) Token: 0x06015C78 RID: 89208 RVA: 0x008574EF File Offset: 0x008556EF
		public bool DateOnly
		{
			get
			{
				this.EnsureChildControls();
				return this.m_dateTimeControl.DateOnly;
			}
			set
			{
				this.EnsureChildControls();
				this.m_dateTimeControl.DateOnly = value;
			}
		}

		// Token: 0x17006796 RID: 26518
		// (get) Token: 0x06015C79 RID: 89209 RVA: 0x00857503 File Offset: 0x00855703
		protected override string DefaultTemplateName
		{
			get
			{
				return "DateTimeField";
			}
		}

		// Token: 0x06015C7A RID: 89210 RVA: 0x0085750A File Offset: 0x0085570A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			if (base.InDesign)
			{
				return;
			}
			this.EnsureChildControls();
			if (this.m_dateTimeControl != null)
			{
				this.m_dateTimeControl.Focus();
			}
		}

		// Token: 0x06015C7B RID: 89211 RVA: 0x00857530 File Offset: 0x00855730
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (base.IsFieldValueCached)
			{
				base.CreateChildControls();
				return;
			}
			SPFieldDateTime spfieldDateTime = (SPFieldDateTime)this.Field;
			if (spfieldDateTime == null)
			{
				return;
			}
			base.CreateChildControls();
			if (base.ControlMode == SPControlMode.Display)
			{
				return;
			}
			this.m_dateTimeControl = (DateTimeControl)this.TemplateContainer.FindControl("DateTimeField");
			if (this.m_dateTimeControl == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", new object[] { "DateTimeField" }));
			}
			this.m_dateTimeControl.TabIndex = this.TabIndex;
			this.m_dateTimeControl.LocaleId = (int)base.ItemContext.RegionalSettings.LocaleId;
			this.m_dateTimeControl.TimeZoneID = (int)base.ItemContext.RegionalSettings.TimeZone.ID;
			this.m_dateTimeControl.UseTimeZoneAdjustment = true;
			this.m_dateTimeControl.HijriAdjustment = (int)base.ItemContext.RegionalSettings.AdjustHijriDays;
			this.m_dateTimeControl.HoursMode24 = base.ItemContext.RegionalSettings.Time24;
			this.m_dateTimeControl.FirstDayOfWeek = (int)base.ItemContext.RegionalSettings.FirstDayOfWeek;
			this.m_dateTimeControl.FirstWeekOfYear = base.ItemContext.RegionalSettings.FirstWeekOfYear;
			this.m_dateTimeControl.ShowWeekNumber = base.ItemContext.RegionalSettings.ShowWeeks;
			this.m_dateTimeControl.DateOnly = spfieldDateTime.DisplayFormat == SPDateTimeFieldFormatType.DateOnly;
			if (spfieldDateTime.HasExternalDataSource)
			{
				this.m_dateTimeControl.HonorSecondsAndMilliseconds = true;
			}
			if (base.ItemContext.Web != null && base.ItemContext.Web.ServerRelativeUrl != "/")
			{
				this.m_dateTimeControl.DatePickerFrameUrl = base.ItemContext.Web.ServerRelativeUrl + this.m_dateTimeControl.DatePickerFrameUrl;
			}
			if (spfieldDateTime.CalendarType != SPCalendarType.None)
			{
				this.m_dateTimeControl.Calendar = spfieldDateTime.CalendarType;
			}
			else
			{
				this.m_dateTimeControl.Calendar = (SPCalendarType)base.ItemContext.RegionalSettings.CalendarType;
			}
			if (spfieldDateTime.Required)
			{
				this.m_dateTimeControl.IsRequiredField = true;
			}
			if (string.IsNullOrEmpty(this.m_dateTimeControl.ToolTip))
			{
				this.m_dateTimeControl.ToolTip = base.FieldTitle;
			}
		}

		// Token: 0x06015C7C RID: 89212 RVA: 0x00857778 File Offset: 0x00855978
		private DateTime GetNewDateTime(DateTime defaultDate)
		{
			string selectedDateFromSource = SPUtility.GetSelectedDateFromSource(this.Context.Request, this.Web, true);
			string selectedTimeFromSource = SPUtility.GetSelectedTimeFromSource(this.Context.Request, true);
			if (!string.IsNullOrEmpty(selectedDateFromSource) || !string.IsNullOrEmpty(selectedTimeFromSource))
			{
				int num = 0;
				int num2 = 0;
				bool flag = true;
				SPFieldDateTime spfieldDateTime = (SPFieldDateTime)this.Field;
				SPCalendarType spcalendarType;
				if (spfieldDateTime.CalendarType != SPCalendarType.None)
				{
					spcalendarType = spfieldDateTime.CalendarType;
				}
				else
				{
					spcalendarType = (SPCalendarType)base.ItemContext.RegionalSettings.CalendarType;
				}
				SPTimeZone timeZone = base.ItemContext.RegionalSettings.TimeZone;
				DateTime utcNow = DateTime.UtcNow;
				DateTime dateTime = timeZone.UTCToLocalTime(utcNow);
				TimeSpan timeSpan = dateTime.Subtract(utcNow);
				DateOptions dateOptions = new DateOptions(base.ItemContext.RegionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture), spcalendarType, null, base.ItemContext.RegionalSettings.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture), base.ItemContext.RegionalSettings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), timeSpan.ToString(), selectedDateFromSource);
				if (string.IsNullOrEmpty(selectedTimeFromSource))
				{
					num = dateTime.Hour;
					num2 = dateTime.Minute;
				}
				else
				{
					Regex regex = new Regex("(:)");
					string[] array = regex.Split(selectedTimeFromSource);
					num = int.Parse(array[0], CultureInfo.InvariantCulture);
					num2 = int.Parse(array[2], CultureInfo.InvariantCulture);
					flag = false;
					if (num < 0 || num > 23 || num2 < 0 || num2 > 59)
					{
						num = dateTime.Hour;
						num2 = dateTime.Minute;
						flag = true;
					}
				}
				SimpleDate selectedDate = dateOptions.SelectedDate;
				if (spcalendarType != SPCalendarType.Gregorian)
				{
					try
					{
						int num3 = SPIntlCal.LocalToJulianDay(spcalendarType, ref selectedDate, (int)base.ItemContext.RegionalSettings.AdjustHijriDays);
						SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, num3, ref selectedDate);
					}
					catch (ArgumentException)
					{
						return defaultDate;
					}
				}
				DateTime dateTime2 = new DateTime(selectedDate.Year, selectedDate.Month, selectedDate.Day, num, num2, 0, new GregorianCalendar());
				dateTime2 = timeZone.LocalTimeToUTC(dateTime2);
				if (flag)
				{
					dateTime2 = dateTime2.AddHours(1.0);
				}
				return new DateTime(dateTime2.Year, dateTime2.Month, dateTime2.Day, dateTime2.Hour, flag ? 0 : dateTime2.Minute, 0, new GregorianCalendar());
			}
			return defaultDate;
		}

		// Token: 0x0400E02C RID: 57388
		private DateTimeControl m_dateTimeControl;

		// Token: 0x0400E02D RID: 57389
		private RecurrenceField m_RecurrenceField;

		// Token: 0x0400E02E RID: 57390
		private bool? m_isRecurrence;
	}
}
