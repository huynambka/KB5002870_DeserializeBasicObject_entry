using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A75 RID: 10869
	internal sealed class UcsConnectionRecvIo : SqlDenaliExtendedEvent
	{
		// Token: 0x17008398 RID: 33688
		// (get) Token: 0x0601A378 RID: 107384 RVA: 0x00944096 File Offset: 0x00942296
		// (set) Token: 0x0601A379 RID: 107385 RVA: 0x0094409E File Offset: 0x0094229E
		public UcsConnectionRecvOperation Operation { get; set; }

		// Token: 0x17008399 RID: 33689
		// (get) Token: 0x0601A37A RID: 107386 RVA: 0x009440A7 File Offset: 0x009422A7
		// (set) Token: 0x0601A37B RID: 107387 RVA: 0x009440AF File Offset: 0x009422AF
		public string ControlBlockAddress { get; set; }

		// Token: 0x1700839A RID: 33690
		// (get) Token: 0x0601A37C RID: 107388 RVA: 0x009440B8 File Offset: 0x009422B8
		// (set) Token: 0x0601A37D RID: 107389 RVA: 0x009440C0 File Offset: 0x009422C0
		public UcsEndpointType EndpointType { get; set; }

		// Token: 0x1700839B RID: 33691
		// (get) Token: 0x0601A37E RID: 107390 RVA: 0x009440C9 File Offset: 0x009422C9
		// (set) Token: 0x0601A37F RID: 107391 RVA: 0x009440D1 File Offset: 0x009422D1
		public uint ReceivesPosted { get; set; }

		// Token: 0x1700839C RID: 33692
		// (get) Token: 0x0601A380 RID: 107392 RVA: 0x009440DA File Offset: 0x009422DA
		// (set) Token: 0x0601A381 RID: 107393 RVA: 0x009440E2 File Offset: 0x009422E2
		public uint BytesReceived { get; set; }

		// Token: 0x1700839D RID: 33693
		// (get) Token: 0x0601A382 RID: 107394 RVA: 0x009440EB File Offset: 0x009422EB
		// (set) Token: 0x0601A383 RID: 107395 RVA: 0x009440F3 File Offset: 0x009422F3
		public uint BytesRemaining { get; set; }

		// Token: 0x1700839E RID: 33694
		// (get) Token: 0x0601A384 RID: 107396 RVA: 0x009440FC File Offset: 0x009422FC
		// (set) Token: 0x0601A385 RID: 107397 RVA: 0x00944104 File Offset: 0x00942304
		public uint ErrorCode { get; set; }

		// Token: 0x1700839F RID: 33695
		// (get) Token: 0x0601A386 RID: 107398 RVA: 0x0094410D File Offset: 0x0094230D
		// (set) Token: 0x0601A387 RID: 107399 RVA: 0x00944115 File Offset: 0x00942315
		public Guid ConnectionId { get; set; }

		// Token: 0x170083A0 RID: 33696
		// (get) Token: 0x0601A388 RID: 107400 RVA: 0x0094411E File Offset: 0x0094231E
		// (set) Token: 0x0601A389 RID: 107401 RVA: 0x00944126 File Offset: 0x00942326
		public string ErrorMessage { get; set; }

		// Token: 0x170083A1 RID: 33697
		// (get) Token: 0x0601A38A RID: 107402 RVA: 0x0094412F File Offset: 0x0094232F
		// (set) Token: 0x0601A38B RID: 107403 RVA: 0x00944137 File Offset: 0x00942337
		public string Address { get; set; }

		// Token: 0x170083A2 RID: 33698
		// (get) Token: 0x0601A38C RID: 107404 RVA: 0x00944140 File Offset: 0x00942340
		public override string EventName
		{
			get
			{
				return "ucs.ucs_connection_recv_io";
			}
		}

		// Token: 0x0601A38D RID: 107405 RVA: 0x00944148 File Offset: 0x00942348
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Operation = (UcsConnectionRecvOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ControlBlockAddress = value;
				return;
			case 2:
				this.EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ReceivesPosted = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.BytesReceived = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.BytesRemaining = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.ErrorCode = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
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
