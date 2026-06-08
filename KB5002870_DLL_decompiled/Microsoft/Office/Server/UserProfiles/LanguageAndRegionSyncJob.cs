using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class LanguageAndRegionSyncJob : Microsoft.Office.Server.Administration.UserProfileApplicationProxyJob
{
	public override SPSchedule DefaultSchedule
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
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

	public LanguageAndRegionSyncJob()
	{
	}

	internal LanguageAndRegionSyncJob(Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy)
	{
	}

	public override void Execute()
	{
	}
}
