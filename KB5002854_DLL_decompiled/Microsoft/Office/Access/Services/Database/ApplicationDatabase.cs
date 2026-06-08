using System;
using System.IO;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal abstract class ApplicationDatabase : IApplicationDatabase
{
	public static readonly string TraceTableName = "Trace";

	public static readonly string TraceTableSchema = "Access";

	protected DatabaseContext m_databaseContext;

	protected abstract IDatabase Database { get; }

	internal DatabaseContext DatabaseContext => m_databaseContext;

	public abstract ApplicationDatabaseType Type { get; }

	internal ApplicationDatabase(DatabaseContext databaseContext)
	{
		m_databaseContext = databaseContext;
	}

	public void Provision(bool fromPackage)
	{
		ExecuteOperation(delegate
		{
			ProvisionInternal(fromPackage);
		}, "Provision");
	}

	public void Upgrade(Stream stream)
	{
		ExecuteOperation(delegate
		{
			UpgradeInternal(stream);
		}, "Upgrade");
	}

	internal abstract void ProvisionInternal(bool fromPackage);

	protected abstract void ValidateIsUpgradable();

	protected abstract void PostUpgradeActions();

	protected virtual void UpgradeInternal(Stream package)
	{
		ValidateIsUpgradable();
		DacManager dacManager = new DacManager(Database.Configuration);
		dacManager.Upgrade(package);
		PostUpgradeActions();
	}

	protected virtual void ExecuteOperation(Action operation, string operationType)
	{
		ULS.SendTraceTag(7620043u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ApplicationDatabase.{0}: ServerName='{1}'; DatabaseName='{2}'; DatabaseType='{3}'. Start", operationType, Database.ServerName, Database.Name, Type);
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.Database, operationType))
		{
			monitoredScopeToLogResponseData.AppendNote("ServerName", Database.ServerName);
			monitoredScopeToLogResponseData.AppendNote("DatabaseType", Type.ToString());
			monitoredScopeToLogResponseData.AppendNote("SiteId", DatabaseContext.SiteId.ToString());
			monitoredScopeToLogResponseData.AppendNote("AppInstanceId", DatabaseContext.AppInstanceId.ToString());
			monitoredScopeToLogResponseData.AppendNote("SiteSubscriptionId", DatabaseContext.SiteSubscriptionId.ToString());
			monitoredScopeToLogResponseData.UsageData.DatabaseName = Database.Name;
			try
			{
				operation();
			}
			catch (Exception ex)
			{
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
				ULS.SendTraceTag(7620044u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "ApplicationDatabase.{0}: ServerName='{1}'; DatabaseName='{2}'; DatabaseType='{3}'. Failed with exception: {4}", operationType, Database.ServerName, Database.Name, Type, ex);
				throw;
			}
		}
		ULS.SendTraceTag(7620045u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "ApplicationDatabase.{0}: ServerName='{1}'; DatabaseName='{2}'; DatabaseType='{3}'. End", operationType, Database.ServerName, Database.Name, Type);
	}
}
