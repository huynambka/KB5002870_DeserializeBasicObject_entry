using System.Runtime.InteropServices;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

[Guid("2CE5656B-D0C2-442e-B80B-DB2820C43AA4")]
internal class MySiteEmailJob : Microsoft.Office.Server.Administration.UserProfileApplicationJob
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

	public MySiteEmailJob()
	{
	}

	internal MySiteEmailJob(Microsoft.Office.Server.Administration.UserProfileApplication application)
	{
	}

	public override void Execute()
	{
	}

	internal static string GetAddColleagueEmailHelpText(UserProfile user)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetMySiteEmailFooterTextV4()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
