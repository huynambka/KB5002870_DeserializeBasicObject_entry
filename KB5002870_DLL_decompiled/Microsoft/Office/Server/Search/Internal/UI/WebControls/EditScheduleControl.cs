using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditScheduleControl : UserControl
{
	internal const string DailyScheduleLabel = "daily";

	internal const string WeeklyScheduleLabel = "weekly";

	internal const string MonthlyScheduleLabel = "monthly";

	internal const string CheckBoxCheckedLabel = "checked";

	protected PageLevelError pageLevelError;

	protected InputFormDynamicSection dailyIntervalValidator;

	protected InputFormDynamicSection dailyTaskIntervalValidator;

	protected InputFormDynamicSection dailyTaskDurationValidator;

	protected InputFormDynamicSection weeklyIntervalValidator;

	protected InputFormDynamicSection weeklyTaskIntervalValidator;

	protected InputFormDynamicSection weeklyTaskDurationValidator;

	protected InputFormDynamicSection weeklyDayValidator;

	protected InputFormDynamicSection monthlyMonthValidator;

	protected InputFormDynamicSection monthlyTaskIntervalValidator;

	protected InputFormDynamicSection monthlyTaskDurationValidator;

	protected InputFormRadioButton scheduleDaily;

	protected InputFormRadioButton scheduleWeekly;

	protected InputFormRadioButton scheduleMonthly;

	protected TextBoxLoc dailyIntervalText;

	protected InputFormDropDownList dailyStartTimeList;

	protected InputFormCheckBox dailyRepeatTaskCheck;

	protected TextBoxLoc dailyTaskIntervalText;

	protected TextBoxLoc dailyTaskDurationText;

	protected InputFormCustomValidator dailyValidator;

	protected TextBoxLoc weeklyIntervalText;

	protected CheckBoxLoc weeklyDayMonday;

	protected CheckBoxLoc weeklyDayTuesday;

	protected CheckBoxLoc weeklyDayWednesday;

	protected CheckBoxLoc weeklyDayThursday;

	protected CheckBoxLoc weeklyDayFriday;

	protected CheckBoxLoc weeklyDaySaturday;

	protected CheckBoxLoc weeklyDaySunday;

	protected InputFormDropDownList weeklyStartTimeList;

	protected InputFormCheckBox weeklyRepeatTaskCheck;

	protected TextBoxLoc weeklyTaskIntervalText;

	protected TextBoxLoc weeklyTaskDurationText;

	protected InputFormDropDownList monthlyDayList;

	protected CheckBoxLoc monthlyJanuaryCheck;

	protected CheckBoxLoc monthlyFebruaryCheck;

	protected CheckBoxLoc monthlyMarchCheck;

	protected CheckBoxLoc monthlyAprilCheck;

	protected CheckBoxLoc monthlyMayCheck;

	protected CheckBoxLoc monthlyJuneCheck;

	protected CheckBoxLoc monthlyJulyCheck;

	protected CheckBoxLoc monthlyAugustCheck;

	protected CheckBoxLoc monthlySeptemberCheck;

	protected CheckBoxLoc monthlyOctoberCheck;

	protected CheckBoxLoc monthlyNovemberCheck;

	protected CheckBoxLoc monthlyDecemberCheck;

	protected InputFormDropDownList monthlyStartTimeList;

	protected InputFormCheckBox monthlyRepeatTaskCheck;

	protected TextBoxLoc monthlyTaskIntervalText;

	protected TextBoxLoc monthlyTaskDurationText;

	private SearchServiceApplication searchApp;

	private SearchUserControlMode userControlMode;

	internal SearchServiceApplication SearchApp
	{
		get
		{
			return searchApp;
		}
		set
		{
			searchApp = value;
		}
	}

	public SearchUserControlMode UserControlMode
	{
		get
		{
			return userControlMode;
		}
		set
		{
			userControlMode = value;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		RegisterScripts();
		if (base.IsPostBack)
		{
			return;
		}
		((Control)(object)scheduleDaily).Focus();
		SPWeb web = SPContext.GetContext(HttpContext.Current).Web;
		DateOptions val = new DateOptions(web.Locale.LCID.ToString(CultureInfo.InvariantCulture), (SPCalendarType)web.RegionalSettings.CalendarType, (string)null, (string)null, (string)null, (string)null, (string)null);
		((BaseDataBoundControl)(object)dailyStartTimeList).DataSource = val.GetHoursString(web.RegionalSettings.Time24, true);
		((Control)(object)dailyStartTimeList).DataBind();
		((BaseDataBoundControl)(object)weeklyStartTimeList).DataSource = val.GetHoursString(web.RegionalSettings.Time24, true);
		((Control)(object)weeklyStartTimeList).DataBind();
		((BaseDataBoundControl)(object)monthlyStartTimeList).DataSource = val.GetHoursString(web.RegionalSettings.Time24, true);
		((Control)(object)monthlyStartTimeList).DataBind();
		for (int i = 1; i < 32; i++)
		{
			((ListControl)(object)monthlyDayList).Items.Add(i.ToString(NumberFormatInfo.CurrentInfo));
		}
		if (base.Request.QueryString["scheduleDescription"] != null)
		{
			string desc = base.Request.QueryString["scheduleDescription"];
			Schedule schedule = FindSchedule(desc);
			if (schedule == null)
			{
				pageLevelError.ErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.EditSchedule_DoesNotExist_Error);
			}
			else if (schedule is DailySchedule)
			{
				DailySchedule dailySchedule = schedule as DailySchedule;
				((CheckBox)(object)scheduleDaily).Checked = true;
				((TextBox)(object)dailyIntervalText).Text = dailySchedule.DaysInterval.ToString(NumberFormatInfo.CurrentInfo);
				((ListControl)(object)dailyStartTimeList).SelectedIndex = schedule.StartHour;
				if (dailySchedule.RepeatInterval == 0 && dailySchedule.RepeatDuration == 0)
				{
					((CheckBox)(object)dailyRepeatTaskCheck).Checked = false;
					((TextBox)(object)dailyTaskIntervalText).Text = "5";
					((TextBox)(object)dailyTaskDurationText).Text = "1440";
				}
				else
				{
					((CheckBox)(object)dailyRepeatTaskCheck).Checked = true;
					((TextBox)(object)dailyTaskIntervalText).Text = dailySchedule.RepeatInterval.ToString(NumberFormatInfo.CurrentInfo);
					((TextBox)(object)dailyTaskDurationText).Text = dailySchedule.RepeatDuration.ToString(NumberFormatInfo.CurrentInfo);
				}
			}
			else if (schedule is WeeklySchedule)
			{
				WeeklySchedule weeklySchedule = schedule as WeeklySchedule;
				((CheckBox)(object)scheduleWeekly).Checked = true;
				((TextBox)(object)weeklyIntervalText).Text = weeklySchedule.WeeksInterval.ToString(NumberFormatInfo.CurrentInfo);
				if ((weeklySchedule.DaysOfWeek & DaysOfWeek.Monday) != 0)
				{
					((CheckBox)(object)weeklyDayMonday).Checked = true;
				}
				if ((weeklySchedule.DaysOfWeek & DaysOfWeek.Tuesday) != 0)
				{
					((CheckBox)(object)weeklyDayTuesday).Checked = true;
				}
				if ((weeklySchedule.DaysOfWeek & DaysOfWeek.Wednesday) != 0)
				{
					((CheckBox)(object)weeklyDayWednesday).Checked = true;
				}
				if ((weeklySchedule.DaysOfWeek & DaysOfWeek.Thursday) != 0)
				{
					((CheckBox)(object)weeklyDayThursday).Checked = true;
				}
				if ((weeklySchedule.DaysOfWeek & DaysOfWeek.Friday) != 0)
				{
					((CheckBox)(object)weeklyDayFriday).Checked = true;
				}
				if ((weeklySchedule.DaysOfWeek & DaysOfWeek.Saturday) != 0)
				{
					((CheckBox)(object)weeklyDaySaturday).Checked = true;
				}
				if ((weeklySchedule.DaysOfWeek & DaysOfWeek.Sunday) != 0)
				{
					((CheckBox)(object)weeklyDaySunday).Checked = true;
				}
				((ListControl)(object)weeklyStartTimeList).SelectedIndex = schedule.StartHour;
				if (weeklySchedule.RepeatInterval == 0 && weeklySchedule.RepeatDuration == 0)
				{
					((CheckBox)(object)weeklyRepeatTaskCheck).Checked = false;
					((TextBox)(object)weeklyTaskIntervalText).Text = "5";
					((TextBox)(object)weeklyTaskDurationText).Text = "1440";
				}
				else
				{
					((CheckBox)(object)weeklyRepeatTaskCheck).Checked = true;
					((TextBox)(object)weeklyTaskIntervalText).Text = weeklySchedule.RepeatInterval.ToString(NumberFormatInfo.CurrentInfo);
					((TextBox)(object)weeklyTaskDurationText).Text = weeklySchedule.RepeatDuration.ToString(NumberFormatInfo.CurrentInfo);
				}
			}
			else if (schedule is MonthlyDateSchedule)
			{
				MonthlyDateSchedule monthlyDateSchedule = schedule as MonthlyDateSchedule;
				((CheckBox)(object)scheduleMonthly).Checked = true;
				((ListControl)(object)monthlyDayList).SelectedIndex = (int)Math.Log((double)monthlyDateSchedule.DaysOfMonth, 2.0);
				((CheckBox)(object)monthlyJanuaryCheck).Checked = (monthlyDateSchedule.MonthsOfYear & MonthsOfYear.January) > (MonthsOfYear)0;
				((CheckBox)(object)monthlyFebruaryCheck).Checked = (monthlyDateSchedule.MonthsOfYear & MonthsOfYear.February) > (MonthsOfYear)0;
				((CheckBox)(object)monthlyMarchCheck).Checked = (monthlyDateSchedule.MonthsOfYear & MonthsOfYear.March) > (MonthsOfYear)0;
				((CheckBox)(object)monthlyAprilCheck).Checked = (monthlyDateSchedule.MonthsOfYear & MonthsOfYear.April) > (MonthsOfYear)0;
				((CheckBox)(object)monthlyMayCheck).Checked = (monthlyDateSchedule.MonthsOfYear & MonthsOfYear.May) > (MonthsOfYear)0;
				((CheckBox)(object)monthlyJuneCheck).Checked = (monthlyDateSchedule.MonthsOfYear & MonthsOfYear.June) > (MonthsOfYear)0;
				((CheckBox)(object)monthlyJulyCheck).Checked = (monthlyDateSchedule.MonthsOfYear & MonthsOfYear.July) > (MonthsOfYear)0;
				((CheckBox)(object)monthlyAugustCheck).Checked = (monthlyDateSchedule.MonthsOfYear & MonthsOfYear.August) > (MonthsOfYear)0;
				((CheckBox)(object)monthlySeptemberCheck).Checked = (monthlyDateSchedule.MonthsOfYear & MonthsOfYear.September) > (MonthsOfYear)0;
				((CheckBox)(object)monthlyOctoberCheck).Checked = (monthlyDateSchedule.MonthsOfYear & MonthsOfYear.October) > (MonthsOfYear)0;
				((CheckBox)(object)monthlyNovemberCheck).Checked = (monthlyDateSchedule.MonthsOfYear & MonthsOfYear.November) > (MonthsOfYear)0;
				((CheckBox)(object)monthlyDecemberCheck).Checked = (monthlyDateSchedule.MonthsOfYear & MonthsOfYear.December) > (MonthsOfYear)0;
				((ListControl)(object)monthlyStartTimeList).SelectedIndex = schedule.StartHour;
				if (monthlyDateSchedule.RepeatInterval == 0 && monthlyDateSchedule.RepeatDuration == 0)
				{
					((CheckBox)(object)monthlyRepeatTaskCheck).Checked = false;
					((TextBox)(object)monthlyTaskIntervalText).Text = "5";
					((TextBox)(object)monthlyTaskDurationText).Text = "1440";
				}
				else
				{
					((CheckBox)(object)monthlyRepeatTaskCheck).Checked = true;
					((TextBox)(object)monthlyTaskIntervalText).Text = monthlyDateSchedule.RepeatInterval.ToString(NumberFormatInfo.CurrentInfo);
					((TextBox)(object)monthlyTaskDurationText).Text = monthlyDateSchedule.RepeatDuration.ToString(NumberFormatInfo.CurrentInfo);
				}
			}
		}
		else
		{
			if (base.Request.QueryString["params"] == null)
			{
				return;
			}
			string text = ";";
			string[] array = base.Request.QueryString["params"].Split(text.ToCharArray());
			if (array[0] == "daily")
			{
				((CheckBox)(object)scheduleDaily).Checked = true;
				((CheckBox)(object)scheduleWeekly).Checked = false;
				((CheckBox)(object)scheduleMonthly).Checked = false;
				((TextBox)(object)dailyIntervalText).Text = array[1];
				((ListControl)(object)dailyStartTimeList).SelectedIndex = int.Parse(array[2], NumberFormatInfo.CurrentInfo);
				if (array[3] == "checked")
				{
					((CheckBox)(object)dailyRepeatTaskCheck).Checked = true;
					((TextBox)(object)dailyTaskIntervalText).Text = array[4];
					((TextBox)(object)dailyTaskDurationText).Text = array[5];
				}
				else
				{
					((CheckBox)(object)dailyRepeatTaskCheck).Checked = false;
					((TextBox)(object)dailyTaskIntervalText).Text = "5";
					((TextBox)(object)dailyTaskDurationText).Text = "1440";
				}
			}
			else if (array[0] == "weekly")
			{
				((CheckBox)(object)scheduleDaily).Checked = false;
				((CheckBox)(object)scheduleWeekly).Checked = true;
				((CheckBox)(object)scheduleMonthly).Checked = false;
				((TextBox)(object)weeklyIntervalText).Text = array[1];
				((CheckBox)(object)weeklyDayMonday).Checked = array[2] == "checked";
				((CheckBox)(object)weeklyDayTuesday).Checked = array[3] == "checked";
				((CheckBox)(object)weeklyDayWednesday).Checked = array[4] == "checked";
				((CheckBox)(object)weeklyDayThursday).Checked = array[5] == "checked";
				((CheckBox)(object)weeklyDayFriday).Checked = array[6] == "checked";
				((CheckBox)(object)weeklyDaySaturday).Checked = array[7] == "checked";
				((CheckBox)(object)weeklyDaySunday).Checked = array[8] == "checked";
				((ListControl)(object)weeklyStartTimeList).SelectedIndex = int.Parse(array[9], NumberFormatInfo.CurrentInfo);
				if (array[10] == "checked")
				{
					((CheckBox)(object)weeklyRepeatTaskCheck).Checked = true;
					((TextBox)(object)weeklyTaskIntervalText).Text = array[11];
					((TextBox)(object)weeklyTaskDurationText).Text = array[12];
				}
				else
				{
					((CheckBox)(object)weeklyRepeatTaskCheck).Checked = false;
					((TextBox)(object)weeklyTaskIntervalText).Text = "5";
					((TextBox)(object)weeklyTaskDurationText).Text = "1440";
				}
			}
			else if (array[0] == "monthly")
			{
				((CheckBox)(object)scheduleDaily).Checked = false;
				((CheckBox)(object)scheduleWeekly).Checked = false;
				((CheckBox)(object)scheduleMonthly).Checked = true;
				((ListControl)(object)monthlyDayList).SelectedIndex = int.Parse(array[1], NumberFormatInfo.CurrentInfo) - 1;
				((CheckBox)(object)monthlyJanuaryCheck).Checked = array[2] == "checked";
				((CheckBox)(object)monthlyFebruaryCheck).Checked = array[3] == "checked";
				((CheckBox)(object)monthlyMarchCheck).Checked = array[4] == "checked";
				((CheckBox)(object)monthlyAprilCheck).Checked = array[5] == "checked";
				((CheckBox)(object)monthlyMayCheck).Checked = array[6] == "checked";
				((CheckBox)(object)monthlyJuneCheck).Checked = array[7] == "checked";
				((CheckBox)(object)monthlyJulyCheck).Checked = array[8] == "checked";
				((CheckBox)(object)monthlyAugustCheck).Checked = array[9] == "checked";
				((CheckBox)(object)monthlySeptemberCheck).Checked = array[10] == "checked";
				((CheckBox)(object)monthlyOctoberCheck).Checked = array[11] == "checked";
				((CheckBox)(object)monthlyNovemberCheck).Checked = array[12] == "checked";
				((CheckBox)(object)monthlyDecemberCheck).Checked = array[13] == "checked";
				((ListControl)(object)monthlyStartTimeList).SelectedIndex = int.Parse(array[14], NumberFormatInfo.CurrentInfo);
				if (array[15] == "checked")
				{
					((CheckBox)(object)monthlyRepeatTaskCheck).Checked = true;
					((TextBox)(object)monthlyTaskIntervalText).Text = array[16];
					((TextBox)(object)monthlyTaskDurationText).Text = array[17];
				}
				else
				{
					((CheckBox)(object)monthlyRepeatTaskCheck).Checked = false;
					((TextBox)(object)monthlyTaskIntervalText).Text = "5";
					((TextBox)(object)monthlyTaskDurationText).Text = "1440";
				}
			}
		}
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		if (!Page.IsValid)
		{
			return;
		}
		Schedule schedule = null;
		if (((CheckBox)(object)scheduleDaily).Checked)
		{
			schedule = MakeDailySchedule();
		}
		else if (((CheckBox)(object)scheduleWeekly).Checked)
		{
			schedule = MakeWeeklySchedule();
		}
		else
		{
			if (!((CheckBox)(object)scheduleMonthly).Checked)
			{
				return;
			}
			schedule = MakeMonthlySchedule();
		}
		string text = "[";
		string empty = string.Empty;
		try
		{
			empty = schedule.Description;
		}
		catch (Exception ex)
		{
			pageLevelError.ErrorText = ex.Message;
			return;
		}
		empty = empty.Replace("'", "\\'");
		text = text + "'" + empty + "', ";
		if (((CheckBox)(object)scheduleDaily).Checked)
		{
			text += BuildStringForDaily();
		}
		else if (((CheckBox)(object)scheduleWeekly).Checked)
		{
			text += BuildStringForWeekly();
		}
		else
		{
			if (!((CheckBox)(object)scheduleMonthly).Checked)
			{
				return;
			}
			text += BuildStringForMonthly();
		}
		text += "]";
		string script = "<script language='javascript'>\r\n                var returnValue = " + text + ";\r\n                window.frameElement.commonModalDialogClose(1, returnValue);\r\n                </script>";
		Page.ClientScript.RegisterStartupScript(GetType(), "__CloseWindow__", script);
	}

	private string BuildStringForMonthly()
	{
		string format = "\"{0};{1};{2};{3};{4};{5};{6};{7};{8};{9};{10};{11};{12};{13};{14};{15};{16};{17};\"";
		return string.Format(CultureInfo.CurrentCulture, format, "monthly", (((ListControl)(object)monthlyDayList).SelectedIndex + 1).ToString(CultureInfo.CurrentCulture), ((CheckBox)(object)monthlyJanuaryCheck).Checked ? "checked" : "unchecked", ((CheckBox)(object)monthlyFebruaryCheck).Checked ? "checked" : "unchecked", ((CheckBox)(object)monthlyMarchCheck).Checked ? "checked" : "unchecked", ((CheckBox)(object)monthlyAprilCheck).Checked ? "checked" : "unchecked", ((CheckBox)(object)monthlyMayCheck).Checked ? "checked" : "unchecked", ((CheckBox)(object)monthlyJuneCheck).Checked ? "checked" : "unchecked", ((CheckBox)(object)monthlyJulyCheck).Checked ? "checked" : "unchecked", ((CheckBox)(object)monthlyAugustCheck).Checked ? "checked" : "unchecked", ((CheckBox)(object)monthlySeptemberCheck).Checked ? "checked" : "unchecked", ((CheckBox)(object)monthlyOctoberCheck).Checked ? "checked" : "unchecked", ((CheckBox)(object)monthlyNovemberCheck).Checked ? "checked" : "unchecked", ((CheckBox)(object)monthlyDecemberCheck).Checked ? "checked" : "unchecked", ((ListControl)(object)monthlyStartTimeList).SelectedIndex.ToString(CultureInfo.CurrentCulture), ((CheckBox)(object)monthlyRepeatTaskCheck).Checked ? "checked" : "unchecked", ((TextBox)(object)monthlyTaskIntervalText).Text, ((TextBox)(object)monthlyTaskDurationText).Text);
	}

	private string BuildStringForWeekly()
	{
		string format = "\"{0};{1};{2};{3};{4};{5};{6};{7};{8};{9};{10};{11};{12};\"";
		return string.Format(CultureInfo.CurrentCulture, format, "weekly", ((TextBox)(object)weeklyIntervalText).Text, ((CheckBox)(object)weeklyDayMonday).Checked ? "checked" : "unchecked", ((CheckBox)(object)weeklyDayTuesday).Checked ? "checked" : "unchecked", ((CheckBox)(object)weeklyDayWednesday).Checked ? "checked" : "unchecked", ((CheckBox)(object)weeklyDayThursday).Checked ? "checked" : "unchecked", ((CheckBox)(object)weeklyDayFriday).Checked ? "checked" : "unchecked", ((CheckBox)(object)weeklyDaySaturday).Checked ? "checked" : "unchecked", ((CheckBox)(object)weeklyDaySunday).Checked ? "checked" : "unchecked", ((ListControl)(object)weeklyStartTimeList).SelectedIndex.ToString(CultureInfo.CurrentCulture), ((CheckBox)(object)weeklyRepeatTaskCheck).Checked ? "checked" : "unchecked", ((TextBox)(object)weeklyTaskIntervalText).Text, ((TextBox)(object)weeklyTaskDurationText).Text);
	}

	private string BuildStringForDaily()
	{
		string format = "\"{0};{1};{2};{3};{4};{5};\"";
		return string.Format(CultureInfo.CurrentCulture, format, "daily", ((TextBox)(object)dailyIntervalText).Text, ((ListControl)(object)dailyStartTimeList).SelectedIndex.ToString(CultureInfo.CurrentCulture), ((CheckBox)(object)dailyRepeatTaskCheck).Checked ? "checked" : "unchecked", ((TextBox)(object)dailyTaskIntervalText).Text, ((TextBox)(object)dailyTaskDurationText).Text);
	}

	private Schedule MakeMonthlySchedule()
	{
		Schedule schedule = new MonthlyDateSchedule(SearchApp);
		MonthlyDateSchedule monthlyDateSchedule = schedule as MonthlyDateSchedule;
		monthlyDateSchedule.DaysOfMonth = (DaysOfMonth)Math.Pow(2.0, ((ListControl)(object)monthlyDayList).SelectedIndex);
		MonthsOfYear monthsOfYear = (MonthsOfYear)0;
		monthsOfYear = (MonthsOfYear)((int)monthsOfYear | (((CheckBox)(object)monthlyJanuaryCheck).Checked ? 1 : 0));
		monthsOfYear = (MonthsOfYear)((int)monthsOfYear | (((CheckBox)(object)monthlyFebruaryCheck).Checked ? 2 : 0));
		monthsOfYear = (MonthsOfYear)((int)monthsOfYear | (((CheckBox)(object)monthlyMarchCheck).Checked ? 4 : 0));
		monthsOfYear = (MonthsOfYear)((int)monthsOfYear | (((CheckBox)(object)monthlyAprilCheck).Checked ? 8 : 0));
		monthsOfYear = (MonthsOfYear)((int)monthsOfYear | (((CheckBox)(object)monthlyMayCheck).Checked ? 16 : 0));
		monthsOfYear = (MonthsOfYear)((int)monthsOfYear | (((CheckBox)(object)monthlyJuneCheck).Checked ? 32 : 0));
		monthsOfYear = (MonthsOfYear)((int)monthsOfYear | (((CheckBox)(object)monthlyJulyCheck).Checked ? 64 : 0));
		monthsOfYear = (MonthsOfYear)((int)monthsOfYear | (((CheckBox)(object)monthlyAugustCheck).Checked ? 128 : 0));
		monthsOfYear = (MonthsOfYear)((int)monthsOfYear | (((CheckBox)(object)monthlySeptemberCheck).Checked ? 256 : 0));
		monthsOfYear = (MonthsOfYear)((int)monthsOfYear | (((CheckBox)(object)monthlyOctoberCheck).Checked ? 512 : 0));
		monthsOfYear = (MonthsOfYear)((int)monthsOfYear | (((CheckBox)(object)monthlyNovemberCheck).Checked ? 1024 : 0));
		monthsOfYear = (MonthsOfYear)((int)monthsOfYear | (((CheckBox)(object)monthlyDecemberCheck).Checked ? 2048 : 0));
		monthlyDateSchedule.MonthsOfYear = monthsOfYear;
		monthlyDateSchedule.StartHour = ((ListControl)(object)monthlyStartTimeList).SelectedIndex;
		if (((CheckBox)(object)monthlyRepeatTaskCheck).Checked)
		{
			monthlyDateSchedule.RepeatInterval = int.Parse(((TextBox)(object)monthlyTaskIntervalText).Text, NumberFormatInfo.CurrentInfo);
			monthlyDateSchedule.RepeatDuration = int.Parse(((TextBox)(object)monthlyTaskDurationText).Text, NumberFormatInfo.CurrentInfo);
		}
		return schedule;
	}

	private Schedule MakeWeeklySchedule()
	{
		Schedule schedule = new WeeklySchedule(SearchApp);
		WeeklySchedule weeklySchedule = schedule as WeeklySchedule;
		DaysOfWeek daysOfWeek = (DaysOfWeek)0;
		daysOfWeek = (DaysOfWeek)((int)daysOfWeek | (((CheckBox)(object)weeklyDayMonday).Checked ? 2 : 0));
		daysOfWeek = (DaysOfWeek)((int)daysOfWeek | (((CheckBox)(object)weeklyDayTuesday).Checked ? 4 : 0));
		daysOfWeek = (DaysOfWeek)((int)daysOfWeek | (((CheckBox)(object)weeklyDayWednesday).Checked ? 8 : 0));
		daysOfWeek = (DaysOfWeek)((int)daysOfWeek | (((CheckBox)(object)weeklyDayThursday).Checked ? 16 : 0));
		daysOfWeek = (DaysOfWeek)((int)daysOfWeek | (((CheckBox)(object)weeklyDayFriday).Checked ? 32 : 0));
		daysOfWeek = (DaysOfWeek)((int)daysOfWeek | (((CheckBox)(object)weeklyDaySaturday).Checked ? 64 : 0));
		daysOfWeek = (DaysOfWeek)((int)daysOfWeek | (((CheckBox)(object)weeklyDaySunday).Checked ? 1 : 0));
		weeklySchedule.DaysOfWeek = daysOfWeek;
		weeklySchedule.WeeksInterval = int.Parse(((TextBox)(object)weeklyIntervalText).Text, NumberFormatInfo.CurrentInfo);
		weeklySchedule.StartHour = ((ListControl)(object)weeklyStartTimeList).SelectedIndex;
		if (((CheckBox)(object)weeklyRepeatTaskCheck).Checked)
		{
			weeklySchedule.RepeatInterval = int.Parse(((TextBox)(object)weeklyTaskIntervalText).Text, NumberFormatInfo.CurrentInfo);
			weeklySchedule.RepeatDuration = int.Parse(((TextBox)(object)weeklyTaskDurationText).Text, NumberFormatInfo.CurrentInfo);
		}
		return schedule;
	}

	private Schedule MakeDailySchedule()
	{
		Schedule schedule = new DailySchedule(SearchApp);
		DailySchedule dailySchedule = schedule as DailySchedule;
		dailySchedule.DaysInterval = int.Parse(((TextBox)(object)dailyIntervalText).Text, NumberFormatInfo.CurrentInfo);
		dailySchedule.StartHour = ((ListControl)(object)dailyStartTimeList).SelectedIndex;
		if (((CheckBox)(object)dailyRepeatTaskCheck).Checked)
		{
			dailySchedule.RepeatInterval = int.Parse(((TextBox)(object)dailyTaskIntervalText).Text, NumberFormatInfo.CurrentInfo);
			dailySchedule.RepeatDuration = int.Parse(((TextBox)(object)dailyTaskDurationText).Text, NumberFormatInfo.CurrentInfo);
		}
		return schedule;
	}

	protected void OnClickCancel(object sender, EventArgs e)
	{
		Page.ClientScript.RegisterStartupScript(GetType(), "__CloseWindow__", "<script type='text/javascript'>window.frameElement.commonModalDialogClose(0, null);</script>");
	}

	protected Schedule FindSchedule(string desc)
	{
		Microsoft.Office.Server.Search.Administration.Content content = new Microsoft.Office.Server.Search.Administration.Content(SearchApp);
		foreach (ContentSource contentSource in content.ContentSources)
		{
			if (contentSource.FullCrawlSchedule != null && string.Compare(desc, contentSource.FullCrawlSchedule.Description, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return contentSource.FullCrawlSchedule;
			}
			if (contentSource.IncrementalCrawlSchedule != null && string.Compare(desc, contentSource.IncrementalCrawlSchedule.Description, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return contentSource.IncrementalCrawlSchedule;
			}
		}
		Schedule schedule = SharePointContentSource.CreateDefaultIncScheduleForContinuousCrawl(SearchApp);
		if (string.Compare(desc, schedule.Description, StringComparison.OrdinalIgnoreCase) == 0)
		{
			return schedule;
		}
		return null;
	}

	private void RegisterScripts()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                if (_spBodyOnLoadFunctionNames == null)\r\n                { \r\n                    _spBodyOnLoadFunctionNames = new Array();\r\n                }\r\n                _spBodyOnLoadFunctionNames.push('SetScheduleSection');\r\n            ");
		stringBuilder.Append("\r\n                function SetCheckboxBindings(checkbox)\r\n                {\r\n                    if(checkbox.checked)\r\n                    {\r\n                        for(var i = 0; i < checkbox.controlBindings.length; ++i)\r\n                        {\r\n                            document.getElementById(checkbox.controlBindings[i]).disabled = false;\r\n                        }\r\n                    }\r\n                    else\r\n                    {\r\n                        for(var i = 0; i < checkbox.controlBindings.length; ++i)\r\n                        {\r\n                            document.getElementById(checkbox.controlBindings[i]).disabled = true;\r\n                        }\r\n                    }\r\n                }\r\n             ");
		stringBuilder.Append("\r\n                 function Schedule_ShowSection(sectionName)\r\n                 {        \r\n                     // hide everyone\r\n                     document.getElementById('dailySection').style.display = 'none';\r\n                     document.getElementById('weeklySection').style.display = 'none';\r\n                     document.getElementById('monthlySection').style.display = 'none';\r\n             \r\n                     // if we didn't specify a name, check who's checked\r\n                     if(sectionName == '')\r\n                     {                  \r\n                         if(document.getElementById('" + ((Control)(object)scheduleDaily).ClientID + "').checked)\r\n                         {\r\n                             sectionName = 'dailySection';\r\n                         }\r\n                         else if(document.getElementById('" + ((Control)(object)scheduleWeekly).ClientID + "').checked)\r\n                         {\r\n                             sectionName = 'weeklySection';\r\n                         }\r\n                         else if(document.getElementById('" + ((Control)(object)scheduleMonthly).ClientID + "').checked)\r\n                         {\r\n                             sectionName = 'monthlySection';\r\n                         }\r\n                     }\r\n             \r\n                     // show the section in question\r\n                     document.getElementById(sectionName).style.display = 'block';\r\n                 }");
		stringBuilder.Append("\r\n                function SetScheduleSection()\r\n                {\r\n                    // show the correct section\r\n                    Schedule_ShowSection('');\r\n                    \r\n                    // setup checkbox bindings\r\n                    var elem1= document.getElementById('" + ((Control)(object)dailyRepeatTaskCheck).ClientID + "');\r\n                    if(elem1 != null)\r\n                    {\r\n                        elem1.controlBindings = ['" + ((Control)(object)dailyTaskIntervalText).ClientID + "', '" + ((Control)(object)dailyTaskDurationText).ClientID + "'];\r\n                    }\r\n                    elem1= document.getElementById('" + ((Control)(object)weeklyRepeatTaskCheck).ClientID + "');\r\n                    if(elem1 != null)\r\n                    {\r\n                        elem1.controlBindings = ['" + ((Control)(object)weeklyTaskIntervalText).ClientID + "', '" + ((Control)(object)weeklyTaskDurationText).ClientID + "'];\r\n                    }\r\n                    elem1= document.getElementById('" + ((Control)(object)monthlyRepeatTaskCheck).ClientID + "');\r\n                    if(elem1 != null)\r\n                    {\r\n                        elem1.controlBindings = ['" + ((Control)(object)monthlyTaskIntervalText).ClientID + "', '" + ((Control)(object)monthlyTaskDurationText).ClientID + "'];\r\n                    }\r\n\r\n                    // enable/disable appropriately\r\n                    SetCheckboxBindings(document.getElementById('" + ((Control)(object)dailyRepeatTaskCheck).ClientID + "'));\r\n                    SetCheckboxBindings(document.getElementById('" + ((Control)(object)weeklyRepeatTaskCheck).ClientID + "'));\r\n                    SetCheckboxBindings(document.getElementById('" + ((Control)(object)monthlyRepeatTaskCheck).ClientID + "'));\r\n                }\r\n            ");
		stringBuilder.Append("\r\n                function ResetSections()\r\n                {\r\n                    // reset the daily section\r\n                    document.getElementById('" + ((Control)(object)dailyIntervalText).ClientID + "').value = '1';\r\n                    document.getElementById('" + ((Control)(object)dailyStartTimeList).ClientID + "').selectedIndex = 0;\r\n                    document.getElementById('" + ((Control)(object)dailyRepeatTaskCheck).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)dailyTaskIntervalText).ClientID + "').value = '5';\r\n                    document.getElementById('" + ((Control)(object)dailyTaskDurationText).ClientID + "').value = '1440';\r\n                    \r\n                    // reset the weekly section\r\n                    document.getElementById('" + ((Control)(object)weeklyIntervalText).ClientID + "').value = '1';\r\n                    document.getElementById('" + ((Control)(object)weeklyDayMonday).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)weeklyDayTuesday).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)weeklyDayWednesday).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)weeklyDayThursday).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)weeklyDayFriday).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)weeklyDaySaturday).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)weeklyDaySunday).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)weeklyStartTimeList).ClientID + "').selectedIndex = 0;\r\n                    document.getElementById('" + ((Control)(object)weeklyRepeatTaskCheck).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)weeklyTaskIntervalText).ClientID + "').value = '5';\r\n                    document.getElementById('" + ((Control)(object)weeklyTaskDurationText).ClientID + "').value = '1440';\r\n                    \r\n                    // reset the monthly section\r\n                    document.getElementById('" + ((Control)(object)monthlyDayList).ClientID + "').selectedIndex = 0;\r\n                    document.getElementById('" + ((Control)(object)monthlyJanuaryCheck).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)monthlyFebruaryCheck).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)monthlyMarchCheck).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)monthlyAprilCheck).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)monthlyMayCheck).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)monthlyJuneCheck).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)monthlyJulyCheck).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)monthlyAugustCheck).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)monthlySeptemberCheck).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)monthlyOctoberCheck).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)monthlyNovemberCheck).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)monthlyDecemberCheck).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)monthlyStartTimeList).ClientID + "').selectedIndex = 0;\r\n                    document.getElementById('" + ((Control)(object)monthlyRepeatTaskCheck).ClientID + "').checked = false;\r\n                    document.getElementById('" + ((Control)(object)monthlyTaskIntervalText).ClientID + "').value = '5';\r\n                    document.getElementById('" + ((Control)(object)monthlyTaskDurationText).ClientID + "').value = '1440';\r\n                    \r\n                    // hide the error messages\r\n                    HideSettingsValidators();\r\n                }");
		stringBuilder.Append("\r\n                function HideSettingsValidators()\r\n                {\r\n                    if(document.getElementById('pageLevelError') != null) document.getElementById('" + ((Control)(object)pageLevelError).ClientID + "').style.display = 'none';\r\n                    \r\n                    document.getElementById('dailyIntervalValidator').style.display = 'none';\r\n                    document.getElementById('dailyTaskIntervalValidator').style.display = 'none';\r\n                    document.getElementById('dailyTaskDurationValidator').style.display = 'none';\r\n                    \r\n                    document.getElementById('weeklyIntervalValidator').style.display = 'none';\r\n                    document.getElementById('weeklyTaskIntervalValidator').style.display = 'none';\r\n                    document.getElementById('weeklyTaskDurationValidator').style.display = 'none';\r\n                    document.getElementById('weeklyDayValidator').style.display = 'none';\r\n                    \r\n                    document.getElementById('monthlyMonthValidator').style.display = 'none';\r\n                    document.getElementById('monthlyTaskIntervalValidator').style.display = 'none';\r\n                    document.getElementById('monthlyTaskDurationValidator').style.display = 'none';\r\n                }");
		stringBuilder.Append("\r\n                function CheckKeyIsNumber()\r\n                {\r\n                    var key = String.fromCharCode(window.event.keyCode);\r\n                    if(!key.match(/\\d/))\r\n                    {\r\n                        return false;\r\n                    }\r\n                }\r\n            ");
		Page.ClientScript.RegisterClientScriptBlock(GetType(), "__EditScheduleScripts__", stringBuilder.ToString(), addScriptTags: true);
	}

	public void DailyIntervalValidation(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (!((CheckBox)(object)scheduleDaily).Checked)
		{
			return;
		}
		int result = 0;
		if (int.TryParse(((TextBox)(object)dailyIntervalText).Text, out result))
		{
			if (result < 1 || result > 999)
			{
				args.IsValid = false;
			}
		}
		else
		{
			args.IsValid = false;
		}
	}

	public void WeeklyIntervalValidation(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (!((CheckBox)(object)scheduleWeekly).Checked)
		{
			return;
		}
		int result = 0;
		if (int.TryParse(((TextBox)(object)weeklyIntervalText).Text, out result))
		{
			if (result < 1 || result > 999)
			{
				args.IsValid = false;
			}
		}
		else
		{
			args.IsValid = false;
		}
	}

	public void RepeatTaskValidation(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		int num = 0;
		int num2 = 0;
		if (((CheckBox)(object)scheduleDaily).Checked)
		{
			num = int.Parse(((TextBox)(object)dailyTaskIntervalText).Text, NumberFormatInfo.CurrentInfo);
			num2 = int.Parse(((TextBox)(object)dailyTaskDurationText).Text, NumberFormatInfo.CurrentInfo);
		}
		else if (((CheckBox)(object)scheduleWeekly).Checked)
		{
			num = int.Parse(((TextBox)(object)weeklyTaskIntervalText).Text, NumberFormatInfo.CurrentInfo);
			num2 = int.Parse(((TextBox)(object)weeklyTaskDurationText).Text, NumberFormatInfo.CurrentInfo);
		}
		else
		{
			if (!((CheckBox)(object)scheduleMonthly).Checked)
			{
				return;
			}
			num = int.Parse(((TextBox)(object)monthlyTaskIntervalText).Text, NumberFormatInfo.CurrentInfo);
			num2 = int.Parse(((TextBox)(object)monthlyTaskDurationText).Text, NumberFormatInfo.CurrentInfo);
		}
		if (num >= num2)
		{
			args.IsValid = false;
		}
	}

	public void DaysOfWeekValidation(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (((CheckBox)(object)scheduleWeekly).Checked && !((CheckBox)(object)weeklyDayMonday).Checked && !((CheckBox)(object)weeklyDayTuesday).Checked && !((CheckBox)(object)weeklyDayWednesday).Checked && !((CheckBox)(object)weeklyDayThursday).Checked && !((CheckBox)(object)weeklyDayFriday).Checked && !((CheckBox)(object)weeklyDaySaturday).Checked && !((CheckBox)(object)weeklyDaySunday).Checked)
		{
			args.IsValid = false;
		}
	}

	public void MonthsOfYearValidation(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (((CheckBox)(object)scheduleMonthly).Checked && !((CheckBox)(object)monthlyJanuaryCheck).Checked && !((CheckBox)(object)monthlyFebruaryCheck).Checked && !((CheckBox)(object)monthlyMarchCheck).Checked && !((CheckBox)(object)monthlyAprilCheck).Checked && !((CheckBox)(object)monthlyMayCheck).Checked && !((CheckBox)(object)monthlyJuneCheck).Checked && !((CheckBox)(object)monthlyJulyCheck).Checked && !((CheckBox)(object)monthlyAugustCheck).Checked && !((CheckBox)(object)monthlySeptemberCheck).Checked && !((CheckBox)(object)monthlyOctoberCheck).Checked && !((CheckBox)(object)monthlyNovemberCheck).Checked && !((CheckBox)(object)monthlyDecemberCheck).Checked)
		{
			args.IsValid = false;
		}
	}

	public void DayOfMonthValidation(object source, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		if (!((CheckBox)(object)scheduleMonthly).Checked)
		{
			return;
		}
		if (((CheckBox)(object)monthlyFebruaryCheck).Checked)
		{
			if (((ListControl)(object)monthlyDayList).SelectedIndex >= 28)
			{
				args.IsValid = false;
			}
		}
		else if (((CheckBox)(object)monthlyAprilCheck).Checked || ((CheckBox)(object)monthlyJuneCheck).Checked || ((CheckBox)(object)monthlySeptemberCheck).Checked || ((CheckBox)(object)monthlyNovemberCheck).Checked)
		{
			if (((ListControl)(object)monthlyDayList).SelectedIndex >= 30)
			{
				args.IsValid = false;
			}
		}
		else if (((CheckBox)(object)monthlyJanuaryCheck).Checked || ((CheckBox)(object)monthlyMarchCheck).Checked || ((CheckBox)(object)monthlyMayCheck).Checked || ((CheckBox)(object)monthlyJulyCheck).Checked || ((CheckBox)(object)monthlyAugustCheck).Checked || ((CheckBox)(object)monthlyOctoberCheck).Checked || ((CheckBox)(object)monthlyDecemberCheck).Checked)
		{
			args.IsValid = true;
		}
	}
}
