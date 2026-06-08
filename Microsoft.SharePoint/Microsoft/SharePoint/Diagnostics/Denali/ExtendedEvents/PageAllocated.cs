using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002850 RID: 10320
	internal sealed class PageAllocated : SqlDenaliExtendedEvent
	{
		// Token: 0x1700766B RID: 30315
		// (get) Token: 0x060186F9 RID: 100089 RVA: 0x00925AC3 File Offset: 0x00923CC3
		// (set) Token: 0x060186FA RID: 100090 RVA: 0x00925ACB File Offset: 0x00923CCB
		public string WorkerAddress { get; set; }

		// Token: 0x1700766C RID: 30316
		// (get) Token: 0x060186FB RID: 100091 RVA: 0x00925AD4 File Offset: 0x00923CD4
		// (set) Token: 0x060186FC RID: 100092 RVA: 0x00925ADC File Offset: 0x00923CDC
		public ulong NumberPages { get; set; }

		// Token: 0x1700766D RID: 30317
		// (get) Token: 0x060186FD RID: 100093 RVA: 0x00925AE5 File Offset: 0x00923CE5
		// (set) Token: 0x060186FE RID: 100094 RVA: 0x00925AED File Offset: 0x00923CED
		public ulong PageSize { get; set; }

		// Token: 0x1700766E RID: 30318
		// (get) Token: 0x060186FF RID: 100095 RVA: 0x00925AF6 File Offset: 0x00923CF6
		// (set) Token: 0x06018700 RID: 100096 RVA: 0x00925AFE File Offset: 0x00923CFE
		public ulong PageLocation { get; set; }

		// Token: 0x1700766F RID: 30319
		// (get) Token: 0x06018701 RID: 100097 RVA: 0x00925B07 File Offset: 0x00923D07
		// (set) Token: 0x06018702 RID: 100098 RVA: 0x00925B0F File Offset: 0x00923D0F
		public SqlosPageAllocatorType AllocatorType { get; set; }

		// Token: 0x17007670 RID: 30320
		// (get) Token: 0x06018703 RID: 100099 RVA: 0x00925B18 File Offset: 0x00923D18
		// (set) Token: 0x06018704 RID: 100100 RVA: 0x00925B20 File Offset: 0x00923D20
		public uint PoolId { get; set; }

		// Token: 0x17007671 RID: 30321
		// (get) Token: 0x06018705 RID: 100101 RVA: 0x00925B29 File Offset: 0x00923D29
		// (set) Token: 0x06018706 RID: 100102 RVA: 0x00925B31 File Offset: 0x00923D31
		public string MemoryClerkAddress { get; set; }

		// Token: 0x17007672 RID: 30322
		// (get) Token: 0x06018707 RID: 100103 RVA: 0x00925B3A File Offset: 0x00923D3A
		// (set) Token: 0x06018708 RID: 100104 RVA: 0x00925B42 File Offset: 0x00923D42
		public string MemoryClerkName { get; set; }

		// Token: 0x17007673 RID: 30323
		// (get) Token: 0x06018709 RID: 100105 RVA: 0x00925B4B File Offset: 0x00923D4B
		public override string EventName
		{
			get
			{
				return "sqlos.page_allocated";
			}
		}

		// Token: 0x0601870A RID: 100106 RVA: 0x00925B54 File Offset: 0x00923D54
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.WorkerAddress = value;
				return;
			case 1:
				this.NumberPages = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PageSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PageLocation = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.AllocatorType = (SqlosPageAllocatorType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.PoolId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.MemoryClerkAddress = value;
				return;
			case 7:
				this.MemoryClerkName = value;
				return;
			default:
				return;
			}
		}
	}
}
