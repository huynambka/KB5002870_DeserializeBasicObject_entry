using System;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x020001EF RID: 495
	internal abstract class ActivityResource
	{
		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06001BD3 RID: 7123
		public abstract Guid UniqueId { get; }

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06001BD4 RID: 7124
		public abstract Guid ListId { get; }

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06001BD5 RID: 7125
		public abstract Guid WebId { get; }

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06001BD6 RID: 7126
		public abstract Guid SiteId { get; }

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001BD7 RID: 7127
		public abstract Guid OrgId { get; }

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001BD8 RID: 7128
		public abstract long? BSN { get; }

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001BD9 RID: 7129
		public abstract bool HaveItemId { get; }

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06001BDA RID: 7130
		public abstract int ItemId { get; }

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001BDB RID: 7131
		public abstract bool IsFolder { get; }

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06001BDC RID: 7132
		public abstract string Title { get; }

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06001BDD RID: 7133
		public abstract string ContentTypeId { get; }

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06001BDE RID: 7134
		public abstract SPResourcePath Path { get; }

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06001BDF RID: 7135
		public abstract SPResourcePath WebPath { get; }

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06001BE0 RID: 7136
		public abstract string SiteCollectionUrl { get; }

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06001BE1 RID: 7137
		public abstract SPResourcePath ServerRelativePath { get; }

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06001BE2 RID: 7138
		public abstract Uri LinkingUri { get; }

		// Token: 0x06001BE3 RID: 7139
		public abstract string GetDirectUrl(bool encode);

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06001BE4 RID: 7140 RVA: 0x001C375B File Offset: 0x001C195B
		public SPResourcePath FullPath
		{
			get
			{
				return SPResourcePath.FromDecodedUrl(SPUrlUtility.CombineUrl(this.WebPath.DecodedUrl, this.Path.DecodedUrl));
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06001BE5 RID: 7141 RVA: 0x001C377D File Offset: 0x001C197D
		public string Name
		{
			get
			{
				return global::System.IO.Path.GetFileName(SPResourcePath.ToDecodedUrl(this.Path));
			}
		}
	}
}
