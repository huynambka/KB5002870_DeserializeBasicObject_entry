using System;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDatabaseSnapshot
{
	private string m_Name;

	private DateTime m_SqlCreated;

	private SPDatabase m_Database;

	private string m_InstanceServer;

	private int m_Age;

	private SPDatabaseSnapshotter m_Snapshotter;

	public string Name => m_Name;

	public DateTime Created => m_SqlCreated;

	public int Age => m_Age;

	public SqlConnectionStringBuilder ConnectionString
	{
		get
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(m_Database.DatabaseConnectionString);
			sqlConnectionStringBuilder.InitialCatalog = Name;
			if (m_Database.FailoverServiceInstance != null && m_InstanceServer != null)
			{
				SPSqlConnectionString.SplitServerAndInstance(m_InstanceServer, out var server, out var instance);
				sqlConnectionStringBuilder.DataSource = SPSqlConnectionString.GetNormalizedDataSource(server, instance);
			}
			return sqlConnectionStringBuilder;
		}
	}

	internal SPDatabase Database => m_Database;

	internal SPDatabaseSnapshot(string name, SPDatabase parent, string instanceServer, DateTime sqlCreatedTime, int age)
	{
		m_Name = name;
		m_SqlCreated = sqlCreatedTime;
		m_Database = parent;
		m_InstanceServer = instanceServer;
		m_Age = age;
		m_Snapshotter = new SPSqlDatabaseSnapshotter();
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public void Delete()
	{
		Delete(force: true);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public void Delete(bool force)
	{
		m_Snapshotter.DeleteSnapshot(this, force);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public void Restore()
	{
		Restore(force: false);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public void Restore(bool force)
	{
		IDatabaseSnapshotRestore databaseSnapshotRestore = m_Database as IDatabaseSnapshotRestore;
		SPDatabaseSnapshotRestoreEvent args = new SPDatabaseSnapshotRestoreEvent(this);
		if (databaseSnapshotRestore == null && !force)
		{
			throw new NotSupportedException(SPResource.GetString("DatabaseSnapshotRestoreNotSupported"));
		}
		if (databaseSnapshotRestore != null)
		{
			try
			{
				databaseSnapshotRestore.OnPreRestore(args);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(947351398u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to call OnPreRestore for database snapshot on database {0}. The error contained the following message: {1}", m_Database.Name, ex.Message);
				if (!force)
				{
					throw;
				}
			}
		}
		else
		{
			ULS.SendTraceTag(947351399u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.High, "Calling Snapshot Restore on database {0} without the database implement IDatabaseSnapshotRestore.", m_Database.Name);
		}
		m_Snapshotter.RestoreSnapshot(this, force);
		databaseSnapshotRestore?.OnPostRestore(args);
	}
}
