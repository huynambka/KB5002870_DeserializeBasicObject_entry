using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B1E RID: 11038
	internal sealed class BrokerTransmitterDestinationProcessSenderProcess : SqlExtendedEvent
	{
		// Token: 0x1700867D RID: 34429
		// (get) Token: 0x0601A9AC RID: 108972 RVA: 0x0094AC69 File Offset: 0x00948E69
		// (set) Token: 0x0601A9AD RID: 108973 RVA: 0x0094AC71 File Offset: 0x00948E71
		public long DestinationId { get; set; }

		// Token: 0x1700867E RID: 34430
		// (get) Token: 0x0601A9AE RID: 108974 RVA: 0x0094AC7A File Offset: 0x00948E7A
		// (set) Token: 0x0601A9AF RID: 108975 RVA: 0x0094AC82 File Offset: 0x00948E82
		public bool Processed { get; set; }

		// Token: 0x1700867F RID: 34431
		// (get) Token: 0x0601A9B0 RID: 108976 RVA: 0x0094AC8B File Offset: 0x00948E8B
		// (set) Token: 0x0601A9B1 RID: 108977 RVA: 0x0094AC93 File Offset: 0x00948E93
		public long SenderAddress { get; set; }

		// Token: 0x17008680 RID: 34432
		// (get) Token: 0x0601A9B2 RID: 108978 RVA: 0x0094AC9C File Offset: 0x00948E9C
		// (set) Token: 0x0601A9B3 RID: 108979 RVA: 0x0094ACA4 File Offset: 0x00948EA4
		public string TargetAddress { get; set; }

		// Token: 0x17008681 RID: 34433
		// (get) Token: 0x0601A9B4 RID: 108980 RVA: 0x0094ACAD File Offset: 0x00948EAD
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_destination_process_sender_process";
			}
		}

		// Token: 0x0601A9B5 RID: 108981 RVA: 0x0094ACB4 File Offset: 0x00948EB4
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
				this.SenderAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TargetAddress = value;
				return;
			default:
				return;
			}
		}
	}
}
