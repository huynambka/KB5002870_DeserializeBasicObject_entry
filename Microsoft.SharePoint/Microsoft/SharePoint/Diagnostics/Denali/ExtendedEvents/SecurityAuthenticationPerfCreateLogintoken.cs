using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A43 RID: 10819
	internal sealed class SecurityAuthenticationPerfCreateLogintoken : SqlDenaliExtendedEvent
	{
		// Token: 0x1700827C RID: 33404
		// (get) Token: 0x0601A10E RID: 106766 RVA: 0x00941793 File Offset: 0x0093F993
		// (set) Token: 0x0601A10F RID: 106767 RVA: 0x0094179B File Offset: 0x0093F99B
		public ulong CreateLogintokenDuration { get; set; }

		// Token: 0x1700827D RID: 33405
		// (get) Token: 0x0601A110 RID: 106768 RVA: 0x009417A4 File Offset: 0x0093F9A4
		// (set) Token: 0x0601A111 RID: 106769 RVA: 0x009417AC File Offset: 0x0093F9AC
		public bool IsSqlAuthentication { get; set; }

		// Token: 0x1700827E RID: 33406
		// (get) Token: 0x0601A112 RID: 106770 RVA: 0x009417B5 File Offset: 0x0093F9B5
		// (set) Token: 0x0601A113 RID: 106771 RVA: 0x009417BD File Offset: 0x0093F9BD
		public bool IsCacheHit { get; set; }

		// Token: 0x1700827F RID: 33407
		// (get) Token: 0x0601A114 RID: 106772 RVA: 0x009417C6 File Offset: 0x0093F9C6
		// (set) Token: 0x0601A115 RID: 106773 RVA: 0x009417CE File Offset: 0x0093F9CE
		public bool IsDbAuth { get; set; }

		// Token: 0x17008280 RID: 33408
		// (get) Token: 0x0601A116 RID: 106774 RVA: 0x009417D7 File Offset: 0x0093F9D7
		// (set) Token: 0x0601A117 RID: 106775 RVA: 0x009417DF File Offset: 0x0093F9DF
		public bool IsPublic { get; set; }

		// Token: 0x17008281 RID: 33409
		// (get) Token: 0x0601A118 RID: 106776 RVA: 0x009417E8 File Offset: 0x0093F9E8
		public override string EventName
		{
			get
			{
				return "sqlserver.security_authentication_perf_create_logintoken";
			}
		}

		// Token: 0x0601A119 RID: 106777 RVA: 0x009417F0 File Offset: 0x0093F9F0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CreateLogintokenDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IsSqlAuthentication = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.IsCacheHit = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.IsDbAuth = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.IsPublic = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
