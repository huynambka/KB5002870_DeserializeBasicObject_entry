using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029EA RID: 10730
	internal sealed class QnSubscription : SqlDenaliExtendedEvent
	{
		// Token: 0x170080DD RID: 32989
		// (get) Token: 0x06019D77 RID: 105847 RVA: 0x0093DC0B File Offset: 0x0093BE0B
		// (set) Token: 0x06019D78 RID: 105848 RVA: 0x0093DC13 File Offset: 0x0093BE13
		public SqlserverQnSubscriptionActivity Activity { get; set; }

		// Token: 0x170080DE RID: 32990
		// (get) Token: 0x06019D79 RID: 105849 RVA: 0x0093DC1C File Offset: 0x0093BE1C
		// (set) Token: 0x06019D7A RID: 105850 RVA: 0x0093DC24 File Offset: 0x0093BE24
		public string QueryNotificationXmlInformation { get; set; }

		// Token: 0x170080DF RID: 32991
		// (get) Token: 0x06019D7B RID: 105851 RVA: 0x0093DC2D File Offset: 0x0093BE2D
		public override string EventName
		{
			get
			{
				return "sqlserver.qn_subscription";
			}
		}

		// Token: 0x06019D7C RID: 105852 RVA: 0x0093DC34 File Offset: 0x0093BE34
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Activity = (SqlserverQnSubscriptionActivity)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.QueryNotificationXmlInformation = value;
				return;
			default:
				return;
			}
		}
	}
}
