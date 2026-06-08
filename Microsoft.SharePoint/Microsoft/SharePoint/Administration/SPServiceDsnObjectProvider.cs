using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009C9 RID: 2505
	[Guid("139bdf8c-da0b-4e2e-9e75-c930d2dcd000")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPServiceDsnObjectProvider : SPPersistedObject
	{
		// Token: 0x17001D5C RID: 7516
		// (get) Token: 0x060067A2 RID: 26530 RVA: 0x0030E181 File Offset: 0x0030C381
		// (set) Token: 0x060067A3 RID: 26531 RVA: 0x0030E189 File Offset: 0x0030C389
		private SqlConnectionStringBuilder ConnectionString
		{
			get
			{
				return this.m_connectionString;
			}
			set
			{
				this.m_connectionString = value;
			}
		}

		// Token: 0x17001D5D RID: 7517
		// (get) Token: 0x060067A4 RID: 26532 RVA: 0x0030E194 File Offset: 0x0030C394
		private SPConfigurationDatabase AlternativeConfigurationDatabase
		{
			get
			{
				if (this.m_cdb == null)
				{
					SPConfigurationDatabase spconfigurationDatabase = new SPConfigurationDatabase();
					spconfigurationDatabase.Initialize(this.ConnectionString, false, false, false);
					this.m_cdb = spconfigurationDatabase;
				}
				return this.m_cdb;
			}
		}

		// Token: 0x060067A5 RID: 26533 RVA: 0x0030E1D1 File Offset: 0x0030C3D1
		public SPServiceDsnObjectProvider()
		{
		}

		// Token: 0x060067A6 RID: 26534 RVA: 0x0030E1D9 File Offset: 0x0030C3D9
		public SPServiceDsnObjectProvider(string name, SPFarm farm)
			: base(name.ToLower(CultureInfo.CurrentCulture), farm, Guid.NewGuid())
		{
		}

		// Token: 0x060067A7 RID: 26535 RVA: 0x0030E1F4 File Offset: 0x0030C3F4
		public static void SetAlternativeServiceDsnObjectProvider(SPFarm farm, string connectionString)
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
			new SPServiceDsnObjectProvider(sqlConnectionStringBuilder.DataSource, farm)
			{
				ConnectionString = sqlConnectionStringBuilder
			}.Update();
		}

		// Token: 0x060067A8 RID: 26536 RVA: 0x0030E224 File Offset: 0x0030C424
		public object GetObject(Guid id)
		{
			SPPersistedObject sppersistedObject = null;
			if (this.AlternativeConfigurationDatabase != null)
			{
				sppersistedObject = this.AlternativeConfigurationDatabase.GetObject(id);
				if (sppersistedObject != null && sppersistedObject is SPContentDatabase)
				{
					SPContentDatabase spcontentDatabase = (SPContentDatabase)sppersistedObject;
					if (spcontentDatabase.IsSqlAzure)
					{
						if (SPFarm.Local != null && SPFarm.Local.HasFarmLevelAzureCredentials)
						{
							ULS.SendTraceTag(7637059U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Try to obtain connection string for Azure database ['{0}'] from local farm instead of the alternate object provider.", new object[] { spcontentDatabase.Name });
							SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
							sqlConnectionStringBuilder.DataSource = SPSqlConnectionString.GetNormalizedDataSource(spcontentDatabase.Server, spcontentDatabase.ServiceInstance.Name);
							sqlConnectionStringBuilder.InitialCatalog = spcontentDatabase.Name;
							sqlConnectionStringBuilder.Enlist = false;
							SPDatabaseService spdatabaseService = spcontentDatabase.ServiceInstance.Service as SPDatabaseService;
							sqlConnectionStringBuilder.ConnectTimeout = spdatabaseService.ConnectionTimeout;
							sqlConnectionStringBuilder.Pooling = spdatabaseService.UsePooling;
							sqlConnectionStringBuilder.MaxPoolSize = spdatabaseService.MaximumPoolSize;
							sqlConnectionStringBuilder.MinPoolSize = spdatabaseService.MinimumPoolSize;
							sqlConnectionStringBuilder.PacketSize = spdatabaseService.PacketSize;
							sqlConnectionStringBuilder.NetworkLibrary = "dbmssocn";
							if (spcontentDatabase.ShouldUseDboAccount)
							{
								sqlConnectionStringBuilder.UserID = SPFarm.Local.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Username;
								sqlConnectionStringBuilder.Password = SPFarm.Local.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Password;
							}
							else
							{
								sqlConnectionStringBuilder.UserID = SPFarm.Local.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Username;
								sqlConnectionStringBuilder.Password = SPFarm.Local.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Password;
							}
							string text = string.Format(CultureInfo.InvariantCulture, "SharePoint[{0}][{1}][{2}]", new object[]
							{
								Process.GetCurrentProcess().ProcessName,
								AppDomain.CurrentDomain.Id,
								sqlConnectionStringBuilder.InitialCatalog
							});
							if (text.Length > 128)
							{
								text = text.Substring(0, 128);
							}
							sqlConnectionStringBuilder.ApplicationName = text;
							spcontentDatabase.ConnectionString = new SafeSqlConnectionStringBuilder(sqlConnectionStringBuilder, false);
							ULS.SendTraceTag(7637060U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "['{0}'] has been updated with new connection string.", new object[] { spcontentDatabase.Name });
						}
						else
						{
							ULS.SendTraceTag(7637061U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "No AzureDBCredSettings found on the local farm. ['{0}'] cannot be fixed.", new object[] { spcontentDatabase.Name });
						}
					}
				}
			}
			return sppersistedObject;
		}

		// Token: 0x060067A9 RID: 26537 RVA: 0x0030E494 File Offset: 0x0030C694
		public static SPContentDatabase GetContentDatabase(Guid id)
		{
			SPFarm local = SPFarm.Local;
			SPContentDatabase spcontentDatabase = (SPContentDatabase)local.GetObject(id);
			if (spcontentDatabase == null && SPServiceDsnObjectProvider.AlternativeObjectProvider != null)
			{
				spcontentDatabase = (SPContentDatabase)SPServiceDsnObjectProvider.AlternativeObjectProvider.GetObject(id);
			}
			return spcontentDatabase;
		}

		// Token: 0x17001D5E RID: 7518
		// (get) Token: 0x060067AA RID: 26538 RVA: 0x0030E4DC File Offset: 0x0030C6DC
		private static SPServiceDsnObjectProvider AlternativeObjectProvider
		{
			get
			{
				if (SPServiceDsnObjectProvider.g_AlternativeObjectProvider == null)
				{
					SPFarm local = SPFarm.Local;
					SPServiceDsnObjectProviderCollection spserviceDsnObjectProviderCollection = new SPServiceDsnObjectProviderCollection(local);
					int num = 0;
					if (spserviceDsnObjectProviderCollection != null)
					{
						foreach (SPServiceDsnObjectProvider spserviceDsnObjectProvider in spserviceDsnObjectProviderCollection)
						{
							if (num == 0)
							{
								SPServiceDsnObjectProvider.g_AlternativeObjectProvider = spserviceDsnObjectProvider;
							}
							num++;
						}
					}
					ULS.SendTraceTag(5838916U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Initializing AlternativeObjectProvider. Found [{0}] instances in local Farm.", new object[] { num });
				}
				return SPServiceDsnObjectProvider.g_AlternativeObjectProvider;
			}
		}

		// Token: 0x04003DA0 RID: 15776
		[Persisted]
		private SqlConnectionStringBuilder m_connectionString;

		// Token: 0x04003DA1 RID: 15777
		private SPConfigurationDatabase m_cdb;

		// Token: 0x04003DA2 RID: 15778
		private static SPServiceDsnObjectProvider g_AlternativeObjectProvider;
	}
}
