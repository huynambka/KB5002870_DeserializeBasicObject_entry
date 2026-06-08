using System;
using System.Collections.Generic;
using System.Management.Automation;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Cmdlet;

[Cmdlet("New", "SPContentDeploymentJob", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPCmdletNewContentDeploymentJob : SPNewCmdletBase<ContentDeploymentJob>
{
	private ContentDeploymentPath path;

	private SPSchedule jobSchedule;

	private List<SPExportObject> jobExportObjectList;

	[Parameter(Mandatory = true)]
	public string Name
	{
		get
		{
			return ((SPCmdlet)this).GetProp<string>("Name");
		}
		set
		{
			((SPCmdlet)this).SetProp("Name", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public string Description
	{
		get
		{
			return ((SPCmdlet)this).GetProp<string>("Description");
		}
		set
		{
			((SPCmdlet)this).SetProp("Description", (object)value);
		}
	}

	[Parameter(Mandatory = true)]
	public SPContentDeploymentPathPipeBind SPContentDeploymentPath
	{
		get
		{
			return ((SPCmdlet)this).GetProp<SPContentDeploymentPathPipeBind>("SPContentDeploymentPath");
		}
		set
		{
			((SPCmdlet)this).SetProp("SPContentDeploymentPath", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public SPWebPipeBind[] Scope
	{
		get
		{
			return ((SPCmdlet)this).GetProp<SPWebPipeBind[]>("Scope");
		}
		set
		{
			((SPCmdlet)this).SetProp("Scope", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public string Schedule
	{
		get
		{
			return ((SPCmdlet)this).GetProp<string>("Schedule");
		}
		set
		{
			((SPCmdlet)this).SetProp("Schedule", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter ScheduleEnabled
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((SPCmdlet)this).GetSwitch("ScheduleEnabled");
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).SetProp("ScheduleEnabled", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter IncrementalEnabled
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((SPCmdlet)this).GetSwitch("IncrementalEnabled");
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).SetProp("IncrementalEnabled", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public ContentDeploymentSqlSnapshotSetting SqlSnapshotSetting
	{
		get
		{
			return ((SPCmdlet)this).GetPropV<ContentDeploymentSqlSnapshotSetting>("SqlSnapshotSetting");
		}
		set
		{
			((SPCmdlet)this).SetProp("SqlSnapshotSetting", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter HostingSupportEnabled
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((SPCmdlet)this).GetSwitch("HostingSupportEnabled");
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).SetProp("HostingSupportEnabled", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public ContentDeploymentNotificationSettings EmailNotifications
	{
		get
		{
			return ((SPCmdlet)this).GetPropV<ContentDeploymentNotificationSettings>("EmailNotifications");
		}
		set
		{
			((SPCmdlet)this).SetProp("EmailNotifications", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public string[] EmailAddresses
	{
		get
		{
			return ((SPCmdlet)this).GetProp<string[]>("EmailAddresses");
		}
		set
		{
			((SPCmdlet)this).SetProp("EmailAddresses", (object)value);
		}
	}

	protected override void InternalValidate()
	{
		((SPCmdlet)this).InternalValidate();
		validatePath();
		validateSchedule();
		validateScope();
	}

	private void validatePath()
	{
		CommonUtilities.ConfirmNotNull(SPContentDeploymentPath, "SPContentDeploymentPath");
		path = ((SPCmdletPipeBind<ContentDeploymentPath>)SPContentDeploymentPath).Read();
	}

	private void validateSchedule()
	{
		if (Schedule != null)
		{
			jobSchedule = SPSchedule.FromString(Schedule);
		}
	}

	private void validateScope()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		if (Scope != null)
		{
			jobExportObjectList = SPCmdletContentDeploymentJobUtility.validateScope(path.SourceSiteUrl, Scope);
			return;
		}
		jobExportObjectList = new List<SPExportObject>();
		SPSite val = new SPSite(path.SourceSiteUrl);
		try
		{
			SPExportObject val2 = new SPExportObject();
			((SPDeploymentObject)val2).Type = (SPDeploymentObjectType)0;
			((SPDeploymentObject)val2).Id = val.ID;
			val2.IncludeDescendants = (SPIncludeDescendants)2;
			val2.Url = "/";
			jobExportObjectList.Add(val2);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override ContentDeploymentJob CreateDataObject()
	{
		ContentDeploymentJob contentDeploymentJob = null;
		ContentDeploymentJobCollection allJobs = ContentDeploymentJob.GetAllJobs();
		contentDeploymentJob = allJobs.Add();
		updateDataObject(contentDeploymentJob);
		return contentDeploymentJob;
	}

	private void updateDataObject(ContentDeploymentJob job)
	{
		if (Name != null)
		{
			job.Name = Name;
		}
		if (Description != null)
		{
			job.Description = Description;
		}
		job.Path = path;
		job.JobType = ContentDeploymentJobType.ServerToServer;
		job.IsQuickDeployJob = false;
		job.SqlSnapshotSetting = ContentDeploymentSqlSnapshotSetting.None;
		if (((SPCmdlet)this).Fields.Contains("SqlSnapshotSetting"))
		{
			job.SqlSnapshotSetting = SqlSnapshotSetting;
		}
		job.NotificationSettings = ContentDeploymentNotificationSettings.None;
		if (((SPCmdlet)this).Fields.Contains("EmailNotifications"))
		{
			job.NotificationSettings = EmailNotifications;
		}
		updateBooleanParameter(job);
		updateScope(job);
		updateEmail(job);
		if (Schedule != null)
		{
			updateContentDeploymentJob(job);
			job.TimerJobDefinition.Schedule = jobSchedule;
		}
		updateContentDeploymentJob(job);
	}

	private void updateContentDeploymentJob(ContentDeploymentJob job)
	{
		//IL_0009: Expected O, but got Unknown
		try
		{
			job.Update();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			((SPCmdlet)this).WriteError((Exception)(object)ex2, (ErrorCategory)7, (object)job);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	private void updateBooleanParameter(ContentDeploymentJob job)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		job.IsEnabled = true;
		if (((SPCmdlet)this).Fields.Contains("ScheduleEnabled"))
		{
			SwitchParameter scheduleEnabled = ScheduleEnabled;
			job.IsEnabled = ((SwitchParameter)(ref scheduleEnabled)).IsPresent;
		}
		job.ExportMethod = (SPExportMethodType)1;
		if (((SPCmdlet)this).Fields.Contains("IncrementalEnabled"))
		{
			SwitchParameter incrementalEnabled = IncrementalEnabled;
			if (((SwitchParameter)(ref incrementalEnabled)).IsPresent)
			{
				job.ExportMethod = (SPExportMethodType)1;
			}
			else
			{
				job.ExportMethod = (SPExportMethodType)0;
			}
		}
		job.HostingSupportEnabled = false;
		if (((SPCmdlet)this).Fields.Contains("HostingSupportEnabled"))
		{
			SwitchParameter hostingSupportEnabled = HostingSupportEnabled;
			job.HostingSupportEnabled = ((SwitchParameter)(ref hostingSupportEnabled)).IsPresent;
		}
	}

	private void updateScope(ContentDeploymentJob job)
	{
		job.ExportObjects.Clear();
		foreach (SPExportObject jobExportObject in jobExportObjectList)
		{
			job.ExportObjects.Add(jobExportObject);
		}
	}

	private void updateEmail(ContentDeploymentJob job)
	{
		if (EmailAddresses != null)
		{
			if (job.NotificationSettings != ContentDeploymentNotificationSettings.None)
			{
				job.NotificationEmailAddresses = combineEmailAddresses(EmailAddresses);
			}
			else
			{
				((SPCmdlet)this).WriteError((Exception)new ArgumentException(Resources.GetString("CmdletParameterIgnoreEmailAddressesErrorMessage")), (ErrorCategory)5, (object)EmailNotifications);
			}
		}
	}

	private static string combineEmailAddresses(string[] emailAddresses)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string value in emailAddresses)
		{
			stringBuilder.Append(value);
			stringBuilder.Append(";");
		}
		return stringBuilder.ToString();
	}
}
