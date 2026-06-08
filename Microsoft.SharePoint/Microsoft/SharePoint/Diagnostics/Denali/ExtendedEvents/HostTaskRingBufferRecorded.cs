using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200297E RID: 10622
	internal sealed class HostTaskRingBufferRecorded : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D71 RID: 32113
		// (get) Token: 0x06019633 RID: 103987 RVA: 0x00935C65 File Offset: 0x00933E65
		// (set) Token: 0x06019634 RID: 103988 RVA: 0x00935C6D File Offset: 0x00933E6D
		public uint Id { get; set; }

		// Token: 0x17007D72 RID: 32114
		// (get) Token: 0x06019635 RID: 103989 RVA: 0x00935C76 File Offset: 0x00933E76
		// (set) Token: 0x06019636 RID: 103990 RVA: 0x00935C7E File Offset: 0x00933E7E
		public ulong Timestamp { get; set; }

		// Token: 0x17007D73 RID: 32115
		// (get) Token: 0x06019637 RID: 103991 RVA: 0x00935C87 File Offset: 0x00933E87
		// (set) Token: 0x06019638 RID: 103992 RVA: 0x00935C8F File Offset: 0x00933E8F
		public string HostTaskAddress { get; set; }

		// Token: 0x17007D74 RID: 32116
		// (get) Token: 0x06019639 RID: 103993 RVA: 0x00935C98 File Offset: 0x00933E98
		// (set) Token: 0x0601963A RID: 103994 RVA: 0x00935CA0 File Offset: 0x00933EA0
		public int ThreadAffinityCount { get; set; }

		// Token: 0x17007D75 RID: 32117
		// (get) Token: 0x0601963B RID: 103995 RVA: 0x00935CA9 File Offset: 0x00933EA9
		// (set) Token: 0x0601963C RID: 103996 RVA: 0x00935CB1 File Offset: 0x00933EB1
		public int LeaveRuntimeCount { get; set; }

		// Token: 0x17007D76 RID: 32118
		// (get) Token: 0x0601963D RID: 103997 RVA: 0x00935CBA File Offset: 0x00933EBA
		// (set) Token: 0x0601963E RID: 103998 RVA: 0x00935CC2 File Offset: 0x00933EC2
		public int NonYieldingCount { get; set; }

		// Token: 0x17007D77 RID: 32119
		// (get) Token: 0x0601963F RID: 103999 RVA: 0x00935CCB File Offset: 0x00933ECB
		// (set) Token: 0x06019640 RID: 104000 RVA: 0x00935CD3 File Offset: 0x00933ED3
		public string Action { get; set; }

		// Token: 0x17007D78 RID: 32120
		// (get) Token: 0x06019641 RID: 104001 RVA: 0x00935CDC File Offset: 0x00933EDC
		// (set) Token: 0x06019642 RID: 104002 RVA: 0x00935CE4 File Offset: 0x00933EE4
		public string State { get; set; }

		// Token: 0x17007D79 RID: 32121
		// (get) Token: 0x06019643 RID: 104003 RVA: 0x00935CED File Offset: 0x00933EED
		// (set) Token: 0x06019644 RID: 104004 RVA: 0x00935CF5 File Offset: 0x00933EF5
		public string AbortState { get; set; }

		// Token: 0x17007D7A RID: 32122
		// (get) Token: 0x06019645 RID: 104005 RVA: 0x00935CFE File Offset: 0x00933EFE
		// (set) Token: 0x06019646 RID: 104006 RVA: 0x00935D06 File Offset: 0x00933F06
		public long[] CallStack { get; set; }

		// Token: 0x17007D7B RID: 32123
		// (get) Token: 0x06019647 RID: 104007 RVA: 0x00935D0F File Offset: 0x00933F0F
		public override string EventName
		{
			get
			{
				return "sqlserver.host_task_ring_buffer_recorded";
			}
		}

		// Token: 0x06019648 RID: 104008 RVA: 0x00935D18 File Offset: 0x00933F18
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
				this.HostTaskAddress = value;
				return;
			case 3:
				this.ThreadAffinityCount = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.LeaveRuntimeCount = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.NonYieldingCount = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Action = value;
				return;
			case 7:
				this.State = value;
				return;
			case 8:
				this.AbortState = value;
				return;
			case 9:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
