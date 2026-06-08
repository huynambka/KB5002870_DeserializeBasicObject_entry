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

[Cmdlet("Set", "SPContentDeploymentJob", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPCmdletSetContentDeploymentJob : SPSetCmdletBase<ContentDeploymentJob>
{
	private ContentDeploymentJob job;

	private SPSchedule jobSchedule;

	private List<SPExportObject> jobExportObjectList;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPContentDeploymentJobPipeBind Identity
	{
		get
		{
			return ((SPCmdlet)this).GetProp<SPContentDeploymentJobPipeBind>("Identity");
		}
		set
		{
			((SPCmdlet)this).SetProp("Identity", (object)value);
		}
	}

	[Parameter(Mandatory = false, ValueFromPipelineByPropertyName = true)]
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

	[Parameter(Mandatory = false, ValueFromPipelineByPropertyName = true)]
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
		CommonUtilities.ConfirmNotNull(Identity, "Identity");
		job = ((SPCmdletPipeBind<ContentDeploymentJob>)Identity).Read();
		validateSchedule();
		validateScope();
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
		if (Scope != null)
		{
			jobExportObjectList = SPCmdletContentDeploymentJobUtility.validateScope(job.Path.SourceSiteUrl, Scope);
		}
	}

	protected override void UpdateDataObject()
	{
		//IL_00b6: Expected O, but got Unknown
		if (Name != null)
		{
			job.Name = Name;
		}
		if (Description != null)
		{
			job.Description = Description;
		}
		if (Schedule != null)
		{
			job.TimerJobDefinition.Schedule = jobSchedule;
		}
		if (((SPCmdlet)this).Fields.Contains("SqlSnapshotSetting"))
		{
			job.SqlSnapshotSetting = SqlSnapshotSetting;
		}
		if (((SPCmdlet)this).Fields.Contains("EmailNotifications"))
		{
			job.NotificationSettings = EmailNotifications;
		}
		updateBooleanParameter();
		updateScope();
		updateEmail();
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

	private void updateBooleanParameter()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (((SPCmdlet)this).Fields.Contains("ScheduleEnabled"))
		{
			ContentDeploymentJob contentDeploymentJob = job;
			SwitchParameter scheduleEnabled = ScheduleEnabled;
			contentDeploymentJob.IsEnabled = ((SwitchParameter)(ref scheduleEnabled)).IsPresent;
		}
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
		if (((SPCmdlet)this).Fields.Contains("HostingSupportEnabled"))
		{
			ContentDeploymentJob contentDeploymentJob2 = job;
			SwitchParameter hostingSupportEnabled = HostingSupportEnabled;
			contentDeploymentJob2.HostingSupportEnabled = ((SwitchParameter)(ref hostingSupportEnabled)).IsPresent;
		}
	}

	private void updateScope()
	{
		if (Scope == null)
		{
			return;
		}
		job.ExportObjects.Clear();
		foreach (SPExportObject jobExportObject in jobExportObjectList)
		{
			job.ExportObjects.Add(jobExportObject);
		}
	}

	private void updateEmail()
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
