using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B3F RID: 11071
	internal sealed class BrokerTransportFlowControl : SqlExtendedEvent
	{
		// Token: 0x1700871D RID: 34589
		// (get) Token: 0x0601AB0D RID: 109325 RVA: 0x0094C2F0 File Offset: 0x0094A4F0
		// (set) Token: 0x0601AB0E RID: 109326 RVA: 0x0094C2F8 File Offset: 0x0094A4F8
		public bool IsFlowControlled { get; set; }

		// Token: 0x1700871E RID: 34590
		// (get) Token: 0x0601AB0F RID: 109327 RVA: 0x0094C301 File Offset: 0x0094A501
		// (set) Token: 0x0601AB10 RID: 109328 RVA: 0x0094C309 File Offset: 0x0094A509
		public Guid ConnectionId { get; set; }

		// Token: 0x1700871F RID: 34591
		// (get) Token: 0x0601AB11 RID: 109329 RVA: 0x0094C312 File Offset: 0x0094A512
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_flow_control";
			}
		}

		// Token: 0x0601AB12 RID: 109330 RVA: 0x0094C31C File Offset: 0x0094A51C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.IsFlowControlled = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ConnectionId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
