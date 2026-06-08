using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AE5 RID: 10981
	internal sealed class ResourceMonitorRingBufferRecorded : SqlExtendedEvent
	{
		// Token: 0x170084D0 RID: 34000
		// (get) Token: 0x0601A619 RID: 108057 RVA: 0x00946D61 File Offset: 0x00944F61
		// (set) Token: 0x0601A61A RID: 108058 RVA: 0x00946D69 File Offset: 0x00944F69
		public uint Id { get; set; }

		// Token: 0x170084D1 RID: 34001
		// (get) Token: 0x0601A61B RID: 108059 RVA: 0x00946D72 File Offset: 0x00944F72
		// (set) Token: 0x0601A61C RID: 108060 RVA: 0x00946D7A File Offset: 0x00944F7A
		public ulong Timestamp { get; set; }

		// Token: 0x170084D2 RID: 34002
		// (get) Token: 0x0601A61D RID: 108061 RVA: 0x00946D83 File Offset: 0x00944F83
		// (set) Token: 0x0601A61E RID: 108062 RVA: 0x00946D8B File Offset: 0x00944F8B
		public uint MemoryUtilizationPct { get; set; }

		// Token: 0x170084D3 RID: 34003
		// (get) Token: 0x0601A61F RID: 108063 RVA: 0x00946D94 File Offset: 0x00944F94
		// (set) Token: 0x0601A620 RID: 108064 RVA: 0x00946D9C File Offset: 0x00944F9C
		public ulong TotalPhysicalMemoryKb { get; set; }

		// Token: 0x170084D4 RID: 34004
		// (get) Token: 0x0601A621 RID: 108065 RVA: 0x00946DA5 File Offset: 0x00944FA5
		// (set) Token: 0x0601A622 RID: 108066 RVA: 0x00946DAD File Offset: 0x00944FAD
		public ulong AvailablePhysicalMemoryKb { get; set; }

		// Token: 0x170084D5 RID: 34005
		// (get) Token: 0x0601A623 RID: 108067 RVA: 0x00946DB6 File Offset: 0x00944FB6
		// (set) Token: 0x0601A624 RID: 108068 RVA: 0x00946DBE File Offset: 0x00944FBE
		public ulong TotalPageFileKb { get; set; }

		// Token: 0x170084D6 RID: 34006
		// (get) Token: 0x0601A625 RID: 108069 RVA: 0x00946DC7 File Offset: 0x00944FC7
		// (set) Token: 0x0601A626 RID: 108070 RVA: 0x00946DCF File Offset: 0x00944FCF
		public ulong AvailablePageFileKb { get; set; }

		// Token: 0x170084D7 RID: 34007
		// (get) Token: 0x0601A627 RID: 108071 RVA: 0x00946DD8 File Offset: 0x00944FD8
		// (set) Token: 0x0601A628 RID: 108072 RVA: 0x00946DE0 File Offset: 0x00944FE0
		public ulong TotalVirtualAddressSpaceKb { get; set; }

		// Token: 0x170084D8 RID: 34008
		// (get) Token: 0x0601A629 RID: 108073 RVA: 0x00946DE9 File Offset: 0x00944FE9
		// (set) Token: 0x0601A62A RID: 108074 RVA: 0x00946DF1 File Offset: 0x00944FF1
		public ulong AvailableVirtualAddressSpaceKb { get; set; }

		// Token: 0x170084D9 RID: 34009
		// (get) Token: 0x0601A62B RID: 108075 RVA: 0x00946DFA File Offset: 0x00944FFA
		// (set) Token: 0x0601A62C RID: 108076 RVA: 0x00946E02 File Offset: 0x00945002
		public ulong AvailableExtendedVirtualAddressSpaceKb { get; set; }

		// Token: 0x170084DA RID: 34010
		// (get) Token: 0x0601A62D RID: 108077 RVA: 0x00946E0B File Offset: 0x0094500B
		// (set) Token: 0x0601A62E RID: 108078 RVA: 0x00946E13 File Offset: 0x00945013
		public int MemoryNodeId { get; set; }

		// Token: 0x170084DB RID: 34011
		// (get) Token: 0x0601A62F RID: 108079 RVA: 0x00946E1C File Offset: 0x0094501C
		// (set) Token: 0x0601A630 RID: 108080 RVA: 0x00946E24 File Offset: 0x00945024
		public ulong ReservedKb { get; set; }

		// Token: 0x170084DC RID: 34012
		// (get) Token: 0x0601A631 RID: 108081 RVA: 0x00946E2D File Offset: 0x0094502D
		// (set) Token: 0x0601A632 RID: 108082 RVA: 0x00946E35 File Offset: 0x00945035
		public ulong CommittedKb { get; set; }

		// Token: 0x170084DD RID: 34013
		// (get) Token: 0x0601A633 RID: 108083 RVA: 0x00946E3E File Offset: 0x0094503E
		// (set) Token: 0x0601A634 RID: 108084 RVA: 0x00946E46 File Offset: 0x00945046
		public ulong SharedCommittedKb { get; set; }

		// Token: 0x170084DE RID: 34014
		// (get) Token: 0x0601A635 RID: 108085 RVA: 0x00946E4F File Offset: 0x0094504F
		// (set) Token: 0x0601A636 RID: 108086 RVA: 0x00946E57 File Offset: 0x00945057
		public ulong AweKb { get; set; }

		// Token: 0x170084DF RID: 34015
		// (get) Token: 0x0601A637 RID: 108087 RVA: 0x00946E60 File Offset: 0x00945060
		// (set) Token: 0x0601A638 RID: 108088 RVA: 0x00946E68 File Offset: 0x00945068
		public ulong SinglePagesKb { get; set; }

		// Token: 0x170084E0 RID: 34016
		// (get) Token: 0x0601A639 RID: 108089 RVA: 0x00946E71 File Offset: 0x00945071
		// (set) Token: 0x0601A63A RID: 108090 RVA: 0x00946E79 File Offset: 0x00945079
		public ulong MultiplePagesKb { get; set; }

		// Token: 0x170084E1 RID: 34017
		// (get) Token: 0x0601A63B RID: 108091 RVA: 0x00946E82 File Offset: 0x00945082
		// (set) Token: 0x0601A63C RID: 108092 RVA: 0x00946E8A File Offset: 0x0094508A
		public SqlosResourceMonitorNotification Notification { get; set; }

		// Token: 0x170084E2 RID: 34018
		// (get) Token: 0x0601A63D RID: 108093 RVA: 0x00946E93 File Offset: 0x00945093
		// (set) Token: 0x0601A63E RID: 108094 RVA: 0x00946E9B File Offset: 0x0094509B
		public uint ProcessIndicators { get; set; }

		// Token: 0x170084E3 RID: 34019
		// (get) Token: 0x0601A63F RID: 108095 RVA: 0x00946EA4 File Offset: 0x009450A4
		// (set) Token: 0x0601A640 RID: 108096 RVA: 0x00946EAC File Offset: 0x009450AC
		public uint SystemIndicators { get; set; }

		// Token: 0x170084E4 RID: 34020
		// (get) Token: 0x0601A641 RID: 108097 RVA: 0x00946EB5 File Offset: 0x009450B5
		// (set) Token: 0x0601A642 RID: 108098 RVA: 0x00946EBD File Offset: 0x009450BD
		public uint NodeId { get; set; }

		// Token: 0x170084E5 RID: 34021
		// (get) Token: 0x0601A643 RID: 108099 RVA: 0x00946EC6 File Offset: 0x009450C6
		// (set) Token: 0x0601A644 RID: 108100 RVA: 0x00946ECE File Offset: 0x009450CE
		public SqlosMemUtilizationEffectState ApplyLowPm { get; set; }

		// Token: 0x170084E6 RID: 34022
		// (get) Token: 0x0601A645 RID: 108101 RVA: 0x00946ED7 File Offset: 0x009450D7
		// (set) Token: 0x0601A646 RID: 108102 RVA: 0x00946EDF File Offset: 0x009450DF
		public SqlosMemUtilizationEffectState ApplyHighPm { get; set; }

		// Token: 0x170084E7 RID: 34023
		// (get) Token: 0x0601A647 RID: 108103 RVA: 0x00946EE8 File Offset: 0x009450E8
		// (set) Token: 0x0601A648 RID: 108104 RVA: 0x00946EF0 File Offset: 0x009450F0
		public SqlosMemUtilizationEffectState RevertHighPm { get; set; }

		// Token: 0x170084E8 RID: 34024
		// (get) Token: 0x0601A649 RID: 108105 RVA: 0x00946EF9 File Offset: 0x009450F9
		// (set) Token: 0x0601A64A RID: 108106 RVA: 0x00946F01 File Offset: 0x00945101
		public long[] CallStack { get; set; }

		// Token: 0x170084E9 RID: 34025
		// (get) Token: 0x0601A64B RID: 108107 RVA: 0x00946F0A File Offset: 0x0094510A
		public override string EventName
		{
			get
			{
				return "sqlos.resource_monitor_ring_buffer_recorded";
			}
		}

		// Token: 0x0601A64C RID: 108108 RVA: 0x00946F14 File Offset: 0x00945114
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
				this.Notification = (SqlosResourceMonitorNotification)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 18:
				this.ProcessIndicators = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 19:
				this.SystemIndicators = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 20:
				this.NodeId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 21:
				this.ApplyLowPm = (SqlosMemUtilizationEffectState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 22:
				this.ApplyHighPm = (SqlosMemUtilizationEffectState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 23:
				this.RevertHighPm = (SqlosMemUtilizationEffectState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 24:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
