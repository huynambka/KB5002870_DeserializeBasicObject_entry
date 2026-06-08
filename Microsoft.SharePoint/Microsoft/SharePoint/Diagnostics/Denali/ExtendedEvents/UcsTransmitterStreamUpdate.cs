using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A85 RID: 10885
	internal sealed class UcsTransmitterStreamUpdate : SqlDenaliExtendedEvent
	{
		// Token: 0x17008414 RID: 33812
		// (get) Token: 0x0601A480 RID: 107648 RVA: 0x00945214 File Offset: 0x00943414
		// (set) Token: 0x0601A481 RID: 107649 RVA: 0x0094521C File Offset: 0x0094341C
		public UcsConnectionStreamUpdate StreamUpdate { get; set; }

		// Token: 0x17008415 RID: 33813
		// (get) Token: 0x0601A482 RID: 107650 RVA: 0x00945225 File Offset: 0x00943425
		// (set) Token: 0x0601A483 RID: 107651 RVA: 0x0094522D File Offset: 0x0094342D
		public UcsConnectionStreamStatus StreamStatus { get; set; }

		// Token: 0x17008416 RID: 33814
		// (get) Token: 0x0601A484 RID: 107652 RVA: 0x00945236 File Offset: 0x00943436
		// (set) Token: 0x0601A485 RID: 107653 RVA: 0x0094523E File Offset: 0x0094343E
		public long StatusVersion { get; set; }

		// Token: 0x17008417 RID: 33815
		// (get) Token: 0x0601A486 RID: 107654 RVA: 0x00945247 File Offset: 0x00943447
		// (set) Token: 0x0601A487 RID: 107655 RVA: 0x0094524F File Offset: 0x0094344F
		public int ErrorCode { get; set; }

		// Token: 0x17008418 RID: 33816
		// (get) Token: 0x0601A488 RID: 107656 RVA: 0x00945258 File Offset: 0x00943458
		// (set) Token: 0x0601A489 RID: 107657 RVA: 0x00945260 File Offset: 0x00943460
		public Guid ConnectionId { get; set; }

		// Token: 0x17008419 RID: 33817
		// (get) Token: 0x0601A48A RID: 107658 RVA: 0x00945269 File Offset: 0x00943469
		// (set) Token: 0x0601A48B RID: 107659 RVA: 0x00945271 File Offset: 0x00943471
		public string ErrorMessage { get; set; }

		// Token: 0x1700841A RID: 33818
		// (get) Token: 0x0601A48C RID: 107660 RVA: 0x0094527A File Offset: 0x0094347A
		public override string EventName
		{
			get
			{
				return "ucs.ucs_transmitter_stream_update";
			}
		}

		// Token: 0x0601A48D RID: 107661 RVA: 0x00945284 File Offset: 0x00943484
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.StreamUpdate = (UcsConnectionStreamUpdate)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.StreamStatus = (UcsConnectionStreamStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.StatusVersion = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ErrorCode = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ConnectionId = Guid.Parse(value);
				return;
			case 5:
				this.ErrorMessage = value;
				return;
			default:
				return;
			}
		}
	}
}
