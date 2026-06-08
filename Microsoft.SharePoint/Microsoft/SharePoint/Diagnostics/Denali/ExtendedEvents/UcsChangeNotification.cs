using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A72 RID: 10866
	internal sealed class UcsChangeNotification : SqlDenaliExtendedEvent
	{
		// Token: 0x17008385 RID: 33669
		// (get) Token: 0x0601A34F RID: 107343 RVA: 0x00943DDF File Offset: 0x00941FDF
		// (set) Token: 0x0601A350 RID: 107344 RVA: 0x00943DE7 File Offset: 0x00941FE7
		public UcsChangeType ChangeType { get; set; }

		// Token: 0x17008386 RID: 33670
		// (get) Token: 0x0601A351 RID: 107345 RVA: 0x00943DF0 File Offset: 0x00941FF0
		// (set) Token: 0x0601A352 RID: 107346 RVA: 0x00943DF8 File Offset: 0x00941FF8
		public UcsEndpointType EndpointType { get; set; }

		// Token: 0x17008387 RID: 33671
		// (get) Token: 0x0601A353 RID: 107347 RVA: 0x00943E01 File Offset: 0x00942001
		public override string EventName
		{
			get
			{
				return "ucs.ucs_change_notification";
			}
		}

		// Token: 0x0601A354 RID: 107348 RVA: 0x00943E08 File Offset: 0x00942008
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ChangeType = (UcsChangeType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
