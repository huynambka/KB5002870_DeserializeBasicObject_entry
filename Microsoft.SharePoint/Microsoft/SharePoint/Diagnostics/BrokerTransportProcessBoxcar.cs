using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B42 RID: 11074
	internal sealed class BrokerTransportProcessBoxcar : SqlExtendedEvent
	{
		// Token: 0x17008724 RID: 34596
		// (get) Token: 0x0601AB1E RID: 109342 RVA: 0x0094C3ED File Offset: 0x0094A5ED
		// (set) Token: 0x0601AB1F RID: 109343 RVA: 0x0094C3F5 File Offset: 0x0094A5F5
		public long BoxcarAddress { get; set; }

		// Token: 0x17008725 RID: 34597
		// (get) Token: 0x0601AB20 RID: 109344 RVA: 0x0094C3FE File Offset: 0x0094A5FE
		// (set) Token: 0x0601AB21 RID: 109345 RVA: 0x0094C406 File Offset: 0x0094A606
		public int MessageCount { get; set; }

		// Token: 0x17008726 RID: 34598
		// (get) Token: 0x0601AB22 RID: 109346 RVA: 0x0094C40F File Offset: 0x0094A60F
		// (set) Token: 0x0601AB23 RID: 109347 RVA: 0x0094C417 File Offset: 0x0094A617
		public uint BoxcarSize { get; set; }

		// Token: 0x17008727 RID: 34599
		// (get) Token: 0x0601AB24 RID: 109348 RVA: 0x0094C420 File Offset: 0x0094A620
		// (set) Token: 0x0601AB25 RID: 109349 RVA: 0x0094C428 File Offset: 0x0094A628
		public bool InlineSend { get; set; }

		// Token: 0x17008728 RID: 34600
		// (get) Token: 0x0601AB26 RID: 109350 RVA: 0x0094C431 File Offset: 0x0094A631
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transport_process_boxcar";
			}
		}

		// Token: 0x0601AB27 RID: 109351 RVA: 0x0094C438 File Offset: 0x0094A638
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.BoxcarAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.MessageCount = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.BoxcarSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.InlineSend = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
