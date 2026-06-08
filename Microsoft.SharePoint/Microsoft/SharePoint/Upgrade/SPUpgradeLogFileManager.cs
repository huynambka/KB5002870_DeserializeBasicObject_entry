using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003082 RID: 12418
	internal class SPUpgradeLogFileManager
	{
		// Token: 0x17009A7E RID: 39550
		// (get) Token: 0x0601E060 RID: 122976 RVA: 0x00A602A4 File Offset: 0x00A5E4A4
		public static SPUpgradeLogFileManager Instance
		{
			get
			{
				if (SPUpgradeLogFileManager.s_Instance == null)
				{
					SPUpgradeLogFileManager spupgradeLogFileManager = new SPUpgradeLogFileManager();
					Interlocked.CompareExchange<SPUpgradeLogFileManager>(ref SPUpgradeLogFileManager.s_Instance, spupgradeLogFileManager, null);
				}
				return SPUpgradeLogFileManager.s_Instance;
			}
		}

		// Token: 0x0601E061 RID: 122977 RVA: 0x00A602D0 File Offset: 0x00A5E4D0
		public SPUpgradeLogFileManager()
		{
			this.m_logFiles = new ConcurrentDictionary<string, SPUpgradeLogFile>();
		}

		// Token: 0x17009A7F RID: 39551
		// (get) Token: 0x0601E062 RID: 122978 RVA: 0x00A602E3 File Offset: 0x00A5E4E3
		private ConcurrentDictionary<string, SPUpgradeLogFile> LogFiles
		{
			get
			{
				return this.m_logFiles;
			}
		}

		// Token: 0x0601E063 RID: 122979 RVA: 0x00A602EC File Offset: 0x00A5E4EC
		private SPUpgradeLogFile FetchLogFile(Guid sessionId, string fileName)
		{
			SPUpgradeLogFile spupgradeLogFile = null;
			while (spupgradeLogFile == null)
			{
				if (!this.LogFiles.TryGetValue(fileName, out spupgradeLogFile))
				{
					SPUpgradeLogFile spupgradeLogFile2 = new SPUpgradeLogFile(sessionId, fileName);
					if (!this.LogFiles.TryAdd(fileName, spupgradeLogFile2))
					{
						spupgradeLogFile2.Dispose();
					}
				}
			}
			return spupgradeLogFile;
		}

		// Token: 0x0601E064 RID: 122980 RVA: 0x00A60330 File Offset: 0x00A5E530
		public bool HadData(Guid sessionId, string fileName)
		{
			bool flag = false;
			if (this.LogFiles.ContainsKey(fileName))
			{
				SPUpgradeLogFile spupgradeLogFile = this.FetchLogFile(sessionId, fileName);
				flag = spupgradeLogFile.HadData;
			}
			return flag;
		}

		// Token: 0x0601E065 RID: 122981 RVA: 0x00A60360 File Offset: 0x00A5E560
		public void Log(Guid sessionId, string fileName, string line)
		{
			SPUpgradeLogFile spupgradeLogFile = this.FetchLogFile(sessionId, fileName);
			spupgradeLogFile.Log(line);
		}

		// Token: 0x0601E066 RID: 122982 RVA: 0x00A60380 File Offset: 0x00A5E580
		public void ClearSession(Guid sessionId)
		{
			try
			{
				List<string> list = new List<string>();
				foreach (KeyValuePair<string, SPUpgradeLogFile> keyValuePair in this.LogFiles)
				{
					if (keyValuePair.Value.SessionId == sessionId || sessionId == Guid.Empty)
					{
						list.Add(keyValuePair.Key);
					}
				}
				foreach (string text in list)
				{
					SPUpgradeLogFile spupgradeLogFile;
					if (this.LogFiles.TryRemove(text, out spupgradeLogFile))
					{
						spupgradeLogFile.Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2168153U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Unexpected error in clearing upgrade log manager for session {0}: {1}", new object[]
				{
					sessionId,
					ex.ToString()
				});
			}
		}

		// Token: 0x0601E067 RID: 122983 RVA: 0x00A60494 File Offset: 0x00A5E694
		public void Clear()
		{
			try
			{
				this.Flush(true);
				this.ClearSession(Guid.Empty);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2154778U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Unexpected error in clearing upgrade log manager: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0601E068 RID: 122984 RVA: 0x00A604F0 File Offset: 0x00A5E6F0
		public void Flush(bool force)
		{
			try
			{
				foreach (KeyValuePair<string, SPUpgradeLogFile> keyValuePair in this.LogFiles)
				{
					keyValuePair.Value.Flush(force);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2142741U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, "Unexpected error in flushing upgrade log manager: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0401918B RID: 102795
		private static SPUpgradeLogFileManager s_Instance;

		// Token: 0x0401918C RID: 102796
		private ConcurrentDictionary<string, SPUpgradeLogFile> m_logFiles;
	}
}
