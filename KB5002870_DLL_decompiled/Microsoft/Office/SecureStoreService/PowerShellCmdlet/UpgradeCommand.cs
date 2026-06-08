using System;
using System.Management.Automation;
using System.Security;
using System.Security.Permissions;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet("Upgrade", "SPSingleSignOnDatabase")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class UpgradeCommand : SPCmdlet
{
	private SecureString _passPhrase;

	private string _secureStoreConnectionString;

	private string _ssoConnectionString;

	[Parameter(Mandatory = true)]
	[ValidateNotNullOrEmpty]
	public string SSOConnectionString
	{
		get
		{
			return _ssoConnectionString;
		}
		set
		{
			_ssoConnectionString = value;
		}
	}

	[Parameter(Mandatory = true)]
	[ValidateNotNullOrEmpty]
	public string SecureStoreConnectionString
	{
		get
		{
			return _secureStoreConnectionString;
		}
		set
		{
			_secureStoreConnectionString = value;
		}
	}

	[Parameter(Mandatory = true)]
	[ValidateNotNullOrEmpty]
	public SecureString SecureStorePassphrase
	{
		get
		{
			return _passPhrase;
		}
		set
		{
			_passPhrase = value;
		}
	}

	protected override void InternalProcessRecord()
	{
		KeyManager keyManager = new KeyManager(_passPhrase, _secureStoreConnectionString);
		DataMigrater dataMigrater = new DataMigrater(_ssoConnectionString, _secureStoreConnectionString, keyManager);
		try
		{
			((Cmdlet)this).WriteVerbose(Resources.GetResourceString("StartingMigration"));
			dataMigrater.MigrateApplications((Cmdlet)(object)this);
			((Cmdlet)this).WriteVerbose(Resources.GetResourceString("Done"));
		}
		catch (SecureStoreServiceException ex)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)(object)ex, (ErrorCategory)0, (object)null);
		}
		catch (Exception innerException)
		{
			((SPCmdlet)this).ThrowTerminatingError((Exception)(object)new SecureStoreServiceException(Resources.GetResourceString("GenericError"), innerException), (ErrorCategory)0, (object)null);
		}
	}
}
