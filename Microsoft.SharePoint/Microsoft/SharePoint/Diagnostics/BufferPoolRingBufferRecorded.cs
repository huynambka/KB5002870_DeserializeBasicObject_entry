using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B53 RID: 11091
	internal sealed class BufferPoolRingBufferRecorded : SqlExtendedEvent
	{
		// Token: 0x1700875A RID: 34650
		// (get) Token: 0x0601AB9B RID: 109467 RVA: 0x0094CBED File Offset: 0x0094ADED
		// (set) Token: 0x0601AB9C RID: 109468 RVA: 0x0094CBF5 File Offset: 0x0094ADF5
		public uint Id { get; set; }

		// Token: 0x1700875B RID: 34651
		// (get) Token: 0x0601AB9D RID: 109469 RVA: 0x0094CBFE File Offset: 0x0094ADFE
		// (set) Token: 0x0601AB9E RID: 109470 RVA: 0x0094CC06 File Offset: 0x0094AE06
		public ulong Timestamp { get; set; }

		// Token: 0x1700875C RID: 34652
		// (get) Token: 0x0601AB9F RID: 109471 RVA: 0x0094CC0F File Offset: 0x0094AE0F
		// (set) Token: 0x0601ABA0 RID: 109472 RVA: 0x0094CC17 File Offset: 0x0094AE17
		public uint MemoryUtilizationPct { get; set; }

		// Token: 0x1700875D RID: 34653
		// (get) Token: 0x0601ABA1 RID: 109473 RVA: 0x0094CC20 File Offset: 0x0094AE20
		// (set) Token: 0x0601ABA2 RID: 109474 RVA: 0x0094CC28 File Offset: 0x0094AE28
		public ulong TotalPhysicalMemoryKb { get; set; }

		// Token: 0x1700875E RID: 34654
		// (get) Token: 0x0601ABA3 RID: 109475 RVA: 0x0094CC31 File Offset: 0x0094AE31
		// (set) Token: 0x0601ABA4 RID: 109476 RVA: 0x0094CC39 File Offset: 0x0094AE39
		public ulong AvailablePhysicalMemoryKb { get; set; }

		// Token: 0x1700875F RID: 34655
		// (get) Token: 0x0601ABA5 RID: 109477 RVA: 0x0094CC42 File Offset: 0x0094AE42
		// (set) Token: 0x0601ABA6 RID: 109478 RVA: 0x0094CC4A File Offset: 0x0094AE4A
		public ulong TotalPageFileKb { get; set; }

		// Token: 0x17008760 RID: 34656
		// (get) Token: 0x0601ABA7 RID: 109479 RVA: 0x0094CC53 File Offset: 0x0094AE53
		// (set) Token: 0x0601ABA8 RID: 109480 RVA: 0x0094CC5B File Offset: 0x0094AE5B
		public ulong AvailablePageFileKb { get; set; }

		// Token: 0x17008761 RID: 34657
		// (get) Token: 0x0601ABA9 RID: 109481 RVA: 0x0094CC64 File Offset: 0x0094AE64
		// (set) Token: 0x0601ABAA RID: 109482 RVA: 0x0094CC6C File Offset: 0x0094AE6C
		public ulong TotalVirtualAddressSpaceKb { get; set; }

		// Token: 0x17008762 RID: 34658
		// (get) Token: 0x0601ABAB RID: 109483 RVA: 0x0094CC75 File Offset: 0x0094AE75
		// (set) Token: 0x0601ABAC RID: 109484 RVA: 0x0094CC7D File Offset: 0x0094AE7D
		public ulong AvailableVirtualAddressSpaceKb { get; set; }

		// Token: 0x17008763 RID: 34659
		// (get) Token: 0x0601ABAD RID: 109485 RVA: 0x0094CC86 File Offset: 0x0094AE86
		// (set) Token: 0x0601ABAE RID: 109486 RVA: 0x0094CC8E File Offset: 0x0094AE8E
		public ulong AvailableExtendedVirtualAddressSpaceKb { get; set; }

		// Token: 0x17008764 RID: 34660
		// (get) Token: 0x0601ABAF RID: 109487 RVA: 0x0094CC97 File Offset: 0x0094AE97
		// (set) Token: 0x0601ABB0 RID: 109488 RVA: 0x0094CC9F File Offset: 0x0094AE9F
		public SqlserverBufferPoolFailureType FailureType { get; set; }

		// Token: 0x17008765 RID: 34661
		// (get) Token: 0x0601ABB1 RID: 109489 RVA: 0x0094CCA8 File Offset: 0x0094AEA8
		// (set) Token: 0x0601ABB2 RID: 109490 RVA: 0x0094CCB0 File Offset: 0x0094AEB0
		public long Task { get; set; }

		// Token: 0x17008766 RID: 34662
		// (get) Token: 0x0601ABB3 RID: 109491 RVA: 0x0094CCB9 File Offset: 0x0094AEB9
		// (set) Token: 0x0601ABB4 RID: 109492 RVA: 0x0094CCC1 File Offset: 0x0094AEC1
		public uint CommittedCount { get; set; }

		// Token: 0x17008767 RID: 34663
		// (get) Token: 0x0601ABB5 RID: 109493 RVA: 0x0094CCCA File Offset: 0x0094AECA
		// (set) Token: 0x0601ABB6 RID: 109494 RVA: 0x0094CCD2 File Offset: 0x0094AED2
		public uint CommittedTarget { get; set; }

		// Token: 0x17008768 RID: 34664
		// (get) Token: 0x0601ABB7 RID: 109495 RVA: 0x0094CCDB File Offset: 0x0094AEDB
		// (set) Token: 0x0601ABB8 RID: 109496 RVA: 0x0094CCE3 File Offset: 0x0094AEE3
		public uint FreeCount { get; set; }

		// Token: 0x17008769 RID: 34665
		// (get) Token: 0x0601ABB9 RID: 109497 RVA: 0x0094CCEC File Offset: 0x0094AEEC
		// (set) Token: 0x0601ABBA RID: 109498 RVA: 0x0094CCF4 File Offset: 0x0094AEF4
		public uint HashedCount { get; set; }

		// Token: 0x1700876A RID: 34666
		// (get) Token: 0x0601ABBB RID: 109499 RVA: 0x0094CCFD File Offset: 0x0094AEFD
		// (set) Token: 0x0601ABBC RID: 109500 RVA: 0x0094CD05 File Offset: 0x0094AF05
		public uint StolenCount { get; set; }

		// Token: 0x1700876B RID: 34667
		// (get) Token: 0x0601ABBD RID: 109501 RVA: 0x0094CD0E File Offset: 0x0094AF0E
		// (set) Token: 0x0601ABBE RID: 109502 RVA: 0x0094CD16 File Offset: 0x0094AF16
		public uint ReservedCount { get; set; }

		// Token: 0x1700876C RID: 34668
		// (get) Token: 0x0601ABBF RID: 109503 RVA: 0x0094CD1F File Offset: 0x0094AF1F
		// (set) Token: 0x0601ABC0 RID: 109504 RVA: 0x0094CD27 File Offset: 0x0094AF27
		public long[] CallStack { get; set; }

		// Token: 0x1700876D RID: 34669
		// (get) Token: 0x0601ABC1 RID: 109505 RVA: 0x0094CD30 File Offset: 0x0094AF30
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_pool_ring_buffer_recorded";
			}
		}

		// Token: 0x0601ABC2 RID: 109506 RVA: 0x0094CD38 File Offset: 0x0094AF38
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.MemoryUtilizationPct = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TotalPhysicalMemoryKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.AvailablePhysicalMemoryKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.TotalPageFileKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.AvailablePageFileKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.TotalVirtualAddressSpaceKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.AvailableVirtualAddressSpaceKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.AvailableExtendedVirtualAddressSpaceKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.FailureType = (SqlserverBufferPoolFailureType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.Task = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.CommittedCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.CommittedTarget = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.FreeCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.HashedCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.StolenCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 17:
				this.ReservedCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 18:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
