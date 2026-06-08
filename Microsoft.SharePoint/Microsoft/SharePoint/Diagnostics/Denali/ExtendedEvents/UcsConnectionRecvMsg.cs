using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A76 RID: 10870
	internal sealed class UcsConnectionRecvMsg : SqlDenaliExtendedEvent
	{
		// Token: 0x170083A3 RID: 33699
		// (get) Token: 0x0601A38F RID: 107407 RVA: 0x0094421E File Offset: 0x0094241E
		// (set) Token: 0x0601A390 RID: 107408 RVA: 0x00944226 File Offset: 0x00942426
		public UcsConnectionRecvOperation Operation { get; set; }

		// Token: 0x170083A4 RID: 33700
		// (get) Token: 0x0601A391 RID: 107409 RVA: 0x0094422F File Offset: 0x0094242F
		// (set) Token: 0x0601A392 RID: 107410 RVA: 0x00944237 File Offset: 0x00942437
		public int MessageClass { get; set; }

		// Token: 0x170083A5 RID: 33701
		// (get) Token: 0x0601A393 RID: 107411 RVA: 0x00944240 File Offset: 0x00942440
		// (set) Token: 0x0601A394 RID: 107412 RVA: 0x00944248 File Offset: 0x00942448
		public int MessageProtocol { get; set; }

		// Token: 0x170083A6 RID: 33702
		// (get) Token: 0x0601A395 RID: 107413 RVA: 0x00944251 File Offset: 0x00942451
		// (set) Token: 0x0601A396 RID: 107414 RVA: 0x00944259 File Offset: 0x00942459
		public int MessageSize { get; set; }

		// Token: 0x170083A7 RID: 33703
		// (get) Token: 0x0601A397 RID: 107415 RVA: 0x00944262 File Offset: 0x00942462
		// (set) Token: 0x0601A398 RID: 107416 RVA: 0x0094426A File Offset: 0x0094246A
		public int EncryptedOffset { get; set; }

		// Token: 0x170083A8 RID: 33704
		// (get) Token: 0x0601A399 RID: 107417 RVA: 0x00944273 File Offset: 0x00942473
		// (set) Token: 0x0601A39A RID: 107418 RVA: 0x0094427B File Offset: 0x0094247B
		public uint GlobalPendingMessages { get; set; }

		// Token: 0x170083A9 RID: 33705
		// (get) Token: 0x0601A39B RID: 107419 RVA: 0x00944284 File Offset: 0x00942484
		// (set) Token: 0x0601A39C RID: 107420 RVA: 0x0094428C File Offset: 0x0094248C
		public uint ConnectionPendingMessages { get; set; }

		// Token: 0x170083AA RID: 33706
		// (get) Token: 0x0601A39D RID: 107421 RVA: 0x00944295 File Offset: 0x00942495
		// (set) Token: 0x0601A39E RID: 107422 RVA: 0x0094429D File Offset: 0x0094249D
		public UcsEndpointType EndpointType { get; set; }

		// Token: 0x170083AB RID: 33707
		// (get) Token: 0x0601A39F RID: 107423 RVA: 0x009442A6 File Offset: 0x009424A6
		// (set) Token: 0x0601A3A0 RID: 107424 RVA: 0x009442AE File Offset: 0x009424AE
		public Guid ConnectionId { get; set; }

		// Token: 0x170083AC RID: 33708
		// (get) Token: 0x0601A3A1 RID: 107425 RVA: 0x009442B7 File Offset: 0x009424B7
		// (set) Token: 0x0601A3A2 RID: 107426 RVA: 0x009442BF File Offset: 0x009424BF
		public string Address { get; set; }

		// Token: 0x170083AD RID: 33709
		// (get) Token: 0x0601A3A3 RID: 107427 RVA: 0x009442C8 File Offset: 0x009424C8
		public override string EventName
		{
			get
			{
				return "ucs.ucs_connection_recv_msg";
			}
		}

		// Token: 0x0601A3A4 RID: 107428 RVA: 0x009442D0 File Offset: 0x009424D0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Operation = (UcsConnectionRecvOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.MessageClass = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.MessageProtocol = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.MessageSize = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.EncryptedOffset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.GlobalPendingMessages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.ConnectionPendingMessages = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.ConnectionId = Guid.Parse(value);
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
