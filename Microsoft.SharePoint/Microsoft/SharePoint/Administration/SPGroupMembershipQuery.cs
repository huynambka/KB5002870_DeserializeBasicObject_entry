using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009F8 RID: 2552
	internal sealed class SPGroupMembershipQuery
	{
		// Token: 0x06006A7B RID: 27259 RVA: 0x003222F4 File Offset: 0x003204F4
		public SPGroupMembershipQuery(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			this.Site = site;
		}

		// Token: 0x17001E31 RID: 7729
		// (get) Token: 0x06006A7C RID: 27260 RVA: 0x00322311 File Offset: 0x00320511
		// (set) Token: 0x06006A7D RID: 27261 RVA: 0x00322319 File Offset: 0x00320519
		public int GroupIdStart { get; set; }

		// Token: 0x17001E32 RID: 7730
		// (get) Token: 0x06006A7E RID: 27262 RVA: 0x00322322 File Offset: 0x00320522
		// (set) Token: 0x06006A7F RID: 27263 RVA: 0x0032232A File Offset: 0x0032052A
		public int MemberIdStart { get; set; }

		// Token: 0x06006A80 RID: 27264 RVA: 0x00322333 File Offset: 0x00320533
		public SPGroupMembershipInfoCollection Execute()
		{
			return new SPGroupMembershipInfoCollection(this);
		}

		// Token: 0x17001E33 RID: 7731
		// (get) Token: 0x06006A81 RID: 27265 RVA: 0x0032233B File Offset: 0x0032053B
		// (set) Token: 0x06006A82 RID: 27266 RVA: 0x00322343 File Offset: 0x00320543
		internal SPSite Site { get; set; }
	}
}
