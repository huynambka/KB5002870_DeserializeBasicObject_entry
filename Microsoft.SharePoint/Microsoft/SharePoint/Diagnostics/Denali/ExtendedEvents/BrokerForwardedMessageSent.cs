using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002890 RID: 10384
	internal sealed class BrokerForwardedMessageSent : SqlDenaliExtendedEvent
	{
		// Token: 0x17007821 RID: 30753
		// (get) Token: 0x06018AA5 RID: 101029 RVA: 0x00929950 File Offset: 0x00927B50
		// (set) Token: 0x06018AA6 RID: 101030 RVA: 0x00929958 File Offset: 0x00927B58
		public bool IsInitiator { get; set; }

		// Token: 0x17007822 RID: 30754
		// (get) Token: 0x06018AA7 RID: 101031 RVA: 0x00929961 File Offset: 0x00927B61
		// (set) Token: 0x06018AA8 RID: 101032 RVA: 0x00929969 File Offset: 0x00927B69
		public int FragmentNumber { get; set; }

		// Token: 0x17007823 RID: 30755
		// (get) Token: 0x06018AA9 RID: 101033 RVA: 0x00929972 File Offset: 0x00927B72
		// (set) Token: 0x06018AAA RID: 101034 RVA: 0x0092997A File Offset: 0x00927B7A
		public long MessageSequence { get; set; }

		// Token: 0x17007824 RID: 30756
		// (get) Token: 0x06018AAB RID: 101035 RVA: 0x00929983 File Offset: 0x00927B83
		// (set) Token: 0x06018AAC RID: 101036 RVA: 0x0092998B File Offset: 0x00927B8B
		public byte RemainingHopCount { get; set; }

		// Token: 0x17007825 RID: 30757
		// (get) Token: 0x06018AAD RID: 101037 RVA: 0x00929994 File Offset: 0x00927B94
		// (set) Token: 0x06018AAE RID: 101038 RVA: 0x0092999C File Offset: 0x00927B9C
		public uint TimeToLiveSec { get; set; }

		// Token: 0x17007826 RID: 30758
		// (get) Token: 0x06018AAF RID: 101039 RVA: 0x009299A5 File Offset: 0x00927BA5
		// (set) Token: 0x06018AB0 RID: 101040 RVA: 0x009299AD File Offset: 0x00927BAD
		public uint LiveTimeSec { get; set; }

		// Token: 0x17007827 RID: 30759
		// (get) Token: 0x06018AB1 RID: 101041 RVA: 0x009299B6 File Offset: 0x00927BB6
		// (set) Token: 0x06018AB2 RID: 101042 RVA: 0x009299BE File Offset: 0x00927BBE
		public Guid ConversationId { get; set; }

		// Token: 0x17007828 RID: 30760
		// (get) Token: 0x06018AB3 RID: 101043 RVA: 0x009299C7 File Offset: 0x00927BC7
		// (set) Token: 0x06018AB4 RID: 101044 RVA: 0x009299CF File Offset: 0x00927BCF
		public string MessageTypeName { get; set; }

		// Token: 0x17007829 RID: 30761
		// (get) Token: 0x06018AB5 RID: 101045 RVA: 0x009299D8 File Offset: 0x00927BD8
		// (set) Token: 0x06018AB6 RID: 101046 RVA: 0x009299E0 File Offset: 0x00927BE0
		public string FromServiceName { get; set; }

		// Token: 0x1700782A RID: 30762
		// (get) Token: 0x06018AB7 RID: 101047 RVA: 0x009299E9 File Offset: 0x00927BE9
		// (set) Token: 0x06018AB8 RID: 101048 RVA: 0x009299F1 File Offset: 0x00927BF1
		public string FromBrokerName { get; set; }

		// Token: 0x1700782B RID: 30763
		// (get) Token: 0x06018AB9 RID: 101049 RVA: 0x009299FA File Offset: 0x00927BFA
		// (set) Token: 0x06018ABA RID: 101050 RVA: 0x00929A02 File Offset: 0x00927C02
		public string ToServiceName { get; set; }

		// Token: 0x1700782C RID: 30764
		// (get) Token: 0x06018ABB RID: 101051 RVA: 0x00929A0B File Offset: 0x00927C0B
		// (set) Token: 0x06018ABC RID: 101052 RVA: 0x00929A13 File Offset: 0x00927C13
		public string ToBrokerName { get; set; }

		// Token: 0x1700782D RID: 30765
		// (get) Token: 0x06018ABD RID: 101053 RVA: 0x00929A1C File Offset: 0x00927C1C
		// (set) Token: 0x06018ABE RID: 101054 RVA: 0x00929A24 File Offset: 0x00927C24
		public string ServiceContractName { get; set; }

		// Token: 0x1700782E RID: 30766
		// (get) Token: 0x06018ABF RID: 101055 RVA: 0x00929A2D File Offset: 0x00927C2D
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_forwarded_message_sent";
			}
		}

		// Token: 0x06018AC0 RID: 101056 RVA: 0x00929A34 File Offset: 0x00927C34
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FragmentNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.MessageSequence = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.RemainingHopCount = Convert.ToByte(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.TimeToLiveSec = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.LiveTimeSec = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.ConversationId = Guid.Parse(value);
				return;
			case 7:
				this.MessageTypeName = value;
				return;
			case 8:
				this.FromServiceName = value;
				return;
			case 9:
				this.FromBrokerName = value;
				return;
			case 10:
				this.ToServiceName = value;
				return;
			case 11:
				this.ToBrokerName = value;
				return;
			case 12:
				this.ServiceContractName = value;
				return;
			default:
				return;
			}
		}
	}
}
