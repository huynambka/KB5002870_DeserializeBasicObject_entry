using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200176C RID: 5996
	internal class DeploymentObject
	{
		// Token: 0x17004CB4 RID: 19636
		// (get) Token: 0x0600F868 RID: 63592 RVA: 0x00611348 File Offset: 0x0060F548
		// (set) Token: 0x0600F869 RID: 63593 RVA: 0x00611350 File Offset: 0x0060F550
		public Guid Id
		{
			get
			{
				return this.m_id;
			}
			set
			{
				this.m_id = value;
			}
		}

		// Token: 0x17004CB5 RID: 19637
		// (get) Token: 0x0600F86A RID: 63594 RVA: 0x00611359 File Offset: 0x0060F559
		// (set) Token: 0x0600F86B RID: 63595 RVA: 0x00611361 File Offset: 0x0060F561
		public SPObjectType ObjectType
		{
			get
			{
				return this.m_objectType;
			}
			set
			{
				if (value < SPObjectType.Min || value >= SPObjectType.Max)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_objectType = value;
			}
		}

		// Token: 0x17004CB6 RID: 19638
		// (get) Token: 0x0600F86C RID: 63596 RVA: 0x0061137E File Offset: 0x0060F57E
		// (set) Token: 0x0600F86D RID: 63597 RVA: 0x00611386 File Offset: 0x0060F586
		public object SPObject
		{
			get
			{
				return this.m_spobject;
			}
			set
			{
				this.m_spobject = value;
			}
		}

		// Token: 0x17004CB7 RID: 19639
		// (get) Token: 0x0600F86E RID: 63598 RVA: 0x0061138F File Offset: 0x0060F58F
		// (set) Token: 0x0600F86F RID: 63599 RVA: 0x00611397 File Offset: 0x0060F597
		public Type Type
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
			}
		}

		// Token: 0x17004CB8 RID: 19640
		// (get) Token: 0x0600F870 RID: 63600 RVA: 0x006113A0 File Offset: 0x0060F5A0
		// (set) Token: 0x0600F871 RID: 63601 RVA: 0x006113A8 File Offset: 0x0060F5A8
		public Guid ParentId
		{
			get
			{
				return this.m_parentId;
			}
			set
			{
				this.m_parentId = value;
			}
		}

		// Token: 0x17004CB9 RID: 19641
		// (get) Token: 0x0600F872 RID: 63602 RVA: 0x006113B1 File Offset: 0x0060F5B1
		public string Url
		{
			get
			{
				return SPResourcePath.ToDecodedUrl(this.Path);
			}
		}

		// Token: 0x17004CBA RID: 19642
		// (get) Token: 0x0600F873 RID: 63603 RVA: 0x006113BE File Offset: 0x0060F5BE
		// (set) Token: 0x0600F874 RID: 63604 RVA: 0x006113C6 File Offset: 0x0060F5C6
		public SPResourcePath Path
		{
			get
			{
				return this.m_url;
			}
			set
			{
				this.m_url = value;
			}
		}

		// Token: 0x17004CBB RID: 19643
		// (get) Token: 0x0600F875 RID: 63605 RVA: 0x006113CF File Offset: 0x0060F5CF
		// (set) Token: 0x0600F876 RID: 63606 RVA: 0x006113D7 File Offset: 0x0060F5D7
		public Guid ParentWebId
		{
			get
			{
				return this.m_parentWebId;
			}
			set
			{
				this.m_parentWebId = value;
			}
		}

		// Token: 0x17004CBC RID: 19644
		// (get) Token: 0x0600F877 RID: 63607 RVA: 0x006113E0 File Offset: 0x0060F5E0
		public string ParentWebUrl
		{
			get
			{
				return SPResourcePath.ToDecodedUrl(this.ParentWebPath);
			}
		}

		// Token: 0x17004CBD RID: 19645
		// (get) Token: 0x0600F878 RID: 63608 RVA: 0x006113ED File Offset: 0x0060F5ED
		// (set) Token: 0x0600F879 RID: 63609 RVA: 0x006113F5 File Offset: 0x0060F5F5
		public SPResourcePath ParentWebPath
		{
			get
			{
				return this.m_parentWebUrl;
			}
			set
			{
				this.m_parentWebUrl = value;
			}
		}

		// Token: 0x17004CBE RID: 19646
		// (get) Token: 0x0600F87A RID: 63610 RVA: 0x006113FE File Offset: 0x0060F5FE
		// (set) Token: 0x0600F87B RID: 63611 RVA: 0x00611406 File Offset: 0x0060F606
		public bool IsDeleted
		{
			get
			{
				return this.m_isDeleted;
			}
			set
			{
				this.m_isDeleted = value;
			}
		}

		// Token: 0x17004CBF RID: 19647
		// (get) Token: 0x0600F87C RID: 63612 RVA: 0x0061140F File Offset: 0x0060F60F
		// (set) Token: 0x0600F87D RID: 63613 RVA: 0x00611417 File Offset: 0x0060F617
		public bool IsSiteRename
		{
			get
			{
				return this.m_isSiteRename;
			}
			set
			{
				this.m_isSiteRename = value;
			}
		}

		// Token: 0x17004CC0 RID: 19648
		// (get) Token: 0x0600F87E RID: 63614 RVA: 0x00611420 File Offset: 0x0060F620
		// (set) Token: 0x0600F87F RID: 63615 RVA: 0x00611428 File Offset: 0x0060F628
		public bool IsProvisioned
		{
			get
			{
				return this.m_isProvisioned;
			}
			set
			{
				this.m_isProvisioned = value;
			}
		}

		// Token: 0x17004CC1 RID: 19649
		// (get) Token: 0x0600F880 RID: 63616 RVA: 0x00611431 File Offset: 0x0060F631
		// (set) Token: 0x0600F881 RID: 63617 RVA: 0x00611439 File Offset: 0x0060F639
		public SPContentTypeId ContentTypeId
		{
			get
			{
				return this.m_contentTypeId;
			}
			set
			{
				this.m_contentTypeId = value;
			}
		}

		// Token: 0x04009A2E RID: 39470
		private SPObjectType m_objectType;

		// Token: 0x04009A2F RID: 39471
		private Type m_type;

		// Token: 0x04009A30 RID: 39472
		private object m_spobject;

		// Token: 0x04009A31 RID: 39473
		private Guid m_id;

		// Token: 0x04009A32 RID: 39474
		private bool m_isDeleted;

		// Token: 0x04009A33 RID: 39475
		private bool m_isSiteRename;

		// Token: 0x04009A34 RID: 39476
		private bool m_isProvisioned;

		// Token: 0x04009A35 RID: 39477
		private Guid m_parentWebId;

		// Token: 0x04009A36 RID: 39478
		private SPResourcePath m_parentWebUrl;

		// Token: 0x04009A37 RID: 39479
		private SPResourcePath m_url;

		// Token: 0x04009A38 RID: 39480
		private Guid m_parentId;

		// Token: 0x04009A39 RID: 39481
		private SPContentTypeId m_contentTypeId;
	}
}
