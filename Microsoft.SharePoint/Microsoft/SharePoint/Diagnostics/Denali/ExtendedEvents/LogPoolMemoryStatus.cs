using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029A8 RID: 10664
	internal sealed class LogPoolMemoryStatus : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F2A RID: 32554
		// (get) Token: 0x060199CF RID: 104911 RVA: 0x00939D57 File Offset: 0x00937F57
		// (set) Token: 0x060199D0 RID: 104912 RVA: 0x00939D5F File Offset: 0x00937F5F
		public SqlserverResourceNotification MemoryStatus { get; set; }

		// Token: 0x17007F2B RID: 32555
		// (get) Token: 0x060199D1 RID: 104913 RVA: 0x00939D68 File Offset: 0x00937F68
		// (set) Token: 0x060199D2 RID: 104914 RVA: 0x00939D70 File Offset: 0x00937F70
		public ulong Stamp { get; set; }

		// Token: 0x17007F2C RID: 32556
		// (get) Token: 0x060199D3 RID: 104915 RVA: 0x00939D79 File Offset: 0x00937F79
		public override string EventName
		{
			get
			{
				return "sqlserver.log_pool_memory_status";
			}
		}

		// Token: 0x060199D4 RID: 104916 RVA: 0x00939D80 File Offset: 0x00937F80
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.MemoryStatus = (SqlserverResourceNotification)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Stamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
