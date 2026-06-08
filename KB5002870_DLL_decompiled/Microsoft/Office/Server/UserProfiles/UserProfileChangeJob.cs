using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

[Guid("E4A4A367-CE51-4621-B814-A011325573A5")]
internal class UserProfileChangeJob : Microsoft.Office.Server.Administration.UserProfileApplicationJob
{
	public override SPSchedule DefaultSchedule
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool GenerateAnniversaries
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

	public UserProfileChangeJob()
	{
	}

	internal UserProfileChangeJob(Microsoft.Office.Server.Administration.UserProfileApplication application)
	{
	}

	public override void Execute()
	{
	}

	internal static void GenerateAnniversaryEvents(Microsoft.Office.Server.Administration.UserProfileApplication userProfileApplication, Guid partitionID)
	{
	}
}
