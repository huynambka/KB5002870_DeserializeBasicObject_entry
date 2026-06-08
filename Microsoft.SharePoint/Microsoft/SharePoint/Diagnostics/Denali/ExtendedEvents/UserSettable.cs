using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A6E RID: 10862
	internal sealed class UserSettable : SqlDenaliExtendedEvent
	{
		// Token: 0x17008379 RID: 33657
		// (get) Token: 0x0601A333 RID: 107315 RVA: 0x00943C38 File Offset: 0x00941E38
		// (set) Token: 0x0601A334 RID: 107316 RVA: 0x00943C40 File Offset: 0x00941E40
		public ulong Count { get; set; }

		// Token: 0x1700837A RID: 33658
		// (get) Token: 0x0601A335 RID: 107317 RVA: 0x00943C49 File Offset: 0x00941E49
		// (set) Token: 0x0601A336 RID: 107318 RVA: 0x00943C51 File Offset: 0x00941E51
		public long Increment { get; set; }

		// Token: 0x1700837B RID: 33659
		// (get) Token: 0x0601A337 RID: 107319 RVA: 0x00943C5A File Offset: 0x00941E5A
		// (set) Token: 0x0601A338 RID: 107320 RVA: 0x00943C62 File Offset: 0x00941E62
		public ulong UserCounter { get; set; }

		// Token: 0x1700837C RID: 33660
		// (get) Token: 0x0601A339 RID: 107321 RVA: 0x00943C6B File Offset: 0x00941E6B
		public override string EventName
		{
			get
			{
				return "sqlserver.user_settable";
			}
		}

		// Token: 0x0601A33A RID: 107322 RVA: 0x00943C74 File Offset: 0x00941E74
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Increment = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.UserCounter = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
