using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A81 RID: 10881
	internal sealed class UcsTransmitterPeriodicWork : SqlDenaliExtendedEvent
	{
		// Token: 0x170083F7 RID: 33783
		// (get) Token: 0x0601A442 RID: 107586 RVA: 0x00944DFB File Offset: 0x00942FFB
		// (set) Token: 0x0601A443 RID: 107587 RVA: 0x00944E03 File Offset: 0x00943003
		public UcsOperationStage Stage { get; set; }

		// Token: 0x170083F8 RID: 33784
		// (get) Token: 0x0601A444 RID: 107588 RVA: 0x00944E0C File Offset: 0x0094300C
		// (set) Token: 0x0601A445 RID: 107589 RVA: 0x00944E14 File Offset: 0x00943014
		public uint NumDestinationsUnsuppressed { get; set; }

		// Token: 0x170083F9 RID: 33785
		// (get) Token: 0x0601A446 RID: 107590 RVA: 0x00944E1D File Offset: 0x0094301D
		// (set) Token: 0x0601A447 RID: 107591 RVA: 0x00944E25 File Offset: 0x00943025
		public uint NumServicesDeleted { get; set; }

		// Token: 0x170083FA RID: 33786
		// (get) Token: 0x0601A448 RID: 107592 RVA: 0x00944E2E File Offset: 0x0094302E
		// (set) Token: 0x0601A449 RID: 107593 RVA: 0x00944E36 File Offset: 0x00943036
		public bool DidReclassify { get; set; }

		// Token: 0x170083FB RID: 33787
		// (get) Token: 0x0601A44A RID: 107594 RVA: 0x00944E3F File Offset: 0x0094303F
		public override string EventName
		{
			get
			{
				return "ucs.ucs_transmitter_periodic_work";
			}
		}

		// Token: 0x0601A44B RID: 107595 RVA: 0x00944E48 File Offset: 0x00943048
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Stage = (UcsOperationStage)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.NumDestinationsUnsuppressed = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.NumServicesDeleted = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.DidReclassify = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
