using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A45 RID: 10821
	internal sealed class SecurityAuthenticationPerfLogin : SqlDenaliExtendedEvent
	{
		// Token: 0x17008285 RID: 33413
		// (get) Token: 0x0601A122 RID: 106786 RVA: 0x009418ED File Offset: 0x0093FAED
		// (set) Token: 0x0601A123 RID: 106787 RVA: 0x009418F5 File Offset: 0x0093FAF5
		public ulong LoginDuration { get; set; }

		// Token: 0x17008286 RID: 33414
		// (get) Token: 0x0601A124 RID: 106788 RVA: 0x009418FE File Offset: 0x0093FAFE
		// (set) Token: 0x0601A125 RID: 106789 RVA: 0x00941906 File Offset: 0x0093FB06
		public bool IsSqlAuthentication { get; set; }

		// Token: 0x17008287 RID: 33415
		// (get) Token: 0x0601A126 RID: 106790 RVA: 0x0094190F File Offset: 0x0093FB0F
		public override string EventName
		{
			get
			{
				return "sqlserver.security_authentication_perf_login";
			}
		}

		// Token: 0x0601A127 RID: 106791 RVA: 0x00941918 File Offset: 0x0093FB18
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.LoginDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IsSqlAuthentication = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
