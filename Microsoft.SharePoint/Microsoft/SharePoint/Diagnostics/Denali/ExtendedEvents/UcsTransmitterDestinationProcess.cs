using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A7F RID: 10879
	internal sealed class UcsTransmitterDestinationProcess : SqlDenaliExtendedEvent
	{
		// Token: 0x170083EC RID: 33772
		// (get) Token: 0x0601A42A RID: 107562 RVA: 0x00944C70 File Offset: 0x00942E70
		// (set) Token: 0x0601A42B RID: 107563 RVA: 0x00944C78 File Offset: 0x00942E78
		public long DestinationId { get; set; }

		// Token: 0x170083ED RID: 33773
		// (get) Token: 0x0601A42C RID: 107564 RVA: 0x00944C81 File Offset: 0x00942E81
		// (set) Token: 0x0601A42D RID: 107565 RVA: 0x00944C89 File Offset: 0x00942E89
		public UcsOperationStage Stage { get; set; }

		// Token: 0x170083EE RID: 33774
		// (get) Token: 0x0601A42E RID: 107566 RVA: 0x00944C92 File Offset: 0x00942E92
		// (set) Token: 0x0601A42F RID: 107567 RVA: 0x00944C9A File Offset: 0x00942E9A
		public int NumMessages { get; set; }

		// Token: 0x170083EF RID: 33775
		// (get) Token: 0x0601A430 RID: 107568 RVA: 0x00944CA3 File Offset: 0x00942EA3
		// (set) Token: 0x0601A431 RID: 107569 RVA: 0x00944CAB File Offset: 0x00942EAB
		public string TargetAddress { get; set; }

		// Token: 0x170083F0 RID: 33776
		// (get) Token: 0x0601A432 RID: 107570 RVA: 0x00944CB4 File Offset: 0x00942EB4
		public override string EventName
		{
			get
			{
				return "ucs.ucs_transmitter_destination_process";
			}
		}

		// Token: 0x0601A433 RID: 107571 RVA: 0x00944CBC File Offset: 0x00942EBC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DestinationId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Stage = (UcsOperationStage)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.NumMessages = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TargetAddress = value;
				return;
			default:
				return;
			}
		}
	}
}
