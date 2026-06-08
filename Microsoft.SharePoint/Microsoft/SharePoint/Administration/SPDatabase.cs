using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using Microsoft.Office.Server.Data.Sql;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.Sql;
using Microsoft.SharePoint.Utilities.Win32;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007AB RID: 1963
	[Guid("C1C16DA1-E487-439b-AE76-A38F61B66793")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPDatabase : SPPersistedUpgradableObject, IBackupRestore, ISupportSnapshotUpgrade
	{
		// Token: 0x170014F3 RID: 5363
		// (get) Token: 0x06004C33 RID: 19507 RVA: 0x0024F900 File Offset: 0x0024DB00
		// (set) Token: 0x06004C34 RID: 19508 RVA: 0x0024F95F File Offset: 0x0024DB5F
		private bool UpgradeInThisProcess
		{
			get
			{
				if (this.m_upgradeInThisProcess != null)
				{
					return this.m_upgradeInThisProcess.Value;
				}
				bool flag;
				if (SPDatabase.s_contentDbsUpgrading.TryGetValue(base.Id, out flag))
				{
					this.m_upgradeInThisProcess = new bool?(flag);
				}
				else
				{
					this.m_upgradeInThisProcess = new bool?(false);
				}
				return this.m_upgradeInThisProcess.Value;
			}
			set
			{
				SPDatabase.s_contentDbsUpgrading[base.Id] = value;
				this.m_upgradeInThisProcess = new bool?(value);
			}
		}

		// Token: 0x170014F4 RID: 5364
		// (get) Token: 0x06004C35 RID: 19509 RVA: 0x0024F97E File Offset: 0x0024DB7E
		// (set) Token: 0x06004C36 RID: 19510 RVA: 0x0024F986 File Offset: 0x0024DB86
		bool ISupportSnapshotUpgrade.SupportsSnapshotUpgrade
		{
			get
			{
				return this.m_supportsSnapshotUpgrade;
			}
			set
			{
				this.m_supportsSnapshotUpgrade = value;
			}
		}

		// Token: 0x170014F5 RID: 5365
		// (get) Token: 0x06004C37 RID: 19511 RVA: 0x0024F98F File Offset: 0x0024DB8F
		internal string UpgradeSnapshotName
		{
			get
			{
				return this.m_upgradeSnapshotName;
			}
		}

		// Token: 0x06004C38 RID: 19512 RVA: 0x0024F998 File Offset: 0x0024DB98
		void ISupportSnapshotUpgrade.CreateUpgradeSnapshot()
		{
			this.UpgradeInThisProcess = true;
			if (string.IsNullOrEmpty(this.UpgradeSnapshotName) && this.Snapshots.IsSnapshotSupported)
			{
				SPDatabaseSnapshot spdatabaseSnapshot = this.Snapshots.CreateSnapshot();
				this.m_upgradeSnapshotName = spdatabaseSnapshot.Name;
				this.InvalidateConnectionString();
				this.Update();
			}
		}

		// Token: 0x06004C39 RID: 19513 RVA: 0x0024F9EC File Offset: 0x0024DBEC
		void ISupportSnapshotUpgrade.DrainConnections()
		{
			if (this.IsSqlAzure)
			{
				throw new NotSupportedException();
			}
			try
			{
				SqlSession masterSession = this.ServiceInstance.GetMasterSession(true);
				using (SqlCommand sqlCommand = new SqlCommand(string.Format(CultureInfo.InvariantCulture, "alter database {0} set read_only, single_user with rollback immediate\r\n                            waitfor delay '00:00:20'\r\n                            alter database {0} set read_write, multi_user with rollback immediate", new object[] { SqlSession.QuoteIdentifier(this.Name) })))
				{
					sqlCommand.CommandTimeout = 0;
					sqlCommand.CommandType = CommandType.Text;
					masterSession.ExecuteNonQuery(sqlCommand);
				}
				this.InvalidateConnectionString();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1442443U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to drain all existing connections to the database, {0}. The error contained the following message: {1}", new object[] { this.Name, ex.Message });
				throw;
			}
		}

		// Token: 0x06004C3A RID: 19514 RVA: 0x0024FABC File Offset: 0x0024DCBC
		void ISupportSnapshotUpgrade.CreateUpgradeSnapshotAndDrainConnections()
		{
			((ISupportSnapshotUpgrade)this).CreateUpgradeSnapshot();
			((ISupportSnapshotUpgrade)this).DrainConnections();
		}

		// Token: 0x06004C3B RID: 19515 RVA: 0x0024FACC File Offset: 0x0024DCCC
		void ISupportSnapshotUpgrade.RevertFromUpgradeSnapshot()
		{
			if (!string.IsNullOrEmpty(this.UpgradeSnapshotName))
			{
				SPDatabaseSnapshot spdatabaseSnapshot = this.Snapshots[this.UpgradeSnapshotName];
				if (spdatabaseSnapshot != null)
				{
					spdatabaseSnapshot.Restore(true);
				}
				this.m_upgradeSnapshotName = string.Empty;
				this.InvalidateConnectionString();
				this.Update();
			}
		}

		// Token: 0x06004C3C RID: 19516 RVA: 0x0024FB1C File Offset: 0x0024DD1C
		void ISupportSnapshotUpgrade.DeleteUpgradeSnapshot()
		{
			if (!string.IsNullOrEmpty(this.UpgradeSnapshotName))
			{
				SPDatabaseSnapshot spdatabaseSnapshot = this.Snapshots[this.UpgradeSnapshotName];
				if (spdatabaseSnapshot != null)
				{
					try
					{
						spdatabaseSnapshot.Delete(false);
					}
					catch (SqlException ex)
					{
						ULS.SendTraceTag(1442444U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "A SqlException was thrown while deleting database snapshot with error message %s.", new object[] { ex.Message });
					}
					catch (SPException ex2)
					{
						ULS.SendTraceTag(1442445U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An SPException was thrown while deleting database snapshot with error message %s.", new object[] { ex2.Message });
					}
				}
				this.m_upgradeSnapshotName = string.Empty;
				this.InvalidateConnectionString();
				this.Update();
			}
		}

		// Token: 0x170014F6 RID: 5366
		// (get) Token: 0x06004C3D RID: 19517 RVA: 0x0024FBE4 File Offset: 0x0024DDE4
		public string NormalizedDataSource
		{
			get
			{
				return this.ServiceInstance.NormalizedDataSource;
			}
		}

		// Token: 0x170014F7 RID: 5367
		// (get) Token: 0x06004C3E RID: 19518 RVA: 0x0024FBF1 File Offset: 0x0024DDF1
		// (set) Token: 0x06004C3F RID: 19519 RVA: 0x0024FC02 File Offset: 0x0024DE02
		public ISPDatabaseServiceInstanceProvider ServiceInstanceProvider
		{
			get
			{
				return this.m_customServiceInstanceProvider ?? new SPDatabase.DefaultSPDatabaseServiceInstanceProvider();
			}
			set
			{
				this.m_customServiceInstanceProvider = value;
			}
		}

		// Token: 0x170014F8 RID: 5368
		// (get) Token: 0x06004C40 RID: 19520 RVA: 0x0024FC0C File Offset: 0x0024DE0C
		public SPServer Server
		{
			get
			{
				if (this.ServiceInstance == null)
				{
					ULS.SendTraceTag(8246465U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPDatabase: ServiceInstance is null. Call stack: {0}.", new object[] { Environment.StackTrace });
				}
				return this.ServiceInstance.Server;
			}
		}

		// Token: 0x170014F9 RID: 5369
		// (get) Token: 0x06004C41 RID: 19521 RVA: 0x0024FC58 File Offset: 0x0024DE58
		public SPDatabaseServiceInstance ServiceInstance
		{
			get
			{
				return this.GetServiceInstancePair().ServiceInstance;
			}
		}

		// Token: 0x170014FA RID: 5370
		// (get) Token: 0x06004C42 RID: 19522 RVA: 0x0024FC65 File Offset: 0x0024DE65
		public SPServer FailoverServer
		{
			get
			{
				if (this.FailoverServiceInstance == null)
				{
					return null;
				}
				return this.FailoverServiceInstance.Server;
			}
		}

		// Token: 0x170014FB RID: 5371
		// (get) Token: 0x06004C43 RID: 19523 RVA: 0x0024FC82 File Offset: 0x0024DE82
		// (set) Token: 0x06004C44 RID: 19524 RVA: 0x0024FC90 File Offset: 0x0024DE90
		public virtual SPDatabaseServiceInstance FailoverServiceInstance
		{
			get
			{
				return this.GetServiceInstancePair().FailoverServiceInstance;
			}
			set
			{
				if (value == null)
				{
					this.m_FailoverServiceInstance = null;
					if (!SPKillSwitch.IsActivated(SPDatabase.s_SPEED_Database_traceConnectionStringOnServerChangeKillSwitch, "2016/06/06", "traceConnectionStringOnServerChange"))
					{
						try
						{
							ULS.SendTraceTag(19198082U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabase.FailoverServiceInstance: Setting failover for {0} [{1}] to null.", new object[]
							{
								this.ToString(),
								base.Id
							});
							this.GenerateConnectionStringFromComponents(false, false);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(19198083U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPDatabase.FailoverServiceInstance: Encountered exception when logging after setting failover for {0} [{1}] to null: {2}", new object[]
							{
								this.ToString(),
								base.Id,
								ex
							});
						}
					}
					return;
				}
				SPServer server = value.Server;
				if (server == null)
				{
					ULS.SendTraceTag(1768454767U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "{0}", new object[] { "The database services parent SPServer is null" });
					throw new InvalidOperationException(SPResource.GetString("NullServerErrorMessage", new object[0]));
				}
				base.Farm.Servers.Ensure(server);
				server.ServiceInstances.Ensure(value);
				if (value.Id == this.ServiceInstance.Id)
				{
					throw new SPException(SPResource.GetString("InvalidFailoverServer", new object[0]));
				}
				this.m_FailoverServiceInstance = value;
				if (!SPKillSwitch.IsActivated(SPDatabase.s_SPEED_Database_traceConnectionStringOnServerChangeKillSwitch, "2016/06/06", "traceConnectionStringOnServerChange"))
				{
					try
					{
						ULS.SendTraceTag(19198084U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SPDatabase.FailoverServiceInstance: Setting failover for {0} [{1}] to {2} [{3}].", new object[]
						{
							this.ToString(),
							base.Id,
							server,
							server.Id
						});
						this.GenerateConnectionStringFromComponents(false, false);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(19198085U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPDatabase.FailoverServiceInstance: Encountered exception when logging after setting failover for {0} [{1}]: {2}", new object[]
						{
							this.ToString(),
							base.Id,
							ex2
						});
					}
				}
			}
		}

		// Token: 0x06004C45 RID: 19525 RVA: 0x0024FEBC File Offset: 0x0024E0BC
		private SPDatabaseServiceInstancePair GetServiceInstancePair()
		{
			return this.ServiceInstanceProvider.GetServiceInstances(this.Name, (SPDatabaseServiceInstance)base.Parent, this.GetPersistedFailoverServiceInstance());
		}

		// Token: 0x06004C46 RID: 19526 RVA: 0x0024FEE0 File Offset: 0x0024E0E0
		private SPDatabaseServiceInstance GetPersistedFailoverServiceInstance()
		{
			SPDatabaseServiceInstance spdatabaseServiceInstance = (SPDatabaseServiceInstance)base.Parent;
			if (this.m_FailoverServiceInstance != null && this.m_FailoverServiceInstance.Server.IsSqlAzure != spdatabaseServiceInstance.Server.IsSqlAzure)
			{
				ULS.SendTraceTag(22889990U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "The current FailoverServiceInstance {0} IsSqlAzure: {1} And new Parent {2} IsSqlAzure: {3}. We are going to remove the failoverService instance", new object[]
				{
					this.m_FailoverServiceInstance.Server.Name,
					this.m_FailoverServiceInstance.Server.IsSqlAzure,
					spdatabaseServiceInstance.Server.Name,
					spdatabaseServiceInstance.Server.IsSqlAzure
				});
				return null;
			}
			return this.m_FailoverServiceInstance;
		}

		// Token: 0x170014FC RID: 5372
		// (get) Token: 0x06004C47 RID: 19527 RVA: 0x0024FF99 File Offset: 0x0024E199
		public string DatabaseConnectionString
		{
			get
			{
				return this.ConnectionString.ToString();
			}
		}

		// Token: 0x170014FD RID: 5373
		// (get) Token: 0x06004C48 RID: 19528 RVA: 0x0024FFA8 File Offset: 0x0024E1A8
		public string LegacyDatabaseConnectionString
		{
			get
			{
				string text = new SPSqlConnectionString(this.DatabaseConnectionString);
				ULS.SendTraceTag(1681091433U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "DatabaseConnectionString acquired.  {0}", new object[] { SqlSession.GetConnectionStringForLogging(text) }) });
				return text;
			}
		}

		// Token: 0x170014FE RID: 5374
		// (get) Token: 0x06004C49 RID: 19529 RVA: 0x00250008 File Offset: 0x0024E208
		// (set) Token: 0x06004C4A RID: 19530 RVA: 0x00250030 File Offset: 0x0024E230
		private SafeSqlConnectionStringBuilder NonSnapshotConnectionString
		{
			get
			{
				SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder = this.m_nonSnapshotConnectionString;
				if (safeSqlConnectionStringBuilder == null)
				{
					safeSqlConnectionStringBuilder = (this.m_nonSnapshotConnectionString = this.GenerateConnectionStringFromComponents(false, false));
				}
				return safeSqlConnectionStringBuilder;
			}
			set
			{
				this.m_nonSnapshotConnectionString = value;
			}
		}

		// Token: 0x170014FF RID: 5375
		// (get) Token: 0x06004C4B RID: 19531 RVA: 0x0025003C File Offset: 0x0024E23C
		private SafeSqlConnectionStringBuilder UpgradeSnapshotConnectionString
		{
			get
			{
				SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder = this.m_upgSnapshotConnectionString;
				if (safeSqlConnectionStringBuilder == null)
				{
					safeSqlConnectionStringBuilder = (this.m_upgSnapshotConnectionString = this.GenerateConnectionStringFromComponents(true, false));
				}
				return safeSqlConnectionStringBuilder;
			}
		}

		// Token: 0x17001500 RID: 5376
		// (get) Token: 0x06004C4C RID: 19532 RVA: 0x00250064 File Offset: 0x0024E264
		private SafeSqlConnectionStringBuilder ReadOnlyIntentConnectionString
		{
			get
			{
				SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder = this.m_readOnlyIntentConnectionString;
				if (safeSqlConnectionStringBuilder == null)
				{
					safeSqlConnectionStringBuilder = (this.m_readOnlyIntentConnectionString = this.GenerateConnectionStringFromComponents(false, true));
				}
				return safeSqlConnectionStringBuilder;
			}
		}

		// Token: 0x17001501 RID: 5377
		// (get) Token: 0x06004C4D RID: 19533 RVA: 0x0025008C File Offset: 0x0024E28C
		// (set) Token: 0x06004C4E RID: 19534 RVA: 0x002500B2 File Offset: 0x0024E2B2
		internal SafeSqlConnectionStringBuilder ConnectionString
		{
			get
			{
				SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder;
				if (this.ConnectToUpgradeSnapshot)
				{
					safeSqlConnectionStringBuilder = this.UpgradeSnapshotConnectionString;
				}
				else
				{
					safeSqlConnectionStringBuilder = this.NonSnapshotConnectionString;
				}
				return safeSqlConnectionStringBuilder;
			}
			set
			{
				this.NonSnapshotConnectionString = value;
				this.InvalidateSqlSession();
			}
		}

		// Token: 0x06004C4F RID: 19535 RVA: 0x002500C4 File Offset: 0x0024E2C4
		internal void UpdateDataSource(string dataSource)
		{
			int num = dataSource.IndexOf(',');
			string text;
			if (num < 0)
			{
				ULS.SendTraceTag(17052876U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "No port in DataSource {0}. Should be fine", new object[] { dataSource });
				text = dataSource;
			}
			else
			{
				text = dataSource.Substring(0, num);
				ULS.SendTraceTag(17052877U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found port character in {0}. Using {1} instead", new object[] { dataSource, text });
			}
			this.ChangeDatabaseInstance(text);
			if (num < 0)
			{
				ULS.SendTraceTag(17052878U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Standard DataSource format {0} processed. No additional work needed", new object[] { dataSource });
				return;
			}
			if (this.m_nonSnapshotConnectionString != null)
			{
				string text2 = this.m_nonSnapshotConnectionString.ToString();
				this.m_nonSnapshotConnectionString.DataSource = dataSource;
				ULS.SendTraceTag(17052879U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Updating NonSnapshotConnectionString from {0} to {1}", new object[]
				{
					text2,
					this.m_nonSnapshotConnectionString.ToString()
				});
			}
			if (this.m_upgSnapshotConnectionString != null)
			{
				string text2 = this.m_upgSnapshotConnectionString.ToString();
				this.m_upgSnapshotConnectionString.DataSource = dataSource;
				ULS.SendTraceTag(17052880U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Updating UpgradeSnapshotConnectionString from {0} to {1}", new object[]
				{
					text2,
					this.m_upgSnapshotConnectionString.ToString()
				});
			}
			this.InvalidateSqlSession();
		}

		// Token: 0x06004C50 RID: 19536 RVA: 0x00250218 File Offset: 0x0024E418
		private SafeSqlConnectionStringBuilder GenerateConnectionStringFromComponents(bool upgradeSnapshotConnection, bool readOnlyIntent)
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
			sqlConnectionStringBuilder.DataSource = SPSqlConnectionString.GetNormalizedDataSource(this.Server.Name, this.ServiceInstance.Name);
			if (this.FailoverServiceInstance != null)
			{
				sqlConnectionStringBuilder.FailoverPartner = SPSqlConnectionString.GetNormalizedDataSource(this.FailoverServer.Name, this.FailoverServiceInstance.Name);
			}
			if (upgradeSnapshotConnection)
			{
				sqlConnectionStringBuilder.InitialCatalog = this.UpgradeSnapshotName;
			}
			else
			{
				sqlConnectionStringBuilder.InitialCatalog = this.Name;
			}
			sqlConnectionStringBuilder.Enlist = false;
			SPDatabaseService spdatabaseService = this.ServiceInstance.Service as SPDatabaseService;
			sqlConnectionStringBuilder.ConnectTimeout = spdatabaseService.ConnectionTimeout;
			sqlConnectionStringBuilder.Pooling = spdatabaseService.UsePooling;
			sqlConnectionStringBuilder.MaxPoolSize = spdatabaseService.MaximumPoolSize;
			sqlConnectionStringBuilder.MinPoolSize = spdatabaseService.MinimumPoolSize;
			sqlConnectionStringBuilder.PacketSize = spdatabaseService.PacketSize;
			if (string.IsNullOrEmpty(this.Username))
			{
				sqlConnectionStringBuilder.IntegratedSecurity = true;
			}
			else
			{
				sqlConnectionStringBuilder.IntegratedSecurity = false;
				sqlConnectionStringBuilder.UserID = this.UserNameForConnection;
				if (string.IsNullOrEmpty(this.PasswordForConnection))
				{
					throw new InvalidOperationException("Empty password should not be used in SQL Authentication connection.");
				}
				sqlConnectionStringBuilder.Password = this.PasswordForConnection;
			}
			if (this.MultiSubnetFailover)
			{
				sqlConnectionStringBuilder.MultiSubnetFailover = true;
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
			string text2 = "14790f28-8ffe-47a3-8693-e1685fb6a865";
			try
			{
				if (SPThreadContext.Items[text2] == null)
				{
					SPThreadContext.Items[text2] = text2;
					SPDatabase spdatabase = this;
					if (!(this is SPConfigurationDatabase) && base.Farm != null && base.Farm.ConfigurationDatabase != null)
					{
						spdatabase = base.Farm.ConfigurationDatabase.GetObject(base.Id, true, true, false) as SPDatabase;
					}
					bool flag = false;
					if (spdatabase != null && !object.ReferenceEquals(spdatabase, this))
					{
						flag = true;
					}
					ULS.SendTraceTag(9201692U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Generated {0} connection string for {1}[{2}][{3}] with persisted object version [{4}]: Datasource = [{5}], FailoverPartner = [{6}]", new object[]
					{
						upgradeSnapshotConnection ? "upgrade snapshot" : "nonsnapshot",
						flag ? "potentially stale " : " ",
						this.ToString(),
						base.Id,
						base.Version,
						sqlConnectionStringBuilder.DataSource,
						sqlConnectionStringBuilder.FailoverPartner
					});
				}
			}
			catch
			{
			}
			finally
			{
				SPThreadContext.Items[text2] = null;
			}
			return new SafeSqlConnectionStringBuilder(sqlConnectionStringBuilder, false);
		}

		// Token: 0x17001502 RID: 5378
		// (get) Token: 0x06004C51 RID: 19537 RVA: 0x00250564 File Offset: 0x0024E764
		internal virtual bool ShouldUseDboAccount
		{
			get
			{
				if (!SPKillSwitch.IsActivated(new Guid("2d642334-6979-43ce-90ab-572e204c23ab"), "11/10/2017", "ShouldUseDboAccount for non-content dbs"))
				{
					if (SPDatabase.m_ShouldUseDboAccountForAzure == null)
					{
						bool keyExists = false;
						Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
						{
							try
							{
								using (Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEFarmCredentials, true))
								{
									keyExists = true;
								}
							}
							catch (SecurityException)
							{
							}
						});
						ULS.SendTraceTag(25448483U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "SPDatabase.ShouldUseDboAccount(): return {0}", new object[] { keyExists.ToString(CultureInfo.InvariantCulture) });
						SPDatabase.m_ShouldUseDboAccountForAzure = new bool?(keyExists);
					}
					return SPDatabase.m_ShouldUseDboAccountForAzure.Value;
				}
				return true;
			}
		}

		// Token: 0x17001503 RID: 5379
		// (get) Token: 0x06004C52 RID: 19538 RVA: 0x00250604 File Offset: 0x0024E804
		internal SqlSession AdminSqlSession
		{
			get
			{
				if (!SPKillSwitch.IsActivated(new Guid("258e479d-a5f2-47ea-95ad-e282866c9a47"), "11/28/2016", "Force Master access is done by server admin account") && this.ServiceInstance.SecureDBCredential != null && this.ServiceInstance.SecureDBCredential.Username != null)
				{
					return new SqlSession(new SafeSqlConnectionStringBuilder(this.DatabaseConnectionString)
					{
						UserID = this.ServiceInstance.SecureDBCredential.Username,
						Password = this.ServiceInstance.SecureDBCredential.Password,
						IntegratedSecurity = false
					}.ToString(), null);
				}
				return this.SqlSession;
			}
		}

		// Token: 0x17001504 RID: 5380
		// (get) Token: 0x06004C53 RID: 19539 RVA: 0x002506A8 File Offset: 0x0024E8A8
		internal SqlSession ReadOnlyIntentSqlSession
		{
			get
			{
				SqlSession sqlSession = this.m_readOnlyIntentSqlSession;
				if (sqlSession == null)
				{
					sqlSession = (this.m_readOnlyIntentSqlSession = this.CreateSqlSessionForPartitionKey(this.PartitionKey, false, true));
				}
				if (SPHttpThrottleSettings.IsKnownBackgroundProcess && this.UpdateUtilization(sqlSession) >= SPDatabase.ThrottlingThreshold)
				{
					throw new TimeoutException();
				}
				return sqlSession;
			}
		}

		// Token: 0x17001505 RID: 5381
		// (get) Token: 0x06004C54 RID: 19540 RVA: 0x002506F4 File Offset: 0x0024E8F4
		private string UserNameForConnection
		{
			get
			{
				if (this.ShouldUseDboAccount)
				{
					if (this.ShouldUseFarmLevelCredential)
					{
						if (this.m_AzureDBProvUsername != null)
						{
							return this.m_AzureDBProvUsername;
						}
						return base.Farm.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Username;
					}
					else
					{
						if (this.m_dboCredentialSettings != null)
						{
							return this.m_dboCredentialSettings.Username;
						}
						return null;
					}
				}
				else
				{
					if (this.ShouldUseFarmLevelCredential)
					{
						return base.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Username;
					}
					if (this.m_dbaccessCredentialSettings != null)
					{
						return this.m_dbaccessCredentialSettings.Username;
					}
					return null;
				}
			}
		}

		// Token: 0x17001506 RID: 5382
		// (get) Token: 0x06004C55 RID: 19541 RVA: 0x0025078C File Offset: 0x0024E98C
		private string PasswordForConnection
		{
			get
			{
				if (this.ShouldUseDboAccount)
				{
					if (this.ShouldUseFarmLevelCredential)
					{
						if (this.m_AzureDBProvPassword != null)
						{
							return this.m_AzureDBProvPassword;
						}
						return base.Farm.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Password;
					}
					else
					{
						if (this.m_dboCredentialSettings != null)
						{
							return this.m_dboCredentialSettings.Password;
						}
						return null;
					}
				}
				else
				{
					if (this.ShouldUseFarmLevelCredential)
					{
						return base.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Password;
					}
					if (this.m_dbaccessCredentialSettings != null)
					{
						return this.m_dbaccessCredentialSettings.Password;
					}
					return null;
				}
			}
		}

		// Token: 0x17001507 RID: 5383
		// (get) Token: 0x06004C56 RID: 19542 RVA: 0x00250823 File Offset: 0x0024EA23
		// (set) Token: 0x06004C57 RID: 19543 RVA: 0x0025082B File Offset: 0x0024EA2B
		public string Username
		{
			get
			{
				return this.UserNameForConnection;
			}
			set
			{
				if (this.ShouldUseFarmLevelCredential)
				{
					this.m_AzureDBProvUsername = value;
					return;
				}
				this.DboSecureDBCredential.Username = value;
			}
		}

		// Token: 0x17001508 RID: 5384
		// (get) Token: 0x06004C58 RID: 19544 RVA: 0x00250849 File Offset: 0x0024EA49
		// (set) Token: 0x06004C59 RID: 19545 RVA: 0x00250851 File Offset: 0x0024EA51
		public string Password
		{
			get
			{
				return this.PasswordForConnection;
			}
			set
			{
				if (this.ShouldUseFarmLevelCredential)
				{
					this.m_AzureDBProvPassword = value;
					return;
				}
				this.DboSecureDBCredential.Password = value;
			}
		}

		// Token: 0x17001509 RID: 5385
		// (get) Token: 0x06004C5A RID: 19546 RVA: 0x0025086F File Offset: 0x0024EA6F
		public string DBAccessUsername
		{
			get
			{
				if (this.ShouldUseFarmLevelCredential)
				{
					return base.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Username;
				}
				if (this.m_dbaccessCredentialSettings != null)
				{
					return this.m_dbaccessCredentialSettings.Username;
				}
				return null;
			}
		}

		// Token: 0x1700150A RID: 5386
		// (get) Token: 0x06004C5B RID: 19547 RVA: 0x002508AA File Offset: 0x0024EAAA
		public string DBAccessPassword
		{
			get
			{
				if (this.ShouldUseFarmLevelCredential)
				{
					return base.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Password;
				}
				if (this.m_dbaccessCredentialSettings != null)
				{
					return this.m_dbaccessCredentialSettings.Password;
				}
				return null;
			}
		}

		// Token: 0x1700150B RID: 5387
		// (get) Token: 0x06004C5C RID: 19548 RVA: 0x002508E5 File Offset: 0x0024EAE5
		public bool Exists
		{
			get
			{
				return SPDatabase.GetExists(this.ConnectionString);
			}
		}

		// Token: 0x1700150C RID: 5388
		// (get) Token: 0x06004C5D RID: 19549 RVA: 0x002508F4 File Offset: 0x0024EAF4
		internal SqlSession NonSnapshotSqlSession
		{
			get
			{
				SqlSession sqlSession = this.m_nonSnapshotSqlSession;
				if (sqlSession == null)
				{
					sqlSession = (this.m_nonSnapshotSqlSession = this.CreateSqlSession(false));
				}
				if (SPHttpThrottleSettings.IsKnownBackgroundProcess && this.UpdateUtilization(sqlSession) >= SPDatabase.ThrottlingThreshold)
				{
					throw new TimeoutException();
				}
				return sqlSession;
			}
		}

		// Token: 0x1700150D RID: 5389
		// (get) Token: 0x06004C5E RID: 19550 RVA: 0x00250938 File Offset: 0x0024EB38
		private SqlSession UpgSnapshotSqlSession
		{
			get
			{
				SqlSession sqlSession = this.m_upgSnapshotSqlSession;
				if (sqlSession == null)
				{
					sqlSession = (this.m_upgSnapshotSqlSession = this.CreateSqlSession(true));
				}
				return sqlSession;
			}
		}

		// Token: 0x1700150E RID: 5390
		// (get) Token: 0x06004C5F RID: 19551 RVA: 0x0025095F File Offset: 0x0024EB5F
		internal bool ConnectToUpgradeSnapshot
		{
			get
			{
				return ((ISupportSnapshotUpgrade)this).SupportsSnapshotUpgrade && this.Status == SPObjectStatus.Upgrading && !this.UpgradeInThisProcess && !string.IsNullOrEmpty(this.UpgradeSnapshotName);
			}
		}

		// Token: 0x06004C60 RID: 19552 RVA: 0x0025098A File Offset: 0x0024EB8A
		[Obsolete("This property has no effect.  Remove all overrides.")]
		protected virtual bool PreventConnectionDuringUpgrade()
		{
			return false;
		}

		// Token: 0x1700150F RID: 5391
		// (get) Token: 0x06004C61 RID: 19553 RVA: 0x0025098D File Offset: 0x0024EB8D
		internal SqlSession SqlSession
		{
			get
			{
				if (this.ConnectToUpgradeSnapshot)
				{
					return this.UpgSnapshotSqlSession;
				}
				return this.NonSnapshotSqlSession;
			}
		}

		// Token: 0x17001510 RID: 5392
		// (get) Token: 0x06004C62 RID: 19554 RVA: 0x002509A4 File Offset: 0x0024EBA4
		internal virtual SqlPartitionKey PartitionKey
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001511 RID: 5393
		// (get) Token: 0x06004C63 RID: 19555 RVA: 0x002509A7 File Offset: 0x0024EBA7
		internal virtual bool SecurityOnOperationCheck
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001512 RID: 5394
		// (get) Token: 0x06004C64 RID: 19556 RVA: 0x002509AC File Offset: 0x0024EBAC
		public SPDatabaseSnapshotCollection Snapshots
		{
			get
			{
				if (this.m_Snapshots == null)
				{
					SPDatabaseSnapshotCollection spdatabaseSnapshotCollection = new SPDatabaseSnapshotCollection(this);
					this.m_Snapshots = spdatabaseSnapshotCollection;
				}
				return this.m_Snapshots;
			}
		}

		// Token: 0x17001513 RID: 5395
		// (get) Token: 0x06004C65 RID: 19557 RVA: 0x002509D8 File Offset: 0x0024EBD8
		internal SPSqlServerEngineEdition SqlEdition
		{
			get
			{
				if (this.m_SqlEdition == SPSqlServerEngineEdition.Unknown)
				{
					using (SqlCommand sqlCommand = new SqlCommand("SELECT(SERVERPROPERTY('EngineEdition'))"))
					{
						sqlCommand.CommandType = CommandType.Text;
						using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
						{
							if (sqlDataReader.Read())
							{
								try
								{
									this.m_SqlEdition = (SPSqlServerEngineEdition)Enum.Parse(typeof(SPSqlServerEngineEdition), sqlDataReader.GetInt32(0).ToString(CultureInfo.InvariantCulture));
								}
								catch (SqlException ex)
								{
									ULS.SendTraceTag(947351352U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to query for the SqlEdition of database {0}. The error contained the following message: {1}", new object[] { this.Name, ex.Message });
									this.m_SqlEdition = SPSqlServerEngineEdition.Unknown;
								}
							}
						}
					}
				}
				return this.m_SqlEdition;
			}
		}

		// Token: 0x06004C66 RID: 19558 RVA: 0x00250AD0 File Offset: 0x0024ECD0
		private void RefreshObject()
		{
			if (base.WasCreated)
			{
				long num = (long)SPConstants.InvalidRowVersion;
				SPDatabase.s_DbVersionCache.TryGetValue(base.Id, out num);
				if (this.m_cachedDbPersistObjectVersion != num)
				{
					ULS.SendTraceTag(3465750U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "database {0} updated, needsRefresh", new object[] { this.Name });
					this.m_cachedDbPersistObjectVersion = num;
					this.m_VersionsCache = null;
					base.InvalidateCompatibility();
				}
			}
		}

		// Token: 0x17001514 RID: 5396
		// (get) Token: 0x06004C67 RID: 19559 RVA: 0x00250B43 File Offset: 0x0024ED43
		public override bool NeedsUpgrade
		{
			get
			{
				this.RefreshObject();
				return base.NeedsUpgrade;
			}
		}

		// Token: 0x17001515 RID: 5397
		// (get) Token: 0x06004C68 RID: 19560 RVA: 0x00250B54 File Offset: 0x0024ED54
		internal SPVolatileCache<Guid, Version> VersionsCache
		{
			get
			{
				this.RefreshObject();
				if (this.m_VersionsCache == null)
				{
					SPVolatileCache<Guid, Version> spvolatileCache = new SPVolatileCache<Guid, Version>();
					Interlocked.CompareExchange<SPVolatileCache<Guid, Version>>(ref this.m_VersionsCache, spvolatileCache, null);
				}
				return this.m_VersionsCache;
			}
		}

		// Token: 0x17001516 RID: 5398
		// (get) Token: 0x06004C69 RID: 19561 RVA: 0x00250B89 File Offset: 0x0024ED89
		public Version BuildVersion
		{
			get
			{
				return this.GetVersionForId(SPConstant.BuildVersionId, null);
			}
		}

		// Token: 0x17001517 RID: 5399
		// (get) Token: 0x06004C6A RID: 19562 RVA: 0x00250B97 File Offset: 0x0024ED97
		internal bool CachedIsReadOnly
		{
			get
			{
				if (this.m_CachedIsReadOnly == null)
				{
					this.m_CachedIsReadOnly = new bool?(this.IsReadOnly);
				}
				return this.m_CachedIsReadOnly.Value;
			}
		}

		// Token: 0x17001518 RID: 5400
		// (get) Token: 0x06004C6B RID: 19563 RVA: 0x00250BC4 File Offset: 0x0024EDC4
		public virtual bool IsReadOnly
		{
			get
			{
				bool flag = false;
				using (SqlCommand sqlCommand = new SqlCommand("  DECLARE @DatabaseReadOnly sql_variant\r\n    SET  @DatabaseReadOnly = DatabasePropertyEx(db_name(),'Updateability')\r\n    IF (@DatabaseReadOnly = N'READ_ONLY')\r\n    BEGIN  SELECT CAST(1 AS BIT)   END\r\n    ELSE\r\n    BEGIN  SELECT CAST(0 AS BIT)  END\r\n"))
				{
					sqlCommand.CommandType = CommandType.Text;
					try
					{
						using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
						{
							if (sqlDataReader.Read())
							{
								flag = sqlDataReader.GetBoolean(0);
							}
						}
					}
					catch (SqlException ex)
					{
						ULS.SendTraceTag(943027252U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to verify that the database is read only for database {0}. The error contained the following message: {1}", new object[] { this.Name, ex.Message });
					}
				}
				return flag;
			}
		}

		// Token: 0x06004C6C RID: 19564 RVA: 0x00250C80 File Offset: 0x0024EE80
		public bool IsEmpty()
		{
			return SPDatabase.IsEmpty(this.SqlSession);
		}

		// Token: 0x06004C6D RID: 19565 RVA: 0x00250C90 File Offset: 0x0024EE90
		internal static bool IsEmpty(SqlSession session)
		{
			bool flag;
			using (SqlCommand sqlCommand = new SqlCommand("SELECT count(*) from sysobjects where type='P' and category = 0; SELECT count(*) from sysobjects WHERE type = 'U' and name not like N'dtproperties'"))
			{
				sqlCommand.CommandType = CommandType.Text;
				using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					sqlDataReader.Read();
					int @int = sqlDataReader.GetInt32(0);
					sqlDataReader.NextResult();
					sqlDataReader.Read();
					int int2 = sqlDataReader.GetInt32(0);
					if (@int == 0 && int2 == 0)
					{
						flag = true;
					}
					else
					{
						flag = false;
					}
				}
			}
			return flag;
		}

		// Token: 0x17001519 RID: 5401
		// (get) Token: 0x06004C6E RID: 19566 RVA: 0x00250D20 File Offset: 0x0024EF20
		public virtual bool IncludeInVssBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700151A RID: 5402
		// (get) Token: 0x06004C6F RID: 19567 RVA: 0x00250D24 File Offset: 0x0024EF24
		internal bool FileStreamFileGroupExists
		{
			get
			{
				bool flag;
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.AppendQuery("SELECT @count = COUNT(1) FROM sys.filegroups WHERE type = 'FD'");
					SqlParameter sqlParameter = spsqlCommand.Parameters.Add("@count", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.Output;
					this.SqlSession.ExecuteNonQuery(spsqlCommand);
					flag = (int)spsqlCommand.Parameters["@count"].Value > 0;
				}
				return flag;
			}
		}

		// Token: 0x1700151B RID: 5403
		// (get) Token: 0x06004C70 RID: 19568 RVA: 0x00250DA8 File Offset: 0x0024EFA8
		// (set) Token: 0x06004C71 RID: 19569 RVA: 0x00250DB0 File Offset: 0x0024EFB0
		public bool MultiSubnetFailover
		{
			get
			{
				return this.m_MultiSubnetFailover;
			}
			set
			{
				this.m_MultiSubnetFailover = value;
				this.InvalidateConnectionString();
			}
		}

		// Token: 0x1700151C RID: 5404
		// (get) Token: 0x06004C72 RID: 19570 RVA: 0x00250DC0 File Offset: 0x0024EFC0
		internal SPSecureDBCredential DboSecureDBCredential
		{
			get
			{
				if (this.m_dboCredentialSettings == null)
				{
					string text3;
					if (base.Parent is SPDatabaseServiceInstance)
					{
						string text = Microsoft.SharePoint.Utilities.SPUtility.ComputeStreamSHA1(Encoding.ASCII.GetBytes(this.Server.Name));
						string text2 = Microsoft.SharePoint.Utilities.SPUtility.ComputeStreamSHA1(Encoding.ASCII.GetBytes(this.Name));
						text3 = text + ":DBOwner:" + text2;
					}
					else
					{
						text3 = this.Name + ":DBOwner";
					}
					bool isSqlAzure = this.m_IsSqlAzure;
					this.m_dboCredentialSettings = SPSecureDBCredential.EnsureDefaultSettings(text3, isSqlAzure, SPUtilityInternal.VKEY_FPSEFarmCredentials, this);
					ULS.SendTraceTag(3446272U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "creating DboSecureDBCredential [{0}], ParentId is [{1}]", new object[]
					{
						this.m_dboCredentialSettings.Id,
						base.Id
					});
				}
				return this.m_dboCredentialSettings;
			}
		}

		// Token: 0x1700151D RID: 5405
		// (get) Token: 0x06004C73 RID: 19571 RVA: 0x00250EA0 File Offset: 0x0024F0A0
		internal SPSecureDBCredential DbaccessSecureDBCredential
		{
			get
			{
				if (this.m_dbaccessCredentialSettings == null)
				{
					string text3;
					if (base.Parent is SPDatabaseServiceInstance)
					{
						string text = Microsoft.SharePoint.Utilities.SPUtility.ComputeStreamSHA1(Encoding.ASCII.GetBytes(this.Server.Name));
						string text2 = Microsoft.SharePoint.Utilities.SPUtility.ComputeStreamSHA1(Encoding.ASCII.GetBytes(this.Name));
						text3 = text + ":DBAccess:" + text2;
					}
					else
					{
						text3 = this.Name + ":DBAccess";
					}
					bool isSqlAzure = this.m_IsSqlAzure;
					this.m_dbaccessCredentialSettings = SPSecureDBCredential.EnsureDefaultSettings(text3, isSqlAzure, SPUtilityInternal.VKEY_FPSECredentials, this);
					ULS.SendTraceTag(3446273U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "creating DboSecureDBCredential [{0}], ParentId is [{1}]", new object[]
					{
						this.m_dboCredentialSettings.Id,
						base.Id
					});
				}
				return this.m_dbaccessCredentialSettings;
			}
		}

		// Token: 0x1700151E RID: 5406
		// (get) Token: 0x06004C74 RID: 19572 RVA: 0x00250F7F File Offset: 0x0024F17F
		private static int MaxRetryCountForDatabaseCreation
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x1700151F RID: 5407
		// (get) Token: 0x06004C75 RID: 19573 RVA: 0x00250F82 File Offset: 0x0024F182
		internal virtual SPFeatureId SPDatabaseQosEventFeature
		{
			get
			{
				return SPFeatureId.SPDatabase_Unknown;
			}
		}

		// Token: 0x06004C76 RID: 19574 RVA: 0x00250F88 File Offset: 0x0024F188
		public SPDatabase()
		{
			this.m_CanSelectForBackup = true;
			this.m_CanSelectForRestore = true;
		}

		// Token: 0x06004C77 RID: 19575 RVA: 0x00251054 File Offset: 0x0024F254
		public SPDatabase(string name, SPDatabaseServiceInstance serviceInstance)
			: base(name, serviceInstance)
		{
			for (int i = 0; i < this.reservedChars.Length; i++)
			{
				if (-1 != name.IndexOf(this.reservedChars[i]))
				{
					throw new SPException(SPResource.GetString("InvalidDatabaseName", new object[] { name }));
				}
			}
			this.m_CanSelectForBackup = true;
			this.m_CanSelectForRestore = true;
		}

		// Token: 0x06004C78 RID: 19576 RVA: 0x00251164 File Offset: 0x0024F364
		public SPDatabase(SPDatabaseParameters parameters)
			: this((parameters == null) ? null : parameters.Database, (parameters == null) ? null : parameters.EnsureServiceInstance())
		{
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			if (!string.IsNullOrEmpty(parameters.Username))
			{
				this.Username = parameters.Username;
				this.Password = parameters.Password;
			}
			this.m_DatabaseParameters = parameters;
		}

		// Token: 0x06004C79 RID: 19577 RVA: 0x002511CC File Offset: 0x0024F3CC
		public override void Upgrade(bool recursively)
		{
			bool flag = (base.UpgradeManager.Session.OperationFlags & SPUpgradeOperationFlags.UseSnapshot) == SPUpgradeOperationFlags.UseSnapshot;
			try
			{
				this.UpgradeInThisProcess = true;
				if (flag && this != null && ((ISupportSnapshotUpgrade)this).SupportsSnapshotUpgrade)
				{
					((ISupportSnapshotUpgrade)this).CreateUpgradeSnapshotAndDrainConnections();
				}
				base.Upgrade(recursively);
			}
			catch
			{
				if (flag && this != null && ((ISupportSnapshotUpgrade)this).SupportsSnapshotUpgrade)
				{
					((ISupportSnapshotUpgrade)this).RevertFromUpgradeSnapshot();
				}
				throw;
			}
			finally
			{
				if (flag && this != null && ((ISupportSnapshotUpgrade)this).SupportsSnapshotUpgrade)
				{
					((ISupportSnapshotUpgrade)this).DeleteUpgradeSnapshot();
				}
				this.UpgradeInThisProcess = false;
			}
		}

		// Token: 0x06004C7A RID: 19578 RVA: 0x00251270 File Offset: 0x0024F470
		internal virtual bool UsesLoggedSqlSession()
		{
			return false;
		}

		// Token: 0x06004C7B RID: 19579 RVA: 0x00251273 File Offset: 0x0024F473
		internal virtual uint GetAccessLogTag()
		{
			return 0U;
		}

		// Token: 0x06004C7C RID: 19580 RVA: 0x00251276 File Offset: 0x0024F476
		internal virtual Microsoft.SharePoint.Diagnostics.PCID GetAccessPerfCounter()
		{
			throw new NotSupportedException("All DBs does not support Access Perf. Counters");
		}

		// Token: 0x06004C7D RID: 19581 RVA: 0x00251282 File Offset: 0x0024F482
		internal SqlSession CreateSqlSession(bool connectToUpgSnapshot)
		{
			return this.CreateSqlSessionForPartitionKey(this.PartitionKey, connectToUpgSnapshot, false);
		}

		// Token: 0x06004C7E RID: 19582 RVA: 0x00251292 File Offset: 0x0024F492
		internal SqlSession CreateSqlSessionForPartitionKey(SqlPartitionKey pkey)
		{
			return this.CreateSqlSessionForPartitionKey(pkey, this.ConnectToUpgradeSnapshot, false);
		}

		// Token: 0x06004C7F RID: 19583 RVA: 0x002512A4 File Offset: 0x0024F4A4
		internal SqlSession CreateSqlSessionForPartitionKey(SqlPartitionKey pkey, bool connectToUpgSnapshot, bool readOnlyIntent)
		{
			int num = 300;
			SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder;
			if (connectToUpgSnapshot)
			{
				safeSqlConnectionStringBuilder = this.UpgradeSnapshotConnectionString;
			}
			else if (readOnlyIntent)
			{
				safeSqlConnectionStringBuilder = this.ReadOnlyIntentConnectionString;
			}
			else
			{
				safeSqlConnectionStringBuilder = this.NonSnapshotConnectionString;
			}
			if (!(this is SPConfigurationDatabase))
			{
				num = (this.ServiceInstance.Service as SPDatabaseService).CommandTimeout;
			}
			if (this.UsesLoggedSqlSession())
			{
				SqlSession sqlSession = new UsageLoggedSqlSession(this.Name, this.GetAccessPerfCounter(), this.GetAccessLogTag(), safeSqlConnectionStringBuilder, SqlSessionIdentity.Process, num, true, (!this.m_IsSqlAzureSet) ? null : new bool?(this.m_IsSqlAzure), pkey);
				this.SetIsSqlAzure(sqlSession.IsSqlAzure);
				sqlSession.SecurityOnOperationCheck = this.SecurityOnOperationCheck;
				return sqlSession;
			}
			if (!this.m_IsSqlAzureSet)
			{
				SqlSession sqlSession2 = new SqlSession(safeSqlConnectionStringBuilder, SqlSessionIdentity.Process, num, true, null, this.SPDatabaseQosEventFeature, pkey);
				this.SetIsSqlAzure(sqlSession2.IsSqlAzure);
				sqlSession2.SecurityOnOperationCheck = this.SecurityOnOperationCheck;
				return sqlSession2;
			}
			return new SqlSession(safeSqlConnectionStringBuilder, SqlSessionIdentity.Process, num, true, new bool?(this.m_IsSqlAzure), this.SPDatabaseQosEventFeature, pkey)
			{
				SecurityOnOperationCheck = this.SecurityOnOperationCheck
			};
		}

		// Token: 0x06004C80 RID: 19584 RVA: 0x002513BB File Offset: 0x0024F5BB
		internal PersistentSqlSession CreatePersistentSqlSession()
		{
			return this.CreatePersistentSessionForPartitionKey(this.PartitionKey, false);
		}

		// Token: 0x06004C81 RID: 19585 RVA: 0x002513CA File Offset: 0x0024F5CA
		internal PersistentSqlSession CreatePersistentSqlSession(bool readOnlyIntent)
		{
			return this.CreatePersistentSessionForPartitionKey(this.PartitionKey, readOnlyIntent);
		}

		// Token: 0x06004C82 RID: 19586 RVA: 0x002513DC File Offset: 0x0024F5DC
		internal PersistentSqlSession CreatePersistentSessionForPartitionKey(SqlPartitionKey pkey, bool readOnlyIntent)
		{
			int num = 300;
			if (!(this is SPConfigurationDatabase))
			{
				num = (this.ServiceInstance.Service as SPDatabaseService).CommandTimeout;
			}
			if (!this.m_IsSqlAzureSet)
			{
				this.SetIsSqlAzure(this.SqlSession.IsSqlAzure);
			}
			if (readOnlyIntent)
			{
				return new PersistentSqlSession(this.ReadOnlyIntentConnectionString.ToString(), SqlSessionIdentity.Process, num, true, this.m_IsSqlAzure, pkey);
			}
			return new PersistentSqlSession(this.ConnectionString.ToString(), SqlSessionIdentity.Process, num, true, this.m_IsSqlAzure, pkey);
		}

		// Token: 0x06004C83 RID: 19587 RVA: 0x0025145E File Offset: 0x0024F65E
		internal TransactionalSqlSession CreateTransactionalSession()
		{
			return this.CreateTransactionalSessionForPartitionKey(this.PartitionKey, false);
		}

		// Token: 0x06004C84 RID: 19588 RVA: 0x0025146D File Offset: 0x0024F66D
		internal TransactionalSqlSession CreateTransactionalSessionForPartitionKey(SqlPartitionKey pkey, bool readOnlyIntent)
		{
			return new TransactionalSqlSession(readOnlyIntent ? this.ReadOnlyIntentConnectionString.ToString() : this.ConnectionString.ToString(), pkey);
		}

		// Token: 0x06004C85 RID: 19589 RVA: 0x00251490 File Offset: 0x0024F690
		protected Version GetVersionForId(Guid id, Version defaultVersion)
		{
			return SPDatabaseSequence.GetVersion(this, id, defaultVersion, this.SqlSession, null);
		}

		// Token: 0x06004C86 RID: 19590 RVA: 0x002514A1 File Offset: 0x0024F6A1
		public void AddFailoverServiceInstance(string failoverServerInstance)
		{
			if (string.IsNullOrEmpty(failoverServerInstance))
			{
				this.FailoverServiceInstance = null;
				return;
			}
			this.FailoverServiceInstance = this.EnsureServerandServiceInstance(failoverServerInstance, this.ServiceInstance.SecureDBCredential.Username, this.ServiceInstance.SecureDBCredential.Password, false);
		}

		// Token: 0x06004C87 RID: 19591 RVA: 0x002514E4 File Offset: 0x0024F6E4
		internal static SPConfigurationDatabase GetSPConfigurationDatabaseOrThrow()
		{
			SPConfigurationDatabase local = SPConfigurationDatabase.Local;
			if (null == local)
			{
				string text = "GetSPConfigurationDatabaseOrThrow: Unable to find the local configuration database";
				ULS.SendTraceTag(41564162U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, text);
				throw new InvalidOperationException(text);
			}
			return local;
		}

		// Token: 0x06004C88 RID: 19592 RVA: 0x00251520 File Offset: 0x0024F720
		public void AddFailoverServiceInstance(string failoverServerInstance, bool isSqlAzure, bool ensurePermissions)
		{
			if (string.IsNullOrEmpty(failoverServerInstance))
			{
				this.FailoverServiceInstance = null;
				return;
			}
			this.FailoverServiceInstance = this.EnsureServerandServiceInstance(failoverServerInstance, this.ServiceInstance.SecureDBCredential.Username, this.ServiceInstance.SecureDBCredential.Password, false, isSqlAzure, ensurePermissions);
		}

		// Token: 0x06004C89 RID: 19593 RVA: 0x00251570 File Offset: 0x0024F770
		public void ChangeDatabaseInstance(string databaseServiceInstance)
		{
			if (string.IsNullOrEmpty(databaseServiceInstance))
			{
				ULS.SendTraceTag(669642U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { "The newParent parameter given to ReParent() is null" });
				throw new ArgumentNullException("databaseServiceInstance");
			}
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				ULS.SendTraceTag(9192289U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "{0}", new object[] { "Unable to connect to the server farm" });
				throw new InvalidOperationException();
			}
			bool flag = SqlSession.DataSourceLooksLikeAzure(databaseServiceInstance);
			string text;
			string text2;
			if (flag && local.HasFarmLevelAzureCredentials)
			{
				text = local.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection.Username;
				text2 = local.AzureDBCredSettings.AzureServerAdminCredentialSettingsForConnection.Password;
			}
			else
			{
				text = this.ServiceInstance.SecureDBCredential.Username;
				text2 = this.ServiceInstance.SecureDBCredential.Password;
			}
			SPDatabaseServiceInstance spdatabaseServiceInstance = this.EnsureServerandServiceInstance(databaseServiceInstance, text, text2, false);
			this.ChangeDatabaseInstance(spdatabaseServiceInstance);
		}

		// Token: 0x06004C8A RID: 19594 RVA: 0x00251680 File Offset: 0x0024F880
		public void ChangeDatabaseInstance(SPDatabaseServiceInstance newParent)
		{
			bool flag = SPKillSwitch.IsActivated(new Guid("73644e20-26e8-412b-bda3-981acef166f8"), "1/18/2017", "Force adding the farm account and web app on service instance change");
			if (null == newParent)
			{
				ULS.SendTraceTag(930362932U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { "The newParent parameter given to ReParent() is null" });
				throw new ArgumentNullException("newParent");
			}
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				ULS.SendTraceTag(930362933U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "{0}", new object[] { "Unable to connect to the server farm" });
				throw new InvalidOperationException();
			}
			SPConfigurationDatabase local2 = SPConfigurationDatabase.Local;
			if (null == local2)
			{
				ULS.SendTraceTag(930362934U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "{0}", new object[] { "Unable to connect to the configuration database" });
				throw new InvalidOperationException();
			}
			SPServer server = newParent.Server;
			if (server == null)
			{
				ULS.SendTraceTag(930362935U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "{0}", new object[] { "The database services parent SPServer is null" });
				throw new InvalidOperationException(SPResource.GetString("NullServerErrorMessage", new object[0]));
			}
			local.Servers.Ensure(server);
			server.ServiceInstances.Ensure(newParent);
			if (!flag)
			{
				this.IsSqlAzure = newParent.Server.IsSqlAzure;
				if (this.FailoverServiceInstance != null && this.FailoverServiceInstance.Server.IsSqlAzure != newParent.Server.IsSqlAzure)
				{
					ULS.SendTraceTag(21304336U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "The current FailoverServiceInstance {0} IsSqlAzure: {1} And new Parent {2} IsSqlAzure: {3}. We are going to remove the failoverService instance", new object[]
					{
						this.FailoverServiceInstance.Server.Name,
						this.FailoverServiceInstance.Server.IsSqlAzure,
						newParent.Server.Name,
						newParent.Server.IsSqlAzure
					});
					this.FailoverServiceInstance = null;
				}
			}
			base.ParentId = newParent.Id;
			SPRestore.UpdatePersistedObjectParentId(local, this);
			this.InvalidateConnectionString();
			local2.RefreshCache();
			if (!SPKillSwitch.IsActivated(SPDatabase.s_SPEED_Database_traceConnectionStringOnServerChangeKillSwitch, "2016/06/06", "traceConnectionStringOnServerChange"))
			{
				try
				{
					SPDatabase spdatabase = (SPDatabase)local2.GetObject(base.Id);
					if (spdatabase != null)
					{
						spdatabase.GenerateConnectionStringFromComponents(false, false);
					}
					else
					{
						ULS.SendTraceTag(19198086U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "SPDatabase.ChangeDatabaseInstance: Failed to refresh [{0}] [{1}] after UpdatePersistedObjectParentId.", new object[]
						{
							this.ToString(),
							base.Id
						});
						this.GenerateConnectionStringFromComponents(false, false);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19198087U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPDatabase.ChangeDatabaseInstance: Encountered exception when logging [{0}] [{1}] after UpdatePersistedObjectParentId: {2}", new object[]
					{
						this.ToString(),
						base.Id,
						ex
					});
				}
			}
			SPConfigurationDatabase spconfigurationDatabase = this as SPConfigurationDatabase;
			if (null != spconfigurationDatabase)
			{
				ULS.SendTraceTag(17052881U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ChangeDatabaseInstance called on config DB. Ensuring valid connection string in registry.");
				spconfigurationDatabase.EnsureRegistryConnectionStringMatchesObjectModel();
			}
			if (!flag)
			{
				SPDatabase spdatabase2 = (SPDatabase)local2.GetObject(base.Id);
				if (newParent.Server.IsSqlAzure)
				{
					ULS.SendTraceTag(20979843U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "We are forcing the Farm account permissions on database because this could be a move to Azure");
					SPDatabase.FarmAccountTakeOwnership(spdatabase2);
					SPContentDatabase contentDatabase = spdatabase2 as SPContentDatabase;
					if (contentDatabase != null && contentDatabase.WebApplication != null)
					{
						ULS.SendTraceTag(20979844U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "We are forcing the Web application account permissions on database because this could be a move to Azure");
						SPDatabase.WebApplicationTakeOwnership(contentDatabase.WebApplication, contentDatabase);
						contentDatabase.LogRestoreEvent();
						if (!SPKillSwitch.IsActivated(new Guid("145d74de-f182-4cf6-bfa3-c2d4f13da6b1"), "2/14/2017", "Making it so database extensions have proper permissions."))
						{
							contentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
							{
								extension.PostDatabaseMount(contentDatabase);
							}, true);
						}
					}
				}
			}
		}

		// Token: 0x06004C8B RID: 19595 RVA: 0x00251AB4 File Offset: 0x0024FCB4
		internal static void FarmAccountTakeOwnership(SPDatabase database)
		{
			if (database != null)
			{
				if (string.IsNullOrEmpty(database.Username))
				{
					SecurityIdentifier adminAppPoolSID = SPDatabase.GetAdminAppPoolSID(database);
					try
					{
						database.GrantAccess(adminAppPoolSID, "db_owner");
						return;
					}
					catch (Exception ex)
					{
						SPTimerService timerService = database.Farm.TimerService;
						string text = string.Empty;
						if (timerService != null)
						{
							SPProcessIdentity processIdentity = database.Farm.TimerService.ProcessIdentity;
							text = processIdentity.ToString();
						}
						ULS.SendTraceTag(1680896609U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to grant {0} ownership of the {1} database.  This may be expected if the caller does not have permisssion to add these users to the db_owner group in the database or if the database is read-only.  To ensure that SharePoint functions correctly, manually add the accounts specified above to the db_owner group of the database before performing this operation.  The following information was provided with this error: {3}", new object[] { text, database.Name, ex.Message });
						return;
					}
				}
				if (database.IsSqlAzure && database.Farm.AzureDBCredSettings != null && database.Farm.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings != null)
				{
					SecureString secureString = SPSecureString.FromString(database.Farm.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Password);
					database.AddLogon(database.Farm.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Username, secureString, "db_owner");
				}
			}
		}

		// Token: 0x06004C8C RID: 19596 RVA: 0x00251BE8 File Offset: 0x0024FDE8
		internal static SecurityIdentifier GetAdminAppPoolSID(SPDatabase database)
		{
			SPProcessIdentity processIdentity = database.Farm.TimerService.ProcessIdentity;
			bool flag;
			return processIdentity.GetMachineRelativeSecurityIdentifier(database.ServiceInstance.Server, out flag);
		}

		// Token: 0x06004C8D RID: 19597 RVA: 0x00251C1B File Offset: 0x0024FE1B
		public void GrantOwnerAccessToDatabaseAccount()
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			SPDatabase.FarmAccountTakeOwnership(this);
		}

		// Token: 0x06004C8E RID: 19598 RVA: 0x00251C48 File Offset: 0x0024FE48
		internal static void WebApplicationTakeOwnership(SPWebApplication webApp, SPDatabase database)
		{
			if (database != null)
			{
				if (string.IsNullOrEmpty(database.Username))
				{
					try
					{
						if (webApp != null)
						{
							bool flag;
							SecurityIdentifier machineRelativeSecurityIdentifier = webApp.ApplicationPool.GetMachineRelativeSecurityIdentifier(database.ServiceInstance.Server, out flag);
							database.GrantAccess(machineRelativeSecurityIdentifier, "SPDataAccess");
						}
						return;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1680896610U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to grant {0} ownership of the {1} database.  This may be expected if the caller does not have permisssion to add these users to the db_owner group in the database or if the database is read-only.  To ensure that SharePoint functions correctly, manually add the accounts specified above to the db_owner group of the database before performing this operation.  The following information was provided with this error: {3}", new object[]
						{
							webApp.ApplicationPool.Username,
							database.Name,
							ex.Message
						});
						return;
					}
				}
				if (database.IsSqlAzure && database.Farm.AzureDBCredSettings != null && database.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings != null)
				{
					SecureString secureString = SPSecureString.FromString(database.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Password);
					database.AddLogon(database.Farm.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Username, secureString, "SPDataAccess");
				}
			}
		}

		// Token: 0x06004C8F RID: 19599 RVA: 0x00251D68 File Offset: 0x0024FF68
		internal void AddUserToShellAccessRole(string user)
		{
			if (!this.ExistsRole(SPConstants.ShellAccessRole))
			{
				this.AddRole(SPConstants.ShellAccessRole);
				if (this.ExistsRole("SPDataAccess"))
				{
					this.GrantRolePermissions("SPDataAccess", SPConstants.ShellAccessRole);
				}
				else
				{
					this.GrantRolePermissions("db_owner", SPConstants.ShellAccessRole);
				}
			}
			try
			{
				this.GrantAccess(user, SPConstants.ShellAccessRole);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1718514994U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to grant {0} Shell_Access of the {1} database.  This may be expected if the caller does not have permisssion to add these users to the Shell_Access Role in the database or if the database is read-only.  To ensure that PowerShell functions correctly, manually add the accounts specified above to the Shell_Access_Role of the database before performing this operation.  The following information was provided with this error: {3}", new object[] { user, this.Name, ex.Message });
				throw;
			}
		}

		// Token: 0x06004C90 RID: 19600 RVA: 0x00251E14 File Offset: 0x00250014
		internal void AddUserToShellAccessRole(string user, bool sync)
		{
			this.AddUserToShellAccessRole(user);
			if (sync)
			{
				SPConfigurationDatabase configurationDatabase = SPFarm.Local.ConfigurationDatabase;
				if (configurationDatabase != null)
				{
					configurationDatabase.AddUserToShellAccessRole(user);
				}
				this.SyncShellAccessRoleToAdminContent(user);
			}
			SPServer.AddMemberToLocalAdministrationWorkerProcessGroup(user);
			if (SPFarm.Local.TimerService != null && SPFarm.Local.TimerService.Instances.Count > 1)
			{
				string[] array = new string[] { user };
				SPUpdateWorkerProcessGroup spupdateWorkerProcessGroup = new SPUpdateWorkerProcessGroup(SPFarm.Local.TimerService, array, null);
				spupdateWorkerProcessGroup.Update();
			}
		}

		// Token: 0x06004C91 RID: 19601 RVA: 0x00251EA4 File Offset: 0x002500A4
		internal void SyncShellAccessRoleToAdminContent(string user)
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			bool flag = false;
			foreach (SPDatabase spdatabase in local.ContentDatabases)
			{
				try
				{
					spdatabase.AddUserToShellAccessRole(user);
				}
				catch (Exception)
				{
					flag = true;
				}
			}
			if (flag)
			{
				Exception ex = new SPException(SPResource.GetString("SyncAdminContentFailed", new object[] { user }));
				ULS.SendTraceTag(1731290742U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, ex.Message);
				throw ex;
			}
		}

		// Token: 0x06004C92 RID: 19602 RVA: 0x00251F4C File Offset: 0x0025014C
		internal void RemoveUserFromShellAccessRole(string user)
		{
			if (this.ExistsRole(SPConstants.ShellAccessRole) && this.IsRoleMember(user, SPConstants.ShellAccessRole))
			{
				try
				{
					this.DropRoleMember(user, SPConstants.ShellAccessRole);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1718514995U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to remove {0} from Shell_Access_Role of the {1} database.  This may be expected if the caller does not have permisssion to remove these users to the Shell_Access Role in the database or if the database is read-only.  The following information was provided with this error: {3}", new object[] { user, this.Name, ex.Message });
					throw;
				}
			}
		}

		// Token: 0x06004C93 RID: 19603 RVA: 0x00251FCC File Offset: 0x002501CC
		public static void CreateFromFilePath(string strDatabaseServer, string strDatabaseName, string strDatabaseUserName, SecureString strDatabasePassword, string strPrebakedPath, bool fCreateNewShare)
		{
			ULS.SendTraceTag(3019084U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Creating database {0} on {1} from {2}", new object[] { strDatabaseName, strDatabaseServer, strPrebakedPath });
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
			sqlConnectionStringBuilder.InitialCatalog = "master";
			sqlConnectionStringBuilder.DataSource = strDatabaseServer;
			if (string.IsNullOrEmpty(strDatabaseUserName))
			{
				sqlConnectionStringBuilder.IntegratedSecurity = true;
			}
			else
			{
				sqlConnectionStringBuilder.IntegratedSecurity = false;
				sqlConnectionStringBuilder.UserID = strDatabaseUserName;
				sqlConnectionStringBuilder.Password = ((strDatabasePassword == null) ? string.Empty : SPSecureString.ToString(strDatabasePassword));
			}
			ULS.SendTraceTag(3224845U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Finished building connection string");
			SPDatabase.CreateFromFilePath(sqlConnectionStringBuilder, strDatabaseName, strPrebakedPath, fCreateNewShare, null);
		}

		// Token: 0x06004C94 RID: 19604 RVA: 0x00252074 File Offset: 0x00250274
		internal static void CreateFromFilePath(SqlConnectionStringBuilder connBuilder, string strDatabaseName, string strPrebakedPath, bool fCreateNewShare, string strPostRestoreAction)
		{
			string dataSource = connBuilder.DataSource;
			ULS.SendTraceTag(3224846U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Creating database {0} on {1} from {2}", new object[] { strDatabaseName, dataSource, strPrebakedPath });
			if (string.Compare(connBuilder.InitialCatalog, "master", StringComparison.OrdinalIgnoreCase) != 0)
			{
				ULS.SendTraceTag(3224847U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Connection string using {0}. Replacing with master.", new object[] { connBuilder.InitialCatalog });
				connBuilder = new SqlConnectionStringBuilder(connBuilder.ToString());
				connBuilder.InitialCatalog = "master";
			}
			SqlSession sqlSession = new SqlSession(connBuilder.ToString(), null);
			if (fCreateNewShare)
			{
				strPrebakedPath = SPDatabase.CreateRestoreShare(sqlSession, strPrebakedPath, connBuilder.IntegratedSecurity);
				ULS.SendTraceTag(3224848U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Data on new file share at {0}", new object[] { strPrebakedPath });
			}
			ULS.SendTraceTag(3224849U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Preparing to build restore command...");
			SPDatabase.RestoreData restoreData = SPDatabase.GetRestoreData(sqlSession, strPrebakedPath, strDatabaseName);
			string renameText = SPDatabase.GetRenameText(restoreData, strDatabaseName);
			strPostRestoreAction = SPDatabase.GetFixLogicalNameText(restoreData, strDatabaseName) + strPostRestoreAction;
			ULS.SendTraceTag(3224850U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Building restore command with raw post-restore action. Leaving it to caller to lock database if necessary.");
			using (SqlCommand sqlCommand = SPSqlRestoreHelper.BuildCommandBasic(strPrebakedPath, strDatabaseName, renameText, strPostRestoreAction))
			{
				sqlCommand.CommandTimeout = 0;
				sqlCommand.CommandType = CommandType.Text;
				ULS.SendTraceTag(3224851U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Executing SQL to create database {0} from {1}: {2}", new object[] { strDatabaseName, strPrebakedPath, sqlCommand.CommandText });
				sqlSession.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(3224852U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} should now be ready.", new object[] { strDatabaseName });
		}

		// Token: 0x06004C95 RID: 19605 RVA: 0x0025223C File Offset: 0x0025043C
		private static string CreateRestoreShare(SqlSession sess, string sourceFile, bool IntegratedSecurity)
		{
			string text = SPDatabase.SharePointDataPath + "SharePointDatabaseCreation";
			ULS.SendTraceTag(3224853U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Ensuring directory and permissions at {0}", new object[] { text });
			SPServer.CreateDirectory(text, SPAclGroupAccessLevel.None);
			SPDatabase.GrantSQLAccess(sess, text);
			DirectoryInfo directoryInfo = new DirectoryInfo(text);
			if (!directoryInfo.Exists)
			{
				SPServer.CreateDirectory(text, SPAclGroupAccessLevel.None);
			}
			SPDatabase.EnsureDefaultShareAccess(text);
			if (IntegratedSecurity)
			{
				SPDatabase.GrantSQLAccess(sess, text);
			}
			DirectoryInfo directoryInfo2 = new DirectoryInfo("\\\\" + Environment.MachineName + "\\SharePointDatabaseCreation");
			if (!directoryInfo2.Exists)
			{
				ULS.SendTraceTag(3224854U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Creating share {0} for SQL restore files at {1}", new object[] { "SharePointDatabaseCreation", text });
				string text2 = SPNetApi32.CreateShareSecurityDescriptor(null, null, new string[] { "Everyone" });
				SPNetApi32.CreateFileShareWithSecurity("SharePointDatabaseCreation", null, text, text2);
			}
			FileInfo fileInfo = new FileInfo(sourceFile);
			string name = fileInfo.Name;
			FileInfo fileInfo2 = new FileInfo(text + "\\" + name);
			if (!fileInfo2.Exists || fileInfo.CreationTime != fileInfo2.CreationTime)
			{
				ULS.SendTraceTag(3224855U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Copying source database file {0} to {1}", new object[] { fileInfo.FullName, fileInfo2.FullName });
				SPServer.CopyFile(fileInfo, fileInfo2.FullName, true);
			}
			return directoryInfo2.FullName + "\\" + name;
		}

		// Token: 0x17001520 RID: 5408
		// (get) Token: 0x06004C96 RID: 19606 RVA: 0x002523CC File Offset: 0x002505CC
		private static string SharePointDataPath
		{
			get
			{
				string text = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\Microsoft\\SharePoint\\";
				ULS.SendTraceTag(3224856U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Using {0} for restore share", new object[] { text });
				return text;
			}
		}

		// Token: 0x06004C97 RID: 19607 RVA: 0x00252410 File Offset: 0x00250610
		private static string EnsureDefaultShareAccess(string path)
		{
			WindowsIdentity current = WindowsIdentity.GetCurrent();
			string name = current.Name;
			ULS.SendTraceTag(3461394U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Current account {0} needs access to continue processing...", new object[] { name });
			SPDatabase.GrantSharePathAccess(name, path, true);
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			ULS.SendTraceTag(3461395U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Appending basic ACL to {0}...", new object[] { path });
			SPProvisioningAssistant.ResetAcl(directoryInfo, SPAclGroupAccessLevel.None, true);
			return name;
		}

		// Token: 0x06004C98 RID: 19608 RVA: 0x0025248C File Offset: 0x0025068C
		private static string GrantSQLAccess(SqlSession sess, string path)
		{
			string sqlserviceAccount = SPDatabase.GetSQLServiceAccount(sess);
			ULS.SendTraceTag(3224857U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SQL service account {0} should have access to the restore share...", new object[] { sqlserviceAccount });
			SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder = new SafeSqlConnectionStringBuilder(sess.ConnectionString);
			string text = safeSqlConnectionStringBuilder.DataSource;
			string machineName = Environment.MachineName;
			ULS.SendTraceTag(4011779U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Comparing data source {0} and machine name {1}", new object[] { text, machineName });
			int num = text.IndexOf('\\');
			if (0 < num)
			{
				text = text.Substring(0, num);
				ULS.SendTraceTag(4011780U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Instance is on machine {0}", new object[] { text });
			}
			bool flag = false;
			if (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(text, machineName))
			{
				ULS.SendTraceTag(3461396U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SQL data source {0} from local machine. Allow local test access.", new object[] { text });
				flag = true;
			}
			SPDatabase.GrantSharePathAccess(sqlserviceAccount, path, flag);
			string machineAccount = SPServer.GetMachineAccount(text);
			ULS.SendTraceTag(4011781U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Granting access to SQL machine account {0}", new object[] { machineAccount });
			SPDatabase.GrantSharePathAccess(machineAccount, path, flag);
			return sqlserviceAccount;
		}

		// Token: 0x06004C99 RID: 19609 RVA: 0x002525C0 File Offset: 0x002507C0
		private static bool GrantSharePathAccess(string account, string path, bool localMachine)
		{
			TriState triState = TriState.NA;
			if (TriState.NA == triState && Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(account, "LocalSystem"))
			{
				ULS.SendTraceTag(3461397U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Default ACL should already have LocalSystem. Not granting share permissions and continue.");
				triState = TriState.False;
			}
			if (TriState.NA == triState && (Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(account, "NT AUTHORITY\\NETWORKSERVICE") || Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(account, "NT AUTHORITY\\LocalService")))
			{
				if (localMachine)
				{
					ULS.SendTraceTag(3461398U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Accessing share with a local non-user account {0}. Allowing it for testing.", new object[] { account });
				}
				else
				{
					ULS.SendTraceTag(3408160U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Accessing share remotely with a non-user account {0}. Not granting share permissions and continue.", new object[] { account });
					triState = TriState.False;
				}
			}
			if (TriState.NA == triState)
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(path);
				NTAccount ntaccount = new NTAccount(account);
				SecurityIdentifier securityIdentifier = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
				ULS.SendTraceTag(3408161U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Granting account {0} access to {1}", new object[] { account, path });
				SPServer.GivePermissions(directoryInfo, securityIdentifier, FileSystemRights.FullControl, true);
				triState = TriState.True;
			}
			return TriState.True == triState;
		}

		// Token: 0x06004C9A RID: 19610 RVA: 0x002526CC File Offset: 0x002508CC
		private static string GetSQLServiceAccount(SqlSession sess)
		{
			ULS.SendTraceTag(3224859U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Querying SQL for service account: {0}", new object[] { "SELECT service_account FROM sys.dm_server_services WHERE servicename NOT LIKE '%Agent%' AND servicename NOT LIKE '%Full-text%'" });
			string text = null;
			using (SqlCommand sqlCommand = new SqlCommand("SELECT service_account FROM sys.dm_server_services WHERE servicename NOT LIKE '%Agent%' AND servicename NOT LIKE '%Full-text%'"))
			{
				sqlCommand.CommandTimeout = 0;
				sqlCommand.CommandType = CommandType.Text;
				using (SqlDataReader sqlDataReader = sess.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read())
					{
						try
						{
							text = sqlDataReader.GetString(0);
						}
						catch (SqlException ex)
						{
							ULS.SendTraceTag(3224860U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to query for the SQL service account. The error contained the following message: {0}", new object[] { ex.Message });
							throw;
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06004C9B RID: 19611 RVA: 0x002527A8 File Offset: 0x002509A8
		private static string GetRenameText(SPDatabase.RestoreData info, string databaseName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			databaseName = SqlSession.QuoteString(databaseName);
			stringBuilder.AppendFormat(", MOVE '{0}' TO '{1}\\{2}.mdf'", info.DataName, info.MdfPath, databaseName);
			stringBuilder.AppendFormat(", MOVE '{0}' TO '{1}\\{2}_log.ldf'", info.LogName, info.LdfPath, databaseName);
			string text = stringBuilder.ToString();
			ULS.SendTraceTag(3291163U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Restore will use the following file paths: {0}", new object[] { text });
			return text;
		}

		// Token: 0x06004C9C RID: 19612 RVA: 0x00252820 File Offset: 0x00250A20
		private static string GetFixLogicalNameText(SPDatabase.RestoreData info, string databaseName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = SqlSession.QuoteIdentifier(databaseName);
			string text2 = "\nALTER DATABASE {0} MODIFY FILE (NAME={1}, NEWNAME={2})\n";
			stringBuilder.AppendFormat(text2, text, SqlSession.QuoteIdentifier(info.DataName), text);
			stringBuilder.AppendFormat(text2, text, SqlSession.QuoteIdentifier(info.LogName), SqlSession.QuoteIdentifier(databaseName + "_log"));
			string text3 = stringBuilder.ToString();
			ULS.SendTraceTag(3291164U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "We'll use the following to fix logcial names: {0}", new object[] { text3 });
			return text3;
		}

		// Token: 0x06004C9D RID: 19613 RVA: 0x002528A8 File Offset: 0x00250AA8
		private static SPDatabase.RestoreData GetRestoreData(SqlSession sess, string location, string databaseName)
		{
			SPDatabase.RestoreData restoreData = new SPDatabase.RestoreData();
			StringBuilder stringBuilder = new StringBuilder();
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				SPDatabase.AddQueryGetLogicalNames(stringBuilder, sqlCommand, location, databaseName);
				SPDatabase.AddQueryGetDataDir(stringBuilder);
				sqlCommand.CommandText = stringBuilder.ToString();
				sqlCommand.CommandTimeout = 0;
				sqlCommand.CommandType = CommandType.Text;
				ULS.SendTraceTag(3224861U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting restoration data: {0}", new object[] { sqlCommand.CommandText });
				using (SqlDataReader sqlDataReader = sess.ExecuteReader(sqlCommand))
				{
					try
					{
						sqlDataReader.Read();
						restoreData.DataName = sqlDataReader.GetString(0);
						ULS.SendTraceTag(3224862U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found data name: {0}", new object[] { restoreData.DataName });
						sqlDataReader.NextResult();
						sqlDataReader.Read();
						restoreData.LogName = sqlDataReader.GetString(0);
						ULS.SendTraceTag(3224863U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found log name: {0}", new object[] { restoreData.LogName });
						sqlDataReader.NextResult();
						sqlDataReader.Read();
						restoreData.MdfPath = sqlDataReader.GetString(0);
						int num = restoreData.MdfPath.LastIndexOf('\\');
						restoreData.MdfPath = restoreData.MdfPath.Substring(0, num);
						ULS.SendTraceTag(3224864U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found default mdf dir: {0}", new object[] { restoreData.MdfPath });
						sqlDataReader.NextResult();
						sqlDataReader.Read();
						restoreData.LdfPath = sqlDataReader.GetString(0);
						num = restoreData.LdfPath.LastIndexOf('\\');
						restoreData.LdfPath = restoreData.LdfPath.Substring(0, num);
						ULS.SendTraceTag(3224865U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Found default ldf dir: {0}", new object[] { restoreData.LdfPath });
					}
					catch (SqlException ex)
					{
						ULS.SendTraceTag(3224866U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to query restore rename data. The error contained the following message: {0}", new object[] { ex.Message });
						throw;
					}
				}
			}
			return restoreData;
		}

		// Token: 0x06004C9E RID: 19614 RVA: 0x00252B0C File Offset: 0x00250D0C
		private static void AddQueryGetLogicalNames(StringBuilder build, SqlCommand cmd, string location, string databaseName)
		{
			string text = SqlSession.QuoteIdentifier("#tmp" + databaseName);
			build.AppendFormat("\r\nCREATE TABLE {0}\r\n(\r\nLogicalName nvarchar(128),\r\nPhysicalName nvarchar(260),\r\nType char(1),\r\nFileGroupName nvarchar(128),\r\nSize numeric(20,0),\r\nMaxSize numeric(20,0),\r\nFileId tinyint,\r\nCreateLSN numeric(25,0),\r\nDropLSN numeric(25, 0),\r\nUniqueID uniqueidentifier,\r\nReadOnlyLSN numeric(25,0),\r\nReadWriteLSN numeric(25,0),\r\nBackupSizeInBytes bigint,\r\nSourceBlockSize int,\r\nFileGroupId int,\r\nLogGroupGUID uniqueidentifier,\r\nDifferentialBaseLSN numeric(25,0),\r\nDifferentialBaseGUID uniqueidentifier,\r\nIsReadOnly bit,\r\nIsPresent bit,\r\nTDEThumbprint varbinary(32)\r\n)\r\nINSERT {0} EXEC sp_executesql N'RESTORE FILELISTONLY FROM DISK=@location', N'@location nvarchar(260)', @location\r\nSELECT LogicalName FROM {0} WHERE Type='D'\r\nSELECT LogicalName FROM {0} WHERE Type='L'\r\nDROP TABLE {0}", text);
			cmd.Parameters.AddWithValue("@location", location);
		}

		// Token: 0x06004C9F RID: 19615 RVA: 0x00252B49 File Offset: 0x00250D49
		private static void AddQueryGetDataDir(StringBuilder build)
		{
			build.AppendFormat("\r\nIF NOT EXISTS (SELECT 1 FROM master.sys.databases WHERE name = '{0}')\r\nBEGIN\r\n    CREATE DATABASE {0}\r\nEND\r\nSELECT physical_name FROM sys.databases d INNER JOIN sys.master_files m\r\n    ON d.database_id = m.database_id\r\n    WHERE d.name = '{0}' AND type = 0\r\nSELECT physical_name FROM sys.databases d INNER JOIN sys.master_files m\r\n    ON d.database_id = m.database_id\r\n    WHERE d.name = '{0}' AND type = 1\r\nIF EXISTS (SELECT 1 FROM master.sys.databases WHERE name = '{0}')\r\nBEGIN\r\n    DROP DATABASE {0}\r\nEND", "_SPDatabase_GetDataDir_DBName");
		}

		// Token: 0x06004CA0 RID: 19616 RVA: 0x00252B5C File Offset: 0x00250D5C
		[Obsolete("Use SPDatabase.Provision method that takes Dictionary<SPDatabase.DatabaseOptions, bool> parameter")]
		protected static void Provision(string connectionString, string provisioningScriptPath, Dictionary<string, bool> options)
		{
			SPDatabase.Provision(new SqlConnectionStringBuilder(connectionString), provisioningScriptPath, options);
		}

		// Token: 0x06004CA1 RID: 19617 RVA: 0x00252B6B File Offset: 0x00250D6B
		protected static void Provision(string connectionString, string provisioningScriptPath, Dictionary<SPDatabase.DatabaseOptions, bool> options)
		{
			SPDatabase.Provision(new SqlConnectionStringBuilder(connectionString), provisioningScriptPath, options);
		}

		// Token: 0x06004CA2 RID: 19618 RVA: 0x00252B7C File Offset: 0x00250D7C
		[Obsolete("Use SPDatabase.Provision method that takes Dictionary<SPDatabase.DatabaseOptions, bool> parameter")]
		protected static void Provision(SqlConnectionStringBuilder connectionString, string provisioningScriptPath, Dictionary<string, bool> options)
		{
			ULS.SendTraceTag(930362936U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Provisioning the {0} database with the script at {1}.", new object[] { connectionString.InitialCatalog, provisioningScriptPath }) });
			SPDatabase.Provision(connectionString, new StreamReader(provisioningScriptPath), options);
		}

		// Token: 0x06004CA3 RID: 19619 RVA: 0x00252BDC File Offset: 0x00250DDC
		protected static void Provision(SqlConnectionStringBuilder connectionString, string provisioningScriptPath, Dictionary<SPDatabase.DatabaseOptions, bool> options)
		{
			ULS.SendTraceTag(378512U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Provisioning the {0} database with the script at {1}.", new object[] { connectionString.InitialCatalog, provisioningScriptPath }) });
			SPDatabase.Provision(connectionString, new StreamReader(provisioningScriptPath), options);
		}

		// Token: 0x06004CA4 RID: 19620 RVA: 0x00252C3B File Offset: 0x00250E3B
		protected static void Provision(SqlConnectionStringBuilder connectionString, TextReader provisioningScriptStream, Dictionary<SPDatabase.DatabaseOptions, bool> options)
		{
			SPDatabase.Provision(new SafeSqlConnectionStringBuilder(connectionString, true), provisioningScriptStream, options);
		}

		// Token: 0x06004CA5 RID: 19621 RVA: 0x00252C4C File Offset: 0x00250E4C
		[Obsolete("Use SPDatabase.Provision method that takes Dictionary<SPDatabase.DatabaseOptions, bool> parameter")]
		protected static void Provision(SqlConnectionStringBuilder connectionString, TextReader provisioningScriptStream, Dictionary<string, bool> options)
		{
			ULS.SendTraceTag(1635149167U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Provisioning the {0} database with a script stream.", new object[] { connectionString.InitialCatalog }) });
			SqlSession sqlSession = SPDatabase.SetDatabaseOptions(connectionString.ToString(), options);
			sqlSession.ExecuteScript(provisioningScriptStream, 300);
		}

		// Token: 0x06004CA6 RID: 19622 RVA: 0x00252CB4 File Offset: 0x00250EB4
		private static void Provision(SafeSqlConnectionStringBuilder connectionString, TextReader provisioningScriptStream, Dictionary<SPDatabase.DatabaseOptions, bool> options)
		{
			ULS.SendTraceTag(378513U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Provisioning the {0} database with a script stream.", new object[] { connectionString.InitialCatalog }) });
			SqlSession sqlSession = SPDatabase.SetDatabaseOptions(connectionString.ToString(), options);
			sqlSession.ExecuteScript(provisioningScriptStream, 300);
		}

		// Token: 0x06004CA7 RID: 19623 RVA: 0x00252D1C File Offset: 0x00250F1C
		private static void EnsureAzureUsersForProvisioning(SqlSession session)
		{
			if (!SPKillSwitch.IsActivated(new Guid("eaa18465-54b9-4132-be39-3367f3fcfde6"), "2018/02/05", "force provisioning the farm account and web application account"))
			{
				SPFarm local = SPFarm.Local;
				if (local != null && session.IsSqlAzure && local.HasFarmLevelAzureCredentials)
				{
					ULS.SendTraceTag(36284421U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Farm is taking ownership of the database because farm level credentials are deployed");
					SPDatabase.GrantAccessAndCreateContainedDatabaseUser(local.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Username, local.AzureDBCredSettings.AzureContentDBOwnerCredentialSettings.Password, "db_owner", true, session);
					if (!SPDatabase.ExistsRole("SPDataAccess", session))
					{
						ULS.SendTraceTag(36284422U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "The Webapplication role of {0} doesn't exist in the database, so we will create it.", new object[] { "SPDataAccess" });
						SPDatabase.AddRole("SPDataAccess", session);
					}
					SPDatabase.GrantAccessAndCreateContainedDatabaseUser(local.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Username, local.AzureDBCredSettings.AzureContentDBAccessCredentialSettings.Password, "SPDataAccess", true, session);
				}
			}
		}

		// Token: 0x06004CA8 RID: 19624 RVA: 0x00252E1B File Offset: 0x0025101B
		private static SqlSession SetDatabaseOptions(string connectionString, Dictionary<string, bool> options)
		{
			return SPDatabase.SetDatabaseOptions(connectionString, options, null);
		}

		// Token: 0x06004CA9 RID: 19625 RVA: 0x00252E25 File Offset: 0x00251025
		private static SqlSession SetDatabaseOptions(string connectionString, Dictionary<SPDatabase.DatabaseOptions, bool> options, SPDatabase.SqlAzureDatabaseSku sqlAzureOptions)
		{
			return SPDatabase.SetDatabaseOptions(connectionString, null, options, sqlAzureOptions);
		}

		// Token: 0x06004CAA RID: 19626 RVA: 0x00252E30 File Offset: 0x00251030
		private static SqlSession SetDatabaseOptions(string connectionString, Dictionary<SPDatabase.DatabaseOptions, bool> options)
		{
			return SPDatabase.SetDatabaseOptions(connectionString, null, options);
		}

		// Token: 0x06004CAB RID: 19627 RVA: 0x00252E3A File Offset: 0x0025103A
		private static SqlSession SetDatabaseOptions(string connectionString, Dictionary<string, bool> optionsOld, Dictionary<SPDatabase.DatabaseOptions, bool> optionsNew)
		{
			return SPDatabase.SetDatabaseOptions(connectionString, optionsOld, optionsNew, null);
		}

		// Token: 0x06004CAC RID: 19628 RVA: 0x00252E48 File Offset: 0x00251048
		private static SqlSession SetDatabaseOptions(string connectionString, Dictionary<string, bool> optionsOld, Dictionary<SPDatabase.DatabaseOptions, bool> optionsNew, SPDatabase.SqlAzureDatabaseSku sqlAzureOptions)
		{
			SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder = new SafeSqlConnectionStringBuilder(connectionString);
			safeSqlConnectionStringBuilder.Pooling = false;
			SPDatabase.EnsureSqlDatabase(safeSqlConnectionStringBuilder, sqlAzureOptions);
			SqlSession sessionForProvisioning = SPDatabaseServiceInstance.GetSessionForProvisioning(safeSqlConnectionStringBuilder);
			string initialCatalog = safeSqlConnectionStringBuilder.InitialCatalog;
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand(string.Format(CultureInfo.InvariantCulture, "ALTER DATABASE {0} SET COMPATIBILITY_LEVEL = 130", new object[] { SqlSession.QuoteIdentifier(initialCatalog) })))
				{
					sqlCommand.CommandType = CommandType.Text;
					sessionForProvisioning.ExecuteNonQuery(sqlCommand);
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(38343431U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "An error occured while SET COMPATIBILITY_LEVEL = 130 for the database {0}, Exception detail: {1}", new object[] { initialCatalog, ex.Message });
			}
			if (SPFarm.Local != null)
			{
				SPDatabaseService value = SPFarm.Local.Services.GetValue<SPDatabaseService>();
				sessionForProvisioning.MinimumCommandTimeout = value.CommandTimeout;
			}
			if (!sessionForProvisioning.IsSqlAzure)
			{
				if (optionsNew != null)
				{
					using (Dictionary<SPDatabase.DatabaseOptions, bool>.Enumerator enumerator = optionsNew.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<SPDatabase.DatabaseOptions, bool> keyValuePair = enumerator.Current;
							SPDatabase.SetOption(sessionForProvisioning, initialCatalog, keyValuePair.Key, keyValuePair.Value);
						}
						return sessionForProvisioning;
					}
				}
				foreach (KeyValuePair<string, bool> keyValuePair2 in optionsOld)
				{
					SPDatabase.SetOption(sessionForProvisioning, initialCatalog, keyValuePair2.Key, keyValuePair2.Value);
				}
			}
			return sessionForProvisioning;
		}

		// Token: 0x06004CAD RID: 19629 RVA: 0x00252FE4 File Offset: 0x002511E4
		private static void SetOption(SqlSession sqlSession, string databaseName, string optionOld, bool valueOld)
		{
			if (!sqlSession.IsSqlAzure && optionOld.StartsWith("SqlAzure", StringComparison.InvariantCultureIgnoreCase))
			{
				ULS.SendTraceTag(24994706U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} is a NonSqlAzure session. Skip SqlAzure* database option: {1}", new object[] { databaseName, optionOld });
				return;
			}
			int num = 0;
			while (num < SPDatabase.SqlDatabaseOption.Length && string.Compare(optionOld, SPDatabase.SqlDatabaseOption[num], StringComparison.OrdinalIgnoreCase) != 0)
			{
				num++;
			}
			if (num == SPDatabase.SqlDatabaseOption.Length)
			{
				ULS.SendTraceTag(345422U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Setting value '{0}' for option '{1}' on the database {2} is invalid.", new object[]
				{
					valueOld.ToString(),
					optionOld,
					databaseName
				});
				return;
			}
			SPDatabase.SetOption(sqlSession, databaseName, (SPDatabase.DatabaseOptions)num, valueOld);
		}

		// Token: 0x06004CAE RID: 19630 RVA: 0x00253094 File Offset: 0x00251294
		private static void SetOption(SqlSession sqlSession, string databaseName, SPDatabase.DatabaseOptions optionOld, bool valueOld)
		{
			if (!sqlSession.IsSqlAzure && optionOld.ToString().StartsWith("SqlAzure", StringComparison.InvariantCultureIgnoreCase))
			{
				ULS.SendTraceTag(24994707U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} is a NonSqlAzure session. Skip SqlAzure* database option: {1}", new object[]
				{
					databaseName,
					optionOld.ToString()
				});
				return;
			}
			ULS.SendTraceTag(378514U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Setting the {0} option to {1} on the database {2}.", new object[]
			{
				optionOld.ToString(),
				valueOld.ToString(),
				databaseName
			});
			string text = SPDatabase.SqlDatabaseOptionNew[(int)optionOld];
			if (sqlSession.IsSqlAzureMI && SPDatabase.SqlAzureMIUnmodifiedOption.Contains(text))
			{
				ULS.SendTraceTag(40961502U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Database {0} is a Sql Managed Instance session and doesn't support to modify this option: {1}", new object[]
				{
					databaseName,
					optionOld.ToString()
				});
				return;
			}
			string[] array = text.Split(new char[] { ',' });
			if (array.Length == 4)
			{
				using (SqlCommand sqlCommand = new SqlCommand("sp_replicationdboption"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbname", SqlDbType.NVarChar, 128);
					sqlParameter.Value = databaseName;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@optname", SqlDbType.VarChar, 35);
					sqlParameter2.Value = array[0];
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@value", SqlDbType.VarChar, 10);
					sqlParameter3.Value = valueOld.ToString();
					sqlSession.ExecuteNonQuery(sqlCommand);
					return;
				}
			}
			string text2 = (valueOld ? "on" : "off");
			if (array.Length == 3)
			{
				text2 = (valueOld ? array[1] : array[2]);
				text = array[0];
			}
			else if (array.Length == 2)
			{
				text = (valueOld ? array[0] : array[1]);
				text2 = "";
			}
			else if (array.Length != 1)
			{
				throw new ArgumentException();
			}
			using (SqlCommand sqlCommand2 = new SqlCommand())
			{
				sqlCommand2.CommandType = CommandType.Text;
				sqlCommand2.CommandText = string.Format(CultureInfo.InvariantCulture, "alter database {0} set {1} {2}", new object[]
				{
					SqlSession.QuoteIdentifier(databaseName),
					text,
					text2
				});
				sqlSession.ExecuteNonQuery(sqlCommand2);
			}
		}

		// Token: 0x06004CAF RID: 19631 RVA: 0x002532FC File Offset: 0x002514FC
		[Obsolete("Reserved for internal use only.")]
		public static SqlConnectionStringBuilder GenerateConnectionStringForProvisioning(SqlConnectionStringBuilder connectionString)
		{
			if (connectionString == null)
			{
				throw new ArgumentNullException("connectionString");
			}
			return new SqlConnectionStringBuilder(connectionString.ToString())
			{
				InitialCatalog = "master",
				Pooling = false
			};
		}

		// Token: 0x06004CB0 RID: 19632 RVA: 0x00253336 File Offset: 0x00251536
		internal static void Provision(SPDatabase database, SafeSqlConnectionStringBuilder connectionString, SqlFile sqlFileId, Dictionary<SPDatabase.DatabaseOptions, bool> options)
		{
			SPDatabase.Provision(database, connectionString, sqlFileId, options, null);
		}

		// Token: 0x06004CB1 RID: 19633 RVA: 0x00253342 File Offset: 0x00251542
		internal static void Provision(SPDatabase database, SqlConnectionStringBuilder connectionString, SqlFile sqlFileId, Dictionary<SPDatabase.DatabaseOptions, bool> options)
		{
			SPDatabase.Provision(database, new SafeSqlConnectionStringBuilder(connectionString, true), sqlFileId, options, null);
		}

		// Token: 0x06004CB2 RID: 19634 RVA: 0x00253354 File Offset: 0x00251554
		internal static void Provision(SPDatabase database, SafeSqlConnectionStringBuilder connectionString, SqlFile sqlFileId, Dictionary<SPDatabase.DatabaseOptions, bool> options, SPDatabase.SqlAzureDatabaseSku sqlAzureOptions)
		{
			ULS.SendTraceTag(946108774U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Provisioning the database {0} on the server {1} with the sql file {2}.", new object[]
			{
				connectionString.InitialCatalog,
				connectionString.DataSource,
				sqlFileId.ToString()
			});
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Database.Provision ({0} on {1})", new object[] { connectionString.InitialCatalog, connectionString.DataSource })))
			{
				SqlSession sqlSession = SPDatabase.SetDatabaseOptions(connectionString.ToString(), options, sqlAzureOptions);
				try
				{
					Microsoft.SharePoint.Upgrade.SPUtility.ExecuteSqlFile(sqlSession, sqlFileId);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 15247 && ex.Message.Contains("RECONFIGURE"))
					{
						throw new SPException(SPResource.GetString("DatabaseMaxDop", new object[0]));
					}
					throw;
				}
				SPGCHelper.GCCollect(TaggingUtilities.ReserveTag(24381525U), ULSCat.msoulscat_WSS_Database, GC.MaxGeneration, GCCollectionMode.Forced);
				ULS.SendTraceTag(930362978U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Completed provisioning the database {0} on the server {1} with the sql file {2}.", new object[]
				{
					connectionString.InitialCatalog,
					connectionString.DataSource,
					sqlFileId.ToString()
				});
				SPDatabase.FarmAccountTakeOwnership(database);
			}
		}

		// Token: 0x06004CB3 RID: 19635 RVA: 0x002534AC File Offset: 0x002516AC
		public override void Unprovision()
		{
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			try
			{
				ULS.SendTraceTag(17052882U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Ensuring {0} is not in any availability groups.", new object[] { this.Name });
				this.AlwaysOnAG = false;
				SqlSession masterSessionForProvisioning = this.ServiceInstance.GetMasterSessionForProvisioning();
				SPDatabase.ExecuteDrop(masterSessionForProvisioning, this.Name, this.IsSqlAzure);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17052883U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to unprovision the database, {0}.  The error contained the following message: {1}", new object[] { this.Name, ex.Message });
			}
		}

		// Token: 0x06004CB4 RID: 19636 RVA: 0x00253570 File Offset: 0x00251770
		internal static void ExecuteDrop(SqlSession session, string dbName, bool isSqlAzure)
		{
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand(string.Format(CultureInfo.InvariantCulture, isSqlAzure ? "drop database {0}" : "alter database {0} set single_user with rollback immediate; drop database {0}", new object[] { SqlSession.QuoteIdentifier(dbName) })))
				{
					sqlCommand.CommandTimeout = 0;
					sqlCommand.CommandType = CommandType.Text;
					session.ExecuteNonQuery(sqlCommand);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946824759U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while attempting to drop the database, {0}.  Drop the database using SQL tools.  The error contained the following message: {1}", new object[] { dbName, ex.Message });
			}
		}

		// Token: 0x06004CB5 RID: 19637 RVA: 0x0025361C File Offset: 0x0025181C
		public override void Update()
		{
			if (this.m_DatabaseParameters != null)
			{
				SPDatabaseServiceInstance spdatabaseServiceInstance = this.m_DatabaseParameters.EnsureServiceInstance();
				base.ParentId = spdatabaseServiceInstance.Id;
				this.AddFailoverServiceInstance(this.m_DatabaseParameters.FailoverPartner);
				this.m_DatabaseParameters = null;
			}
			try
			{
				if (this.m_dboCredentialSettings != null)
				{
					this.m_dboCredentialSettings.ParentId = base.Id;
				}
				base.Update();
				ULS.SendTraceTag(3446274U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Database.After Update. Id=[{0}]", new object[] { base.Id });
				if (this.ServiceInstance.AuthMode == SPDatabaseServiceInstanceAuth.SqlAuth && !this.ShouldUseFarmLevelCredential && this.m_dboCredentialSettings != null && this.m_dboCredentialSettings.NeedUpdate)
				{
					if (string.IsNullOrEmpty(this.m_dboCredentialSettings.Username))
					{
						throw new InvalidOperationException();
					}
					if (string.IsNullOrEmpty(this.DBAccessUsername))
					{
						this.DbaccessSecureDBCredential.ParentId = base.Id;
					}
					if (this.Exists)
					{
						this.EnsureAccess(this.DboSecureDBCredential.Username, "db_owner");
					}
					this.DbaccessSecureDBCredential.Username = this.DboSecureDBCredential.Username;
					this.DbaccessSecureDBCredential.Password = this.DboSecureDBCredential.Password;
					this.DbaccessSecureDBCredential.Update(true);
					this.DboSecureDBCredential.Update(true);
					base.Update();
				}
				this.Invalidate();
			}
			catch (SPDuplicateObjectException)
			{
				throw new SPDuplicateObjectException(SPResource.GetString("DatabaseNameInUse", new object[] { this.Name }));
			}
			this.EnsureAvailabilityGroup();
		}

		// Token: 0x06004CB6 RID: 19638 RVA: 0x002537DC File Offset: 0x002519DC
		private bool EnsureAvailabilityGroup()
		{
			if (this.IsSqlAzure)
			{
				ULS.SendTraceTag(21594629U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Can't add {0} to availability group since its in SQLAzure.", new object[] { this.Name });
				return false;
			}
			if (!this.Exists)
			{
				ULS.SendTraceTag(17052884U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Can't add {0} to availability group until it exists.", new object[] { this.Name });
				return false;
			}
			bool flag = false;
			SPAvailabilityGroup availabilityGroup = this.AvailabilityGroup;
			if (null == availabilityGroup)
			{
				ULS.SendTraceTag(17052885U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Not adding {0} to availability group because this feature is not being used.", new object[] { this.Name });
			}
			else if (string.IsNullOrEmpty(availabilityGroup.FileShare))
			{
				ULS.SendTraceTag(17052886U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Cannot propagate database {0} before registering the file share of availability group {1}", new object[] { this.Name, this.AvailabilityGroupName });
			}
			else if (availabilityGroup.DatabaseFullyJoined(this))
			{
				ULS.SendTraceTag(17052887U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Database {0} appears fine in availability group {1}. Do nothing", new object[] { this.Name, this.AvailabilityGroupName });
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(17052888U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Adding database {0} to availability group {1}", new object[] { this.Name, this.AvailabilityGroupName });
				availabilityGroup.AddDatabase(this);
				flag = true;
			}
			return flag;
		}

		// Token: 0x06004CB7 RID: 19639 RVA: 0x0025394E File Offset: 0x00251B4E
		private void PopulateAvailabilityGroupSettings()
		{
			ULS.SendTraceTag(17052889U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "PopulateAvailabilityGroupSettings attempting to configure availability group with default settings");
			this.ConfigureAvailabilityGroup(null, null, null);
		}

		// Token: 0x06004CB8 RID: 19640 RVA: 0x00253970 File Offset: 0x00251B70
		private void ConfigureAvailabilityGroup(string groupName, string shareName, string backupLoc)
		{
			if (null == SPFarm.Local)
			{
				ULS.SendTraceTag(17052890U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Skipping PopulateAvailabilityGroupSettings until SPFarm object exists");
				return;
			}
			if (null == this.m_availabilityGroup)
			{
				if (string.IsNullOrEmpty(groupName))
				{
					groupName = SPAvailabilityGroup.GetAvailabilityGroupFromConnection(this);
				}
				if (string.IsNullOrEmpty(groupName))
				{
					groupName = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer, "AvailabilityGroup");
				}
				if (!string.IsNullOrEmpty(groupName))
				{
					ULS.SendTraceTag(17052891U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ConfigureAvailabilityGroup setting availability group to {0}", new object[] { groupName });
					this.AvailabilityGroupName = groupName;
				}
			}
			if (null != this.m_availabilityGroup)
			{
				if (string.IsNullOrEmpty(shareName))
				{
					shareName = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer, "AvailabilityShare");
				}
				if (!string.IsNullOrEmpty(shareName))
				{
					ULS.SendTraceTag(17052892U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ConfigureAvailabilityGroup setting availability group file share to {0}", new object[] { shareName });
					this.m_availabilityGroup.FileShare = shareName;
				}
				if (this.m_SqlBackup == null)
				{
					if (string.IsNullOrEmpty(backupLoc))
					{
						backupLoc = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer, "BackupLocation");
					}
					if (!string.IsNullOrEmpty(backupLoc))
					{
						ULS.SendTraceTag(17052893U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "ConfigureAvailabilityGroup setting default backup location to {0}", new object[] { backupLoc });
						this.BackupLocation = backupLoc;
					}
				}
			}
		}

		// Token: 0x17001521 RID: 5409
		// (get) Token: 0x06004CB9 RID: 19641 RVA: 0x00253ABB File Offset: 0x00251CBB
		// (set) Token: 0x06004CBA RID: 19642 RVA: 0x00253ACC File Offset: 0x00251CCC
		internal bool AlwaysOnAG
		{
			get
			{
				return null != this.m_availabilityGroup;
			}
			set
			{
				if (value)
				{
					if (!this.EnsureAvailabilityGroup())
					{
						ULS.SendTraceTag(17052894U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Unable to set AlwaysOnAG for database {0}.", new object[] { this.Name });
						throw new ArgumentException(SPResource.GetString("WrongValue", new object[] { "AlwaysOnAG", "true" }));
					}
				}
				else
				{
					if (null == this.AvailabilityGroup)
					{
						ULS.SendTraceTag(17052895U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "AlwaysOnAG is already off for {0}. Do nothing.", new object[] { this.Name });
						return;
					}
					ULS.SendTraceTag(17052896U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Remove {0} from availability group and deleting secondaries.", new object[] { this.Name });
					this.AvailabilityGroup.RemoveDatabase(this, true);
				}
			}
		}

		// Token: 0x17001522 RID: 5410
		// (get) Token: 0x06004CBB RID: 19643 RVA: 0x00253BA0 File Offset: 0x00251DA0
		// (set) Token: 0x06004CBC RID: 19644 RVA: 0x00253BC0 File Offset: 0x00251DC0
		internal string AvailabilityGroupName
		{
			get
			{
				if (null == this.m_availabilityGroup)
				{
					return null;
				}
				return this.m_availabilityGroup.Name;
			}
			set
			{
				if (null != this.m_availabilityGroup)
				{
					string availabilityGroupName = this.AvailabilityGroupName;
					ULS.SendTraceTag(17052897U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "Cannot set AvailabilityGroupName. It already has a value: {0}", new object[] { availabilityGroupName });
					throw new NotSupportedException(SPResource.GetString("SetterPropertyNotSupportedUsingCurrentValue", new object[] { availabilityGroupName }));
				}
				this.m_availabilityGroup = SPAvailabilityGroup.EnsureInFarm(value, base.Farm);
				this.m_availabilityGroup.EnsureConnectionString(this);
			}
		}

		// Token: 0x17001523 RID: 5411
		// (get) Token: 0x06004CBD RID: 19645 RVA: 0x00253C3E File Offset: 0x00251E3E
		// (set) Token: 0x06004CBE RID: 19646 RVA: 0x00253C46 File Offset: 0x00251E46
		public SPAvailabilityGroup AvailabilityGroup
		{
			get
			{
				return this.m_availabilityGroup;
			}
			set
			{
				this.m_availabilityGroup = value;
			}
		}

		// Token: 0x06004CBF RID: 19647 RVA: 0x00253C50 File Offset: 0x00251E50
		public virtual void Migrate(SPContentDatabase destinationDatabase, ServiceExtensionType serviceType, Guid partitionId, SPDatabaseMigrationOptions migrationOptions)
		{
			if (destinationDatabase == null)
			{
				throw new ArgumentNullException("destinationDatabase");
			}
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (this is SPContentDatabase)
			{
				throw new NotSupportedException(SPResource.GetString("ContentDatabaseNotSupportedException", new object[0]));
			}
			if (this.Status != SPObjectStatus.Online)
			{
				throw new ArgumentException(SPResource.GetString("SourceDatabaseNotOnline", new object[] { this.DisplayName, this.Status }));
			}
			bool flag = true;
			destinationDatabase.ValidateAsMigrationTarget(serviceType, partitionId, migrationOptions, ref flag);
			try
			{
				if (flag)
				{
					SPSiteSubscription spsiteSubscription = destinationDatabase.SiteSubscriptions[partitionId];
					if (spsiteSubscription == null)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString("SiteSubscriptionNotFoundInDestinationDatabase", new object[0]), new object[] { partitionId, destinationDatabase.DisplayName }));
					}
					spsiteSubscription.ValidateAsMigrationTarget(serviceType);
					this.MigrateSiteSubscription(destinationDatabase, spsiteSubscription, serviceType, migrationOptions);
				}
				else
				{
					using (SPSite spsite = new SPSite(partitionId, SPUserToken.SystemAccount))
					{
						spsite.ValidateAsMigrationTarget(serviceType);
						this.MigrateSiteCollection(spsite, serviceType, migrationOptions);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(5309516U, ULSCat.msoulscat_WSS_Database, ex, "Operation failed for Content Database '{0}', {1} with ID '{2}' and service type '{3}'.", new object[]
				{
					destinationDatabase.DisplayName,
					flag ? "SPSiteSubscription" : "SPSite",
					partitionId,
					serviceType
				});
				throw;
			}
		}

		// Token: 0x06004CC0 RID: 19648 RVA: 0x00253DFC File Offset: 0x00251FFC
		internal void MigrateSiteCollection(SPSite targetSite, ServiceExtensionType serviceType, SPDatabaseMigrationOptions migrationOptions)
		{
			this.MigrateServiceType(targetSite.ContentDatabase, serviceType, targetSite.ID, false, migrationOptions);
		}

		// Token: 0x06004CC1 RID: 19649 RVA: 0x00253E14 File Offset: 0x00252014
		internal void MigrateSiteSubscription(SPContentDatabase targetDatabase, SPSiteSubscription targetSubscription, ServiceExtensionType serviceType, SPDatabaseMigrationOptions migrationOptions)
		{
			SPServiceDataMap.SetServiceDataLock(targetSubscription.Id, serviceType, targetDatabase, true);
			try
			{
				this.MigrateServiceType(targetDatabase, serviceType, targetSubscription.Id, true, migrationOptions);
				SPServiceDataMap.SetServiceDataDsn(targetSubscription.Id, serviceType, targetDatabase);
			}
			finally
			{
				try
				{
					SPServiceDataMap.SetServiceDataLock(targetSubscription.Id, serviceType, targetDatabase, false);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(5309517U, ULSCat.msoulscat_WSS_Database, ex, "Failed to unlock SPSiteSubscription with ID = '{0}", new object[] { targetSubscription.Id });
				}
			}
		}

		// Token: 0x06004CC2 RID: 19650 RVA: 0x00253EBC File Offset: 0x002520BC
		private void MigrateServiceType(SPContentDatabase targetDatabase, ServiceExtensionType serviceType, Guid partitionId, bool isSubscription, SPDatabaseMigrationOptions migrationOptions)
		{
			SqlSession session = SqlSession.GetSession(targetDatabase.DatabaseConnectionString);
			bool flag = (migrationOptions & SPDatabaseMigrationOptions.UseLinkedSqlServer) != SPDatabaseMigrationOptions.None;
			if (SPFarm.CheckFlag(ServerDebugFlags.EnableSqlLinkedServerCheckForMigrateServiceType))
			{
				flag = !SPDatabase.AreDatabasesOnTheSameServer(this, targetDatabase);
				if (flag && !this.VerifyLinkedServer(session, this.NormalizedDataSource))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, SPResource.GetString("MissingLinkedServer", new object[0]), new object[] { targetDatabase.NormalizedDataSource }));
				}
			}
			SPContentDatabaseExtension extensionFromServiceType = SPServiceDataMap.GetExtensionFromServiceType(targetDatabase, serviceType);
			if (extensionFromServiceType == null)
			{
				throw new InvalidOperationException(SPResource.GetString("ContentDatabaseExtensionNotFound", new object[] { serviceType, targetDatabase.DisplayName }));
			}
			try
			{
				this.MigrateExtension(targetDatabase, partitionId, isSubscription, migrationOptions, session, flag, extensionFromServiceType);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(5309518U, ULSCat.msoulscat_WSS_Database, ex, "Migration failed for database '{0}', {1} with ID '{2}' and service type '{3}'.", new object[]
				{
					this.DisplayName,
					isSubscription ? "SPSiteSubscription" : "SPSite",
					partitionId,
					serviceType
				});
				if ((migrationOptions & SPDatabaseMigrationOptions.CleanupOnFailure) != SPDatabaseMigrationOptions.None)
				{
					try
					{
						ULS.SendTraceTag(5309519U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Deleting partial data from content database '{0}' for {1} with ID '{2}'.", new object[]
						{
							targetDatabase.DisplayName,
							isSubscription ? "SPSiteSubscription" : "SPSite",
							partitionId
						});
						this.DeletePartitionDataForExtension(partitionId, isSubscription, extensionFromServiceType, session);
					}
					catch (SqlException ex2)
					{
						ULS.SendExceptionTag(5309520U, ULSCat.msoulscat_WSS_Database, ex2, "Unable to delete partition data from the content database '{0}' for {1} with ID '{2}' and service type '{3}'.", new object[]
						{
							this.DisplayName,
							isSubscription ? "SPSiteSubscription" : "SPSite",
							partitionId,
							serviceType
						});
					}
				}
				throw;
			}
		}

		// Token: 0x06004CC3 RID: 19651 RVA: 0x002540C8 File Offset: 0x002522C8
		internal void MigrateExtension(SPContentDatabase targetDatabase, Guid partitionId, bool isSubscription, SPDatabaseMigrationOptions migrationOptions, SqlSession migrationSession, bool needsLinkedServer, SPContentDatabaseExtension extension)
		{
			SPLog instance = SPLog.GetInstance(base.GetType());
			SqlPartitionManager sqlPartitionManager = new SqlPartitionManager(extension.SchemasForVersion, instance);
			SqlPartitionKey sqlPartitionKey = new SqlPartitionKey(partitionId);
			sqlPartitionKey.PartitionType = (isSubscription ? SqlPartitionType.SiteSubscriptionId : SqlPartitionType.SiteId);
			using (new SPMonitoredScope("SPDatabase.Migrate - PreDatabaseMigrate"))
			{
				extension.PreDatabaseMigrate(this, targetDatabase, partitionId, migrationOptions);
			}
			if ((migrationOptions & SPDatabaseMigrationOptions.Overwrite) != SPDatabaseMigrationOptions.None)
			{
				try
				{
					ULS.SendTraceTag(5309521U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Deleting partial data from content database '{0}' for {1} with ID '{2}' because Overwrite parameter was specified.", new object[]
					{
						targetDatabase.DisplayName,
						isSubscription ? "SPSiteSubscription" : "SPSite",
						partitionId
					});
					this.DeletePartitionDataForExtension(partitionId, isSubscription, extension, migrationSession);
				}
				catch (SqlException ex)
				{
					ULS.SendExceptionTag(5309522U, ULSCat.msoulscat_WSS_Database, ex, "Unable to delete partition data from the content database '{0}' for {1} with ID '{2}'.", new object[]
					{
						targetDatabase.DisplayName,
						isSubscription ? "SPSiteSubscription" : "SPSite",
						partitionId
					});
					throw;
				}
			}
			using (new SPMonitoredScope("SPDatabase.Migrate - Migrate"))
			{
				ULS.SendTraceTag(5309523U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Calling SqlPartitioningManager.Migrate with source database '{0}', destination Content database '{1}', partition key '{2}', use linked server '{3}'", new object[] { this.DisplayName, targetDatabase.DisplayName, sqlPartitionKey.StartId, needsLinkedServer });
				sqlPartitionManager.Migrate(migrationSession, this, targetDatabase, sqlPartitionKey, true, needsLinkedServer);
			}
			using (new SPMonitoredScope("SPDatabase.Migrate - PostDatabaseMigrate"))
			{
				extension.PostDatabaseMigrate(this, targetDatabase, partitionId);
			}
		}

		// Token: 0x06004CC4 RID: 19652 RVA: 0x002542A0 File Offset: 0x002524A0
		internal void InvalidateConnectionString()
		{
			this.m_nonSnapshotConnectionString = this.GenerateConnectionStringFromComponents(false, false);
			this.m_upgSnapshotConnectionString = null;
			this.m_readOnlyIntentConnectionString = null;
			this.InvalidateSqlSession();
		}

		// Token: 0x06004CC5 RID: 19653 RVA: 0x002542C4 File Offset: 0x002524C4
		private void InvalidateSqlSession()
		{
			SqlSession sqlSession = Interlocked.Exchange<SqlSession>(ref this.m_nonSnapshotSqlSession, null);
			if (sqlSession != null)
			{
				sqlSession.ClearPool();
			}
			sqlSession = Interlocked.Exchange<SqlSession>(ref this.m_upgSnapshotSqlSession, null);
			if (sqlSession != null)
			{
				sqlSession.ClearPool();
			}
			sqlSession = Interlocked.Exchange<SqlSession>(ref this.m_readOnlyIntentSqlSession, null);
			if (sqlSession != null)
			{
				sqlSession.ClearPool();
			}
		}

		// Token: 0x06004CC6 RID: 19654 RVA: 0x00254313 File Offset: 0x00252513
		public override void Invalidate()
		{
			this.m_VersionsCache = null;
			base.Invalidate();
		}

		// Token: 0x06004CC7 RID: 19655 RVA: 0x00254322 File Offset: 0x00252522
		internal void OverridePasswordByLocalAdministrator(string password)
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin() && !string.IsNullOrEmpty(password))
			{
				this.DboSecureDBCredential.Password = password;
			}
		}

		// Token: 0x06004CC8 RID: 19656 RVA: 0x00254340 File Offset: 0x00252540
		private void EnsureDBCredential(bool bDBOwner)
		{
			string text;
			if (bDBOwner)
			{
				text = "DBOwner";
			}
			else
			{
				text = "DBAccess";
			}
			string text2 = Microsoft.SharePoint.Utilities.SPUtility.ComputeStreamSHA1(Encoding.ASCII.GetBytes(this.Server.Name));
			string text3 = Microsoft.SharePoint.Utilities.SPUtility.ComputeStreamSHA1(Encoding.ASCII.GetBytes(this.Name));
			string text4 = string.Concat(new string[]
			{
				this.Server.Name,
				":",
				text,
				":",
				this.Name
			});
			string text5 = string.Concat(new string[] { text2, ":", text, ":", text3 });
			if (bDBOwner)
			{
				if (!this.ShouldUseFarmLevelCredential && this.m_dboCredentialSettings == null)
				{
					this.m_dboCredentialSettings = base.GetChild<SPSecureDBCredential>(text4);
					if (this.m_dboCredentialSettings == null)
					{
						this.m_dboCredentialSettings = base.GetChild<SPSecureDBCredential>(text5);
						return;
					}
				}
			}
			else if (!this.ShouldUseFarmLevelCredential && this.m_dbaccessCredentialSettings == null)
			{
				this.m_dbaccessCredentialSettings = base.GetChild<SPSecureDBCredential>(text4);
				if (this.m_dbaccessCredentialSettings == null)
				{
					this.m_dbaccessCredentialSettings = base.GetChild<SPSecureDBCredential>(text5);
				}
			}
		}

		// Token: 0x06004CC9 RID: 19657 RVA: 0x00254484 File Offset: 0x00252684
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			SPDatabase.CheckThrottleLevelOverride(base.Farm);
			long num;
			if (!SPDatabase.s_DbVersionCache.TryGetValue(base.Id, out num) || num != base.Version)
			{
				SPDatabase.s_DbVersionCache[base.Id] = base.Version;
			}
			using (new SPMonitoredScope("SPDatabase.OnDeserialization"))
			{
				if (this.ServiceInstance.AuthMode == SPDatabaseServiceInstanceAuth.SqlAuth)
				{
					this.EnsureDBCredential(false);
					this.EnsureDBCredential(true);
					if (this.m_Username != null && (this.m_dboCredentialSettings == null || this.m_dboCredentialSettings.Username == null) && base.Farm != null)
					{
						this.DboSecureDBCredential.Username = this.m_Username;
						if (this.DboSecureDBCredential.EncryptPassword && this.m_EncryptedPassword != null)
						{
							this.DboSecureDBCredential.Password = SPSecureString.ToString(this.m_EncryptedPassword.SecureStringValue);
						}
						else if (this.m_Password != null)
						{
							this.DboSecureDBCredential.Password = this.m_Password;
						}
						this.DbaccessSecureDBCredential.Username = this.m_Username;
						if (this.DbaccessSecureDBCredential.EncryptPassword && this.m_EncryptedPassword != null)
						{
							this.DbaccessSecureDBCredential.Password = SPSecureString.ToString(this.m_EncryptedPassword.SecureStringValue);
						}
						else if (this.m_Password != null)
						{
							this.DbaccessSecureDBCredential.Password = this.m_Password;
						}
						this.m_EncryptedPassword = null;
						this.m_Username = null;
						this.m_Password = null;
						this.DboSecureDBCredential.Update(true);
						this.DbaccessSecureDBCredential.Update(true);
					}
				}
			}
		}

		// Token: 0x06004CCA RID: 19658 RVA: 0x00254654 File Offset: 0x00252854
		internal static void CheckThrottleLevelOverride(SPFarm farm)
		{
		}

		// Token: 0x06004CCB RID: 19659 RVA: 0x00254658 File Offset: 0x00252858
		internal static SqlCommand GetBasicSecurityCommand()
		{
			return new SqlCommand
			{
				CommandText = "declare @user_name sysname select @user_name = SUSER_SNAME(@sid) "
			};
		}

		// Token: 0x06004CCC RID: 19660 RVA: 0x00254678 File Offset: 0x00252878
		internal static SqlParameter BindSidParameter(SqlCommand cmd, SecurityIdentifier sid)
		{
			if (null == sid)
			{
				throw new ArgumentNullException("sid");
			}
			int num = 0;
			if (sid != null)
			{
				num = sid.BinaryLength;
			}
			SqlParameter sqlParameter = cmd.Parameters.Add("@sid", SqlDbType.VarBinary, num);
			byte[] array = new byte[num];
			sid.GetBinaryForm(array, 0);
			sqlParameter.Value = array;
			return sqlParameter;
		}

		// Token: 0x06004CCD RID: 19661 RVA: 0x002546D8 File Offset: 0x002528D8
		internal void ChangeOwner(SecurityIdentifier sid)
		{
			using (SqlCommand basicSecurityCommand = SPDatabase.GetBasicSecurityCommand())
			{
				SqlCommand sqlCommand = basicSecurityCommand;
				sqlCommand.CommandText += "if (@user_name != 'dbo' or @user_name is null) BEGIN if (@user_name is not null) exec sp_revokedbaccess @user_name exec sp_changedbowner @user_name END";
				SPDatabase.BindSidParameter(basicSecurityCommand, sid);
				this.SqlSession.ExecuteNonQuery(basicSecurityCommand);
			}
		}

		// Token: 0x06004CCE RID: 19662 RVA: 0x00254734 File Offset: 0x00252934
		protected internal bool IsRoleMember(string user, string role)
		{
			return SPDatabase.IsRoleMember(user, role, this.AdminSqlSession);
		}

		// Token: 0x06004CCF RID: 19663 RVA: 0x00254744 File Offset: 0x00252944
		internal static bool IsRoleMember(string user, string role, SqlSession connectionSession)
		{
			if (role == null)
			{
				throw new ArgumentNullException("role");
			}
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			bool flag;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				if (connectionSession.IsSqlAzure)
				{
					sqlCommand.CommandText = "select @is_member = case when exists ( select null from sys.database_role_members m inner join dbo.sysusers u on u.uid = m.member_principal_id\r\n                        inner join dbo.sysusers r on r.uid = m.role_principal_id where (r.name = @role_name and r.issqlrole = 1) and (u.name = @user_name and u.issqluser = 1)) then 1 else 0 end";
				}
				else
				{
					sqlCommand.CommandText = "select @is_member = case when exists (select null from dbo.sysmembers m inner join dbo.sysusers u on u.uid = m.memberuid\r\n                        inner join dbo.sysusers r on r.uid = m.groupuid where (r.name = @role_name and r.issqlrole = 1) and (u.sid = SUSER_SID(@user_name))) then 1 else 0 end";
				}
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@is_member", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@role_name", SqlDbType.NVarChar, 128);
				sqlParameter2.Value = role;
				SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@user_name", SqlDbType.NVarChar, 128);
				sqlParameter3.Value = user;
				connectionSession.ExecuteNonQuery(sqlCommand);
				flag = 1 == (int)sqlParameter.Value;
			}
			return flag;
		}

		// Token: 0x06004CD0 RID: 19664 RVA: 0x00254828 File Offset: 0x00252A28
		private bool IsUserExists(string user, out bool IsDbouser)
		{
			bool flag = false;
			IsDbouser = false;
			SqlSession sqlSession = this.SqlSession;
			flag = SPDatabase.IsUserExists(user, sqlSession);
			if (!flag && this.IsSqlAzure)
			{
				sqlSession = this.ServiceInstance.GetMasterSession(true);
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					sqlCommand.CommandType = CommandType.Text;
					sqlCommand.CommandText = "select @user_exists = case when exists (select 1 from sys.database_principals p\r\n                            inner join sys.databases d on (p.sid = owner_sid) where d.name = @dbname and p.name = @username) then 1 else 0 end";
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@user_exists", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.Output;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@dbname", SqlDbType.NVarChar, 128);
					sqlParameter2.Value = this.Name;
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@username", SqlDbType.NVarChar, 128);
					sqlParameter3.Value = user;
					sqlSession.ExecuteNonQuery(sqlCommand);
					flag = 1 == (int)sqlParameter.Value;
					if (flag)
					{
						IsDbouser = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x06004CD1 RID: 19665 RVA: 0x0025491C File Offset: 0x00252B1C
		internal static bool IsUserExists(string user, SqlSession connectionSession)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			bool flag;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = "select @user_exists = case when exists (select 1 from  dbo.sysusers as u  where (u.name = @user_name)) then 1 else 0 end";
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@user_exists", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@user_name", SqlDbType.NVarChar, 128);
				sqlParameter2.Value = user;
				connectionSession.ExecuteNonQuery(sqlCommand);
				flag = 1 == (int)sqlParameter.Value;
			}
			return flag;
		}

		// Token: 0x06004CD2 RID: 19666 RVA: 0x002549BC File Offset: 0x00252BBC
		private void CreateAzureUser(string user)
		{
			SqlSession sqlSession = this.SqlSession;
			SPDatabase.CreateAzureUser(user, sqlSession);
		}

		// Token: 0x06004CD3 RID: 19667 RVA: 0x002549D8 File Offset: 0x00252BD8
		internal static void CreateAzureUser(string user, SqlSession connectionSession)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "CREATE USER  {0} FOR LOGIN  {0};", new object[] { SqlSession.QuoteIdentifier(user) });
				try
				{
					connectionSession.ExecuteNonQuery(sqlCommand);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(960000627U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to add  the user {0} access.The following information was provided with this error: {1}", new object[] { user, ex.Message });
					throw;
				}
			}
		}

		// Token: 0x06004CD4 RID: 19668 RVA: 0x00254A88 File Offset: 0x00252C88
		private static void CreateAzureContainedDatabaseUser(string user, string password, SqlSession connectionSession)
		{
			if (string.IsNullOrWhiteSpace(user))
			{
				throw new ArgumentNullException("user");
			}
			if (string.IsNullOrWhiteSpace(password))
			{
				throw new ArgumentNullException("password");
			}
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "\r\n                                                            IF (Exists  (select * from  sys.database_principals roles where name = '{0}' and type ='S' and authentication_type = 1 ))\r\n                                                            Begin\r\n                                                                RETURN -- We should not drop these users because they could inherit schemas. We will keep the user as a instance level user.\r\n                                                            End\r\n\r\n                                                            IF (Not Exists(select * from sys.database_principals roles where name = '{0}' and type = 'S'))\r\n                                                            BEGIN\r\n                                                                CREATE USER [{0}] WITH PASSWORD = '{1}';\r\n                                                            END\r\n                                                            ELSE\r\n                                                            BEGIN\r\n                                                                DECLARE @DatabaseIsContinousCopyTarget bit\r\n                                                                SELECT @DatabaseIsContinousCopyTarget = is_target_role FROM sys.dm_continuous_copy_status\r\n                                                                IF (@DatabaseIsContinousCopyTarget = 1)\r\n                                                                BEGIN\r\n                                                                    -- User has been created in the source database.\r\n                                                                    RETURN\r\n                                                                END\r\n                                                                Alter USER [{0}] With PASSWORD = '{1}';\r\n                                                            END", new object[] { user, password });
				try
				{
					connectionSession.ExecuteNonQuery(sqlCommand);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19207824U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to add the contained user {0} access.The following information was provided with this error: {1}", new object[] { user, ex.Message });
					throw;
				}
			}
		}

		// Token: 0x06004CD5 RID: 19669 RVA: 0x00254B50 File Offset: 0x00252D50
		internal void DropAzureUser(string user)
		{
			SqlSession sqlSession = this.SqlSession;
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (!this.m_IsSqlAzure)
			{
				return;
			}
			if (string.Compare(user, this.Username, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(user, this.DBAccessUsername, StringComparison.OrdinalIgnoreCase) == 0)
			{
				throw new SPException("this user are still in use.");
			}
			SPDatabase.DropAzureUser(user, sqlSession);
		}

		// Token: 0x06004CD6 RID: 19670 RVA: 0x00254BAC File Offset: 0x00252DAC
		internal static void DropAzureUser(string user, SqlSession connectionSession)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (SPDatabase.IsUserExists(user, connectionSession))
			{
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					sqlCommand.CommandType = CommandType.Text;
					sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "DROP USER  {0};", new object[] { SqlSession.QuoteIdentifier(user) });
					try
					{
						connectionSession.ExecuteNonQuery(sqlCommand);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(6907970U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to drop  the user {0}.The following information was provided with this error: {1}", new object[] { user, ex.Message });
						throw;
					}
				}
			}
		}

		// Token: 0x06004CD7 RID: 19671 RVA: 0x00254C64 File Offset: 0x00252E64
		public void AddLogon(string username, SecureString securePassword, string role)
		{
			this.AddLogon(username, securePassword, role, true);
		}

		// Token: 0x06004CD8 RID: 19672 RVA: 0x00254C70 File Offset: 0x00252E70
		public void AddLogon(string username, SecureString securePassword, string role, bool ensureUserExists)
		{
			this.AddLogon(username, securePassword, role, ensureUserExists, true);
		}

		// Token: 0x06004CD9 RID: 19673 RVA: 0x00254C80 File Offset: 0x00252E80
		public void AddLogon(string username, SecureString securePassword, string role, bool ensureUserExists, bool ensurePermissions)
		{
			bool flag = false;
			if (!base.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			if (this.Username == null || !this.m_IsSqlAzure)
			{
				ULS.SendTraceTag(3446276U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "this method should only work for SQL Azure DBs");
				return;
			}
			if (string.IsNullOrEmpty(username))
			{
				throw new ArgumentNullException("username");
			}
			string text = SPSecureString.ToString(securePassword);
			if (string.IsNullOrEmpty(text) && ensureUserExists)
			{
				throw new ArgumentNullException("securePassword");
			}
			ULS.SendTraceTag(3446277U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Add the DB Access User Login to  the database {0} on the server {1} . UserName {2}", new object[]
			{
				this.Name,
				this.Server.Name,
				username
			});
			if (ensureUserExists)
			{
				bool flag2 = false;
				if (role == "db_owner")
				{
					flag2 = true;
				}
				this.ServiceInstance.EnsureSQLAuthUser(username, securePassword, flag2);
			}
			if (ensurePermissions)
			{
				if (!SPKillSwitch.IsActivated(Guid.Parse("1c73bdc0-8486-419e-a0d8-279faf6dc974"), "03/23/2016", "Move To Contained Logons"))
				{
					this.GrantAccessAndCreateContainedDatabaseUser(username, text, role, ensureUserExists);
				}
				else if ((!(role == "db_owner") || !(this.DboSecureDBCredential.Username == username)) && (!(role == "SPDataAccess") || !(this.DbaccessSecureDBCredential.Username == username)))
				{
					this.GrantAccess(username, role);
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				if (role == "db_owner" && !this.ShouldUseFarmLevelCredential)
				{
					this.DboSecureDBCredential.Username = username;
					this.DboSecureDBCredential.Password = text;
					this.DboSecureDBCredential.Update();
					flag = true;
				}
				else if (role == "SPDataAccess" && !this.ShouldUseFarmLevelCredential)
				{
					this.DbaccessSecureDBCredential.Username = username;
					this.DbaccessSecureDBCredential.Password = text;
					this.DbaccessSecureDBCredential.Update();
					flag = true;
				}
			}
			if (flag)
			{
				base.Update();
				this.InvalidateConnectionString();
			}
		}

		// Token: 0x06004CDA RID: 19674 RVA: 0x00254E68 File Offset: 0x00253068
		private void AddAzureUserToRole(string user, string role)
		{
			SqlSession adminSqlSession = this.AdminSqlSession;
			SPDatabase.AddAzureUserToRole(user, role, adminSqlSession);
		}

		// Token: 0x06004CDB RID: 19675 RVA: 0x00254E84 File Offset: 0x00253084
		internal static void AddAzureUserToRole(string user, string role, SqlSession connectionSession)
		{
			if (role == null)
			{
				throw new ArgumentNullException("role");
			}
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (SPDatabase.IsRoleMember(user, role, connectionSession))
			{
				return;
			}
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = "exec sp_addrolemember @role_name, @user_name";
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@role_name", SqlDbType.NVarChar, 128);
				sqlParameter.Value = role;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@user_name", SqlDbType.NVarChar, 128);
				sqlParameter2.Value = user;
				try
				{
					connectionSession.ExecuteNonQuery(sqlCommand);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(3446279U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to add the user {0} to role {1}.The following information was provided with this error: {2}", new object[] { user, role, ex.Message });
					throw;
				}
			}
		}

		// Token: 0x06004CDC RID: 19676 RVA: 0x00254F78 File Offset: 0x00253178
		internal void EnsureAccess(string user, string role)
		{
			if (!this.IsRoleMember(user, role))
			{
				this.GrantAccess(user, role);
			}
		}

		// Token: 0x06004CDD RID: 19677 RVA: 0x00254F8C File Offset: 0x0025318C
		internal static bool IsCurrentUserSqlSecurityAdmin(SqlSession session)
		{
			bool flag = true;
			if (session.IsSqlAzure)
			{
				ULS.SendTraceTag(1802057338U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SQL Azure: responding true to IsCurrentUserSqlSecurityAdmin unconditionally");
				return true;
			}
			using (SqlCommand sqlCommand = new SqlCommand("sp_validatelogins"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				try
				{
					session.ExecuteReader(sqlCommand);
				}
				catch (SqlException)
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x06004CDE RID: 19678 RVA: 0x00255008 File Offset: 0x00253208
		protected internal void GrantAccess(SecurityIdentifier sid)
		{
			this.GrantAccess(sid, null);
		}

		// Token: 0x06004CDF RID: 19679 RVA: 0x00255014 File Offset: 0x00253214
		internal void GrantAccess(string username, string role)
		{
			if (this.IsSqlAzure)
			{
				bool flag = false;
				if (!this.IsUserExists(username, out flag))
				{
					this.CreateAzureUser(username);
				}
				if (!flag && !this.IsRoleMember(username, role))
				{
					this.AddAzureUserToRole(username, role);
					return;
				}
			}
			else if (!this.SqlSession.IsSqlIntegratedSecurity)
			{
				if (!SPDatabase.IsUserExists(username, this.AdminSqlSession))
				{
					SPDatabase.CreateAzureUser(username, this.AdminSqlSession);
				}
				if (!this.IsRoleMember(username, role))
				{
					this.AddAzureUserToRole(username, role);
					return;
				}
			}
			else
			{
				NTAccount ntaccount = new NTAccount(username);
				SecurityIdentifier securityIdentifier = (SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier));
				this.GrantAccess(securityIdentifier, role);
			}
		}

		// Token: 0x06004CE0 RID: 19680 RVA: 0x002550B2 File Offset: 0x002532B2
		internal void GrantAccessAndCreateContainedDatabaseUser(string username, string password, string role, bool ensureLogon)
		{
			SPDatabase.GrantAccessAndCreateContainedDatabaseUser(username, password, role, ensureLogon, this.AdminSqlSession);
		}

		// Token: 0x06004CE1 RID: 19681 RVA: 0x002550C4 File Offset: 0x002532C4
		internal static void GrantAccessAndCreateContainedDatabaseUser(string username, string password, string role, bool ensureLogon, SqlSession sqlSession)
		{
			if (ensureLogon)
			{
				SPDatabase.CreateAzureContainedDatabaseUser(username, password, sqlSession);
			}
			else
			{
				ULS.SendTraceTag(18917184U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "We are not creating the user since the password was null.", new object[] { username });
			}
			if (!SPDatabase.IsRoleMember(username, role, sqlSession))
			{
				SPDatabase.AddAzureUserToRole(username, role, sqlSession);
			}
		}

		// Token: 0x06004CE2 RID: 19682 RVA: 0x00255118 File Offset: 0x00253318
		internal void GrantAccess(WellKnownSidType sidType, string role)
		{
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(sidType, null);
			this.GrantAccess(securityIdentifier, role);
		}

		// Token: 0x06004CE3 RID: 19683 RVA: 0x00255138 File Offset: 0x00253338
		protected internal void GrantAccess(SecurityIdentifier sid, string role)
		{
			ULS.SendTraceTag(959722610U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Adding {0} to the role, {1}, in the database, {2}.", new object[]
			{
				sid.ToString(),
				role,
				this.Name
			});
			if (!string.IsNullOrEmpty(this.Username))
			{
				ULS.SendTraceTag(946108775U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0} will not be granted access to the {1} database because the database is configured to use sql authentication.", new object[]
				{
					sid.ToString(),
					this.Name
				});
				return;
			}
			using (SqlCommand basicSecurityCommand = SPDatabase.GetBasicSecurityCommand())
			{
				SqlCommand sqlCommand = basicSecurityCommand;
				sqlCommand.CommandText += "if (@user_name is not null) exec sp_grantlogin @user_name declare @db_user_name sysname select @db_user_name = name from sysusers where sid = @sid if (@db_user_name is null and @user_name is not null) begin exec sp_grantdbaccess @user_name, @db_user_name output if (@db_user_name is not null) begin declare @grant varchar(100) set @grant = 'Grant connect to [' + @db_user_name + ']' exec(@grant) end end ";
				SPDatabase.BindSidParameter(basicSecurityCommand, sid);
				if (role != null)
				{
					SqlCommand sqlCommand2 = basicSecurityCommand;
					sqlCommand2.CommandText += "if (@db_user_name is not null) AND not user_id(@db_user_name) in (1,0,3,4) AND (IsNull((select is_rolemember(@role,  @db_user_name)),0) = 0) exec sp_addrolemember @role, @db_user_name ";
					SqlParameter sqlParameter = basicSecurityCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
					sqlParameter.Value = role;
				}
				try
				{
					this.SqlSession.ExecuteNonQuery(basicSecurityCommand);
				}
				catch (Exception ex)
				{
					string text;
					try
					{
						text = sid.Translate(typeof(NTAccount)).Value;
					}
					catch
					{
						text = sid.Value;
					}
					ULS.SendTraceTag(3446280U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to grant the user {0} access to the {1} database on the SQL server, {2}.  This may be expected if the caller does not have permission to perform this operation in sql server or if the database is read-only.  To ensure that SharePoint functions correctly, manually grant this user access to the database before performing this operation. {3} The following information was provided with this error: {4}", new object[]
					{
						text,
						this.Name,
						this.ServiceInstance.NormalizedDataSource,
						string.IsNullOrEmpty(role) ? string.Empty : (" The user must also be granted access to the " + role + " group in the database. "),
						ex.Message
					});
				}
			}
		}

		// Token: 0x06004CE4 RID: 19684 RVA: 0x002552F4 File Offset: 0x002534F4
		internal void RevokeAccess(SecurityIdentifier sid)
		{
			if (!string.IsNullOrEmpty(this.Username))
			{
				ULS.SendTraceTag(946108776U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0} access to the {1} database will not be revoked because the database is configured to use sql authentication.", new object[] { sid, this.Name });
				return;
			}
			using (SqlCommand basicSecurityCommand = SPDatabase.GetBasicSecurityCommand())
			{
				SqlCommand sqlCommand = basicSecurityCommand;
				sqlCommand.CommandText += "declare @db_user_name sysname select @db_user_name = name from sysusers where sid = SUSER_SID(@user_name) if (@db_user_name is not null and @db_user_name != 'dbo') exec sp_revokedbaccess @db_user_name ";
				SPDatabase.BindSidParameter(basicSecurityCommand, sid);
				this.SqlSession.ExecuteNonQuery(basicSecurityCommand);
			}
		}

		// Token: 0x06004CE5 RID: 19685 RVA: 0x00255388 File Offset: 0x00253588
		protected internal void DropRoleMember(SecurityIdentifier sid, string role)
		{
			if (!string.IsNullOrEmpty(this.Username))
			{
				ULS.SendTraceTag(2158936U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0} will not be removed from the role, {1}, in the database, {2}, because the database is configured to use sql authentication.", new object[]
				{
					sid.ToString(),
					role,
					this.Name
				});
				return;
			}
			using (SqlCommand basicSecurityCommand = SPDatabase.GetBasicSecurityCommand())
			{
				if (role != null)
				{
					SqlCommand sqlCommand = basicSecurityCommand;
					sqlCommand.CommandText += "declare @db_user_name sysname, @userId int, @roleId int select @db_user_name = name from sysusers where sid = SUSER_SID(@user_name) if (@db_user_name is not null) select top 1 @userId = principal_id from sys.database_principals where name = @db_user_name if (@role is not null) select top 1 @roleId = principal_id from sys.database_principals where name = @role if (@userId is not null and @roleId is not null and exists(select top 1 1 from sys.database_role_members where role_principal_id = @roleId and member_principal_id = @userId) and not exists(select top 1 1 where @userId = 1 and @roleId = 16384)) exec sp_droprolemember @role, @db_user_name ";
					SPDatabase.BindSidParameter(basicSecurityCommand, sid);
					SqlParameter sqlParameter = basicSecurityCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
					sqlParameter.Value = role;
					this.SqlSession.ExecuteNonQuery(basicSecurityCommand);
				}
			}
		}

		// Token: 0x06004CE6 RID: 19686 RVA: 0x00255448 File Offset: 0x00253648
		internal static List<string> ListShellAccessRoleMembers(SPDatabase database)
		{
			List<string> list = new List<string>();
			if (null != database)
			{
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					sqlCommand.CommandType = CommandType.Text;
					sqlCommand.CommandText = "select u.name from dbo.sysmembers m\r\n                    inner join dbo.sysusers u\r\n                    on u.uid = m.memberuid\r\n                    inner join dbo.sysusers r on r.uid = m.groupuid\r\n                    where (r.name = @role_name and r.issqlrole = 1)";
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@role_name", SqlDbType.NVarChar, 128);
					sqlParameter.Value = SPConstants.ShellAccessRole;
					using (SqlDataReader sqlDataReader = database.SqlSession.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							object obj = sqlDataReader["name"];
							if (DBNull.Value != obj)
							{
								string text = obj as string;
								if (!string.IsNullOrEmpty(text))
								{
									list.Add(text);
								}
							}
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06004CE7 RID: 19687 RVA: 0x00255520 File Offset: 0x00253720
		internal void GrantRolePermissions(string role, string roleMember)
		{
			if (role == null)
			{
				throw new ArgumentNullException("role");
			}
			if (roleMember == null)
			{
				throw new ArgumentNullException("roleMember");
			}
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = "exec @add_result = sp_addrolemember @role,@roleMember";
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@roleMember", SqlDbType.NVarChar, 128);
				sqlParameter.Value = roleMember;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
				sqlParameter2.Value = role;
				SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@add_result", SqlDbType.Int);
				sqlParameter3.Direction = ParameterDirection.Output;
				this.SqlSession.ExecuteNonQuery(sqlCommand);
				if (DBNull.Value != sqlParameter3.Value && (int)sqlParameter3.Value != 0)
				{
					ULS.SendTraceTag(1718514996U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to add the role member {0} to role '{1}' in database '{2}'.", new object[] { sqlParameter.Value, sqlParameter2.Value, this.Name });
				}
			}
		}

		// Token: 0x06004CE8 RID: 19688 RVA: 0x0025563C File Offset: 0x0025383C
		internal void DropRoleMember(string user, string role)
		{
			if (role == null)
			{
				throw new ArgumentNullException("role");
			}
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			ULS.SendTraceTag(1718514997U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Dropping user '{0}' from role '{1}' in database '{2}'.", new object[] { user, role, this.Name });
			if (this.IsSqlAzure)
			{
				bool flag = false;
				if (this.IsUserExists(user, out flag) && !flag)
				{
					using (SqlCommand sqlCommand = new SqlCommand())
					{
						sqlCommand.CommandType = CommandType.Text;
						sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "exec sp_droprolemember {0}, {1};", new object[]
						{
							SqlSession.QuoteIdentifier(role),
							SqlSession.QuoteIdentifier(user)
						});
						try
						{
							this.SqlSession.ExecuteNonQuery(sqlCommand);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(3699271U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to remove  the user {0}  from role {1} in the {2} database on the SQL server, {3}.The following information was provided with this error: {4}", new object[]
							{
								user,
								role,
								this.Name,
								this.ServiceInstance.NormalizedDataSource,
								ex.Message
							});
							throw;
						}
					}
				}
			}
			user = AdvApi.GetNT4AccountName(user);
			using (SqlCommand sqlCommand2 = new SqlCommand())
			{
				sqlCommand2.CommandType = CommandType.Text;
				sqlCommand2.CommandText = "declare @db_user_name sysname\r\n                                            select @db_user_name = name from dbo.sysusers where sid = SUSER_SID(@user_name)\r\n                                            if not user_id(@db_user_name) in (1,0,3,4)\r\n                                            exec @drop_result = sp_droprolemember @role, @db_user_name";
				SqlParameter sqlParameter = sqlCommand2.Parameters.Add("@user_name", SqlDbType.NVarChar, 128);
				sqlParameter.Value = user;
				SqlParameter sqlParameter2 = sqlCommand2.Parameters.Add("@role", SqlDbType.NVarChar, 128);
				sqlParameter2.Value = role;
				SqlParameter sqlParameter3 = sqlCommand2.Parameters.Add("@drop_result", SqlDbType.Int);
				sqlParameter3.Direction = ParameterDirection.Output;
				this.SqlSession.ExecuteNonQuery(sqlCommand2);
				if (DBNull.Value != sqlParameter3.Value && (int)sqlParameter3.Value != 0)
				{
					ULS.SendTraceTag(1718514998U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to drop the user {0} from role '{1}' in database '{2}'.", new object[] { role, this.Name });
				}
			}
		}

		// Token: 0x06004CE9 RID: 19689 RVA: 0x00255870 File Offset: 0x00253A70
		internal void GrantServerAccess(SecurityIdentifier sid, string role)
		{
			if (role == null)
			{
				throw new ArgumentNullException("role");
			}
			if (!string.IsNullOrEmpty(this.Username))
			{
				ULS.SendTraceTag(946108777U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0} will not be granted access to the {1} database because the database is configured to use sql authentication.", new object[] { sid, this.Name });
				return;
			}
			SPDatabase.ExecuteGrantServerAccess(this.SqlSession, sid, role);
			SPAvailabilityGroup availabilityGroup = this.AvailabilityGroup;
			if (null != availabilityGroup)
			{
				availabilityGroup.GrantReplicasAccess(sid, role);
			}
		}

		// Token: 0x06004CEA RID: 19690 RVA: 0x002558EC File Offset: 0x00253AEC
		internal static void ExecuteGrantServerAccess(SqlSession sess, SecurityIdentifier sid, string role)
		{
			using (SqlCommand basicSecurityCommand = SPDatabase.GetBasicSecurityCommand())
			{
				SqlCommand sqlCommand = basicSecurityCommand;
				sqlCommand.CommandText += "if (@user_name is not null) exec sp_addsrvrolemember @user_name, @role ";
				SPDatabase.BindSidParameter(basicSecurityCommand, sid);
				SqlParameter sqlParameter = basicSecurityCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
				sqlParameter.Value = role;
				try
				{
					sess.ExecuteNonQuery(basicSecurityCommand);
				}
				catch (Exception ex)
				{
					string text;
					try
					{
						text = sid.Translate(typeof(NTAccount)).Value;
					}
					catch
					{
						text = sid.Value;
					}
					string connectionStringForLogging = SqlSession.GetConnectionStringForLogging(sess.ConnectionString);
					ULS.SendTraceTag(960000628U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "An error occured while trying to add the user {0} to the {1} role on the sql connection, {2}.  This may be expected if the caller does not have permission to perform this operation in sql server.  Some features such as content database creation and credential management may not work until this user is manually added to these roles.   The following information was provided with this error: {3}", new object[] { text, role, connectionStringForLogging, ex.Message });
				}
			}
		}

		// Token: 0x06004CEB RID: 19691 RVA: 0x002559E8 File Offset: 0x00253BE8
		internal void GrantTableAccess(string user, string table, string operation)
		{
			if (!string.IsNullOrEmpty(this.Username))
			{
				ULS.SendTraceTag(946108778U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "{0} will not be granted {1} access to table {2} in the {3} database because the database is configured to use sql authentication.", new object[] { user, operation, table, this.Name }) });
				return;
			}
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.AppendQuery("GRANT ");
				spsqlCommand.AppendQuery(operation);
				spsqlCommand.AppendQuery(" ON ");
				spsqlCommand.AppendQuotedIdentifier(table);
				spsqlCommand.AppendQuery(" TO ");
				spsqlCommand.AppendQuotedIdentifier(user);
				this.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06004CEC RID: 19692 RVA: 0x00255ABC File Offset: 0x00253CBC
		internal void GrantStoredProcedureAccess(string role, string storedProcedure)
		{
			if (!string.IsNullOrEmpty(this.Username))
			{
				ULS.SendTraceTag(930362982U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "{0} will not be granted access to the stored procedure {1} in the {2} database because the database is configured to use sql authentication.", new object[] { role, storedProcedure, this.Name }) });
				return;
			}
			SPDatabase.GrantStoredProcedureAccess(role, storedProcedure, this.SqlSession);
		}

		// Token: 0x06004CED RID: 19693 RVA: 0x00255B2D File Offset: 0x00253D2D
		internal void GrantExecuteAccess(string userName)
		{
			SPDatabase.GrantExecuteAccess(userName, this.SqlSession);
		}

		// Token: 0x06004CEE RID: 19694 RVA: 0x00255B3C File Offset: 0x00253D3C
		internal void GrantTableValuedParameterAccess(string role, string tvp)
		{
			if (!string.IsNullOrEmpty(this.Username))
			{
				ULS.SendTraceTag(591382U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "{0} will not be granted access to the table valued parameter {1} in the {2} database because the database is configured to use sql authentication.", new object[] { role, tvp, this.Name }) });
				return;
			}
			SPDatabase.GrantTableValuedParameterAccess(role, tvp, this.SqlSession);
		}

		// Token: 0x06004CEF RID: 19695 RVA: 0x00255BB0 File Offset: 0x00253DB0
		internal void GrantTableSelectAccess(string role, string table)
		{
			if (!string.IsNullOrEmpty(this.Username))
			{
				ULS.SendTraceTag(1633773106U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "{0} will not be granted access to SELECT from TABLE {1} in the {2} database because the database is configured to use sql authentication.", new object[] { role, table, this.Name }) });
				return;
			}
			SPDatabase.GrantTableSelectAccess(role, table, this.SqlSession);
		}

		// Token: 0x06004CF0 RID: 19696 RVA: 0x00255C24 File Offset: 0x00253E24
		internal bool HasServerPermission(SecurityIdentifier sid, string permission)
		{
			bool flag = false;
			if (sid == null)
			{
				throw new ArgumentNullException("Sid is null");
			}
			if (permission == null)
			{
				throw new ArgumentNullException("Permission is null");
			}
			NTAccount ntaccount = (NTAccount)sid.Translate(typeof(NTAccount));
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.AppendQuery("BEGIN TRAN ;");
				spsqlCommand.AppendQuery("EXECUTE AS LOGIN=");
				spsqlCommand.AppendLiteral(ntaccount.Value);
				spsqlCommand.AppendQuery("; SELECT @has_permission=Has_Perms_By_Name(NULL, NULL,");
				spsqlCommand.AppendLiteral(permission);
				spsqlCommand.AppendQuery("); REVERT;");
				spsqlCommand.AppendQuery("COMMIT");
				SqlParameter sqlParameter = spsqlCommand.Parameters.Add("@has_permission", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				this.SqlSession.ExecuteNonQuery(spsqlCommand);
				flag = 1 == (int)sqlParameter.Value;
			}
			return flag;
		}

		// Token: 0x06004CF1 RID: 19697 RVA: 0x00255D14 File Offset: 0x00253F14
		internal bool IsBeingBackedUp()
		{
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand("\r\n                    SELECT\r\n                        COUNT(*)\r\n                    FROM\r\n                        sys.dm_exec_requests as ER\r\n                    WHERE\r\n                       ER.database_id = DB_ID() AND\r\n                       ER.command like N'backup%' collate Latin1_General_100_CI_AS_KS_WS"))
				{
					sqlCommand.CommandType = CommandType.Text;
					using (SqlDataReader sqlDataReader = this.SqlSession.ExecuteReader(sqlCommand))
					{
						if (sqlDataReader.Read() && sqlDataReader.GetInt32(0) > 0)
						{
							return true;
						}
					}
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x06004CF2 RID: 19698 RVA: 0x00255DA0 File Offset: 0x00253FA0
		internal static bool GetDatabaseSpaceInMB(SPDatabase database, out double dbSize, out double unusedSpace)
		{
			return SPDatabase.GetDatabaseSpaceInMB(database.SqlSession, database.ConnectionString, out dbSize, out unusedSpace);
		}

		// Token: 0x06004CF3 RID: 19699 RVA: 0x00255DB5 File Offset: 0x00253FB5
		internal static bool GetDatabaseSpaceInMB(SqlSession session, SqlConnectionStringBuilder connectionString, out double dbSize, out double unusedSpace)
		{
			return SPDatabase.GetDatabaseSpaceInMB(session, connectionString.ToString(), out dbSize, out unusedSpace);
		}

		// Token: 0x06004CF4 RID: 19700 RVA: 0x00255DC5 File Offset: 0x00253FC5
		internal static bool GetDatabaseSpaceInMB(SqlSession session, SafeSqlConnectionStringBuilder connectionString, out double dbSize, out double unusedSpace)
		{
			return SPDatabase.GetDatabaseSpaceInMB(session, connectionString.ToString(), out dbSize, out unusedSpace);
		}

		// Token: 0x06004CF5 RID: 19701 RVA: 0x00255DD8 File Offset: 0x00253FD8
		private static bool GetDatabaseSpaceInMB(SqlSession session, string connectionString, out double dbSize, out double unusedSpace)
		{
			dbSize = 0.0;
			unusedSpace = 0.0;
			using (SqlCommand sqlCommand = new SqlCommand(session.IsSqlAzure ? "\r\n            select\r\n                   convert(float,sum(reserved_page_count) * 8.0 / 1024.0),\r\n                   convert(float,(sum(reserved_page_count) - sum(used_Page_count))*8.0/1024.0)\r\n            from\r\n                  sys.dm_db_partition_stats" : "\r\n            declare @pages bigint\r\n                    ,@dbsize bigint\r\n                    ,@logsize bigint\r\n                    ,@reservedpages  bigint\r\n                    ,@usedpages  bigint\r\n\r\n            select @dbsize = sum(convert(bigint,case when status & 64 = 0 then size else 0 end))\r\n            , @logsize = sum(convert(bigint,case when status & 64 <> 0 then size else 0 end))\r\n            from dbo.sysfiles\r\n\r\n            select @reservedpages = sum(a.total_pages),\r\n                   @usedpages = sum(a.used_pages),\r\n                   @pages = sum(\r\n                   CASE\r\n                        When it.internal_type IN (202,204) Then 0\r\n                        When a.type <> 1 Then a.used_pages\r\n                        When p.index_id < 2 Then a.data_pages\r\n                        Else 0\r\n                   END\r\n                )\r\n            from sys.partitions p join sys.allocation_units a on p.partition_id = a.container_id\r\n            left join sys.internal_tables it on p.object_id = it.object_id\r\n\r\n            select\r\n                 convert(float,(@dbsize + @logsize)* 8192.0 / 1048576.0),\r\n                 convert(float, case when @dbsize >= @reservedpages then\r\n                (@dbsize - @reservedpages) * 8192.0 / 1048576 else 0 end)"))
			{
				sqlCommand.CommandType = CommandType.Text;
				try
				{
					using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
							dbSize = sqlDataReader.GetDouble(0);
							unusedSpace = sqlDataReader.GetDouble(1);
						}
					}
					return true;
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(1698259572U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "An error occured while checking the space used by the database, {0}. The size of this database will not be checked at this time.  Exception detail: {1}", new object[]
					{
						SqlSession.GetConnectionStringForLogging(connectionString),
						ex.Message
					});
				}
			}
			return false;
		}

		// Token: 0x06004CF6 RID: 19702 RVA: 0x00255EC0 File Offset: 0x002540C0
		internal static bool GetAutoGrowthSizeInMB(SPDatabase database, out double growthSize)
		{
			growthSize = 0.0;
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand("SELECT IS_PERCENT_GROWTH, SIZE, GROWTH FROM sys.database_files"))
				{
					sqlCommand.CommandType = CommandType.Text;
					using (SqlDataReader sqlDataReader = database.SqlSession.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							bool boolean = sqlDataReader.GetBoolean(0);
							double num = (double)sqlDataReader.GetInt32(1);
							num = num * 8.0 / 1024.0;
							double num2 = (double)sqlDataReader.GetInt32(2);
							if (boolean)
							{
								growthSize += num * num2 / 100.0;
							}
							else
							{
								growthSize += num2 * 8.0 / 1024.0;
							}
						}
						return true;
					}
				}
			}
			catch (SqlException ex)
			{
				ULS.SendTraceTag(1698259573U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "An error occured while getting the autogrowth size, {0}. Exception detail: {1}", new object[]
				{
					SqlSession.GetConnectionStringForLogging(database.ConnectionString.ToString()),
					ex.Message
				});
			}
			return false;
		}

		// Token: 0x06004CF7 RID: 19703 RVA: 0x00255FF0 File Offset: 0x002541F0
		internal static void GrantStoredProcedureAccess(string role, string storedProcedure, SqlSession session)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.AppendQuery("GRANT EXECUTE ON ");
				spsqlCommand.AppendQuotedIdentifier(storedProcedure);
				spsqlCommand.AppendQuery(" TO ");
				spsqlCommand.AppendQuotedIdentifier(role);
				session.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06004CF8 RID: 19704 RVA: 0x00256050 File Offset: 0x00254250
		internal static void GrantExecuteAccess(string userName, SqlSession session)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.AppendQuery("GRANT EXECUTE ");
				spsqlCommand.AppendQuery(" TO ");
				spsqlCommand.AppendQuotedIdentifier(userName);
				session.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06004CF9 RID: 19705 RVA: 0x002560AC File Offset: 0x002542AC
		internal static void GrantTableValuedParameterAccess(string role, string tvp, SqlSession session)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.AppendQuery("GRANT EXECUTE ON TYPE::");
				spsqlCommand.AppendQuotedIdentifier(tvp);
				spsqlCommand.AppendQuery(" TO ");
				spsqlCommand.AppendQuotedIdentifier(role);
				session.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06004CFA RID: 19706 RVA: 0x0025610C File Offset: 0x0025430C
		internal static void GrantTableSelectAccess(string role, string table, SqlSession session)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.AppendQuery("GRANT SELECT ON ");
				spsqlCommand.AppendQuery(table);
				spsqlCommand.AppendQuery(" TO ");
				spsqlCommand.AppendQuery(role);
				session.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06004CFB RID: 19707 RVA: 0x0025616C File Offset: 0x0025436C
		internal static void GrantTableFullAccess(string role, string table, SqlSession session)
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.AppendQuery("GRANT ALL ON ");
				spsqlCommand.AppendQuery(table);
				spsqlCommand.AppendQuery(" TO ");
				spsqlCommand.AppendQuery(role);
				session.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06004CFC RID: 19708 RVA: 0x002561CC File Offset: 0x002543CC
		internal void AddRole(string role)
		{
			SPDatabase.AddRole(role, this.SqlSession);
		}

		// Token: 0x06004CFD RID: 19709 RVA: 0x002561DC File Offset: 0x002543DC
		internal static void AddRole(string role, SqlSession session)
		{
			if (role == null)
			{
				throw new ArgumentNullException("role");
			}
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				if (session.IsSqlAzure)
				{
					ULS.SendTraceTag(1802057520U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "SQL Azure: calling CREATE ROLE instead of sp_addrole");
					sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "CREATE ROLE {0}", new object[] { SqlSession.QuoteIdentifier(role) });
				}
				else
				{
					sqlCommand.CommandText = "exec sp_addrole @role";
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
					sqlParameter.Value = role;
				}
				session.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x06004CFE RID: 19710 RVA: 0x00256298 File Offset: 0x00254498
		internal bool ExistsRole(string role)
		{
			return SPDatabase.ExistsRole(role, this.SqlSession);
		}

		// Token: 0x06004CFF RID: 19711 RVA: 0x002562A8 File Offset: 0x002544A8
		internal static bool ExistsRole(string role, SqlSession session)
		{
			if (role == null)
			{
				throw new ArgumentNullException("role");
			}
			bool flag;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = "\r\n                                    select TOP 1 1\r\n                                    from sys.database_principals\r\n                                    where (type = 'R' or type = 'A')\r\n                                    and name = @role\r\n                                    ";
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
				sqlParameter.Value = role;
				using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read())
					{
						return true;
					}
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x06004D00 RID: 19712 RVA: 0x00256348 File Offset: 0x00254548
		internal static bool ExistsView(string view, SqlSession session)
		{
			if (view == null)
			{
				throw new ArgumentNullException("view");
			}
			bool flag;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = "\r\n                                    SELECT TOP 1 1 FROM sys.objects WHERE name = @view\r\n                                         AND OBJECTPROPERTY(object_id, N'IsView') = 1\r\n                                    ";
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@view", SqlDbType.NVarChar, 128);
				sqlParameter.Value = view;
				using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read())
					{
						return true;
					}
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x06004D01 RID: 19713 RVA: 0x002563E8 File Offset: 0x002545E8
		internal static bool GetExists(SqlConnectionStringBuilder connectionString)
		{
			return SPDatabase.GetExists(connectionString.InitialCatalog, connectionString.ToString());
		}

		// Token: 0x06004D02 RID: 19714 RVA: 0x002563FB File Offset: 0x002545FB
		internal static bool GetExists(SafeSqlConnectionStringBuilder connectionString)
		{
			return SPDatabase.GetExists(connectionString.InitialCatalog, connectionString.ToString());
		}

		// Token: 0x06004D03 RID: 19715 RVA: 0x00256410 File Offset: 0x00254610
		private static bool GetExists(string initialCatalog, string connectionString)
		{
			bool flag;
			using (SqlCommand sqlCommand = new SqlCommand("select @dbid = database_id from sys.databases where name=@DatabaseName"))
			{
				sqlCommand.CommandType = CommandType.Text;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbid", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar, 128);
				sqlParameter2.Value = initialCatalog;
				SqlSession masterSessionForProvisioning = SPDatabaseServiceInstance.GetMasterSessionForProvisioning(connectionString);
				masterSessionForProvisioning.ExecuteNonQuery(sqlCommand);
				flag = DBNull.Value != sqlParameter.Value;
			}
			return flag;
		}

		// Token: 0x06004D04 RID: 19716 RVA: 0x002564A8 File Offset: 0x002546A8
		internal void ConfigurationDatabaseBootstrap(SafeSqlConnectionStringBuilder connectionString)
		{
			this.m_nonSnapshotConnectionString = connectionString;
			this.m_nonSnapshotConnectionString.Enlist = false;
			if (!connectionString.IntegratedSecurity)
			{
				this.Username = connectionString.UserID;
				this.Password = connectionString.Password;
			}
			this.m_nonSnapshotSqlSession = SPDatabaseServiceInstance.GetSessionForProvisioning(connectionString.ToString());
		}

		// Token: 0x06004D05 RID: 19717 RVA: 0x002564FC File Offset: 0x002546FC
		public static void GenerateRandomName(ref SqlConnectionStringBuilder suggestedConnectionString)
		{
			if (SPDatabase.GetExists(suggestedConnectionString))
			{
				suggestedConnectionString.InitialCatalog = string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[]
				{
					suggestedConnectionString.InitialCatalog,
					Guid.NewGuid().ToString("N")
				});
			}
		}

		// Token: 0x06004D06 RID: 19718 RVA: 0x00256550 File Offset: 0x00254750
		protected bool WarnAboutRemoteBlobStorageSettings()
		{
			SPContentDatabase spcontentDatabase = this as SPContentDatabase;
			return null != spcontentDatabase && spcontentDatabase.RemoteBlobStorageSettings.Installed();
		}

		// Token: 0x06004D07 RID: 19719 RVA: 0x0025657C File Offset: 0x0025477C
		internal static void GetSqlVersion(SqlSession session, out Version version, out bool edition64, out bool sqlexpress, out bool isAzure, out bool isAzureMI)
		{
			version = null;
			edition64 = false;
			sqlexpress = false;
			isAzure = false;
			isAzureMI = false;
			using (SqlCommand sqlCommand = new SqlCommand("SELECT SERVERPROPERTY('ProductVersion'), SERVERPROPERTY('Edition'), SERVERPROPERTY('EngineEdition')"))
			{
				using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read())
					{
						version = new Version(sqlDataReader.GetString(0));
						string @string = sqlDataReader.GetString(1);
						int @int = sqlDataReader.GetInt32(2);
						if (@int == 8)
						{
							isAzureMI = true;
							edition64 = true;
						}
						else if (@int == 5 || @string == SPConstant.SqlAzureProductName)
						{
							isAzure = true;
							edition64 = true;
						}
						else
						{
							edition64 = @string.IndexOf("64-bit", StringComparison.OrdinalIgnoreCase) != -1;
						}
						sqlexpress = @string.IndexOf("Express Edition", StringComparison.OrdinalIgnoreCase) != -1;
					}
				}
			}
		}

		// Token: 0x06004D08 RID: 19720 RVA: 0x00256658 File Offset: 0x00254858
		internal ulong GetSizeInMB()
		{
			double num = 0.0;
			double num2 = 0.0;
			SPDatabase.GetDatabaseSpaceInMB(this, out num, out num2);
			return Convert.ToUInt64(num - num2);
		}

		// Token: 0x06004D09 RID: 19721 RVA: 0x0025668C File Offset: 0x0025488C
		internal static SPDatabase.RefreshPerformanceMetricsResult RefreshPerformanceMetrics(ref DateTime lastRefresh, ref double utilization, ref int inRefresh, TimeSpan refreshInterval, SqlSession sqlSession, SPDatabase.MetricsLevel metricsLevel)
		{
			string text = string.Empty;
			if (lastRefresh > DateTime.UtcNow.Subtract(refreshInterval))
			{
				return SPDatabase.RefreshPerformanceMetricsResult.RefreshTooSoon;
			}
			if (Interlocked.CompareExchange(ref inRefresh, 1, inRefresh) == 1)
			{
				return SPDatabase.RefreshPerformanceMetricsResult.RefreshInProgress;
			}
			if (SPKillSwitch.IsActivated(SPDatabaseServiceInstance.SQLAzurePoolUtilizationKillSwitch, "2018/06/06", "SQLAzurePoolUtilizationKillSwitch"))
			{
				return SPDatabase.RefreshPerformanceMetricsResult.Success;
			}
			try
			{
				text = SqlSession.GetConnectionStringForLogging(sqlSession.ConnectionString);
				ULS.SendTraceTag(24700042U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Refreshing Database performance metrics for {0}.", new object[] { text });
				using (SqlCommand sqlCommand = new SqlCommand("select top 1 end_time,  avg_cpu_percent,  avg_data_io_percent,  avg_log_write_percent,  max_worker_percent,  max_session_percent from " + ((metricsLevel == SPDatabase.MetricsLevel.Database) ? "sys.dm_db_resource_stats" : "sys.elastic_pool_resource_stats") + " order by end_time desc"))
				{
					sqlCommand.CommandType = CommandType.Text;
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
							DateTime dateTime = sqlDataReader.GetDateTime(0);
							if (dateTime < DateTime.UtcNow.AddMinutes(-10.0))
							{
								return SPDatabase.RefreshPerformanceMetricsResult.DatabaseIsStale;
							}
							double num = (double)sqlDataReader.GetDecimal(1);
							double num2 = (double)sqlDataReader.GetDecimal(2);
							double num3 = (double)sqlDataReader.GetDecimal(3);
							double num4 = (double)sqlDataReader.GetDecimal(4);
							double num5 = (double)sqlDataReader.GetDecimal(5);
							utilization = Math.Max(num3, Math.Max(num, num2));
							ULSTraceLevel ulstraceLevel = ((utilization > 50.0) ? ULSTraceLevel.High : ULSTraceLevel.Medium);
							ULS.SendTraceTag(24700043U, ULSCat.msoulscat_WSS_Database, ulstraceLevel, "Database utilization for {0}: CPU={1}% IO={2}% LogWrites={3}% Worker={4}%  Session={5}% of capacity.", new object[] { text, num, num2, num3, num4, num5 });
						}
						else
						{
							utilization = 0.0;
						}
						lastRefresh = DateTime.UtcNow;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24700044U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Failed to refresh database utilization for {0}. {1}", new object[] { text, ex.Message });
				utilization = 0.0;
				lastRefresh = DateTime.UtcNow;
				return SPDatabase.RefreshPerformanceMetricsResult.Failure;
			}
			finally
			{
				inRefresh = 0;
			}
			return SPDatabase.RefreshPerformanceMetricsResult.Success;
		}

		// Token: 0x06004D0A RID: 19722 RVA: 0x00256944 File Offset: 0x00254B44
		private static void EnsureSqlDatabase(SafeSqlConnectionStringBuilder connectionString, SPDatabase.SqlAzureDatabaseSku sqlAzureOptions)
		{
			ULS.SendTraceTag(930362983U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Ensuring that the {0} database exists . . .", new object[] { connectionString.InitialCatalog }) });
			SqlSession masterSessionForProvisioning = SPDatabaseServiceInstance.GetMasterSessionForProvisioning(connectionString.ToString());
			if (SPFarm.Local != null)
			{
				SPDatabaseService value = SPFarm.Local.Services.GetValue<SPDatabaseService>();
				masterSessionForProvisioning.MinimumCommandTimeout = value.CommandTimeout;
			}
			bool flag;
			bool flag2;
			Version version;
			bool flag3;
			bool flag4;
			string text;
			if (!SPManager.SqlServerMinimumVersion(masterSessionForProvisioning, out flag, out flag2, out version, out flag3, out flag4, out text))
			{
				ULSEvent.eventWSSUnsupportedSQLVersion.Send(text);
				throw new SPException(text);
			}
			using (SqlCommand sqlCommand = new SqlCommand("SELECT SERVERPROPERTY('collation')"))
			{
				using (SqlDataReader sqlDataReader = masterSessionForProvisioning.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					sqlDataReader.Read();
					string @string = sqlDataReader.GetString(0);
					if (Microsoft.SharePoint.Utilities.SPUtility.StsBinaryCompareIndexOf(@string, SPConstants.ServerCollationPart1) != -1)
					{
						Microsoft.SharePoint.Utilities.SPUtility.StsBinaryCompareIndexOf(@string, SPConstants.ServerCollationPart2);
					}
					if (Microsoft.SharePoint.Utilities.SPUtility.StsBinaryCompareIndexOf(@string, "_CS") != -1 || Microsoft.SharePoint.Utilities.SPUtility.StsBinaryCompareIndexOf(@string, "_BIN") != -1)
					{
						ULSEvent.eventWSSWrongCollation.Send(connectionString.DataSource, SPConstants.ServerCollationPart1 + "_*_" + SPConstants.ServerCollationPart2);
						throw new SPException(SPResource.GetString("InvalidServerCollation", new object[] { @string }));
					}
				}
			}
			if (SPDatabase.GetExists(connectionString))
			{
				ULS.SendTraceTag(930362987U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The {0} database exists.  Now ensuring that it is ready for provisioning.", new object[] { connectionString.InitialCatalog }) });
				using (SqlCommand sqlCommand2 = new SqlCommand("SELECT DATABASEPROPERTYEX( @database, 'Collation' ) AS Database_Default_Collation"))
				{
					sqlCommand2.CommandType = CommandType.Text;
					sqlCommand2.Parameters.Add("@database", SqlDbType.NVarChar, 128).Value = connectionString.InitialCatalog;
					SqlSession sessionForProvisioning = SPDatabaseServiceInstance.GetSessionForProvisioning(connectionString);
					using (SqlDataReader sqlDataReader2 = sessionForProvisioning.ExecuteReader(sqlCommand2, CommandBehavior.CloseConnection))
					{
						if (!SPDatabase.IsEmpty(sessionForProvisioning))
						{
							ULSEvent.eventWSSUncleanDatabase.Send(connectionString.InitialCatalog, connectionString.DataSource);
							throw new SPUncleanDatabaseException(connectionString.InitialCatalog, connectionString.DataSource);
						}
						ULS.SendTraceTag(930362988U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "{0} is a clean, existing database.", new object[] { connectionString.InitialCatalog }) });
						sqlDataReader2.Read();
						string string2 = sqlDataReader2.GetString(0);
						if (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(string2, SPConstants.DatabaseCollation))
						{
							ULSEvent.eventWSSWrongCollation.Send(connectionString.DataSource + "\\" + connectionString.InitialCatalog, SPConstants.DatabaseCollation);
							throw new SPInvalidCollationException(SPConstants.DatabaseCollation);
						}
					}
					return;
				}
			}
			ULS.SendTraceTag(930362991U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "The {0} database does not exist.  It will now be created.", new object[] { connectionString.InitialCatalog }) });
			string text2 = string.Format(CultureInfo.InvariantCulture, "create database {0} COLLATE {1} ", new object[]
			{
				SqlSession.QuoteIdentifier(connectionString.InitialCatalog),
				SPConstants.DatabaseCollation
			});
			string text3 = text2;
			bool flag5 = false;
			if (flag4)
			{
				text3 += "(MAXSIZE  = 150GB) ";
				if (sqlAzureOptions == null || SPKillSwitch.IsActivated(SPDatabase.DontUseSqlAzureDbOptions, "9/20/2017", "Don't use SqlAzure DB options"))
				{
					text2 += "(MAXSIZE  = 400GB, EDITION='Premium') ";
				}
				else
				{
					text2 += string.Format(CultureInfo.InvariantCulture, "(MAXSIZE  = {0}GB, EDITION='{1}', SERVICE_OBJECTIVE= '{2}') ", new object[] { sqlAzureOptions.MaxGBSize, sqlAzureOptions.Edition, sqlAzureOptions.SLO });
				}
			}
			using (SqlCommand sqlCommand3 = new SqlCommand(text2))
			{
				int num = 0;
				sqlCommand3.CommandType = CommandType.Text;
				for (;;)
				{
					try
					{
						masterSessionForProvisioning.ExecuteNonQuery(sqlCommand3);
					}
					catch (SqlException ex)
					{
						if (ex.Number == 1807 && num++ < SPDatabase.MaxRetryCountForDatabaseCreation && !SPDatabase.GetExists(connectionString))
						{
							ULS.SendTraceTag(5833537U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Failed to create {0} database. Exception detail: {1}. Start to retry [RetryCount={2}]", new object[] { connectionString.InitialCatalog, ex.Message, num }) });
							continue;
						}
						if (!flag4)
						{
							throw;
						}
						flag5 = true;
						ULS.SendTraceTag(7383067U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Failed to create {0} database as Premium azure db. Exception detail: {1}. Need to retry with basic Azure", new object[] { connectionString.InitialCatalog, ex.Message }) });
					}
					break;
				}
			}
			if (flag5)
			{
				using (SqlCommand sqlCommand4 = new SqlCommand(text3))
				{
					int num2 = 0;
					sqlCommand4.CommandType = CommandType.Text;
					for (;;)
					{
						try
						{
							masterSessionForProvisioning.ExecuteNonQuery(sqlCommand4);
						}
						catch (SqlException ex2)
						{
							if (ex2.Number == 1807 && num2++ < SPDatabase.MaxRetryCountForDatabaseCreation && !SPDatabase.GetExists(connectionString))
							{
								ULS.SendTraceTag(7383068U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Failed to create {0} database. Exception detail: {1}. Start to retry [RetryCount={2}]", new object[] { connectionString.InitialCatalog, ex2.Message, num2 }) });
								continue;
							}
							throw;
						}
						break;
					}
				}
			}
		}

		// Token: 0x06004D0B RID: 19723 RVA: 0x00256FE0 File Offset: 0x002551E0
		internal bool TableExists(string name)
		{
			return SPDatabase.TableExists(name, this.SqlSession);
		}

		// Token: 0x06004D0C RID: 19724 RVA: 0x00256FF0 File Offset: 0x002551F0
		internal static bool TableExists(string name, SqlSession session)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			if (session == null)
			{
				throw new ArgumentNullException("session");
			}
			bool flag = false;
			string text = string.Format(CultureInfo.InvariantCulture, "SELECT COUNT(*) FROM dbo.sysobjects WHERE id = object_id(N'[dbo].{0}') AND OBJECTPROPERTY(id, N'IsTable') = 1", new object[] { SqlSession.QuoteIdentifier(name) });
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand))
				{
					if (sqlDataReader.Read())
					{
						flag = 1 == sqlDataReader.GetInt32(0);
					}
				}
			}
			return flag;
		}

		// Token: 0x17001524 RID: 5412
		// (get) Token: 0x06004D0D RID: 19725 RVA: 0x0025709C File Offset: 0x0025529C
		// (set) Token: 0x06004D0E RID: 19726 RVA: 0x002570B8 File Offset: 0x002552B8
		public bool IsSqlAzure
		{
			get
			{
				if (this.m_IsSqlAzureSet)
				{
					return this.m_IsSqlAzure;
				}
				return this.SqlSession.IsSqlAzure;
			}
			set
			{
				this.SetIsSqlAzure(value);
			}
		}

		// Token: 0x17001525 RID: 5413
		// (get) Token: 0x06004D0F RID: 19727 RVA: 0x002570C1 File Offset: 0x002552C1
		// (set) Token: 0x06004D10 RID: 19728 RVA: 0x002570D6 File Offset: 0x002552D6
		internal double Utilization
		{
			get
			{
				this.UpdateUtilization(this.SqlSession);
				return this.m_Utilization;
			}
			set
			{
				this.m_Utilization = value;
			}
		}

		// Token: 0x17001526 RID: 5414
		// (get) Token: 0x06004D11 RID: 19729 RVA: 0x002570E0 File Offset: 0x002552E0
		internal static bool CurrentDatabaseIsBusy
		{
			get
			{
				bool flag;
				using (SPSite spsite = SPControl.SPSiteFromContextNoCache())
				{
					SPDatabase contentDatabase = spsite.ContentDatabase;
					flag = contentDatabase.Utilization >= SPDatabase.ThrottlingThreshold;
				}
				return flag;
			}
		}

		// Token: 0x06004D12 RID: 19730 RVA: 0x00257128 File Offset: 0x00255328
		private double UpdateUtilization(SqlSession sqlSession)
		{
			if (this.m_IsSqlAzure && this.EnablePerformanceMonitoring)
			{
				SPDatabase.RefreshPerformanceMetrics(ref this.m_LastBusyRefresh, ref this.m_Utilization, ref this.m_InUtilizationRefresh, this.PerformanceMetricsRefreshInterval, sqlSession, SPDatabase.MetricsLevel.Database);
				this.m_Utilization = Math.Max(this.m_Utilization, this.ServiceInstance.Utilization);
			}
			else
			{
				this.m_Utilization = 0.0;
			}
			return this.m_Utilization;
		}

		// Token: 0x17001527 RID: 5415
		// (get) Token: 0x06004D13 RID: 19731 RVA: 0x00257198 File Offset: 0x00255398
		internal virtual bool EnablePerformanceMonitoring
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001528 RID: 5416
		// (get) Token: 0x06004D14 RID: 19732 RVA: 0x0025719B File Offset: 0x0025539B
		// (set) Token: 0x06004D15 RID: 19733 RVA: 0x002571A3 File Offset: 0x002553A3
		internal bool BlockFarmLevelCredential
		{
			get
			{
				return this.m_BlockFarmLevelCredential;
			}
			set
			{
				this.m_BlockFarmLevelCredential = value;
			}
		}

		// Token: 0x17001529 RID: 5417
		// (get) Token: 0x06004D16 RID: 19734 RVA: 0x002571AC File Offset: 0x002553AC
		internal bool ShouldUseFarmLevelCredential
		{
			get
			{
				if (!SPKillSwitch.IsActivated(new Guid("e09da41d-3718-4161-9cdc-1d248be7cedf"), "1/23/2018", "ShouldNotUseFarmLevelDuringFarmJoin"))
				{
					return !this.BlockFarmLevelCredential && (this.m_IsSqlAzure && base.Farm != null) && base.Farm.HasFarmLevelAzureCredentials;
				}
				return this.m_IsSqlAzure && base.Farm != null && base.Farm.HasFarmLevelAzureCredentials;
			}
		}

		// Token: 0x06004D17 RID: 19735 RVA: 0x00257225 File Offset: 0x00255425
		internal void SetIsSqlAzure(bool flag)
		{
			this.m_IsSqlAzure = flag;
			this.m_IsSqlAzureSet = true;
		}

		// Token: 0x1700152A RID: 5418
		// (get) Token: 0x06004D18 RID: 19736 RVA: 0x00257235 File Offset: 0x00255435
		internal SPSqlBackupRestoreHelper SqlBackupRestoreHelper
		{
			get
			{
				return this.m_SqlBackup;
			}
		}

		// Token: 0x1700152B RID: 5419
		// (get) Token: 0x06004D19 RID: 19737 RVA: 0x0025723D File Offset: 0x0025543D
		// (set) Token: 0x06004D1A RID: 19738 RVA: 0x00257268 File Offset: 0x00255468
		public string BackupLocation
		{
			get
			{
				if (!string.IsNullOrEmpty(this.m_BackupLocation))
				{
					return this.m_BackupLocation;
				}
				if (this.m_SqlBackup == null)
				{
					return null;
				}
				return this.m_SqlBackup.Location;
			}
			set
			{
				if (this.m_SqlBackup == null)
				{
					this.m_BackupLocation = value;
					return;
				}
				ULS.SendTraceTag(17052898U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Cannot set BackupLocation. It already has a value: {0}", new object[] { this.BackupLocation });
				throw new NotSupportedException(SPResource.GetString("SetterPropertyNotSupportedUsingCurrentValue", new object[] { this.BackupLocation }));
			}
		}

		// Token: 0x1700152C RID: 5420
		// (get) Token: 0x06004D1B RID: 19739 RVA: 0x002572CC File Offset: 0x002554CC
		public ulong DiskSizeRequired
		{
			get
			{
				return this.GetSizeInMB() * 1024UL * 1024UL;
			}
		}

		// Token: 0x1700152D RID: 5421
		// (get) Token: 0x06004D1C RID: 19740 RVA: 0x002572E4 File Offset: 0x002554E4
		// (set) Token: 0x06004D1D RID: 19741 RVA: 0x0025730E File Offset: 0x0025550E
		public TimeSpan? BackupTimeoutOverride
		{
			get
			{
				if (this.m_BackupOverrideTimeoutHasValue)
				{
					return new TimeSpan?(this.m_BackupOverrideTimeout);
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					this.m_BackupOverrideTimeoutHasValue = true;
					this.m_BackupOverrideTimeout = value.Value;
					return;
				}
				this.m_BackupOverrideTimeoutHasValue = false;
				this.m_BackupOverrideTimeout = default(TimeSpan);
			}
		}

		// Token: 0x06004D1E RID: 19742 RVA: 0x00257344 File Offset: 0x00255544
		public bool OnAbort(object sender, SPBackupRestoreInformation info)
		{
			bool flag = true;
			if (this.m_SqlBackup != null)
			{
				flag = this.m_SqlBackup.Abort();
			}
			return flag;
		}

		// Token: 0x06004D1F RID: 19743 RVA: 0x00257368 File Offset: 0x00255568
		public virtual bool OnPrepareBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.m_SqlBackup = new SPSqlBackupHelper(info, this.ConnectionString.DataSource, this.ConnectionString.InitialCatalog, this.ConnectionString.UserID, this.ConnectionString.Password);
			if (this.BackupTimeoutOverride == null)
			{
				this.m_SqlBackup.CalculateTimeout((int)this.GetSizeInMB());
			}
			else
			{
				this.m_SqlBackup.CalculateTimeout((int)this.BackupTimeoutOverride.Value.TotalSeconds);
			}
			info.SetParameter("ServerId", this.Server.Id);
			info.SetParameter("InstanceId", this.ServiceInstance.Id);
			return true;
		}

		// Token: 0x06004D20 RID: 19744 RVA: 0x00257438 File Offset: 0x00255638
		public virtual bool OnBackup(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (this.WarnAboutRemoteBlobStorageSettings())
			{
				info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("RemoteBlobStorageProviderConfigured", new object[0]));
			}
			bool flag = true;
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					flag = this.m_SqlBackup.Run(info);
				}
			}
			catch
			{
				throw;
			}
			return flag;
		}

		// Token: 0x06004D21 RID: 19745 RVA: 0x002574B8 File Offset: 0x002556B8
		public virtual bool OnBackupComplete(object sender, SPBackupInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (info.CurrentProgress != 100 && !info.IsFailure)
			{
				info.CurrentProgress = 100;
			}
			return true;
		}

		// Token: 0x06004D22 RID: 19746 RVA: 0x002574E4 File Offset: 0x002556E4
		public virtual bool OnPreRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			if (info.Initializing)
			{
				SPBackupRestoreParameter spbackupRestoreParameter = info.GetParameterObject("SPServer");
				if (spbackupRestoreParameter != null)
				{
					spbackupRestoreParameter.InputDescription = SPResource.GetString("RestoreNewDatabaseServerName", new object[0]);
					spbackupRestoreParameter.ForceInputLtr = true;
				}
				spbackupRestoreParameter = info.GetParameterObject("SPName");
				if (spbackupRestoreParameter != null)
				{
					spbackupRestoreParameter.InputDescription = SPResource.GetString("RestoreNewDatabaseName", new object[0]);
				}
				spbackupRestoreParameter = info.GetParameterObject("SPInternalLogLocation");
				if (spbackupRestoreParameter != null)
				{
					spbackupRestoreParameter.InputDescription = SPResource.GetString("RestoreNewLogFileLocation", new object[0]);
					spbackupRestoreParameter.ForceInputLtr = true;
				}
				spbackupRestoreParameter = info.GetParameterObject("SqlFilegroups");
				if (spbackupRestoreParameter != null)
				{
					int num = int.Parse(spbackupRestoreParameter.Value, CultureInfo.InvariantCulture);
					if (num > 0 && num < 20)
					{
						for (int i = 0; i < num; i++)
						{
							spbackupRestoreParameter = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "SqlPhysicalFile{0}", new object[] { i }));
							if (spbackupRestoreParameter != null)
							{
								spbackupRestoreParameter.InputDescription = SPResource.GetString("RestoreNewFileGroupLocation", new object[0]);
								spbackupRestoreParameter.ForceInputLtr = true;
							}
						}
					}
				}
				spbackupRestoreParameter = info.GetParameterObject("SqlFileStreams");
				if (spbackupRestoreParameter != null)
				{
					int num2 = int.Parse(spbackupRestoreParameter.Value, CultureInfo.InvariantCulture);
					if (num2 > 0 && num2 < 20)
					{
						for (int j = 0; j < num2; j++)
						{
							spbackupRestoreParameter = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "SqlFileStreamPhysicalFile{0}", new object[] { j }));
							if (spbackupRestoreParameter != null)
							{
								spbackupRestoreParameter.InputDescription = SPResource.GetString("RestoreNewFileStreamLocation", new object[0]);
								spbackupRestoreParameter.ForceInputLtr = true;
							}
						}
					}
				}
			}
			this.m_SqlBackup = new SPSqlRestoreHelper(info);
			return true;
		}

		// Token: 0x06004D23 RID: 19747 RVA: 0x00257698 File Offset: 0x00255898
		internal SPDatabaseServiceInstance EnsureServerandServiceInstance(string serverName, string username, string password, bool bSetDB)
		{
			bool flag = false;
			SPDatabaseServiceInstance.ValidateDatabaseServer(serverName, username, password, out flag);
			return this.EnsureServerandServiceInstance(serverName, username, password, bSetDB, flag, true);
		}

		// Token: 0x06004D24 RID: 19748 RVA: 0x002576C0 File Offset: 0x002558C0
		internal SPDatabaseServiceInstance EnsureServerandServiceInstance(string serverName, string username, string password, bool bSetDB, bool bIsSqlAzure, bool bEnsureInstance)
		{
			string text;
			string text2;
			SPSqlConnectionString.SplitServerAndInstance(serverName, out text, out text2);
			SPServer spserver = base.Farm.Servers[text];
			if (spserver == null)
			{
				spserver = new SPServer(text);
				spserver.IsSqlAzure = bIsSqlAzure;
				base.Farm.Servers.Ensure(spserver);
			}
			SPDatabaseServiceInstance spdatabaseServiceInstance = spserver.ServiceInstances.GetValue<SPDatabaseServiceInstance>(text2);
			if (spdatabaseServiceInstance == null)
			{
				spdatabaseServiceInstance = new SPDatabaseServiceInstance(text2, spserver, base.Farm.Services.GetValue<SPDatabaseService>());
				if (!string.IsNullOrEmpty(username))
				{
					if (spdatabaseServiceInstance.AuthMode != SPDatabaseServiceInstanceAuth.SqlAuth)
					{
						spdatabaseServiceInstance.AuthMode = SPDatabaseServiceInstanceAuth.SqlAuth;
						spdatabaseServiceInstance.EnsurePermissionsOnUpdate = bEnsureInstance;
						spdatabaseServiceInstance.Update();
					}
					spdatabaseServiceInstance.SecureDBCredential.Username = username;
					spdatabaseServiceInstance.SecureDBCredential.Password = (string.IsNullOrEmpty(password) ? string.Empty : password);
				}
				spdatabaseServiceInstance.EnsurePermissionsOnUpdate = bEnsureInstance;
				spdatabaseServiceInstance = (SPDatabaseServiceInstance)spserver.ServiceInstances.Ensure(spdatabaseServiceInstance);
			}
			if (bSetDB)
			{
				base.ParentId = spdatabaseServiceInstance.Id;
				if (!string.IsNullOrEmpty(username))
				{
					if ((!string.IsNullOrEmpty(this.Username) || !string.IsNullOrEmpty(username)) && !string.Equals(this.Username, username))
					{
						this.Username = username;
					}
					if (!string.IsNullOrEmpty(this.Username) && (!string.IsNullOrEmpty(this.Password) || !string.IsNullOrEmpty(password)) && !string.Equals(this.Password, password))
					{
						this.Password = password;
					}
				}
			}
			spdatabaseServiceInstance.EnsurePermissionsOnUpdate = bEnsureInstance;
			return spdatabaseServiceInstance;
		}

		// Token: 0x06004D25 RID: 19749 RVA: 0x0025782C File Offset: 0x00255A2C
		public virtual bool OnRestore(object sender, SPRestoreInformation info)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			bool flag = true;
			SqlConnection.ClearAllPools();
			string parameter = info.GetParameter("IsAdministrationContentDatabase");
			if (string.IsNullOrEmpty(parameter) || parameter != "true")
			{
				flag = this.m_SqlBackup.Run(info);
			}
			if (info.RestoreMethod == SPRestoreMethodType.New)
			{
				info.Rename();
			}
			try
			{
				this.Update(true);
			}
			catch
			{
				SPContentDatabase spcontentDatabase = SPFarm.Local.GetObject(base.Id) as SPContentDatabase;
				if (spcontentDatabase != null)
				{
					base.SetVersion(spcontentDatabase.Version);
				}
				this.Update(true);
			}
			this.VerifyRestoreStatus(info);
			SPRestore sprestore = info.BackupRestore as SPRestore;
			if (sprestore != null && sprestore.RestoreMethod == SPRestoreMethodType.New && sprestore.RestoreSettings.RestoreEntireFarm)
			{
				SPRestore.UpdatePersistedObjectParentId(SPFarm.Local, this);
			}
			return flag;
		}

		// Token: 0x06004D26 RID: 19750 RVA: 0x00257914 File Offset: 0x00255B14
		internal bool VerifyRestoreStatus(SPBackupRestoreInformation info)
		{
			string parameter = info.GetParameter("IsRestoreVerified");
			if (parameter != null && parameter.Length > 0 && parameter.Equals("true"))
			{
				return true;
			}
			SPSqlRestoreHelper spsqlRestoreHelper = this.SqlBackupRestoreHelper as SPSqlRestoreHelper;
			info.Log(DeploymentLogSeverity.Verbose, SPResource.GetString("RestoreVerifyDatabase", new object[0]));
			bool flag = spsqlRestoreHelper.IsRestoreComplete();
			int num = 1;
			while (num < 5 && !flag)
			{
				info.Log(DeploymentLogSeverity.Debug, "Connection " + (num + 1) + ".");
				Thread.Sleep(15000);
				flag = spsqlRestoreHelper.IsRestoreComplete();
				num++;
			}
			if (!flag)
			{
				info.Log(DeploymentLogSeverity.Warning, SPResource.GetString("RestoreCannotVerifyDatabase", new object[0]));
				info.SetParameter("IsRestoreVerified", "false");
			}
			else
			{
				info.Log(DeploymentLogSeverity.Verbose, SPResource.GetString("RestoreDatabaseVerified", new object[0]));
				info.SetParameter("IsRestoreVerified", "true");
			}
			return flag;
		}

		// Token: 0x06004D27 RID: 19751 RVA: 0x00257A05 File Offset: 0x00255C05
		public virtual bool OnPostRestore(object sender, SPRestoreInformation info)
		{
			if (this.VerifyRestoreStatus(info) && info.CurrentProgress != 100)
			{
				info.CurrentProgress = 100;
			}
			if (this.WarnAboutRemoteBlobStorageSettings())
			{
				info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("RemoteBlobStorageProviderConfigured", new object[0]));
			}
			return true;
		}

		// Token: 0x1700152E RID: 5422
		// (get) Token: 0x06004D28 RID: 19752 RVA: 0x00257A42 File Offset: 0x00255C42
		// (set) Token: 0x06004D29 RID: 19753 RVA: 0x00257A4A File Offset: 0x00255C4A
		public virtual bool CanSelectForBackup
		{
			get
			{
				return this.m_CanSelectForBackup;
			}
			set
			{
				this.m_CanSelectForBackup = value;
			}
		}

		// Token: 0x1700152F RID: 5423
		// (get) Token: 0x06004D2A RID: 19754 RVA: 0x00257A53 File Offset: 0x00255C53
		// (set) Token: 0x06004D2B RID: 19755 RVA: 0x00257A5B File Offset: 0x00255C5B
		public virtual bool CanSelectForRestore
		{
			get
			{
				return this.m_CanSelectForRestore;
			}
			set
			{
				this.m_CanSelectForRestore = value;
			}
		}

		// Token: 0x17001530 RID: 5424
		// (get) Token: 0x06004D2C RID: 19756 RVA: 0x00257A64 File Offset: 0x00255C64
		public bool CanRenameOnRestore
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06004D2D RID: 19757 RVA: 0x00257A68 File Offset: 0x00255C68
		public virtual void AddBackupObjects(SPBackupRestoreObject parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPTypeName", this.TypeName);
			spbackupRestoreObject.Information.SetParameter("SPDescription", string.Empty);
		}

		// Token: 0x17001531 RID: 5425
		// (get) Token: 0x06004D2E RID: 19758 RVA: 0x00257AB8 File Offset: 0x00255CB8
		public string SchemaVersionXml
		{
			get
			{
				if (this.m_schemaVersionXml == null)
				{
					SPManager instance = SPManager.Instance;
					List<Type> list = new List<Type>();
					List<Version> list2 = new List<Version>();
					List<Version> list3 = new List<Version>();
					instance.GetObjectSchemaVersions(this, list, list2, list3);
					StringBuilder stringBuilder = new StringBuilder("<SchemaVersions>");
					for (int i = 0; i < list.Count; i++)
					{
						stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<SchemaVersion Current=\"{0}\" Target=\"{1}\" Sequence=\"{2}\"/>", new object[]
						{
							list2[i],
							list3[i],
							list[i]
						}));
					}
					stringBuilder.Append("</SchemaVersions>");
					this.m_schemaVersionXml = stringBuilder.ToString();
				}
				return this.m_schemaVersionXml;
			}
		}

		// Token: 0x06004D2F RID: 19759 RVA: 0x00257B78 File Offset: 0x00255D78
		internal void DropRoleMemberOfDBOwner(string schemaName)
		{
			SPDatabaseSequence.DropRoleMemberOfDBOwner(this.SqlSession, SPLog.GetInstance(base.GetType()), schemaName);
		}

		// Token: 0x06004D30 RID: 19760 RVA: 0x00257B91 File Offset: 0x00255D91
		protected internal virtual void CleanupAfterMount()
		{
			if (!this.IsReadOnly)
			{
				this.DropRoleMemberOfDBOwner("dbo");
			}
		}

		// Token: 0x06004D31 RID: 19761 RVA: 0x00257BA6 File Offset: 0x00255DA6
		internal virtual void CleanupAfterMount(string schemaName)
		{
			if (!this.IsReadOnly)
			{
				this.DropRoleMemberOfDBOwner(schemaName);
			}
			if (this.m_AzureDBProvUsername != null)
			{
				this.m_AzureDBProvUsername = null;
				this.m_AzureDBProvPassword = null;
				this.InvalidateConnectionString();
			}
		}

		// Token: 0x17001532 RID: 5426
		// (get) Token: 0x06004D32 RID: 19762 RVA: 0x00257BD4 File Offset: 0x00255DD4
		internal bool AllowDatabaseWithHigherSchemaVersion
		{
			get
			{
				bool flag = false;
				if (this.ServiceInstance != null && this.ServiceInstance.Service != null)
				{
					SPDatabaseService spdatabaseService = this.ServiceInstance.Service as SPDatabaseService;
					flag = spdatabaseService.AllowDatabaseWithHigherSchemaVersion;
				}
				return flag;
			}
		}

		// Token: 0x17001533 RID: 5427
		// (get) Token: 0x06004D33 RID: 19763 RVA: 0x00257C20 File Offset: 0x00255E20
		public bool ShouldSkipUpgradeForHigherSchemaVersion
		{
			get
			{
				if (!this.AllowDatabaseWithHigherSchemaVersion)
				{
					return false;
				}
				if (this.m_onHigherSchemaVersion == null)
				{
					bool flag = true;
					try
					{
						SPManager instance = SPManager.Instance;
						List<Type> list = new List<Type>();
						List<Version> list2 = new List<Version>();
						List<Version> list3 = new List<Version>();
						instance.GetObjectSchemaVersions(this, list, list2, list3);
						for (int i = 0; i < list.Count; i++)
						{
							if (list2[i] < list3[i])
							{
								flag = false;
								break;
							}
						}
					}
					catch
					{
					}
					finally
					{
						this.m_onHigherSchemaVersion = new bool?(flag);
					}
				}
				return this.m_onHigherSchemaVersion.Value;
			}
		}

		// Token: 0x06004D34 RID: 19764 RVA: 0x00257CD8 File Offset: 0x00255ED8
		private void DeletePartitionDataForExtension(Guid partitionId, bool isSubscription, SPContentDatabaseExtension extension, SqlSession cleanupSession)
		{
			if (extension == null)
			{
				throw new ArgumentNullException("extension");
			}
			if (cleanupSession == null)
			{
				throw new ArgumentNullException("cleanupSession");
			}
			using (new SPMonitoredScope("DeletePartitionDataForExtension: Cleaning up partially migrated data"))
			{
				string text = (isSubscription ? extension.SiteSubscriptionDeletionStoredProcedureName : extension.SiteDeletionStoredProcedureName);
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(5779806U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "No deletion stored procedure defined for extension {0}", new object[] { extension.ToString() });
				}
				else
				{
					string text2 = (isSubscription ? "SiteSubscriptionId" : "SiteID");
					using (SqlCommand sqlCommand = new SqlCommand(text))
					{
						sqlCommand.CommandType = CommandType.StoredProcedure;
						sqlCommand.Parameters.Add(new SqlParameter(text2, partitionId));
						cleanupSession.ExecuteNonQuery(sqlCommand);
					}
				}
			}
		}

		// Token: 0x06004D35 RID: 19765 RVA: 0x00257DC8 File Offset: 0x00255FC8
		public static bool AreDatabasesOnTheSameServer(SPDatabase sourceDatabase, SPDatabase targetDatabase)
		{
			List<Guid> list = new List<Guid>();
			list.Add(sourceDatabase.ServiceInstance.Id);
			if (sourceDatabase.FailoverServiceInstance != null)
			{
				list.Add(sourceDatabase.FailoverServiceInstance.Id);
			}
			Guid guid = targetDatabase.ServiceInstance.Id;
			if (targetDatabase.FailoverServiceInstance != null)
			{
				guid = targetDatabase.FailoverServiceInstance.Id;
			}
			return list.Contains(targetDatabase.ServiceInstance.Id) || list.Contains(guid);
		}

		// Token: 0x06004D36 RID: 19766 RVA: 0x00257E50 File Offset: 0x00256050
		private bool VerifyLinkedServer(SqlSession targetSqlSession, string sourceServerInstance)
		{
			ULS.SendTraceTag(5309524U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Testing linked server existence for server instance '{0}'.", new object[] { sourceServerInstance });
			bool flag;
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.CommandText = "sp_testlinkedserver";
					sqlCommand.Parameters.AddWithValue("servername", sourceServerInstance);
					targetSqlSession.ExecuteNonQuery(sqlCommand);
				}
				ULS.SendTraceTag(5309525U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Linked server check passed for server instance '{0}'.", new object[] { sourceServerInstance });
				flag = true;
			}
			catch (SqlException ex)
			{
				if (ex.Number != 7202 && ex.Number != 7411)
				{
					throw;
				}
				ULS.SendTraceTag(5309526U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Linked server check failed for server instance '{0}'.", new object[] { sourceServerInstance });
				flag = false;
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(5309527U, ULSCat.msoulscat_WSS_Database, ex2, "Linked server check failed for server instance '{0}'.", new object[] { sourceServerInstance });
				throw;
			}
			return flag;
		}

		// Token: 0x06004D37 RID: 19767 RVA: 0x00257F80 File Offset: 0x00256180
		internal static void ValidateAzureDatabaseConnection(SPDatabase db, string strDatabaseUsername, string securepassword)
		{
			bool flag = false;
			if (db == null || !db.IsSqlAzure)
			{
				throw new SPException("Only Support SQL Azure");
			}
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
			sqlConnectionStringBuilder.InitialCatalog = db.Name;
			sqlConnectionStringBuilder.DataSource = SPSqlConnectionString.GetNormalizedDataSource(db.Server.Name, db.ServiceInstance.Name);
			if (!string.IsNullOrEmpty(strDatabaseUsername) && !string.IsNullOrEmpty(securepassword))
			{
				sqlConnectionStringBuilder.IntegratedSecurity = false;
				sqlConnectionStringBuilder.UserID = strDatabaseUsername;
				sqlConnectionStringBuilder.Password = securepassword;
				try
				{
					SqlSession sessionForProvisioning = SPDatabaseServiceInstance.GetSessionForProvisioning(sqlConnectionStringBuilder);
					using (SqlCommand sqlCommand = new SqlCommand("select 1"))
					{
						using (SqlDataReader sqlDataReader = sessionForProvisioning.ExecuteReader(sqlCommand))
						{
							if (sqlDataReader.Read())
							{
								flag = 1 == sqlDataReader.GetInt32(0);
							}
						}
					}
					if (!flag)
					{
						throw new SPException("Cannot read from db,something is wrong");
					}
				}
				catch (Exception ex)
				{
					string @string = SPResource.GetString("InvalidDatabaseServerWithUser", new object[]
					{
						db.Server.Name + "/" + db.Name,
						strDatabaseUsername,
						ex.Message
					});
					throw new SPException(@string);
				}
				return;
			}
			throw new SPException("need to provide and password");
		}

		// Token: 0x06004D38 RID: 19768 RVA: 0x002580E4 File Offset: 0x002562E4
		internal void Copy(string targetDatabaseConnectionString, bool useParallelCopy, bool validateChecksumOOB)
		{
			if (!this.IsReadOnly)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "source database {0} is not readonly.", new object[] { this.Name });
				ULS.SendTraceTag(8180230U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, text);
				throw new InvalidOperationException(text);
			}
			SqlSession sqlSession = new SqlSession(new SqlConnectionStringBuilder(this.SqlSession.ConnectionString)
			{
				PacketSize = 32767
			}.ConnectionString, null);
			ISPDatabaseCopyDBHelper ispdatabaseCopyDBHelper = SPDatabaseCopy.CreateCopyDBHelper(sqlSession);
			SqlSession sqlSession2 = new SqlSession(targetDatabaseConnectionString, null);
			ISPDatabaseCopyDBHelper ispdatabaseCopyDBHelper2 = SPDatabaseCopy.CreateCopyDBHelper(sqlSession2);
			SPDatabaseCopy spdatabaseCopy = new SPDatabaseCopy(ispdatabaseCopyDBHelper, ispdatabaseCopyDBHelper2, false);
			using (new SPMonitoredScope("SPDatabase.Copy"))
			{
				spdatabaseCopy.CopyDatabase(useParallelCopy, validateChecksumOOB);
			}
		}

		// Token: 0x06004D39 RID: 19769 RVA: 0x002581B8 File Offset: 0x002563B8
		internal IEnumerable<ISchemaComparisonResult> CompareSchema(SPDatabase other, bool compareDatabaseObjects)
		{
			ISPDatabaseCopyDBHelper ispdatabaseCopyDBHelper = SPDatabaseCopy.CreateCopyDBHelper(this.SqlSession);
			ISPDatabaseCopyDBHelper ispdatabaseCopyDBHelper2 = SPDatabaseCopy.CreateCopyDBHelper(other.SqlSession);
			SPDatabaseCopy spdatabaseCopy = new SPDatabaseCopy(ispdatabaseCopyDBHelper, ispdatabaseCopyDBHelper2, compareDatabaseObjects);
			IEnumerable<ISchemaComparisonResult> enumerable;
			using (new SPMonitoredScope("SPDatabase.CompareSchema"))
			{
				enumerable = spdatabaseCopy.CompareSchema();
			}
			return enumerable;
		}

		// Token: 0x17001534 RID: 5428
		// (get) Token: 0x06004D3A RID: 19770 RVA: 0x00258218 File Offset: 0x00256418
		// (set) Token: 0x06004D3B RID: 19771 RVA: 0x00258220 File Offset: 0x00256420
		internal DateTime LastIndexDefragDateTimeUtc { get; set; }

		// Token: 0x17001535 RID: 5429
		// (get) Token: 0x06004D3C RID: 19772 RVA: 0x00258229 File Offset: 0x00256429
		// (set) Token: 0x06004D3D RID: 19773 RVA: 0x00258231 File Offset: 0x00256431
		internal float FreeToUsedSpaceRatio { get; set; }

		// Token: 0x04002F0C RID: 12044
		private const int m_maxRetryCountForDatabaseCreation = 4;

		// Token: 0x04002F0D RID: 12045
		private const string AzureDBSPACESQL = "\r\n            select\r\n                   convert(float,sum(reserved_page_count) * 8.0 / 1024.0),\r\n                   convert(float,(sum(reserved_page_count) - sum(used_Page_count))*8.0/1024.0)\r\n            from\r\n                  sys.dm_db_partition_stats";

		// Token: 0x04002F0E RID: 12046
		private const string DBSPACESQL = "\r\n            declare @pages bigint\r\n                    ,@dbsize bigint\r\n                    ,@logsize bigint\r\n                    ,@reservedpages  bigint\r\n                    ,@usedpages  bigint\r\n\r\n            select @dbsize = sum(convert(bigint,case when status & 64 = 0 then size else 0 end))\r\n            , @logsize = sum(convert(bigint,case when status & 64 <> 0 then size else 0 end))\r\n            from dbo.sysfiles\r\n\r\n            select @reservedpages = sum(a.total_pages),\r\n                   @usedpages = sum(a.used_pages),\r\n                   @pages = sum(\r\n                   CASE\r\n                        When it.internal_type IN (202,204) Then 0\r\n                        When a.type <> 1 Then a.used_pages\r\n                        When p.index_id < 2 Then a.data_pages\r\n                        Else 0\r\n                   END\r\n                )\r\n            from sys.partitions p join sys.allocation_units a on p.partition_id = a.container_id\r\n            left join sys.internal_tables it on p.object_id = it.object_id\r\n\r\n            select\r\n                 convert(float,(@dbsize + @logsize)* 8192.0 / 1048576.0),\r\n                 convert(float, case when @dbsize >= @reservedpages then\r\n                (@dbsize - @reservedpages) * 8192.0 / 1048576 else 0 end)";

		// Token: 0x04002F0F RID: 12047
		private static Guid DontUseSqlAzureDbOptions = new Guid("6a5e4963-db2e-4d3f-98d2-b5296cc7f0c4");

		// Token: 0x04002F10 RID: 12048
		private string[] reservedChars = new string[]
		{
			"'", "\"", ";", "=", "*", "|", "\\", ":", "<", ">",
			"?", "/"
		};

		// Token: 0x04002F11 RID: 12049
		private SafeSqlConnectionStringBuilder m_nonSnapshotConnectionString;

		// Token: 0x04002F12 RID: 12050
		private SafeSqlConnectionStringBuilder m_upgSnapshotConnectionString;

		// Token: 0x04002F13 RID: 12051
		private SafeSqlConnectionStringBuilder m_readOnlyIntentConnectionString;

		// Token: 0x04002F14 RID: 12052
		private SqlSession m_nonSnapshotSqlSession;

		// Token: 0x04002F15 RID: 12053
		private SqlSession m_upgSnapshotSqlSession;

		// Token: 0x04002F16 RID: 12054
		private SqlSession m_readOnlyIntentSqlSession;

		// Token: 0x04002F17 RID: 12055
		[Persisted]
		private SPDatabaseServiceInstance m_FailoverServiceInstance;

		// Token: 0x04002F18 RID: 12056
		[Persisted]
		private SPDatabaseSnapshotCollection m_Snapshots;

		// Token: 0x04002F19 RID: 12057
		[Persisted]
		private bool m_IsSqlAzure;

		// Token: 0x04002F1A RID: 12058
		[Persisted]
		private bool m_IsSqlAzureSet;

		// Token: 0x04002F1B RID: 12059
		[Persisted]
		private string m_Username;

		// Token: 0x04002F1C RID: 12060
		[Persisted]
		private string m_Password;

		// Token: 0x04002F1D RID: 12061
		[Persisted]
		private SPEncryptedString m_EncryptedPassword;

		// Token: 0x04002F1E RID: 12062
		[Persisted]
		private SPSecureDBCredential m_dboCredentialSettings;

		// Token: 0x04002F1F RID: 12063
		[Persisted]
		private SPSecureDBCredential m_dbaccessCredentialSettings;

		// Token: 0x04002F20 RID: 12064
		private string m_AzureDBProvUsername;

		// Token: 0x04002F21 RID: 12065
		private string m_AzureDBProvPassword;

		// Token: 0x04002F22 RID: 12066
		[Persisted]
		private string m_upgradeSnapshotName;

		// Token: 0x04002F23 RID: 12067
		[Persisted]
		private bool m_supportsSnapshotUpgrade;

		// Token: 0x04002F24 RID: 12068
		[Persisted]
		private bool m_MultiSubnetFailover;

		// Token: 0x04002F25 RID: 12069
		[Persisted]
		private SPAvailabilityGroup m_availabilityGroup;

		// Token: 0x04002F26 RID: 12070
		[Persisted]
		private bool m_BackupOverrideTimeoutHasValue;

		// Token: 0x04002F27 RID: 12071
		[Persisted]
		private TimeSpan m_BackupOverrideTimeout;

		// Token: 0x04002F28 RID: 12072
		private bool? m_upgradeInThisProcess;

		// Token: 0x04002F29 RID: 12073
		private SPSqlServerEngineEdition m_SqlEdition = SPSqlServerEngineEdition.Unknown;

		// Token: 0x04002F2A RID: 12074
		private SPVolatileCache<Guid, Version> m_VersionsCache;

		// Token: 0x04002F2B RID: 12075
		private SPDatabaseParameters m_DatabaseParameters;

		// Token: 0x04002F2C RID: 12076
		private bool? m_CachedIsReadOnly = null;

		// Token: 0x04002F2D RID: 12077
		private static SPVolatileCache<Guid, long> s_DbVersionCache = new SPVolatileCache<Guid, long>("track database versions");

		// Token: 0x04002F2E RID: 12078
		private long m_cachedDbPersistObjectVersion = (long)SPConstants.InvalidRowVersion;

		// Token: 0x04002F2F RID: 12079
		private static SPVolatileCache<Guid, bool> s_contentDbsUpgrading = new SPVolatileCache<Guid, bool>("content dbs upgrading in this process");

		// Token: 0x04002F30 RID: 12080
		[Persisted]
		private ISPDatabaseServiceInstanceProvider m_customServiceInstanceProvider;

		// Token: 0x04002F31 RID: 12081
		private static bool? m_ShouldUseDboAccountForAzure = null;

		// Token: 0x04002F32 RID: 12082
		private static readonly Guid s_SPEED_Database_traceConnectionStringOnServerChangeKillSwitch = new Guid("1a23769a-9065-4274-890e-e299c882cf4f");

		// Token: 0x04002F33 RID: 12083
		private DateTime m_LastBusyRefresh = DateTime.MinValue;

		// Token: 0x04002F34 RID: 12084
		private int m_InUtilizationRefresh;

		// Token: 0x04002F35 RID: 12085
		internal double m_Utilization;

		// Token: 0x04002F36 RID: 12086
		internal static double ThrottlingThreshold = 75.0;

		// Token: 0x04002F37 RID: 12087
		[Persisted]
		internal TimeSpan PerformanceMetricsRefreshInterval = new TimeSpan(0, 5, 0);

		// Token: 0x04002F38 RID: 12088
		private bool m_BlockFarmLevelCredential;

		// Token: 0x04002F39 RID: 12089
		protected static string[] SqlDatabaseOption = new string[]
		{
			"auto create statistics", "auto update statistics", "autoclose", "autoshrink", "ANSI null default", "ANSI nulls", "ANSI warnings", "arithabort", "concat null yields null", "cursor close on Update",
			"dbo use only", "default to local cursor", "merge publish", "numeric roundabort", "offline", "published", "quoted identifier", "read only", "recursive triggers", "select into/bulkcopy",
			"single user", "subscribed", "torn page detection", "trunc. log on chkpt."
		};

		// Token: 0x04002F3A RID: 12090
		private static string[] SqlDatabaseOptionNew = new string[]
		{
			"AUTO_CREATE_STATISTICS", "AUTO_UPDATE_STATISTICS", "AUTO_CLOSE", "AUTO_SHRINK", "ANSI_NULL_DEFAULT", "ANSI_NULLS", "ANSI_WARNINGS", "ARITHABORT", "CONCAT_NULL_YIELDS_NULL", "CURSOR_CLOSE_ON_COMMIT",
			"RESTRICTED_USER,MULTI_USER", "CURSOR_DEFAULT,LOCAL,GLOBAL", "merge publish,,,", "NUMERIC_ROUNDABORT", "OFFLINE,ONLINE", "publish,,,", "QUOTED_IDENTIFIER", "READ_ONLY,READ_WRITE", "RECURSIVE_TRIGGERS", "BULK_LOGGED,FULL",
			"SINGLE_USER,MULTI_USER", "subscribe,,,", "TORN_PAGE_DETECTION", "RECOVERY,SIMPLE,FULL"
		};

		// Token: 0x04002F3B RID: 12091
		private static readonly ReadOnlyCollection<string> SqlAzureMIUnmodifiedOption = new ReadOnlyCollection<string>(new List<string> { "AUTO_CLOSE", "RESTRICTED_USER,MULTI_USER", "OFFLINE,ONLINE", "READ_ONLY,READ_WRITE", "BULK_LOGGED,FULL", "SINGLE_USER,MULTI_USER", "TORN_PAGE_DETECTION", "RECOVERY,SIMPLE,FULL" });

		// Token: 0x04002F3C RID: 12092
		private bool m_CanSelectForBackup;

		// Token: 0x04002F3D RID: 12093
		private bool m_CanSelectForRestore;

		// Token: 0x04002F3E RID: 12094
		private SPSqlBackupRestoreHelper m_SqlBackup;

		// Token: 0x04002F3F RID: 12095
		private string m_BackupLocation;

		// Token: 0x04002F40 RID: 12096
		private string m_schemaVersionXml;

		// Token: 0x04002F41 RID: 12097
		private bool? m_onHigherSchemaVersion;

		// Token: 0x020007AD RID: 1965
		private class DefaultSPDatabaseServiceInstanceProvider : ISPDatabaseServiceInstanceProvider
		{
			// Token: 0x06004D40 RID: 19776 RVA: 0x002584C1 File Offset: 0x002566C1
			public SPDatabaseServiceInstancePair GetServiceInstances(string databaseName, SPDatabaseServiceInstance databaseServiceInstance, SPDatabaseServiceInstance databaseFailoverServiceInstance)
			{
				this._pair = this._pair ?? new SPDatabaseServiceInstancePair(databaseServiceInstance, databaseFailoverServiceInstance);
				return this._pair;
			}

			// Token: 0x04002F44 RID: 12100
			private SPDatabaseServiceInstancePair _pair;
		}

		// Token: 0x020007AE RID: 1966
		private class RestoreData
		{
			// Token: 0x04002F45 RID: 12101
			public string DataName;

			// Token: 0x04002F46 RID: 12102
			public string LogName;

			// Token: 0x04002F47 RID: 12103
			public string MdfPath;

			// Token: 0x04002F48 RID: 12104
			public string LdfPath;
		}

		// Token: 0x020007AF RID: 1967
		internal enum MetricsLevel
		{
			// Token: 0x04002F4A RID: 12106
			Database,
			// Token: 0x04002F4B RID: 12107
			Pool
		}

		// Token: 0x020007B0 RID: 1968
		internal enum RefreshPerformanceMetricsResult
		{
			// Token: 0x04002F4D RID: 12109
			Success,
			// Token: 0x04002F4E RID: 12110
			Failure,
			// Token: 0x04002F4F RID: 12111
			Disabled,
			// Token: 0x04002F50 RID: 12112
			RefreshInProgress,
			// Token: 0x04002F51 RID: 12113
			RefreshTooSoon,
			// Token: 0x04002F52 RID: 12114
			DatabaseIsStale
		}

		// Token: 0x020007B1 RID: 1969
		[Flags]
		protected internal enum DatabaseOptions
		{
			// Token: 0x04002F54 RID: 12116
			AutoCreateStatistics = 0,
			// Token: 0x04002F55 RID: 12117
			AutoUpdateStatistics = 1,
			// Token: 0x04002F56 RID: 12118
			AutoClose = 2,
			// Token: 0x04002F57 RID: 12119
			AutoShrink = 3,
			// Token: 0x04002F58 RID: 12120
			AnsiNullDefault = 4,
			// Token: 0x04002F59 RID: 12121
			AnsiNulls = 5,
			// Token: 0x04002F5A RID: 12122
			AnsiWarnings = 6,
			// Token: 0x04002F5B RID: 12123
			ArithAbort = 7,
			// Token: 0x04002F5C RID: 12124
			ConcatNullYieldsNull = 8,
			// Token: 0x04002F5D RID: 12125
			CursorCloseOnUpdate = 9,
			// Token: 0x04002F5E RID: 12126
			DboUseOnly = 10,
			// Token: 0x04002F5F RID: 12127
			DefaultToLocalCursor = 11,
			// Token: 0x04002F60 RID: 12128
			MergePublish = 12,
			// Token: 0x04002F61 RID: 12129
			NumericRoundAbort = 13,
			// Token: 0x04002F62 RID: 12130
			Offline = 14,
			// Token: 0x04002F63 RID: 12131
			Published = 15,
			// Token: 0x04002F64 RID: 12132
			QuotedIdentifier = 16,
			// Token: 0x04002F65 RID: 12133
			ReadOnly = 17,
			// Token: 0x04002F66 RID: 12134
			RecursiveTriggers = 18,
			// Token: 0x04002F67 RID: 12135
			SelectIntoBulkcopy = 19,
			// Token: 0x04002F68 RID: 12136
			SingleUser = 20,
			// Token: 0x04002F69 RID: 12137
			Subscribed = 21,
			// Token: 0x04002F6A RID: 12138
			TornPageDetection = 22,
			// Token: 0x04002F6B RID: 12139
			TruncLogOnChkpt = 23
		}

		// Token: 0x020007B2 RID: 1970
		[Flags]
		internal enum SqlAzureDatabaseOptions
		{
			// Token: 0x04002F6D RID: 12141
			SqlAzureEditionPremium = 0,
			// Token: 0x04002F6E RID: 12142
			SqlAzureEditionBasic = 1,
			// Token: 0x04002F6F RID: 12143
			SqlAzureEditionStandard = 2,
			// Token: 0x04002F70 RID: 12144
			SqlAzureSLOP1 = 3,
			// Token: 0x04002F71 RID: 12145
			SqlAzureSLOP2 = 4,
			// Token: 0x04002F72 RID: 12146
			SqlAzureSLOP4 = 5,
			// Token: 0x04002F73 RID: 12147
			SqlAzureSLOP6 = 6,
			// Token: 0x04002F74 RID: 12148
			SqlAzureSLOS7 = 7,
			// Token: 0x04002F75 RID: 12149
			SqlAzureMaxSize150GB = 8,
			// Token: 0x04002F76 RID: 12150
			SqlAzureMaxSize400GB = 9,
			// Token: 0x04002F77 RID: 12151
			SqlAzureMaxSize500GB = 10,
			// Token: 0x04002F78 RID: 12152
			SqlAzureMaxSize1TB = 11
		}

		// Token: 0x020007B3 RID: 1971
		internal abstract class SqlAzureDatabaseSku
		{
			// Token: 0x17001536 RID: 5430
			// (get) Token: 0x06004D43 RID: 19779 RVA: 0x002584F0 File Offset: 0x002566F0
			// (set) Token: 0x06004D44 RID: 19780 RVA: 0x002584F8 File Offset: 0x002566F8
			internal string Edition { get; private set; }

			// Token: 0x17001537 RID: 5431
			// (get) Token: 0x06004D45 RID: 19781 RVA: 0x00258501 File Offset: 0x00256701
			// (set) Token: 0x06004D46 RID: 19782 RVA: 0x00258509 File Offset: 0x00256709
			internal string SLO { get; private set; }

			// Token: 0x17001538 RID: 5432
			// (get) Token: 0x06004D47 RID: 19783 RVA: 0x00258512 File Offset: 0x00256712
			// (set) Token: 0x06004D48 RID: 19784 RVA: 0x0025851A File Offset: 0x0025671A
			internal int MaxGBSize { get; private set; }

			// Token: 0x06004D49 RID: 19785 RVA: 0x00258524 File Offset: 0x00256724
			internal SqlAzureDatabaseSku(Enum edition, Enum serviceLevel, SPDatabase.SqlAzureDatabaseSku.SqlAzureMaxGBSize sizeGb)
			{
				this.Edition = edition.ToString();
				this.SLO = serviceLevel.ToString();
				int num = 0;
				if (int.TryParse(sizeGb.ToString().TrimStart(new char[] { '_' }), out num))
				{
					this.MaxGBSize = num;
					return;
				}
				this.MaxGBSize = 400;
			}

			// Token: 0x06004D4A RID: 19786 RVA: 0x0025858A File Offset: 0x0025678A
			internal SqlAzureDatabaseSku()
			{
			}

			// Token: 0x020007B4 RID: 1972
			internal enum SqlAzureEdition
			{
				// Token: 0x04002F7D RID: 12157
				Basic,
				// Token: 0x04002F7E RID: 12158
				Standard,
				// Token: 0x04002F7F RID: 12159
				Premium
			}

			// Token: 0x020007B5 RID: 1973
			internal enum SqlAzureSLOPremium
			{
				// Token: 0x04002F81 RID: 12161
				P1,
				// Token: 0x04002F82 RID: 12162
				P2,
				// Token: 0x04002F83 RID: 12163
				P4,
				// Token: 0x04002F84 RID: 12164
				P6
			}

			// Token: 0x020007B6 RID: 1974
			internal enum SqlAzureSLOBasic
			{
				// Token: 0x04002F86 RID: 12166
				basic
			}

			// Token: 0x020007B7 RID: 1975
			internal enum SqlAzureSLOStandard
			{
				// Token: 0x04002F88 RID: 12168
				S7
			}

			// Token: 0x020007B8 RID: 1976
			internal enum SqlAzureMaxGBSize
			{
				// Token: 0x04002F8A RID: 12170
				_150,
				// Token: 0x04002F8B RID: 12171
				_400,
				// Token: 0x04002F8C RID: 12172
				_1024
			}
		}

		// Token: 0x020007B9 RID: 1977
		internal sealed class SqlAzureEditionBasic : SPDatabase.SqlAzureDatabaseSku
		{
			// Token: 0x06004D4B RID: 19787 RVA: 0x00258592 File Offset: 0x00256792
			public SqlAzureEditionBasic(SPDatabase.SqlAzureDatabaseSku.SqlAzureSLOBasic basicSlo, SPDatabase.SqlAzureDatabaseSku.SqlAzureMaxGBSize sizeGb)
				: base(SPDatabase.SqlAzureDatabaseSku.SqlAzureEdition.Basic, basicSlo, sizeGb)
			{
			}
		}

		// Token: 0x020007BA RID: 1978
		internal sealed class SqlAzureEditionStandard : SPDatabase.SqlAzureDatabaseSku
		{
			// Token: 0x06004D4C RID: 19788 RVA: 0x002585A7 File Offset: 0x002567A7
			public SqlAzureEditionStandard(SPDatabase.SqlAzureDatabaseSku.SqlAzureSLOStandard standardSlo, SPDatabase.SqlAzureDatabaseSku.SqlAzureMaxGBSize sizeGb)
				: base(SPDatabase.SqlAzureDatabaseSku.SqlAzureEdition.Standard, standardSlo, sizeGb)
			{
			}
		}

		// Token: 0x020007BB RID: 1979
		internal sealed class SqlAzureEditionPremium : SPDatabase.SqlAzureDatabaseSku
		{
			// Token: 0x06004D4D RID: 19789 RVA: 0x002585BC File Offset: 0x002567BC
			public SqlAzureEditionPremium(SPDatabase.SqlAzureDatabaseSku.SqlAzureSLOPremium premiumSlo, SPDatabase.SqlAzureDatabaseSku.SqlAzureMaxGBSize sizeGb)
				: base(SPDatabase.SqlAzureDatabaseSku.SqlAzureEdition.Premium, premiumSlo, sizeGb)
			{
			}
		}
	}
}
