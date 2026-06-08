using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000854 RID: 2132
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPDeletedSiteQuery
	{
		// Token: 0x1700185C RID: 6236
		// (get) Token: 0x06005770 RID: 22384 RVA: 0x002A2C3A File Offset: 0x002A0E3A
		// (set) Token: 0x06005771 RID: 22385 RVA: 0x002A2C42 File Offset: 0x002A0E42
		public Guid SiteId
		{
			get
			{
				return this.m_siteId;
			}
			set
			{
				this.m_siteId = value;
			}
		}

		// Token: 0x1700185D RID: 6237
		// (get) Token: 0x06005772 RID: 22386 RVA: 0x002A2C4B File Offset: 0x002A0E4B
		// (set) Token: 0x06005773 RID: 22387 RVA: 0x002A2C53 File Offset: 0x002A0E53
		public Guid SiteSubscriptionId
		{
			get
			{
				return this.m_subscriptionId;
			}
			set
			{
				this.m_subscriptionId = value;
			}
		}

		// Token: 0x1700185E RID: 6238
		// (get) Token: 0x06005774 RID: 22388 RVA: 0x002A2C5C File Offset: 0x002A0E5C
		// (set) Token: 0x06005775 RID: 22389 RVA: 0x002A2C64 File Offset: 0x002A0E64
		public DateTime From
		{
			get
			{
				return this.m_dtFrom;
			}
			set
			{
				this.m_dtFrom = value;
			}
		}

		// Token: 0x1700185F RID: 6239
		// (get) Token: 0x06005776 RID: 22390 RVA: 0x002A2C6D File Offset: 0x002A0E6D
		// (set) Token: 0x06005777 RID: 22391 RVA: 0x002A2C75 File Offset: 0x002A0E75
		public DateTime To
		{
			get
			{
				return this.m_dtTo;
			}
			set
			{
				this.m_dtTo = value;
			}
		}

		// Token: 0x17001860 RID: 6240
		// (get) Token: 0x06005778 RID: 22392 RVA: 0x002A2C7E File Offset: 0x002A0E7E
		// (set) Token: 0x06005779 RID: 22393 RVA: 0x002A2C86 File Offset: 0x002A0E86
		public string PathLike
		{
			get
			{
				return this.m_strPathLike;
			}
			set
			{
				this.m_strPathLike = value;
			}
		}

		// Token: 0x0400352C RID: 13612
		private Guid m_siteId = Guid.Empty;

		// Token: 0x0400352D RID: 13613
		private Guid m_subscriptionId = Guid.Empty;

		// Token: 0x0400352E RID: 13614
		private DateTime m_dtFrom = DateTime.MinValue;

		// Token: 0x0400352F RID: 13615
		private DateTime m_dtTo = DateTime.MaxValue;

		// Token: 0x04003530 RID: 13616
		private string m_strPathLike;
	}
}
