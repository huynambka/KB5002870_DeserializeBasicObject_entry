using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DateTimeField : BaseFieldControl
{
	private DateTimeControl m_dateTimeControl;

	private RecurrenceField m_RecurrenceField;

	private bool? m_isRecurrence;

	public override object Value
	{
		get
		{
			EnsureChildControls();
			SPTimeZone timeZone = base.ItemContext.RegionalSettings.TimeZone;
			if (m_dateTimeControl == null || (m_dateTimeControl.IsDateEmpty && !m_dateTimeControl.HasSelectedDate))
			{
				return null;
			}
			if (TimeOnly)
			{
				return m_dateTimeControl.GetSelectedTime();
			}
			if (m_dateTimeControl.SelectedDate == DateTime.MaxValue)
			{
				return null;
			}
			DateTime selectedDate = m_dateTimeControl.SelectedDate;
			return timeZone.UTCToLocalTime(selectedDate);
		}
		set
		{
			if (value != null)
			{
				EnsureChildControls();
				SPTimeZone timeZone = base.ItemContext.RegionalSettings.TimeZone;
				DateTime dateTime = timeZone.LocalTimeToUTC((DateTime)value);
				m_dateTimeControl.SelectedDate = dateTime;
				if ((Page == null || (Page != null && !Page.IsPostBack)) && base.ControlMode == SPControlMode.New && base.List != null && base.List.BaseTemplate == SPListTemplateType.Events)
				{
					m_dateTimeControl.SelectedDate = GetNewDateTime(dateTime);
				}
			}
		}
	}

	public RecurrenceField RecurrenceField
	{
		get
		{
			if (m_RecurrenceField != null)
			{
				return m_RecurrenceField;
			}
			foreach (Control item in base.FieldControlCollection)
			{
				m_RecurrenceField = item as RecurrenceField;
				if (m_RecurrenceField != null)
				{
					break;
				}
			}
			return m_RecurrenceField;
		}
	}

	private bool IsRecurrence
	{
		get
		{
			if (!m_isRecurrence.HasValue)
			{
				m_isRecurrence = false;
				foreach (Control item in base.FieldControlCollection)
				{
					if (item is RecurrenceField recurrenceField)
					{
						recurrenceField.UpdateFieldValueInItem();
						RecurrenceDataControl recurrenceDataControl = (RecurrenceDataControl)recurrenceField.TemplateContainer.FindControl("RecurrenceDataField");
						if (recurrenceDataControl.Visible)
						{
							m_isRecurrence = true;
						}
						break;
					}
				}
			}
			return m_isRecurrence == true;
		}
	}

	public bool TimeOnly
	{
		get
		{
			EnsureChildControls();
			return m_dateTimeControl.TimeOnly;
		}
		set
		{
			EnsureChildControls();
			m_dateTimeControl.TimeOnly = value;
		}
	}

	public bool DateOnly
	{
		get
		{
			EnsureChildControls();
			return m_dateTimeControl.DateOnly;
		}
		set
		{
			EnsureChildControls();
			m_dateTimeControl.DateOnly = value;
		}
	}

	protected override string DefaultTemplateName => "DateTimeField";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Validate()
	{
		Validate(validateMemberControl: false);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Validate(bool validateMemberControl)
	{
		if (base.ControlMode == SPControlMode.Display || !base.IsValid)
		{
			return;
		}
		base.Validate();
		if (validateMemberControl && m_dateTimeControl != null)
		{
			m_dateTimeControl.Validate();
		}
		if (base.List == null || base.List.BaseTemplate != SPListTemplateType.Events || !(Field.Id == SPBuiltInFieldId.EndDate) || !base.IsValid || IsRecurrence)
		{
			return;
		}
		DateTime? dateTime = null;
		DateTime dateValue = GetDateValue(this);
		foreach (Control item in base.FieldControlCollection)
		{
			if (item is DateTimeField dateTimeField && dateTimeField.Field.Id == SPBuiltInFieldId.StartDate)
			{
				dateTime = GetDateValue(dateTimeField);
			}
		}
		if (dateTime.HasValue)
		{
			DateTime value = dateValue;
			DateTime? dateTime2 = dateTime;
			if (value < dateTime2)
			{
				base.IsValid = false;
				base.ErrorMessage = SPResource.GetString("StartDateAfterEndDate");
			}
		}
	}

	private DateTime GetDateValue(DateTimeField fieldControl)
	{
		object obj = null;
		if (Page != null && Page.IsPostBack)
		{
			obj = fieldControl.Value;
		}
		if (obj == null)
		{
			obj = fieldControl.ItemFieldValue;
		}
		if (obj != null && !(obj is DateTime))
		{
			throw new ArgumentException(SPResource.GetString("DateTimeFieldInvalidValue"));
		}
		return (DateTime)obj;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (base.ControlMode != SPControlMode.Display && base.List.BaseTemplate == SPListTemplateType.Events)
		{
			bool flag = !Page.IsPostBack && base.ControlMode == SPControlMode.New;
			ScriptLink.RegisterOnDemand(Page, "SP.UI.ApplicationPages.Calendar.js", localizable: false);
			string script = "function _spAttachDateTimeFields(a1, a2, a3, a4){var fn = function(){SP.UI.ApplicationPages.DateTimeFields.ensureInstance();" + (flag ? "SP.UI.ApplicationPages.DateTimeFields.init(a1, a2, a3, a4);" : string.Empty) + "};var defd;try {defd = typeof(SP.UI.ApplicationPages.DateTimeFields);} catch (e) {defd = 'undefined'}EnsureScript('SP.UI.ApplicationPages.Calendar.js', defd, fn );}_spBodyOnLoadFunctionNames.push('_spAttachDateTimeFields');";
			SPPageContentManager.RegisterStartupScript(Page, typeof(DateTimeField), "DateTimeField_Script", script);
		}
		if (!Page.IsPostBack)
		{
			DateTime dateTime = SPUtility.ComputeUniqueFieldDateTime(base.List, Field, base.ItemContext.ListItem, base.ControlMode, base.ItemContext.RegionalSettings);
			if (dateTime != DateTime.MinValue)
			{
				m_dateTimeControl.SelectedDate = dateTime;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		if (!base.InDesign)
		{
			EnsureChildControls();
			if (m_dateTimeControl != null)
			{
				m_dateTimeControl.Focus();
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.IsFieldValueCached)
		{
			base.CreateChildControls();
			return;
		}
		SPFieldDateTime sPFieldDateTime = (SPFieldDateTime)Field;
		if (sPFieldDateTime == null)
		{
			return;
		}
		base.CreateChildControls();
		if (base.ControlMode != SPControlMode.Display)
		{
			m_dateTimeControl = (DateTimeControl)TemplateContainer.FindControl("DateTimeField");
			if (m_dateTimeControl == null)
			{
				throw new ArgumentException(SPResource.GetString("InvalidControlTemplate", "DateTimeField"));
			}
			m_dateTimeControl.TabIndex = TabIndex;
			m_dateTimeControl.LocaleId = (int)base.ItemContext.RegionalSettings.LocaleId;
			m_dateTimeControl.TimeZoneID = base.ItemContext.RegionalSettings.TimeZone.ID;
			m_dateTimeControl.UseTimeZoneAdjustment = true;
			m_dateTimeControl.HijriAdjustment = base.ItemContext.RegionalSettings.AdjustHijriDays;
			m_dateTimeControl.HoursMode24 = base.ItemContext.RegionalSettings.Time24;
			m_dateTimeControl.FirstDayOfWeek = (int)base.ItemContext.RegionalSettings.FirstDayOfWeek;
			m_dateTimeControl.FirstWeekOfYear = base.ItemContext.RegionalSettings.FirstWeekOfYear;
			m_dateTimeControl.ShowWeekNumber = base.ItemContext.RegionalSettings.ShowWeeks;
			m_dateTimeControl.DateOnly = sPFieldDateTime.DisplayFormat == SPDateTimeFieldFormatType.DateOnly;
			if (sPFieldDateTime.HasExternalDataSource)
			{
				m_dateTimeControl.HonorSecondsAndMilliseconds = true;
			}
			if (base.ItemContext.Web != null && base.ItemContext.Web.ServerRelativeUrl != "/")
			{
				m_dateTimeControl.DatePickerFrameUrl = base.ItemContext.Web.ServerRelativeUrl + m_dateTimeControl.DatePickerFrameUrl;
			}
			if (sPFieldDateTime.CalendarType != SPCalendarType.None)
			{
				m_dateTimeControl.Calendar = sPFieldDateTime.CalendarType;
			}
			else
			{
				m_dateTimeControl.Calendar = (SPCalendarType)base.ItemContext.RegionalSettings.CalendarType;
			}
			if (sPFieldDateTime.Required)
			{
				m_dateTimeControl.IsRequiredField = true;
			}
			if (string.IsNullOrEmpty(m_dateTimeControl.ToolTip))
			{
				m_dateTimeControl.ToolTip = base.FieldTitle;
			}
		}
	}

	private DateTime GetNewDateTime(DateTime defaultDate)
	{
		string selectedDateFromSource = SPUtility.GetSelectedDateFromSource(Context.Request, Web, useSourceParameter: true);
		string selectedTimeFromSource = SPUtility.GetSelectedTimeFromSource(Context.Request, useSourceParameter: true);
		if (!string.IsNullOrEmpty(selectedDateFromSource) || !string.IsNullOrEmpty(selectedTimeFromSource))
		{
			int num = 0;
			int num2 = 0;
			bool flag = true;
			SPFieldDateTime sPFieldDateTime = (SPFieldDateTime)Field;
			SPCalendarType sPCalendarType = SPCalendarType.None;
			sPCalendarType = ((sPFieldDateTime.CalendarType == SPCalendarType.None) ? ((SPCalendarType)base.ItemContext.RegionalSettings.CalendarType) : sPFieldDateTime.CalendarType);
			SPTimeZone timeZone = base.ItemContext.RegionalSettings.TimeZone;
			DateTime utcNow = DateTime.UtcNow;
			DateTime dateTime = timeZone.UTCToLocalTime(utcNow);
			TimeSpan timeSpan = dateTime.Subtract(utcNow);
			DateOptions dateOptions = new DateOptions(base.ItemContext.RegionalSettings.LocaleId.ToString(CultureInfo.InvariantCulture), sPCalendarType, null, base.ItemContext.RegionalSettings.FirstDayOfWeek.ToString(CultureInfo.InvariantCulture), base.ItemContext.RegionalSettings.AdjustHijriDays.ToString(CultureInfo.InvariantCulture), timeSpan.ToString(), selectedDateFromSource);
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
			SimpleDate di = dateOptions.SelectedDate;
			if (sPCalendarType != SPCalendarType.Gregorian)
			{
				try
				{
					int jDay = SPIntlCal.LocalToJulianDay(sPCalendarType, ref di, base.ItemContext.RegionalSettings.AdjustHijriDays);
					SPIntlCal.JulianDayToLocal(SPCalendarType.Gregorian, jDay, ref di);
				}
				catch (ArgumentException)
				{
					return defaultDate;
				}
			}
			DateTime date = new DateTime(di.Year, di.Month, di.Day, num, num2, 0, new GregorianCalendar());
			date = timeZone.LocalTimeToUTC(date);
			if (flag)
			{
				date = date.AddHours(1.0);
			}
			return new DateTime(date.Year, date.Month, date.Day, date.Hour, (!flag) ? date.Minute : 0, 0, new GregorianCalendar());
		}
		return defaultDate;
	}
}
