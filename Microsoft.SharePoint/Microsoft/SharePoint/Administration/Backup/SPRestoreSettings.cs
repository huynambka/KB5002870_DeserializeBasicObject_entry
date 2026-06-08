using System;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CBA RID: 3258
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPRestoreSettings : SPBackupRestoreSettings
	{
		// Token: 0x06008C16 RID: 35862 RVA: 0x003D933C File Offset: 0x003D753C
		public SPRestoreSettings()
		{
			SPBackupRestoreConfigurationSettings spbackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
			if (spbackupRestoreConfigurationSettings == null)
			{
				this.RestoreThreads = 1;
				return;
			}
			this.RestoreThreads = spbackupRestoreConfigurationSettings.RestoreThreads;
		}

		// Token: 0x170029FF RID: 10751
		// (get) Token: 0x06008C17 RID: 35863 RVA: 0x003D9389 File Offset: 0x003D7589
		// (set) Token: 0x06008C18 RID: 35864 RVA: 0x003D9391 File Offset: 0x003D7591
		public SPRestoreMethodType RestoreMethod
		{
			get
			{
				return this.m_RestoreMethod;
			}
			set
			{
				this.m_RestoreMethod = value;
			}
		}

		// Token: 0x17002A00 RID: 10752
		// (get) Token: 0x06008C19 RID: 35865 RVA: 0x003D939A File Offset: 0x003D759A
		// (set) Token: 0x06008C1A RID: 35866 RVA: 0x003D93A2 File Offset: 0x003D75A2
		public int RestoreThreads
		{
			get
			{
				return this.m_RestoreThreads;
			}
			set
			{
				if (value < 1 || value > 10)
				{
					throw new ArgumentException();
				}
				this.m_RestoreThreads = value;
			}
		}

		// Token: 0x17002A01 RID: 10753
		// (get) Token: 0x06008C1B RID: 35867 RVA: 0x003D93BA File Offset: 0x003D75BA
		// (set) Token: 0x06008C1C RID: 35868 RVA: 0x003D93C2 File Offset: 0x003D75C2
		public Guid BackupId
		{
			get
			{
				return this.m_BackupId;
			}
			set
			{
				this.m_BackupId = value;
			}
		}

		// Token: 0x17002A02 RID: 10754
		// (get) Token: 0x06008C1D RID: 35869 RVA: 0x003D93CB File Offset: 0x003D75CB
		// (set) Token: 0x06008C1E RID: 35870 RVA: 0x003D93D3 File Offset: 0x003D75D3
		public bool PreserveContentDatabaseChangeLog
		{
			get
			{
				return this.m_PreserveChangeLog;
			}
			set
			{
				this.m_PreserveChangeLog = value;
			}
		}

		// Token: 0x17002A03 RID: 10755
		// (get) Token: 0x06008C1F RID: 35871 RVA: 0x003D93DC File Offset: 0x003D75DC
		// (set) Token: 0x06008C20 RID: 35872 RVA: 0x003D93E4 File Offset: 0x003D75E4
		internal bool RestoreConfigurationDatabaseOnly
		{
			get
			{
				return this.m_RestoreConfigurationDatabaseOnly;
			}
			set
			{
				this.m_RestoreConfigurationDatabaseOnly = value;
			}
		}

		// Token: 0x17002A04 RID: 10756
		// (get) Token: 0x06008C21 RID: 35873 RVA: 0x003D93ED File Offset: 0x003D75ED
		// (set) Token: 0x06008C22 RID: 35874 RVA: 0x003D93F5 File Offset: 0x003D75F5
		internal bool RestoreEntireFarm
		{
			get
			{
				return this.m_RestoreEntireFarm;
			}
			set
			{
				this.m_RestoreEntireFarm = value;
			}
		}

		// Token: 0x17002A05 RID: 10757
		// (get) Token: 0x06008C23 RID: 35875 RVA: 0x003D93FE File Offset: 0x003D75FE
		// (set) Token: 0x06008C24 RID: 35876 RVA: 0x003D9415 File Offset: 0x003D7615
		public string FarmAdminLoginName
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_FarmAdminLoginName))
				{
					return null;
				}
				return this.m_FarmAdminLoginName;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.m_FarmAdminLoginName = null;
					return;
				}
				this.m_FarmAdminLoginName = value;
			}
		}

		// Token: 0x17002A06 RID: 10758
		// (get) Token: 0x06008C25 RID: 35877 RVA: 0x003D942E File Offset: 0x003D762E
		// (set) Token: 0x06008C26 RID: 35878 RVA: 0x003D9436 File Offset: 0x003D7636
		public SecureString FarmAdminPassword
		{
			get
			{
				return this.m_FarmAdminPassword;
			}
			set
			{
				this.m_FarmAdminPassword = value;
			}
		}

		// Token: 0x17002A07 RID: 10759
		// (get) Token: 0x06008C27 RID: 35879 RVA: 0x003D943F File Offset: 0x003D763F
		// (set) Token: 0x06008C28 RID: 35880 RVA: 0x003D9447 File Offset: 0x003D7647
		internal SecureString MasterPassphrase
		{
			get
			{
				return this.m_MasterPassphrase;
			}
			set
			{
				this.m_MasterPassphrase = value;
			}
		}

		// Token: 0x06008C29 RID: 35881 RVA: 0x003D9450 File Offset: 0x003D7650
		internal bool SetRestoreMethod(string restoreMethod)
		{
			bool flag = true;
			try
			{
				this.m_RestoreMethod = SPBackupRestoreSettings.GetRestoreMethod(restoreMethod);
			}
			catch (ArgumentException)
			{
				this.m_RestoreMethod = SPRestoreMethodType.None;
				flag = false;
			}
			return flag;
		}

		// Token: 0x06008C2A RID: 35882 RVA: 0x003D948C File Offset: 0x003D768C
		internal override void LogSettings(SPBackupRestore br)
		{
			StringBuilder stringBuilder = new StringBuilder();
			base.LogSettings(br);
			stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[]
			{
				SPResource.GetString("BackupStatusRestoreMethod", new object[0]),
				this.m_RestoreMethod,
				Environment.NewLine
			}), new object[0]);
			if (!this.m_BackupId.Equals(Guid.Empty))
			{
				stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[]
				{
					SPResource.GetString("BackupStatusBackupId", new object[0]),
					this.m_BackupId,
					Environment.NewLine
				}), new object[0]);
			}
			if (this.RestoreEntireFarm)
			{
				stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}{1}", new object[]
				{
					SPResource.GetString("RestoringEntireFarm", new object[0]),
					Environment.NewLine
				}), new object[0]);
			}
			if (this.FarmAdminLoginName != null)
			{
				stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[]
				{
					SPResource.GetString("FarmAccountLoginName", new object[0]),
					this.FarmAdminLoginName,
					Environment.NewLine
				}), new object[0]);
			}
			stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[]
			{
				SPResource.GetString("RestoreThreadCount", new object[0]),
				this.m_RestoreThreads,
				Environment.NewLine
			}), new object[0]);
			stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[]
			{
				SPResource.GetString("PreserveContentDatabaseChangeLog", new object[0]),
				this.PreserveContentDatabaseChangeLog,
				Environment.NewLine
			}), new object[0]);
			br.Log(SPBackupRestoreLogSeverity.None, stringBuilder.ToString());
		}

		// Token: 0x04004E68 RID: 20072
		[Persisted]
		private bool m_RestoreEntireFarm;

		// Token: 0x04004E69 RID: 20073
		private bool m_RestoreConfigurationDatabaseOnly;

		// Token: 0x04004E6A RID: 20074
		[Persisted]
		private SPRestoreMethodType m_RestoreMethod;

		// Token: 0x04004E6B RID: 20075
		[Persisted]
		private Guid m_BackupId = Guid.Empty;

		// Token: 0x04004E6C RID: 20076
		[Persisted]
		private int m_RestoreThreads = 3;

		// Token: 0x04004E6D RID: 20077
		[Persisted]
		private string m_FarmAdminLoginName;

		// Token: 0x04004E6E RID: 20078
		[Persisted]
		private SecureString m_FarmAdminPassword;

		// Token: 0x04004E6F RID: 20079
		[Persisted]
		private SecureString m_MasterPassphrase;

		// Token: 0x04004E70 RID: 20080
		[Persisted]
		private bool m_PreserveChangeLog;
	}
}
