using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028F9 RID: 10489
	internal sealed class DeadlockMonitorSerializedLocalWaitForGraph : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A5C RID: 31324
		// (get) Token: 0x06018F84 RID: 102276 RVA: 0x0092EC87 File Offset: 0x0092CE87
		// (set) Token: 0x06018F85 RID: 102277 RVA: 0x0092EC8F File Offset: 0x0092CE8F
		public ulong CountCycles { get; set; }

		// Token: 0x17007A5D RID: 31325
		// (get) Token: 0x06018F86 RID: 102278 RVA: 0x0092EC98 File Offset: 0x0092CE98
		// (set) Token: 0x06018F87 RID: 102279 RVA: 0x0092ECA0 File Offset: 0x0092CEA0
		public ushort Id { get; set; }

		// Token: 0x17007A5E RID: 31326
		// (get) Token: 0x06018F88 RID: 102280 RVA: 0x0092ECA9 File Offset: 0x0092CEA9
		// (set) Token: 0x06018F89 RID: 102281 RVA: 0x0092ECB1 File Offset: 0x0092CEB1
		public byte[] Obj { get; set; }

		// Token: 0x17007A5F RID: 31327
		// (get) Token: 0x06018F8A RID: 102282 RVA: 0x0092ECBA File Offset: 0x0092CEBA
		public override string EventName
		{
			get
			{
				return "sqlserver.deadlock_monitor_serialized_local_wait_for_graph";
			}
		}

		// Token: 0x06018F8B RID: 102283 RVA: 0x0092ECC4 File Offset: 0x0092CEC4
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
