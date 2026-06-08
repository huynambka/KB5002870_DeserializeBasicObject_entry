using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CB9 RID: 3257
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPBackupRestoreSettings : SPAutoSerializingObject
	{
		// Token: 0x06008BF9 RID: 35833 RVA: 0x003D8E64 File Offset: 0x003D7064
		internal SPBackupRestoreSettings()
		{
			this.m_BackupMethod = SPBackupMethodType.None;
			this.m_IndividualItem = string.Empty;
			this.m_iUpdateProgress = 5;
			this.m_UpdateProgress = new SPPercentage(this.m_iUpdateProgress);
			this.m_CurrentCulture = CultureInfo.CurrentCulture.ToString();
			this.m_CurrentUICulture = CultureInfo.CurrentUICulture.ToString();
		}

		// Token: 0x170029F4 RID: 10740
		// (get) Token: 0x06008BFA RID: 35834 RVA: 0x003D8EC1 File Offset: 0x003D70C1
		public bool IsBackup
		{
			get
			{
				return this is SPBackupSettings;
			}
		}

		// Token: 0x170029F5 RID: 10741
		// (get) Token: 0x06008BFB RID: 35835 RVA: 0x003D8ECC File Offset: 0x003D70CC
		// (set) Token: 0x06008BFC RID: 35836 RVA: 0x003D8ED4 File Offset: 0x003D70D4
		public bool IsVerbose
		{
			get
			{
				return this.m_IsVerbose;
			}
			set
			{
				this.m_IsVerbose = value;
			}
		}

		// Token: 0x170029F6 RID: 10742
		// (get) Token: 0x06008BFD RID: 35837 RVA: 0x003D8EDD File Offset: 0x003D70DD
		// (set) Token: 0x06008BFE RID: 35838 RVA: 0x003D8EE5 File Offset: 0x003D70E5
		public string BackupDevice
		{
			get
			{
				return this.m_BackupDevice;
			}
			set
			{
				this.m_BackupDevice = value;
			}
		}

		// Token: 0x170029F7 RID: 10743
		// (get) Token: 0x06008BFF RID: 35839 RVA: 0x003D8EEE File Offset: 0x003D70EE
		// (set) Token: 0x06008C00 RID: 35840 RVA: 0x003D8EF6 File Offset: 0x003D70F6
		internal ushort CurrentDirectoryNumber
		{
			get
			{
				return this.m_CurrentDirectoryNumber;
			}
			set
			{
				this.m_CurrentDirectoryNumber = value;
			}
		}

		// Token: 0x170029F8 RID: 10744
		// (get) Token: 0x06008C01 RID: 35841 RVA: 0x003D8EFF File Offset: 0x003D70FF
		// (set) Token: 0x06008C02 RID: 35842 RVA: 0x003D8F07 File Offset: 0x003D7107
		public string IndividualItem
		{
			get
			{
				return this.m_IndividualItem;
			}
			set
			{
				if (value == null)
				{
					this.m_IndividualItem = string.Empty;
					return;
				}
				this.m_IndividualItem = value;
			}
		}

		// Token: 0x170029F9 RID: 10745
		// (get) Token: 0x06008C03 RID: 35843 RVA: 0x003D8F1F File Offset: 0x003D711F
		// (set) Token: 0x06008C04 RID: 35844 RVA: 0x003D8F31 File Offset: 0x003D7131
		public SPBackupMethodType BackupMethod
		{
			get
			{
				if (this.ConfigurationOnly)
				{
					return SPBackupMethodType.Full;
				}
				return this.m_BackupMethod;
			}
			set
			{
				this.m_BackupMethod = value;
			}
		}

		// Token: 0x170029FA RID: 10746
		// (get) Token: 0x06008C05 RID: 35845 RVA: 0x003D8F3A File Offset: 0x003D713A
		// (set) Token: 0x06008C06 RID: 35846 RVA: 0x003D8F42 File Offset: 0x003D7142
		public bool ConfigurationOnly
		{
			get
			{
				return this.m_ConfigurationOnly;
			}
			set
			{
				this.m_ConfigurationOnly = value;
			}
		}

		// Token: 0x170029FB RID: 10747
		// (get) Token: 0x06008C07 RID: 35847 RVA: 0x003D8F4B File Offset: 0x003D714B
		// (set) Token: 0x06008C08 RID: 35848 RVA: 0x003D8F53 File Offset: 0x003D7153
		internal Version BuildVersion
		{
			get
			{
				return this.m_BuildVersion;
			}
			set
			{
				this.m_BuildVersion = value;
			}
		}

		// Token: 0x170029FC RID: 10748
		// (get) Token: 0x06008C09 RID: 35849 RVA: 0x003D8F5C File Offset: 0x003D715C
		// (set) Token: 0x06008C0A RID: 35850 RVA: 0x003D8F6A File Offset: 0x003D716A
		internal CultureInfo CurrentCulture
		{
			get
			{
				return new CultureInfo(this.m_CurrentCulture, false);
			}
			set
			{
				if (value != null)
				{
					this.m_CurrentCulture = value.ToString();
				}
			}
		}

		// Token: 0x170029FD RID: 10749
		// (get) Token: 0x06008C0B RID: 35851 RVA: 0x003D8F7B File Offset: 0x003D717B
		// (set) Token: 0x06008C0C RID: 35852 RVA: 0x003D8F89 File Offset: 0x003D7189
		internal CultureInfo CurrentUICulture
		{
			get
			{
				return new CultureInfo(this.m_CurrentUICulture, false);
			}
			set
			{
				if (value != null)
				{
					this.m_CurrentUICulture = value.ToString();
				}
			}
		}

		// Token: 0x170029FE RID: 10750
		// (get) Token: 0x06008C0D RID: 35853 RVA: 0x003D8F9A File Offset: 0x003D719A
		// (set) Token: 0x06008C0E RID: 35854 RVA: 0x003D8FA7 File Offset: 0x003D71A7
		public int UpdateProgress
		{
			get
			{
				return this.m_UpdateProgress.Value;
			}
			set
			{
				if (value == 0)
				{
					throw new SPException(SPResource.GetString("InvalidPercentage", new object[0]));
				}
				this.m_iUpdateProgress = value;
				this.m_UpdateProgress.Value = value;
			}
		}

		// Token: 0x06008C0F RID: 35855 RVA: 0x003D8FD8 File Offset: 0x003D71D8
		internal bool SetBackupMethod(string backupMethod)
		{
			bool flag = true;
			try
			{
				this.m_BackupMethod = SPBackupRestoreSettings.GetBackupMethod(backupMethod);
			}
			catch (ArgumentException)
			{
				this.m_BackupMethod = SPBackupMethodType.None;
				flag = false;
			}
			return flag;
		}

		// Token: 0x06008C10 RID: 35856 RVA: 0x003D9014 File Offset: 0x003D7214
		public virtual void Validate()
		{
			if (!this.IsBackup && !(this is SPRestoreSettings))
			{
				throw new SPException("This should be a SPRestoreSettings");
			}
		}

		// Token: 0x06008C11 RID: 35857 RVA: 0x003D9034 File Offset: 0x003D7234
		internal virtual void LogSettings(SPBackupRestore br)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[]
			{
				SPResource.GetString("BackupRestoreSettings", new object[0]),
				Environment.NewLine
			}), new object[0]);
			stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}{1}", new object[]
			{
				this.IsBackup ? SPResource.GetString("Backup", new object[0]) : SPResource.GetString("Restore", new object[0]),
				Environment.NewLine
			}), new object[0]);
			stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[]
			{
				SPResource.GetString("BackupStatusBackupMethod", new object[0]),
				this.m_BackupMethod,
				Environment.NewLine
			}), new object[0]);
			stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[]
			{
				SPResource.GetString("BackupStatusTopComponent", new object[0]),
				this.m_IndividualItem,
				Environment.NewLine
			}), new object[0]);
			stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[]
			{
				SPResource.GetString("BackupStatusDirectory", new object[0]),
				this.m_BackupDevice,
				Environment.NewLine
			}), new object[0]);
			stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[]
			{
				SPResource.GetString("BackupConfigurationOnly", new object[0]),
				this.m_ConfigurationOnly,
				Environment.NewLine
			}), new object[0]);
			stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}", new object[]
			{
				SPResource.GetString("BackupUpdateProgress", new object[0]),
				this.m_UpdateProgress
			}), new object[0]);
			br.Log(SPBackupRestoreLogSeverity.None, stringBuilder.ToString());
		}

		// Token: 0x06008C12 RID: 35858 RVA: 0x003D926C File Offset: 0x003D746C
		internal static SPBackupMethodType GetBackupMethod(string backupMethod)
		{
			return (SPBackupMethodType)Enum.Parse(typeof(SPBackupMethodType), backupMethod, true);
		}

		// Token: 0x06008C13 RID: 35859 RVA: 0x003D9294 File Offset: 0x003D7494
		internal static SPRestoreMethodType GetRestoreMethod(string restoreMethod)
		{
			return (SPRestoreMethodType)Enum.Parse(typeof(SPRestoreMethodType), restoreMethod, true);
		}

		// Token: 0x06008C14 RID: 35860 RVA: 0x003D92BC File Offset: 0x003D74BC
		public static SPBackupSettings GetBackupSettings(string directory, string backupMethod)
		{
			SPBackupSettings spbackupSettings = new SPBackupSettings(SPFarm.Local);
			if (!spbackupSettings.SetBackupMethod(backupMethod))
			{
				throw new ArgumentException(SPResource.GetString("InvalidBackupMethod", new object[0]));
			}
			spbackupSettings.BackupDevice = directory;
			return spbackupSettings;
		}

		// Token: 0x06008C15 RID: 35861 RVA: 0x003D9300 File Offset: 0x003D7500
		public static SPRestoreSettings GetRestoreSettings(string directory, string restoreMethod)
		{
			SPRestoreSettings sprestoreSettings = new SPRestoreSettings();
			if (!sprestoreSettings.SetRestoreMethod(restoreMethod))
			{
				throw new ArgumentException(SPResource.GetString("InvalidRestoreMethod", new object[0]));
			}
			sprestoreSettings.BackupDevice = directory;
			return sprestoreSettings;
		}

		// Token: 0x04004E5D RID: 20061
		[Persisted]
		private bool m_IsVerbose;

		// Token: 0x04004E5E RID: 20062
		[Persisted]
		private SPBackupMethodType m_BackupMethod;

		// Token: 0x04004E5F RID: 20063
		[Persisted]
		private string m_IndividualItem;

		// Token: 0x04004E60 RID: 20064
		[Persisted]
		private string m_BackupDevice;

		// Token: 0x04004E61 RID: 20065
		[Persisted]
		private Version m_BuildVersion;

		// Token: 0x04004E62 RID: 20066
		[Persisted]
		private string m_CurrentCulture;

		// Token: 0x04004E63 RID: 20067
		[Persisted]
		private string m_CurrentUICulture;

		// Token: 0x04004E64 RID: 20068
		[Persisted]
		private int m_iUpdateProgress;

		// Token: 0x04004E65 RID: 20069
		private SPPercentage m_UpdateProgress;

		// Token: 0x04004E66 RID: 20070
		[Persisted]
		private ushort m_CurrentDirectoryNumber;

		// Token: 0x04004E67 RID: 20071
		[Persisted]
		private bool m_ConfigurationOnly;
	}
}
