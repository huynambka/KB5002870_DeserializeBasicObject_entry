using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020000A9 RID: 169
	internal class DeletedBlobSizeByPartitionLog : SPSimpleUsageEvent
	{
		// Token: 0x06000502 RID: 1282 RVA: 0x0008149F File Offset: 0x0007F69F
		public DeletedBlobSizeByPartitionLog(string pServerName, string pDatabaseName, int pPartition, int pcount, long pSize)
		{
			this.ServerName = pServerName;
			this.DatabaseName = pDatabaseName;
			this.Partition = pPartition;
			this.count = pcount;
			this.Size = pSize;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x000814CC File Offset: 0x0007F6CC
		internal DeletedBlobSizeByPartitionLog()
		{
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x000814D4 File Offset: 0x0007F6D4
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "ServerName", this.ServerName },
					{ "DatabaseName", this.DatabaseName },
					{ "Partition", this.Partition },
					{ "count", this.count },
					{ "Size", this.Size }
				};
			}
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0008154C File Offset: 0x0007F74C
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("DeletedBlobSizeByPartitionLog", this.PropertyDictionary);
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00081560 File Offset: 0x0007F760
		public static void WriteLog(string pServerName, string pDatabaseName, int pPartition, int pcount, long pSize)
		{
			SPSimpleUsageEventLog.WriteLog("DeletedBlobSizeByPartitionLog", new Dictionary<string, object>
			{
				{ "ServerName", pServerName },
				{ "DatabaseName", pDatabaseName },
				{ "Partition", pPartition },
				{ "count", pcount },
				{ "Size", pSize }
			});
		}

		// Token: 0x04000497 RID: 1175
		internal string ServerName;

		// Token: 0x04000498 RID: 1176
		internal string DatabaseName;

		// Token: 0x04000499 RID: 1177
		internal int Partition;

		// Token: 0x0400049A RID: 1178
		internal int count;

		// Token: 0x0400049B RID: 1179
		internal long Size;
	}
}
