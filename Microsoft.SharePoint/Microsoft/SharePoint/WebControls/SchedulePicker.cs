using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F6E RID: 3950
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SchedulePicker : UserControl, IValidator
	{
		// Token: 0x170030F8 RID: 12536
		// (get) Token: 0x0600A0A3 RID: 41123 RVA: 0x00413298 File Offset: 0x00411498
		protected SchedulePicker.ScheduleType SelectedScheduleType
		{
			get
			{
				if (this.RbMinutely.Checked)
				{
					return SchedulePicker.ScheduleType.Minutely;
				}
				if (this.RbHourly.Checked)
				{
					return SchedulePicker.ScheduleType.Hourly;
				}
				if (this.RbDaily.Checked)
				{
					return SchedulePicker.ScheduleType.Daily;
				}
				if (this.RbWeekly.Checked)
				{
					return SchedulePicker.ScheduleType.Weekly;
				}
				if (this.RbMonthly.Checked)
				{
					return SchedulePicker.ScheduleType.Monthly;
				}
				return SchedulePicker.ScheduleType.None;
			}
		}

		// Token: 0x170030F9 RID: 12537
		// (get) Token: 0x0600A0A4 RID: 41124 RVA: 0x004132F4 File Offset: 0x004114F4
		private DateOptions CurrentWebDateOptions
		{
			get
			{
				if (this.m_dateOptions == null)
				{
					SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
					this.m_dateOptions = new DateOptions(contextWeb.Locale.LCID.ToString(CultureInfo.InvariantCulture), (SPCalendarType)contextWeb.RegionalSettings.CalendarType, null, null, null, null, null);
				}
				return this.m_dateOptions;
			}
		}

		// Token: 0x0600A0A5 RID: 41125 RVA: 0x0041334E File Offset: 0x0041154E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.Validators.Add(this);
		}

		// Token: 0x0600A0A6 RID: 41126 RVA: 0x00413368 File Offset: 0x00411568
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			if (!base.IsPostBack)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
				string[] hoursString = this.CurrentWebDateOptions.GetHoursString(contextWeb.RegionalSettings.Time24, false);
				DropDownList[] array = new DropDownList[] { this.DdlDailyHourBegin, this.DdlDailyHourEnd, this.DdlWeeklyHourBegin, this.DdlWeeklyHourEnd, this.DdlMonthlyByDateHourBegin, this.DdlMonthlyByDateHourEnd, this.DdlMonthlyByDayHourBegin };
				foreach (DropDownList dropDownList in array)
				{
					dropDownList.DataSource = hoursString;
					dropDownList.DataBind();
				}
			}
			base.OnLoad(e);
		}

		// Token: 0x0600A0A7 RID: 41127 RVA: 0x00413428 File Offset: 0x00411628
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.RbMinutely.Visible = this.Minutes;
			this.RbHourly.Visible = this.Hourly;
			this.RbDaily.Visible = this.Daily;
			this.RbWeekly.Visible = this.Weekly;
			this.RbMonthly.Visible = this.Monthly;
			base.OnPreRender(e);
		}

		// Token: 0x170030FA RID: 12538
		// (get) Token: 0x0600A0A8 RID: 41128 RVA: 0x00413491 File Offset: 0x00411691
		// (set) Token: 0x0600A0A9 RID: 41129 RVA: 0x004134CF File Offset: 0x004116CF
		public string ErrorMessage
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.ViewState[SchedulePicker.s_ErrorMessage] == null)
				{
					this.ViewState[SchedulePicker.s_ErrorMessage] = string.Empty;
				}
				return (string)this.ViewState[SchedulePicker.s_ErrorMessage];
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.ViewState[SchedulePicker.s_ErrorMessage] = value;
			}
		}

		// Token: 0x170030FB RID: 12539
		// (get) Token: 0x0600A0AA RID: 41130 RVA: 0x004134E2 File Offset: 0x004116E2
		// (set) Token: 0x0600A0AB RID: 41131 RVA: 0x00413521 File Offset: 0x00411721
		public bool IsValid
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.ViewState[SchedulePicker.s_IsValid] == null)
				{
					this.ViewState[SchedulePicker.s_IsValid] = true;
				}
				return (bool)this.ViewState[SchedulePicker.s_IsValid];
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.ViewState[SchedulePicker.s_IsValid] = value;
			}
		}

		// Token: 0x0600A0AC RID: 41132 RVA: 0x0041353C File Offset: 0x0041173C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Validate()
		{
			this.IsValid = true;
			if (!this.Enabled)
			{
				return;
			}
			try
			{
				if (this.Schedule == null)
				{
					this.IsValid = false;
				}
			}
			catch
			{
				this.IsValid = false;
			}
			if (!this.IsValid)
			{
				switch (this.SelectedScheduleType)
				{
				case SchedulePicker.ScheduleType.Minutely:
					this.ErrorMessage = SPResource.GetString("SchedulePickerMinSchdError", new object[0]);
					return;
				case SchedulePicker.ScheduleType.Hourly:
					this.ErrorMessage = SPResource.GetString("SchedulePickerHourSchdError", new object[0]);
					return;
				}
				this.ErrorMessage = SPResource.GetString("SchedulePickerError", new object[0]);
			}
		}

		// Token: 0x170030FC RID: 12540
		// (get) Token: 0x0600A0AD RID: 41133 RVA: 0x004135FC File Offset: 0x004117FC
		// (set) Token: 0x0600A0AE RID: 41134 RVA: 0x0041363B File Offset: 0x0041183B
		public bool Enabled
		{
			get
			{
				if (this.ViewState["ControlEnabled"] == null)
				{
					this.ViewState["ControlEnabled"] = true;
				}
				return (bool)this.ViewState["ControlEnabled"];
			}
			set
			{
				this.ViewState["ControlEnabled"] = value;
			}
		}

		// Token: 0x170030FD RID: 12541
		// (get) Token: 0x0600A0AF RID: 41135 RVA: 0x00413653 File Offset: 0x00411853
		// (set) Token: 0x0600A0B0 RID: 41136 RVA: 0x00413660 File Offset: 0x00411860
		public string ScheduleString
		{
			get
			{
				return this.Schedule.ToString();
			}
			set
			{
				this.Schedule = SPSchedule.FromString(value);
			}
		}

		// Token: 0x170030FE RID: 12542
		// (get) Token: 0x0600A0B1 RID: 41137 RVA: 0x00413670 File Offset: 0x00411870
		// (set) Token: 0x0600A0B2 RID: 41138 RVA: 0x004138E0 File Offset: 0x00411AE0
		public SPSchedule Schedule
		{
			get
			{
				this.EnsureChildControls();
				SPSchedule spschedule = null;
				switch (this.SelectedScheduleType)
				{
				case SchedulePicker.ScheduleType.Minutely:
					spschedule = new SPMinuteSchedule
					{
						Interval = int.Parse(this.TxtMinutelyInterval.Text.Trim(), CultureInfo.InvariantCulture)
					};
					break;
				case SchedulePicker.ScheduleType.Hourly:
					spschedule = new SPHourlySchedule
					{
						BeginMinute = int.Parse(this.TxtHourlyMinuteBegin.Text.Trim(), CultureInfo.InvariantCulture),
						EndMinute = int.Parse(this.TxtHourlyMinuteEnd.Text.Trim(), CultureInfo.InvariantCulture)
					};
					break;
				case SchedulePicker.ScheduleType.Daily:
				{
					SPDailySchedule spdailySchedule = new SPDailySchedule();
					SchedulePicker.StoreTimeInSchedule(spdailySchedule, this.DdlDailyHourBegin, this.DdlDailyMinuteBegin, this.DdlDailyHourEnd, this.DdlDailyMinuteEnd);
					spschedule = spdailySchedule;
					break;
				}
				case SchedulePicker.ScheduleType.Weekly:
				{
					SPWeeklySchedule spweeklySchedule = new SPWeeklySchedule();
					spweeklySchedule.BeginDayOfWeek = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), this.DdlWeeklyDayBegin.SelectedValue);
					spweeklySchedule.EndDayOfWeek = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), this.DdlWeeklyDayEnd.SelectedValue);
					SchedulePicker.StoreTimeInSchedule(spweeklySchedule, this.DdlWeeklyHourBegin, this.DdlWeeklyMinuteBegin, this.DdlWeeklyHourEnd, this.DdlWeeklyMinuteEnd);
					spschedule = spweeklySchedule;
					break;
				}
				case SchedulePicker.ScheduleType.Monthly:
					if (this.RbMonthlyByDate.Checked)
					{
						SPMonthlySchedule spmonthlySchedule = new SPMonthlySchedule();
						spmonthlySchedule.BeginDay = int.Parse(this.DdlMonthlyDateBegin.SelectedValue, CultureInfo.InvariantCulture);
						spmonthlySchedule.EndDay = int.Parse(this.DdlMonthlyDateEnd.SelectedValue, CultureInfo.InvariantCulture);
						SchedulePicker.StoreTimeInSchedule(spmonthlySchedule, this.DdlMonthlyByDateHourBegin, this.DdlMonthlyByDateMinuteBegin, this.DdlMonthlyByDateHourEnd, this.DdlMonthlyByDateMinuteEnd);
						spschedule = spmonthlySchedule;
					}
					else if (this.RbMonthlyByDay.Checked)
					{
						spschedule = new SPMonthlyByDaySchedule
						{
							BeginWeek = (WeekOfMonth)Enum.Parse(typeof(WeekOfMonth), this.DdlMonthlyWeekBegin.SelectedValue, true),
							BeginDay = (DayOfWeek)Enum.Parse(typeof(DayOfWeek), this.DdlMonthlyDayBegin.SelectedValue),
							BeginHour = this.DdlMonthlyByDayHourBegin.SelectedIndex,
							BeginMinute = int.Parse(this.DdlMonthlyByDayMinuteBegin.SelectedValue, CultureInfo.InvariantCulture)
						};
					}
					break;
				default:
					throw new SPException();
				}
				return spschedule;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Schedule");
				}
				this.EnsureChildControls();
				bool flag = false;
				try
				{
					Type type = value.GetType();
					if (type == typeof(SPMinuteSchedule))
					{
						SPMinuteSchedule spminuteSchedule = value as SPMinuteSchedule;
						this.RbMinutely.Checked = true;
						this.TxtMinutelyInterval.Text = spminuteSchedule.Interval.ToString(CultureInfo.InvariantCulture);
					}
					else if (type == typeof(SPHourlySchedule))
					{
						SPHourlySchedule sphourlySchedule = value as SPHourlySchedule;
						this.RbHourly.Checked = true;
						this.TxtHourlyMinuteBegin.Text = sphourlySchedule.BeginMinute.ToString(CultureInfo.InvariantCulture);
						this.TxtHourlyMinuteEnd.Text = sphourlySchedule.EndMinute.ToString(CultureInfo.InvariantCulture);
					}
					else if (type == typeof(SPDailySchedule))
					{
						SPDailySchedule spdailySchedule = value as SPDailySchedule;
						this.RbDaily.Checked = true;
						SchedulePicker.SetTimeControlsFromSchedule(spdailySchedule, this.DdlDailyHourBegin, this.DdlDailyMinuteBegin, this.DdlDailyHourEnd, this.DdlDailyMinuteEnd);
					}
					else if (type == typeof(SPWeeklySchedule))
					{
						SPWeeklySchedule spweeklySchedule = value as SPWeeklySchedule;
						this.RbWeekly.Checked = true;
						this.DdlWeeklyDayBegin.SelectedIndex = (int)spweeklySchedule.BeginDayOfWeek;
						this.DdlWeeklyDayEnd.SelectedIndex = (int)spweeklySchedule.EndDayOfWeek;
						SchedulePicker.SetTimeControlsFromSchedule(spweeklySchedule, this.DdlWeeklyHourBegin, this.DdlWeeklyMinuteBegin, this.DdlWeeklyHourEnd, this.DdlWeeklyMinuteEnd);
					}
					else if (type == typeof(SPMonthlySchedule))
					{
						SPMonthlySchedule spmonthlySchedule = value as SPMonthlySchedule;
						this.RbMonthly.Checked = true;
						this.RbMonthlyByDate.Checked = true;
						this.RbMonthlyByDay.Checked = false;
						this.DdlMonthlyDateBegin.SelectedIndex = spmonthlySchedule.BeginDay - 1;
						this.DdlMonthlyDateEnd.SelectedIndex = spmonthlySchedule.EndDay - 1;
						SchedulePicker.SetTimeControlsFromSchedule(spmonthlySchedule, this.DdlMonthlyByDateHourBegin, this.DdlMonthlyByDateMinuteBegin, this.DdlMonthlyByDateHourEnd, this.DdlMonthlyByDateMinuteEnd);
					}
					else if (type == typeof(SPMonthlyByDaySchedule))
					{
						SPMonthlyByDaySchedule spmonthlyByDaySchedule = value as SPMonthlyByDaySchedule;
						this.RbMonthly.Checked = true;
						this.RbMonthlyByDate.Checked = false;
						this.RbMonthlyByDay.Checked = true;
						this.DdlMonthlyWeekBegin.SelectedIndex = (int)spmonthlyByDaySchedule.BeginWeek;
						this.DdlMonthlyDayBegin.SelectedIndex = (int)spmonthlyByDaySchedule.BeginDay;
						this.DdlMonthlyByDayHourBegin.SelectedIndex = spmonthlyByDaySchedule.BeginHour;
						this.DdlMonthlyByDayMinuteBegin.SelectedIndex = spmonthlyByDaySchedule.BeginMinute / 15;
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
					this.RbHourly.Checked = true;
					this.TxtHourlyMinuteBegin.Text = SchedulePicker.s_HourlyScheduleIntervalFromDefault;
					this.TxtHourlyMinuteEnd.Text = SchedulePicker.s_HourlyScheduleIntervalToDefault;
				}
			}
		}

		// Token: 0x170030FF RID: 12543
		// (get) Token: 0x0600A0B3 RID: 41139 RVA: 0x00413BE4 File Offset: 0x00411DE4
		// (set) Token: 0x0600A0B4 RID: 41140 RVA: 0x00413BEC File Offset: 0x00411DEC
		public bool Minutes { get; set; }

		// Token: 0x17003100 RID: 12544
		// (get) Token: 0x0600A0B5 RID: 41141 RVA: 0x00413BF5 File Offset: 0x00411DF5
		// (set) Token: 0x0600A0B6 RID: 41142 RVA: 0x00413BFD File Offset: 0x00411DFD
		public bool Daily { get; set; }

		// Token: 0x17003101 RID: 12545
		// (get) Token: 0x0600A0B7 RID: 41143 RVA: 0x00413C06 File Offset: 0x00411E06
		// (set) Token: 0x0600A0B8 RID: 41144 RVA: 0x00413C0E File Offset: 0x00411E0E
		public bool Hourly { get; set; }

		// Token: 0x17003102 RID: 12546
		// (get) Token: 0x0600A0B9 RID: 41145 RVA: 0x00413C17 File Offset: 0x00411E17
		// (set) Token: 0x0600A0BA RID: 41146 RVA: 0x00413C1F File Offset: 0x00411E1F
		public bool Weekly { get; set; }

		// Token: 0x17003103 RID: 12547
		// (get) Token: 0x0600A0BB RID: 41147 RVA: 0x00413C28 File Offset: 0x00411E28
		// (set) Token: 0x0600A0BC RID: 41148 RVA: 0x00413C30 File Offset: 0x00411E30
		public bool Monthly { get; set; }

		// Token: 0x17003104 RID: 12548
		// (get) Token: 0x0600A0BD RID: 41149 RVA: 0x00413C39 File Offset: 0x00411E39
		// (set) Token: 0x0600A0BE RID: 41150 RVA: 0x00413C3C File Offset: 0x00411E3C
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

		// Token: 0x0600A0BF RID: 41151 RVA: 0x00413C40 File Offset: 0x00411E40
		private static void StoreTimeInSchedule(SPDailySchedule s, DropDownList ddlBeginHour, DropDownList ddlBeginMinute, DropDownList ddlEndHour, DropDownList ddlEndMinute)
		{
			s.BeginHour = ddlBeginHour.SelectedIndex;
			s.EndHour = ddlEndHour.SelectedIndex;
			s.BeginMinute = int.Parse(ddlBeginMinute.SelectedValue, CultureInfo.InvariantCulture);
			s.EndMinute = int.Parse(ddlEndMinute.SelectedValue, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600A0C0 RID: 41152 RVA: 0x00413C92 File Offset: 0x00411E92
		private static void SetTimeControlsFromSchedule(SPDailySchedule s, DropDownList ddlBeginHour, DropDownList ddlBeginMinute, DropDownList ddlEndHour, DropDownList ddlEndMinute)
		{
			ddlBeginHour.SelectedIndex = s.BeginHour;
			ddlBeginMinute.SelectedIndex = s.BeginMinute / 15;
			ddlEndHour.SelectedIndex = s.EndHour;
			ddlEndMinute.SelectedIndex = s.EndMinute / 15;
		}

		// Token: 0x04005C50 RID: 23632
		private const int NOON = 12;

		// Token: 0x04005C51 RID: 23633
		protected RadioButton RbMinutely;

		// Token: 0x04005C52 RID: 23634
		protected RadioButton RbHourly;

		// Token: 0x04005C53 RID: 23635
		protected RadioButton RbDaily;

		// Token: 0x04005C54 RID: 23636
		protected RadioButton RbWeekly;

		// Token: 0x04005C55 RID: 23637
		protected RadioButton RbMonthly;

		// Token: 0x04005C56 RID: 23638
		protected Panel MinutelyPanel;

		// Token: 0x04005C57 RID: 23639
		protected InputFormTextBox TxtMinutelyInterval;

		// Token: 0x04005C58 RID: 23640
		protected Panel HourlyPanel;

		// Token: 0x04005C59 RID: 23641
		protected InputFormTextBox TxtHourlyMinuteBegin;

		// Token: 0x04005C5A RID: 23642
		protected InputFormTextBox TxtHourlyMinuteEnd;

		// Token: 0x04005C5B RID: 23643
		protected Panel DailyPanel;

		// Token: 0x04005C5C RID: 23644
		protected DropDownList DdlDailyHourBegin;

		// Token: 0x04005C5D RID: 23645
		protected DropDownList DdlDailyMinuteBegin;

		// Token: 0x04005C5E RID: 23646
		protected DropDownList DdlDailyHourEnd;

		// Token: 0x04005C5F RID: 23647
		protected DropDownList DdlDailyMinuteEnd;

		// Token: 0x04005C60 RID: 23648
		protected Panel WeeklyPanel;

		// Token: 0x04005C61 RID: 23649
		protected DropDownList DdlWeeklyDayBegin;

		// Token: 0x04005C62 RID: 23650
		protected DropDownList DdlWeeklyHourBegin;

		// Token: 0x04005C63 RID: 23651
		protected DropDownList DdlWeeklyMinuteBegin;

		// Token: 0x04005C64 RID: 23652
		protected DropDownList DdlWeeklyDayEnd;

		// Token: 0x04005C65 RID: 23653
		protected DropDownList DdlWeeklyHourEnd;

		// Token: 0x04005C66 RID: 23654
		protected DropDownList DdlWeeklyMinuteEnd;

		// Token: 0x04005C67 RID: 23655
		protected Panel MonthlyPanel;

		// Token: 0x04005C68 RID: 23656
		protected RadioButton RbMonthlyByDate;

		// Token: 0x04005C69 RID: 23657
		protected DropDownList DdlMonthlyByDateHourBegin;

		// Token: 0x04005C6A RID: 23658
		protected DropDownList DdlMonthlyByDateMinuteBegin;

		// Token: 0x04005C6B RID: 23659
		protected DropDownList DdlMonthlyDateBegin;

		// Token: 0x04005C6C RID: 23660
		protected DropDownList DdlMonthlyByDateHourEnd;

		// Token: 0x04005C6D RID: 23661
		protected DropDownList DdlMonthlyByDateMinuteEnd;

		// Token: 0x04005C6E RID: 23662
		protected DropDownList DdlMonthlyDateEnd;

		// Token: 0x04005C6F RID: 23663
		protected RadioButton RbMonthlyByDay;

		// Token: 0x04005C70 RID: 23664
		protected DropDownList DdlMonthlyByDayHourBegin;

		// Token: 0x04005C71 RID: 23665
		protected DropDownList DdlMonthlyByDayMinuteBegin;

		// Token: 0x04005C72 RID: 23666
		protected DropDownList DdlMonthlyWeekBegin;

		// Token: 0x04005C73 RID: 23667
		protected DropDownList DdlMonthlyDayBegin;

		// Token: 0x04005C74 RID: 23668
		private static string s_HourlyScheduleIntervalFromDefault = "0";

		// Token: 0x04005C75 RID: 23669
		private static string s_HourlyScheduleIntervalToDefault = "59";

		// Token: 0x04005C76 RID: 23670
		private DateOptions m_dateOptions;

		// Token: 0x04005C77 RID: 23671
		private static string s_ErrorMessage = "ErrorMessage";

		// Token: 0x04005C78 RID: 23672
		private static string s_IsValid = "IsValid";

		// Token: 0x02000F6F RID: 3951
		protected enum ScheduleType
		{
			// Token: 0x04005C7F RID: 23679
			None = -1,
			// Token: 0x04005C80 RID: 23680
			Minutely,
			// Token: 0x04005C81 RID: 23681
			Hourly,
			// Token: 0x04005C82 RID: 23682
			Daily,
			// Token: 0x04005C83 RID: 23683
			Weekly,
			// Token: 0x04005C84 RID: 23684
			Monthly
		}
	}
}
