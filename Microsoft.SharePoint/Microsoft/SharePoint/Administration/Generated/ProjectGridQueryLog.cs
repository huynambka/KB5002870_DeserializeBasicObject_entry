using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000D9 RID: 217
	internal class ProjectGridQueryLog : BaseSlapiEvent
	{
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x00087A5C File Offset: 0x00085C5C
		// (set) Token: 0x0600078B RID: 1931 RVA: 0x00087A64 File Offset: 0x00085C64
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x00087A6D File Offset: 0x00085C6D
		// (set) Token: 0x0600078D RID: 1933 RVA: 0x00087A75 File Offset: 0x00085C75
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SiteUrl { get; private set; }

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x00087A7E File Offset: 0x00085C7E
		// (set) Token: 0x0600078F RID: 1935 RVA: 0x00087A86 File Offset: 0x00085C86
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TableName { get; private set; }

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x00087A8F File Offset: 0x00085C8F
		// (set) Token: 0x06000791 RID: 1937 RVA: 0x00087A97 File Offset: 0x00085C97
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int RowCount { get; private set; }

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000792 RID: 1938 RVA: 0x00087AA0 File Offset: 0x00085CA0
		// (set) Token: 0x06000793 RID: 1939 RVA: 0x00087AA8 File Offset: 0x00085CA8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SortColumnCount { get; private set; }

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000794 RID: 1940 RVA: 0x00087AB1 File Offset: 0x00085CB1
		// (set) Token: 0x06000795 RID: 1941 RVA: 0x00087AB9 File Offset: 0x00085CB9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int GroupColumnCount { get; private set; }

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x00087AC2 File Offset: 0x00085CC2
		// (set) Token: 0x06000797 RID: 1943 RVA: 0x00087ACA File Offset: 0x00085CCA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int FilterColumnCount { get; private set; }

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x00087AD3 File Offset: 0x00085CD3
		// (set) Token: 0x06000799 RID: 1945 RVA: 0x00087ADB File Offset: 0x00085CDB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool IsFirstSlice { get; private set; }

		// Token: 0x0600079A RID: 1946 RVA: 0x00087AE4 File Offset: 0x00085CE4
		public ProjectGridQueryLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteUrl", out obj))
			{
				this.SiteUrl = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TableName", out obj))
			{
				this.TableName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("RowCount", out obj) && obj is int)
			{
				this.RowCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SortColumnCount", out obj) && obj is int)
			{
				this.SortColumnCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("GroupColumnCount", out obj) && obj is int)
			{
				this.GroupColumnCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("FilterColumnCount", out obj) && obj is int)
			{
				this.FilterColumnCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("IsFirstSlice", out obj) && obj is bool)
			{
				this.IsFirstSlice = (bool)obj;
			}
		}
	}
}
