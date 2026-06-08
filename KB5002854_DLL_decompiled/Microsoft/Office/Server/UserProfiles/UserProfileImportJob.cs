using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles.Synchronization;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

[Guid("E4744CF9-44C4-4b6c-B30A-AD0996B08528")]
internal class UserProfileImportJob : Microsoft.Office.Server.Administration.UserProfileApplicationJob
{
	internal abstract class SyncJobStep
	{
		protected int numberOfRuns;

		protected Microsoft.Office.Server.UserProfiles.UserProfileImportJob parentJob;

		public bool Disabled
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		public virtual string Name
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		internal bool ResourcesAllocated
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		public abstract SynchronizationStage Stage { get; }

		public SynchronizationState State
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		protected Microsoft.Office.Server.Administration.UserProfileApplication UserProfileApplication
		{
			get
			{
				/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
			}
		}

		public SyncJobStep(Microsoft.Office.Server.UserProfiles.UserProfileImportJob parentJob, bool disabled)
		{
		}

		public void AddDependency(SyncJobStep parent)
		{
		}

		public bool DependsOn(SyncJobStep other)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}

		internal void SetRunStatus(SynchronizationRunStatus rs)
		{
		}

		public void UpdateRunStatus()
		{
		}

		public bool StepFinished()
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}

		public bool CanRunNow()
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}

		public void StartExecution()
		{
		}

		public void CancelStep()
		{
		}

		protected abstract SynchronizationState Execute();

		protected virtual void Cancel()
		{
		}

		protected virtual void PostExecute(RunResult runResult)
		{
		}

		protected virtual void UpdateRunStatus(ref int adds, ref int updates, ref int deletes, ref int nochanges, ref int failures, RunResult runResult)
		{
		}

		protected virtual bool CanRetry(SynchronizationState state, string lastFailure)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}

		public override string ToString()
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}

		internal bool AllocateResources(bool forceAllocation)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}

		internal void DeallocateResources()
		{
		}

		protected abstract void InitResources(IDictionary<string, int> resources);
	}

	internal class RunResult
	{
		public DateTime endTime;

		public Exception exception;

		public string lastFailure;

		public bool queued;

		public SynchronizationState state;

		public RunResult(bool queued)
		{
		}

		internal void SetException(Exception ex)
		{
		}
	}

	internal const int ADExportFIMValue = 1;

	internal const int ADImportFIMValue = 2;

	internal const int BDCImportFIMValue = 1;

	internal const int BDCImportMOSSValue = 1;

	internal const int FIMResourceMaxValue = 8;

	internal const string FIMResourceName = "FIM";

	internal const int MOSSExportFIMValue = 1;

	internal const int MOSSExportMOSSValue = 1;

	internal const int MOSSImportFIMValue = 1;

	internal const int MOSSImportMOSSValue = 1;

	internal const int MOSSResourceMaxValue = 4;

	internal const string MOSSResourceName = "MOSS";

	internal const int PostProcessingMOSSValue = 1;

	internal bool runOnceAsFullSync;

	public override SPSchedule DefaultSchedule
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsRunning
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsSynchronizationRunning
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

	public int KeepHistoryInterval
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool LastRunFailed
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public DateTime LastStatusUpdate
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int MaxStepRetryCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public HashSet<string> RunAsFullImport
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public HashSet<string> RunAsFullSync
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SynchronizationStatus SynchronizationStatus
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static bool IsTimerJobRunning(Microsoft.Office.Server.Administration.UserProfileApplicationJob timerJob)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public UserProfileImportJob()
	{
	}

	internal UserProfileImportJob(Microsoft.Office.Server.Administration.UserProfileApplication application)
	{
	}

	protected override void OnDeserialization()
	{
	}

	public override void Execute()
	{
	}

	internal ManagementAgent GetManagementAgent(string name)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void RecycleManagementAgents()
	{
	}

	internal static SynchronizationStage MakeFull(SynchronizationStage stage)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
