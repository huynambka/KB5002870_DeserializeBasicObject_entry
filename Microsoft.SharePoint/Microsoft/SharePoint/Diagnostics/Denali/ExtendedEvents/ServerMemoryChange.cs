using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A4B RID: 10827
	internal sealed class ServerMemoryChange : SqlDenaliExtendedEvent
	{
		// Token: 0x1700829C RID: 33436
		// (get) Token: 0x0601A156 RID: 106838 RVA: 0x00941C42 File Offset: 0x0093FE42
		// (set) Token: 0x0601A157 RID: 106839 RVA: 0x00941C4A File Offset: 0x0093FE4A
		public SqlserverMemoryChangeType MemoryChange { get; set; }

		// Token: 0x1700829D RID: 33437
		// (get) Token: 0x0601A158 RID: 106840 RVA: 0x00941C53 File Offset: 0x0093FE53
		// (set) Token: 0x0601A159 RID: 106841 RVA: 0x00941C5B File Offset: 0x0093FE5B
		public uint NewMemorySizeMb { get; set; }

		// Token: 0x1700829E RID: 33438
		// (get) Token: 0x0601A15A RID: 106842 RVA: 0x00941C64 File Offset: 0x0093FE64
		public override string EventName
		{
			get
			{
				return "sqlserver.server_memory_change";
			}
		}

		// Token: 0x0601A15B RID: 106843 RVA: 0x00941C6C File Offset: 0x0093FE6C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.MemoryChange = (SqlserverMemoryChangeType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.NewMemorySizeMb = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
