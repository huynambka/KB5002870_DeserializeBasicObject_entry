using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A86 RID: 10886
	internal sealed class UcsTransportPeriodicWork : SqlDenaliExtendedEvent
	{
		// Token: 0x1700841B RID: 33819
		// (get) Token: 0x0601A48F RID: 107663 RVA: 0x00945316 File Offset: 0x00943516
		// (set) Token: 0x0601A490 RID: 107664 RVA: 0x0094531E File Offset: 0x0094351E
		public UcsOperationStage Stage { get; set; }

		// Token: 0x1700841C RID: 33820
		// (get) Token: 0x0601A491 RID: 107665 RVA: 0x00945327 File Offset: 0x00943527
		// (set) Token: 0x0601A492 RID: 107666 RVA: 0x0094532F File Offset: 0x0094352F
		public uint NumConnectionsClosed { get; set; }

		// Token: 0x1700841D RID: 33821
		// (get) Token: 0x0601A493 RID: 107667 RVA: 0x00945338 File Offset: 0x00943538
		public override string EventName
		{
			get
			{
				return "ucs.ucs_transport_periodic_work";
			}
		}

		// Token: 0x0601A494 RID: 107668 RVA: 0x00945340 File Offset: 0x00943540
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Stage = (UcsOperationStage)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.NumConnectionsClosed = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
