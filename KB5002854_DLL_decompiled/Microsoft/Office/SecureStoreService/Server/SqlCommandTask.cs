using System;
using System.Data.SqlClient;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.SecureStoreService.Server;

internal class SqlCommandTask : Task, IDisposable
{
	private SqlCommand command;

	private ULSEventBase successEventID;

	private ULSEventBase failedEventID;

	private SecureStoreServiceApplication CurrentApplication => SecureStoreServiceApplication.Current;

	public SqlCommandTask(TimeSpan interval, bool enabled, SqlCommand command, ULSEventBase successEventID, ULSEventBase failedEventID)
		: base(interval, enabled)
	{
		if (command == null)
		{
			ULS.SendTraceTag(1701214512u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Command is null");
			throw new ArgumentNullException("command");
		}
		this.command = command;
		this.successEventID = successEventID;
		this.failedEventID = failedEventID;
	}

	~SqlCommandTask()
	{
		Dispose(disposing: false);
	}

	protected override void OnExecute()
	{
		SecureStoreServiceApplication currentApplication = CurrentApplication;
		try
		{
			if (command == null || currentApplication.DatabaseProvider == null)
			{
				return;
			}
			ULS.SendTraceTag(1701214513u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "SqlCommandTask.OnExecute: Start Running Command:" + command.CommandText);
			foreach (SqlSession allSession in currentApplication.DatabaseProvider.GetAllSessions())
			{
				allSession?.ExecuteNonQuery(command);
			}
			ULS.SendTraceTag(1701214514u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "SqlCommandTask.OnExecute: Completed Running Command:" + command.CommandText);
			if (successEventID != null)
			{
				ULS.SendMappedEventTag(1701214515u, successEventID, ((SPPersistedObject)currentApplication).Name);
			}
		}
		catch (SqlException ex)
		{
			if (failedEventID != null)
			{
				ULS.SendMappedEventTag(1701214516u, failedEventID, ((SPPersistedObject)currentApplication).Name, ex.Message);
			}
			ULS.SendTraceTag(1701214517u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SqlCommandTask.OnExecute: Sql Command failed. Command:" + command.CommandText + "Exception: " + ex.ToString());
		}
		catch (InvalidOperationException ex2)
		{
			if (failedEventID != null)
			{
				ULS.SendMappedEventTag(7472463u, failedEventID, ((SPPersistedObject)currentApplication).Name, ex2.Message);
			}
			ULS.SendTraceTag(7472464u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SqlCommandTask.OnExecute: Invalid Operation Exception was thrown, which could be caused by connecting to a Content DB or Service DB which is not configured for mirroring, or failing to connect to a SQL Azure Content DB. Command:" + command.CommandText + "Exception: " + ex2.ToString());
		}
		catch (Exception ex3)
		{
			if (failedEventID != null)
			{
				ULS.SendMappedEventTag(1701214518u, failedEventID, ((SPPersistedObject)currentApplication).Name, ex3.Message);
			}
			ULS.SendTraceTag(1701214519u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "SqlCommandTask.OnExecute Failed. Command:" + command.CommandText + "Exception: " + ex3.ToString());
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposing && command != null)
		{
			command.Dispose();
			command = null;
		}
	}
}
