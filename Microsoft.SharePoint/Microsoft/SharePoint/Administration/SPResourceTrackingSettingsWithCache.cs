using System;
using System.Collections.Generic;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A17 RID: 2583
	internal abstract class SPResourceTrackingSettingsWithCache : SPResourceTrackingSettings
	{
		// Token: 0x06006C3B RID: 27707 RVA: 0x0032E6B4 File Offset: 0x0032C8B4
		internal SPResourceTrackingSettingsWithCache(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x06006C3C RID: 27708 RVA: 0x0032E6BD File Offset: 0x0032C8BD
		public SPResourceTrackingSettingsWithCache()
		{
		}

		// Token: 0x06006C3D RID: 27709 RVA: 0x0032E6C5 File Offset: 0x0032C8C5
		protected internal override void InvalidateCache()
		{
			this.m_cache = null;
		}

		// Token: 0x17001EAF RID: 7855
		// (get) Token: 0x06006C3E RID: 27710 RVA: 0x0032E6D0 File Offset: 0x0032C8D0
		internal SPResourceTallyCache<string> Cache
		{
			get
			{
				if (this.m_cache == null && base.WindowCount > 0 && base.WindowSize > TimeSpan.Zero)
				{
					SPResourceTallyCache<string> spresourceTallyCache = new SPResourceTallyCache<string>(new SPResourceTallyCalculator<string>(this.TallyCalculator), base.WindowCount, new SPLongTickTimer(base.WindowSize.Ticks), StringComparer.Ordinal);
					Interlocked.CompareExchange<SPResourceTallyCache<string>>(ref this.m_cache, spresourceTallyCache, null);
				}
				return this.m_cache;
			}
		}

		// Token: 0x17001EB0 RID: 7856
		// (get) Token: 0x06006C3F RID: 27711
		internal abstract SPResourceTallyType ResourceTallyType { get; }

		// Token: 0x06006C40 RID: 27712
		internal abstract SPResourceTrackingSettings SettingsFromContext(HttpContext context);

		// Token: 0x06006C41 RID: 27713 RVA: 0x0032E744 File Offset: 0x0032C944
		private SPResourceTally GetTallyFromContext(HttpContext context, string name, SPResourceKind kind, int slots, SPLongTickTimer timer)
		{
			int num = 0;
			int num2 = 0;
			Dictionary<string, SPResourceThrottlingThresholds> dictionary = null;
			SPResourceTrackingSettings spresourceTrackingSettings = this.SettingsFromContext(context);
			SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(context);
			SPResourceTrackingRule spresourceTrackingRule;
			if (spresourceTrackingSettings != null && contextWebApplication != null && (spresourceTrackingSettings.Rules.TryGetValue(kind, name, out spresourceTrackingRule) || spresourceTrackingSettings.Rules.TryGetValue(kind, null, out spresourceTrackingRule)))
			{
				if (num < spresourceTrackingRule.ThrottlingLimit)
				{
					num = spresourceTrackingRule.ThrottlingLimit;
				}
				if (num2 < spresourceTrackingRule.LoggingLimit)
				{
					num2 = spresourceTrackingRule.LoggingLimit;
				}
				if (spresourceTrackingRule.CustomThrottlingLimits != null)
				{
					dictionary = spresourceTrackingRule.CustomThrottlingLimits;
				}
			}
			if (num == 0)
			{
				num = int.MaxValue;
			}
			if (num2 == 0)
			{
				num2 = int.MaxValue;
			}
			SPResourceTally spresourceTally = null;
			if (num2 != 2147483647 || num != 2147483647)
			{
				SPResourceTallySettings spresourceTallySettings = new SPResourceTallySettings(timer, kind, this.GetDistributedCache(this.ResourceTallyType, kind, name), num2, num, this.ResourceTallyType, dictionary);
				spresourceTally = new SPResourceTally(spresourceTallySettings, slots);
			}
			return spresourceTally;
		}

		// Token: 0x06006C42 RID: 27714 RVA: 0x0032E820 File Offset: 0x0032CA20
		private SPResourceTallyDistributedCache GetDistributedCache(SPResourceTallyType tallyType, SPResourceKind kind, string identity)
		{
			if (base.UseFarmWideTally)
			{
				SPResourceTallyCache<string> cache = this.Cache;
				if (cache != null)
				{
					return cache.GetDistributedCache(tallyType, kind, identity);
				}
			}
			return null;
		}

		// Token: 0x06006C43 RID: 27715 RVA: 0x0032E84A File Offset: 0x0032CA4A
		private SPResourceTally TallyCalculator(string name, SPResourceKind kind, int slots, SPLongTickTimer timer)
		{
			return this.GetTallyFromContext(HttpContext.Current, name, kind, slots, timer);
		}

		// Token: 0x04003F9C RID: 16284
		private SPResourceTallyCache<string> m_cache;
	}
}
