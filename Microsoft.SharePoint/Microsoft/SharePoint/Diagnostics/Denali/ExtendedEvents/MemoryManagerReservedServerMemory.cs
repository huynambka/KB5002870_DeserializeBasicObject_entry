using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029B6 RID: 10678
	internal sealed class MemoryManagerReservedServerMemory : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F9E RID: 32670
		// (get) Token: 0x06019AC5 RID: 105157 RVA: 0x0093AE11 File Offset: 0x00939011
		// (set) Token: 0x06019AC6 RID: 105158 RVA: 0x0093AE19 File Offset: 0x00939019
		public ulong Count { get; set; }

		// Token: 0x17007F9F RID: 32671
		// (get) Token: 0x06019AC7 RID: 105159 RVA: 0x0093AE22 File Offset: 0x00939022
		public override string EventName
		{
			get
			{
				return "sqlserver.memory_manager_reserved_server_memory";
			}
		}

		// Token: 0x06019AC8 RID: 105160 RVA: 0x0093AE2C File Offset: 0x0093902C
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
