using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CCB RID: 3275
	[Guid("B2515D38-3CEB-4FA3-B89F-AFE7F80A42B9")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal sealed class SPSiteCollectionBackupJobDefinition : SPUnattachedContentDatabaseJobDefinition
	{
		// Token: 0x06008CC1 RID: 36033 RVA: 0x003DCE20 File Offset: 0x003DB020
		public SPSiteCollectionBackupJobDefinition()
		{
		}

		// Token: 0x06008CC2 RID: 36034 RVA: 0x003DCE28 File Offset: 0x003DB028
		public SPSiteCollectionBackupJobDefinition(SPSite site, string filename, bool overwrite)
			: base("Site Collection Backup", site)
		{
			this.m_Filename = filename;
			this.m_Overwrite = overwrite;
		}

		// Token: 0x17002A37 RID: 10807
		// (get) Token: 0x06008CC3 RID: 36035 RVA: 0x003DCE44 File Offset: 0x003DB044
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SiteCollectionBackupTimerJobName", new object[0]);
			}
		}

		// Token: 0x17002A38 RID: 10808
		// (get) Token: 0x06008CC4 RID: 36036 RVA: 0x003DCE56 File Offset: 0x003DB056
		public string Filename
		{
			get
			{
				return this.m_Filename;
			}
		}

		// Token: 0x17002A39 RID: 10809
		// (get) Token: 0x06008CC5 RID: 36037 RVA: 0x003DCE5E File Offset: 0x003DB05E
		public bool Overwrite
		{
			get
			{
				return this.m_Overwrite;
			}
		}

		// Token: 0x17002A3A RID: 10810
		// (get) Token: 0x06008CC6 RID: 36038 RVA: 0x003DCE66 File Offset: 0x003DB066
		public override string Description
		{
			get
			{
				return SPResource.GetString("SiteCollectionJobDefinitionDesctiption", new object[0]);
			}
		}

		// Token: 0x06008CC7 RID: 36039 RVA: 0x003DCE78 File Offset: 0x003DB078
		public override void Run()
		{
			string text = base.SiteCollectionUrl.Trim(new char[] { '/' });
			this.validateFileName();
			ULSEvent.eventWSSSiteCollectionBackupRestoreInformation.Send(SPResource.GetString("BackupLowercase", new object[0]), base.RequestedBy, text, this.Filename);
			base.Database.Sites.Backup(text, this.Filename, this.Overwrite);
		}

		// Token: 0x06008CC8 RID: 36040 RVA: 0x003DCEE8 File Offset: 0x003DB0E8
		private void validateFileName()
		{
			if (File.Exists(this.Filename) && !this.Overwrite)
			{
				throw new SPException(SPResource.GetString("BackupFileAlreadyExists", new object[] { this.Filename }));
			}
			if (Directory.Exists(this.Filename))
			{
				throw new SPException(SPResource.GetString("BackupFileIsExistingDirectory", new object[] { this.Filename }));
			}
			string directoryName = Path.GetDirectoryName(this.Filename);
			if (string.IsNullOrEmpty(directoryName))
			{
				throw new SPException(SPResource.GetString("BackupDirEmpty", new object[0]));
			}
			if (!Directory.Exists(directoryName))
			{
				throw new SPException(SPResource.GetString("BackupDirNotFound", new object[]
				{
					directoryName,
					Environment.UserDomainName,
					Environment.UserName
				}));
			}
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(directoryName);
					directoryInfo.GetFiles();
				}
			}
			catch (Exception ex)
			{
				throw new SPException(ex.Message);
			}
		}

		// Token: 0x04004EB2 RID: 20146
		[Persisted]
		private bool m_Overwrite;

		// Token: 0x04004EB3 RID: 20147
		[Persisted]
		private string m_Filename;
	}
}
