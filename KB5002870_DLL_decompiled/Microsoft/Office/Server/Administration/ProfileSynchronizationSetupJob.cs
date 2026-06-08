using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

internal class ProfileSynchronizationSetupJob : SPServerJobDefinition
{
	public override string DisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal bool ProfileSyncSetupRunning
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Guid SyncServiceInstanceId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Guid UserProfileApplicationId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public ProfileSynchronizationSetupJob()
	{
	}

	internal ProfileSynchronizationSetupJob(Microsoft.Office.Server.Administration.UserProfileApplication application, string name, SPServer server)
	{
	}

	public override void Execute(SPJobState state)
	{
	}
}
