using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AEE RID: 10990
	internal sealed class SchedulerOnlineStateChanged : SqlExtendedEvent
	{
		// Token: 0x1700854E RID: 34126
		// (get) Token: 0x0601A71E RID: 108318 RVA: 0x0094805C File Offset: 0x0094625C
		// (set) Token: 0x0601A71F RID: 108319 RVA: 0x00948064 File Offset: 0x00946264
		public uint Id { get; set; }

		// Token: 0x1700854F RID: 34127
		// (get) Token: 0x0601A720 RID: 108320 RVA: 0x0094806D File Offset: 0x0094626D
		// (set) Token: 0x0601A721 RID: 108321 RVA: 0x00948075 File Offset: 0x00946275
		public bool IsOnline { get; set; }

		// Token: 0x17008550 RID: 34128
		// (get) Token: 0x0601A722 RID: 108322 RVA: 0x0094807E File Offset: 0x0094627E
		public override string EventName
		{
			get
			{
				return "sqlos.scheduler_online_state_changed";
			}
		}

		// Token: 0x0601A723 RID: 108323 RVA: 0x00948088 File Offset: 0x00946288
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IsOnline = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
