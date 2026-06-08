using System.Security.Permissions;
using Microsoft.Office.Server.UserProfiles.Synchronization;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MossConnection : Connection
{
	internal override string DisplayNamePrefix
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal MossConnection(ConnectionManager ds, MAConfiguration maConfiguration)
	{
	}

	internal override void UpdateInternal()
	{
	}
}
