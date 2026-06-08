using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029D0 RID: 10704
	internal sealed class PacketEnqueued : SqlDenaliExtendedEvent
	{
		// Token: 0x17008021 RID: 32801
		// (get) Token: 0x06019BE5 RID: 105445 RVA: 0x0093C067 File Offset: 0x0093A267
		// (set) Token: 0x06019BE6 RID: 105446 RVA: 0x0093C06F File Offset: 0x0093A26F
		public uint SessionId { get; set; }

		// Token: 0x17008022 RID: 32802
		// (get) Token: 0x06019BE7 RID: 105447 RVA: 0x0093C078 File Offset: 0x0093A278
		// (set) Token: 0x06019BE8 RID: 105448 RVA: 0x0093C080 File Offset: 0x0093A280
		public string TaskAddress { get; set; }

		// Token: 0x17008023 RID: 32803
		// (get) Token: 0x06019BE9 RID: 105449 RVA: 0x0093C089 File Offset: 0x0093A289
		// (set) Token: 0x06019BEA RID: 105450 RVA: 0x0093C091 File Offset: 0x0093A291
		public uint Result { get; set; }

		// Token: 0x17008024 RID: 32804
		// (get) Token: 0x06019BEB RID: 105451 RVA: 0x0093C09A File Offset: 0x0093A29A
		// (set) Token: 0x06019BEC RID: 105452 RVA: 0x0093C0A2 File Offset: 0x0093A2A2
		public string SourceIpAddress { get; set; }

		// Token: 0x17008025 RID: 32805
		// (get) Token: 0x06019BED RID: 105453 RVA: 0x0093C0AB File Offset: 0x0093A2AB
		public override string EventName
		{
			get
			{
				return "sqlserver.packet_enqueued";
			}
		}

		// Token: 0x06019BEE RID: 105454 RVA: 0x0093C0B4 File Offset: 0x0093A2B4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SessionId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TaskAddress = value;
				return;
			case 2:
				this.Result = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.SourceIpAddress = value;
				return;
			default:
				return;
			}
		}
	}
}
