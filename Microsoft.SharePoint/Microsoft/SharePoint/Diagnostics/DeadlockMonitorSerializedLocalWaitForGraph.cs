using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B82 RID: 11138
	internal sealed class DeadlockMonitorSerializedLocalWaitForGraph : SqlExtendedEvent
	{
		// Token: 0x17008836 RID: 34870
		// (get) Token: 0x0601AD82 RID: 109954 RVA: 0x0094EC89 File Offset: 0x0094CE89
		// (set) Token: 0x0601AD83 RID: 109955 RVA: 0x0094EC91 File Offset: 0x0094CE91
		public ulong CountCycles { get; set; }

		// Token: 0x17008837 RID: 34871
		// (get) Token: 0x0601AD84 RID: 109956 RVA: 0x0094EC9A File Offset: 0x0094CE9A
		// (set) Token: 0x0601AD85 RID: 109957 RVA: 0x0094ECA2 File Offset: 0x0094CEA2
		public ushort Id { get; set; }

		// Token: 0x17008838 RID: 34872
		// (get) Token: 0x0601AD86 RID: 109958 RVA: 0x0094ECAB File Offset: 0x0094CEAB
		// (set) Token: 0x0601AD87 RID: 109959 RVA: 0x0094ECB3 File Offset: 0x0094CEB3
		public byte[] Obj { get; set; }

		// Token: 0x17008839 RID: 34873
		// (get) Token: 0x0601AD88 RID: 109960 RVA: 0x0094ECBC File Offset: 0x0094CEBC
		public override string EventName
		{
			get
			{
				return "sqlserver.deadlock_monitor_serialized_local_wait_for_graph";
			}
		}

		// Token: 0x0601AD89 RID: 109961 RVA: 0x0094ECC4 File Offset: 0x0094CEC4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CountCycles = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Id = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Obj = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
