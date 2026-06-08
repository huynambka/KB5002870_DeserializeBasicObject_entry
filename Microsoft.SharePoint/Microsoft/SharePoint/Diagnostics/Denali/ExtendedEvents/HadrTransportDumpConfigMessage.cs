using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002965 RID: 10597
	internal sealed class HadrTransportDumpConfigMessage : SqlDenaliExtendedEvent
	{
		// Token: 0x17007CEA RID: 31978
		// (get) Token: 0x0601950C RID: 103692 RVA: 0x0093489D File Offset: 0x00932A9D
		// (set) Token: 0x0601950D RID: 103693 RVA: 0x009348A5 File Offset: 0x00932AA5
		public SqlserverHadrMessageType MessageType { get; set; }

		// Token: 0x17007CEB RID: 31979
		// (get) Token: 0x0601950E RID: 103694 RVA: 0x009348AE File Offset: 0x00932AAE
		// (set) Token: 0x0601950F RID: 103695 RVA: 0x009348B6 File Offset: 0x00932AB6
		public ulong MinVersion { get; set; }

		// Token: 0x17007CEC RID: 31980
		// (get) Token: 0x06019510 RID: 103696 RVA: 0x009348BF File Offset: 0x00932ABF
		// (set) Token: 0x06019511 RID: 103697 RVA: 0x009348C7 File Offset: 0x00932AC7
		public ulong MaxVersion { get; set; }

		// Token: 0x17007CED RID: 31981
		// (get) Token: 0x06019512 RID: 103698 RVA: 0x009348D0 File Offset: 0x00932AD0
		// (set) Token: 0x06019513 RID: 103699 RVA: 0x009348D8 File Offset: 0x00932AD8
		public Guid MessageLogId { get; set; }

		// Token: 0x17007CEE RID: 31982
		// (get) Token: 0x06019514 RID: 103700 RVA: 0x009348E1 File Offset: 0x00932AE1
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_transport_dump_config_message";
			}
		}

		// Token: 0x06019515 RID: 103701 RVA: 0x009348E8 File Offset: 0x00932AE8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.MessageType = (SqlserverHadrMessageType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.MinVersion = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.MaxVersion = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.MessageLogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
