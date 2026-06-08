using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002896 RID: 10390
	internal sealed class BrokerRemoteMessageAcknowledgement : SqlDenaliExtendedEvent
	{
		// Token: 0x1700785D RID: 30813
		// (get) Token: 0x06018B23 RID: 101155 RVA: 0x0092A159 File Offset: 0x00928359
		// (set) Token: 0x06018B24 RID: 101156 RVA: 0x0092A161 File Offset: 0x00928361
		public SqlserverBrokerAcknowledgementType AcknowledgementType { get; set; }

		// Token: 0x1700785E RID: 30814
		// (get) Token: 0x06018B25 RID: 101157 RVA: 0x0092A16A File Offset: 0x0092836A
		// (set) Token: 0x06018B26 RID: 101158 RVA: 0x0092A172 File Offset: 0x00928372
		public bool IsInitiator { get; set; }

		// Token: 0x1700785F RID: 30815
		// (get) Token: 0x06018B27 RID: 101159 RVA: 0x0092A17B File Offset: 0x0092837B
		// (set) Token: 0x06018B28 RID: 101160 RVA: 0x0092A183 File Offset: 0x00928383
		public int FragmentNumber { get; set; }

		// Token: 0x17007860 RID: 30816
		// (get) Token: 0x06018B29 RID: 101161 RVA: 0x0092A18C File Offset: 0x0092838C
		// (set) Token: 0x06018B2A RID: 101162 RVA: 0x0092A194 File Offset: 0x00928394
		public int AcknowledgementFragmentNumber { get; set; }

		// Token: 0x17007861 RID: 30817
		// (get) Token: 0x06018B2B RID: 101163 RVA: 0x0092A19D File Offset: 0x0092839D
		// (set) Token: 0x06018B2C RID: 101164 RVA: 0x0092A1A5 File Offset: 0x009283A5
		public long MessageSequence { get; set; }

		// Token: 0x17007862 RID: 30818
		// (get) Token: 0x06018B2D RID: 101165 RVA: 0x0092A1AE File Offset: 0x009283AE
		// (set) Token: 0x06018B2E RID: 101166 RVA: 0x0092A1B6 File Offset: 0x009283B6
		public long AcknowlegmentMessageSequence { get; set; }

		// Token: 0x17007863 RID: 30819
		// (get) Token: 0x06018B2F RID: 101167 RVA: 0x0092A1BF File Offset: 0x009283BF
		// (set) Token: 0x06018B30 RID: 101168 RVA: 0x0092A1C7 File Offset: 0x009283C7
		public int Priority { get; set; }

		// Token: 0x17007864 RID: 30820
		// (get) Token: 0x06018B31 RID: 101169 RVA: 0x0092A1D0 File Offset: 0x009283D0
		// (set) Token: 0x06018B32 RID: 101170 RVA: 0x0092A1D8 File Offset: 0x009283D8
		public bool IsHonorBrokerPriority { get; set; }

		// Token: 0x17007865 RID: 30821
		// (get) Token: 0x06018B33 RID: 101171 RVA: 0x0092A1E1 File Offset: 0x009283E1
		// (set) Token: 0x06018B34 RID: 101172 RVA: 0x0092A1E9 File Offset: 0x009283E9
		public Guid ConversationId { get; set; }

		// Token: 0x17007866 RID: 30822
		// (get) Token: 0x06018B35 RID: 101173 RVA: 0x0092A1F2 File Offset: 0x009283F2
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_remote_message_acknowledgement";
			}
		}

		// Token: 0x06018B36 RID: 101174 RVA: 0x0092A1FC File Offset: 0x009283FC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.AcknowledgementType = (SqlserverBrokerAcknowledgementType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.FragmentNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.AcknowledgementFragmentNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.MessageSequence = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.AcknowlegmentMessageSequence = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Priority = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.IsHonorBrokerPriority = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.ConversationId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
