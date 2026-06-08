using System;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CC9 RID: 3273
	internal sealed class SPRestoreDirectoryDevice : SPBackupDevice
	{
		// Token: 0x06008CAE RID: 36014 RVA: 0x003DC91A File Offset: 0x003DAB1A
		public SPRestoreDirectoryDevice(string directory)
		{
			this.Location = directory;
		}

		// Token: 0x06008CAF RID: 36015 RVA: 0x003DC92C File Offset: 0x003DAB2C
		private static string ValidateDirectory(string dir)
		{
			bool flag = false;
			DirectoryInfo directoryInfo = null;
			string text = string.Empty;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					directoryInfo = new DirectoryInfo(dir);
					if (!directoryInfo.Exists)
					{
						throw new DirectoryNotFoundException(SPResource.GetString("BackupDirNotFound", new object[]
						{
							directoryInfo.FullName,
							Environment.UserDomainName,
							Environment.UserName
						}));
					}
					FileInfo[] files = directoryInfo.GetFiles();
					int num = 0;
					while (num < files.Length && !flag)
					{
						if (files[num].Name.Equals("spbackup.xml"))
						{
							flag = true;
						}
						num++;
					}
					if (!flag)
					{
						throw new DirectoryNotFoundException(SPResource.GetString("BackupDirNotFound", new object[]
						{
							dir,
							Environment.UserDomainName,
							Environment.UserName
						}));
					}
					string text2 = Path.DirectorySeparatorChar.ToString();
					if (directoryInfo.FullName.EndsWith(text2))
					{
						text = string.Empty;
					}
					else
					{
						text = text2;
					}
				}
			}
			catch
			{
				throw;
			}
			return directoryInfo.FullName + text;
		}

		// Token: 0x17002A2E RID: 10798
		// (get) Token: 0x06008CB0 RID: 36016 RVA: 0x003DCA5C File Offset: 0x003DAC5C
		// (set) Token: 0x06008CB1 RID: 36017 RVA: 0x003DCA64 File Offset: 0x003DAC64
		public override string Location
		{
			get
			{
				return this.m_Directory;
			}
			set
			{
				this.m_Directory = SPRestoreDirectoryDevice.ValidateDirectory(value);
			}
		}

		// Token: 0x04004EA5 RID: 20133
		private string m_Directory;
	}
}
