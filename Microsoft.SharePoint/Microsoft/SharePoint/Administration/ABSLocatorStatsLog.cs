using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020000A7 RID: 167
	internal class ABSLocatorStatsLog : SPSimpleUsageEvent
	{
		// Token: 0x060004F8 RID: 1272 RVA: 0x00081191 File Offset: 0x0007F391
		public ABSLocatorStatsLog(string pServerName, string pDatabaseName, string pABSLocatorId, int pCount)
		{
			this.ServerName = pServerName;
			this.DatabaseName = pDatabaseName;
			this.ABSLocatorId = pABSLocatorId;
			this.Count = pCount;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x000811B6 File Offset: 0x0007F3B6
		internal ABSLocatorStatsLog()
		{
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x000811C0 File Offset: 0x0007F3C0
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "ServerName", this.ServerName },
					{ "DatabaseName", this.DatabaseName },
					{ "ABSLocatorId", this.ABSLocatorId },
					{ "Count", this.Count }
				};
			}
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x0008121D File Offset: 0x0007F41D
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ABSLocatorStatsLog", this.PropertyDictionary);
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00081230 File Offset: 0x0007F430
		public static void WriteLog(string pServerName, string pDatabaseName, string pABSLocatorId, int pCount)
		{
			SPSimpleUsageEventLog.WriteLog("ABSLocatorStatsLog", new Dictionary<string, object>
			{
				{ "ServerName", pServerName },
				{ "DatabaseName", pDatabaseName },
				{ "ABSLocatorId", pABSLocatorId },
				{ "Count", pCount }
			});
		}

		// Token: 0x04000489 RID: 1161
		internal string ServerName;

		// Token: 0x0400048A RID: 1162
		internal string DatabaseName;

		// Token: 0x0400048B RID: 1163
		internal string ABSLocatorId;

		// Token: 0x0400048C RID: 1164
		internal int Count;
	}
}
