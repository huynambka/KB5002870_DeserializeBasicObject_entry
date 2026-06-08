using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class JobEditPage : GlobalAdminPageBase
{
	protected Label LabelJobName;

	protected Label LabelWebApplication;

	protected Label LabelLastRunTime;

	protected Button BtnDeleteJob;

	protected Button BtnDisableJob;

	protected Button BtnEnableJob;

	protected Button BtnEditJob;

	protected Button BtnRunNow;

	protected SchedulePicker JobSchedule;

	protected InputFormSection ScheduleSection;

	protected Label DescriptionLabel;

	private SPJobDefinition m_jd;

	protected SPJobDefinition CurrentJob
	{
		get
		{
			if ((SPPersistedObject)(object)m_jd == (SPPersistedObject)null)
			{
				SPFarm local = SPFarm.Local;
				Guid guid = new Guid((string)ViewState["JobId"]);
				ref SPJobDefinition jd = ref m_jd;
				SPPersistedObject obj = local.GetObject(guid);
				jd = (SPJobDefinition)(object)((obj is SPJobDefinition) ? obj : null);
				if ((SPPersistedObject)(object)m_jd == (SPPersistedObject)null || m_jd is SPConfigurationRefreshJobDefinition || m_jd is SPDatabaseLocksJobDefinition)
				{
					SPUtility.Redirect(PageToRedirectOnMissingPageParameter, (SPRedirectFlags)17, Context);
				}
			}
			return m_jd;
		}
	}

	protected override string[] RequiredPageParameters => new string[1] { "JobId" };

	protected override string PageToRedirectOnMissingPageParameter => "/_admin/ServiceJobDefinitions.aspx";

	public override string PageToRedirectOnCancel => "/_admin/ServiceJobDefinitions.aspx";

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (base.IsPostBack)
		{
			return;
		}
		LabelJobName.Text = SPHttpUtility.NoEncode(((SPPersistedObject)CurrentJob).DisplayName);
		DescriptionLabel.Text = SPHttpUtility.NoEncode(CurrentJob.Description);
		LabelWebApplication.Text = SPHttpUtility.NoEncode(((SPPersistedObject)(object)CurrentJob.WebApplication != (SPPersistedObject)null) ? ((SPPersistedObject)CurrentJob.WebApplication).Name : GetResource("TimerJobs_NA"));
		DateTime lastRunTime = CurrentJob.LastRunTime;
		if (DateTime.Compare(lastRunTime, DateTime.MinValue) != 0)
		{
			LabelLastRunTime.Text = SPHttpUtility.HtmlEncode(SPUtility.FormatDate(SPContext.Current.Web, lastRunTime.ToUniversalTime(), (SPDateFormat)0));
		}
		else
		{
			LabelLastRunTime.Text = SPHttpUtility.HtmlEncode(GetResource("TimerJobs_NA"));
		}
		if (!CurrentJob.IsRecurring)
		{
			BtnDeleteJob.Visible = true;
			((Control)(object)ScheduleSection).Visible = false;
			JobSchedule.Enabled = false;
			return;
		}
		if (CurrentJob.Schedule is SPSecondSchedule)
		{
			((Control)(object)ScheduleSection).Visible = false;
			JobSchedule.Enabled = false;
		}
		else
		{
			JobSchedule.Schedule = CurrentJob.Schedule;
		}
		if (CurrentJob.IsDisabled)
		{
			BtnEnableJob.Visible = true;
			BtnRunNow.Visible = false;
		}
		else
		{
			BtnDisableJob.Visible = true;
		}
	}

	protected void BtnEditJob_Click(object sender, EventArgs e)
	{
		if (base.IsValid)
		{
			SetJobProperties();
			((SPPersistedObject)CurrentJob).Update();
			SPUtility.Redirect("/_admin/ServiceJobDefinitions.aspx", (SPRedirectFlags)17, Context);
		}
	}

	private void SetJobProperties()
	{
		if (JobSchedule.Enabled)
		{
			SPSchedule schedule = JobSchedule.Schedule;
			SPMinuteSchedule val = (SPMinuteSchedule)(object)((schedule is SPMinuteSchedule) ? schedule : null);
			SPSchedule schedule2 = CurrentJob.Schedule;
			SPMinuteSchedule val2 = (SPMinuteSchedule)(object)((schedule2 is SPMinuteSchedule) ? schedule2 : null);
			if (val == null || val2 == null || val.Interval != val2.Interval)
			{
				CurrentJob.Schedule = JobSchedule.Schedule;
			}
		}
	}

	protected void BtnDeleteJob_Click(object sender, EventArgs e)
	{
		if (base.IsValid)
		{
			((SPPersistedObject)CurrentJob).Delete();
			SPUtility.Redirect("/_admin/ServiceJobDefinitions.aspx", (SPRedirectFlags)17, Context);
		}
	}

	protected void BtnDisableJob_Click(object sender, EventArgs e)
	{
		if (base.IsValid)
		{
			SetJobProperties();
			CurrentJob.IsDisabled = true;
			((SPPersistedObject)CurrentJob).Update();
			SPUtility.Redirect("/_admin/ServiceJobDefinitions.aspx", (SPRedirectFlags)17, Context);
		}
	}

	protected void BtnEnableJob_Click(object sender, EventArgs e)
	{
		if (base.IsValid)
		{
			SetJobProperties();
			CurrentJob.IsDisabled = false;
			((SPPersistedObject)CurrentJob).Update();
			SPUtility.Redirect("/_admin/ServiceJobDefinitions.aspx", (SPRedirectFlags)17, Context);
		}
	}

	protected void BtnRunNow_Click(object sender, EventArgs e)
	{
		if (base.IsValid)
		{
			SetJobProperties();
			CurrentJob.RunNow();
			SPUtility.Redirect("/_admin/ServiceJobDefinitions.aspx", (SPRedirectFlags)17, Context);
		}
	}
}
