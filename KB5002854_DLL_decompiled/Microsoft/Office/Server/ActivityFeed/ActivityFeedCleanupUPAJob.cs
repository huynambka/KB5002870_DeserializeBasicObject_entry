using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ActivityFeed;

[Guid("71AB7260-1AA7-42d4-89CC-DCF4E639AFBD")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal class ActivityFeedCleanupUPAJob : Microsoft.Office.Server.Administration.UserProfileApplicationJob
{
	internal const string ActivityFeedCleanupJobName = "ActivityFeedCleanupJob";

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

	public ActivityFeedCleanupUPAJob()
	{
	}

	internal ActivityFeedCleanupUPAJob(Microsoft.Office.Server.Administration.UserProfileApplication application)
	{
	}

	public override void Execute()
	{
	}
}
