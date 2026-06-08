using System;
using System.Globalization;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.SharePoint.PowerShell;
using Microsoft.SharePoint.Publishing.Administration;

namespace Microsoft.SharePoint.Publishing.Cmdlet;

[Cmdlet("Start", "SPContentDeploymentJob", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPCmdletStartContentDeploymentJob : SPCmdlet
{
	private ContentDeploymentJob job;

	private DateTime jobDeploySinceTime;

	private string snapshotName;

	[Parameter(Mandatory = true, ValueFromPipeline = true, ValueFromPipelineByPropertyName = true, Position = 0)]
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

	[Parameter(Mandatory = false)]
	public SwitchParameter WaitEnabled
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((SPCmdlet)this).GetSwitch("WaitEnabled");
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).SetProp("WaitEnabled", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public string DeploySinceTime
	{
		get
		{
			return ((SPCmdlet)this).GetProp<string>("DeploySinceTime");
		}
		set
		{
			((SPCmdlet)this).SetProp("DeploySinceTime", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter TestEnabled
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ((SPCmdlet)this).GetSwitch("TestEnabled");
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((SPCmdlet)this).SetProp("TestEnabled", (object)value);
		}
	}

	[Parameter(Mandatory = false)]
	public string UseSpecificSnapshot
	{
		get
		{
			return ((SPCmdlet)this).GetProp<string>("UseSpecificSnapshot");
		}
		set
		{
			((SPCmdlet)this).SetProp("UseSpecificSnapshot", (object)value);
		}
	}

	protected override void InternalValidate()
	{
		((SPCmdlet)this).InternalValidate();
		CommonUtilities.ConfirmNotNull(Identity, "Identity");
		job = ((SPCmdletPipeBind<ContentDeploymentJob>)Identity).Read();
		validateDeploySinceTime();
		snapshotName = null;
		if (((SPCmdlet)this).Fields.Contains("UseSpecificSnapshot"))
		{
			snapshotName = UseSpecificSnapshot;
			if (string.IsNullOrEmpty(snapshotName))
			{
				throw new ArgumentNullException("UseSpecificSnapshot");
			}
		}
	}

	private void validateDeploySinceTime()
	{
		jobDeploySinceTime = DateTime.MinValue;
		if (((SPCmdlet)this).Fields.Contains("DeploySinceTime"))
		{
			jobDeploySinceTime = Convert.ToDateTime(DeploySinceTime, CultureInfo.InvariantCulture);
			jobDeploySinceTime = DateTime.SpecifyKind(jobDeploySinceTime, DateTimeKind.Utc);
		}
	}

	protected override void InternalProcessRecord()
	{
		//IL_00a4: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		bool flag = true;
		if (((SPCmdlet)this).Fields.Contains("WaitEnabled"))
		{
			SwitchParameter waitEnabled = WaitEnabled;
			flag = ((SwitchParameter)(ref waitEnabled)).IsPresent;
		}
		bool flag2 = false;
		if (((SPCmdlet)this).Fields.Contains("TestEnabled"))
		{
			SwitchParameter testEnabled = TestEnabled;
			flag2 = ((SwitchParameter)(ref testEnabled)).IsPresent;
		}
		try
		{
			if (flag2)
			{
				job.Test(!flag, snapshotName);
			}
			else if ((int)job.ExportMethod == 1)
			{
				job.Run(!flag, jobDeploySinceTime, snapshotName);
			}
			else
			{
				job.Run(!flag, snapshotName);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			((SPCmdlet)this).WriteError((Exception)(object)ex2, (ErrorCategory)7, (object)job);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}
}
