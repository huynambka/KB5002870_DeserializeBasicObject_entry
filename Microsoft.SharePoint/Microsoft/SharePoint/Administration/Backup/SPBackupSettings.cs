using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CBB RID: 3259
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPBackupSettings : SPBackupRestoreSettings
	{
		// Token: 0x06008C2B RID: 35883 RVA: 0x003D96A0 File Offset: 0x003D78A0
		public SPBackupSettings()
		{
		}

		// Token: 0x06008C2C RID: 35884 RVA: 0x003D96BC File Offset: 0x003D78BC
		internal SPBackupSettings(SPFarm farm)
		{
			SPBackupRestoreConfigurationSettings spbackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(farm);
			this.BackupThreads = spbackupRestoreConfigurationSettings.BackupThreads;
		}

		// Token: 0x17002A08 RID: 10760
		// (get) Token: 0x06008C2D RID: 35885 RVA: 0x003D96F4 File Offset: 0x003D78F4
		// (set) Token: 0x06008C2E RID: 35886 RVA: 0x003D96FC File Offset: 0x003D78FC
		public SPFarm Farm
		{
			get
			{
				return this.m_Farm;
			}
			internal set
			{
				this.m_Farm = value;
			}
		}

		// Token: 0x17002A09 RID: 10761
		// (get) Token: 0x06008C2F RID: 35887 RVA: 0x003D9705 File Offset: 0x003D7905
		// (set) Token: 0x06008C30 RID: 35888 RVA: 0x003D970D File Offset: 0x003D790D
		public int BackupThreads
		{
			get
			{
				return this.m_BackupThreads;
			}
			set
			{
				if (value < 1 || value > 10)
				{
					throw new ArgumentException();
				}
				this.m_BackupThreads = value;
			}
		}

		// Token: 0x06008C31 RID: 35889 RVA: 0x003D9728 File Offset: 0x003D7928
		internal override void LogSettings(SPBackupRestore br)
		{
			StringBuilder stringBuilder = new StringBuilder();
			base.LogSettings(br);
			stringBuilder.AppendFormat(string.Format(CultureInfo.InvariantCulture, "\t{0}: {1}{2}", new object[]
			{
				SPResource.GetString("BackupThreadCount", new object[0]),
				this.m_BackupThreads,
				Environment.NewLine
			}), new object[0]);
			br.Log(SPBackupRestoreLogSeverity.None, stringBuilder.ToString());
		}

		// Token: 0x04004E71 RID: 20081
		[Persisted]
		private int m_BackupThreads = 3;

		// Token: 0x04004E72 RID: 20082
		private SPFarm m_Farm = SPFarm.Local;
	}
}
