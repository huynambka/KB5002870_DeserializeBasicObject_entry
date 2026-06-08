using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200009E RID: 158
	internal class TableIndexRowCount : SPSimpleUsageEvent
	{
		// Token: 0x060004CB RID: 1227 RVA: 0x00080498 File Offset: 0x0007E698
		public TableIndexRowCount(string pServerName, string pDatabaseName, string pTableName, string pIndexName, long pRowCount, long pInRowDataPages, long pInRowUsedPages, long pInRowReservedPages, long pLobUsedPages, long pLobReservedPages, long pRowOverflowUsedPages, long pRowOverflowReservedPages, long pTotalUsedPageCount, long pTotalReservedPageCount, string pCompression)
		{
			this.ServerName = pServerName;
			this.DatabaseName = pDatabaseName;
			this.TableName = pTableName;
			this.IndexName = pIndexName;
			this.RowCount = pRowCount;
			this.InRowDataPages = pInRowDataPages;
			this.InRowUsedPages = pInRowUsedPages;
			this.InRowReservedPages = pInRowReservedPages;
			this.LobUsedPages = pLobUsedPages;
			this.LobReservedPages = pLobReservedPages;
			this.RowOverflowUsedPages = pRowOverflowUsedPages;
			this.RowOverflowReservedPages = pRowOverflowReservedPages;
			this.TotalUsedPageCount = pTotalUsedPageCount;
			this.TotalReservedPageCount = pTotalReservedPageCount;
			this.Compression = pCompression;
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00080520 File Offset: 0x0007E720
		internal TableIndexRowCount()
		{
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x00080528 File Offset: 0x0007E728
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "ServerName", this.ServerName },
					{ "DatabaseName", this.DatabaseName },
					{ "TableName", this.TableName },
					{ "IndexName", this.IndexName },
					{ "RowCount", this.RowCount },
					{ "InRowDataPages", this.InRowDataPages },
					{ "InRowUsedPages", this.InRowUsedPages },
					{ "InRowReservedPages", this.InRowReservedPages },
					{ "LobUsedPages", this.LobUsedPages },
					{ "LobReservedPages", this.LobReservedPages },
					{ "RowOverflowUsedPages", this.RowOverflowUsedPages },
					{ "RowOverflowReservedPages", this.RowOverflowReservedPages },
					{ "TotalUsedPageCount", this.TotalUsedPageCount },
					{ "TotalReservedPageCount", this.TotalReservedPageCount },
					{ "Compression", this.Compression }
				};
			}
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0008066D File Offset: 0x0007E86D
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("TableIndexRowCount", this.PropertyDictionary);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00080680 File Offset: 0x0007E880
		public static void WriteLog(string pServerName, string pDatabaseName, string pTableName, string pIndexName, long pRowCount, long pInRowDataPages, long pInRowUsedPages, long pInRowReservedPages, long pLobUsedPages, long pLobReservedPages, long pRowOverflowUsedPages, long pRowOverflowReservedPages, long pTotalUsedPageCount, long pTotalReservedPageCount, string pCompression)
		{
			SPSimpleUsageEventLog.WriteLog("TableIndexRowCount", new Dictionary<string, object>
			{
				{ "ServerName", pServerName },
				{ "DatabaseName", pDatabaseName },
				{ "TableName", pTableName },
				{ "IndexName", pIndexName },
				{ "RowCount", pRowCount },
				{ "InRowDataPages", pInRowDataPages },
				{ "InRowUsedPages", pInRowUsedPages },
				{ "InRowReservedPages", pInRowReservedPages },
				{ "LobUsedPages", pLobUsedPages },
				{ "LobReservedPages", pLobReservedPages },
				{ "RowOverflowUsedPages", pRowOverflowUsedPages },
				{ "RowOverflowReservedPages", pRowOverflowReservedPages },
				{ "TotalUsedPageCount", pTotalUsedPageCount },
				{ "TotalReservedPageCount", pTotalReservedPageCount },
				{ "Compression", pCompression }
			});
		}

		// Token: 0x04000450 RID: 1104
		internal string ServerName;

		// Token: 0x04000451 RID: 1105
		internal string DatabaseName;

		// Token: 0x04000452 RID: 1106
		internal string TableName;

		// Token: 0x04000453 RID: 1107
		internal string IndexName;

		// Token: 0x04000454 RID: 1108
		internal long RowCount;

		// Token: 0x04000455 RID: 1109
		internal long InRowDataPages;

		// Token: 0x04000456 RID: 1110
		internal long InRowUsedPages;

		// Token: 0x04000457 RID: 1111
		internal long InRowReservedPages;

		// Token: 0x04000458 RID: 1112
		internal long LobUsedPages;

		// Token: 0x04000459 RID: 1113
		internal long LobReservedPages;

		// Token: 0x0400045A RID: 1114
		internal long RowOverflowUsedPages;

		// Token: 0x0400045B RID: 1115
		internal long RowOverflowReservedPages;

		// Token: 0x0400045C RID: 1116
		internal long TotalUsedPageCount;

		// Token: 0x0400045D RID: 1117
		internal long TotalReservedPageCount;

		// Token: 0x0400045E RID: 1118
		internal string Compression;
	}
}
