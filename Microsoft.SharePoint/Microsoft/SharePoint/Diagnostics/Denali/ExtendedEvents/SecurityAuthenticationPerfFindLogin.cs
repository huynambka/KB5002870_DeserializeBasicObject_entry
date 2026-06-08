using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A44 RID: 10820
	internal sealed class SecurityAuthenticationPerfFindLogin : SqlDenaliExtendedEvent
	{
		// Token: 0x17008282 RID: 33410
		// (get) Token: 0x0601A11B RID: 106779 RVA: 0x0094187B File Offset: 0x0093FA7B
		// (set) Token: 0x0601A11C RID: 106780 RVA: 0x00941883 File Offset: 0x0093FA83
		public ulong FindLoginDuration { get; set; }

		// Token: 0x17008283 RID: 33411
		// (get) Token: 0x0601A11D RID: 106781 RVA: 0x0094188C File Offset: 0x0093FA8C
		// (set) Token: 0x0601A11E RID: 106782 RVA: 0x00941894 File Offset: 0x0093FA94
		public bool IsSqlAuthentication { get; set; }

		// Token: 0x17008284 RID: 33412
		// (get) Token: 0x0601A11F RID: 106783 RVA: 0x0094189D File Offset: 0x0093FA9D
		public override string EventName
		{
			get
			{
				return "sqlserver.security_authentication_perf_find_login";
			}
		}

		// Token: 0x0601A120 RID: 106784 RVA: 0x009418A4 File Offset: 0x0093FAA4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.FindLoginDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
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
