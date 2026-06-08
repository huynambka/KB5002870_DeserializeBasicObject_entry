using System;
using System.Security;
using System.Threading;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A22 RID: 2594
	public sealed class SPBackgroundFileSyncThrottlingSettings : SPAutoSerializingObject
	{
		// Token: 0x06006C6D RID: 27757 RVA: 0x0032EB06 File Offset: 0x0032CD06
		public SPBackgroundFileSyncThrottlingSettings()
		{
		}

		// Token: 0x06006C6E RID: 27758 RVA: 0x0032EB0E File Offset: 0x0032CD0E
		internal SPBackgroundFileSyncThrottlingSettings(SPFarm farm)
			: this()
		{
			this.m_farm = farm;
		}

		// Token: 0x06006C6F RID: 27759 RVA: 0x0032EB1D File Offset: 0x0032CD1D
		protected override void OnDeserialization()
		{
			this.m_farm = this.m_ContainingObject.Farm;
			base.OnDeserialization();
			this.InvalidateCache();
		}

		// Token: 0x06006C70 RID: 27760 RVA: 0x0032EB3C File Offset: 0x0032CD3C
		internal static SPBackgroundFileSyncThrottlingSettings GetDefault(SPFarm farm)
		{
			SPBackgroundFileSyncThrottlingSettings spbackgroundFileSyncThrottlingSettings = new SPBackgroundFileSyncThrottlingSettings(farm);
			spbackgroundFileSyncThrottlingSettings.m_windowSize = TimeSpan.FromSeconds(1.0);
			spbackgroundFileSyncThrottlingSettings.m_windowCount = 5;
			spbackgroundFileSyncThrottlingSettings.m_perSiteBackgroundTransferLimit = (int)((double)(10240 * spbackgroundFileSyncThrottlingSettings.m_windowCount) * spbackgroundFileSyncThrottlingSettings.m_windowSize.TotalSeconds);
			spbackgroundFileSyncThrottlingSettings.m_globalBackgroundTransferLimit = (int)((double)(102400 * spbackgroundFileSyncThrottlingSettings.m_windowCount) * spbackgroundFileSyncThrottlingSettings.m_windowSize.TotalSeconds);
			return spbackgroundFileSyncThrottlingSettings;
		}

		// Token: 0x17001EBB RID: 7867
		// (get) Token: 0x06006C71 RID: 27761 RVA: 0x0032EBAC File Offset: 0x0032CDAC
		// (set) Token: 0x06006C72 RID: 27762 RVA: 0x0032EBB4 File Offset: 0x0032CDB4
		public int BackgroundTransferLimit
		{
			get
			{
				return this.m_perSiteBackgroundTransferLimit;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_perSiteBackgroundTransferLimit = value;
				this.InvalidateCache();
			}
		}

		// Token: 0x17001EBC RID: 7868
		// (get) Token: 0x06006C73 RID: 27763 RVA: 0x0032EBC9 File Offset: 0x0032CDC9
		// (set) Token: 0x06006C74 RID: 27764 RVA: 0x0032EBD1 File Offset: 0x0032CDD1
		public int GlobalBackgroundTransferLimit
		{
			get
			{
				return this.m_globalBackgroundTransferLimit;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_globalBackgroundTransferLimit = value;
				this.InvalidateCache();
			}
		}

		// Token: 0x17001EBD RID: 7869
		// (get) Token: 0x06006C75 RID: 27765 RVA: 0x0032EBE6 File Offset: 0x0032CDE6
		// (set) Token: 0x06006C76 RID: 27766 RVA: 0x0032EBEE File Offset: 0x0032CDEE
		public TimeSpan WindowSize
		{
			get
			{
				return this.m_windowSize;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_windowSize = value;
				this.InvalidateCache();
			}
		}

		// Token: 0x17001EBE RID: 7870
		// (get) Token: 0x06006C77 RID: 27767 RVA: 0x0032EC03 File Offset: 0x0032CE03
		// (set) Token: 0x06006C78 RID: 27768 RVA: 0x0032EC0B File Offset: 0x0032CE0B
		public int WindowCount
		{
			get
			{
				return this.m_windowCount;
			}
			set
			{
				this.AssertCurrentUserIsAdministrator();
				this.m_windowCount = value;
				this.InvalidateCache();
			}
		}

		// Token: 0x06006C79 RID: 27769 RVA: 0x0032EC20 File Offset: 0x0032CE20
		private void AssertCurrentUserIsAdministrator()
		{
			if (!this.m_farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
		}

		// Token: 0x17001EBF RID: 7871
		// (get) Token: 0x06006C7A RID: 27770 RVA: 0x0032EC48 File Offset: 0x0032CE48
		internal SPResourceTally GlobalTally
		{
			get
			{
				if (this.m_globalTally == null && this.WindowCount > 0 && this.WindowSize > TimeSpan.Zero && this.GlobalBackgroundTransferLimit > 0)
				{
					SPResourceTallySettings spresourceTallySettings = new SPResourceTallySettings(new SPLongTickTimer(this.WindowSize.Ticks), SPResourceKind.CobaltHostBlobBytesRead, null, this.GlobalBackgroundTransferLimit * 2, this.GlobalBackgroundTransferLimit, SPResourceTallyType.BackgroundFileSyncGlobal, null);
					SPResourceTally spresourceTally = new SPResourceTally(spresourceTallySettings, this.WindowCount);
					Interlocked.CompareExchange<SPResourceTally>(ref this.m_globalTally, spresourceTally, null);
				}
				return this.m_globalTally;
			}
		}

		// Token: 0x17001EC0 RID: 7872
		// (get) Token: 0x06006C7B RID: 27771 RVA: 0x0032ECD0 File Offset: 0x0032CED0
		internal SPAgeOutCache<string, SPResourceTally> Cache
		{
			get
			{
				if (this.m_cache == null && this.WindowCount > 0 && this.WindowSize > TimeSpan.Zero && this.BackgroundTransferLimit > 0)
				{
					SPAgeOutCache<string, SPResourceTally> spageOutCache = new SPAgeOutCache<string, SPResourceTally>(new Func<string, SPResourceTally>(this.TallyFactory), new SPLongTickTimer(this.WindowSize.Ticks * (long)this.WindowCount), StringComparer.OrdinalIgnoreCase);
					Interlocked.CompareExchange<SPAgeOutCache<string, SPResourceTally>>(ref this.m_cache, spageOutCache, null);
				}
				return this.m_cache;
			}
		}

		// Token: 0x06006C7C RID: 27772 RVA: 0x0032ED50 File Offset: 0x0032CF50
		private SPResourceTally TallyFactory(string key)
		{
			SPResourceTallySettings spresourceTallySettings = new SPResourceTallySettings(new SPLongTickTimer(this.WindowSize.Ticks), SPResourceKind.CobaltHostBlobBytesRead, null, this.BackgroundTransferLimit * 2, this.BackgroundTransferLimit, SPResourceTallyType.BackgroundFileSyncPerSite, null);
			return new SPResourceTally(spresourceTallySettings, this.WindowCount);
		}

		// Token: 0x06006C7D RID: 27773 RVA: 0x0032ED94 File Offset: 0x0032CF94
		private void InvalidateCache()
		{
			this.m_cache = null;
			this.m_globalTally = null;
		}

		// Token: 0x04003FA0 RID: 16288
		[Persisted]
		private int m_perSiteBackgroundTransferLimit;

		// Token: 0x04003FA1 RID: 16289
		[Persisted]
		private int m_globalBackgroundTransferLimit;

		// Token: 0x04003FA2 RID: 16290
		[Persisted]
		private TimeSpan m_windowSize;

		// Token: 0x04003FA3 RID: 16291
		[Persisted]
		private int m_windowCount;

		// Token: 0x04003FA4 RID: 16292
		private SPFarm m_farm;

		// Token: 0x04003FA5 RID: 16293
		private SPResourceTally m_globalTally;

		// Token: 0x04003FA6 RID: 16294
		private SPAgeOutCache<string, SPResourceTally> m_cache;
	}
}
