using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B1F RID: 11039
	internal sealed class BrokerTransmitterDestinationReference : SqlExtendedEvent
	{
		// Token: 0x17008682 RID: 34434
		// (get) Token: 0x0601A9B7 RID: 108983 RVA: 0x0094AD1F File Offset: 0x00948F1F
		// (set) Token: 0x0601A9B8 RID: 108984 RVA: 0x0094AD27 File Offset: 0x00948F27
		public long DestinationId { get; set; }

		// Token: 0x17008683 RID: 34435
		// (get) Token: 0x0601A9B9 RID: 108985 RVA: 0x0094AD30 File Offset: 0x00948F30
		// (set) Token: 0x0601A9BA RID: 108986 RVA: 0x0094AD38 File Offset: 0x00948F38
		public bool IsSuccessful { get; set; }

		// Token: 0x17008684 RID: 34436
		// (get) Token: 0x0601A9BB RID: 108987 RVA: 0x0094AD41 File Offset: 0x00948F41
		// (set) Token: 0x0601A9BC RID: 108988 RVA: 0x0094AD49 File Offset: 0x00948F49
		public string TargetAddress { get; set; }

		// Token: 0x17008685 RID: 34437
		// (get) Token: 0x0601A9BD RID: 108989 RVA: 0x0094AD52 File Offset: 0x00948F52
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_destination_reference";
			}
		}

		// Token: 0x0601A9BE RID: 108990 RVA: 0x0094AD5C File Offset: 0x00948F5C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DestinationId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IsSuccessful = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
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
