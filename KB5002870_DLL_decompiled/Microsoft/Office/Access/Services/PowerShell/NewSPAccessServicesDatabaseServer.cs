using System;
using System.Management.Automation;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

[Cmdlet("New", "SPAccessServicesDatabaseServer", SupportsShouldProcess = true)]
internal sealed class NewSPAccessServicesDatabaseServer : SPNewCmdletBase<AccessServicesDatabaseServer>
{
	private bool m_availableForCreate = true;

	private bool m_exclusive;

	private bool m_validateServer = true;

	private LoginType m_serverLoginType = LoginType.ServerLogin;

	private DatabaseServerStates m_state = DatabaseServerStates.Active;

	private ServerStateOwner m_owner;

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
	public SPServiceContextPipeBind ServiceContext { get; set; }

	[Parameter(Mandatory = true)]
	[ValidateNotNullOrEmpty]
	public string DatabaseServerName { get; set; }

	[Parameter(Mandatory = false)]
	[ValidateNotNullOrEmpty]
	public string DatabaseServerGroupName { get; set; }

	[Parameter(Mandatory = false)]
	[ValidateNotNullOrEmpty]
	public Guid ServerReferenceId { get; set; }

	[Parameter(Mandatory = false)]
	[ValidateNotNullOrEmpty]
	public PSCredential DatabaseServerCredentials { get; set; }

	[Parameter(Mandatory = false)]
	[ValidateNotNullOrEmpty]
	public bool AvailableForCreate
	{
		get
		{
			return m_availableForCreate;
		}
		set
		{
			m_availableForCreate = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateNotNullOrEmpty]
	public bool Exclusive
	{
		get
		{
			return m_exclusive;
		}
		set
		{
			m_exclusive = value;
		}
	}

	[Parameter(Mandatory = false)]
	public bool Encrypt { get; set; }

	[Parameter(Mandatory = false)]
	public bool TrustServerCertificate { get; set; }

	[Parameter(Mandatory = false)]
	public bool ValidateServer
	{
		get
		{
			return m_validateServer;
		}
		set
		{
			m_validateServer = value;
		}
	}

	[Parameter(Mandatory = false)]
	[ValidateNotNullOrEmpty]
	public string SecondaryDatabaseServerName { get; set; }

	[Parameter(Mandatory = false)]
	[ValidateNotNullOrEmpty]
	public string UserDomain { get; set; }

	[Parameter(Mandatory = false)]
	public LoginType LoginType
	{
		get
		{
			return m_serverLoginType;
		}
		set
		{
			m_serverLoginType = value;
		}
	}

	[Parameter(Mandatory = false)]
	public DatabaseServerStates State
	{
		get
		{
			return m_state;
		}
		set
		{
			m_state = value;
		}
	}

	[Parameter(Mandatory = false)]
	public ServerStateOwner StateOwner
	{
		get
		{
			return m_owner;
		}
		set
		{
			m_owner = value;
		}
	}

	protected override AccessServicesDatabaseServer CreateDataObject()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		try
		{
			SPServiceContext val = ServiceContext.Resolve();
			if (val == (SPServiceContext)null)
			{
				((SPCmdlet)this).SkipProcessCurrentRecord();
				return null;
			}
			SPServiceContextScope val2 = new SPServiceContextScope(val);
			try
			{
				using (new RequestCache())
				{
					LoginConfiguration loginCredential = null;
					if (!DatabaseServerCredentials.IsNullOrEmpty())
					{
						loginCredential = LoginConfiguration.CreateDatabaseServerLogin(DatabaseServerName, Guid.Empty, DatabaseServerCredentials.UserName, DatabaseServerCredentials.Password);
					}
					if (ValidateServer)
					{
						ErrorRecord val3 = PowerShellUtilities.ValidateDatabaseServer(new DatabaseServerConfiguration(Guid.Empty, DatabaseServerName, loginCredential, Encrypt, TrustServerCertificate, UserDomain, readOnly: false), DatabaseServerName);
						if (val3 != null)
						{
							((Cmdlet)this).WriteError(val3);
							((SPCmdlet)this).SkipProcessCurrentRecord();
							return null;
						}
						if (!string.IsNullOrEmpty(SecondaryDatabaseServerName))
						{
							val3 = PowerShellUtilities.ValidateDatabaseServer(new DatabaseServerConfiguration(Guid.Empty, SecondaryDatabaseServerName, loginCredential, Encrypt, TrustServerCertificate, UserDomain, readOnly: false), SecondaryDatabaseServerName);
							if (val3 != null)
							{
								((Cmdlet)this).WriteError(val3);
								((SPCmdlet)this).SkipProcessCurrentRecord();
								return null;
							}
						}
					}
					if (((Cmdlet)this).ShouldProcess(DatabaseServerName))
					{
						if (string.IsNullOrWhiteSpace(DatabaseServerGroupName))
						{
							DatabaseServerGroupName = "DEFAULT";
						}
						if (ServerReferenceId == Guid.Empty)
						{
							ServerReferenceId = Guid.NewGuid();
						}
						AccessServicesWebServiceApplication local = AccessServicesWebServiceApplication.GetLocal();
						Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServerGroup byGroupName = local.DatabaseServerGroups.GetByGroupName(DatabaseServerGroupName, autoCreate: true);
						Microsoft.Office.Access.Services.MossHost.AccessServicesDatabaseServer accessServicesDatabaseServer = byGroupName.DatabaseServers.Ensure(ServerReferenceId, DatabaseServerName, LoginConfiguration.GetNetworkCredential(DatabaseServerCredentials), AvailableForCreate, Encrypt, TrustServerCertificate, SecondaryDatabaseServerName, UserDomain, LoginType, State, StateOwner);
						if (Exclusive)
						{
							byGroupName.DatabaseServers.SetExclusive(accessServicesDatabaseServer);
						}
						((SPPersistedObject)local).Update();
						return new AccessServicesDatabaseServer(val, byGroupName, accessServicesDatabaseServer);
					}
					((SPCmdlet)this).SkipProcessCurrentRecord();
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			return null;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1640143u, ULSCat.msoulscat_ACCSRV_Administration, ex);
			throw;
		}
	}
}
