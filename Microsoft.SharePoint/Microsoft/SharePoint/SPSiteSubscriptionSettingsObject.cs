using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F09 RID: 7945
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class SPSiteSubscriptionSettingsObject
	{
		// Token: 0x06013AF3 RID: 80627 RVA: 0x007A0FB3 File Offset: 0x0079F1B3
		internal SPSiteSubscriptionSettingsObject(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid siteSubscriptionId)
			: this(applicationProxy, siteSubscriptionId, Guid.Empty, 0L)
		{
		}

		// Token: 0x06013AF4 RID: 80628 RVA: 0x007A0FC4 File Offset: 0x0079F1C4
		internal void CheckFlightAndInitializeTenantStore(Guid siteSubscriptionId)
		{
			this.m_siteSubscriptionId = siteSubscriptionId;
			this.m_UseTenantStore = SPSiteSubscriptionSettingsManager.UseTenantStoreForTenantMetadata(this.m_siteSubscriptionId, ref this.m_BypassSubscriptionSettingsServiceOnWrite, ref this.m_ShouldReadFromTenantStore, ref this.m_IsReadOnlyModeDueToFallBack, ref this.m_IsFundamentalSiteMissing);
		}

		// Token: 0x06013AF5 RID: 80629 RVA: 0x007A0FF8 File Offset: 0x0079F1F8
		internal SPSiteSubscriptionSettingsObject(SPSubscriptionSettingsServiceApplicationProxy applicationProxy, Guid siteSubscriptionId, Guid id, long version)
		{
			if (!SPSiteSubscriptionPropertyCollection.ShouldSkipProxy(this.SiteSubscriptionId))
			{
				if (null == applicationProxy)
				{
					throw new ArgumentNullException("applicationProxy");
				}
			}
			else
			{
				ULS.SendTraceTag(36501192U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSiteSubscriptionSettingsObject - ShouldSkipProxy() is TRUE: Ignoring subs-settings proxy");
			}
			if (version < 0L)
			{
				throw new ArgumentOutOfRangeException("version");
			}
			this.m_applicationProxy = applicationProxy;
			this.m_siteSubscriptionId = siteSubscriptionId;
			this.CheckFlightAndInitializeTenantStore(siteSubscriptionId);
			this.m_Id = id;
			this.m_Version = version;
		}

		// Token: 0x17005F29 RID: 24361
		// (get) Token: 0x06013AF6 RID: 80630 RVA: 0x007A1077 File Offset: 0x0079F277
		// (set) Token: 0x06013AF7 RID: 80631 RVA: 0x007A107F File Offset: 0x0079F27F
		public Guid Id
		{
			get
			{
				return this.m_Id;
			}
			protected set
			{
				this.m_Id = value;
			}
		}

		// Token: 0x17005F2A RID: 24362
		// (get) Token: 0x06013AF8 RID: 80632 RVA: 0x007A1088 File Offset: 0x0079F288
		// (set) Token: 0x06013AF9 RID: 80633 RVA: 0x007A1090 File Offset: 0x0079F290
		protected long Version
		{
			get
			{
				return this.m_Version;
			}
			set
			{
				this.m_Version = value;
			}
		}

		// Token: 0x17005F2B RID: 24363
		// (get) Token: 0x06013AFA RID: 80634 RVA: 0x007A1099 File Offset: 0x0079F299
		// (set) Token: 0x06013AFB RID: 80635 RVA: 0x007A10A1 File Offset: 0x0079F2A1
		protected bool WasDeleted
		{
			get
			{
				return this.m_WasDeleted;
			}
			set
			{
				this.m_WasDeleted = value;
			}
		}

		// Token: 0x17005F2C RID: 24364
		// (get) Token: 0x06013AFC RID: 80636 RVA: 0x007A10AA File Offset: 0x0079F2AA
		internal SPSubscriptionSettingsServiceApplicationProxy ApplicationProxy
		{
			get
			{
				return this.m_applicationProxy;
			}
		}

		// Token: 0x17005F2D RID: 24365
		// (get) Token: 0x06013AFD RID: 80637 RVA: 0x007A10B2 File Offset: 0x0079F2B2
		internal bool UseTenantStore
		{
			get
			{
				return this.m_UseTenantStore;
			}
		}

		// Token: 0x17005F2E RID: 24366
		// (get) Token: 0x06013AFE RID: 80638 RVA: 0x007A10BA File Offset: 0x0079F2BA
		internal bool IsReadOnlyModeDueToFallBack
		{
			get
			{
				return this.m_IsReadOnlyModeDueToFallBack;
			}
		}

		// Token: 0x17005F2F RID: 24367
		// (get) Token: 0x06013AFF RID: 80639 RVA: 0x007A10C2 File Offset: 0x0079F2C2
		internal bool IsFundamentalSiteMissing
		{
			get
			{
				return this.m_IsFundamentalSiteMissing;
			}
		}

		// Token: 0x17005F30 RID: 24368
		// (get) Token: 0x06013B00 RID: 80640 RVA: 0x007A10CA File Offset: 0x0079F2CA
		internal bool BypassSubscriptionSettingsServiceOnWrite
		{
			get
			{
				return this.m_BypassSubscriptionSettingsServiceOnWrite;
			}
		}

		// Token: 0x17005F31 RID: 24369
		// (get) Token: 0x06013B01 RID: 80641 RVA: 0x007A10D2 File Offset: 0x0079F2D2
		// (set) Token: 0x06013B02 RID: 80642 RVA: 0x007A10DA File Offset: 0x0079F2DA
		protected Guid SiteSubscriptionId
		{
			get
			{
				return this.m_siteSubscriptionId;
			}
			set
			{
				this.m_siteSubscriptionId = value;
			}
		}

		// Token: 0x06013B03 RID: 80643
		protected abstract string Serialize();

		// Token: 0x06013B04 RID: 80644
		protected abstract void Deserialize(string xmlData);

		// Token: 0x06013B05 RID: 80645
		protected abstract void StoreObject(string xmlData);

		// Token: 0x06013B06 RID: 80646
		protected abstract void RemoveObject();

		// Token: 0x06013B07 RID: 80647 RVA: 0x007A10E3 File Offset: 0x0079F2E3
		public void Delete()
		{
			if (this.m_WasDeleted)
			{
				throw new InvalidOperationException(SPResource.GetString("UpdatingDeletedObject", new object[0]));
			}
			if (Guid.Empty != this.m_Id)
			{
				this.RemoveObject();
			}
			this.m_WasDeleted = true;
		}

		// Token: 0x06013B08 RID: 80648 RVA: 0x007A1124 File Offset: 0x0079F324
		public void Update()
		{
			if (this.m_WasDeleted)
			{
				throw new InvalidOperationException(SPResource.GetString("UpdatingDeletedObject", new object[0]));
			}
			string text = this.Serialize();
			this.StoreObject(text);
		}

		// Token: 0x06013B09 RID: 80649 RVA: 0x007A1160 File Offset: 0x0079F360
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0} Id={1}", new object[]
			{
				base.GetType().Name,
				this.Id
			});
		}

		// Token: 0x0400CDC6 RID: 52678
		private SPSubscriptionSettingsServiceApplicationProxy m_applicationProxy;

		// Token: 0x0400CDC7 RID: 52679
		private bool m_UseTenantStore;

		// Token: 0x0400CDC8 RID: 52680
		private bool m_IsReadOnlyModeDueToFallBack;

		// Token: 0x0400CDC9 RID: 52681
		private bool m_IsFundamentalSiteMissing;

		// Token: 0x0400CDCA RID: 52682
		private bool m_BypassSubscriptionSettingsServiceOnWrite;

		// Token: 0x0400CDCB RID: 52683
		private bool m_ShouldReadFromTenantStore;

		// Token: 0x0400CDCC RID: 52684
		private Guid m_siteSubscriptionId;

		// Token: 0x0400CDCD RID: 52685
		private Guid m_Id;

		// Token: 0x0400CDCE RID: 52686
		private long m_Version;

		// Token: 0x0400CDCF RID: 52687
		private bool m_WasDeleted;
	}
}
