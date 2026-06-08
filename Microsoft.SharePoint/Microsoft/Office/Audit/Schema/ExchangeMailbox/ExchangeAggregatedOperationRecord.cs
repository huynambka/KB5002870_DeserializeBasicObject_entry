using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ExchangeMailbox
{
	// Token: 0x020002F8 RID: 760
	[DataContract]
	public class ExchangeAggregatedOperationRecord : ExchangeMailboxAuditBaseRecord
	{
		// Token: 0x06002526 RID: 9510 RVA: 0x001E9605 File Offset: 0x001E7805
		public ExchangeAggregatedOperationRecord()
		{
			base.RecordType = AuditLogRecordType.ExchangeAggregatedOperation;
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06002527 RID: 9511 RVA: 0x001E9615 File Offset: 0x001E7815
		// (set) Token: 0x06002528 RID: 9512 RVA: 0x001E961D File Offset: 0x001E781D
		[DataMember(EmitDefaultValue = false)]
		public int? OperationCount { get; set; }

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x06002529 RID: 9513 RVA: 0x001E9626 File Offset: 0x001E7826
		// (set) Token: 0x0600252A RID: 9514 RVA: 0x001E962E File Offset: 0x001E782E
		[DataMember(EmitDefaultValue = false)]
		public int? AggregateDurationInSeconds { get; set; }

		// Token: 0x0600252B RID: 9515 RVA: 0x001E9637 File Offset: 0x001E7837
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x0600252C RID: 9516 RVA: 0x001E963F File Offset: 0x001E783F
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x0600252D RID: 9517 RVA: 0x001E9647 File Offset: 0x001E7847
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x0600252E RID: 9518 RVA: 0x001E9650 File Offset: 0x001E7850
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
