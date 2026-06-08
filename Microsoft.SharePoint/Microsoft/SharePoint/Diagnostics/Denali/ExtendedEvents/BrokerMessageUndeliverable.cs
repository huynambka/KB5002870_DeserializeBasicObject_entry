using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002892 RID: 10386
	internal sealed class BrokerMessageUndeliverable : SqlDenaliExtendedEvent
	{
		// Token: 0x1700783A RID: 30778
		// (get) Token: 0x06018AD9 RID: 101081 RVA: 0x00929CA2 File Offset: 0x00927EA2
		// (set) Token: 0x06018ADA RID: 101082 RVA: 0x00929CAA File Offset: 0x00927EAA
		public int ErrorNumber { get; set; }

		// Token: 0x1700783B RID: 30779
		// (get) Token: 0x06018ADB RID: 101083 RVA: 0x00929CB3 File Offset: 0x00927EB3
		// (set) Token: 0x06018ADC RID: 101084 RVA: 0x00929CBB File Offset: 0x00927EBB
		public int ErrorSeverity { get; set; }

		// Token: 0x1700783C RID: 30780
		// (get) Token: 0x06018ADD RID: 101085 RVA: 0x00929CC4 File Offset: 0x00927EC4
		// (set) Token: 0x06018ADE RID: 101086 RVA: 0x00929CCC File Offset: 0x00927ECC
		public int ErrorState { get; set; }

		// Token: 0x1700783D RID: 30781
		// (get) Token: 0x06018ADF RID: 101087 RVA: 0x00929CD5 File Offset: 0x00927ED5
		// (set) Token: 0x06018AE0 RID: 101088 RVA: 0x00929CDD File Offset: 0x00927EDD
		public int AcknowledgementFragmentNumber { get; set; }

		// Token: 0x1700783E RID: 30782
		// (get) Token: 0x06018AE1 RID: 101089 RVA: 0x00929CE6 File Offset: 0x00927EE6
		// (set) Token: 0x06018AE2 RID: 101090 RVA: 0x00929CEE File Offset: 0x00927EEE
		public int MessageFragmentNumber { get; set; }

		// Token: 0x1700783F RID: 30783
		// (get) Token: 0x06018AE3 RID: 101091 RVA: 0x00929CF7 File Offset: 0x00927EF7
		// (set) Token: 0x06018AE4 RID: 101092 RVA: 0x00929CFF File Offset: 0x00927EFF
		public long AcknowledgementSequenceNumber { get; set; }

		// Token: 0x17007840 RID: 30784
		// (get) Token: 0x06018AE5 RID: 101093 RVA: 0x00929D08 File Offset: 0x00927F08
		// (set) Token: 0x06018AE6 RID: 101094 RVA: 0x00929D10 File Offset: 0x00927F10
		public long MessageSequenceNumber { get; set; }

		// Token: 0x17007841 RID: 30785
		// (get) Token: 0x06018AE7 RID: 101095 RVA: 0x00929D19 File Offset: 0x00927F19
		// (set) Token: 0x06018AE8 RID: 101096 RVA: 0x00929D21 File Offset: 0x00927F21
		public SqlserverBrokerMessageType SequencedMessage { get; set; }

		// Token: 0x17007842 RID: 30786
		// (get) Token: 0x06018AE9 RID: 101097 RVA: 0x00929D2A File Offset: 0x00927F2A
		// (set) Token: 0x06018AEA RID: 101098 RVA: 0x00929D32 File Offset: 0x00927F32
		public bool IsInitiator { get; set; }

		// Token: 0x17007843 RID: 30787
		// (get) Token: 0x06018AEB RID: 101099 RVA: 0x00929D3B File Offset: 0x00927F3B
		// (set) Token: 0x06018AEC RID: 101100 RVA: 0x00929D43 File Offset: 0x00927F43
		public Guid ConversationId { get; set; }

		// Token: 0x17007844 RID: 30788
		// (get) Token: 0x06018AED RID: 101101 RVA: 0x00929D4C File Offset: 0x00927F4C
		// (set) Token: 0x06018AEE RID: 101102 RVA: 0x00929D54 File Offset: 0x00927F54
		public string MessageDropReason { get; set; }

		// Token: 0x17007845 RID: 30789
		// (get) Token: 0x06018AEF RID: 101103 RVA: 0x00929D5D File Offset: 0x00927F5D
		// (set) Token: 0x06018AF0 RID: 101104 RVA: 0x00929D65 File Offset: 0x00927F65
		public string MessageTypeName { get; set; }

		// Token: 0x17007846 RID: 30790
		// (get) Token: 0x06018AF1 RID: 101105 RVA: 0x00929D6E File Offset: 0x00927F6E
		// (set) Token: 0x06018AF2 RID: 101106 RVA: 0x00929D76 File Offset: 0x00927F76
		public string ServiceContractName { get; set; }

		// Token: 0x17007847 RID: 30791
		// (get) Token: 0x06018AF3 RID: 101107 RVA: 0x00929D7F File Offset: 0x00927F7F
		// (set) Token: 0x06018AF4 RID: 101108 RVA: 0x00929D87 File Offset: 0x00927F87
		public string FromServiceName { get; set; }

		// Token: 0x17007848 RID: 30792
		// (get) Token: 0x06018AF5 RID: 101109 RVA: 0x00929D90 File Offset: 0x00927F90
		// (set) Token: 0x06018AF6 RID: 101110 RVA: 0x00929D98 File Offset: 0x00927F98
		public string FromBrokerName { get; set; }

		// Token: 0x17007849 RID: 30793
		// (get) Token: 0x06018AF7 RID: 101111 RVA: 0x00929DA1 File Offset: 0x00927FA1
		// (set) Token: 0x06018AF8 RID: 101112 RVA: 0x00929DA9 File Offset: 0x00927FA9
		public string ToServiceName { get; set; }

		// Token: 0x1700784A RID: 30794
		// (get) Token: 0x06018AF9 RID: 101113 RVA: 0x00929DB2 File Offset: 0x00927FB2
		// (set) Token: 0x06018AFA RID: 101114 RVA: 0x00929DBA File Offset: 0x00927FBA
		public string ToBrokerName { get; set; }

		// Token: 0x1700784B RID: 30795
		// (get) Token: 0x06018AFB RID: 101115 RVA: 0x00929DC3 File Offset: 0x00927FC3
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_message_undeliverable";
			}
		}

		// Token: 0x06018AFC RID: 101116 RVA: 0x00929DCC File Offset: 0x00927FCC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ErrorSeverity = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ErrorState = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.AcknowledgementFragmentNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.MessageFragmentNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.AcknowledgementSequenceNumber = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.MessageSequenceNumber = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.SequencedMessage = (SqlserverBrokerMessageType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.ConversationId = Guid.Parse(value);
				return;
			case 10:
				this.MessageDropReason = value;
				return;
			case 11:
				this.MessageTypeName = value;
				return;
			case 12:
				this.ServiceContractName = value;
				return;
			case 13:
				this.FromServiceName = value;
				return;
			case 14:
				this.FromBrokerName = value;
				return;
			case 15:
				this.ToServiceName = value;
				return;
			case 16:
				this.ToBrokerName = value;
				return;
			default:
				return;
			}
		}
	}
}
