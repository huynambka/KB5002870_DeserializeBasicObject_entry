using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028ED RID: 10477
	internal sealed class DatabasesLogCacheRead : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A16 RID: 31254
		// (get) Token: 0x06018EEC RID: 102124 RVA: 0x0092E1F9 File Offset: 0x0092C3F9
		// (set) Token: 0x06018EED RID: 102125 RVA: 0x0092E201 File Offset: 0x0092C401
		public ulong Count { get; set; }

		// Token: 0x17007A17 RID: 31255
		// (get) Token: 0x06018EEE RID: 102126 RVA: 0x0092E20A File Offset: 0x0092C40A
		// (set) Token: 0x06018EEF RID: 102127 RVA: 0x0092E212 File Offset: 0x0092C412
		public uint DatabaseId { get; set; }

		// Token: 0x17007A18 RID: 31256
		// (get) Token: 0x06018EF0 RID: 102128 RVA: 0x0092E21B File Offset: 0x0092C41B
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_cache_read";
			}
		}

		// Token: 0x06018EF1 RID: 102129 RVA: 0x0092E224 File Offset: 0x0092C424
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
