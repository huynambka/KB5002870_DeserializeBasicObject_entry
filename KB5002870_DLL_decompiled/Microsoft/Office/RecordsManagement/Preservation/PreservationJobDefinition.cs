using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.RecordsManagement.Preservation;

[Guid("7D541BA7-E832-4e41-BFB3-1090D85F5B96")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class PreservationJobDefinition : SPJobDefinition
{
	internal const string JobName = "PreservationProcessingJob";

	internal const int MaxRunningTimeThresholdInMinutes = 300;

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_PreservationTimerJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.eDiscovery_PreservationTimerJobDescription);

	public override bool EnableBackup => true;

	public PreservationJobDefinition()
	{
	}

	public PreservationJobDefinition(SPService service, SPServer server, SPJobLockType lockType)
		: base("PreservationProcessingJob", service, server, lockType)
	{
	}//IL_0008: Unknown result type (might be due to invalid IL or missing references)


	public override void Update()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)((SPJobDefinition)this).LockType != 2)
		{
			throw new InvalidOperationException();
		}
		((SPJobDefinition)this).Update();
	}

	public override void Execute(Guid targetInstanceId)
	{
		PreservationTask.Run();
	}
}
