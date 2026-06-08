using System;
using System.Data.SqlClient;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CBD RID: 3261
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPDatabaseSnapshot
	{
		// Token: 0x06008C48 RID: 35912 RVA: 0x003D9A46 File Offset: 0x003D7C46
		internal SPDatabaseSnapshot(string name, SPDatabase parent, string instanceServer, DateTime sqlCreatedTime, int age)
		{
			this.m_Name = name;
			this.m_SqlCreated = sqlCreatedTime;
			this.m_Database = parent;
			this.m_InstanceServer = instanceServer;
			this.m_Age = age;
			this.m_Snapshotter = new SPSqlDatabaseSnapshotter();
		}

		// Token: 0x17002A14 RID: 10772
		// (get) Token: 0x06008C49 RID: 35913 RVA: 0x003D9A7E File Offset: 0x003D7C7E
		public string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x17002A15 RID: 10773
		// (get) Token: 0x06008C4A RID: 35914 RVA: 0x003D9A86 File Offset: 0x003D7C86
		public DateTime Created
		{
			get
			{
				return this.m_SqlCreated;
			}
		}

		// Token: 0x17002A16 RID: 10774
		// (get) Token: 0x06008C4B RID: 35915 RVA: 0x003D9A8E File Offset: 0x003D7C8E
		public int Age
		{
			get
			{
				return this.m_Age;
			}
		}

		// Token: 0x17002A17 RID: 10775
		// (get) Token: 0x06008C4C RID: 35916 RVA: 0x003D9A98 File Offset: 0x003D7C98
		public SqlConnectionStringBuilder ConnectionString
		{
			get
			{
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(this.m_Database.DatabaseConnectionString);
				sqlConnectionStringBuilder.InitialCatalog = this.Name;
				if (this.m_Database.FailoverServiceInstance != null && this.m_InstanceServer != null)
				{
					string text;
					string text2;
					SPSqlConnectionString.SplitServerAndInstance(this.m_InstanceServer, out text, out text2);
					sqlConnectionStringBuilder.DataSource = SPSqlConnectionString.GetNormalizedDataSource(text, text2);
				}
				return sqlConnectionStringBuilder;
			}
		}

		// Token: 0x06008C4D RID: 35917 RVA: 0x003D9AFA File Offset: 0x003D7CFA
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public void Delete()
		{
			this.Delete(true);
		}

		// Token: 0x06008C4E RID: 35918 RVA: 0x003D9B03 File Offset: 0x003D7D03
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public void Delete(bool force)
		{
			this.m_Snapshotter.DeleteSnapshot(this, force);
		}

		// Token: 0x06008C4F RID: 35919 RVA: 0x003D9B12 File Offset: 0x003D7D12
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public void Restore()
		{
			this.Restore(false);
		}

		// Token: 0x06008C50 RID: 35920 RVA: 0x003D9B1C File Offset: 0x003D7D1C
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public void Restore(bool force)
		{
			IDatabaseSnapshotRestore databaseSnapshotRestore = this.m_Database as IDatabaseSnapshotRestore;
			SPDatabaseSnapshotRestoreEvent spdatabaseSnapshotRestoreEvent = new SPDatabaseSnapshotRestoreEvent(this);
			if (databaseSnapshotRestore == null && !force)
			{
				throw new NotSupportedException(SPResource.GetString("DatabaseSnapshotRestoreNotSupported", new object[0]));
			}
			if (databaseSnapshotRestore != null)
			{
				try
				{
					databaseSnapshotRestore.OnPreRestore(spdatabaseSnapshotRestoreEvent);
					goto IL_00A7;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(947351398U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to call OnPreRestore for database snapshot on database {0}. The error contained the following message: {1}", new object[]
					{
						this.m_Database.Name,
						ex.Message
					});
					if (!force)
					{
						throw;
					}
					goto IL_00A7;
				}
			}
			ULS.SendTraceTag(947351399U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.High, "Calling Snapshot Restore on database {0} without the database implement IDatabaseSnapshotRestore.", new object[] { this.m_Database.Name });
			IL_00A7:
			this.m_Snapshotter.RestoreSnapshot(this, force);
			if (databaseSnapshotRestore != null)
			{
				databaseSnapshotRestore.OnPostRestore(spdatabaseSnapshotRestoreEvent);
			}
		}

		// Token: 0x17002A18 RID: 10776
		// (get) Token: 0x06008C51 RID: 35921 RVA: 0x003D9BF8 File Offset: 0x003D7DF8
		internal SPDatabase Database
		{
			get
			{
				return this.m_Database;
			}
		}

		// Token: 0x04004E7F RID: 20095
		private string m_Name;

		// Token: 0x04004E80 RID: 20096
		private DateTime m_SqlCreated;

		// Token: 0x04004E81 RID: 20097
		private SPDatabase m_Database;

		// Token: 0x04004E82 RID: 20098
		private string m_InstanceServer;

		// Token: 0x04004E83 RID: 20099
		private int m_Age;

		// Token: 0x04004E84 RID: 20100
		private SPDatabaseSnapshotter m_Snapshotter;
	}
}
