using System;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[Cmdlet("Update", "SPSecureStoreMasterKey")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPUpdateSPSecureStoreMasterKey : SPCmdlet
{
	private string privatePassPhrase;

	private SPServiceApplicationProxyPipeBind privateServiceApplicationProxy;

	private SecureStoreServiceApplicationProxy ssoProxy;

	[Parameter(Mandatory = true)]
	[ValidateNotNull]
	public string Passphrase
	{
		get
		{
			return privatePassPhrase;
		}
		set
		{
			privatePassPhrase = value;
		}
	}

	[Parameter(Mandatory = true)]
	[ValidateNotNull]
	public SPServiceApplicationProxyPipeBind ServiceApplicationProxy
	{
		get
		{
			return privateServiceApplicationProxy;
		}
		set
		{
			privateServiceApplicationProxy = value;
		}
	}

	protected override void InternalProcessRecord()
	{
		string changeKeyToken = ssoProxy.GetChangeKeyToken();
		ssoProxy.ChangeKey(changeKeyToken, Passphrase);
	}

	protected override void InternalValidate()
	{
		SPServiceApplicationProxy val = ServiceApplicationProxy.Read();
		ssoProxy = val as SecureStoreServiceApplicationProxy;
		if ((SPPersistedObject)(object)ssoProxy == (SPPersistedObject)null)
		{
			throw new ArgumentException(Resources.ResourceManager.GetString("ProxyNotSSO"));
		}
	}
}
