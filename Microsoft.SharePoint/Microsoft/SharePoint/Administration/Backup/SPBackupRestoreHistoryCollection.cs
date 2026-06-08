using System;
using System.Collections;
using System.IO;
using System.Runtime.CompilerServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CA5 RID: 3237
	internal class SPBackupRestoreHistoryCollection
	{
		// Token: 0x06008AE9 RID: 35561 RVA: 0x003D540C File Offset: 0x003D360C
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal static SPBackupRestoreHistory Get(string directory)
		{
			SPBackupRestoreHistoryCollection.HistoryContainer historyContainer = null;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(directory);
					if (directoryInfo == null || !directoryInfo.Exists)
					{
						throw new DirectoryNotFoundException(SPResource.GetString("BackupDirNotFound", new object[]
						{
							directory,
							Environment.UserDomainName,
							Environment.UserName
						}));
					}
					string fullName = directoryInfo.FullName;
					historyContainer = (SPBackupRestoreHistoryCollection.HistoryContainer)SPBackupRestoreHistoryCollection.m_HistoryCollection[fullName];
					if (historyContainer == null)
					{
						historyContainer = new SPBackupRestoreHistoryCollection.HistoryContainer();
						historyContainer.History = new SPBackupRestoreHistory(fullName);
						historyContainer.History.Open();
						if (historyContainer.History.History.Count > 0)
						{
							SPBackupRestoreHistoryCollection.m_HistoryCollection[fullName] = historyContainer;
						}
					}
					else if (historyContainer.LastUpdate < DateTime.UtcNow.AddHours(-4.0))
					{
						historyContainer.History.Open();
						if (historyContainer.History.History.Count > 0)
						{
							SPBackupRestoreHistoryCollection.m_HistoryCollection[fullName] = historyContainer;
						}
					}
				}
			}
			catch
			{
				throw;
			}
			return historyContainer.History;
		}

		// Token: 0x06008AEA RID: 35562 RVA: 0x003D5568 File Offset: 0x003D3768
		private SPBackupRestoreHistoryCollection()
		{
		}

		// Token: 0x04004E02 RID: 19970
		private static Hashtable m_HistoryCollection = new Hashtable();

		// Token: 0x02000CA6 RID: 3238
		private class HistoryContainer
		{
			// Token: 0x17002989 RID: 10633
			// (get) Token: 0x06008AEC RID: 35564 RVA: 0x003D557C File Offset: 0x003D377C
			// (set) Token: 0x06008AED RID: 35565 RVA: 0x003D5584 File Offset: 0x003D3784
			public SPBackupRestoreHistory History
			{
				get
				{
					return this.m_History;
				}
				set
				{
					this.m_LastUpdate = DateTime.UtcNow;
					this.m_History = value;
				}
			}

			// Token: 0x1700298A RID: 10634
			// (get) Token: 0x06008AEE RID: 35566 RVA: 0x003D5598 File Offset: 0x003D3798
			public DateTime LastUpdate
			{
				get
				{
					return this.m_LastUpdate;
				}
			}

			// Token: 0x04004E03 RID: 19971
			private DateTime m_LastUpdate;

			// Token: 0x04004E04 RID: 19972
			private SPBackupRestoreHistory m_History;
		}
	}
}
