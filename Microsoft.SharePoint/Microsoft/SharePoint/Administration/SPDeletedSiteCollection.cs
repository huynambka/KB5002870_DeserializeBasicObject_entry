using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000851 RID: 2129
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDeletedSiteCollection : SPBaseCollection
	{
		// Token: 0x0600574D RID: 22349 RVA: 0x002A1F94 File Offset: 0x002A0194
		internal SPDeletedSiteCollection(SPWebApplication wa, string sitePath)
		{
			this.m_wa = wa;
			this.m_dbCfg = wa.Farm.ConfigurationDatabase;
			this.m_sitePath = sitePath;
			this.m_ct = SPDeletedSiteCollection.CollectionType.SitePath;
		}

		// Token: 0x0600574E RID: 22350 RVA: 0x002A1FE8 File Offset: 0x002A01E8
		internal SPDeletedSiteCollection(SPWebApplication wa, Guid siteId)
		{
			this.m_wa = wa;
			this.m_dbCfg = wa.Farm.ConfigurationDatabase;
			this.m_siteId = siteId;
			this.m_ct = SPDeletedSiteCollection.CollectionType.SiteId;
		}

		// Token: 0x0600574F RID: 22351 RVA: 0x002A203C File Offset: 0x002A023C
		internal SPDeletedSiteCollection(SPWebApplication wa, SPDeletedSiteQuery query)
		{
			this.m_wa = wa;
			this.m_dbCfg = wa.Farm.ConfigurationDatabase;
			this.m_query = query;
			this.m_ct = SPDeletedSiteCollection.CollectionType.Query;
		}

		// Token: 0x1700184D RID: 6221
		// (get) Token: 0x06005750 RID: 22352 RVA: 0x002A208F File Offset: 0x002A028F
		internal override bool IsDirty
		{
			get
			{
				return this.m_bIsDirty;
			}
		}

		// Token: 0x1700184E RID: 6222
		// (get) Token: 0x06005751 RID: 22353 RVA: 0x002A2097 File Offset: 0x002A0297
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.InitCollection();
				return this.m_count;
			}
		}

		// Token: 0x1700184F RID: 6223
		// (get) Token: 0x06005752 RID: 22354 RVA: 0x002A20A5 File Offset: 0x002A02A5
		// (set) Token: 0x06005753 RID: 22355 RVA: 0x002A20AD File Offset: 0x002A02AD
		public int RowLimit
		{
			get
			{
				return this.m_rowLimit;
			}
			set
			{
				if (this.m_rowLimit != value)
				{
					this.m_rowLimit = value;
					this.m_bIsDirty = true;
				}
			}
		}

		// Token: 0x06005754 RID: 22356 RVA: 0x002A20C8 File Offset: 0x002A02C8
		internal void InitCollection()
		{
			if (!this.m_bIsDirty)
			{
				return;
			}
			if (!this.m_dbCfg.IsSiteRestoreCapable)
			{
				this.m_count = 0;
				this.m_bIsDirty = false;
				return;
			}
			if (this.m_ct == SPDeletedSiteCollection.CollectionType.SitePath)
			{
				this.m_rgsli = this.m_dbCfg.GetDeletedSites(this.m_wa, this.m_sitePath, this.m_rowLimit);
			}
			else if (this.m_ct == SPDeletedSiteCollection.CollectionType.SiteId)
			{
				this.m_rgsli = this.m_dbCfg.GetDeletedSites(this.m_wa, this.m_siteId, this.m_rowLimit);
			}
			else
			{
				this.m_rgsli = this.m_dbCfg.GetDeletedSites(this.m_wa, this.m_query.SiteSubscriptionId, this.m_query.PathLike, this.m_query.From, this.m_query.To, this.m_query.SiteId, this.m_rowLimit);
			}
			this.m_count = ((this.m_rgsli != null) ? this.m_rgsli.Count : 0);
			this.m_bIsDirty = false;
		}

		// Token: 0x06005755 RID: 22357 RVA: 0x002A21CF File Offset: 0x002A03CF
		internal override object ItemAtIndex(int rowIndex)
		{
			return this[rowIndex];
		}

		// Token: 0x17001850 RID: 6224
		public SPDeletedSite this[int iIndex]
		{
			get
			{
				this.InitCollection();
				if (iIndex < 0 || iIndex >= this.m_count)
				{
					throw new ArgumentOutOfRangeException();
				}
				SPDeletedSiteLookupInfo spdeletedSiteLookupInfo = (SPDeletedSiteLookupInfo)this.m_rgsli[iIndex];
				SPContentDatabase spcontentDatabase = this.m_wa.ContentDatabases[spdeletedSiteLookupInfo.DatabaseId];
				return new SPDeletedSite(spcontentDatabase, spdeletedSiteLookupInfo);
			}
		}

		// Token: 0x06005757 RID: 22359 RVA: 0x002A222E File Offset: 0x002A042E
		internal override void Undirty()
		{
			this.InitCollection();
		}

		// Token: 0x0400351A RID: 13594
		private SPWebApplication m_wa;

		// Token: 0x0400351B RID: 13595
		private SPConfigurationDatabase m_dbCfg;

		// Token: 0x0400351C RID: 13596
		private string m_sitePath;

		// Token: 0x0400351D RID: 13597
		private Guid m_siteId = Guid.Empty;

		// Token: 0x0400351E RID: 13598
		private SPDeletedSiteQuery m_query;

		// Token: 0x0400351F RID: 13599
		private SPDeletedSiteCollection.CollectionType m_ct;

		// Token: 0x04003520 RID: 13600
		private int m_rowLimit = 100;

		// Token: 0x04003521 RID: 13601
		private bool m_bIsDirty = true;

		// Token: 0x04003522 RID: 13602
		private int m_count;

		// Token: 0x04003523 RID: 13603
		private ArrayList m_rgsli;

		// Token: 0x02000852 RID: 2130
		private enum CollectionType
		{
			// Token: 0x04003525 RID: 13605
			SitePath,
			// Token: 0x04003526 RID: 13606
			SiteId,
			// Token: 0x04003527 RID: 13607
			Query
		}
	}
}
