using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002ADA RID: 10970
	internal sealed class MemoryNodeOomRingBufferRecorded : SqlExtendedEvent
	{
		// Token: 0x17008490 RID: 33936
		// (get) Token: 0x0601A58E RID: 107918 RVA: 0x009463BE File Offset: 0x009445BE
		// (set) Token: 0x0601A58F RID: 107919 RVA: 0x009463C6 File Offset: 0x009445C6
		public uint Id { get; set; }

		// Token: 0x17008491 RID: 33937
		// (get) Token: 0x0601A590 RID: 107920 RVA: 0x009463CF File Offset: 0x009445CF
		// (set) Token: 0x0601A591 RID: 107921 RVA: 0x009463D7 File Offset: 0x009445D7
		public ulong Timestamp { get; set; }

		// Token: 0x17008492 RID: 33938
		// (get) Token: 0x0601A592 RID: 107922 RVA: 0x009463E0 File Offset: 0x009445E0
		// (set) Token: 0x0601A593 RID: 107923 RVA: 0x009463E8 File Offset: 0x009445E8
		public uint MemoryUtilizationPct { get; set; }

		// Token: 0x17008493 RID: 33939
		// (get) Token: 0x0601A594 RID: 107924 RVA: 0x009463F1 File Offset: 0x009445F1
		// (set) Token: 0x0601A595 RID: 107925 RVA: 0x009463F9 File Offset: 0x009445F9
		public ulong TotalPhysicalMemoryKb { get; set; }

		// Token: 0x17008494 RID: 33940
		// (get) Token: 0x0601A596 RID: 107926 RVA: 0x00946402 File Offset: 0x00944602
		// (set) Token: 0x0601A597 RID: 107927 RVA: 0x0094640A File Offset: 0x0094460A
		public ulong AvailablePhysicalMemoryKb { get; set; }

		// Token: 0x17008495 RID: 33941
		// (get) Token: 0x0601A598 RID: 107928 RVA: 0x00946413 File Offset: 0x00944613
		// (set) Token: 0x0601A599 RID: 107929 RVA: 0x0094641B File Offset: 0x0094461B
		public ulong TotalPageFileKb { get; set; }

		// Token: 0x17008496 RID: 33942
		// (get) Token: 0x0601A59A RID: 107930 RVA: 0x00946424 File Offset: 0x00944624
		// (set) Token: 0x0601A59B RID: 107931 RVA: 0x0094642C File Offset: 0x0094462C
		public ulong AvailablePageFileKb { get; set; }

		// Token: 0x17008497 RID: 33943
		// (get) Token: 0x0601A59C RID: 107932 RVA: 0x00946435 File Offset: 0x00944635
		// (set) Token: 0x0601A59D RID: 107933 RVA: 0x0094643D File Offset: 0x0094463D
		public ulong TotalVirtualAddressSpaceKb { get; set; }

		// Token: 0x17008498 RID: 33944
		// (get) Token: 0x0601A59E RID: 107934 RVA: 0x00946446 File Offset: 0x00944646
		// (set) Token: 0x0601A59F RID: 107935 RVA: 0x0094644E File Offset: 0x0094464E
		public ulong AvailableVirtualAddressSpaceKb { get; set; }

		// Token: 0x17008499 RID: 33945
		// (get) Token: 0x0601A5A0 RID: 107936 RVA: 0x00946457 File Offset: 0x00944657
		// (set) Token: 0x0601A5A1 RID: 107937 RVA: 0x0094645F File Offset: 0x0094465F
		public ulong AvailableExtendedVirtualAddressSpaceKb { get; set; }

		// Token: 0x1700849A RID: 33946
		// (get) Token: 0x0601A5A2 RID: 107938 RVA: 0x00946468 File Offset: 0x00944668
		// (set) Token: 0x0601A5A3 RID: 107939 RVA: 0x00946470 File Offset: 0x00944670
		public int MemoryNodeId { get; set; }

		// Token: 0x1700849B RID: 33947
		// (get) Token: 0x0601A5A4 RID: 107940 RVA: 0x00946479 File Offset: 0x00944679
		// (set) Token: 0x0601A5A5 RID: 107941 RVA: 0x00946481 File Offset: 0x00944681
		public ulong ReservedKb { get; set; }

		// Token: 0x1700849C RID: 33948
		// (get) Token: 0x0601A5A6 RID: 107942 RVA: 0x0094648A File Offset: 0x0094468A
		// (set) Token: 0x0601A5A7 RID: 107943 RVA: 0x00946492 File Offset: 0x00944692
		public ulong CommittedKb { get; set; }

		// Token: 0x1700849D RID: 33949
		// (get) Token: 0x0601A5A8 RID: 107944 RVA: 0x0094649B File Offset: 0x0094469B
		// (set) Token: 0x0601A5A9 RID: 107945 RVA: 0x009464A3 File Offset: 0x009446A3
		public ulong SharedCommittedKb { get; set; }

		// Token: 0x1700849E RID: 33950
		// (get) Token: 0x0601A5AA RID: 107946 RVA: 0x009464AC File Offset: 0x009446AC
		// (set) Token: 0x0601A5AB RID: 107947 RVA: 0x009464B4 File Offset: 0x009446B4
		public ulong AweKb { get; set; }

		// Token: 0x1700849F RID: 33951
		// (get) Token: 0x0601A5AC RID: 107948 RVA: 0x009464BD File Offset: 0x009446BD
		// (set) Token: 0x0601A5AD RID: 107949 RVA: 0x009464C5 File Offset: 0x009446C5
		public ulong SinglePagesKb { get; set; }

		// Token: 0x170084A0 RID: 33952
		// (get) Token: 0x0601A5AE RID: 107950 RVA: 0x009464CE File Offset: 0x009446CE
		// (set) Token: 0x0601A5AF RID: 107951 RVA: 0x009464D6 File Offset: 0x009446D6
		public ulong MultiplePagesKb { get; set; }

		// Token: 0x170084A1 RID: 33953
		// (get) Token: 0x0601A5B0 RID: 107952 RVA: 0x009464DF File Offset: 0x009446DF
		// (set) Token: 0x0601A5B1 RID: 107953 RVA: 0x009464E7 File Offset: 0x009446E7
		public SqlosMemoryAllocationType Failure { get; set; }

		// Token: 0x170084A2 RID: 33954
		// (get) Token: 0x0601A5B2 RID: 107954 RVA: 0x009464F0 File Offset: 0x009446F0
		// (set) Token: 0x0601A5B3 RID: 107955 RVA: 0x009464F8 File Offset: 0x009446F8
		public ulong Resources { get; set; }

		// Token: 0x170084A3 RID: 33955
		// (get) Token: 0x0601A5B4 RID: 107956 RVA: 0x00946501 File Offset: 0x00944701
		// (set) Token: 0x0601A5B5 RID: 107957 RVA: 0x00946509 File Offset: 0x00944709
		public long Task { get; set; }

		// Token: 0x170084A4 RID: 33956
		// (get) Token: 0x0601A5B6 RID: 107958 RVA: 0x00946512 File Offset: 0x00944712
		// (set) Token: 0x0601A5B7 RID: 107959 RVA: 0x0094651A File Offset: 0x0094471A
		public uint PoolMetadataId { get; set; }

		// Token: 0x170084A5 RID: 33957
		// (get) Token: 0x0601A5B8 RID: 107960 RVA: 0x00946523 File Offset: 0x00944723
		// (set) Token: 0x0601A5B9 RID: 107961 RVA: 0x0094652B File Offset: 0x0094472B
		public long[] CallStack { get; set; }

		// Token: 0x170084A6 RID: 33958
		// (get) Token: 0x0601A5BA RID: 107962 RVA: 0x00946534 File Offset: 0x00944734
		public override string EventName
		{
			get
			{
				return "sqlos.memory_node_oom_ring_buffer_recorded";
			}
		}

		// Token: 0x0601A5BB RID: 107963 RVA: 0x0094653C File Offset: 0x0094473C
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
				this.MemoryNodeId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.ReservedKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.CommittedKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.SharedCommittedKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.AweKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 15:
				this.SinglePagesKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 16:
				this.MultiplePagesKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 17:
				this.Failure = (SqlosMemoryAllocationType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 18:
				this.Resources = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 19:
				this.Task = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 20:
				this.PoolMetadataId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 21:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
