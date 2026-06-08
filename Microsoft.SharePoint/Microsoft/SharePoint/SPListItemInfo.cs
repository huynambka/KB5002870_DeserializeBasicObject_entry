using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020014E0 RID: 5344
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPListItemInfo
	{
		// Token: 0x17004236 RID: 16950
		// (get) Token: 0x0600D819 RID: 55321 RVA: 0x0055230A File Offset: 0x0055050A
		// (set) Token: 0x0600D81A RID: 55322 RVA: 0x00552312 File Offset: 0x00550512
		[PoundPercentUnsafe(ID = "7037a270-75cb-45ba-a80a-1ff19d5488c1", AlternateNotImplemented = true)]
		public string Url { get; set; }

		// Token: 0x17004237 RID: 16951
		// (get) Token: 0x0600D81B RID: 55323 RVA: 0x0055231B File Offset: 0x0055051B
		// (set) Token: 0x0600D81C RID: 55324 RVA: 0x00552323 File Offset: 0x00550523
		public int Id { get; set; }

		// Token: 0x17004238 RID: 16952
		// (get) Token: 0x0600D81D RID: 55325 RVA: 0x0055232C File Offset: 0x0055052C
		// (set) Token: 0x0600D81E RID: 55326 RVA: 0x00552334 File Offset: 0x00550534
		public string Title { get; set; }

		// Token: 0x17004239 RID: 16953
		// (get) Token: 0x0600D81F RID: 55327 RVA: 0x0055233D File Offset: 0x0055053D
		// (set) Token: 0x0600D820 RID: 55328 RVA: 0x00552345 File Offset: 0x00550545
		public bool IsFolder { get; set; }

		// Token: 0x0600D821 RID: 55329 RVA: 0x0055234E File Offset: 0x0055054E
		internal SPListItemInfo(string url, int id, string title, bool isFolder)
		{
			this.Url = url;
			this.Id = id;
			this.Title = title;
			this.IsFolder = isFolder;
		}
	}
}
