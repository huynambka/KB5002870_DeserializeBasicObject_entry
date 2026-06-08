using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000053 RID: 83
	internal class ProjectGridQueryLog : SPSimpleUsageEvent
	{
		// Token: 0x06000354 RID: 852 RVA: 0x00076F20 File Offset: 0x00075120
		public ProjectGridQueryLog(Guid pCorrelationId, Guid pSiteId, string pSiteUrl, string pTableName, int pRowCount, int pSortColumnCount, int pGroupColumnCount, int pFilterColumnCount, bool pIsFirstSlice)
		{
			this.CorrelationId = pCorrelationId;
			this.SiteId = pSiteId;
			this.SiteUrl = pSiteUrl;
			this.TableName = pTableName;
			this.RowCount = pRowCount;
			this.SortColumnCount = pSortColumnCount;
			this.GroupColumnCount = pGroupColumnCount;
			this.FilterColumnCount = pFilterColumnCount;
			this.IsFirstSlice = pIsFirstSlice;
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00076F78 File Offset: 0x00075178
		internal ProjectGridQueryLog()
		{
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00076F80 File Offset: 0x00075180
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "CorrelationId", this.CorrelationId },
					{ "SiteId", this.SiteId },
					{ "SiteUrl", this.SiteUrl },
					{ "TableName", this.TableName },
					{ "RowCount", this.RowCount },
					{ "SortColumnCount", this.SortColumnCount },
					{ "GroupColumnCount", this.GroupColumnCount },
					{ "FilterColumnCount", this.FilterColumnCount },
					{ "IsFirstSlice", this.IsFirstSlice }
				};
			}
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00077050 File Offset: 0x00075250
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ProjectGridQueryLog", this.PropertyDictionary);
		}

		// Token: 0x06000358 RID: 856 RVA: 0x00077064 File Offset: 0x00075264
		public static void WriteLog(Guid pCorrelationId, Guid pSiteId, string pSiteUrl, string pTableName, int pRowCount, int pSortColumnCount, int pGroupColumnCount, int pFilterColumnCount, bool pIsFirstSlice)
		{
			SPSimpleUsageEventLog.WriteLog("ProjectGridQueryLog", new Dictionary<string, object>
			{
				{ "CorrelationId", pCorrelationId },
				{ "SiteId", pSiteId },
				{ "SiteUrl", pSiteUrl },
				{ "TableName", pTableName },
				{ "RowCount", pRowCount },
				{ "SortColumnCount", pSortColumnCount },
				{ "GroupColumnCount", pGroupColumnCount },
				{ "FilterColumnCount", pFilterColumnCount },
				{ "IsFirstSlice", pIsFirstSlice }
			});
		}

		// Token: 0x04000180 RID: 384
		internal Guid CorrelationId;

		// Token: 0x04000181 RID: 385
		internal Guid SiteId;

		// Token: 0x04000182 RID: 386
		internal string SiteUrl;

		// Token: 0x04000183 RID: 387
		internal string TableName;

		// Token: 0x04000184 RID: 388
		internal int RowCount;

		// Token: 0x04000185 RID: 389
		internal int SortColumnCount;

		// Token: 0x04000186 RID: 390
		internal int GroupColumnCount;

		// Token: 0x04000187 RID: 391
		internal int FilterColumnCount;

		// Token: 0x04000188 RID: 392
		internal bool IsFirstSlice;
	}
}
