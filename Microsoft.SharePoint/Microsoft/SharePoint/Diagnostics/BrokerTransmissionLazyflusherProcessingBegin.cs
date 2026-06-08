using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B0B RID: 11019
	internal sealed class BrokerTransmissionLazyflusherProcessingBegin : SqlExtendedEvent
	{
		// Token: 0x1700860A RID: 34314
		// (get) Token: 0x0601A8B3 RID: 108723 RVA: 0x00949B8E File Offset: 0x00947D8E
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_lazyflusher_processing_begin";
			}
		}

		// Token: 0x0601A8B4 RID: 108724 RVA: 0x00949B95 File Offset: 0x00947D95
		public override void SetData(int id, string value)
		{
		}
	}
}
