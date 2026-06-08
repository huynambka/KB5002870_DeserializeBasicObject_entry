using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Administration;

internal class ProfileSynchronizationUnprovisionJob : SPServerJobDefinition
{
	public override string DisplayName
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

	public ProfileSynchronizationUnprovisionJob()
	{
	}

	internal ProfileSynchronizationUnprovisionJob(Guid profileSyncInstanceId, string name, SPServer server)
	{
	}

	public override void Execute(SPJobState state)
	{
	}
}
