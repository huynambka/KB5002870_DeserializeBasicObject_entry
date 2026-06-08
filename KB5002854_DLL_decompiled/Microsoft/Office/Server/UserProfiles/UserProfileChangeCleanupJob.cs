using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

[Guid("F814E884-EE87-4f15-9C81-D585BDE56240")]
internal class UserProfileChangeCleanupJob : Microsoft.Office.Server.Administration.UserProfileApplicationJob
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

	public UserProfileChangeCleanupJob()
	{
	}

	internal UserProfileChangeCleanupJob(Microsoft.Office.Server.Administration.UserProfileApplication application)
	{
	}

	public override void Execute()
	{
	}

	internal static void CleanupEventLog(Microsoft.Office.Server.Administration.UserProfileApplication userProfileApplication, Guid partitionID)
	{
	}
}
