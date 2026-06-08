using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029B4 RID: 10676
	internal sealed class MemoryManagerDatabaseCacheMemory : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F9A RID: 32666
		// (get) Token: 0x06019ABB RID: 105147 RVA: 0x0093AD81 File Offset: 0x00938F81
		// (set) Token: 0x06019ABC RID: 105148 RVA: 0x0093AD89 File Offset: 0x00938F89
		public ulong Count { get; set; }

		// Token: 0x17007F9B RID: 32667
		// (get) Token: 0x06019ABD RID: 105149 RVA: 0x0093AD92 File Offset: 0x00938F92
		public override string EventName
		{
			get
			{
				return "sqlserver.memory_manager_database_cache_memory";
			}
		}

		// Token: 0x06019ABE RID: 105150 RVA: 0x0093AD9C File Offset: 0x00938F9C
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
