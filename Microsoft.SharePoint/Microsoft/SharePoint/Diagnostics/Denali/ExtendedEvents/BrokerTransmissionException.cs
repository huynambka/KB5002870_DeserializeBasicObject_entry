using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200289D RID: 10397
	internal sealed class BrokerTransmissionException : SqlDenaliExtendedEvent
	{
		// Token: 0x17007897 RID: 30871
		// (get) Token: 0x06018B9E RID: 101278 RVA: 0x0092A9FA File Offset: 0x00928BFA
		// (set) Token: 0x06018B9F RID: 101279 RVA: 0x0092AA02 File Offset: 0x00928C02
		public int ErrorNumber { get; set; }

		// Token: 0x17007898 RID: 30872
		// (get) Token: 0x06018BA0 RID: 101280 RVA: 0x0092AA0B File Offset: 0x00928C0B
		// (set) Token: 0x06018BA1 RID: 101281 RVA: 0x0092AA13 File Offset: 0x00928C13
		public int ErrorSeverity { get; set; }

		// Token: 0x17007899 RID: 30873
		// (get) Token: 0x06018BA2 RID: 101282 RVA: 0x0092AA1C File Offset: 0x00928C1C
		// (set) Token: 0x06018BA3 RID: 101283 RVA: 0x0092AA24 File Offset: 0x00928C24
		public int ErrorState { get; set; }

		// Token: 0x1700789A RID: 30874
		// (get) Token: 0x06018BA4 RID: 101284 RVA: 0x0092AA2D File Offset: 0x00928C2D
		// (set) Token: 0x06018BA5 RID: 101285 RVA: 0x0092AA35 File Offset: 0x00928C35
		public bool IsInitiator { get; set; }

		// Token: 0x1700789B RID: 30875
		// (get) Token: 0x06018BA6 RID: 101286 RVA: 0x0092AA3E File Offset: 0x00928C3E
		// (set) Token: 0x06018BA7 RID: 101287 RVA: 0x0092AA46 File Offset: 0x00928C46
		public Guid ConversationId { get; set; }

		// Token: 0x1700789C RID: 30876
		// (get) Token: 0x06018BA8 RID: 101288 RVA: 0x0092AA4F File Offset: 0x00928C4F
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_exception";
			}
		}

		// Token: 0x06018BA9 RID: 101289 RVA: 0x0092AA58 File Offset: 0x00928C58
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ErrorSeverity = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ErrorState = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ConversationId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
