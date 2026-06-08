using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001682 RID: 5762
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteSubscriptionSiteCollection : SPBaseCollection, IEnumerable<SPSite>, IEnumerable
	{
		// Token: 0x0600EA06 RID: 59910 RVA: 0x005B90DC File Offset: 0x005B72DC
		internal SPSiteSubscriptionSiteCollection(SPSiteSubscription siteSubscription, SPFarm farm, SPUrlZone zone)
		{
			if (siteSubscription == null)
			{
				throw new ArgumentNullException("siteSubscription");
			}
			if (null == farm)
			{
				throw new ArgumentNullException("farm");
			}
			this.m_SiteSubscription = siteSubscription;
			this.m_Farm = farm;
			this.m_Zone = zone;
		}

		// Token: 0x0600EA07 RID: 59911 RVA: 0x005B911B File Offset: 0x005B731B
		internal SPSiteSubscriptionSiteCollection(SPSiteSubscription siteSubscription, SPWebApplication webApplication, SPUrlZone zone)
		{
			if (siteSubscription == null)
			{
				throw new ArgumentNullException("siteSubscription");
			}
			if (null == webApplication)
			{
				throw new ArgumentNullException("webApplication");
			}
			this.m_SiteSubscription = siteSubscription;
			this.m_WebApplication = webApplication;
			this.m_Zone = zone;
		}

		// Token: 0x0600EA08 RID: 59912 RVA: 0x005B915A File Offset: 0x005B735A
		internal SPSiteSubscriptionSiteCollection(SPSiteSubscription siteSubscription, SPContentDatabase contentDatabase, SPUrlZone zone)
		{
			if (siteSubscription == null)
			{
				throw new ArgumentNullException("siteSubscription");
			}
			if (null == contentDatabase)
			{
				throw new ArgumentNullException("contentDatabase");
			}
			this.m_SiteSubscription = siteSubscription;
			this.m_ContentDatabase = contentDatabase;
			this.m_Zone = zone;
		}

		// Token: 0x17004777 RID: 18295
		// (get) Token: 0x0600EA09 RID: 59913 RVA: 0x005B9199 File Offset: 0x005B7399
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.Initialize();
				return this.m_Sites.Count;
			}
		}

		// Token: 0x17004778 RID: 18296
		// (get) Token: 0x0600EA0A RID: 59914 RVA: 0x005B91AC File Offset: 0x005B73AC
		public IEnumerable<Guid> Ids
		{
			get
			{
				this.Initialize();
				return this.m_Sites;
			}
		}

		// Token: 0x0600EA0B RID: 59915 RVA: 0x005B91BA File Offset: 0x005B73BA
		public void CopyTo(SPSite[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x0600EA0C RID: 59916 RVA: 0x005B91C4 File Offset: 0x005B73C4
		IEnumerator<SPSite> IEnumerable<SPSite>.GetEnumerator()
		{
			return base.GetTypedEnumerator<SPSite>();
		}

		// Token: 0x0600EA0D RID: 59917 RVA: 0x005B91CC File Offset: 0x005B73CC
		internal override object ItemAtIndex(int index)
		{
			this.Initialize();
			if (index < 0 || index >= this.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return new SPSite(this.m_Sites[index], this.m_Zone);
		}

		// Token: 0x0600EA0E RID: 59918 RVA: 0x005B9203 File Offset: 0x005B7403
		internal bool Contains(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			this.Initialize();
			return this.m_Sites.Contains(site.ID);
		}

		// Token: 0x17004779 RID: 18297
		// (get) Token: 0x0600EA0F RID: 59919 RVA: 0x005B922A File Offset: 0x005B742A
		internal override bool IsDirty
		{
			get
			{
				return !this.m_SitesInitialized;
			}
		}

		// Token: 0x0600EA10 RID: 59920 RVA: 0x005B9235 File Offset: 0x005B7435
		internal override void Undirty()
		{
			this.Initialize();
		}

		// Token: 0x0600EA11 RID: 59921 RVA: 0x005B9240 File Offset: 0x005B7440
		private void Initialize()
		{
			if (!this.m_SitesInitialized)
			{
				if (null != this.m_ContentDatabase)
				{
					this.InitializeCollection(this.m_ContentDatabase, this.m_SiteSubscription);
				}
				else if (null != this.m_WebApplication)
				{
					this.InitializeCollection(this.m_WebApplication, this.m_SiteSubscription);
				}
				else
				{
					if (!(null != this.m_Farm))
					{
						throw new InvalidOperationException();
					}
					this.InitializeCollection(this.m_Farm, this.m_SiteSubscription);
				}
				this.m_SitesInitialized = true;
			}
		}

		// Token: 0x0600EA12 RID: 59922 RVA: 0x005B92C8 File Offset: 0x005B74C8
		private void InitializeCollection(SPFarm farm, SPSiteSubscription siteSubscription)
		{
			this.m_Sites = SPSiteSubscriptionSiteCollection.GetSiteIDsInScope(farm, siteSubscription.Id);
		}

		// Token: 0x0600EA13 RID: 59923 RVA: 0x005B92E1 File Offset: 0x005B74E1
		private void InitializeCollection(SPWebApplication webApplication, SPSiteSubscription siteSubscription)
		{
			this.m_Sites = SPSiteSubscriptionSiteCollection.GetSiteIDsInScope(webApplication, siteSubscription.Id);
		}

		// Token: 0x0600EA14 RID: 59924 RVA: 0x005B92FA File Offset: 0x005B74FA
		private void InitializeCollection(SPContentDatabase contentDatabase, SPSiteSubscription siteSubscription)
		{
			this.m_Sites = SPSiteSubscriptionSiteCollection.GetSiteIDsInScope(contentDatabase, siteSubscription.Id);
		}

		// Token: 0x0600EA15 RID: 59925 RVA: 0x005B9314 File Offset: 0x005B7514
		private static List<Guid> GetSiteIDsInScope(SPWebApplication webApplication, Guid siteSubscriptionId)
		{
			if (null == webApplication)
			{
				throw new ArgumentNullException("webApplication");
			}
			if (Guid.Empty == siteSubscriptionId)
			{
				throw new ArgumentException(SPResource.GetString("InvalidSubscriptionId", new object[] { siteSubscriptionId }), "siteSubscriptionId");
			}
			ISPSiteLookupProviderSiteSubscription ispsiteLookupProviderSiteSubscription = webApplication.Farm.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderSiteSubscription;
			List<Guid> list = new List<Guid>();
			if (ispsiteLookupProviderSiteSubscription != null)
			{
				list = ispsiteLookupProviderSiteSubscription.GetSiteSubscriptionSiteIdsInWebApplication(webApplication.Id, siteSubscriptionId);
			}
			return list;
		}

		// Token: 0x0600EA16 RID: 59926 RVA: 0x005B9398 File Offset: 0x005B7598
		internal static List<Guid> GetSiteIDsInScope(SPContentDatabase contentDatabase, Guid siteSubscriptionId)
		{
			if (null == contentDatabase)
			{
				throw new ArgumentNullException("contentDatabase");
			}
			if (Guid.Empty == siteSubscriptionId)
			{
				throw new ArgumentException(SPResource.GetString("InvalidSubscriptionId", new object[] { siteSubscriptionId }), "siteSubscriptionId");
			}
			return contentDatabase.GetSiteIdsForSiteSubscriptionInContentDB(siteSubscriptionId);
		}

		// Token: 0x0600EA17 RID: 59927 RVA: 0x005B93F4 File Offset: 0x005B75F4
		internal static List<Guid> GetSiteIDsInScope(SPFarm farm, Guid siteSubscriptionId)
		{
			if (null == farm)
			{
				throw new ArgumentNullException("farm");
			}
			if (Guid.Empty == siteSubscriptionId)
			{
				throw new ArgumentException(SPResource.GetString("InvalidSubscriptionId", new object[] { siteSubscriptionId }), "siteSubscriptionId");
			}
			ISPSiteLookupProviderSiteSubscription ispsiteLookupProviderSiteSubscription = farm.ConfigurationDatabase.SiteLookupProvider as ISPSiteLookupProviderSiteSubscription;
			List<Guid> list = new List<Guid>();
			if (ispsiteLookupProviderSiteSubscription != null)
			{
				list = ispsiteLookupProviderSiteSubscription.GetSiteIdsBySiteSubscription(siteSubscriptionId);
			}
			return list;
		}

		// Token: 0x040092EF RID: 37615
		private SPFarm m_Farm;

		// Token: 0x040092F0 RID: 37616
		private SPWebApplication m_WebApplication;

		// Token: 0x040092F1 RID: 37617
		private SPContentDatabase m_ContentDatabase;

		// Token: 0x040092F2 RID: 37618
		private SPSiteSubscription m_SiteSubscription;

		// Token: 0x040092F3 RID: 37619
		private SPUrlZone m_Zone;

		// Token: 0x040092F4 RID: 37620
		private List<Guid> m_Sites;

		// Token: 0x040092F5 RID: 37621
		private bool m_SitesInitialized;
	}
}
