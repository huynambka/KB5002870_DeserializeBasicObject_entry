using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B98 RID: 11160
	internal sealed class HostTaskRingBufferRecorded : SqlExtendedEvent
	{
		// Token: 0x170088B7 RID: 34999
		// (get) Token: 0x0601AE9A RID: 110234 RVA: 0x0094FE5D File Offset: 0x0094E05D
		// (set) Token: 0x0601AE9B RID: 110235 RVA: 0x0094FE65 File Offset: 0x0094E065
		public uint Id { get; set; }

		// Token: 0x170088B8 RID: 35000
		// (get) Token: 0x0601AE9C RID: 110236 RVA: 0x0094FE6E File Offset: 0x0094E06E
		// (set) Token: 0x0601AE9D RID: 110237 RVA: 0x0094FE76 File Offset: 0x0094E076
		public ulong Timestamp { get; set; }

		// Token: 0x170088B9 RID: 35001
		// (get) Token: 0x0601AE9E RID: 110238 RVA: 0x0094FE7F File Offset: 0x0094E07F
		// (set) Token: 0x0601AE9F RID: 110239 RVA: 0x0094FE87 File Offset: 0x0094E087
		public long HostTaskAddress { get; set; }

		// Token: 0x170088BA RID: 35002
		// (get) Token: 0x0601AEA0 RID: 110240 RVA: 0x0094FE90 File Offset: 0x0094E090
		// (set) Token: 0x0601AEA1 RID: 110241 RVA: 0x0094FE98 File Offset: 0x0094E098
		public int ThreadAffinityCount { get; set; }

		// Token: 0x170088BB RID: 35003
		// (get) Token: 0x0601AEA2 RID: 110242 RVA: 0x0094FEA1 File Offset: 0x0094E0A1
		// (set) Token: 0x0601AEA3 RID: 110243 RVA: 0x0094FEA9 File Offset: 0x0094E0A9
		public int LeaveRuntimeCount { get; set; }

		// Token: 0x170088BC RID: 35004
		// (get) Token: 0x0601AEA4 RID: 110244 RVA: 0x0094FEB2 File Offset: 0x0094E0B2
		// (set) Token: 0x0601AEA5 RID: 110245 RVA: 0x0094FEBA File Offset: 0x0094E0BA
		public int NonYieldingCount { get; set; }

		// Token: 0x170088BD RID: 35005
		// (get) Token: 0x0601AEA6 RID: 110246 RVA: 0x0094FEC3 File Offset: 0x0094E0C3
		// (set) Token: 0x0601AEA7 RID: 110247 RVA: 0x0094FECB File Offset: 0x0094E0CB
		public string Action { get; set; }

		// Token: 0x170088BE RID: 35006
		// (get) Token: 0x0601AEA8 RID: 110248 RVA: 0x0094FED4 File Offset: 0x0094E0D4
		// (set) Token: 0x0601AEA9 RID: 110249 RVA: 0x0094FEDC File Offset: 0x0094E0DC
		public string State { get; set; }

		// Token: 0x170088BF RID: 35007
		// (get) Token: 0x0601AEAA RID: 110250 RVA: 0x0094FEE5 File Offset: 0x0094E0E5
		// (set) Token: 0x0601AEAB RID: 110251 RVA: 0x0094FEED File Offset: 0x0094E0ED
		public string AbortState { get; set; }

		// Token: 0x170088C0 RID: 35008
		// (get) Token: 0x0601AEAC RID: 110252 RVA: 0x0094FEF6 File Offset: 0x0094E0F6
		// (set) Token: 0x0601AEAD RID: 110253 RVA: 0x0094FEFE File Offset: 0x0094E0FE
		public long[] CallStack { get; set; }

		// Token: 0x170088C1 RID: 35009
		// (get) Token: 0x0601AEAE RID: 110254 RVA: 0x0094FF07 File Offset: 0x0094E107
		public override string EventName
		{
			get
			{
				return "sqlserver.host_task_ring_buffer_recorded";
			}
		}

		// Token: 0x0601AEAF RID: 110255 RVA: 0x0094FF10 File Offset: 0x0094E110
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
				this.HostTaskAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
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
