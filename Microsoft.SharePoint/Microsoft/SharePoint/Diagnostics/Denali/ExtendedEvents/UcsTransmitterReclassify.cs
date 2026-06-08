using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A82 RID: 10882
	internal sealed class UcsTransmitterReclassify : SqlDenaliExtendedEvent
	{
		// Token: 0x170083FC RID: 33788
		// (get) Token: 0x0601A44D RID: 107597 RVA: 0x00944EBD File Offset: 0x009430BD
		// (set) Token: 0x0601A44E RID: 107598 RVA: 0x00944EC5 File Offset: 0x009430C5
		public UcsOperationStage Stage { get; set; }

		// Token: 0x170083FD RID: 33789
		// (get) Token: 0x0601A44F RID: 107599 RVA: 0x00944ECE File Offset: 0x009430CE
		// (set) Token: 0x0601A450 RID: 107600 RVA: 0x00944ED6 File Offset: 0x009430D6
		public UcsTransmitterReclassificationPhase Phase { get; set; }

		// Token: 0x170083FE RID: 33790
		// (get) Token: 0x0601A451 RID: 107601 RVA: 0x00944EDF File Offset: 0x009430DF
		public override string EventName
		{
			get
			{
				return "ucs.ucs_transmitter_reclassify";
			}
		}

		// Token: 0x0601A452 RID: 107602 RVA: 0x00944EE8 File Offset: 0x009430E8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Stage = (UcsOperationStage)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Phase = (UcsTransmitterReclassificationPhase)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
