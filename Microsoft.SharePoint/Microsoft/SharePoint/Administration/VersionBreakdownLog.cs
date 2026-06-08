using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020000A8 RID: 168
	internal class VersionBreakdownLog : SPSimpleUsageEvent
	{
		// Token: 0x060004FD RID: 1277 RVA: 0x00081284 File Offset: 0x0007F484
		public VersionBreakdownLog(string pServerName, string pDatabaseName, string pextension, int ppartition, long pTotalSizeOfCurrentVersion, long pCountOfCurrentVersion, long pTotalSize, long pTotalBlobs, long pTotalCompressedSize, long pCurrentVersionCompressedSize)
		{
			this.ServerName = pServerName;
			this.DatabaseName = pDatabaseName;
			this.extension = pextension;
			this.partition = ppartition;
			this.TotalSizeOfCurrentVersion = pTotalSizeOfCurrentVersion;
			this.CountOfCurrentVersion = pCountOfCurrentVersion;
			this.TotalSize = pTotalSize;
			this.TotalBlobs = pTotalBlobs;
			this.TotalCompressedSize = pTotalCompressedSize;
			this.CurrentVersionCompressedSize = pCurrentVersionCompressedSize;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x000812E4 File Offset: 0x0007F4E4
		internal VersionBreakdownLog()
		{
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x000812EC File Offset: 0x0007F4EC
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "ServerName", this.ServerName },
					{ "DatabaseName", this.DatabaseName },
					{ "extension", this.extension },
					{ "partition", this.partition },
					{ "TotalSizeOfCurrentVersion", this.TotalSizeOfCurrentVersion },
					{ "CountOfCurrentVersion", this.CountOfCurrentVersion },
					{ "TotalSize", this.TotalSize },
					{ "TotalBlobs", this.TotalBlobs },
					{ "TotalCompressedSize", this.TotalCompressedSize },
					{ "CurrentVersionCompressedSize", this.CurrentVersionCompressedSize }
				};
			}
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x000813CD File Offset: 0x0007F5CD
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("VersionBreakdownLog", this.PropertyDictionary);
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x000813E0 File Offset: 0x0007F5E0
		public static void WriteLog(string pServerName, string pDatabaseName, string pextension, int ppartition, long pTotalSizeOfCurrentVersion, long pCountOfCurrentVersion, long pTotalSize, long pTotalBlobs, long pTotalCompressedSize, long pCurrentVersionCompressedSize)
		{
			SPSimpleUsageEventLog.WriteLog("VersionBreakdownLog", new Dictionary<string, object>
			{
				{ "ServerName", pServerName },
				{ "DatabaseName", pDatabaseName },
				{ "extension", pextension },
				{ "partition", ppartition },
				{ "TotalSizeOfCurrentVersion", pTotalSizeOfCurrentVersion },
				{ "CountOfCurrentVersion", pCountOfCurrentVersion },
				{ "TotalSize", pTotalSize },
				{ "TotalBlobs", pTotalBlobs },
				{ "TotalCompressedSize", pTotalCompressedSize },
				{ "CurrentVersionCompressedSize", pCurrentVersionCompressedSize }
			});
		}

		// Token: 0x0400048D RID: 1165
		internal string ServerName;

		// Token: 0x0400048E RID: 1166
		internal string DatabaseName;

		// Token: 0x0400048F RID: 1167
		internal string extension;

		// Token: 0x04000490 RID: 1168
		internal int partition;

		// Token: 0x04000491 RID: 1169
		internal long TotalSizeOfCurrentVersion;

		// Token: 0x04000492 RID: 1170
		internal long CountOfCurrentVersion;

		// Token: 0x04000493 RID: 1171
		internal long TotalSize;

		// Token: 0x04000494 RID: 1172
		internal long TotalBlobs;

		// Token: 0x04000495 RID: 1173
		internal long TotalCompressedSize;

		// Token: 0x04000496 RID: 1174
		internal long CurrentVersionCompressedSize;
	}
}
