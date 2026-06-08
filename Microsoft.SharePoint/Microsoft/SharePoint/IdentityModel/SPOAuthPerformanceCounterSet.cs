using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.IdentityModel
{
	// Token: 0x02001B60 RID: 7008
	internal sealed class SPOAuthPerformanceCounterSet
	{
		// Token: 0x1700551D RID: 21789
		// (get) Token: 0x060116CB RID: 71371 RVA: 0x006C8129 File Offset: 0x006C6329
		public static SPOAuthPerformanceCounter MarketplaceOutgoingTokensHitCount
		{
			get
			{
				return SPOAuthPerformanceCounterSet.GetCounterOrCreate(PCID.Marketplace_Outgoing_Hit_Count);
			}
		}

		// Token: 0x1700551E RID: 21790
		// (get) Token: 0x060116CC RID: 71372 RVA: 0x006C8135 File Offset: 0x006C6335
		public static SPOAuthPerformanceCounter MarketplaceOutgoingTokensExceedingHitCount
		{
			get
			{
				return SPOAuthPerformanceCounterSet.GetCounterOrCreate(PCID.Marketplace_Outgoing_Exceeding_Hit_Count);
			}
		}

		// Token: 0x1700551F RID: 21791
		// (get) Token: 0x060116CD RID: 71373 RVA: 0x006C8141 File Offset: 0x006C6341
		public static SPOAuthPerformanceCounter MarketplaceOutgoingTokensRPS
		{
			get
			{
				return SPOAuthPerformanceCounterSet.GetCounterOrCreate(PCID.Marketplace_Outgoing_RPS);
			}
		}

		// Token: 0x17005520 RID: 21792
		// (get) Token: 0x060116CE RID: 71374 RVA: 0x006C814D File Offset: 0x006C634D
		public static SPOAuthPerformanceCounter MarketplaceOutgoingTokensAverageLatency
		{
			get
			{
				return SPOAuthPerformanceCounterSet.GetCounterOrCreate(PCID.Marketplace_Outgoing_Avg_Latency);
			}
		}

		// Token: 0x17005521 RID: 21793
		// (get) Token: 0x060116CF RID: 71375 RVA: 0x006C8159 File Offset: 0x006C6359
		public static SPOAuthPerformanceCounter S2SIncomingTokensHitCount
		{
			get
			{
				return SPOAuthPerformanceCounterSet.GetCounterOrCreate(PCID.S2S_Incoming_Hit_Count);
			}
		}

		// Token: 0x17005522 RID: 21794
		// (get) Token: 0x060116D0 RID: 71376 RVA: 0x006C8165 File Offset: 0x006C6365
		public static SPOAuthPerformanceCounter S2SIncomingTokensExceedingHitCount
		{
			get
			{
				return SPOAuthPerformanceCounterSet.GetCounterOrCreate(PCID.S2S_Incoming_Exceeding_Hit_Count);
			}
		}

		// Token: 0x17005523 RID: 21795
		// (get) Token: 0x060116D1 RID: 71377 RVA: 0x006C8171 File Offset: 0x006C6371
		public static SPOAuthPerformanceCounter S2SIncomingTokensRPS
		{
			get
			{
				return SPOAuthPerformanceCounterSet.GetCounterOrCreate(PCID.S2S_Incoming_RPS);
			}
		}

		// Token: 0x17005524 RID: 21796
		// (get) Token: 0x060116D2 RID: 71378 RVA: 0x006C817D File Offset: 0x006C637D
		public static SPOAuthPerformanceCounter S2SIncomingTokensAverageLatency
		{
			get
			{
				return SPOAuthPerformanceCounterSet.GetCounterOrCreate(PCID.S2S_Incoming_Avg_Latency);
			}
		}

		// Token: 0x17005525 RID: 21797
		// (get) Token: 0x060116D3 RID: 71379 RVA: 0x006C8189 File Offset: 0x006C6389
		public static SPOAuthPerformanceCounter MarketplaceIncomingTokensHitCount
		{
			get
			{
				return SPOAuthPerformanceCounterSet.GetCounterOrCreate(PCID.Marketplace_Incoming_Hit_Count);
			}
		}

		// Token: 0x17005526 RID: 21798
		// (get) Token: 0x060116D4 RID: 71380 RVA: 0x006C8195 File Offset: 0x006C6395
		public static SPOAuthPerformanceCounter MarketplaceIncomingTokensExceedingHitCount
		{
			get
			{
				return SPOAuthPerformanceCounterSet.GetCounterOrCreate(PCID.Marketplace_Incoming_Exceeding_Hit_Count);
			}
		}

		// Token: 0x17005527 RID: 21799
		// (get) Token: 0x060116D5 RID: 71381 RVA: 0x006C81A1 File Offset: 0x006C63A1
		public static SPOAuthPerformanceCounter MarketplaceIncomingTokensRPS
		{
			get
			{
				return SPOAuthPerformanceCounterSet.GetCounterOrCreate(PCID.Marketplace_Incoming_RPS);
			}
		}

		// Token: 0x17005528 RID: 21800
		// (get) Token: 0x060116D6 RID: 71382 RVA: 0x006C81AD File Offset: 0x006C63AD
		public static SPOAuthPerformanceCounter MarketplaceIncomingTokensAverageLatency
		{
			get
			{
				return SPOAuthPerformanceCounterSet.GetCounterOrCreate(PCID.Marketplace_Incoming_Avg_Latency);
			}
		}

		// Token: 0x17005529 RID: 21801
		// (get) Token: 0x060116D7 RID: 71383 RVA: 0x006C81B9 File Offset: 0x006C63B9
		public static SPOAuthPerformanceCounter LoopbackIncomingTokensHitCount
		{
			get
			{
				return SPOAuthPerformanceCounterSet.GetCounterOrCreate(PCID.Loopback_Incoming_Hit_Count);
			}
		}

		// Token: 0x1700552A RID: 21802
		// (get) Token: 0x060116D8 RID: 71384 RVA: 0x006C81C5 File Offset: 0x006C63C5
		public static SPOAuthPerformanceCounter LoopbackIncomingTokensExceedingHitCount
		{
			get
			{
				return SPOAuthPerformanceCounterSet.GetCounterOrCreate(PCID.Loopback_Incoming_Exceeding_Hit_Count);
			}
		}

		// Token: 0x1700552B RID: 21803
		// (get) Token: 0x060116D9 RID: 71385 RVA: 0x006C81D1 File Offset: 0x006C63D1
		public static SPOAuthPerformanceCounter LoopbackIncomingTokensRPS
		{
			get
			{
				return SPOAuthPerformanceCounterSet.GetCounterOrCreate(PCID.Loopback_Incoming_RPS);
			}
		}

		// Token: 0x1700552C RID: 21804
		// (get) Token: 0x060116DA RID: 71386 RVA: 0x006C81DD File Offset: 0x006C63DD
		public static SPOAuthPerformanceCounter LoopbackIncomingTokensAverageLatency
		{
			get
			{
				return SPOAuthPerformanceCounterSet.GetCounterOrCreate(PCID.Loopback_Incoming_Avg_Latency);
			}
		}

		// Token: 0x060116DB RID: 71387 RVA: 0x006C81E9 File Offset: 0x006C63E9
		private static SPOAuthPerformanceCounter GetCounterOrCreate(PCIDBase pcid)
		{
			return new SPOAuthPerformanceCounter(pcid);
		}
	}
}
