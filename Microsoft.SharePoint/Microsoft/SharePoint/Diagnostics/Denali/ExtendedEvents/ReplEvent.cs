using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A39 RID: 10809
	internal sealed class ReplEvent : SqlDenaliExtendedEvent
	{
		// Token: 0x17008246 RID: 33350
		// (get) Token: 0x0601A098 RID: 106648 RVA: 0x00941009 File Offset: 0x0093F209
		// (set) Token: 0x0601A099 RID: 106649 RVA: 0x00941011 File Offset: 0x0093F211
		public int EventId { get; set; }

		// Token: 0x17008247 RID: 33351
		// (get) Token: 0x0601A09A RID: 106650 RVA: 0x0094101A File Offset: 0x0093F21A
		// (set) Token: 0x0601A09B RID: 106651 RVA: 0x00941022 File Offset: 0x0093F222
		public string UserInfo { get; set; }

		// Token: 0x17008248 RID: 33352
		// (get) Token: 0x0601A09C RID: 106652 RVA: 0x0094102B File Offset: 0x0093F22B
		// (set) Token: 0x0601A09D RID: 106653 RVA: 0x00941033 File Offset: 0x0093F233
		public byte[] UserData { get; set; }

		// Token: 0x17008249 RID: 33353
		// (get) Token: 0x0601A09E RID: 106654 RVA: 0x0094103C File Offset: 0x0093F23C
		public override string EventName
		{
			get
			{
				return "sqlserver.repl_event";
			}
		}

		// Token: 0x0601A09F RID: 106655 RVA: 0x00941044 File Offset: 0x0093F244
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.EventId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.UserInfo = value;
				return;
			case 2:
				this.UserData = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
