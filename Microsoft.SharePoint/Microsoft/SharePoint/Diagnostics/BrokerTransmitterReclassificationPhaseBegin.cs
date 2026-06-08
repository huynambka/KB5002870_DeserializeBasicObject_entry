using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B25 RID: 11045
	internal sealed class BrokerTransmitterReclassificationPhaseBegin : SqlExtendedEvent
	{
		// Token: 0x170086A0 RID: 34464
		// (get) Token: 0x0601A9F9 RID: 109049 RVA: 0x0094B168 File Offset: 0x00949368
		// (set) Token: 0x0601A9FA RID: 109050 RVA: 0x0094B170 File Offset: 0x00949370
		public SqlserverBrokerTransmitterReclassificationPhase Phase { get; set; }

		// Token: 0x170086A1 RID: 34465
		// (get) Token: 0x0601A9FB RID: 109051 RVA: 0x0094B179 File Offset: 0x00949379
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_reclassification_phase_begin";
			}
		}

		// Token: 0x0601A9FC RID: 109052 RVA: 0x0094B180 File Offset: 0x00949380
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Phase = (SqlserverBrokerTransmitterReclassificationPhase)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
