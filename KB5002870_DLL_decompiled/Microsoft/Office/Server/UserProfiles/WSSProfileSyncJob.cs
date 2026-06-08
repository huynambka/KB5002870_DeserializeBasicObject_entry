using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Guid("C616112C-A9EB-4628-86C0-49F3215AD8FF")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class WSSProfileSyncJob : Microsoft.Office.Server.Administration.UserProfileApplicationProxyJob
{
	public override SPSchedule DefaultSchedule
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string[] ExcludedAccountsRegex
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public override string JobDescription
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string JobDisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public WSSProfileSyncJob()
	{
	}

	internal WSSProfileSyncJob(Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy)
	{
	}

	internal WSSProfileSyncJob(Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy, string name)
	{
	}

	public override void Execute()
	{
	}
}
