using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029B9 RID: 10681
	internal sealed class MemoryManagerTotalServerMemory : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FA4 RID: 32676
		// (get) Token: 0x06019AD4 RID: 105172 RVA: 0x0093AEE9 File Offset: 0x009390E9
		// (set) Token: 0x06019AD5 RID: 105173 RVA: 0x0093AEF1 File Offset: 0x009390F1
		public ulong Count { get; set; }

		// Token: 0x17007FA5 RID: 32677
		// (get) Token: 0x06019AD6 RID: 105174 RVA: 0x0093AEFA File Offset: 0x009390FA
		public override string EventName
		{
			get
			{
				return "sqlserver.memory_manager_total_server_memory";
			}
		}

		// Token: 0x06019AD7 RID: 105175 RVA: 0x0093AF04 File Offset: 0x00939104
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
