using System.Collections.Generic;
using Microsoft.Office.Server.UserProfiles.Synchronization;

namespace Microsoft.Office.Server.UserProfiles;

internal class FimStep : Microsoft.Office.Server.UserProfiles.UserProfileImportJob.SyncJobStep
{
	protected string profileName;

	internal ManagementAgent ManagementAgent
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override string Name
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override SynchronizationStage Stage
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool SuccessfulFullImport
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool SuccessfulFullSync
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public FimStep(Microsoft.Office.Server.UserProfiles.UserProfileImportJob parentJob, bool disabled, SynchronizationStage stage, string displayName, string maName, string profileName)
	{
	}

	protected override SynchronizationState Execute()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override void PostExecute(Microsoft.Office.Server.UserProfiles.UserProfileImportJob.RunResult runResult)
	{
	}

	protected override void Cancel()
	{
	}

	protected override void UpdateRunStatus(ref int adds, ref int updates, ref int deletes, ref int nochanges, ref int failures, Microsoft.Office.Server.UserProfiles.UserProfileImportJob.RunResult runResult)
	{
	}

	protected override bool CanRetry(SynchronizationState state, string lastFailure)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override void InitResources(IDictionary<string, int> resources)
	{
	}
}
