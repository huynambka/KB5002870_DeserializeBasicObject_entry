using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002888 RID: 10376
	internal sealed class BrokerConversation : SqlDenaliExtendedEvent
	{
		// Token: 0x170077DE RID: 30686
		// (get) Token: 0x06018A17 RID: 100887 RVA: 0x0092903D File Offset: 0x0092723D
		// (set) Token: 0x06018A18 RID: 100888 RVA: 0x00929045 File Offset: 0x00927245
		public uint DatabaseId { get; set; }

		// Token: 0x170077DF RID: 30687
		// (get) Token: 0x06018A19 RID: 100889 RVA: 0x0092904E File Offset: 0x0092724E
		// (set) Token: 0x06018A1A RID: 100890 RVA: 0x00929056 File Offset: 0x00927256
		public SqlserverBrokerConversationAction ConversationAction { get; set; }

		// Token: 0x170077E0 RID: 30688
		// (get) Token: 0x06018A1B RID: 100891 RVA: 0x0092905F File Offset: 0x0092725F
		// (set) Token: 0x06018A1C RID: 100892 RVA: 0x00929067 File Offset: 0x00927267
		public bool IsInitiator { get; set; }

		// Token: 0x170077E1 RID: 30689
		// (get) Token: 0x06018A1D RID: 100893 RVA: 0x00929070 File Offset: 0x00927270
		// (set) Token: 0x06018A1E RID: 100894 RVA: 0x00929078 File Offset: 0x00927278
		public SqlserverBrokerDialogState ConversationState { get; set; }

		// Token: 0x170077E2 RID: 30690
		// (get) Token: 0x06018A1F RID: 100895 RVA: 0x00929081 File Offset: 0x00927281
		// (set) Token: 0x06018A20 RID: 100896 RVA: 0x00929089 File Offset: 0x00927289
		public Guid ConversationId { get; set; }

		// Token: 0x170077E3 RID: 30691
		// (get) Token: 0x06018A21 RID: 100897 RVA: 0x00929092 File Offset: 0x00927292
		// (set) Token: 0x06018A22 RID: 100898 RVA: 0x0092909A File Offset: 0x0092729A
		public Guid ConversationHandle { get; set; }

		// Token: 0x170077E4 RID: 30692
		// (get) Token: 0x06018A23 RID: 100899 RVA: 0x009290A3 File Offset: 0x009272A3
		// (set) Token: 0x06018A24 RID: 100900 RVA: 0x009290AB File Offset: 0x009272AB
		public Guid ConversationGroupId { get; set; }

		// Token: 0x170077E5 RID: 30693
		// (get) Token: 0x06018A25 RID: 100901 RVA: 0x009290B4 File Offset: 0x009272B4
		// (set) Token: 0x06018A26 RID: 100902 RVA: 0x009290BC File Offset: 0x009272BC
		public string InitiatorServiceName { get; set; }

		// Token: 0x170077E6 RID: 30694
		// (get) Token: 0x06018A27 RID: 100903 RVA: 0x009290C5 File Offset: 0x009272C5
		// (set) Token: 0x06018A28 RID: 100904 RVA: 0x009290CD File Offset: 0x009272CD
		public string InitiatorBrokerName { get; set; }

		// Token: 0x170077E7 RID: 30695
		// (get) Token: 0x06018A29 RID: 100905 RVA: 0x009290D6 File Offset: 0x009272D6
		// (set) Token: 0x06018A2A RID: 100906 RVA: 0x009290DE File Offset: 0x009272DE
		public string TargetServiceName { get; set; }

		// Token: 0x170077E8 RID: 30696
		// (get) Token: 0x06018A2B RID: 100907 RVA: 0x009290E7 File Offset: 0x009272E7
		// (set) Token: 0x06018A2C RID: 100908 RVA: 0x009290EF File Offset: 0x009272EF
		public string TargetBrokerName { get; set; }

		// Token: 0x170077E9 RID: 30697
		// (get) Token: 0x06018A2D RID: 100909 RVA: 0x009290F8 File Offset: 0x009272F8
		// (set) Token: 0x06018A2E RID: 100910 RVA: 0x00929100 File Offset: 0x00927300
		public string ServiceContractName { get; set; }

		// Token: 0x170077EA RID: 30698
		// (get) Token: 0x06018A2F RID: 100911 RVA: 0x00929109 File Offset: 0x00927309
		// (set) Token: 0x06018A30 RID: 100912 RVA: 0x00929111 File Offset: 0x00927311
		public string DatabaseName { get; set; }

		// Token: 0x170077EB RID: 30699
		// (get) Token: 0x06018A31 RID: 100913 RVA: 0x0092911A File Offset: 0x0092731A
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_conversation";
			}
		}

		// Token: 0x06018A32 RID: 100914 RVA: 0x00929124 File Offset: 0x00927324
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ConversationAction = (SqlserverBrokerConversationAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.ConversationState = (SqlserverBrokerDialogState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ConversationId = Guid.Parse(value);
				return;
			case 5:
				this.ConversationHandle = Guid.Parse(value);
				return;
			case 6:
				this.ConversationGroupId = Guid.Parse(value);
				return;
			case 7:
				this.InitiatorServiceName = value;
				return;
			case 8:
				this.InitiatorBrokerName = value;
				return;
			case 9:
				this.TargetServiceName = value;
				return;
			case 10:
				this.TargetBrokerName = value;
				return;
			case 11:
				this.ServiceContractName = value;
				return;
			case 12:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
