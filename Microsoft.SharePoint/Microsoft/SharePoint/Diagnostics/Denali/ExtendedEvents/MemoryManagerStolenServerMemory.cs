using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029B7 RID: 10679
	internal sealed class MemoryManagerStolenServerMemory : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FA0 RID: 32672
		// (get) Token: 0x06019ACA RID: 105162 RVA: 0x0093AE59 File Offset: 0x00939059
		// (set) Token: 0x06019ACB RID: 105163 RVA: 0x0093AE61 File Offset: 0x00939061
		public ulong Count { get; set; }

		// Token: 0x17007FA1 RID: 32673
		// (get) Token: 0x06019ACC RID: 105164 RVA: 0x0093AE6A File Offset: 0x0093906A
		public override string EventName
		{
			get
			{
				return "sqlserver.memory_manager_stolen_server_memory";
			}
		}

		// Token: 0x06019ACD RID: 105165 RVA: 0x0093AE74 File Offset: 0x00939074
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
