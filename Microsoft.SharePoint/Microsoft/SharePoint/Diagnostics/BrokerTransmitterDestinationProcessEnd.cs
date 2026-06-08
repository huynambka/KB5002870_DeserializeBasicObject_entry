using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B1D RID: 11037
	internal sealed class BrokerTransmitterDestinationProcessEnd : SqlExtendedEvent
	{
		// Token: 0x17008679 RID: 34425
		// (get) Token: 0x0601A9A3 RID: 108963 RVA: 0x0094ABD7 File Offset: 0x00948DD7
		// (set) Token: 0x0601A9A4 RID: 108964 RVA: 0x0094ABDF File Offset: 0x00948DDF
		public long DestinationId { get; set; }

		// Token: 0x1700867A RID: 34426
		// (get) Token: 0x0601A9A5 RID: 108965 RVA: 0x0094ABE8 File Offset: 0x00948DE8
		// (set) Token: 0x0601A9A6 RID: 108966 RVA: 0x0094ABF0 File Offset: 0x00948DF0
		public bool Processed { get; set; }

		// Token: 0x1700867B RID: 34427
		// (get) Token: 0x0601A9A7 RID: 108967 RVA: 0x0094ABF9 File Offset: 0x00948DF9
		// (set) Token: 0x0601A9A8 RID: 108968 RVA: 0x0094AC01 File Offset: 0x00948E01
		public string TargetAddress { get; set; }

		// Token: 0x1700867C RID: 34428
		// (get) Token: 0x0601A9A9 RID: 108969 RVA: 0x0094AC0A File Offset: 0x00948E0A
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_destination_process_end";
			}
		}

		// Token: 0x0601A9AA RID: 108970 RVA: 0x0094AC14 File Offset: 0x00948E14
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DestinationId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Processed = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TargetAddress = value;
				return;
			default:
				return;
			}
		}
	}
}
