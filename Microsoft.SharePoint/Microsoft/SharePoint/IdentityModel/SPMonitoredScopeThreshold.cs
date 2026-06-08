using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001B62 RID: 7010
	[Guid("2F460FD4-DAB4-42CE-9ABC-748256874205")]
	[PermissionSet(SecurityAction.Assert, Name = "FullTrust")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPMonitoredScopeThreshold : SPPersistedObject
	{
		// Token: 0x060116E2 RID: 71394 RVA: 0x006C8240 File Offset: 0x006C6440
		internal SPMonitoredScopeThreshold()
		{
		}

		// Token: 0x060116E3 RID: 71395 RVA: 0x006C8270 File Offset: 0x006C6470
		internal SPMonitoredScopeThreshold(SPPersistedObject parent)
			: base("MonitoredScopeThreshold", parent)
		{
		}

		// Token: 0x1700552E RID: 21806
		// (get) Token: 0x060116E4 RID: 71396 RVA: 0x006C82A8 File Offset: 0x006C64A8
		internal static SPMonitoredScopeThreshold Local
		{
			get
			{
				if (null == SPMonitoredScopeThreshold.s_Local)
				{
					SPSecurityTokenServiceManager localOrThrow = SPSecurityTokenServiceManager.LocalOrThrow;
					SPMonitoredScopeThreshold.s_Local = localOrThrow.MonitoredScopeThresholds;
				}
				return SPMonitoredScopeThreshold.s_Local;
			}
		}

		// Token: 0x1700552F RID: 21807
		// (get) Token: 0x060116E5 RID: 71397 RVA: 0x006C82D8 File Offset: 0x006C64D8
		// (set) Token: 0x060116E6 RID: 71398 RVA: 0x006C82E0 File Offset: 0x006C64E0
		public uint ServerToServerIncomingThreshold
		{
			get
			{
				return this.m_ServerToServerIncomingThreshold;
			}
			set
			{
				this.m_ServerToServerIncomingThreshold = value;
			}
		}

		// Token: 0x17005530 RID: 21808
		// (get) Token: 0x060116E7 RID: 71399 RVA: 0x006C82E9 File Offset: 0x006C64E9
		// (set) Token: 0x060116E8 RID: 71400 RVA: 0x006C82F1 File Offset: 0x006C64F1
		public uint MarketplaceIncomingThreshold
		{
			get
			{
				return this.m_MarketplaceIncomingThreshold;
			}
			set
			{
				this.m_MarketplaceIncomingThreshold = value;
			}
		}

		// Token: 0x17005531 RID: 21809
		// (get) Token: 0x060116E9 RID: 71401 RVA: 0x006C82FA File Offset: 0x006C64FA
		// (set) Token: 0x060116EA RID: 71402 RVA: 0x006C8302 File Offset: 0x006C6502
		public uint LoopbackIncomingThreshold
		{
			get
			{
				return this.m_LoopbackIncomingThreshold;
			}
			set
			{
				this.m_LoopbackIncomingThreshold = value;
			}
		}

		// Token: 0x17005532 RID: 21810
		// (get) Token: 0x060116EB RID: 71403 RVA: 0x006C830B File Offset: 0x006C650B
		// (set) Token: 0x060116EC RID: 71404 RVA: 0x006C8313 File Offset: 0x006C6513
		public uint MarketplaceOutgoingThreshold
		{
			get
			{
				return this.m_MarketplaceOutgoingThreshold;
			}
			set
			{
				this.m_MarketplaceOutgoingThreshold = value;
			}
		}

		// Token: 0x17005533 RID: 21811
		// (get) Token: 0x060116ED RID: 71405 RVA: 0x006C831C File Offset: 0x006C651C
		// (set) Token: 0x060116EE RID: 71406 RVA: 0x006C8324 File Offset: 0x006C6524
		public uint MarketplaceOutgoingAllOverheadThreshold
		{
			get
			{
				return this.m_MarketplaceOutgoingAllOverheadThreshold;
			}
			set
			{
				this.m_MarketplaceOutgoingAllOverheadThreshold = value;
			}
		}

		// Token: 0x0400B794 RID: 46996
		private const string DefaultObjectName = "MonitoredScopeThreshold";

		// Token: 0x0400B795 RID: 46997
		[Persisted]
		private uint m_ServerToServerIncomingThreshold = 100U;

		// Token: 0x0400B796 RID: 46998
		[Persisted]
		private uint m_MarketplaceIncomingThreshold = 100U;

		// Token: 0x0400B797 RID: 46999
		[Persisted]
		private uint m_LoopbackIncomingThreshold = 100U;

		// Token: 0x0400B798 RID: 47000
		[Persisted]
		private uint m_MarketplaceOutgoingThreshold = 100U;

		// Token: 0x0400B799 RID: 47001
		[Persisted]
		private uint m_MarketplaceOutgoingAllOverheadThreshold = 100U;

		// Token: 0x0400B79A RID: 47002
		private static SPMonitoredScopeThreshold s_Local;
	}
}
