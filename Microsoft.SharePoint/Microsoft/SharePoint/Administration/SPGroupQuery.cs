using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009F3 RID: 2547
	internal sealed class SPGroupQuery
	{
		// Token: 0x06006A66 RID: 27238 RVA: 0x0032200C File Offset: 0x0032020C
		public SPGroupQuery(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			this.Site = site;
		}

		// Token: 0x17001E2D RID: 7725
		// (get) Token: 0x06006A67 RID: 27239 RVA: 0x00322029 File Offset: 0x00320229
		// (set) Token: 0x06006A68 RID: 27240 RVA: 0x00322031 File Offset: 0x00320231
		public int GroupIdStart { get; set; }

		// Token: 0x06006A69 RID: 27241 RVA: 0x0032203A File Offset: 0x0032023A
		public SPGroupInfoCollection Execute()
		{
			return new SPGroupInfoCollection(this);
		}

		// Token: 0x17001E2E RID: 7726
		// (get) Token: 0x06006A6A RID: 27242 RVA: 0x00322042 File Offset: 0x00320242
		// (set) Token: 0x06006A6B RID: 27243 RVA: 0x0032204A File Offset: 0x0032024A
		internal SPSite Site { get; set; }
	}
}
