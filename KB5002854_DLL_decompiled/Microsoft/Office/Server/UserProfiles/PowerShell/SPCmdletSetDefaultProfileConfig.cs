using System.Security.Permissions;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.UserProfiles.PowerShell;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPCmdletSetDefaultProfileConfig : SPCmdlet
{
	public bool MySitesPublicEnabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public SPServiceApplicationProxyPipeBind ProfileServiceApplicationProxy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	protected override void InternalValidate()
	{
	}

	protected override void InternalProcessRecord()
	{
	}
}
