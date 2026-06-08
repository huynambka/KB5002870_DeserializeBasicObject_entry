using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009FB RID: 2555
	[Guid("AD8AF3F0-9AA0-4682-B432-37865AA8C73E")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteUpgradeThrottleSettings : SPPersistedObject
	{
		// Token: 0x17001E37 RID: 7735
		// (get) Token: 0x06006A93 RID: 27283 RVA: 0x00322BCF File Offset: 0x00320DCF
		// (set) Token: 0x06006A94 RID: 27284 RVA: 0x00322BD8 File Offset: 0x00320DD8
		public uint AppPoolConcurrentUpgradeSessionLimit
		{
			get
			{
				return this.m_AppPoolConcurrentUpgradeSessionLimit;
			}
			set
			{
				if (value > 2147483647U)
				{
					value = 2147483647U;
				}
				this.m_AppPoolConcurrentUpgradeSessionLimit = value;
				ULS.SendTraceTag(1360674U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Setting AppPoolConcurrentUpgradeSessionLimit to {0}", new object[] { value });
			}
		}

		// Token: 0x17001E38 RID: 7736
		// (get) Token: 0x06006A95 RID: 27285 RVA: 0x00322C22 File Offset: 0x00320E22
		// (set) Token: 0x06006A96 RID: 27286 RVA: 0x00322C2C File Offset: 0x00320E2C
		public uint UsageStorageLimit
		{
			get
			{
				return this.m_UsageStorageLimit;
			}
			set
			{
				if (value > 2147483647U)
				{
					value = 2147483647U;
				}
				this.m_UsageStorageLimit = value;
				ULS.SendTraceTag(1360675U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Setting UsageStorageLimit to {0}", new object[] { value });
			}
		}

		// Token: 0x17001E39 RID: 7737
		// (get) Token: 0x06006A97 RID: 27287 RVA: 0x00322C76 File Offset: 0x00320E76
		// (set) Token: 0x06006A98 RID: 27288 RVA: 0x00322C80 File Offset: 0x00320E80
		public uint SubwebCountLimit
		{
			get
			{
				return this.m_SubwebCountLimit;
			}
			set
			{
				if (value > 2147483647U)
				{
					value = 2147483647U;
				}
				this.m_SubwebCountLimit = value;
				ULS.SendTraceTag(1360704U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.High, "Setting SubwebCountLimit to {0}", new object[] { value });
			}
		}

		// Token: 0x06006A99 RID: 27289 RVA: 0x00322CCA File Offset: 0x00320ECA
		public SPSiteUpgradeThrottleSettings()
		{
		}

		// Token: 0x06006A9A RID: 27290 RVA: 0x00322CE9 File Offset: 0x00320EE9
		internal SPSiteUpgradeThrottleSettings(SPPersistedObject parent)
			: base(string.Empty, parent)
		{
		}

		// Token: 0x06006A9B RID: 27291 RVA: 0x00322D10 File Offset: 0x00320F10
		public bool CanUpgradeInProcess(SPSite site)
		{
			return site.Usage.Storage <= (long)((ulong)(this.UsageStorageLimit * 1024U * 1024U)) && (long)site.AllWebs.Count <= (long)((ulong)this.SubwebCountLimit) && site.WebApplication.UseLatestDatabaseSchema;
		}

		// Token: 0x06006A9C RID: 27292 RVA: 0x00322D60 File Offset: 0x00320F60
		internal static SPSiteUpgradeThrottleSettings EnsureDefaultSettings(SPPersistedObject parent)
		{
			if (parent != null)
			{
				SPSiteUpgradeThrottleSettings spsiteUpgradeThrottleSettings = new SPSiteUpgradeThrottleSettings(parent);
				spsiteUpgradeThrottleSettings.Update(true);
				return spsiteUpgradeThrottleSettings;
			}
			return null;
		}

		// Token: 0x04003F1D RID: 16157
		[Persisted]
		private uint m_AppPoolConcurrentUpgradeSessionLimit = 5U;

		// Token: 0x04003F1E RID: 16158
		[Persisted]
		private uint m_UsageStorageLimit = 10U;

		// Token: 0x04003F1F RID: 16159
		[Persisted]
		private uint m_SubwebCountLimit = 10U;
	}
}
