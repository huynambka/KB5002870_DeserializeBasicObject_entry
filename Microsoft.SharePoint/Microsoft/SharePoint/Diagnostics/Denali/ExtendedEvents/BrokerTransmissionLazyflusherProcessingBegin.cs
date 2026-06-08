using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200289E RID: 10398
	internal sealed class BrokerTransmissionLazyflusherProcessingBegin : SqlDenaliExtendedEvent
	{
		// Token: 0x1700789D RID: 30877
		// (get) Token: 0x06018BAB RID: 101291 RVA: 0x0092AADE File Offset: 0x00928CDE
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_lazyflusher_processing_begin";
			}
		}

		// Token: 0x06018BAC RID: 101292 RVA: 0x0092AAE5 File Offset: 0x00928CE5
		public override void SetData(int id, string value)
		{
		}
	}
}
