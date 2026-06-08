using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A77 RID: 10871
	internal sealed class UcsConnectionSendIo : SqlDenaliExtendedEvent
	{
		// Token: 0x170083AE RID: 33710
		// (get) Token: 0x0601A3A6 RID: 107430 RVA: 0x009443BA File Offset: 0x009425BA
		// (set) Token: 0x0601A3A7 RID: 107431 RVA: 0x009443C2 File Offset: 0x009425C2
		public UcsConnectionSendOperation Operation { get; set; }

		// Token: 0x170083AF RID: 33711
		// (get) Token: 0x0601A3A8 RID: 107432 RVA: 0x009443CB File Offset: 0x009425CB
		// (set) Token: 0x0601A3A9 RID: 107433 RVA: 0x009443D3 File Offset: 0x009425D3
		public string BoxcarAddress { get; set; }

		// Token: 0x170083B0 RID: 33712
		// (get) Token: 0x0601A3AA RID: 107434 RVA: 0x009443DC File Offset: 0x009425DC
		// (set) Token: 0x0601A3AB RID: 107435 RVA: 0x009443E4 File Offset: 0x009425E4
		public uint BytesSent { get; set; }

		// Token: 0x170083B1 RID: 33713
		// (get) Token: 0x0601A3AC RID: 107436 RVA: 0x009443ED File Offset: 0x009425ED
		// (set) Token: 0x0601A3AD RID: 107437 RVA: 0x009443F5 File Offset: 0x009425F5
		public int MessageCount { get; set; }

		// Token: 0x170083B2 RID: 33714
		// (get) Token: 0x0601A3AE RID: 107438 RVA: 0x009443FE File Offset: 0x009425FE
		// (set) Token: 0x0601A3AF RID: 107439 RVA: 0x00944406 File Offset: 0x00942606
		public bool ZeroCopy { get; set; }

		// Token: 0x170083B3 RID: 33715
		// (get) Token: 0x0601A3B0 RID: 107440 RVA: 0x0094440F File Offset: 0x0094260F
		// (set) Token: 0x0601A3B1 RID: 107441 RVA: 0x00944417 File Offset: 0x00942617
		public uint ErrorCode { get; set; }

		// Token: 0x170083B4 RID: 33716
		// (get) Token: 0x0601A3B2 RID: 107442 RVA: 0x00944420 File Offset: 0x00942620
		// (set) Token: 0x0601A3B3 RID: 107443 RVA: 0x00944428 File Offset: 0x00942628
		public UcsEndpointType EndpointType { get; set; }

		// Token: 0x170083B5 RID: 33717
		// (get) Token: 0x0601A3B4 RID: 107444 RVA: 0x00944431 File Offset: 0x00942631
		// (set) Token: 0x0601A3B5 RID: 107445 RVA: 0x00944439 File Offset: 0x00942639
		public Guid ConnectionId { get; set; }

		// Token: 0x170083B6 RID: 33718
		// (get) Token: 0x0601A3B6 RID: 107446 RVA: 0x00944442 File Offset: 0x00942642
		// (set) Token: 0x0601A3B7 RID: 107447 RVA: 0x0094444A File Offset: 0x0094264A
		public string ErrorMessage { get; set; }

		// Token: 0x170083B7 RID: 33719
		// (get) Token: 0x0601A3B8 RID: 107448 RVA: 0x00944453 File Offset: 0x00942653
		// (set) Token: 0x0601A3B9 RID: 107449 RVA: 0x0094445B File Offset: 0x0094265B
		public string Address { get; set; }

		// Token: 0x170083B8 RID: 33720
		// (get) Token: 0x0601A3BA RID: 107450 RVA: 0x00944464 File Offset: 0x00942664
		public override string EventName
		{
			get
			{
				return "ucs.ucs_connection_send_io";
			}
		}

		// Token: 0x0601A3BB RID: 107451 RVA: 0x0094446C File Offset: 0x0094266C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Operation = (UcsConnectionSendOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.BoxcarAddress = value;
				return;
			case 2:
				this.BytesSent = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.MessageCount = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ZeroCopy = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.ErrorCode = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.ConnectionId = Guid.Parse(value);
				return;
			case 8:
				this.ErrorMessage = value;
				return;
			case 9:
				this.Address = value;
				return;
			default:
				return;
			}
		}
	}
}
