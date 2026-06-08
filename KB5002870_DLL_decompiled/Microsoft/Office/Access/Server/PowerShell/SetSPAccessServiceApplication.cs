using System;
using System.Management.Automation;
using Microsoft.Office.Access.Server.Administration;
using Microsoft.Office.Access.Server.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Server.PowerShell;

[Cmdlet("Set", "SPAccessServiceApplication", SupportsShouldProcess = true)]
internal sealed class SetSPAccessServiceApplication : SPSetCmdletBase<AccessServerWebServiceApplication>
{
	private SPAccessServiceApplicationPipeBind m_pipeBind;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPAccessServiceApplicationPipeBind Identity
	{
		get
		{
			return m_pipeBind;
		}
		set
		{
			m_pipeBind = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(1, 255)]
	public int ColumnsMax
	{
		get
		{
			if (((SPCmdlet)this).Fields["ColumnsMax"] != null)
			{
				return (int)((SPCmdlet)this).Fields["ColumnsMax"];
			}
			return 40;
		}
		set
		{
			((SPCmdlet)this).Fields["ColumnsMax"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(1, 200000)]
	public int RowsMax
	{
		get
		{
			if (((SPCmdlet)this).Fields["RowsMax"] != null)
			{
				return (int)((SPCmdlet)this).Fields["RowsMax"];
			}
			return 25000;
		}
		set
		{
			((SPCmdlet)this).Fields["RowsMax"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(1, 20)]
	public int SourcesMax
	{
		get
		{
			if (((SPCmdlet)this).Fields["SourcesMax"] != null)
			{
				return (int)((SPCmdlet)this).Fields["SourcesMax"];
			}
			return 12;
		}
		set
		{
			((SPCmdlet)this).Fields["SourcesMax"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(0, 32)]
	public int OutputCalculatedColumnsMax
	{
		get
		{
			if (((SPCmdlet)this).Fields["OutputCalculatedColumnsMax"] != null)
			{
				return (int)((SPCmdlet)this).Fields["OutputCalculatedColumnsMax"];
			}
			return 10;
		}
		set
		{
			((SPCmdlet)this).Fields["OutputCalculatedColumnsMax"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(0, 8)]
	public int OrderByMax
	{
		get
		{
			if (((SPCmdlet)this).Fields["OrderByMax"] != null)
			{
				return (int)((SPCmdlet)this).Fields["OrderByMax"];
			}
			return 4;
		}
		set
		{
			((SPCmdlet)this).Fields["OrderByMax"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter OuterJoinsAllowed
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			if (((SPCmdlet)this).Fields["OuterJoinsAllowed"] != null)
			{
				return new SwitchParameter((bool)((SPCmdlet)this).Fields["OuterJoinsAllowed"]);
			}
			return new SwitchParameter(true);
		}
		set
		{
			((SPCmdlet)this).Fields["OuterJoinsAllowed"] = ((SwitchParameter)(ref value)).IsPresent;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter NonRemotableQueriesAllowed
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			if (((SPCmdlet)this).Fields["NonRemotableQueriesAllowed"] != null)
			{
				return new SwitchParameter((bool)((SPCmdlet)this).Fields["NonRemotableQueriesAllowed"]);
			}
			return new SwitchParameter(true);
		}
		set
		{
			((SPCmdlet)this).Fields["NonRemotableQueriesAllowed"] = ((SwitchParameter)(ref value)).IsPresent;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(-1, int.MaxValue)]
	public int RecordsInTableMax
	{
		get
		{
			if (((SPCmdlet)this).Fields["RecordsInTableMax"] != null)
			{
				return (int)((SPCmdlet)this).Fields["RecordsInTableMax"];
			}
			return 500000;
		}
		set
		{
			((SPCmdlet)this).Fields["RecordsInTableMax"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(-1, int.MaxValue)]
	public int ApplicationLogSizeMax
	{
		get
		{
			return (int)((SPCmdlet)this).Fields["ApplicationLogSizeMax"];
		}
		set
		{
			((SPCmdlet)this).Fields["ApplicationLogSizeMax"] = value;
		}
	}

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
			return 1500;
		}
		set
		{
			((SPCmdlet)this).Fields["CacheTimeout"] = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(0, 4096)]
	public int SessionMemoryMax
	{
		get
		{
			if (((SPCmdlet)this).Fields["SessionMemoryMax"] != null)
			{
				return (int)((SPCmdlet)this).Fields["SessionMemoryMax"];
			}
			return 64;
		}
		set
		{
			((SPCmdlet)this).Fields["SessionMemoryMax"] = value;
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
	[ValidateRange(-1, int.MaxValue)]
	public int TemplateSizeMax
	{
		get
		{
			return (int)((SPCmdlet)this).Fields["TemplateSizeMax"];
		}
		set
		{
			((SPCmdlet)this).Fields["TemplateSizeMax"] = value;
		}
	}

	protected override void InternalValidate()
	{
		((SPCmdlet)this).InternalValidate();
		if (Identity != null)
		{
			base.DataObject = ((SPCmdletPipeBind<AccessServerWebServiceApplication>)Identity).Read();
			return;
		}
		ULS.SendTraceTag(1651126382u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Medium, "SetSPAccessServiceApplication.InternalValidate: DataObject was null");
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
