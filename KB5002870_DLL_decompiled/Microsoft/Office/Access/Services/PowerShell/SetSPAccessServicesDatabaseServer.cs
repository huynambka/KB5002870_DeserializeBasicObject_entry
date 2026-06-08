using System;
using System.Management.Automation;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Access.Services.PowerShell;

[Cmdlet("Set", "SPAccessServicesDatabaseServer", SupportsShouldProcess = true, DefaultParameterSetName = "SetCredentialsParameterSet")]
internal sealed class SetSPAccessServicesDatabaseServer : SPSetCmdletBase<AccessServicesDatabaseServer>
{
	private const string SetCredentialsParameterSetName = "SetCredentialsParameterSet";

	private const string SetAvailableForCreateParameterSetName = "SetAvailableForCreateParameterSet";

	private const string SetEncryptParameterSetName = "SetEncryptParameterSet";

	private const string SetSecondaryDatabaseServerNameParameterSetName = "SetSecondaryDatabaseServerNameParameterSet";

	private const string SetFailoverParameterSetName = "SetFailoverParameterSet";

	private const string SetUserDomainParameterSetName = "SetUserDomainParameterSet";

	private const string SetServerStateParameterSetName = "SetServerStateParameterSet";

	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "SetAvailableForCreateParameterSet")]
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "SetCredentialsParameterSet")]
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "SetEncryptParameterSet")]
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "SetFailoverParameterSet")]
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "SetSecondaryDatabaseServerNameParameterSet")]
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "SetServerStateParameterSet")]
	[Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0, ParameterSetName = "SetUserDomainParameterSet")]
	public SPServiceContextPipeBind ServiceContext { get; set; }

	[Parameter(Mandatory = true)]
	[Parameter(Mandatory = true, ParameterSetName = "SetAvailableForCreateParameterSet")]
	[Parameter(Mandatory = true, ParameterSetName = "SetCredentialsParameterSet")]
	[Parameter(Mandatory = true, ParameterSetName = "SetEncryptParameterSet")]
	[Parameter(Mandatory = true, ParameterSetName = "SetFailoverParameterSet")]
	[Parameter(Mandatory = true, ParameterSetName = "SetSecondaryDatabaseServerNameParameterSet")]
	[Parameter(Mandatory = true, ParameterSetName = "SetServerStateParameterSet")]
	[Parameter(Mandatory = true, ParameterSetName = "SetUserDomainParameterSet")]
	[ValidateNotNullOrEmpty]
	public AccessServicesDatabaseServerGroupPipeBind DatabaseServerGroup { get; set; }

	[Parameter(Mandatory = true)]
	[Parameter(Mandatory = true, ParameterSetName = "SetAvailableForCreateParameterSet")]
	[Parameter(Mandatory = true, ParameterSetName = "SetCredentialsParameterSet")]
	[Parameter(Mandatory = true, ParameterSetName = "SetEncryptParameterSet")]
	[Parameter(Mandatory = true, ParameterSetName = "SetFailoverParameterSet")]
	[Parameter(Mandatory = true, ParameterSetName = "SetSecondaryDatabaseServerNameParameterSet")]
	[Parameter(Mandatory = true, ParameterSetName = "SetServerStateParameterSet")]
	[Parameter(Mandatory = true, ParameterSetName = "SetUserDomainParameterSet")]
	[ValidateNotNullOrEmpty]
	public AccessServicesDatabaseServerPipeBind DatabaseServer { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "SetCredentialsParameterSet")]
	public string DatabaseServerName { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "SetCredentialsParameterSet")]
	public PSCredential DatabaseServerCredentials { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "SetAvailableForCreateParameterSet")]
	[ValidateNotNullOrEmpty]
	public bool AvailableForCreate { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "SetAvailableForCreateParameterSet")]
	[ValidateNotNullOrEmpty]
	public bool Exclusive { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "SetEncryptParameterSet")]
	public bool Encrypt { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "SetEncryptParameterSet")]
	public bool TrustServerCertificate { get; set; }

	[Parameter(Mandatory = false, ParameterSetName = "SetSecondaryDatabaseServerNameParameterSet")]
	public string SecondaryDatabaseServerName { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "SetFailoverParameterSet")]
	public bool Failover { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "SetUserDomainParameterSet")]
	[ValidateNotNullOrEmpty]
	public string UserDomain { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "SetServerStateParameterSet")]
	public DatabaseServerStates State { get; set; }

	[Parameter(Mandatory = true, ParameterSetName = "SetServerStateParameterSet")]
	public ServerStateOwner StateOwner { get; set; }

	protected override void UpdateDataObject()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		SPServiceContext val = ServiceContext.Resolve();
		if ((SPServiceContext)null == val)
		{
			((SPCmdlet)this).SkipProcessCurrentRecord();
			return;
		}
		SPServiceContextScope val2 = new SPServiceContextScope(val);
		try
		{
			using (new RequestCache())
			{
				DatabaseServerGroup.ServiceContext = val;
				AccessServicesDatabaseServerGroup accessServicesDatabaseServerGroup = ((SPCmdletPipeBind<AccessServicesDatabaseServerGroup>)DatabaseServerGroup).Read();
				DatabaseServer.ServiceContext = val;
				DatabaseServer.DatabaseServerGroup = accessServicesDatabaseServerGroup.DatabaseServerGroup;
				AccessServicesDatabaseServer accessServicesDatabaseServer = ((SPCmdletPipeBind<AccessServicesDatabaseServer>)DatabaseServer).Read();
				if (((Cmdlet)this).ShouldProcess(accessServicesDatabaseServer.ServerName))
				{
					if (((PSCmdlet)this).ParameterSetName == "SetCredentialsParameterSet")
					{
						LoginConfiguration loginCredential = (DatabaseServerCredentials.IsNullOrEmpty() ? null : LoginConfiguration.CreateDatabaseServerLogin(accessServicesDatabaseServer.ServerName, ((SPPersistedObject)accessServicesDatabaseServer.DatabaseServer).Id, DatabaseServerCredentials.UserName, DatabaseServerCredentials.Password));
						DatabaseServerName = DatabaseServerName ?? accessServicesDatabaseServer.ServerName;
						DatabaseServerConfiguration databaseServerConfiguration = new DatabaseServerConfiguration(accessServicesDatabaseServer.ServerReferenceId, DatabaseServerName, loginCredential, accessServicesDatabaseServer.Encrypt, accessServicesDatabaseServer.TrustServerCertificate, accessServicesDatabaseServer.UserDomain, readOnly: false);
						if (!DatabaseServerCredentials.IsNullOrEmpty())
						{
							accessServicesDatabaseServer.DatabaseServer.Credentials = LoginConfiguration.GetNetworkCredential(DatabaseServerCredentials);
						}
						accessServicesDatabaseServer.DatabaseServer.PrimaryServerName = DatabaseServerName;
						ErrorRecord val3 = PowerShellUtilities.ValidateDatabaseServer(databaseServerConfiguration, databaseServerConfiguration.ServerName);
						if (val3 != null)
						{
							((Cmdlet)this).WriteError(val3);
							((SPCmdlet)this).SkipProcessCurrentRecord();
							return;
						}
					}
					else if (((PSCmdlet)this).ParameterSetName == "SetAvailableForCreateParameterSet")
					{
						accessServicesDatabaseServer.DatabaseServer.AvailableForCreate = AvailableForCreate;
					}
					else if (((PSCmdlet)this).ParameterSetName == "SetEncryptParameterSet")
					{
						accessServicesDatabaseServer.DatabaseServer.Encrypt = Encrypt;
						accessServicesDatabaseServer.DatabaseServer.TrustServerCertificate = TrustServerCertificate;
					}
					else if (((PSCmdlet)this).ParameterSetName == "SetSecondaryDatabaseServerNameParameterSet")
					{
						if (ChangeResultsInFailoverWithoutSecondary(SecondaryDatabaseServerName, accessServicesDatabaseServer.DatabaseServer.Failover, ((PSCmdlet)this).ParameterSetName))
						{
							return;
						}
						accessServicesDatabaseServer.DatabaseServer.SecondaryServerName = SecondaryDatabaseServerName;
					}
					else if (((PSCmdlet)this).ParameterSetName == "SetFailoverParameterSet")
					{
						if (ChangeResultsInFailoverWithoutSecondary(accessServicesDatabaseServer.DatabaseServer.SecondaryServerName, Failover, ((PSCmdlet)this).ParameterSetName))
						{
							return;
						}
						accessServicesDatabaseServer.DatabaseServer.Failover = Failover;
					}
					else if (((PSCmdlet)this).ParameterSetName == "SetUserDomainParameterSet")
					{
						accessServicesDatabaseServer.DatabaseServer.UserDomain = UserDomain;
					}
					else if (((PSCmdlet)this).ParameterSetName == "SetServerStateParameterSet")
					{
						accessServicesDatabaseServer.DatabaseServer.SetServerStateAndOwner(State, StateOwner);
					}
					((SPPersistedObject)accessServicesDatabaseServer.DatabaseServer).Update(((PSCmdlet)this).ParameterSetName == "SetCredentialsParameterSet");
					if (((PSCmdlet)this).ParameterSetName == "SetAvailableForCreateParameterSet" && Exclusive)
					{
						accessServicesDatabaseServerGroup.DatabaseServerGroup.DatabaseServers.SetExclusive(accessServicesDatabaseServer.DatabaseServer);
					}
				}
				else
				{
					((SPCmdlet)this).SkipProcessCurrentRecord();
				}
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private bool ChangeResultsInFailoverWithoutSecondary(string secondaryServerName, bool failover, string parameterSetName)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		if (failover && string.IsNullOrEmpty(secondaryServerName))
		{
			ErrorRecord val = new ErrorRecord((Exception)new InvalidOperationException(StringManager.GetString((parameterSetName == "SetSecondaryDatabaseServerNameParameterSet") ? StringManager.StringId.Powershell_SetAccessServicesDatabaseServer_SecondaryRemovalWithFailover : StringManager.StringId.Powershell_SetAccessServicesDatabaseServer_FailoverWithoutSecondary)), string.Empty, (ErrorCategory)7, (object)null);
			((Cmdlet)this).WriteError(val);
			((SPCmdlet)this).SkipProcessCurrentRecord();
			return true;
		}
		return false;
	}
}
