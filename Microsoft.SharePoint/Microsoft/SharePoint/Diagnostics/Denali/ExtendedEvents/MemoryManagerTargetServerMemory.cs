using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029B8 RID: 10680
	internal sealed class MemoryManagerTargetServerMemory : SqlDenaliExtendedEvent
	{
		// Token: 0x17007FA2 RID: 32674
		// (get) Token: 0x06019ACF RID: 105167 RVA: 0x0093AEA1 File Offset: 0x009390A1
		// (set) Token: 0x06019AD0 RID: 105168 RVA: 0x0093AEA9 File Offset: 0x009390A9
		public ulong Count { get; set; }

		// Token: 0x17007FA3 RID: 32675
		// (get) Token: 0x06019AD1 RID: 105169 RVA: 0x0093AEB2 File Offset: 0x009390B2
		public override string EventName
		{
			get
			{
				return "sqlserver.memory_manager_target_server_memory";
			}
		}

		// Token: 0x06019AD2 RID: 105170 RVA: 0x0093AEBC File Offset: 0x009390BC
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
