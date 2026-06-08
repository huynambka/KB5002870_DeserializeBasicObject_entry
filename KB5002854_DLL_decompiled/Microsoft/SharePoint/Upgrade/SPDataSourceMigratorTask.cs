namespace Microsoft.SharePoint.Upgrade;

internal abstract class SPDataSourceMigratorTask
{
	internal bool undoNeeded;

	protected SPDataSourceMigratorLog log;

	protected string taskName;

	internal string TaskName => taskName;

	internal SPDataSourceMigratorTask(bool undoNeeded, string taskName)
	{
		log = new SPDataSourceMigratorLog(GetType().Name);
		this.undoNeeded = undoNeeded;
		this.taskName = taskName;
	}

	internal void UndoTask()
	{
		log.DebugLog("Starting UndoTask for task {0}.", taskName);
		if (undoNeeded)
		{
			_UndoTask();
			undoNeeded = false;
		}
		else
		{
			log.DebugLog("There is no need to undo for task {0}", taskName);
		}
		log.DebugLog("UndoTask for task {0} is finished.", taskName);
	}

	internal void DoTask()
	{
		_DoTask();
	}

	protected abstract void _DoTask();

	protected abstract void _UndoTask();
}
