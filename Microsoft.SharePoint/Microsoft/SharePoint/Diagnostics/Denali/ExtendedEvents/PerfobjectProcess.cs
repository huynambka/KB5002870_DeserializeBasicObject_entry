using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029D6 RID: 10710
	internal sealed class PerfobjectProcess : SqlDenaliExtendedEvent
	{
		// Token: 0x1700805F RID: 32863
		// (get) Token: 0x06019C67 RID: 105575 RVA: 0x0093C9B3 File Offset: 0x0093ABB3
		// (set) Token: 0x06019C68 RID: 105576 RVA: 0x0093C9BB File Offset: 0x0093ABBB
		public ulong PercentPrivilegedTime { get; set; }

		// Token: 0x17008060 RID: 32864
		// (get) Token: 0x06019C69 RID: 105577 RVA: 0x0093C9C4 File Offset: 0x0093ABC4
		// (set) Token: 0x06019C6A RID: 105578 RVA: 0x0093C9CC File Offset: 0x0093ABCC
		public ulong PercentProcessorTime { get; set; }

		// Token: 0x17008061 RID: 32865
		// (get) Token: 0x06019C6B RID: 105579 RVA: 0x0093C9D5 File Offset: 0x0093ABD5
		// (set) Token: 0x06019C6C RID: 105580 RVA: 0x0093C9DD File Offset: 0x0093ABDD
		public ulong PercentUserTime { get; set; }

		// Token: 0x17008062 RID: 32866
		// (get) Token: 0x06019C6D RID: 105581 RVA: 0x0093C9E6 File Offset: 0x0093ABE6
		// (set) Token: 0x06019C6E RID: 105582 RVA: 0x0093C9EE File Offset: 0x0093ABEE
		public ulong VirtualBytes { get; set; }

		// Token: 0x17008063 RID: 32867
		// (get) Token: 0x06019C6F RID: 105583 RVA: 0x0093C9F7 File Offset: 0x0093ABF7
		// (set) Token: 0x06019C70 RID: 105584 RVA: 0x0093C9FF File Offset: 0x0093ABFF
		public ulong VirtualBytesPeak { get; set; }

		// Token: 0x17008064 RID: 32868
		// (get) Token: 0x06019C71 RID: 105585 RVA: 0x0093CA08 File Offset: 0x0093AC08
		// (set) Token: 0x06019C72 RID: 105586 RVA: 0x0093CA10 File Offset: 0x0093AC10
		public ulong WorkingSet { get; set; }

		// Token: 0x17008065 RID: 32869
		// (get) Token: 0x06019C73 RID: 105587 RVA: 0x0093CA19 File Offset: 0x0093AC19
		// (set) Token: 0x06019C74 RID: 105588 RVA: 0x0093CA21 File Offset: 0x0093AC21
		public ulong WorkingSetPrivate { get; set; }

		// Token: 0x17008066 RID: 32870
		// (get) Token: 0x06019C75 RID: 105589 RVA: 0x0093CA2A File Offset: 0x0093AC2A
		// (set) Token: 0x06019C76 RID: 105590 RVA: 0x0093CA32 File Offset: 0x0093AC32
		public ulong WorkingSetPeak { get; set; }

		// Token: 0x17008067 RID: 32871
		// (get) Token: 0x06019C77 RID: 105591 RVA: 0x0093CA3B File Offset: 0x0093AC3B
		// (set) Token: 0x06019C78 RID: 105592 RVA: 0x0093CA43 File Offset: 0x0093AC43
		public string InstanceName { get; set; }

		// Token: 0x17008068 RID: 32872
		// (get) Token: 0x06019C79 RID: 105593 RVA: 0x0093CA4C File Offset: 0x0093AC4C
		public override string EventName
		{
			get
			{
				return "sqlserver.perfobject_process";
			}
		}

		// Token: 0x06019C7A RID: 105594 RVA: 0x0093CA54 File Offset: 0x0093AC54
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.PercentPrivilegedTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PercentProcessorTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PercentUserTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.VirtualBytes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.VirtualBytesPeak = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.WorkingSet = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.WorkingSetPrivate = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.WorkingSetPeak = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.InstanceName = value;
				return;
			default:
				return;
			}
		}
	}
}
