using System;
using System.Management.Automation;
using Microsoft.Office.Access.Services.Administration;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

[Cmdlet("Set", "SPAccessServicesApplication", SupportsShouldProcess = true)]
internal sealed class SetSPAccessServicesApplication : SPSetCmdletBase<AccessServicesWebServiceApplication>
{
	private const string UpdateSettingsParameterSetName = "UpdateSettingsParameterSet";

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPServiceApplicationPipeBind Identity { get; set; }

	[Parameter(Mandatory = false)]
	[ValidateRange(-1, 2073600)]
	public int RequestDurationMax
	{
		get
		{
			if (((SPCmdlet)this).Fields["RequestDurationMax"] != null)
			{
				return (int)((SPCmdlet)this).Fields["RequestDurationMax"];
			}
			return 30;
		}
		set
		{
			((SPCmdlet)this).Fields["RequestDurationMax"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(-1, int.MaxValue)]
	public int SessionsPerUserMax
	{
		get
		{
			if (((SPCmdlet)this).Fields["SessionsPerUserMax"] != null)
			{
				return (int)((SPCmdlet)this).Fields["SessionsPerUserMax"];
			}
			return 10;
		}
		set
		{
			((SPCmdlet)this).Fields["SessionsPerUserMax"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(-1, int.MaxValue)]
	public int SessionsPerAnonymousUserMax
	{
		get
		{
			if (((SPCmdlet)this).Fields["SessionsPerAnonymousUserMax"] != null)
			{
				return (int)((SPCmdlet)this).Fields["SessionsPerAnonymousUserMax"];
			}
			return 25;
		}
		set
		{
			((SPCmdlet)this).Fields["SessionsPerAnonymousUserMax"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(-1, 2073600)]
	public int CacheTimeout
	{
		get
		{
			if (((SPCmdlet)this).Fields["CacheTimeout"] != null)
			{
				return (int)((SPCmdlet)this).Fields["CacheTimeout"];
			}
			return 300;
		}
		set
		{
			((SPCmdlet)this).Fields["CacheTimeout"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(-1, int.MaxValue)]
	public int PrivateBytesMax
	{
		get
		{
			return (int)((SPCmdlet)this).Fields["PrivateBytesMax"];
		}
		set
		{
			((SPCmdlet)this).Fields["PrivateBytesMax"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(-1, 2073600)]
	public int QueryTimeout
	{
		get
		{
			if (((SPCmdlet)this).Fields["QueryTimeout"] != null)
			{
				return (int)((SPCmdlet)this).Fields["QueryTimeout"];
			}
			return 60;
		}
		set
		{
			((SPCmdlet)this).Fields["QueryTimeout"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(-1, 1440)]
	public int RecoveryPointObjective
	{
		get
		{
			if (((SPCmdlet)this).Fields["RecoveryPointObjective"] != null)
			{
				return (int)((SPCmdlet)this).Fields["RecoveryPointObjective"];
			}
			return 60;
		}
		set
		{
			((SPCmdlet)this).Fields["RecoveryPointObjective"] = value;
		}
	}

	protected override void InternalValidate()
	{
		((SPCmdlet)this).InternalValidate();
		if (Identity != null)
		{
			base.DataObject = Identity.Resolve();
			return;
		}
		ULS.SendTraceTag(852679u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "SetSPAccessServiceApplication.InternalValidate: DataObject was null");
		((SPCmdlet)this).SkipProcessCurrentRecord();
	}

	protected override void UpdateDataObject()
	{
		if ((SPPersistedObject)(object)base.DataObject != (SPPersistedObject)null && ((Cmdlet)this).ShouldProcess(((SPPersistedObject)base.DataObject).Name))
		{
			base.DataObject.CloneValues(((SPCmdlet)this).Fields);
			try
			{
				base.DataObject.CommitChanges();
			}
			catch (SettingException ex)
			{
				((SPCmdlet)this).WriteError((Exception)ex, (ErrorCategory)5, (object)this);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
	}
}
