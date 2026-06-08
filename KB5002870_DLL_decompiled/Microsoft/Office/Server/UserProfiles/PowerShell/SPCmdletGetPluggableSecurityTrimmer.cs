using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.UserProfiles.PowerShell;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class SPCmdletGetPluggableSecurityTrimmer : SPGetCmdletBase<Microsoft.Office.Server.UserProfiles.PowerShell.PluggableSecurityTrimmerOutput>
{
	public Guid UserProfileApplicationProxyId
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

	protected override IEnumerable<Microsoft.Office.Server.UserProfiles.PowerShell.PluggableSecurityTrimmerOutput> RetrieveDataObjects()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
