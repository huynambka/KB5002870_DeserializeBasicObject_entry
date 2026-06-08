using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B0C RID: 11020
	internal sealed class BrokerTransmissionLazyflusherProcessingEnd : SqlExtendedEvent
	{
		// Token: 0x1700860B RID: 34315
		// (get) Token: 0x0601A8B6 RID: 108726 RVA: 0x00949B9F File Offset: 0x00947D9F
		// (set) Token: 0x0601A8B7 RID: 108727 RVA: 0x00949BA7 File Offset: 0x00947DA7
		public uint ObjectsFlushed { get; set; }

		// Token: 0x1700860C RID: 34316
		// (get) Token: 0x0601A8B8 RID: 108728 RVA: 0x00949BB0 File Offset: 0x00947DB0
		// (set) Token: 0x0601A8B9 RID: 108729 RVA: 0x00949BB8 File Offset: 0x00947DB8
		public uint SleepTime { get; set; }

		// Token: 0x1700860D RID: 34317
		// (get) Token: 0x0601A8BA RID: 108730 RVA: 0x00949BC1 File Offset: 0x00947DC1
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_lazyflusher_processing_end";
			}
		}

		// Token: 0x0601A8BB RID: 108731 RVA: 0x00949BC8 File Offset: 0x00947DC8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ObjectsFlushed = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.SleepTime = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
