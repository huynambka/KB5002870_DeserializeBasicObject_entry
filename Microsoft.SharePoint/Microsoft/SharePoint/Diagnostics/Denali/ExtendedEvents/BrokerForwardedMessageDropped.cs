using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200288F RID: 10383
	internal sealed class BrokerForwardedMessageDropped : SqlDenaliExtendedEvent
	{
		// Token: 0x1700780F RID: 30735
		// (get) Token: 0x06018A80 RID: 100992 RVA: 0x009296DE File Offset: 0x009278DE
		// (set) Token: 0x06018A81 RID: 100993 RVA: 0x009296E6 File Offset: 0x009278E6
		public int ErrorNumber { get; set; }

		// Token: 0x17007810 RID: 30736
		// (get) Token: 0x06018A82 RID: 100994 RVA: 0x009296EF File Offset: 0x009278EF
		// (set) Token: 0x06018A83 RID: 100995 RVA: 0x009296F7 File Offset: 0x009278F7
		public int ErrorSeverity { get; set; }

		// Token: 0x17007811 RID: 30737
		// (get) Token: 0x06018A84 RID: 100996 RVA: 0x00929700 File Offset: 0x00927900
		// (set) Token: 0x06018A85 RID: 100997 RVA: 0x00929708 File Offset: 0x00927908
		public int ErrorState { get; set; }

		// Token: 0x17007812 RID: 30738
		// (get) Token: 0x06018A86 RID: 100998 RVA: 0x00929711 File Offset: 0x00927911
		// (set) Token: 0x06018A87 RID: 100999 RVA: 0x00929719 File Offset: 0x00927919
		public bool IsInitiator { get; set; }

		// Token: 0x17007813 RID: 30739
		// (get) Token: 0x06018A88 RID: 101000 RVA: 0x00929722 File Offset: 0x00927922
		// (set) Token: 0x06018A89 RID: 101001 RVA: 0x0092972A File Offset: 0x0092792A
		public long MessageSequence { get; set; }

		// Token: 0x17007814 RID: 30740
		// (get) Token: 0x06018A8A RID: 101002 RVA: 0x00929733 File Offset: 0x00927933
		// (set) Token: 0x06018A8B RID: 101003 RVA: 0x0092973B File Offset: 0x0092793B
		public int FragmentNumber { get; set; }

		// Token: 0x17007815 RID: 30741
		// (get) Token: 0x06018A8C RID: 101004 RVA: 0x00929744 File Offset: 0x00927944
		// (set) Token: 0x06018A8D RID: 101005 RVA: 0x0092974C File Offset: 0x0092794C
		public byte RemainingHopCount { get; set; }

		// Token: 0x17007816 RID: 30742
		// (get) Token: 0x06018A8E RID: 101006 RVA: 0x00929755 File Offset: 0x00927955
		// (set) Token: 0x06018A8F RID: 101007 RVA: 0x0092975D File Offset: 0x0092795D
		public uint TimeToLiveSec { get; set; }

		// Token: 0x17007817 RID: 30743
		// (get) Token: 0x06018A90 RID: 101008 RVA: 0x00929766 File Offset: 0x00927966
		// (set) Token: 0x06018A91 RID: 101009 RVA: 0x0092976E File Offset: 0x0092796E
		public uint LiveTimeSec { get; set; }

		// Token: 0x17007818 RID: 30744
		// (get) Token: 0x06018A92 RID: 101010 RVA: 0x00929777 File Offset: 0x00927977
		// (set) Token: 0x06018A93 RID: 101011 RVA: 0x0092977F File Offset: 0x0092797F
		public Guid ConversationId { get; set; }

		// Token: 0x17007819 RID: 30745
		// (get) Token: 0x06018A94 RID: 101012 RVA: 0x00929788 File Offset: 0x00927988
		// (set) Token: 0x06018A95 RID: 101013 RVA: 0x00929790 File Offset: 0x00927990
		public string DroppedReason { get; set; }

		// Token: 0x1700781A RID: 30746
		// (get) Token: 0x06018A96 RID: 101014 RVA: 0x00929799 File Offset: 0x00927999
		// (set) Token: 0x06018A97 RID: 101015 RVA: 0x009297A1 File Offset: 0x009279A1
		public string FromServiceName { get; set; }

		// Token: 0x1700781B RID: 30747
		// (get) Token: 0x06018A98 RID: 101016 RVA: 0x009297AA File Offset: 0x009279AA
		// (set) Token: 0x06018A99 RID: 101017 RVA: 0x009297B2 File Offset: 0x009279B2
		public string FromBrokerName { get; set; }

		// Token: 0x1700781C RID: 30748
		// (get) Token: 0x06018A9A RID: 101018 RVA: 0x009297BB File Offset: 0x009279BB
		// (set) Token: 0x06018A9B RID: 101019 RVA: 0x009297C3 File Offset: 0x009279C3
		public string ToServiceName { get; set; }

		// Token: 0x1700781D RID: 30749
		// (get) Token: 0x06018A9C RID: 101020 RVA: 0x009297CC File Offset: 0x009279CC
		// (set) Token: 0x06018A9D RID: 101021 RVA: 0x009297D4 File Offset: 0x009279D4
		public string ToBrokerName { get; set; }

		// Token: 0x1700781E RID: 30750
		// (get) Token: 0x06018A9E RID: 101022 RVA: 0x009297DD File Offset: 0x009279DD
		// (set) Token: 0x06018A9F RID: 101023 RVA: 0x009297E5 File Offset: 0x009279E5
		public string MessageTypeName { get; set; }

		// Token: 0x1700781F RID: 30751
		// (get) Token: 0x06018AA0 RID: 101024 RVA: 0x009297EE File Offset: 0x009279EE
		// (set) Token: 0x06018AA1 RID: 101025 RVA: 0x009297F6 File Offset: 0x009279F6
		public string ServiceContractName { get; set; }

		// Token: 0x17007820 RID: 30752
		// (get) Token: 0x06018AA2 RID: 101026 RVA: 0x009297FF File Offset: 0x009279FF
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_forwarded_message_dropped";
			}
		}

		// Token: 0x06018AA3 RID: 101027 RVA: 0x00929808 File Offset: 0x00927A08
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
				this.IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.MessageSequence = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FragmentNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.RemainingHopCount = Convert.ToByte(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.TimeToLiveSec = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.LiveTimeSec = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.ConversationId = Guid.Parse(value);
				return;
			case 10:
				this.DroppedReason = value;
				return;
			case 11:
				this.FromServiceName = value;
				return;
			case 12:
				this.FromBrokerName = value;
				return;
			case 13:
				this.ToServiceName = value;
				return;
			case 14:
				this.ToBrokerName = value;
				return;
			case 15:
				this.MessageTypeName = value;
				return;
			case 16:
				this.ServiceContractName = value;
				return;
			default:
				return;
			}
		}
	}
}
