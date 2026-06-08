using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A6D RID: 10861
	internal sealed class UserEvent : SqlDenaliExtendedEvent
	{
		// Token: 0x17008375 RID: 33653
		// (get) Token: 0x0601A32A RID: 107306 RVA: 0x00943BAD File Offset: 0x00941DAD
		// (set) Token: 0x0601A32B RID: 107307 RVA: 0x00943BB5 File Offset: 0x00941DB5
		public int EventId { get; set; }

		// Token: 0x17008376 RID: 33654
		// (get) Token: 0x0601A32C RID: 107308 RVA: 0x00943BBE File Offset: 0x00941DBE
		// (set) Token: 0x0601A32D RID: 107309 RVA: 0x00943BC6 File Offset: 0x00941DC6
		public string UserInfo { get; set; }

		// Token: 0x17008377 RID: 33655
		// (get) Token: 0x0601A32E RID: 107310 RVA: 0x00943BCF File Offset: 0x00941DCF
		// (set) Token: 0x0601A32F RID: 107311 RVA: 0x00943BD7 File Offset: 0x00941DD7
		public byte[] UserData { get; set; }

		// Token: 0x17008378 RID: 33656
		// (get) Token: 0x0601A330 RID: 107312 RVA: 0x00943BE0 File Offset: 0x00941DE0
		public override string EventName
		{
			get
			{
				return "sqlserver.user_event";
			}
		}

		// Token: 0x0601A331 RID: 107313 RVA: 0x00943BE8 File Offset: 0x00941DE8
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
