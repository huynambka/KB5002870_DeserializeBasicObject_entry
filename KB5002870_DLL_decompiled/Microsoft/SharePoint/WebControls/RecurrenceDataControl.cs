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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class RecurrenceDataControl : SPCompositeControl
{
	private enum ParseState
	{
		None,
		Rule,
		Repeat,
		Done
	}

	internal class RuleData
	{
		public enum RecurType
		{
			None = -1,
			Daily = 2,
			Weekly = 3,
			Monthly = 4,
			Yearly = 5,
			Custom = 6
		}

		public static string[] Array_dayOfWeek = new string[5] { "first", "second", "third", "fourth", "last" };

		public static string[] Array_weekDayNames = new string[7] { "su", "mo", "tu", "we", "th", "fr", "sa" };

		public static string[] Array_weekDayNamesExtended = new string[10] { "su", "mo", "tu", "we", "th", "fr", "sa", "day", "weekday", "weekend_day" };

		public RecurType RecurrencePatternType = RecurType.None;

		public int DailyRecurType = -1;

		public int Daily_dayFrequency = -1;

		public int Weekly_weekFrequency = -1;

		public ArrayList Weekly_multiDays = new ArrayList();

		public int MonthlyRecurType = -1;

		public int Monthly_day = -1;

		public int Monthly_monthFrequency = -1;

		public string MonthlyByDay_weekdayOfMonth;

		public string MonthlyByDay_day;

		public int MonthlyByDay_monthFrequency = -1;

		public int YearlyRecurType = -1;

		public int YearFrequency = -1;

		public int YearMonth = -1;

		public int YearDay = -1;

		public string YearlyByDay_weekdayOfMonth;

		public string YearlyByDay_day;

		public int YearlyByDay_month = -1;

		public int EndDateRangeType = -1;

		public int RepeatInstances = -1;

		public DateTime StartDate = DateTime.MinValue;

		public bool HasStartDate;

		public DateTime EndDate = DateTime.MinValue;

		public bool HasEndDate;

		public void Reset()
		{
			RecurrencePatternType = RecurType.None;
			Daily_dayFrequency = -1;
			Weekly_weekFrequency = -1;
			Weekly_multiDays = null;
			MonthlyRecurType = -1;
			Monthly_day = -1;
			Monthly_monthFrequency = -1;
			MonthlyByDay_monthFrequency = -1;
			MonthlyByDay_day = string.Empty;
			YearlyRecurType = -1;
			YearFrequency = -1;
			YearMonth = -1;
			YearDay = -1;
			YearlyByDay_weekdayOfMonth = string.Empty;
			YearlyByDay_day = string.Empty;
			YearlyByDay_month = -1;
			EndDateRangeType = -1;
			RepeatInstances = -1;
			EndDate = DateTime.MinValue;
			HasEndDate = false;
		}

		public bool Validate()
		{
			bool flag = false;
			switch (EndDateRangeType)
			{
			case 0:
				flag = !HasEndDate && RepeatInstances == -1;
				break;
			case 1:
				flag = !HasEndDate && RepeatInstances > 0;
				break;
			case 2:
				flag = HasEndDate && RepeatInstances == -1;
				break;
			}
			switch (RecurrencePatternType)
			{
			case RecurType.Daily:
				switch (DailyRecurType)
				{
				case 0:
					if (flag)
					{
						return Daily_dayFrequency > 0;
					}
					return false;
				case 1:
					return flag;
				default:
					return false;
				}
			case RecurType.Weekly:
				if (flag && Weekly_weekFrequency > 0)
				{
					return Weekly_multiDays.Count > 0;
				}
				return false;
			case RecurType.Monthly:
				switch (MonthlyRecurType)
				{
				case 0:
					if (flag && Monthly_day > 0 && Monthly_day < 32)
					{
						return Monthly_monthFrequency > 0;
					}
					return false;
				case 1:
					if (flag && Array.IndexOf(Array_dayOfWeek, MonthlyByDay_weekdayOfMonth) >= 0 && Array.IndexOf(Array_weekDayNamesExtended, MonthlyByDay_day) >= 0)
					{
						return MonthlyByDay_monthFrequency > 0;
					}
					return false;
				default:
					return false;
				}
			case RecurType.Yearly:
				switch (YearlyRecurType)
				{
				case 0:
					if (flag && YearFrequency > 0 && YearMonth > 0 && YearMonth < 13 && YearDay > 0)
					{
						return YearDay < 367;
					}
					return false;
				case 1:
					if (flag && Array.IndexOf(Array_dayOfWeek, YearlyByDay_weekdayOfMonth) >= 0 && YearlyByDay_month > 0 && YearlyByDay_month < 13)
					{
						return Array.IndexOf(Array_weekDayNamesExtended, YearlyByDay_day) >= 0;
					}
					return false;
				default:
					return false;
				}
			default:
				return false;
			}
		}
	}

	private string m_RecurrenceXML;

	private SPCalendarType m_CalendarType;

	private int m_TimeZoneID = -1;

	private string m_ArgumentException_CorruptedRecurrenceDataTemplate = SPResource.GetString("CorruptedRecurrenceDataTemplate");

	private SPContext m_spContext;

	private TemplateContainer m_templateContainer;

	private DateTime m_StartDate = DateTime.MinValue;

	private bool m_bHasStartDate;

	private DateTime m_EndDate = DateTime.MinValue;

	private bool m_bHasEndDate;

	private bool m_bAllDayEvent;

	private RadioButton m_recurrencePatternType2_RadioButton;

	private RadioButton m_recurrencePatternType3_RadioButton;

	private RadioButton m_recurrencePatternType4_RadioButton;

	private RadioButton m_recurrencePatternType5_RadioButton;

	private RadioButton m_recurrencePatternType6_RadioButton;

	private ArrayList arr_RecurType = new ArrayList();

	private TextBox m_daily_dayFrequency_TextBox;

	private RadioButton m_dailyRecurType0_RadioButton;

	private RadioButton m_dailyRecurType1_RadioButton;

	private TextBox m_weekly_weekFrequency_TextBox;

	private CheckBoxList m_weekly_multiDays_CheckBoxList;

	private RadioButton m_monthlyRecurType0_RadioButton;

	private RadioButton m_monthlyRecurType1_RadioButton;

	private TextBox m_monthly_day_TextBox;

	private TextBox m_monthly_monthFrequency_TextBox;

	private ListBox m_monthlyByDay_weekDayOfMonth_ListBox;

	private ListBox m_monthlyByDay_day_ListBox;

	private TextBox m_monthlyByDay_monthFrequency_TextBox;

	private RadioButton m_yearlyRecurType0_RadioButton;

	private RadioButton m_yearlyRecurType1_RadioButton;

	private TextBox m_yearly_day_TextBox;

	private ListBox m_yearly_month_ListBox;

	private ListBox m_yearlyByDay_day_ListBox;

	private ListBox m_yearlyByDay_weekDayOfMonth_ListBox;

	private ListBox m_yearlyByDay_month_ListBox;

	private DateTimeControl m_windowStart_DateTimeControl;

	private DateTimeControl m_windowEnd_DateTimeControl;

	private RadioButton m_endDateRangeType0_RadioButton;

	private RadioButton m_endDateRangeType1_RadioButton;

	private RadioButton m_endDateRangeType2_RadioButton;

	private TextBox m_repeatInstances_TextBox;

	private string m_TemplateName;

	private ITemplate m_Template;

	private string m_errorMessage;

	private bool m_bIsValid = true;

	private int m_minValue = 1;

	private int m_maxFrequencyValue = 255;

	private int m_maxDaysValue = 31;

	private int m_maxMonthsValue = 12;

	private int m_maxTimesValue = 999;

	private ParseState m_state;

	private bool m_stateRepeatProcessed;

	private bool m_stateDateRangeProcessed;

	private bool m_stateFirstDayOfWeek;

	private XmlTextReader m_xmlReader;

	protected string DefaultTemplateName => "RecurrenceData";

	public string TemplateName
	{
		get
		{
			if (m_TemplateName == null)
			{
				m_TemplateName = DefaultTemplateName;
			}
			return m_TemplateName;
		}
		set
		{
			m_TemplateName = value;
		}
	}

	[TemplateContainer(typeof(FormComponent))]
	public ITemplate Template
	{
		get
		{
			if (m_Template == null && TemplateName != null)
			{
				m_Template = SPControlTemplateManager.GetTemplateByName(TemplateName);
			}
			return m_Template;
		}
		set
		{
			m_Template = value;
		}
	}

	public string Value
	{
		get
		{
			EnsureChildControls();
			regenerateXMLData();
			return m_RecurrenceXML;
		}
		set
		{
			m_RecurrenceXML = value;
			base.ChildControlsCreated = false;
		}
	}

	public SPContext ItemContext
	{
		get
		{
			return m_spContext;
		}
		set
		{
			m_spContext = value;
			base.ChildControlsCreated = false;
		}
	}

	public SPCalendarType Calendar
	{
		get
		{
			return m_CalendarType;
		}
		set
		{
			m_CalendarType = value;
			base.ChildControlsCreated = false;
		}
	}

	public int TimeZoneID
	{
		get
		{
			return m_TimeZoneID;
		}
		set
		{
			m_TimeZoneID = value;
			base.ChildControlsCreated = false;
		}
	}

	public DateTime StartDate
	{
		get
		{
			EnsureChildControls();
			if (!m_windowStart_DateTimeControl.IsDateEmpty)
			{
				m_StartDate = m_windowStart_DateTimeControl.SelectedDate;
			}
			SPTimeZone sPTimeZone = ((m_spContext != null) ? m_spContext.RegionalSettings.TimeZone : null);
			if (m_StartDate == DateTime.MinValue && !m_bHasStartDate)
			{
				return sPTimeZone?.UTCToLocalTime(DateTime.UtcNow) ?? DateTime.UtcNow;
			}
			return sPTimeZone?.UTCToLocalTime(m_StartDate) ?? m_StartDate;
		}
		set
		{
			m_bHasStartDate = true;
			m_StartDate = value;
		}
	}

	public DateTime EndDate
	{
		get
		{
			EnsureChildControls();
			if (!m_windowEnd_DateTimeControl.IsDateEmpty)
			{
				m_EndDate = m_windowEnd_DateTimeControl.SelectedDate;
			}
			SPTimeZone sPTimeZone = ((m_spContext != null) ? m_spContext.RegionalSettings.TimeZone : null);
			if (m_EndDate == DateTime.MinValue && !m_bHasEndDate)
			{
				return sPTimeZone?.UTCToLocalTime(m_StartDate) ?? m_StartDate;
			}
			return sPTimeZone?.UTCToLocalTime(m_EndDate) ?? m_EndDate;
		}
		set
		{
			m_bHasEndDate = true;
			m_EndDate = value;
			SPTimeZone sPTimeZone = ((m_spContext != null) ? m_spContext.RegionalSettings.TimeZone : null);
			if (sPTimeZone != null)
			{
				m_EndDate = sPTimeZone.LocalTimeToUTC(m_EndDate);
			}
		}
	}

	public bool EndDateSetByUser
	{
		get
		{
			EnsureChildControls();
			return m_endDateRangeType2_RadioButton.Checked;
		}
	}

	public int EndDateRangeType
	{
		get
		{
			EnsureChildControls();
			if (m_endDateRangeType2_RadioButton.Checked)
			{
				return 2;
			}
			if (m_endDateRangeType1_RadioButton.Checked)
			{
				return 1;
			}
			return 0;
		}
	}

	public bool AllDayEvent
	{
		get
		{
			return m_bAllDayEvent;
		}
		set
		{
			m_bAllDayEvent = value;
		}
	}

	public bool IsValid
	{
		get
		{
			EnsureChildControls();
			return Validate();
		}
	}

	public string ErrorMessage => m_errorMessage;

	private bool Validate()
	{
		if (!m_bIsValid)
		{
			return m_bIsValid;
		}
		if (m_windowStart_DateTimeControl.IsRequiredField && m_windowStart_DateTimeControl.IsDateEmpty)
		{
			m_bIsValid = false;
			m_errorMessage = SPResource.GetString("StartDateIsEmpty");
			return m_bIsValid;
		}
		try
		{
			switch (getRecurType())
			{
			case RuleData.RecurType.Daily:
				m_bIsValid = ValidateNumber(m_daily_dayFrequency_TextBox.Text, m_minValue, m_maxFrequencyValue);
				if (!m_bIsValid)
				{
					m_errorMessage = SPResource.GetString("WrongNumberRecurrences");
					return m_bIsValid;
				}
				break;
			case RuleData.RecurType.Weekly:
			{
				m_bIsValid = ValidateNumber(m_weekly_weekFrequency_TextBox.Text, m_minValue, m_maxFrequencyValue);
				if (!m_bIsValid)
				{
					m_errorMessage = SPResource.GetString("WrongNumberRecurrences");
					return m_bIsValid;
				}
				int count = m_weekly_multiDays_CheckBoxList.Items.Count;
				int num = 0;
				while (count-- > 0)
				{
					if (m_weekly_multiDays_CheckBoxList.Items[count].Selected)
					{
						num++;
					}
				}
				if (num == 0)
				{
					m_bIsValid = false;
					m_errorMessage = SPResource.GetString("WrongWeekRecurrence");
					return m_bIsValid;
				}
				break;
			}
			case RuleData.RecurType.Monthly:
				if (m_monthlyRecurType0_RadioButton.Checked)
				{
					m_bIsValid = ValidateNumber(m_monthly_day_TextBox.Text, m_minValue, m_maxDaysValue);
					if (!m_bIsValid)
					{
						m_errorMessage = SPResource.GetString("WrongMonthDayRecurrence");
						return m_bIsValid;
					}
					m_bIsValid = ValidateNumber(m_monthly_monthFrequency_TextBox.Text, m_minValue, m_maxMonthsValue);
					if (!m_bIsValid)
					{
						m_errorMessage = SPResource.GetString("WrongMonthRecurrence");
						return m_bIsValid;
					}
				}
				else if (m_monthlyRecurType1_RadioButton.Checked)
				{
					m_bIsValid = ValidateNumber(m_monthlyByDay_monthFrequency_TextBox.Text, m_minValue, m_maxMonthsValue);
					if (!m_bIsValid)
					{
						m_errorMessage = SPResource.GetString("WrongMonthRecurrence");
						return m_bIsValid;
					}
				}
				break;
			}
			m_bIsValid = ValidateDateTimeControl(m_windowStart_DateTimeControl);
			if (!m_bIsValid)
			{
				return m_bIsValid;
			}
			if (m_endDateRangeType1_RadioButton.Checked)
			{
				m_bIsValid = ValidateNumber(m_repeatInstances_TextBox.Text, m_minValue, m_maxTimesValue);
				if (!m_bIsValid)
				{
					m_errorMessage = SPResource.GetString("WrongNumberOfTimesRecurrence");
				}
			}
			else if (m_endDateRangeType2_RadioButton.Checked)
			{
				if (m_windowEnd_DateTimeControl.IsDateEmpty)
				{
					m_bIsValid = false;
				}
				else
				{
					m_bIsValid = ValidateDateTimeControl(m_windowEnd_DateTimeControl);
				}
				if (m_bIsValid && m_windowStart_DateTimeControl.SelectedDate > m_windowEnd_DateTimeControl.SelectedDate)
				{
					m_bIsValid = false;
					m_errorMessage = SPResource.GetString("StartDateAfterEndDate");
				}
			}
		}
		catch
		{
			m_bIsValid = false;
			m_errorMessage = SPResource.GetString("InvalidFieldValue");
		}
		return m_bIsValid;
	}

	private bool ValidateDateTimeControl(DateTimeControl control)
	{
		control.Validate();
		if (!control.IsValid)
		{
			m_errorMessage = control.ErrorMessage;
		}
		return control.IsValid;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		base.CreateChildControls();
		m_templateContainer = new TemplateContainer();
		if (m_Template == null)
		{
			try
			{
				m_Template = SPControlTemplateManager.GetTemplateByName("RecurrenceData");
			}
			catch
			{
			}
		}
		if (m_Template != null)
		{
			m_Template.InstantiateIn(m_templateContainer);
			Controls.Add(m_templateContainer);
			arr_RecurType.Clear();
			m_recurrencePatternType2_RadioButton = (RadioButton)m_templateContainer.FindControl("recurrencePatternType2");
			if (m_recurrencePatternType2_RadioButton == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			arr_RecurType.Add(m_recurrencePatternType2_RadioButton);
			m_recurrencePatternType3_RadioButton = (RadioButton)m_templateContainer.FindControl("recurrencePatternType3");
			if (m_recurrencePatternType3_RadioButton == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			arr_RecurType.Add(m_recurrencePatternType3_RadioButton);
			m_recurrencePatternType4_RadioButton = (RadioButton)m_templateContainer.FindControl("recurrencePatternType4");
			if (m_recurrencePatternType4_RadioButton == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			arr_RecurType.Add(m_recurrencePatternType4_RadioButton);
			m_recurrencePatternType5_RadioButton = (RadioButton)m_templateContainer.FindControl("recurrencePatternType5");
			if (m_recurrencePatternType5_RadioButton == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			arr_RecurType.Add(m_recurrencePatternType5_RadioButton);
			m_recurrencePatternType6_RadioButton = (RadioButton)m_templateContainer.FindControl("recurrencePatternType6");
			if (m_recurrencePatternType6_RadioButton == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			arr_RecurType.Add(m_recurrencePatternType6_RadioButton);
			m_daily_dayFrequency_TextBox = (TextBox)m_templateContainer.FindControl("daily_dayFrequency");
			if (m_daily_dayFrequency_TextBox == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_dailyRecurType0_RadioButton = (RadioButton)m_templateContainer.FindControl("dailyRecurType0");
			if (m_dailyRecurType0_RadioButton == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_dailyRecurType1_RadioButton = (RadioButton)m_templateContainer.FindControl("dailyRecurType1");
			if (m_dailyRecurType1_RadioButton == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_weekly_weekFrequency_TextBox = (TextBox)m_templateContainer.FindControl("weekly_weekFrequency");
			if (m_weekly_weekFrequency_TextBox == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_weekly_multiDays_CheckBoxList = (CheckBoxList)m_templateContainer.FindControl("weekly_multiDays");
			if (m_weekly_multiDays_CheckBoxList == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_monthlyRecurType0_RadioButton = (RadioButton)m_templateContainer.FindControl("monthlyRecurType0");
			if (m_monthlyRecurType0_RadioButton == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_monthlyRecurType1_RadioButton = (RadioButton)m_templateContainer.FindControl("monthlyRecurType1");
			if (m_monthlyRecurType1_RadioButton == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_monthly_day_TextBox = (TextBox)m_templateContainer.FindControl("monthly_day");
			if (m_monthly_day_TextBox == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_monthly_monthFrequency_TextBox = (TextBox)m_templateContainer.FindControl("monthly_monthFrequency");
			if (m_monthly_monthFrequency_TextBox == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_monthlyByDay_weekDayOfMonth_ListBox = (ListBox)m_templateContainer.FindControl("monthlyByDay_weekOfMonth");
			if (m_monthlyByDay_weekDayOfMonth_ListBox == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_monthlyByDay_day_ListBox = (ListBox)m_templateContainer.FindControl("monthlyByDay_day");
			if (m_monthlyByDay_day_ListBox == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_monthlyByDay_monthFrequency_TextBox = (TextBox)m_templateContainer.FindControl("monthlyByDay_monthFrequency");
			if (m_monthlyByDay_monthFrequency_TextBox == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_yearlyRecurType0_RadioButton = (RadioButton)m_templateContainer.FindControl("yearlyRecurType0");
			if (m_yearlyRecurType0_RadioButton == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_yearlyRecurType1_RadioButton = (RadioButton)m_templateContainer.FindControl("yearlyRecurType1");
			if (m_yearlyRecurType1_RadioButton == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_yearly_day_TextBox = (TextBox)m_templateContainer.FindControl("yearly_day");
			if (m_yearly_day_TextBox == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_yearly_month_ListBox = (ListBox)m_templateContainer.FindControl("yearly_month");
			if (m_yearly_month_ListBox == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_yearlyByDay_month_ListBox = (ListBox)m_templateContainer.FindControl("yearlyByDay_month");
			if (m_yearlyByDay_month_ListBox == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_yearlyByDay_weekDayOfMonth_ListBox = (ListBox)m_templateContainer.FindControl("yearlyByDay_weekOfMonth");
			if (m_yearlyByDay_weekDayOfMonth_ListBox == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_yearlyByDay_day_ListBox = (ListBox)m_templateContainer.FindControl("yearlyByDay_day");
			if (m_yearlyByDay_day_ListBox == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_windowStart_DateTimeControl = (DateTimeControl)m_templateContainer.FindControl("windowStart");
			if (m_windowStart_DateTimeControl == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_windowEnd_DateTimeControl = (DateTimeControl)m_templateContainer.FindControl("windowEnd");
			if (m_windowEnd_DateTimeControl == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			if (Calendar != SPCalendarType.None)
			{
				m_windowStart_DateTimeControl.Calendar = Calendar;
			}
			else
			{
				m_windowStart_DateTimeControl.Calendar = (SPCalendarType)((m_spContext == null) ? 1 : m_spContext.RegionalSettings.CalendarType);
			}
			m_windowEnd_DateTimeControl.Calendar = m_windowStart_DateTimeControl.Calendar;
			m_windowStart_DateTimeControl.LocaleId = (int)((m_spContext == null) ? 1033 : m_spContext.RegionalSettings.LocaleId);
			m_windowStart_DateTimeControl.UseTimeZoneAdjustment = true;
			m_windowStart_DateTimeControl.HijriAdjustment = ((m_spContext != null) ? m_spContext.RegionalSettings.AdjustHijriDays : 0);
			m_windowStart_DateTimeControl.HoursMode24 = m_spContext != null && m_spContext.RegionalSettings.Time24;
			m_windowStart_DateTimeControl.FirstDayOfWeek = (int)((m_spContext != null) ? m_spContext.RegionalSettings.FirstDayOfWeek : 0);
			m_windowStart_DateTimeControl.FirstWeekOfYear = (short)((m_spContext != null) ? m_spContext.RegionalSettings.FirstWeekOfYear : 0);
			m_windowStart_DateTimeControl.ShowWeekNumber = m_spContext != null && m_spContext.RegionalSettings.ShowWeeks;
			m_windowEnd_DateTimeControl.LocaleId = m_windowStart_DateTimeControl.LocaleId;
			m_windowEnd_DateTimeControl.UseTimeZoneAdjustment = true;
			m_windowEnd_DateTimeControl.HijriAdjustment = m_windowStart_DateTimeControl.HijriAdjustment;
			m_windowEnd_DateTimeControl.HoursMode24 = m_windowStart_DateTimeControl.HoursMode24;
			m_windowEnd_DateTimeControl.FirstDayOfWeek = m_windowStart_DateTimeControl.FirstDayOfWeek;
			m_windowEnd_DateTimeControl.FirstWeekOfYear = m_windowStart_DateTimeControl.FirstWeekOfYear;
			m_windowEnd_DateTimeControl.ShowWeekNumber = m_windowStart_DateTimeControl.ShowWeekNumber;
			if (m_TimeZoneID == -1)
			{
				m_TimeZoneID = ((m_spContext != null) ? m_spContext.RegionalSettings.TimeZone.ID : 0);
			}
			m_windowStart_DateTimeControl.TimeZoneID = TimeZoneID;
			m_windowEnd_DateTimeControl.TimeZoneID = TimeZoneID;
			if (m_spContext != null && m_spContext.Web != null && m_spContext.Web.ServerRelativeUrl != "/")
			{
				m_windowStart_DateTimeControl.DatePickerFrameUrl = m_spContext.Web.ServerRelativeUrl + m_windowStart_DateTimeControl.DatePickerFrameUrl;
				m_windowEnd_DateTimeControl.DatePickerFrameUrl = m_spContext.Web.ServerRelativeUrl + m_windowEnd_DateTimeControl.DatePickerFrameUrl;
			}
			m_endDateRangeType0_RadioButton = (RadioButton)m_templateContainer.FindControl("endDateRangeType0");
			if (m_endDateRangeType0_RadioButton == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_endDateRangeType1_RadioButton = (RadioButton)m_templateContainer.FindControl("endDateRangeType1");
			if (m_endDateRangeType1_RadioButton == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_endDateRangeType2_RadioButton = (RadioButton)m_templateContainer.FindControl("endDateRangeType2");
			if (m_endDateRangeType2_RadioButton == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
			m_repeatInstances_TextBox = (TextBox)m_templateContainer.FindControl("repeatInstances");
			if (m_repeatInstances_TextBox == null)
			{
				throw new ArgumentException(m_ArgumentException_CorruptedRecurrenceDataTemplate);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		RuleData.RecurType recurType = RuleData.RecurType.None;
		string strDisplayType = "block";
		string strWarning = "";
		int num = -1;
		RuleData xmlData = new RuleData();
		int num2 = 0;
		if (!parseXMLData(ref xmlData) || (!string.IsNullOrEmpty(m_RecurrenceXML) && !xmlData.Validate()))
		{
			xmlData.Reset();
			xmlData.RecurrencePatternType = RuleData.RecurType.Custom;
		}
		string divName = GetDivName(xmlData);
		if (Page.IsPostBack)
		{
			if (m_recurrencePatternType2_RadioButton.Checked)
			{
				recurType = RuleData.RecurType.Daily;
				divName = "recurDailyDiv";
			}
			else if (m_recurrencePatternType3_RadioButton.Checked)
			{
				recurType = RuleData.RecurType.Weekly;
				divName = "recurWeeklyDiv";
			}
			else if (m_recurrencePatternType4_RadioButton.Checked)
			{
				recurType = RuleData.RecurType.Monthly;
				divName = "recurMonthlyDiv";
			}
			else if (m_recurrencePatternType5_RadioButton.Checked)
			{
				recurType = RuleData.RecurType.Yearly;
				divName = "recurYearlyDiv";
			}
			else if (m_recurrencePatternType6_RadioButton.Checked)
			{
				recurType = RuleData.RecurType.Custom;
				divName = "recurCustomDiv";
				strDisplayType = "none";
			}
			if (m_endDateRangeType0_RadioButton.Checked)
			{
				num = 0;
			}
			else if (m_endDateRangeType1_RadioButton.Checked)
			{
				num = 1;
			}
			else if (m_endDateRangeType2_RadioButton.Checked)
			{
				num = 2;
			}
		}
		if (xmlData.RecurrencePatternType != RuleData.RecurType.None)
		{
			SetRecurType((int)xmlData.RecurrencePatternType);
			switch (xmlData.RecurrencePatternType)
			{
			case RuleData.RecurType.Daily:
				if (recurType != RuleData.RecurType.Daily)
				{
					if (xmlData.DailyRecurType == 1)
					{
						m_dailyRecurType1_RadioButton.Checked = true;
						break;
					}
					m_dailyRecurType0_RadioButton.Checked = true;
					m_daily_dayFrequency_TextBox.Text = xmlData.Daily_dayFrequency.ToString();
				}
				break;
			case RuleData.RecurType.Weekly:
			{
				if (recurType == RuleData.RecurType.Weekly)
				{
					break;
				}
				m_weekly_weekFrequency_TextBox.Text = xmlData.Weekly_weekFrequency.ToString();
				int count = xmlData.Weekly_multiDays.Count;
				if (count <= 0)
				{
					break;
				}
				while (count-- > 0)
				{
					num2 = Array.IndexOf(RuleData.Array_weekDayNames, (string)xmlData.Weekly_multiDays[count]);
					if (num2 > -1)
					{
						m_weekly_multiDays_CheckBoxList.Items[num2].Selected = true;
					}
				}
				break;
			}
			case RuleData.RecurType.Monthly:
				if (recurType == RuleData.RecurType.Monthly)
				{
					break;
				}
				if (xmlData.MonthlyRecurType == 0)
				{
					m_monthlyRecurType0_RadioButton.Checked = true;
					m_monthly_day_TextBox.Text = xmlData.Monthly_day.ToString();
					m_monthly_monthFrequency_TextBox.Text = xmlData.Monthly_monthFrequency.ToString();
					break;
				}
				m_monthlyRecurType1_RadioButton.Checked = true;
				num2 = Array.IndexOf(RuleData.Array_dayOfWeek, xmlData.MonthlyByDay_weekdayOfMonth);
				if (num2 > -1)
				{
					m_monthlyByDay_weekDayOfMonth_ListBox.SelectedValue = xmlData.MonthlyByDay_weekdayOfMonth;
					num2 = Array.IndexOf(RuleData.Array_weekDayNamesExtended, xmlData.MonthlyByDay_day);
					if (num2 > -1)
					{
						m_monthlyByDay_day_ListBox.SelectedValue = xmlData.MonthlyByDay_day;
						m_monthlyByDay_monthFrequency_TextBox.Text = xmlData.MonthlyByDay_monthFrequency.ToString();
						break;
					}
					throw new ArgumentException();
				}
				throw new ArgumentException();
			case RuleData.RecurType.Yearly:
				if (recurType == RuleData.RecurType.Yearly)
				{
					break;
				}
				if (xmlData.YearlyRecurType == 1)
				{
					m_yearlyRecurType1_RadioButton.Checked = true;
					num2 = Array.IndexOf(RuleData.Array_dayOfWeek, xmlData.YearlyByDay_weekdayOfMonth);
					if (num2 <= -1)
					{
						throw new ArgumentException();
					}
					m_yearlyByDay_weekDayOfMonth_ListBox.SelectedValue = xmlData.YearlyByDay_weekdayOfMonth;
					num2 = Array.IndexOf(RuleData.Array_weekDayNamesExtended, xmlData.YearlyByDay_day);
					if (num2 <= -1)
					{
						throw new ArgumentException();
					}
					m_yearlyByDay_day_ListBox.SelectedValue = xmlData.YearlyByDay_day;
					m_yearlyByDay_month_ListBox.SelectedValue = xmlData.YearlyByDay_month.ToString(CultureInfo.InvariantCulture);
				}
				else
				{
					m_yearlyRecurType0_RadioButton.Checked = true;
					m_yearly_day_TextBox.Text = xmlData.YearDay.ToString();
					m_yearly_month_ListBox.SelectedValue = xmlData.YearMonth.ToString(CultureInfo.InvariantCulture);
				}
				break;
			case RuleData.RecurType.Custom:
				if (recurType != RuleData.RecurType.Custom)
				{
					strDisplayType = "none";
					strWarning = "g_warnonce=0;";
				}
				break;
			}
		}
		else if (recurType == RuleData.RecurType.None)
		{
			SetRecurType(2);
		}
		else
		{
			SetRecurType((int)recurType);
		}
		num2 = (int)m_spContext.RegionalSettings.FirstDayOfWeek;
		SPTimeZone sPTimeZone = new SPTimeZone((ushort)TimeZoneID);
		DateTime startDate = m_StartDate;
		string text;
		string selectedValue;
		if (m_bHasStartDate)
		{
			m_StartDate = sPTimeZone.LocalTimeToUTC(m_StartDate);
			text = startDate.Day.ToString(CultureInfo.InvariantCulture);
			selectedValue = startDate.Month.ToString(CultureInfo.InvariantCulture);
			SimpleDate di = new SimpleDate(startDate.Year, startDate.Month, startDate.Day);
			try
			{
				num2 = SPIntlCal.LocalToJulianDay(SPCalendarType.Gregorian, ref di);
				SPCalendarType sPCalendarType = SPCalendarType.Gregorian;
				if (Calendar != SPCalendarType.None)
				{
					sPCalendarType = Calendar;
				}
				else if (m_spContext != null)
				{
					sPCalendarType = (SPCalendarType)m_spContext.RegionalSettings.CalendarType;
				}
				if (sPCalendarType != SPCalendarType.Gregorian)
				{
					SPIntlCal.JulianDayToLocal(sPCalendarType, num2, ref di);
					text = di.Day.ToString(CultureInfo.InvariantCulture);
					selectedValue = di.Month.ToString(CultureInfo.InvariantCulture);
				}
			}
			catch (Exception)
			{
			}
			num2 = (num2 + 1) % 7;
		}
		else
		{
			startDate = sPTimeZone.UTCToLocalTime(DateTime.UtcNow);
			text = startDate.Day.ToString(CultureInfo.InvariantCulture);
			selectedValue = startDate.Month.ToString(CultureInfo.InvariantCulture);
		}
		string selectedValue2 = RuleData.Array_weekDayNames[num2];
		if (m_windowStart_DateTimeControl.IsDateEmpty)
		{
			m_windowStart_DateTimeControl.SelectedDate = m_StartDate;
		}
		switch (xmlData.RecurrencePatternType)
		{
		case RuleData.RecurType.Daily:
			if (recurType != RuleData.RecurType.Weekly)
			{
				m_weekly_multiDays_CheckBoxList.Items[num2].Selected = true;
			}
			if (recurType != RuleData.RecurType.Monthly)
			{
				m_monthly_day_TextBox.Text = text;
				m_monthlyByDay_day_ListBox.SelectedValue = selectedValue2;
			}
			if (recurType != RuleData.RecurType.Yearly)
			{
				m_yearly_day_TextBox.Text = text;
				m_yearly_month_ListBox.SelectedValue = selectedValue;
				m_yearlyByDay_day_ListBox.SelectedValue = selectedValue2;
				m_yearlyByDay_month_ListBox.SelectedValue = selectedValue;
			}
			break;
		case RuleData.RecurType.Weekly:
			if (recurType != RuleData.RecurType.Monthly)
			{
				m_monthly_day_TextBox.Text = text;
				m_monthlyByDay_day_ListBox.SelectedValue = selectedValue2;
			}
			if (recurType != RuleData.RecurType.Yearly)
			{
				m_yearly_day_TextBox.Text = text;
				m_yearly_month_ListBox.SelectedValue = selectedValue;
				m_yearlyByDay_day_ListBox.SelectedValue = selectedValue2;
				m_yearlyByDay_month_ListBox.SelectedValue = selectedValue;
			}
			break;
		case RuleData.RecurType.Monthly:
			if (recurType != RuleData.RecurType.Weekly)
			{
				m_weekly_multiDays_CheckBoxList.Items[num2].Selected = true;
			}
			if (recurType != RuleData.RecurType.Yearly)
			{
				m_yearly_day_TextBox.Text = text;
				m_yearly_month_ListBox.SelectedValue = selectedValue;
				m_yearlyByDay_day_ListBox.SelectedValue = selectedValue2;
				m_yearlyByDay_month_ListBox.SelectedValue = selectedValue;
			}
			break;
		case RuleData.RecurType.Yearly:
			if (recurType != RuleData.RecurType.Weekly)
			{
				m_weekly_multiDays_CheckBoxList.Items[num2].Selected = true;
			}
			if (recurType != RuleData.RecurType.Monthly)
			{
				m_monthly_day_TextBox.Text = text;
				m_monthlyByDay_day_ListBox.SelectedValue = selectedValue2;
			}
			break;
		case RuleData.RecurType.None:
		case RuleData.RecurType.Custom:
			if (recurType != RuleData.RecurType.Weekly)
			{
				m_weekly_multiDays_CheckBoxList.Items[num2].Selected = true;
			}
			if (recurType != RuleData.RecurType.Monthly)
			{
				m_monthly_day_TextBox.Text = text;
				m_monthlyByDay_day_ListBox.SelectedValue = selectedValue2;
			}
			if (recurType != RuleData.RecurType.Yearly)
			{
				m_yearly_day_TextBox.Text = text;
				m_yearly_month_ListBox.SelectedValue = selectedValue;
				m_yearlyByDay_day_ListBox.SelectedValue = selectedValue2;
				m_yearlyByDay_month_ListBox.SelectedValue = selectedValue;
			}
			break;
		}
		if (num == -1)
		{
			switch (xmlData.EndDateRangeType)
			{
			case 1:
				m_endDateRangeType1_RadioButton.Checked = true;
				m_repeatInstances_TextBox.Text = xmlData.RepeatInstances.ToString(CultureInfo.InvariantCulture);
				break;
			case 2:
				m_endDateRangeType2_RadioButton.Checked = true;
				if (xmlData.HasEndDate)
				{
					m_windowEnd_DateTimeControl.SelectedDate = xmlData.EndDate;
				}
				break;
			default:
				m_endDateRangeType0_RadioButton.Checked = true;
				break;
			}
		}
		string script = BuildStartScript(divName, strDisplayType, strWarning);
		string script2 = BuildBlockScript(xmlData);
		SPPageContentManager.RegisterStartupScript(Page, typeof(RecurrenceDataControl), "RecurrenceItemStartup_wssv3", script);
		SPPageContentManager.RegisterClientScriptBlock(Page, typeof(RecurrenceDataControl), "RecurrenceItemBlock_wssv3", script2);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		base.Render(output);
		output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[2]
		{
			m_dailyRecurType0_RadioButton.ClientID,
			SPResource.GetString("DayFrequencyLabelText")
		}));
		output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[2]
		{
			m_dailyRecurType1_RadioButton.ClientID,
			SPResource.GetString("Day1FrequencyLabelText")
		}));
		output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[2]
		{
			m_monthlyRecurType0_RadioButton.ClientID,
			SPResource.GetString("MonthFrequency0LabelText")
		}));
		output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[2]
		{
			m_monthlyRecurType1_RadioButton.ClientID,
			SPResource.GetString("MonthFrequency1LabelText")
		}));
		output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[2]
		{
			m_yearlyRecurType0_RadioButton.ClientID,
			SPResource.GetString("DayFrequencyLabelText")
		}));
		output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[2]
		{
			m_yearlyRecurType1_RadioButton.ClientID,
			SPResource.GetString("MonthFrequency1LabelText")
		}));
		output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[2]
		{
			m_endDateRangeType0_RadioButton.ClientID,
			SPResource.GetString("endDateRange0LabelText")
		}));
		output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[2]
		{
			m_endDateRangeType1_RadioButton.ClientID,
			SPResource.GetString("endDateRange1LabelText")
		}));
		output.Write(string.Format(CultureInfo.InvariantCulture, "<label for=\"{0}\" style=\"display:none\">{1}</label>", new object[2]
		{
			m_endDateRangeType2_RadioButton.ClientID,
			SPResource.GetString("endDateRange2LabelText")
		}));
	}

	private RuleData.RecurType getRecurType()
	{
		foreach (RadioButton item in arr_RecurType)
		{
			if (item.Checked)
			{
				return (RuleData.RecurType)int.Parse(item.Attributes["Value"]);
			}
		}
		return RuleData.RecurType.None;
	}

	private void SetRecurType(int typeid)
	{
		string text = "recurrencePatternType" + typeid;
		foreach (RadioButton item in arr_RecurType)
		{
			if (item.ID == text)
			{
				item.Checked = true;
				if (!item.Visible)
				{
					item.Visible = true;
				}
				break;
			}
		}
	}

	private string GetDivName(RuleData xmlData)
	{
		if (xmlData.RecurrencePatternType != RuleData.RecurType.None)
		{
			switch (xmlData.RecurrencePatternType)
			{
			case RuleData.RecurType.Weekly:
				return "recurWeeklyDiv";
			case RuleData.RecurType.Monthly:
				return "recurMonthlyDiv";
			case RuleData.RecurType.Custom:
				return "recurCustomDiv";
			case RuleData.RecurType.Yearly:
				return "recurYearlyDiv";
			}
		}
		return "recurDailyDiv";
	}

	private string BuildStartScript(string divName, string strDisplayType, string strWarning)
	{
		if (!string.IsNullOrEmpty(divName))
		{
			return string.Format(CultureInfo.InvariantCulture, "document.getElementById('{0}').style.display='{1}';\n{2}\n", new object[3] { divName, strDisplayType, strWarning });
		}
		return null;
	}

	private string BuildBlockScript(RuleData xmlData)
	{
		return null;
	}

	private bool ValidateNumber(string strNumber, int minValue, int maxValue)
	{
		if (string.IsNullOrEmpty(strNumber))
		{
			return false;
		}
		double num;
		try
		{
			num = Convert.ToInt32(strNumber, CultureInfo.InvariantCulture);
		}
		catch (FormatException)
		{
			return false;
		}
		catch (OverflowException)
		{
			return false;
		}
		if (num < (double)minValue || num > (double)maxValue)
		{
			return false;
		}
		return true;
	}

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
			xmlTextWriter.WriteString(RuleData.Array_weekDayNames[m_spContext.RegionalSettings.FirstDayOfWeek]);
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.WriteStartElement("repeat");
			switch (getRecurType())
			{
			case RuleData.RecurType.None:
			case RuleData.RecurType.Custom:
				throw new ArgumentException();
			case RuleData.RecurType.Daily:
				xmlTextWriter.WriteStartElement("daily");
				if (m_dailyRecurType0_RadioButton.Checked)
				{
					xmlTextWriter.WriteAttributeString("dayFrequency", int.Parse(m_daily_dayFrequency_TextBox.Text, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
				}
				else
				{
					if (!m_dailyRecurType1_RadioButton.Checked)
					{
						throw new ArgumentException();
					}
					xmlTextWriter.WriteAttributeString("weekday", "TRUE");
				}
				xmlTextWriter.WriteEndElement();
				break;
			case RuleData.RecurType.Weekly:
			{
				xmlTextWriter.WriteStartElement("weekly");
				int count = m_weekly_multiDays_CheckBoxList.Items.Count;
				for (int i = 0; i < count; i++)
				{
					if (m_weekly_multiDays_CheckBoxList.Items[i].Selected)
					{
						xmlTextWriter.WriteAttributeString(m_weekly_multiDays_CheckBoxList.Items[i].Value, "TRUE");
					}
				}
				xmlTextWriter.WriteAttributeString("weekFrequency", int.Parse(m_weekly_weekFrequency_TextBox.Text, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
				xmlTextWriter.WriteEndElement();
				break;
			}
			case RuleData.RecurType.Monthly:
				if (m_monthlyRecurType0_RadioButton.Checked)
				{
					xmlTextWriter.WriteStartElement("monthly");
					xmlTextWriter.WriteAttributeString("monthFrequency", int.Parse(m_monthly_monthFrequency_TextBox.Text, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
					xmlTextWriter.WriteAttributeString("day", int.Parse(m_monthly_day_TextBox.Text, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
					xmlTextWriter.WriteEndElement();
					break;
				}
				if (m_monthlyRecurType1_RadioButton.Checked)
				{
					xmlTextWriter.WriteStartElement("monthlyByDay");
					xmlTextWriter.WriteAttributeString(m_monthlyByDay_day_ListBox.SelectedValue, "TRUE");
					xmlTextWriter.WriteAttributeString("weekdayOfMonth", m_monthlyByDay_weekDayOfMonth_ListBox.SelectedValue);
					xmlTextWriter.WriteAttributeString("monthFrequency", int.Parse(m_monthlyByDay_monthFrequency_TextBox.Text, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
					xmlTextWriter.WriteEndElement();
					break;
				}
				throw new ArgumentException();
			case RuleData.RecurType.Yearly:
				if (m_yearlyRecurType0_RadioButton.Checked)
				{
					xmlTextWriter.WriteStartElement("yearly");
					xmlTextWriter.WriteAttributeString("yearFrequency", "1");
					xmlTextWriter.WriteAttributeString("month", int.Parse(m_yearly_month_ListBox.SelectedValue, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
					xmlTextWriter.WriteAttributeString("day", int.Parse(m_yearly_day_TextBox.Text, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
					xmlTextWriter.WriteEndElement();
					break;
				}
				if (m_yearlyRecurType1_RadioButton.Checked)
				{
					xmlTextWriter.WriteStartElement("yearlyByDay");
					xmlTextWriter.WriteAttributeString("yearFrequency", "1");
					xmlTextWriter.WriteAttributeString(m_yearlyByDay_day_ListBox.SelectedValue, "TRUE");
					xmlTextWriter.WriteAttributeString("weekdayOfMonth", m_yearlyByDay_weekDayOfMonth_ListBox.SelectedValue);
					xmlTextWriter.WriteAttributeString("month", m_yearlyByDay_month_ListBox.SelectedValue);
					xmlTextWriter.WriteEndElement();
					break;
				}
				throw new ArgumentException();
			}
			xmlTextWriter.WriteEndElement();
			if (m_endDateRangeType0_RadioButton.Checked)
			{
				xmlTextWriter.WriteStartElement("repeatForever");
				xmlTextWriter.WriteString("FALSE");
				xmlTextWriter.WriteEndElement();
			}
			else if (m_endDateRangeType1_RadioButton.Checked)
			{
				xmlTextWriter.WriteStartElement("repeatInstances");
				xmlTextWriter.WriteString(int.Parse(m_repeatInstances_TextBox.Text, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
				xmlTextWriter.WriteEndElement();
			}
			else
			{
				if (!m_endDateRangeType2_RadioButton.Checked)
				{
					throw new ArgumentException();
				}
				xmlTextWriter.WriteStartElement("windowEnd");
				DateTime dateTime = m_EndDate;
				if (m_EndDate == DateTime.MinValue)
				{
					dateTime = m_windowEnd_DateTimeControl.SelectedDate;
				}
				SPTimeZone sPTimeZone = ((m_spContext != null) ? m_spContext.RegionalSettings.TimeZone : null);
				if (sPTimeZone != null)
				{
					dateTime = sPTimeZone.UTCToLocalTime(dateTime);
				}
				if (!m_bAllDayEvent && dateTime.Hour + dateTime.Minute == 0)
				{
					dateTime = dateTime.AddDays(1.0);
				}
				else if (!m_bAllDayEvent && sPTimeZone != null)
				{
					dateTime = sPTimeZone.LocalTimeToUTC(dateTime);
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
			m_RecurrenceXML = text;
		}
	}

	private ParseState MoveToNextState(ParseState currState)
	{
		return currState switch
		{
			ParseState.None => ParseState.Rule, 
			ParseState.Rule => ParseState.Repeat, 
			_ => throw new ArgumentException(), 
		};
	}

	private ParseState MoveToPreviousState(ParseState currState, string closeTagName)
	{
		switch (currState)
		{
		case ParseState.Repeat:
			if (!(closeTagName == "repeat"))
			{
				return ParseState.Repeat;
			}
			return ParseState.Rule;
		case ParseState.Rule:
			return ParseState.Done;
		default:
			throw new ArgumentException();
		}
	}

	private bool parseXMLData(ref RuleData xmlData)
	{
		if (string.IsNullOrEmpty(m_RecurrenceXML))
		{
			return true;
		}
		m_state = ParseState.None;
		m_stateRepeatProcessed = false;
		m_stateDateRangeProcessed = false;
		m_stateFirstDayOfWeek = false;
		StringReader input = new StringReader(m_RecurrenceXML);
		m_xmlReader = new XmlTextReader(input);
		m_xmlReader.DtdProcessing = DtdProcessing.Prohibit;
		try
		{
			m_xmlReader.MoveToContent();
			while (m_xmlReader.Read())
			{
				if (((XmlNodeType.Element == m_xmlReader.NodeType && m_state == ParseState.None) || (XmlNodeType.EndElement == m_xmlReader.NodeType && m_state == ParseState.Done)) && "recurrence" == m_xmlReader.Name)
				{
					continue;
				}
				if (XmlNodeType.Element == m_xmlReader.NodeType && m_state == ParseState.None && "rule" == m_xmlReader.Name)
				{
					m_state = MoveToNextState(m_state);
				}
				else if (XmlNodeType.Element == m_xmlReader.NodeType && m_state == ParseState.Rule && "firstDayOfWeek" == m_xmlReader.Name)
				{
					if (m_stateFirstDayOfWeek)
					{
						throw new ArgumentException();
					}
					m_stateFirstDayOfWeek = true;
					if (!m_xmlReader.Read())
					{
						throw new ArgumentException();
					}
					if (Array.IndexOf(RuleData.Array_weekDayNames, m_xmlReader.Value) < 0)
					{
						throw new ArgumentException();
					}
					if (!m_xmlReader.Read())
					{
						throw new ArgumentException();
					}
					if (XmlNodeType.EndElement != m_xmlReader.NodeType)
					{
						throw new ArgumentException();
					}
				}
				else if (XmlNodeType.Element == m_xmlReader.NodeType && m_state == ParseState.Rule && "repeat" == m_xmlReader.Name)
				{
					m_state = MoveToNextState(m_state);
					parseRepeatTag(ref xmlData);
				}
				else if (XmlNodeType.Element == m_xmlReader.NodeType && m_state == ParseState.Rule)
				{
					parseDateRange(ref xmlData, m_xmlReader.Name);
				}
				else
				{
					if (XmlNodeType.EndElement != m_xmlReader.NodeType)
					{
						throw new ArgumentException();
					}
					m_state = MoveToPreviousState(m_state, m_xmlReader.Name);
				}
			}
		}
		catch
		{
		}
		finally
		{
			if (m_xmlReader != null)
			{
				m_xmlReader.Close();
			}
		}
		if (m_state == ParseState.Done && m_stateFirstDayOfWeek && m_stateDateRangeProcessed)
		{
			return m_stateRepeatProcessed;
		}
		return false;
	}

	private void parseDateRange(ref RuleData xmlData, string name)
	{
		if (m_stateDateRangeProcessed)
		{
			throw new ArgumentException();
		}
		m_stateDateRangeProcessed = true;
		switch (name)
		{
		case "windowEnd":
			xmlData.EndDateRangeType = 2;
			xmlData.HasEndDate = true;
			if (!m_xmlReader.Read())
			{
				throw new ArgumentException();
			}
			xmlData.EndDate = SPUtility.CreateDateTimeFromISO8601DateTimeString(m_xmlReader.Value);
			if (!m_xmlReader.Read())
			{
				throw new ArgumentException();
			}
			if (XmlNodeType.EndElement != m_xmlReader.NodeType)
			{
				throw new ArgumentException();
			}
			break;
		case "repeatForever":
			xmlData.EndDateRangeType = 0;
			if (!m_xmlReader.Read())
			{
				throw new ArgumentException();
			}
			if (m_xmlReader.Value.ToUpperInvariant() != "FALSE")
			{
				throw new ArgumentException();
			}
			if (!m_xmlReader.Read())
			{
				throw new ArgumentException();
			}
			if (XmlNodeType.EndElement != m_xmlReader.NodeType)
			{
				throw new ArgumentException();
			}
			break;
		case "repeatInstances":
			xmlData.EndDateRangeType = 1;
			if (!m_xmlReader.Read())
			{
				throw new ArgumentException();
			}
			xmlData.RepeatInstances = int.Parse(m_xmlReader.Value);
			if (!m_xmlReader.Read())
			{
				throw new ArgumentException();
			}
			if (XmlNodeType.EndElement != m_xmlReader.NodeType)
			{
				throw new ArgumentException();
			}
			break;
		default:
			throw new ArgumentException();
		}
	}

	private void parseRepeatTag(ref RuleData xmlData)
	{
		bool flag = false;
		bool flag2 = false;
		if (!m_xmlReader.Read())
		{
			throw new ArgumentException();
		}
		if (m_state != ParseState.Repeat || m_stateRepeatProcessed)
		{
			throw new ArgumentException();
		}
		m_stateRepeatProcessed = true;
		if (!m_xmlReader.HasAttributes)
		{
			throw new ArgumentException();
		}
		switch (m_xmlReader.Name)
		{
		case "daily":
			xmlData.RecurrencePatternType = RuleData.RecurType.Daily;
			while (m_xmlReader.MoveToNextAttribute())
			{
				switch (m_xmlReader.Name)
				{
				case "dayFrequency":
					xmlData.Daily_dayFrequency = int.Parse(m_xmlReader.Value);
					xmlData.DailyRecurType = 0;
					break;
				case "weekday":
					xmlData.DailyRecurType = 1;
					break;
				default:
					throw new ArgumentException();
				}
			}
			break;
		case "weekly":
			xmlData.RecurrencePatternType = RuleData.RecurType.Weekly;
			while (m_xmlReader.MoveToNextAttribute())
			{
				string name;
				if ((name = m_xmlReader.Name) != null && name == "weekFrequency")
				{
					xmlData.Weekly_weekFrequency = int.Parse(m_xmlReader.Value);
					continue;
				}
				if (Array.IndexOf(RuleData.Array_weekDayNames, m_xmlReader.Name) >= 0 && "TRUE" == m_xmlReader.Value.ToUpperInvariant())
				{
					xmlData.Weekly_multiDays.Add(m_xmlReader.Name);
					continue;
				}
				throw new ArgumentException();
			}
			break;
		case "monthly":
			xmlData.RecurrencePatternType = RuleData.RecurType.Monthly;
			xmlData.MonthlyRecurType = 0;
			while (m_xmlReader.MoveToNextAttribute())
			{
				switch (m_xmlReader.Name)
				{
				case "monthFrequency":
					xmlData.Monthly_monthFrequency = int.Parse(m_xmlReader.Value);
					break;
				case "day":
					xmlData.Monthly_day = int.Parse(m_xmlReader.Value);
					break;
				default:
					throw new ArgumentException();
				}
			}
			break;
		case "monthlyByDay":
			xmlData.RecurrencePatternType = RuleData.RecurType.Monthly;
			xmlData.MonthlyRecurType = 1;
			while (m_xmlReader.MoveToNextAttribute())
			{
				switch (m_xmlReader.Name)
				{
				case "weekdayOfMonth":
					xmlData.MonthlyByDay_weekdayOfMonth = m_xmlReader.Value;
					continue;
				case "monthFrequency":
					xmlData.MonthlyByDay_monthFrequency = int.Parse(m_xmlReader.Value);
					continue;
				}
				if (Array.IndexOf(RuleData.Array_weekDayNamesExtended, m_xmlReader.Name) >= 0 && "TRUE" == m_xmlReader.Value.ToUpperInvariant() && !flag)
				{
					xmlData.MonthlyByDay_day = m_xmlReader.Name;
					flag = true;
					continue;
				}
				throw new ArgumentException();
			}
			break;
		case "yearly":
			xmlData.RecurrencePatternType = RuleData.RecurType.Yearly;
			xmlData.YearlyRecurType = 0;
			while (m_xmlReader.MoveToNextAttribute())
			{
				switch (m_xmlReader.Name)
				{
				case "yearFrequency":
					xmlData.YearFrequency = int.Parse(m_xmlReader.Value);
					break;
				case "month":
					xmlData.YearMonth = int.Parse(m_xmlReader.Value);
					break;
				case "day":
					xmlData.YearDay = int.Parse(m_xmlReader.Value);
					break;
				default:
					throw new ArgumentException();
				}
			}
			break;
		case "yearlyByDay":
			xmlData.RecurrencePatternType = RuleData.RecurType.Yearly;
			xmlData.YearlyRecurType = 1;
			while (m_xmlReader.MoveToNextAttribute())
			{
				switch (m_xmlReader.Name)
				{
				case "yearFrequency":
					xmlData.YearFrequency = int.Parse(m_xmlReader.Value);
					continue;
				case "weekdayOfMonth":
					xmlData.YearlyByDay_weekdayOfMonth = m_xmlReader.Value;
					continue;
				case "month":
					xmlData.YearlyByDay_month = int.Parse(m_xmlReader.Value);
					continue;
				}
				if (Array.IndexOf(RuleData.Array_weekDayNamesExtended, m_xmlReader.Name) >= 0 && "TRUE" == m_xmlReader.Value.ToUpperInvariant() && !flag2)
				{
					xmlData.YearlyByDay_day = m_xmlReader.Name;
					flag2 = true;
					continue;
				}
				throw new ArgumentException();
			}
			break;
		default:
			throw new ArgumentException();
		}
	}
}
