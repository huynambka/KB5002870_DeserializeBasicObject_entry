using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A74 RID: 10868
	internal sealed class UcsConnectionFlowControl : SqlDenaliExtendedEvent
	{
		// Token: 0x17008391 RID: 33681
		// (get) Token: 0x0601A369 RID: 107369 RVA: 0x00943F94 File Offset: 0x00942194
		// (set) Token: 0x0601A36A RID: 107370 RVA: 0x00943F9C File Offset: 0x0094219C
		public UcsConnectionFlowControlEvent FlowControlEvent { get; set; }

		// Token: 0x17008392 RID: 33682
		// (get) Token: 0x0601A36B RID: 107371 RVA: 0x00943FA5 File Offset: 0x009421A5
		// (set) Token: 0x0601A36C RID: 107372 RVA: 0x00943FAD File Offset: 0x009421AD
		public UcsEndpointType EndpointType { get; set; }

		// Token: 0x17008393 RID: 33683
		// (get) Token: 0x0601A36D RID: 107373 RVA: 0x00943FB6 File Offset: 0x009421B6
		// (set) Token: 0x0601A36E RID: 107374 RVA: 0x00943FBE File Offset: 0x009421BE
		public int PendingSendBoxcars { get; set; }

		// Token: 0x17008394 RID: 33684
		// (get) Token: 0x0601A36F RID: 107375 RVA: 0x00943FC7 File Offset: 0x009421C7
		// (set) Token: 0x0601A370 RID: 107376 RVA: 0x00943FCF File Offset: 0x009421CF
		public int PendingRecvMessages { get; set; }

		// Token: 0x17008395 RID: 33685
		// (get) Token: 0x0601A371 RID: 107377 RVA: 0x00943FD8 File Offset: 0x009421D8
		// (set) Token: 0x0601A372 RID: 107378 RVA: 0x00943FE0 File Offset: 0x009421E0
		public Guid ConnectionId { get; set; }

		// Token: 0x17008396 RID: 33686
		// (get) Token: 0x0601A373 RID: 107379 RVA: 0x00943FE9 File Offset: 0x009421E9
		// (set) Token: 0x0601A374 RID: 107380 RVA: 0x00943FF1 File Offset: 0x009421F1
		public string Address { get; set; }

		// Token: 0x17008397 RID: 33687
		// (get) Token: 0x0601A375 RID: 107381 RVA: 0x00943FFA File Offset: 0x009421FA
		public override string EventName
		{
			get
			{
				return "ucs.ucs_connection_flow_control";
			}
		}

		// Token: 0x0601A376 RID: 107382 RVA: 0x00944004 File Offset: 0x00942204
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.FlowControlEvent = (UcsConnectionFlowControlEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PendingSendBoxcars = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PendingRecvMessages = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ConnectionId = Guid.Parse(value);
				return;
			case 5:
				this.Address = value;
				return;
			default:
				return;
			}
		}
	}
}
