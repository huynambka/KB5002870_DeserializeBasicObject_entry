using System.Runtime.InteropServices;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

[Guid("89ca94d4-b851-4922-ac41-0c5b76e21cfc")]
internal class UserProfileApplicationOperationsJob : Microsoft.Office.Server.Administration.UserProfileApplicationJob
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

	public UserProfileApplicationOperationsJob()
	{
	}

	internal UserProfileApplicationOperationsJob(Microsoft.Office.Server.Administration.UserProfileApplication application)
	{
	}

	public override void Execute()
	{
	}
}
