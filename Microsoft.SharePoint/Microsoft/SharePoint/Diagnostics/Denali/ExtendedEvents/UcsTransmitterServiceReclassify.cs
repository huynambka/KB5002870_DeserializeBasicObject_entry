using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A83 RID: 10883
	internal sealed class UcsTransmitterServiceReclassify : SqlDenaliExtendedEvent
	{
		// Token: 0x170083FF RID: 33791
		// (get) Token: 0x0601A454 RID: 107604 RVA: 0x00944F31 File Offset: 0x00943131
		// (set) Token: 0x0601A455 RID: 107605 RVA: 0x00944F39 File Offset: 0x00943139
		public int NumSessions { get; set; }

		// Token: 0x17008400 RID: 33792
		// (get) Token: 0x0601A456 RID: 107606 RVA: 0x00944F42 File Offset: 0x00943142
		// (set) Token: 0x0601A457 RID: 107607 RVA: 0x00944F4A File Offset: 0x0094314A
		public ulong ServiceId { get; set; }

		// Token: 0x17008401 RID: 33793
		// (get) Token: 0x0601A458 RID: 107608 RVA: 0x00944F53 File Offset: 0x00943153
		// (set) Token: 0x0601A459 RID: 107609 RVA: 0x00944F5B File Offset: 0x0094315B
		public ulong LocalKey { get; set; }

		// Token: 0x17008402 RID: 33794
		// (get) Token: 0x0601A45A RID: 107610 RVA: 0x00944F64 File Offset: 0x00943164
		// (set) Token: 0x0601A45B RID: 107611 RVA: 0x00944F6C File Offset: 0x0094316C
		public string ServiceAddress { get; set; }

		// Token: 0x17008403 RID: 33795
		// (get) Token: 0x0601A45C RID: 107612 RVA: 0x00944F75 File Offset: 0x00943175
		// (set) Token: 0x0601A45D RID: 107613 RVA: 0x00944F7D File Offset: 0x0094317D
		public UcsEndpointType EndpointType { get; set; }

		// Token: 0x17008404 RID: 33796
		// (get) Token: 0x0601A45E RID: 107614 RVA: 0x00944F86 File Offset: 0x00943186
		// (set) Token: 0x0601A45F RID: 107615 RVA: 0x00944F8E File Offset: 0x0094318E
		public string ServiceName { get; set; }

		// Token: 0x17008405 RID: 33797
		// (get) Token: 0x0601A460 RID: 107616 RVA: 0x00944F97 File Offset: 0x00943197
		// (set) Token: 0x0601A461 RID: 107617 RVA: 0x00944F9F File Offset: 0x0094319F
		public string ServiceInstance { get; set; }

		// Token: 0x17008406 RID: 33798
		// (get) Token: 0x0601A462 RID: 107618 RVA: 0x00944FA8 File Offset: 0x009431A8
		public override string EventName
		{
			get
			{
				return "ucs.ucs_transmitter_service_reclassify";
			}
		}

		// Token: 0x0601A463 RID: 107619 RVA: 0x00944FB0 File Offset: 0x009431B0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.NumSessions = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ServiceId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.LocalKey = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ServiceAddress = value;
				return;
			case 4:
				this.EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.ServiceName = value;
				return;
			case 6:
				this.ServiceInstance = value;
				return;
			default:
				return;
			}
		}
	}
}
