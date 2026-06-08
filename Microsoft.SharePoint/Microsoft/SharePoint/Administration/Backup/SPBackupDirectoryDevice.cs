using System;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C9B RID: 3227
	internal sealed class SPBackupDirectoryDevice : SPBackupDevice
	{
		// Token: 0x06008A5C RID: 35420 RVA: 0x003D39DB File Offset: 0x003D1BDB
		public SPBackupDirectoryDevice(string directory)
			: this(directory, 0)
		{
		}

		// Token: 0x06008A5D RID: 35421 RVA: 0x003D39E5 File Offset: 0x003D1BE5
		internal SPBackupDirectoryDevice(string directory, ushort startDir)
		{
			this.m_DirGenerator = new SPDirectoryNameGenerator(startDir);
			this.Location = directory;
		}

		// Token: 0x06008A5E RID: 35422 RVA: 0x003D3A00 File Offset: 0x003D1C00
		[MethodImpl(MethodImplOptions.Synchronized)]
		private static string ValidateDirectory(string dir, SPDirectoryNameGenerator dirGen)
		{
			string text = string.Empty;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(dir);
					if (!directoryInfo.Exists)
					{
						SPBackupDirectoryDevice.CreateDirectoryAsProcessAccount(directoryInfo.FullName);
					}
					text = directoryInfo.FullName + Path.DirectorySeparatorChar;
					bool flag = false;
					while (!flag)
					{
						string text2 = dirGen.NextDirectoryName();
						DirectoryInfo directoryInfo2 = new DirectoryInfo(text + text2);
						if (!directoryInfo2.Exists)
						{
							SPBackupDirectoryDevice.CreateDirectoryAsProcessAccount(directoryInfo2.FullName);
							text = directoryInfo2.FullName + Path.DirectorySeparatorChar;
							flag = true;
						}
					}
				}
			}
			catch
			{
				throw;
			}
			return text;
		}

		// Token: 0x17002951 RID: 10577
		// (get) Token: 0x06008A5F RID: 35423 RVA: 0x003D3AC4 File Offset: 0x003D1CC4
		// (set) Token: 0x06008A60 RID: 35424 RVA: 0x003D3ACC File Offset: 0x003D1CCC
		public override string Location
		{
			get
			{
				return this.m_Directory;
			}
			set
			{
				this.m_Directory = SPBackupDirectoryDevice.ValidateDirectory(value, this.m_DirGenerator);
			}
		}

		// Token: 0x17002952 RID: 10578
		// (get) Token: 0x06008A61 RID: 35425 RVA: 0x003D3AE0 File Offset: 0x003D1CE0
		internal string CurrentDirectoryName
		{
			get
			{
				return this.m_DirGenerator.CurrentDirectoryName;
			}
		}

		// Token: 0x17002953 RID: 10579
		// (get) Token: 0x06008A62 RID: 35426 RVA: 0x003D3AED File Offset: 0x003D1CED
		internal ushort CurrentDirectoryNumber
		{
			get
			{
				return this.m_DirGenerator.CurrentDirectoryNumber;
			}
		}

		// Token: 0x06008A63 RID: 35427 RVA: 0x003D3AFC File Offset: 0x003D1CFC
		internal static void CreateDirectoryAsProcessAccount(string strDir)
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(strDir);
					if (!directoryInfo.Exists)
					{
						directoryInfo.Create();
					}
					directoryInfo.Refresh();
					if (!directoryInfo.Exists)
					{
						throw new DirectoryNotFoundException();
					}
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x04004DDA RID: 19930
		private string m_Directory;

		// Token: 0x04004DDB RID: 19931
		private SPDirectoryNameGenerator m_DirGenerator;
	}
}
