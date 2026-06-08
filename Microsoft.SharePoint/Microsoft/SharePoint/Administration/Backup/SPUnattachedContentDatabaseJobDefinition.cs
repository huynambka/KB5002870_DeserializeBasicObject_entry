using System;
using System.Reflection;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CCA RID: 3274
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal abstract class SPUnattachedContentDatabaseJobDefinition : SPJobDefinition
	{
		// Token: 0x06008CB2 RID: 36018 RVA: 0x003DCA72 File Offset: 0x003DAC72
		public SPUnattachedContentDatabaseJobDefinition()
		{
		}

		// Token: 0x06008CB3 RID: 36019 RVA: 0x003DCA84 File Offset: 0x003DAC84
		public SPUnattachedContentDatabaseJobDefinition(string name, SPSite site)
			: base(name, SPFarm.Local.TimerService, null, SPJobLockType.Job)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			this.m_RequestedBy = SPBackupRestore.GetRequestedBy();
			this.m_SiteCollectionUrl = site.Url;
			SafeSqlConnectionStringBuilder connectionString = site.ContentDatabase.ConnectionString;
			this.m_DatabaseName = connectionString.InitialCatalog;
			this.m_DatabaseServer = connectionString.DataSource;
			if (!site.ContentDatabase.IsAttachedToFarm)
			{
				this.m_Username = connectionString.UserID;
				if (connectionString.Password != null)
				{
					this.Password = connectionString.Password;
				}
				this.m_IsUnattached = true;
			}
		}

		// Token: 0x17002A2F RID: 10799
		// (get) Token: 0x06008CB4 RID: 36020 RVA: 0x003DCB28 File Offset: 0x003DAD28
		public string RequestedBy
		{
			get
			{
				return this.m_RequestedBy;
			}
		}

		// Token: 0x17002A30 RID: 10800
		// (get) Token: 0x06008CB5 RID: 36021 RVA: 0x003DCB30 File Offset: 0x003DAD30
		// (set) Token: 0x06008CB6 RID: 36022 RVA: 0x003DCB54 File Offset: 0x003DAD54
		internal string Password
		{
			get
			{
				if (!(this.m_Password == null))
				{
					return SPSecureString.ToString(this.m_Password.SecureStringValue);
				}
				return null;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					if (this.m_Password != null)
					{
						this.m_Password.Delete();
					}
					this.m_Password = null;
					return;
				}
				this.m_Password = new SPEncryptedString(null, this);
				this.m_Password.SetSecureStringValue(SPSecureString.FromString(value));
				this.m_PasswordChanged = true;
			}
		}

		// Token: 0x17002A31 RID: 10801
		// (get) Token: 0x06008CB7 RID: 36023 RVA: 0x003DCBAF File Offset: 0x003DADAF
		public new SPRunningJobStatus Status
		{
			get
			{
				return this.m_status;
			}
		}

		// Token: 0x17002A32 RID: 10802
		// (get) Token: 0x06008CB8 RID: 36024 RVA: 0x003DCBB7 File Offset: 0x003DADB7
		public bool IsRunning
		{
			get
			{
				return this.m_IsRunning;
			}
		}

		// Token: 0x17002A33 RID: 10803
		// (get) Token: 0x06008CB9 RID: 36025 RVA: 0x003DCBBF File Offset: 0x003DADBF
		public bool IsUnattached
		{
			get
			{
				return this.m_IsUnattached;
			}
		}

		// Token: 0x17002A34 RID: 10804
		// (get) Token: 0x06008CBA RID: 36026 RVA: 0x003DCBC7 File Offset: 0x003DADC7
		public string SiteCollectionUrl
		{
			get
			{
				return this.m_SiteCollectionUrl;
			}
		}

		// Token: 0x17002A35 RID: 10805
		// (get) Token: 0x06008CBB RID: 36027 RVA: 0x003DCBD0 File Offset: 0x003DADD0
		public SPContentDatabase Database
		{
			get
			{
				if (this.m_Database != null)
				{
					return this.m_Database;
				}
				if (this.IsUnattached)
				{
					this.m_Database = SPContentDatabase.CreateUnattachedContentDatabase(this.m_DatabaseServer, this.m_DatabaseName, this.m_Username, this.Password);
				}
				else
				{
					string text;
					string text2;
					SPSqlConnectionString.SplitServerAndInstance(this.m_DatabaseServer, out text, out text2);
					SPServer spserver = base.Farm.Servers[text];
					SPDatabaseServiceInstance value = spserver.ServiceInstances.GetValue<SPDatabaseServiceInstance>(text2);
					foreach (SPDatabase spdatabase in value.Databases)
					{
						if (spdatabase.Name == this.m_DatabaseName)
						{
							this.m_Database = (SPContentDatabase)spdatabase;
							break;
						}
					}
				}
				if (this.m_Database == null)
				{
					throw new SPException("Cannot find content database");
				}
				return this.m_Database;
			}
		}

		// Token: 0x17002A36 RID: 10806
		// (get) Token: 0x06008CBC RID: 36028 RVA: 0x003DCCD4 File Offset: 0x003DAED4
		public string FailureMessage
		{
			get
			{
				return this.m_FailureMessage;
			}
		}

		// Token: 0x06008CBD RID: 36029 RVA: 0x003DCCDC File Offset: 0x003DAEDC
		public override void Execute(Guid targetInstanceId)
		{
			this.m_FailureMessage = null;
			try
			{
				if (this.IsRunning || this.Status == SPRunningJobStatus.Failed || !string.IsNullOrEmpty(this.FailureMessage))
				{
					throw new SPException(SPResource.GetString("RestoreTimerJobRestarted", new object[0]));
				}
				this.m_IsRunning = true;
				this.Update();
				this.Run();
				this.m_status = SPRunningJobStatus.Succeeded;
				base.UpdateProgress(100);
			}
			catch (Exception ex)
			{
				this.m_status = SPRunningJobStatus.Failed;
				this.m_FailureMessage = ex.Message;
				throw;
			}
			finally
			{
				this.m_IsRunning = false;
				this.Update();
				this.UpdateJobIds();
			}
		}

		// Token: 0x06008CBE RID: 36030 RVA: 0x003DCD90 File Offset: 0x003DAF90
		public override void Update()
		{
			if (this.m_PasswordChanged)
			{
				this.m_Password.UpdateSecureStringValue(this.m_Password.SecureStringValue);
				this.m_PasswordChanged = false;
			}
			base.Update();
		}

		// Token: 0x06008CBF RID: 36031 RVA: 0x003DCDC0 File Offset: 0x003DAFC0
		private void UpdateJobIds()
		{
			SPBackupRestoreConfigurationSettings spbackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
			try
			{
				if (this is SPSiteCollectionBackupJobDefinition)
				{
					spbackupRestoreConfigurationSettings.PreviousSiteCollectionBackupJobId = base.Id;
				}
				else if (this is SPExportJobDefinition)
				{
					spbackupRestoreConfigurationSettings.PreviousExportJobId = base.Id;
				}
				spbackupRestoreConfigurationSettings.Update();
			}
			catch
			{
			}
		}

		// Token: 0x06008CC0 RID: 36032
		public abstract void Run();

		// Token: 0x04004EA6 RID: 20134
		[Persisted]
		private string m_RequestedBy;

		// Token: 0x04004EA7 RID: 20135
		[Persisted]
		private SPRunningJobStatus m_status = SPRunningJobStatus.Initialized;

		// Token: 0x04004EA8 RID: 20136
		[Persisted]
		private bool m_IsRunning;

		// Token: 0x04004EA9 RID: 20137
		[Persisted]
		private string m_FailureMessage;

		// Token: 0x04004EAA RID: 20138
		[Persisted]
		private bool m_IsUnattached;

		// Token: 0x04004EAB RID: 20139
		[Persisted]
		private string m_DatabaseServer;

		// Token: 0x04004EAC RID: 20140
		[Persisted]
		private string m_DatabaseName;

		// Token: 0x04004EAD RID: 20141
		[Persisted]
		private string m_Username;

		// Token: 0x04004EAE RID: 20142
		[Persisted]
		private SPEncryptedString m_Password;

		// Token: 0x04004EAF RID: 20143
		private bool m_PasswordChanged;

		// Token: 0x04004EB0 RID: 20144
		[Persisted]
		private string m_SiteCollectionUrl;

		// Token: 0x04004EB1 RID: 20145
		private SPContentDatabase m_Database;
	}
}
