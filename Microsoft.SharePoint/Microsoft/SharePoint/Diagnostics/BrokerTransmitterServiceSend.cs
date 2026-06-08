using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B2A RID: 11050
	internal sealed class BrokerTransmitterServiceSend : SqlExtendedEvent
	{
		// Token: 0x170086B9 RID: 34489
		// (get) Token: 0x0601AA30 RID: 109104 RVA: 0x0094B4DB File Offset: 0x009496DB
		// (set) Token: 0x0601AA31 RID: 109105 RVA: 0x0094B4E3 File Offset: 0x009496E3
		public ulong ServiceId { get; set; }

		// Token: 0x170086BA RID: 34490
		// (get) Token: 0x0601AA32 RID: 109106 RVA: 0x0094B4EC File Offset: 0x009496EC
		// (set) Token: 0x0601AA33 RID: 109107 RVA: 0x0094B4F4 File Offset: 0x009496F4
		public ulong DestinationId { get; set; }

		// Token: 0x170086BB RID: 34491
		// (get) Token: 0x0601AA34 RID: 109108 RVA: 0x0094B4FD File Offset: 0x009496FD
		// (set) Token: 0x0601AA35 RID: 109109 RVA: 0x0094B505 File Offset: 0x00949705
		public bool InitiatorFlag { get; set; }

		// Token: 0x170086BC RID: 34492
		// (get) Token: 0x0601AA36 RID: 109110 RVA: 0x0094B50E File Offset: 0x0094970E
		// (set) Token: 0x0601AA37 RID: 109111 RVA: 0x0094B516 File Offset: 0x00949716
		public ulong AsbId { get; set; }

		// Token: 0x170086BD RID: 34493
		// (get) Token: 0x0601AA38 RID: 109112 RVA: 0x0094B51F File Offset: 0x0094971F
		// (set) Token: 0x0601AA39 RID: 109113 RVA: 0x0094B527 File Offset: 0x00949727
		public uint DatabaseId { get; set; }

		// Token: 0x170086BE RID: 34494
		// (get) Token: 0x0601AA3A RID: 109114 RVA: 0x0094B530 File Offset: 0x00949730
		// (set) Token: 0x0601AA3B RID: 109115 RVA: 0x0094B538 File Offset: 0x00949738
		public long MessageReferenceAddress { get; set; }

		// Token: 0x170086BF RID: 34495
		// (get) Token: 0x0601AA3C RID: 109116 RVA: 0x0094B541 File Offset: 0x00949741
		// (set) Token: 0x0601AA3D RID: 109117 RVA: 0x0094B549 File Offset: 0x00949749
		public ulong MessageSequenceNumber { get; set; }

		// Token: 0x170086C0 RID: 34496
		// (get) Token: 0x0601AA3E RID: 109118 RVA: 0x0094B552 File Offset: 0x00949752
		// (set) Token: 0x0601AA3F RID: 109119 RVA: 0x0094B55A File Offset: 0x0094975A
		public int MessageFragmentNumber { get; set; }

		// Token: 0x170086C1 RID: 34497
		// (get) Token: 0x0601AA40 RID: 109120 RVA: 0x0094B563 File Offset: 0x00949763
		// (set) Token: 0x0601AA41 RID: 109121 RVA: 0x0094B56B File Offset: 0x0094976B
		public bool IsSequenced { get; set; }

		// Token: 0x170086C2 RID: 34498
		// (get) Token: 0x0601AA42 RID: 109122 RVA: 0x0094B574 File Offset: 0x00949774
		// (set) Token: 0x0601AA43 RID: 109123 RVA: 0x0094B57C File Offset: 0x0094977C
		public Guid DialogId { get; set; }

		// Token: 0x170086C3 RID: 34499
		// (get) Token: 0x0601AA44 RID: 109124 RVA: 0x0094B585 File Offset: 0x00949785
		// (set) Token: 0x0601AA45 RID: 109125 RVA: 0x0094B58D File Offset: 0x0094978D
		public Guid ConnectionId { get; set; }

		// Token: 0x170086C4 RID: 34500
		// (get) Token: 0x0601AA46 RID: 109126 RVA: 0x0094B596 File Offset: 0x00949796
		// (set) Token: 0x0601AA47 RID: 109127 RVA: 0x0094B59E File Offset: 0x0094979E
		public string ToServiceName { get; set; }

		// Token: 0x170086C5 RID: 34501
		// (get) Token: 0x0601AA48 RID: 109128 RVA: 0x0094B5A7 File Offset: 0x009497A7
		// (set) Token: 0x0601AA49 RID: 109129 RVA: 0x0094B5AF File Offset: 0x009497AF
		public string ToBrokerInstance { get; set; }

		// Token: 0x170086C6 RID: 34502
		// (get) Token: 0x0601AA4A RID: 109130 RVA: 0x0094B5B8 File Offset: 0x009497B8
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_service_send";
			}
		}

		// Token: 0x0601AA4B RID: 109131 RVA: 0x0094B5C0 File Offset: 0x009497C0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ServiceId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DestinationId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.InitiatorFlag = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.AsbId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.MessageReferenceAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.MessageSequenceNumber = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.MessageFragmentNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.IsSequenced = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.DialogId = Guid.Parse(value);
				return;
			case 10:
				this.ConnectionId = Guid.Parse(value);
				return;
			case 11:
				this.ToServiceName = value;
				return;
			case 12:
				this.ToBrokerInstance = value;
				return;
			default:
				return;
			}
		}
	}
}
