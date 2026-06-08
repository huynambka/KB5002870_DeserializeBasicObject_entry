using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000FD RID: 253
	internal class SPResourceTallyLog : BaseSlapiEvent
	{
		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x0008B2A0 File Offset: 0x000894A0
		// (set) Token: 0x060009A5 RID: 2469 RVA: 0x0008B2A8 File Offset: 0x000894A8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ResourceTallyType { get; private set; }

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x0008B2B1 File Offset: 0x000894B1
		// (set) Token: 0x060009A7 RID: 2471 RVA: 0x0008B2B9 File Offset: 0x000894B9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string Identity { get; private set; }

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x0008B2C2 File Offset: 0x000894C2
		// (set) Token: 0x060009A9 RID: 2473 RVA: 0x0008B2CA File Offset: 0x000894CA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ResourceKind { get; private set; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x0008B2D3 File Offset: 0x000894D3
		// (set) Token: 0x060009AB RID: 2475 RVA: 0x0008B2DB File Offset: 0x000894DB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int LogLimitMilliseconds { get; private set; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x0008B2E4 File Offset: 0x000894E4
		// (set) Token: 0x060009AD RID: 2477 RVA: 0x0008B2EC File Offset: 0x000894EC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ThresholdMilliseconds { get; private set; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x0008B2F5 File Offset: 0x000894F5
		// (set) Token: 0x060009AF RID: 2479 RVA: 0x0008B2FD File Offset: 0x000894FD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int LocalTallyValue { get; private set; }

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060009B0 RID: 2480 RVA: 0x0008B306 File Offset: 0x00089506
		// (set) Token: 0x060009B1 RID: 2481 RVA: 0x0008B30E File Offset: 0x0008950E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NonLocalTallyValue { get; private set; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060009B2 RID: 2482 RVA: 0x0008B317 File Offset: 0x00089517
		// (set) Token: 0x060009B3 RID: 2483 RVA: 0x0008B31F File Offset: 0x0008951F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int FarmTallyValue { get; private set; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x0008B328 File Offset: 0x00089528
		// (set) Token: 0x060009B5 RID: 2485 RVA: 0x0008B330 File Offset: 0x00089530
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string TallyEvent { get; private set; }

		// Token: 0x060009B6 RID: 2486 RVA: 0x0008B33C File Offset: 0x0008953C
		public SPResourceTallyLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("ResourceTallyType", out obj))
			{
				this.ResourceTallyType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Identity", out obj))
			{
				this.Identity = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ResourceKind", out obj))
			{
				this.ResourceKind = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("LogLimitMilliseconds", out obj) && obj is int)
			{
				this.LogLimitMilliseconds = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ThresholdMilliseconds", out obj) && obj is int)
			{
				this.ThresholdMilliseconds = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("LocalTallyValue", out obj) && obj is int)
			{
				this.LocalTallyValue = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("NonLocalTallyValue", out obj) && obj is int)
			{
				this.NonLocalTallyValue = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("FarmTallyValue", out obj) && obj is int)
			{
				this.FarmTallyValue = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("TallyEvent", out obj))
			{
				this.TallyEvent = obj as string;
			}
		}
	}
}
