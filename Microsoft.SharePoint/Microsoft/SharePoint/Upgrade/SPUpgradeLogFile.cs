using System;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003080 RID: 12416
	internal class SPUpgradeLogFile : SPUpgradeLogFileBase
	{
		// Token: 0x0601E053 RID: 122963 RVA: 0x00A60022 File Offset: 0x00A5E222
		public SPUpgradeLogFile(Guid sessionId, string fileName)
			: base(sessionId, fileName)
		{
			this.m_fileInfo = null;
		}

		// Token: 0x17009A77 RID: 39543
		// (get) Token: 0x0601E054 RID: 122964 RVA: 0x00A60084 File Offset: 0x00A5E284
		private FileInfo Info
		{
			get
			{
				if (this.m_fileInfo == null)
				{
					SecurityContext.RunAsProcess(delegate
					{
						this.m_fileInfo = new FileInfo(base.Name);
						base.HadData = base.HadData || (this.m_fileInfo.Exists && this.m_fileInfo.Length > 0L);
					});
				}
				return this.m_fileInfo;
			}
		}

		// Token: 0x17009A78 RID: 39544
		// (get) Token: 0x0601E055 RID: 122965 RVA: 0x00A600D0 File Offset: 0x00A5E2D0
		protected override Stream LogStream
		{
			get
			{
				if (this.m_LogStream == null)
				{
					SecurityContext.RunAsProcess(delegate
					{
						this.m_LogStream = this.Info.Open(FileMode.Append, FileAccess.Write, FileShare.Read);
					});
				}
				return this.m_LogStream;
			}
		}

		// Token: 0x04019188 RID: 102792
		private FileInfo m_fileInfo;
	}
}
