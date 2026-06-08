using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B1A RID: 11034
	internal sealed class BrokerTransmitterDestinationConnect : SqlExtendedEvent
	{
		// Token: 0x17008669 RID: 34409
		// (get) Token: 0x0601A980 RID: 108928 RVA: 0x0094A99A File Offset: 0x00948B9A
		// (set) Token: 0x0601A981 RID: 108929 RVA: 0x0094A9A2 File Offset: 0x00948BA2
		public long DestinationId { get; set; }

		// Token: 0x1700866A RID: 34410
		// (get) Token: 0x0601A982 RID: 108930 RVA: 0x0094A9AB File Offset: 0x00948BAB
		// (set) Token: 0x0601A983 RID: 108931 RVA: 0x0094A9B3 File Offset: 0x00948BB3
		public SqlserverBrokerTransportConnectionStreamStatus TransportStreamStatus { get; set; }

		// Token: 0x1700866B RID: 34411
		// (get) Token: 0x0601A984 RID: 108932 RVA: 0x0094A9BC File Offset: 0x00948BBC
		// (set) Token: 0x0601A985 RID: 108933 RVA: 0x0094A9C4 File Offset: 0x00948BC4
		public Guid ConnectionId { get; set; }

		// Token: 0x1700866C RID: 34412
		// (get) Token: 0x0601A986 RID: 108934 RVA: 0x0094A9CD File Offset: 0x00948BCD
		// (set) Token: 0x0601A987 RID: 108935 RVA: 0x0094A9D5 File Offset: 0x00948BD5
		public string TargetAddress { get; set; }

		// Token: 0x1700866D RID: 34413
		// (get) Token: 0x0601A988 RID: 108936 RVA: 0x0094A9DE File Offset: 0x00948BDE
		// (set) Token: 0x0601A989 RID: 108937 RVA: 0x0094A9E6 File Offset: 0x00948BE6
		public string Error { get; set; }

		// Token: 0x1700866E RID: 34414
		// (get) Token: 0x0601A98A RID: 108938 RVA: 0x0094A9EF File Offset: 0x00948BEF
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmitter_destination_connect";
			}
		}

		// Token: 0x0601A98B RID: 108939 RVA: 0x0094A9F8 File Offset: 0x00948BF8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DestinationId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.TransportStreamStatus = (SqlserverBrokerTransportConnectionStreamStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ConnectionId = Guid.Parse(value);
				return;
			case 3:
				this.TargetAddress = value;
				return;
			case 4:
				this.Error = value;
				return;
			default:
				return;
			}
		}
	}
}
