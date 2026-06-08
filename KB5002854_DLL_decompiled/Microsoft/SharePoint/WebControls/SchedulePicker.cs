using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SchedulePicker : UserControl, IValidator
{
	protected enum ScheduleType
	{
		None = -1,
		Minutely,
		Hourly,
		Daily,
		Weekly,
		Monthly
	}

	private const int NOON = 12;

	protected RadioButton RbMinutely;

	protected RadioButton RbHourly;

	protected RadioButton RbDaily;

	protected RadioButton RbWeekly;

	protected RadioButton RbMonthly;

	protected Panel MinutelyPanel;

	protected InputFormTextBox TxtMinutelyInterval;

	protected Panel HourlyPanel;

	protected InputFormTextBox TxtHourlyMinuteBegin;

	protected InputFormTextBox TxtHourlyMinuteEnd;

	protected Panel DailyPanel;

	protected DropDownList DdlDailyHourBegin;

	protected DropDownList DdlDailyMinuteBegin;

	protected DropDownList DdlDailyHourEnd;

	protected DropDownList DdlDailyMinuteEnd;

	protected Panel WeeklyPanel;

	protected DropDownList DdlWeeklyDayBegin;

	protected DropDownList DdlWeeklyHourBegin;

	protected DropDownList DdlWeeklyMinuteBegin;

	protected DropDownList DdlWeeklyDayEnd;

	protected DropDownList DdlWeeklyHourEnd;

	protected DropDownList DdlWeeklyMinuteEnd;

	protected Panel MonthlyPanel;

	protected RadioButton RbMonthlyByDate;

	protected DropDownList DdlMonthlyByDateHourBegin;

	protected DropDownList DdlMonthlyByDateMinuteBegin;

	protected DropDownList DdlMonthlyDateBegin;

	protected DropDownList DdlMonthlyByDateHourEnd;

	protected DropDownList DdlMonthlyByDateMinuteEnd;

	protected DropDownList DdlMonthlyDateEnd;

	protected RadioButton RbMonthlyByDay;

	protected DropDownList DdlMonthlyByDayHourBegin;

	protected DropDownList DdlMonthlyByDayMinuteBegin;

	protected DropDownList DdlMonthlyWeekBegin;

	protected DropDownList DdlMonthlyDayBegin;

	private static string s_HourlyScheduleIntervalFromDefault = "0";

	private static string s_HourlyScheduleIntervalToDefault = "59";

	private DateOptions m_dateOptions;

	private static string s_ErrorMessage = "ErrorMessage";

	private static string s_IsValid = "IsValid";

	protected ScheduleType SelectedScheduleType
	{
		get
		{
			if (RbMinutely.Checked)
			{
				return ScheduleType.Minutely;
			}
			if (RbHourly.Checked)
			{
				return ScheduleType.Hourly;
			}
			if (RbDaily.Checked)
			{
				return ScheduleType.Daily;
			}
			if (RbWeekly.Checked)
			{
				return ScheduleType.Weekly;
			}
			if (RbMonthly.Checked)
			{
				return ScheduleType.Monthly;
			}
			return ScheduleType.None;
		}
	}

	private DateOptions CurrentWebDateOptions
	{
		get
		{
			if (m_dateOptions == null)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(Context);
				m_dateOptions = new DateOptions(contextWeb.Locale.LCID.ToString(CultureInfo.InvariantCulture), (SPCalendarType)contextWeb.RegionalSettings.CalendarType, null, null, null, null, null);
			}
			return m_dateOptions;
		}
	}

	public string ErrorMessage
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (ViewState[s_ErrorMessage] == null)
			{
				ViewState[s_ErrorMessage] = string.Empty;
			}
			return (string)ViewState[s_ErrorMessage];
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			ViewState[s_ErrorMessage] = value;
		}
	}

	public bool IsValid
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (ViewState[s_IsValid] == null)
			{
				ViewState[s_IsValid] = true;
			}
			return (bool)ViewState[s_IsValid];
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			ViewState[s_IsValid] = value;
		}
	}

	public bool Enabled
	{
		get
		{
			if (ViewState["ControlEnabled"] == null)
			{
				ViewState["ControlEnabled"] = true;
			}
			return (bool)ViewState["ControlEnabled"];
		}
		set
		{
			ViewState["ControlEnabled"] = value;
		}
	}

	public string ScheduleString
	{
		get
		{
			return Schedule.ToString();
		}
		set
		{
			Schedule = SPSchedule.FromString(value);
		}
	}

	public SPSchedule Schedule
	{
		get
		{
			EnsureChildControls();
			SPSchedule result = null;
			switch (SelectedScheduleType)
			{
			case ScheduleType.Minutely:
			{
				SPMinuteSchedule sPMinuteSchedule = new SPMinuteSchedule();
				sPMinuteSchedule.Interval = int.Parse(TxtMinutelyInterval.Text.Trim(), CultureInfo.InvariantCulture);
				result = sPMinuteSchedule;
				break;
			}
			case ScheduleType.Hourly:
			{
				SPHourlySchedule sPHourlySchedule = new SPHourlySchedule();
				sPHourlySchedule.BeginMinute = int.Parse(TxtHourlyMinuteBegin.Text.Trim(), CultureInfo.InvariantCulture);
				sPHourlySchedule.EndMinute = int.Parse(TxtHourlyMinuteEnd.Text.Trim(), CultureInfo.InvariantCulture);
				result = sPHourlySchedule;
				break;
			}
			case ScheduleType.Daily:
			{
				SPDailySchedule sPDailySchedule = new SPDailySchedule();
				StoreTimeInSchedule(sPDailySchedule, DdlDailyHourBegin, DdlDailyMinuteBegin, DdlDailyHourEnd, DdlDailyMinuteEnd);
				result = sPDailySchedule;
				break;
			}
			case ScheduleType.Weekly:
			{
				SPWeeklySchedule sPWeeklySchedule = new SPWeeklySchedule();
				sPWeeklySchedule.BeginDayOfWeek = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), DdlWeeklyDayBegin.SelectedValue);
				sPWeeklySchedule.EndDayOfWeek = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), DdlWeeklyDayEnd.SelectedValue);
				StoreTimeInSchedule(sPWeeklySchedule, DdlWeeklyHourBegin, DdlWeeklyMinuteBegin, DdlWeeklyHourEnd, DdlWeeklyMinuteEnd);
				result = sPWeeklySchedule;
				break;
			}
			case ScheduleType.Monthly:
				if (RbMonthlyByDate.Checked)
				{
					SPMonthlySchedule sPMonthlySchedule = new SPMonthlySchedule();
					sPMonthlySchedule.BeginDay = int.Parse(DdlMonthlyDateBegin.SelectedValue, CultureInfo.InvariantCulture);
					sPMonthlySchedule.EndDay = int.Parse(DdlMonthlyDateEnd.SelectedValue, CultureInfo.InvariantCulture);
					StoreTimeInSchedule(sPMonthlySchedule, DdlMonthlyByDateHourBegin, DdlMonthlyByDateMinuteBegin, DdlMonthlyByDateHourEnd, DdlMonthlyByDateMinuteEnd);
					result = sPMonthlySchedule;
				}
				else if (RbMonthlyByDay.Checked)
				{
					SPMonthlyByDaySchedule sPMonthlyByDaySchedule = new SPMonthlyByDaySchedule();
					sPMonthlyByDaySchedule.BeginWeek = (WeekOfMonth)Enum.Parse(typeof(WeekOfMonth), DdlMonthlyWeekBegin.SelectedValue, ignoreCase: true);
					sPMonthlyByDaySchedule.BeginDay = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), DdlMonthlyDayBegin.SelectedValue);
					sPMonthlyByDaySchedule.BeginHour = DdlMonthlyByDayHourBegin.SelectedIndex;
					sPMonthlyByDaySchedule.BeginMinute = int.Parse(DdlMonthlyByDayMinuteBegin.SelectedValue, CultureInfo.InvariantCulture);
					result = sPMonthlyByDaySchedule;
				}
				break;
			default:
				throw new SPException();
			}
			return result;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("Schedule");
			}
			EnsureChildControls();
			bool flag = false;
			try
			{
				Type type = value.GetType();
				if (type == typeof(SPMinuteSchedule))
				{
					SPMinuteSchedule sPMinuteSchedule = value as SPMinuteSchedule;
					RbMinutely.Checked = true;
					TxtMinutelyInterval.Text = sPMinuteSchedule.Interval.ToString(CultureInfo.InvariantCulture);
				}
				else if (type == typeof(SPHourlySchedule))
				{
					SPHourlySchedule sPHourlySchedule = value as SPHourlySchedule;
					RbHourly.Checked = true;
					TxtHourlyMinuteBegin.Text = sPHourlySchedule.BeginMinute.ToString(CultureInfo.InvariantCulture);
					TxtHourlyMinuteEnd.Text = sPHourlySchedule.EndMinute.ToString(CultureInfo.InvariantCulture);
				}
				else if (type == typeof(SPDailySchedule))
				{
					SPDailySchedule s = value as SPDailySchedule;
					RbDaily.Checked = true;
					SetTimeControlsFromSchedule(s, DdlDailyHourBegin, DdlDailyMinuteBegin, DdlDailyHourEnd, DdlDailyMinuteEnd);
				}
				else if (type == typeof(SPWeeklySchedule))
				{
					SPWeeklySchedule sPWeeklySchedule = value as SPWeeklySchedule;
					RbWeekly.Checked = true;
					DdlWeeklyDayBegin.SelectedIndex = (int)sPWeeklySchedule.BeginDayOfWeek;
					DdlWeeklyDayEnd.SelectedIndex = (int)sPWeeklySchedule.EndDayOfWeek;
					SetTimeControlsFromSchedule(sPWeeklySchedule, DdlWeeklyHourBegin, DdlWeeklyMinuteBegin, DdlWeeklyHourEnd, DdlWeeklyMinuteEnd);
				}
				else if (type == typeof(SPMonthlySchedule))
				{
					SPMonthlySchedule sPMonthlySchedule = value as SPMonthlySchedule;
					RbMonthly.Checked = true;
					RbMonthlyByDate.Checked = true;
					RbMonthlyByDay.Checked = false;
					DdlMonthlyDateBegin.SelectedIndex = sPMonthlySchedule.BeginDay - 1;
					DdlMonthlyDateEnd.SelectedIndex = sPMonthlySchedule.EndDay - 1;
					SetTimeControlsFromSchedule(sPMonthlySchedule, DdlMonthlyByDateHourBegin, DdlMonthlyByDateMinuteBegin, DdlMonthlyByDateHourEnd, DdlMonthlyByDateMinuteEnd);
				}
				else if (type == typeof(SPMonthlyByDaySchedule))
				{
					SPMonthlyByDaySchedule sPMonthlyByDaySchedule = value as SPMonthlyByDaySchedule;
					RbMonthly.Checked = true;
					RbMonthlyByDate.Checked = false;
					RbMonthlyByDay.Checked = true;
					DdlMonthlyWeekBegin.SelectedIndex = (int)sPMonthlyByDaySchedule.BeginWeek;
					DdlMonthlyDayBegin.SelectedIndex = (int)sPMonthlyByDaySchedule.BeginDay;
					DdlMonthlyByDayHourBegin.SelectedIndex = sPMonthlyByDaySchedule.BeginHour;
					DdlMonthlyByDayMinuteBegin.SelectedIndex = sPMonthlyByDaySchedule.BeginMinute / 15;
				}
				else
				{
					flag = true;
				}
			}
			catch
			{
				flag = true;
			}
			if (flag)
			{
				RbHourly.Checked = true;
				TxtHourlyMinuteBegin.Text = s_HourlyScheduleIntervalFromDefault;
				TxtHourlyMinuteEnd.Text = s_HourlyScheduleIntervalToDefault;
			}
		}
	}

	public bool Minutes { get; set; }

	public bool Daily { get; set; }

	public bool Hourly { get; set; }

	public bool Weekly { get; set; }

	public bool Monthly { get; set; }

	[Obsolete("There is no longer a divider line in the schedule picker.", false)]
	public bool Divider
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.Validators.Add(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (!base.IsPostBack)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			string[] hoursString = CurrentWebDateOptions.GetHoursString(contextWeb.RegionalSettings.Time24, hasMinutes: false);
			DropDownList[] array = new DropDownList[7] { DdlDailyHourBegin, DdlDailyHourEnd, DdlWeeklyHourBegin, DdlWeeklyHourEnd, DdlMonthlyByDateHourBegin, DdlMonthlyByDateHourEnd, DdlMonthlyByDayHourBegin };
			DropDownList[] array2 = array;
			foreach (DropDownList dropDownList in array2)
			{
				dropDownList.DataSource = hoursString;
				dropDownList.DataBind();
			}
		}
		base.OnLoad(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		RbMinutely.Visible = Minutes;
		RbHourly.Visible = Hourly;
		RbDaily.Visible = Daily;
		RbWeekly.Visible = Weekly;
		RbMonthly.Visible = Monthly;
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Validate()
	{
		IsValid = true;
		if (!Enabled)
		{
			return;
		}
		try
		{
			if (Schedule == null)
			{
				IsValid = false;
			}
		}
		catch
		{
			IsValid = false;
		}
		if (!IsValid)
		{
			switch (SelectedScheduleType)
			{
			case ScheduleType.Minutely:
				ErrorMessage = SPResource.GetString("SchedulePickerMinSchdError");
				break;
			case ScheduleType.Hourly:
				ErrorMessage = SPResource.GetString("SchedulePickerHourSchdError");
				break;
			default:
				ErrorMessage = SPResource.GetString("SchedulePickerError");
				break;
			}
		}
	}

	private static void StoreTimeInSchedule(SPDailySchedule s, DropDownList ddlBeginHour, DropDownList ddlBeginMinute, DropDownList ddlEndHour, DropDownList ddlEndMinute)
	{
		s.BeginHour = ddlBeginHour.SelectedIndex;
		s.EndHour = ddlEndHour.SelectedIndex;
		s.BeginMinute = int.Parse(ddlBeginMinute.SelectedValue, CultureInfo.InvariantCulture);
		s.EndMinute = int.Parse(ddlEndMinute.SelectedValue, CultureInfo.InvariantCulture);
	}

	private static void SetTimeControlsFromSchedule(SPDailySchedule s, DropDownList ddlBeginHour, DropDownList ddlBeginMinute, DropDownList ddlEndHour, DropDownList ddlEndMinute)
	{
		ddlBeginHour.SelectedIndex = s.BeginHour;
		ddlBeginMinute.SelectedIndex = s.BeginMinute / 15;
		ddlEndHour.SelectedIndex = s.EndHour;
		ddlEndMinute.SelectedIndex = s.EndMinute / 15;
	}
}
