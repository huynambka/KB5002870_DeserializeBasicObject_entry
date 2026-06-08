using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Guid("752FC8C4-4EA8-4781-8B75-995563AAD5ED")]
internal class MySiteCleanupJob : SPFirstAvailableServiceJobDefinition
{
	public enum UserProfileScheduleState : byte
	{
		Marked = 1,
		Rescheduling = 3,
		Restored = 0,
		Scheduled = 2
	}

	internal const string MySiteDelegatedOwnerSetKey = "NewDelegatedOwnerSet";

	internal const int NumberOfDaysBeforeDeletion = 14;

	internal const int NumberOfDaysBeforeReminder = 11;

	internal const int OnPrem_DaysBeforeFinalNoticeEmail = 3;

	internal const int OnPrem_DefaultDaysBeforeMySiteDeletion = 30;

	internal static int DaysBeforeFinalNoticeEmail
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public static string DefaultJobName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string Description
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string DisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static int NumberOfDaysBeforeMySiteDeletion
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal static int NumberOfDaysBeforeMySiteDeletionReminder
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static int NumberOfDaysBeforeProfileRemoval
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Type ProfileDeleteEventHandler
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public MySiteCleanupJob()
	{
	}

	public MySiteCleanupJob(SPService service)
	{
	}

	public MySiteCleanupJob(string strName, SPService service)
	{
	}

	protected override void Validate()
	{
	}

	internal static int GetNumberOfDaysBeforeMySiteDeletion(Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsIProfileEventInterface(Type handlerType)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Execute(SPJobState jobState)
	{
	}
}
