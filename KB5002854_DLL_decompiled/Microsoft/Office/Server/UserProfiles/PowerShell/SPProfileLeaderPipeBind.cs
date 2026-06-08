using System.Security.Permissions;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.UserProfiles.PowerShell;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPProfileLeaderPipeBind : SPCmdletPipeBind<Leader>
{
	public SPProfileLeaderPipeBind(string accountName)
	{
	}

	public SPProfileLeaderPipeBind(Leader inputObject)
	{
	}

	protected override void Discover(Leader Leader)
	{
	}

	public override Leader Read()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
