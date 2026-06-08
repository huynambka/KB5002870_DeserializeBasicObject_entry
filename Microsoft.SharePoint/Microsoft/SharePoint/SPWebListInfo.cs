using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200172A RID: 5930
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWebListInfo
	{
		// Token: 0x17004BAF RID: 19375
		// (get) Token: 0x0600F551 RID: 62801 RVA: 0x005FDC40 File Offset: 0x005FBE40
		// (set) Token: 0x0600F552 RID: 62802 RVA: 0x005FDC48 File Offset: 0x005FBE48
		public string Url { get; private set; }

		// Token: 0x17004BB0 RID: 19376
		// (get) Token: 0x0600F553 RID: 62803 RVA: 0x005FDC51 File Offset: 0x005FBE51
		// (set) Token: 0x0600F554 RID: 62804 RVA: 0x005FDC59 File Offset: 0x005FBE59
		public Guid WebId { get; private set; }

		// Token: 0x17004BB1 RID: 19377
		// (get) Token: 0x0600F555 RID: 62805 RVA: 0x005FDC62 File Offset: 0x005FBE62
		// (set) Token: 0x0600F556 RID: 62806 RVA: 0x005FDC6A File Offset: 0x005FBE6A
		public string Title { get; private set; }

		// Token: 0x17004BB2 RID: 19378
		// (get) Token: 0x0600F557 RID: 62807 RVA: 0x005FDC73 File Offset: 0x005FBE73
		// (set) Token: 0x0600F558 RID: 62808 RVA: 0x005FDC7B File Offset: 0x005FBE7B
		public SPObjectType Type { get; private set; }

		// Token: 0x17004BB3 RID: 19379
		// (get) Token: 0x0600F559 RID: 62809 RVA: 0x005FDC84 File Offset: 0x005FBE84
		// (set) Token: 0x0600F55A RID: 62810 RVA: 0x005FDC8C File Offset: 0x005FBE8C
		public Guid ListId { get; private set; }

		// Token: 0x17004BB4 RID: 19380
		// (get) Token: 0x0600F55B RID: 62811 RVA: 0x005FDC95 File Offset: 0x005FBE95
		// (set) Token: 0x0600F55C RID: 62812 RVA: 0x005FDC9D File Offset: 0x005FBE9D
		public bool HasUniqueRoleAssignments { get; private set; }

		// Token: 0x0600F55D RID: 62813 RVA: 0x005FDCA6 File Offset: 0x005FBEA6
		internal SPWebListInfo(string url, Guid webId, string title, SPObjectType type, Guid listId, bool HasUniqueRoleAssignments)
		{
			this.Url = url;
			this.WebId = webId;
			this.Title = title;
			this.Type = type;
			this.ListId = listId;
			this.HasUniqueRoleAssignments = HasUniqueRoleAssignments;
		}
	}
}
