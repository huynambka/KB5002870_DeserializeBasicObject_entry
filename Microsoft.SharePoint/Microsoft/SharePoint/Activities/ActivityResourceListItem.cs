using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x020001F1 RID: 497
	internal class ActivityResourceListItem : ActivityResource
	{
		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06001BE7 RID: 7143 RVA: 0x001C3797 File Offset: 0x001C1997
		internal SPListItem Item
		{
			get
			{
				return this.m_item;
			}
		}

		// Token: 0x06001BE8 RID: 7144 RVA: 0x001C379F File Offset: 0x001C199F
		internal ActivityResourceListItem(SPListItem item)
		{
			this.m_item = item;
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06001BE9 RID: 7145 RVA: 0x001C37AE File Offset: 0x001C19AE
		public override Guid UniqueId
		{
			get
			{
				return this.m_item.UniqueId;
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06001BEA RID: 7146 RVA: 0x001C37BB File Offset: 0x001C19BB
		public override Guid ListId
		{
			get
			{
				return this.m_item.ParentList.ID;
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06001BEB RID: 7147 RVA: 0x001C37CD File Offset: 0x001C19CD
		public override Guid WebId
		{
			get
			{
				return this.m_item.Web.ID;
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06001BEC RID: 7148 RVA: 0x001C37DF File Offset: 0x001C19DF
		public override Guid SiteId
		{
			get
			{
				return this.m_item.Web.Site.ID;
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001BED RID: 7149 RVA: 0x001C37F6 File Offset: 0x001C19F6
		public override Guid OrgId
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001BEE RID: 7150 RVA: 0x001C37FD File Offset: 0x001C19FD
		public override bool HaveItemId
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001BEF RID: 7151 RVA: 0x001C3800 File Offset: 0x001C1A00
		public override int ItemId
		{
			get
			{
				return this.m_item.ID;
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06001BF0 RID: 7152 RVA: 0x001C380D File Offset: 0x001C1A0D
		public override bool IsFolder
		{
			get
			{
				return this.m_item.FileSystemObjectType == SPFileSystemObjectType.Folder;
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06001BF1 RID: 7153 RVA: 0x001C3820 File Offset: 0x001C1A20
		public override string ContentTypeId
		{
			get
			{
				return this.m_item.ContentTypeId.StringValue;
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06001BF2 RID: 7154 RVA: 0x001C3840 File Offset: 0x001C1A40
		public override string Title
		{
			get
			{
				return this.m_item.Title;
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06001BF3 RID: 7155 RVA: 0x001C384D File Offset: 0x001C1A4D
		public override SPResourcePath Path
		{
			get
			{
				return this.m_item.Path;
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06001BF4 RID: 7156 RVA: 0x001C385A File Offset: 0x001C1A5A
		public override SPResourcePath WebPath
		{
			get
			{
				return this.m_item.Web.Path;
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06001BF5 RID: 7157 RVA: 0x001C386C File Offset: 0x001C1A6C
		public override string SiteCollectionUrl
		{
			get
			{
				return this.m_item.Web.Site.Url;
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06001BF6 RID: 7158 RVA: 0x001C3883 File Offset: 0x001C1A83
		public override SPResourcePath ServerRelativePath
		{
			get
			{
				return this.m_item.Web.GetServerRelativeUrlFromUrl(this.Path);
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06001BF7 RID: 7159 RVA: 0x001C389B File Offset: 0x001C1A9B
		public override Uri LinkingUri
		{
			get
			{
				return this.m_item.LinkingUri;
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06001BF8 RID: 7160 RVA: 0x001C38A8 File Offset: 0x001C1AA8
		public override long? BSN
		{
			get
			{
				if (this.m_item.File != null)
				{
					return new long?(this.m_item.File.NextBSN);
				}
				return null;
			}
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x001C38E1 File Offset: 0x001C1AE1
		public override string GetDirectUrl(bool encode)
		{
			return SPObjectSharingInformation.GetDirectUrl(this.m_item, encode);
		}

		// Token: 0x04001346 RID: 4934
		private SPListItem m_item;
	}
}
