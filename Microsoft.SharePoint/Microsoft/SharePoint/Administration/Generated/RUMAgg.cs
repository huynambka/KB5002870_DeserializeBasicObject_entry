using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000DD RID: 221
	internal class RUMAgg : BaseSlapiEvent
	{
		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x00087F38 File Offset: 0x00086138
		// (set) Token: 0x060007B9 RID: 1977 RVA: 0x00087F40 File Offset: 0x00086140
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string HN { get; private set; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x00087F49 File Offset: 0x00086149
		// (set) Token: 0x060007BB RID: 1979 RVA: 0x00087F51 File Offset: 0x00086151
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string IT { get; private set; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x00087F5A File Offset: 0x0008615A
		// (set) Token: 0x060007BD RID: 1981 RVA: 0x00087F62 File Offset: 0x00086162
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int TN { get; private set; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x00087F6B File Offset: 0x0008616B
		// (set) Token: 0x060007BF RID: 1983 RVA: 0x00087F73 File Offset: 0x00086173
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int CN { get; private set; }

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x00087F7C File Offset: 0x0008617C
		// (set) Token: 0x060007C1 RID: 1985 RVA: 0x00087F84 File Offset: 0x00086184
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SD { get; private set; }

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x00087F8D File Offset: 0x0008618D
		// (set) Token: 0x060007C3 RID: 1987 RVA: 0x00087F95 File Offset: 0x00086195
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int MD { get; private set; }

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x00087F9E File Offset: 0x0008619E
		// (set) Token: 0x060007C5 RID: 1989 RVA: 0x00087FA6 File Offset: 0x000861A6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SDNS { get; private set; }

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x00087FAF File Offset: 0x000861AF
		// (set) Token: 0x060007C7 RID: 1991 RVA: 0x00087FB7 File Offset: 0x000861B7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SC { get; private set; }

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060007C8 RID: 1992 RVA: 0x00087FC0 File Offset: 0x000861C0
		// (set) Token: 0x060007C9 RID: 1993 RVA: 0x00087FC8 File Offset: 0x000861C8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NC { get; private set; }

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060007CA RID: 1994 RVA: 0x00087FD1 File Offset: 0x000861D1
		// (set) Token: 0x060007CB RID: 1995 RVA: 0x00087FD9 File Offset: 0x000861D9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SRQ { get; private set; }

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060007CC RID: 1996 RVA: 0x00087FE2 File Offset: 0x000861E2
		// (set) Token: 0x060007CD RID: 1997 RVA: 0x00087FEA File Offset: 0x000861EA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SR { get; private set; }

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060007CE RID: 1998 RVA: 0x00087FF3 File Offset: 0x000861F3
		// (set) Token: 0x060007CF RID: 1999 RVA: 0x00087FFB File Offset: 0x000861FB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int FTE { get; private set; }

		// Token: 0x060007D0 RID: 2000 RVA: 0x00088004 File Offset: 0x00086204
		public RUMAgg(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("HN", out obj))
			{
				this.HN = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("IT", out obj))
			{
				this.IT = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TN", out obj) && obj is int)
			{
				this.TN = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("CN", out obj) && obj is int)
			{
				this.CN = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SD", out obj) && obj is int)
			{
				this.SD = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("MD", out obj) && obj is int)
			{
				this.MD = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SDNS", out obj) && obj is int)
			{
				this.SDNS = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SC", out obj) && obj is int)
			{
				this.SC = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("NC", out obj) && obj is int)
			{
				this.NC = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SRQ", out obj) && obj is int)
			{
				this.SRQ = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SR", out obj) && obj is int)
			{
				this.SR = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("FTE", out obj) && obj is int)
			{
				this.FTE = (int)obj;
			}
		}
	}
}
