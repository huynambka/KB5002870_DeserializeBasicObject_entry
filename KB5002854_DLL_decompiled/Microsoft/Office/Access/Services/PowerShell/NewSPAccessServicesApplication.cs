using System;
using System.Management.Automation;
using Microsoft.Office.Access.Services.Administration;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

[Cmdlet("New", "SPAccessServicesApplication", SupportsShouldProcess = true, DefaultParameterSetName = "NoApplicationServerParameterSet")]
internal sealed class NewSPAccessServicesApplication : SPNewCmdletBase<AccessServicesWebServiceApplication>
{
	private const string NoApplicationServerParameterSetName = "NoApplicationServerParameterSet";

	private const string ApplicationServerParameterSetName = "DefaultParameterSet";

	private SPIisWebServiceApplicationPool m_resolvedApplicationPool;

	private RequestCache m_requestCache;

	[Parameter(Mandatory = true, ParameterSetName = "DefaultParameterSet")]
	[ValidateNotNullOrEmpty]
	public string DatabaseServer { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	[ValidateNotNull]
	public PSCredential DatabaseServerCredentials { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true, ParameterSetName = "DefaultParameterSet")]
	[Parameter(Mandatory = true, ValueFromPipeline = true, ParameterSetName = "NoApplicationServerParameterSet")]
	[ValidateNotNull]
	public SPIisWebServiceApplicationPoolPipeBind ApplicationPool { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	[Parameter(Mandatory = false, ParameterSetName = "NoApplicationServerParameterSet")]
	public string Name { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "NoApplicationServerParameterSet")]
	[Parameter(Mandatory = true, ParameterSetName = "DefaultParameterSet")]
	public SwitchParameter Default { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	[Parameter(Mandatory = false, ParameterSetName = "NoApplicationServerParameterSet")]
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

	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	[Parameter(Mandatory = false, ParameterSetName = "NoApplicationServerParameterSet")]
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

	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	[Parameter(Mandatory = false, ParameterSetName = "NoApplicationServerParameterSet")]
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

	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	[Parameter(Mandatory = false, ParameterSetName = "NoApplicationServerParameterSet")]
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

	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	[Parameter(Mandatory = false, ParameterSetName = "NoApplicationServerParameterSet")]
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

	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	[Parameter(Mandatory = false, ParameterSetName = "NoApplicationServerParameterSet")]
	[ValidateRange(-1, 2073600)]
	public int QueryTimeout
	{
		get
		{
			return (int)((SPCmdlet)this).Fields["QueryTimeout"];
		}
		set
		{
			((SPCmdlet)this).Fields["QueryTimeout"] = value;
		}
	}

	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	[Parameter(Mandatory = false, ParameterSetName = "NoApplicationServerParameterSet")]
	[ValidateRange(-1, 1440)]
	public int RecoveryPointObjective
	{
		get
		{
			return (int)((SPCmdlet)this).Fields["RecoveryPointObjective"];
		}
		set
		{
			((SPCmdlet)this).Fields["RecoveryPointObjective"] = value;
		}
	}

	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	[Parameter(Mandatory = false, ParameterSetName = "NoApplicationServerParameterSet")]
	public bool Hosted { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	public bool Encrypt { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "DefaultParameterSet")]
	public bool TrustServerCertificate { get; set; }

	public NewSPAccessServicesApplication()
	{
		m_requestCache = new RequestCache();
	}

	protected override void InternalDispose()
	{
		((SPCmdlet)this).InternalDispose();
		if (m_requestCache != null)
		{
			m_requestCache.Dispose();
			m_requestCache = null;
		}
	}

	public void UpdateDataObject(AccessServicesWebServiceApplication instance)
	{
		if ((SPPersistedObject)(object)instance != (SPPersistedObject)null)
		{
			instance.CloneValues(((SPCmdlet)this).Fields);
			instance.CommitChanges();
		}
	}

	internal void CloneValuesTo(AccessServicesWebServiceApplication applicationObject)
	{
		applicationObject.CloneValues(((SPCmdlet)this).Fields);
	}

	protected override void InternalValidate()
	{
		((SPCmdlet)this).InternalValidate();
		if (ApplicationPool == null)
		{
			return;
		}
		m_resolvedApplicationPool = ApplicationPool.Read();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)m_resolvedApplicationPool)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(StringManager.GetString(StringManager.StringId.CmdLet_ApplicationPool_NotFound)), (ErrorCategory)5, (object)this);
			((SPCmdlet)this).SkipProcessCurrentRecord();
			return;
		}
		if (!string.IsNullOrWhiteSpace(Name) && (SPPersistedObject)(object)AccessServicesWebServiceApplication.GetApplicationByName(Name) != (SPPersistedObject)null)
		{
			((SPCmdlet)this).WriteError((Exception)new InvalidOperationException(StringManager.GetString(StringManager.StringId.CmdLet_AccessService_ApplicationAlreadyExists)), (ErrorCategory)20, (object)Name);
			((SPCmdlet)this).SkipProcessCurrentRecord();
			return;
		}
		if (Hosted || DatabaseServerCredentials != null)
		{
			SecureStoreManager.VerifySecureStoreForProvisioning();
		}
		LoginConfiguration loginCredential = null;
		if (!DatabaseServerCredentials.IsNullOrEmpty())
		{
			loginCredential = LoginConfiguration.CreateDatabaseServerLogin(DatabaseServer, Guid.Empty, DatabaseServerCredentials.UserName, DatabaseServerCredentials.Password);
		}
		ErrorRecord val = null;
		if (!Hosted && !string.IsNullOrEmpty(DatabaseServer))
		{
			val = PowerShellUtilities.ValidateDatabaseServer(new DatabaseServerConfiguration(Guid.Empty, DatabaseServer, loginCredential, Encrypt, TrustServerCertificate, null, readOnly: false), Name);
		}
		if (val != null)
		{
			((Cmdlet)this).WriteError(val);
			((SPCmdlet)this).SkipProcessCurrentRecord();
		}
	}

	protected override AccessServicesWebServiceApplication CreateDataObject()
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected O, but got Unknown
		try
		{
			AccessServicesWebServiceApplication accessServicesWebServiceApplication = null;
			if (((Cmdlet)this).ShouldProcess(Name))
			{
				ULS.SendTraceTag(852643u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "NewSPAccessServiceApplication.CreateDataObject: Creating application {0}", Name);
				accessServicesWebServiceApplication = AccessServicesWebService.Local.CreateApplication(Name, checkIfExist: false, m_resolvedApplicationPool, Hosted);
				string name = ((SPPersistedObject)accessServicesWebServiceApplication).Name;
				CloneValuesTo(accessServicesWebServiceApplication);
				ULS.SendTraceTag(852672u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "NewSPAccessServiceApplication.CreateDataObject: Committing application {0}", name);
				try
				{
					accessServicesWebServiceApplication.CommitChanges();
				}
				catch (SettingException ex)
				{
					((SPCmdlet)this).WriteError((Exception)ex, (ErrorCategory)5, (object)this);
					((SPCmdlet)this).SkipProcessCurrentRecord();
					return null;
				}
				ULS.SendTraceTag(852673u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "NewSPAccessServiceApplication.CreateDataObject: Provisioning application");
				((SPPersistedObject)accessServicesWebServiceApplication).Provision();
				AccessServicesWebServiceApplicationProxy accessServicesWebServiceApplicationProxy = (AccessServicesWebServiceApplicationProxy)(object)AccessServicesWebService.Local.CreateProxy(name, checkIfExist: false, (SPServiceApplication)(object)accessServicesWebServiceApplication, null);
				((SPPersistedObject)accessServicesWebServiceApplicationProxy).Update();
				((SPPersistedObject)accessServicesWebServiceApplicationProxy).Provision();
				ULS.SendTraceTag(852674u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "NewSPAccessServiceApplication.CreateDataObject: Updating proxy");
				SwitchParameter val = Default;
				if (((SwitchParameter)(ref val)).IsPresent)
				{
					accessServicesWebServiceApplication.RegisterAsDefaultApplication(accessServicesWebServiceApplicationProxy);
				}
				else
				{
					ULS.SendTraceTag(2238498u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "NewSPAccessServiceApplication.CreateDataObject: Not registering proxy for {0} in default proxy group.", Name);
				}
				if (!Hosted)
				{
					SPServiceContextScope val2 = new SPServiceContextScope(SPServiceContext.GetContext(((SPServiceApplication)accessServicesWebServiceApplication).ServiceApplicationProxyGroup, SPSiteSubscriptionIdentifier.Default));
					try
					{
						Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServerGroup byGroupName = accessServicesWebServiceApplication.DatabaseServerGroups.GetByGroupName("DEFAULT", autoCreate: true);
						if (!string.IsNullOrEmpty(DatabaseServer) && (SPPersistedObject)(object)byGroupName != (SPPersistedObject)null)
						{
							byGroupName.DatabaseServers.Ensure(Guid.NewGuid(), DatabaseServer, LoginConfiguration.GetNetworkCredential(DatabaseServerCredentials), availableForCreate: true, Encrypt, TrustServerCertificate, null, null);
						}
						else
						{
							ULS.SendTraceTag(1431566u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "Not adding an application database on service create as either the group name or the application server name hasn't been passed in.");
						}
						foreach (PackageSource value in Enum.GetValues(typeof(PackageSource)))
						{
							if (value != PackageSource.InvalidSource)
							{
								accessServicesWebServiceApplication.SetSourceDatabaseGroupMapping(value, byGroupName);
							}
						}
						((SPPersistedObject)accessServicesWebServiceApplication).Update();
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
			}
			else
			{
				ULS.SendTraceTag(852675u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "NewSPAccessServiceApplication.CreateDataObject: Skipped {0}", Name);
				((SPCmdlet)this).SkipProcessCurrentRecord();
			}
			return accessServicesWebServiceApplication;
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(1640142u, ULSCat.msoulscat_ACCSRV_Administration, ex2);
			throw;
		}
	}
}
