using System;
using System.Diagnostics;
using System.Threading;
using Microsoft.AnalysisServices.Streaming.Diagnostics;

namespace Microsoft.AnalysisServices.Streaming.OnPremise.Tasks;

internal class DropDatabaseTask : BaseTask
{
	private string databaseName;

	private Database database;

	public override ScheduleInsertionPolicy InsertionPolicy => ScheduleInsertionPolicy.KeepAll;

	public DropDatabaseTask(Database database)
		: base(database.Server, DateTime.UtcNow)
	{
		this.database = database;
		databaseName = this.database.Name;
		ServerPool.Diagnostics.LogMessage(Microsoft.AnalysisServices.Streaming.Diagnostics.TraceLevel.Verbose, "New drop database task (ID: {0}) for {1} on {2}.", taskId, databaseName, database.Server.ToString());
	}

	public DropDatabaseTask(string databaseName, Server server)
		: base(server, DateTime.UtcNow)
	{
		database = null;
		this.databaseName = databaseName;
		ServerPool.Diagnostics.LogMessage(Microsoft.AnalysisServices.Streaming.Diagnostics.TraceLevel.Verbose, "New drop database task (ID: {0}) for {1} on {2}.", taskId, databaseName, server.ToString());
	}

	protected override void Run(CancellationToken ctx)
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		base.Server.DropDatabase(databaseName, ctx);
		stopwatch.Stop();
		if (database != null)
		{
			WorkbookModelUsageWrapper.Unload(database.UsageHandle, (int)(stopwatch.ElapsedMilliseconds / 1000));
			base.Server.DeleteDatabase(database, ctx);
		}
		else
		{
			WorkbookModelUsageWrapper.UnloadAbandoned(base.Server.Name, databaseName, null, (int)(stopwatch.ElapsedMilliseconds / 1000));
		}
	}
}
