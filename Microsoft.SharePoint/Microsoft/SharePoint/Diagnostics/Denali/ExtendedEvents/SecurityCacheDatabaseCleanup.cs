using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A46 RID: 10822
	internal sealed class SecurityCacheDatabaseCleanup : SqlDenaliExtendedEvent
	{
		// Token: 0x17008288 RID: 33416
		// (get) Token: 0x0601A129 RID: 106793 RVA: 0x00941961 File Offset: 0x0093FB61
		// (set) Token: 0x0601A12A RID: 106794 RVA: 0x00941969 File Offset: 0x0093FB69
		public uint DatabaseId { get; set; }

		// Token: 0x17008289 RID: 33417
		// (get) Token: 0x0601A12B RID: 106795 RVA: 0x00941972 File Offset: 0x0093FB72
		public override string EventName
		{
			get
			{
				return "sqlserver.security_cache_database_cleanup";
			}
		}

		// Token: 0x0601A12C RID: 106796 RVA: 0x0094197C File Offset: 0x0093FB7C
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
