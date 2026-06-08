using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200289F RID: 10399
	internal sealed class BrokerTransmissionLazyflusherProcessingEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x1700789E RID: 30878
		// (get) Token: 0x06018BAE RID: 101294 RVA: 0x0092AAEF File Offset: 0x00928CEF
		// (set) Token: 0x06018BAF RID: 101295 RVA: 0x0092AAF7 File Offset: 0x00928CF7
		public uint ObjectsFlushed { get; set; }

		// Token: 0x1700789F RID: 30879
		// (get) Token: 0x06018BB0 RID: 101296 RVA: 0x0092AB00 File Offset: 0x00928D00
		// (set) Token: 0x06018BB1 RID: 101297 RVA: 0x0092AB08 File Offset: 0x00928D08
		public uint SleepTime { get; set; }

		// Token: 0x170078A0 RID: 30880
		// (get) Token: 0x06018BB2 RID: 101298 RVA: 0x0092AB11 File Offset: 0x00928D11
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_lazyflusher_processing_end";
			}
		}

		// Token: 0x06018BB3 RID: 101299 RVA: 0x0092AB18 File Offset: 0x00928D18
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
