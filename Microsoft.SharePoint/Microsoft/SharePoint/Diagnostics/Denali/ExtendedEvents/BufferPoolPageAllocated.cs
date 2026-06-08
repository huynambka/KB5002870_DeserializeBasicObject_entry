using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028B2 RID: 10418
	internal sealed class BufferPoolPageAllocated : SqlDenaliExtendedEvent
	{
		// Token: 0x17007908 RID: 30984
		// (get) Token: 0x06018C95 RID: 101525 RVA: 0x0092BAA9 File Offset: 0x00929CA9
		// (set) Token: 0x06018C96 RID: 101526 RVA: 0x0092BAB1 File Offset: 0x00929CB1
		public string WorkerAddress { get; set; }

		// Token: 0x17007909 RID: 30985
		// (get) Token: 0x06018C97 RID: 101527 RVA: 0x0092BABA File Offset: 0x00929CBA
		// (set) Token: 0x06018C98 RID: 101528 RVA: 0x0092BAC2 File Offset: 0x00929CC2
		public ulong NumberPages { get; set; }

		// Token: 0x1700790A RID: 30986
		// (get) Token: 0x06018C99 RID: 101529 RVA: 0x0092BACB File Offset: 0x00929CCB
		// (set) Token: 0x06018C9A RID: 101530 RVA: 0x0092BAD3 File Offset: 0x00929CD3
		public ulong PageSize { get; set; }

		// Token: 0x1700790B RID: 30987
		// (get) Token: 0x06018C9B RID: 101531 RVA: 0x0092BADC File Offset: 0x00929CDC
		// (set) Token: 0x06018C9C RID: 101532 RVA: 0x0092BAE4 File Offset: 0x00929CE4
		public ulong PageLocation { get; set; }

		// Token: 0x1700790C RID: 30988
		// (get) Token: 0x06018C9D RID: 101533 RVA: 0x0092BAED File Offset: 0x00929CED
		// (set) Token: 0x06018C9E RID: 101534 RVA: 0x0092BAF5 File Offset: 0x00929CF5
		public SqlserverPageAllocatorType AllocatorType { get; set; }

		// Token: 0x1700790D RID: 30989
		// (get) Token: 0x06018C9F RID: 101535 RVA: 0x0092BAFE File Offset: 0x00929CFE
		// (set) Token: 0x06018CA0 RID: 101536 RVA: 0x0092BB06 File Offset: 0x00929D06
		public uint NumaNodeId { get; set; }

		// Token: 0x1700790E RID: 30990
		// (get) Token: 0x06018CA1 RID: 101537 RVA: 0x0092BB0F File Offset: 0x00929D0F
		// (set) Token: 0x06018CA2 RID: 101538 RVA: 0x0092BB17 File Offset: 0x00929D17
		public SqlserverStealOption StealOptions { get; set; }

		// Token: 0x1700790F RID: 30991
		// (get) Token: 0x06018CA3 RID: 101539 RVA: 0x0092BB20 File Offset: 0x00929D20
		// (set) Token: 0x06018CA4 RID: 101540 RVA: 0x0092BB28 File Offset: 0x00929D28
		public uint PoolId { get; set; }

		// Token: 0x17007910 RID: 30992
		// (get) Token: 0x06018CA5 RID: 101541 RVA: 0x0092BB31 File Offset: 0x00929D31
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_pool_page_allocated";
			}
		}

		// Token: 0x06018CA6 RID: 101542 RVA: 0x0092BB38 File Offset: 0x00929D38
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
				this.AllocatorType = (SqlserverPageAllocatorType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.NumaNodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.StealOptions = (SqlserverStealOption)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.PoolId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
