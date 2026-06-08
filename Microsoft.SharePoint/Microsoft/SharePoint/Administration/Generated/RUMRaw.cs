using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000DE RID: 222
	internal class RUMRaw : BaseSlapiEvent
	{
		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x000881E8 File Offset: 0x000863E8
		// (set) Token: 0x060007D2 RID: 2002 RVA: 0x000881F0 File Offset: 0x000863F0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string HN { get; private set; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060007D3 RID: 2003 RVA: 0x000881F9 File Offset: 0x000863F9
		// (set) Token: 0x060007D4 RID: 2004 RVA: 0x00088201 File Offset: 0x00086401
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string FN { get; private set; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060007D5 RID: 2005 RVA: 0x0008820A File Offset: 0x0008640A
		// (set) Token: 0x060007D6 RID: 2006 RVA: 0x00088212 File Offset: 0x00086412
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ST { get; private set; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x0008821B File Offset: 0x0008641B
		// (set) Token: 0x060007D8 RID: 2008 RVA: 0x00088223 File Offset: 0x00086423
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int RES { get; private set; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x0008822C File Offset: 0x0008642C
		// (set) Token: 0x060007DA RID: 2010 RVA: 0x00088234 File Offset: 0x00086434
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int REE { get; private set; }

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x0008823D File Offset: 0x0008643D
		// (set) Token: 0x060007DC RID: 2012 RVA: 0x00088245 File Offset: 0x00086445
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int FS { get; private set; }

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x0008824E File Offset: 0x0008644E
		// (set) Token: 0x060007DE RID: 2014 RVA: 0x00088256 File Offset: 0x00086456
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int DLS { get; private set; }

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060007DF RID: 2015 RVA: 0x0008825F File Offset: 0x0008645F
		// (set) Token: 0x060007E0 RID: 2016 RVA: 0x00088267 File Offset: 0x00086467
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int DLE { get; private set; }

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x00088270 File Offset: 0x00086470
		// (set) Token: 0x060007E2 RID: 2018 RVA: 0x00088278 File Offset: 0x00086478
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int CS { get; private set; }

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x00088281 File Offset: 0x00086481
		// (set) Token: 0x060007E4 RID: 2020 RVA: 0x00088289 File Offset: 0x00086489
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int CE { get; private set; }

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060007E5 RID: 2021 RVA: 0x00088292 File Offset: 0x00086492
		// (set) Token: 0x060007E6 RID: 2022 RVA: 0x0008829A File Offset: 0x0008649A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SCS { get; private set; }

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060007E7 RID: 2023 RVA: 0x000882A3 File Offset: 0x000864A3
		// (set) Token: 0x060007E8 RID: 2024 RVA: 0x000882AB File Offset: 0x000864AB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int RQS { get; private set; }

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060007E9 RID: 2025 RVA: 0x000882B4 File Offset: 0x000864B4
		// (set) Token: 0x060007EA RID: 2026 RVA: 0x000882BC File Offset: 0x000864BC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int RS { get; private set; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x000882C5 File Offset: 0x000864C5
		// (set) Token: 0x060007EC RID: 2028 RVA: 0x000882CD File Offset: 0x000864CD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int RE { get; private set; }

		// Token: 0x060007ED RID: 2029 RVA: 0x000882D8 File Offset: 0x000864D8
		public RUMRaw(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("HN", out obj))
			{
				this.HN = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("FN", out obj))
			{
				this.FN = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ST", out obj) && obj is int)
			{
				this.ST = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("RES", out obj) && obj is int)
			{
				this.RES = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("REE", out obj) && obj is int)
			{
				this.REE = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("FS", out obj) && obj is int)
			{
				this.FS = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("DLS", out obj) && obj is int)
			{
				this.DLS = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("DLE", out obj) && obj is int)
			{
				this.DLE = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("CS", out obj) && obj is int)
			{
				this.CS = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("CE", out obj) && obj is int)
			{
				this.CE = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SCS", out obj) && obj is int)
			{
				this.SCS = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("RQS", out obj) && obj is int)
			{
				this.RQS = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("RS", out obj) && obj is int)
			{
				this.RS = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("RE", out obj) && obj is int)
			{
				this.RE = (int)obj;
			}
		}
	}
}
