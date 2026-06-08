using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200288E RID: 10382
	internal sealed class BrokerDialogTransmissionQueueEnqueue : SqlDenaliExtendedEvent
	{
		// Token: 0x17007804 RID: 30724
		// (get) Token: 0x06018A69 RID: 100969 RVA: 0x0092956A File Offset: 0x0092776A
		// (set) Token: 0x06018A6A RID: 100970 RVA: 0x00929572 File Offset: 0x00927772
		public ulong MessageSequenceNumber { get; set; }

		// Token: 0x17007805 RID: 30725
		// (get) Token: 0x06018A6B RID: 100971 RVA: 0x0092957B File Offset: 0x0092777B
		// (set) Token: 0x06018A6C RID: 100972 RVA: 0x00929583 File Offset: 0x00927783
		public bool IsInitiator { get; set; }

		// Token: 0x17007806 RID: 30726
		// (get) Token: 0x06018A6D RID: 100973 RVA: 0x0092958C File Offset: 0x0092778C
		// (set) Token: 0x06018A6E RID: 100974 RVA: 0x00929594 File Offset: 0x00927794
		public uint MessageSize { get; set; }

		// Token: 0x17007807 RID: 30727
		// (get) Token: 0x06018A6F RID: 100975 RVA: 0x0092959D File Offset: 0x0092779D
		// (set) Token: 0x06018A70 RID: 100976 RVA: 0x009295A5 File Offset: 0x009277A5
		public ulong MessageReference { get; set; }

		// Token: 0x17007808 RID: 30728
		// (get) Token: 0x06018A71 RID: 100977 RVA: 0x009295AE File Offset: 0x009277AE
		// (set) Token: 0x06018A72 RID: 100978 RVA: 0x009295B6 File Offset: 0x009277B6
		public string FromServiceName { get; set; }

		// Token: 0x17007809 RID: 30729
		// (get) Token: 0x06018A73 RID: 100979 RVA: 0x009295BF File Offset: 0x009277BF
		// (set) Token: 0x06018A74 RID: 100980 RVA: 0x009295C7 File Offset: 0x009277C7
		public string ToServiceName { get; set; }

		// Token: 0x1700780A RID: 30730
		// (get) Token: 0x06018A75 RID: 100981 RVA: 0x009295D0 File Offset: 0x009277D0
		// (set) Token: 0x06018A76 RID: 100982 RVA: 0x009295D8 File Offset: 0x009277D8
		public string FromBrokerInstance { get; set; }

		// Token: 0x1700780B RID: 30731
		// (get) Token: 0x06018A77 RID: 100983 RVA: 0x009295E1 File Offset: 0x009277E1
		// (set) Token: 0x06018A78 RID: 100984 RVA: 0x009295E9 File Offset: 0x009277E9
		public string ToBrokerInstance { get; set; }

		// Token: 0x1700780C RID: 30732
		// (get) Token: 0x06018A79 RID: 100985 RVA: 0x009295F2 File Offset: 0x009277F2
		// (set) Token: 0x06018A7A RID: 100986 RVA: 0x009295FA File Offset: 0x009277FA
		public string MessageType { get; set; }

		// Token: 0x1700780D RID: 30733
		// (get) Token: 0x06018A7B RID: 100987 RVA: 0x00929603 File Offset: 0x00927803
		// (set) Token: 0x06018A7C RID: 100988 RVA: 0x0092960B File Offset: 0x0092780B
		public Guid DialogId { get; set; }

		// Token: 0x1700780E RID: 30734
		// (get) Token: 0x06018A7D RID: 100989 RVA: 0x00929614 File Offset: 0x00927814
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_dialog_transmission_queue_enqueue";
			}
		}

		// Token: 0x06018A7E RID: 100990 RVA: 0x0092961C File Offset: 0x0092781C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.MessageSequenceNumber = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.MessageSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.MessageReference = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.FromServiceName = value;
				return;
			case 5:
				this.ToServiceName = value;
				return;
			case 6:
				this.FromBrokerInstance = value;
				return;
			case 7:
				this.ToBrokerInstance = value;
				return;
			case 8:
				this.MessageType = value;
				return;
			case 9:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
