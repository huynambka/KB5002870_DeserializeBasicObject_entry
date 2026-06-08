using System;
using Microsoft.AnalysisServices.Streaming.Diagnostics;
using Microsoft.AnalysisServices.Streaming.Internal;
using Microsoft.AnalysisServices.Streaming.OnPremise.Tasks;

namespace Microsoft.AnalysisServices.Streaming.OnPremise;

internal sealed class Allocation : IDisposable
{
	private Database database;

	private bool disposed;

	private SingletonInitializer initializer;

	private Action onLoad;

	private Action onDispose;

	public Database Database => database;

	internal Allocation(Database database, Action onLoad, Action onDispose)
	{
		this.database = database;
		this.onDispose = onDispose;
		this.onLoad = onLoad;
		disposed = false;
		initializer = new SingletonInitializer(Load);
		ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "Creating allocation for database {0} ({1} on {2}).", database.ImageId, database.Name, database.Server.ToString());
	}

	~Allocation()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposing && !disposed)
		{
			ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "Deleting allocation for database {0} ({1} on {2})", database.ImageId, database.Name, database.Server.ToString());
			initializer.Cancel();
			if (initializer.IsInitialized)
			{
				DropDatabaseTask dropDatabaseTask = new DropDatabaseTask(database);
				dropDatabaseTask.StateChanged += DisposeAndCancelEventSubscription;
				ServerPool.TaskScheduler.Schedule(dropDatabaseTask);
			}
			else if (onDispose != null)
			{
				onDispose();
				onDispose = null;
			}
			disposed = true;
		}
	}

	private void DisposeAndCancelEventSubscription(object sender, TaskStateChangedEventArgs e)
	{
		if (e.NewState == TaskState.Stopped)
		{
			if (onDispose != null)
			{
				onDispose();
			}
			((DropDatabaseTask)sender).StateChanged -= DisposeAndCancelEventSubscription;
		}
	}

	public void EnsureLoaded()
	{
		initializer.EnsureInitialized();
	}

	private void Load()
	{
		ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "Loading allocation for database {0} ({1} on {2})", database.ImageId, database.Name, database.Server.ToString());
		using (database.Server.KeepAlive())
		{
			onLoad();
		}
		ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "Loading allocation complete for database {0} ({1} on {2})", database.ImageId, database.Name, database.Server.ToString());
	}
}
