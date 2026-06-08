using System;
using System.Management.Automation;
using Microsoft.Office.Access.Server.Administration;
using Microsoft.Office.Access.Server.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Server.PowerShell;

[Cmdlet("New", "SPAccessServiceApplication", SupportsShouldProcess = true)]
internal sealed class NewSPAccessServiceApplication : SPNewCmdletBase<AccessServerWebServiceApplication>
{
	private string m_name;

	private SwitchParameter m_default;

	private SPIisWebServiceApplicationPoolPipeBind m_applicationPoolPipeBind;

	private SPIisWebServiceApplicationPool m_resolvedApplicationPool;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	[ValidateNotNull]
	public SPIisWebServiceApplicationPoolPipeBind ApplicationPool
	{
		get
		{
			return m_applicationPoolPipeBind;
		}
		set
		{
			m_applicationPoolPipeBind = value;
		}
	}

	[Parameter(Mandatory = false)]
	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	[Parameter(Mandatory = false)]
	public SwitchParameter Default
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_default;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			m_default = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateRange(1, 255)]
	public int ColumnsMax
	{
		get
		{
			return (int)((SPCmdlet)this).Fields["ColumnsMax"];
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
			return (int)((SPCmdlet)this).Fields["RowsMax"];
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
			return (int)((SPCmdlet)this).Fields["SourcesMax"];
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
			return (int)((SPCmdlet)this).Fields["OutputCalculatedColumnsMax"];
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
			return (int)((SPCmdlet)this).Fields["OrderByMax"];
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
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			return new SwitchParameter((bool)((SPCmdlet)this).Fields["OuterJoinsAllowed"]);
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
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			return new SwitchParameter((bool)((SPCmdlet)this).Fields["NonRemotableQueriesAllowed"]);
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
			return (int)((SPCmdlet)this).Fields["RecordsInTableMax"];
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
			return (int)((SPCmdlet)this).Fields["RequestDurationMax"];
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
			return (int)((SPCmdlet)this).Fields["SessionsPerUserMax"];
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
			return (int)((SPCmdlet)this).Fields["SessionsPerAnonymousUserMax"];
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
			return (int)((SPCmdlet)this).Fields["CacheTimeout"];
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
			return (int)((SPCmdlet)this).Fields["SessionMemoryMax"];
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

	public void UpdateDataObject(AccessServerWebServiceApplication instance)
	{
		if ((SPPersistedObject)(object)instance != (SPPersistedObject)null)
		{
			instance.CloneValues(((SPCmdlet)this).Fields);
			instance.CommitChanges();
		}
	}

	internal void CloneValuesTo(AccessServerWebServiceApplication applicationObject)
	{
		applicationObject.CloneValues(((SPCmdlet)this).Fields);
	}

	protected override void InternalValidate()
	{
		((SPCmdlet)this).InternalValidate();
		if (ApplicationPool != null)
		{
			m_resolvedApplicationPool = ApplicationPool.Read();
			if ((SPPersistedObject)null == (SPPersistedObject)(object)m_resolvedApplicationPool)
			{
				((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(StringManager.GetString(StringManager.StringId.CmdLet_ApplicationPool_NotFound, StringManager.EncodingType.NoEncoding)), (ErrorCategory)5, (object)this);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
		}
	}

	protected override AccessServerWebServiceApplication CreateDataObject()
	{
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		AccessServerWebServiceApplication accessServerWebServiceApplication = null;
		string name = Name;
		if (((Cmdlet)this).ShouldProcess(name))
		{
			ULS.SendTraceTag(1651126375u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "NewSPAccessServiceApplication.CreateDataObject: Creating application {0}", name);
			accessServerWebServiceApplication = AccessServerWebService.Local.CreateApplication(Name, checkIfExist: false, m_resolvedApplicationPool);
			name = ((SPPersistedObject)accessServerWebServiceApplication).Name;
			CloneValuesTo(accessServerWebServiceApplication);
			ULS.SendTraceTag(1651126376u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "NewSPAccessServiceApplication.CreateDataObject: Committing application {0}", name);
			try
			{
				accessServerWebServiceApplication.CommitChanges();
			}
			catch (SettingException ex)
			{
				((SPCmdlet)this).WriteError((Exception)ex, (ErrorCategory)5, (object)this);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
			ULS.SendTraceTag(1651126377u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "NewSPAccessServiceApplication.CreateDataObject: Provisioning application");
			((SPPersistedObject)accessServerWebServiceApplication).Provision();
			AccessServerWebServiceApplicationProxy accessServerWebServiceApplicationProxy = (AccessServerWebServiceApplicationProxy)(object)AccessServerWebService.Local.CreateProxy(name, checkIfExist: false, (SPServiceApplication)(object)accessServerWebServiceApplication, null);
			((SPPersistedObject)accessServerWebServiceApplicationProxy).Update(true);
			ULS.SendTraceTag(1651126379u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "NewSPAccessServiceApplication.CreateDataObject: Updating proxy");
			SwitchParameter val = Default;
			if (((SwitchParameter)(ref val)).IsPresent)
			{
				accessServerWebServiceApplication.RegisterAsDefaultApplication();
			}
			((SPPersistedObject)accessServerWebServiceApplicationProxy).Provision();
		}
		else
		{
			ULS.SendTraceTag(1651126380u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Verbose, "NewSPAccessServiceApplication.CreateDataObject: Skipped {0}", name);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
		return accessServerWebServiceApplication;
	}
}
