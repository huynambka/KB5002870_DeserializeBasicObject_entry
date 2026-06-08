using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029B5 RID: 10677
	internal sealed class MemoryManagerFreeMemory : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F9C RID: 32668
		// (get) Token: 0x06019AC0 RID: 105152 RVA: 0x0093ADC9 File Offset: 0x00938FC9
		// (set) Token: 0x06019AC1 RID: 105153 RVA: 0x0093ADD1 File Offset: 0x00938FD1
		public ulong Count { get; set; }

		// Token: 0x17007F9D RID: 32669
		// (get) Token: 0x06019AC2 RID: 105154 RVA: 0x0093ADDA File Offset: 0x00938FDA
		public override string EventName
		{
			get
			{
				return "sqlserver.memory_manager_free_memory";
			}
		}

		// Token: 0x06019AC3 RID: 105155 RVA: 0x0093ADE4 File Offset: 0x00938FE4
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
