using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B26 RID: 11046
	internal sealed class BrokerTransmitterReclassificationPhaseEnd : SqlExtendedEvent
	{
		// Token: 0x170086A2 RID: 34466
		// (get) Token: 0x0601A9FE RID: 109054 RVA: 0x0094B1AD File Offset: 0x009493AD
		// (set) Token: 0x0601A9FF RID: 109055 RVA: 0x0094B1B5 File Offset: 0x009493B5
		public SqlserverBrokerTransmitterReclassificationPhase Phase { get; set; }

		// Token: 0x170086A3 RID: 34467
		// (get) Token: 0x0601AA00 RID: 109056 RVA: 0x0094B1BE File Offset: 0x009493BE
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_reclassification_phase_end";
			}
		}

		// Token: 0x0601AA01 RID: 109057 RVA: 0x0094B1C8 File Offset: 0x009493C8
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
