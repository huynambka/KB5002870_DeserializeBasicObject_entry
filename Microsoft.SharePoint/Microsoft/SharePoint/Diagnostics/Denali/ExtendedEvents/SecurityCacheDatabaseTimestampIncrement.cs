using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A49 RID: 10825
	internal sealed class SecurityCacheDatabaseTimestampIncrement : SqlDenaliExtendedEvent
	{
		// Token: 0x17008292 RID: 33426
		// (get) Token: 0x0601A140 RID: 106816 RVA: 0x00941ADF File Offset: 0x0093FCDF
		// (set) Token: 0x0601A141 RID: 106817 RVA: 0x00941AE7 File Offset: 0x0093FCE7
		public uint DatabaseId { get; set; }

		// Token: 0x17008293 RID: 33427
		// (get) Token: 0x0601A142 RID: 106818 RVA: 0x00941AF0 File Offset: 0x0093FCF0
		public override string EventName
		{
			get
			{
				return "sqlserver.security_cache_database_timestamp_increment";
			}
		}

		// Token: 0x0601A143 RID: 106819 RVA: 0x00941AF8 File Offset: 0x0093FCF8
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
