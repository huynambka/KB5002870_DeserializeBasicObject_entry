using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ExchangeMailbox
{
	// Token: 0x020002F6 RID: 758
	[DataContract]
	public class ExchangeMailboxAuditRecord : ExchangeMailboxAuditBaseRecord
	{
		// Token: 0x060024FC RID: 9468 RVA: 0x001E93A4 File Offset: 0x001E75A4
		public ExchangeMailboxAuditRecord()
		{
			base.RecordType = AuditLogRecordType.ExchangeItem;
		}

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x060024FD RID: 9469 RVA: 0x001E93B3 File Offset: 0x001E75B3
		// (set) Token: 0x060024FE RID: 9470 RVA: 0x001E93BB File Offset: 0x001E75BB
		[DataMember(EmitDefaultValue = false)]
		public ExchangeItem Item { get; set; }

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x060024FF RID: 9471 RVA: 0x001E93C4 File Offset: 0x001E75C4
		// (set) Token: 0x06002500 RID: 9472 RVA: 0x001E93CC File Offset: 0x001E75CC
		[DataMember(EmitDefaultValue = false)]
		public List<string> ModifiedProperties { get; set; }

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x06002501 RID: 9473 RVA: 0x001E93D5 File Offset: 0x001E75D5
		// (set) Token: 0x06002502 RID: 9474 RVA: 0x001E93DD File Offset: 0x001E75DD
		[DataMember(EmitDefaultValue = false)]
		public LocalQueueADLookupInfo MbxLoginLocalQueueADLookupInfo { get; set; }

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06002503 RID: 9475 RVA: 0x001E93E6 File Offset: 0x001E75E6
		// (set) Token: 0x06002504 RID: 9476 RVA: 0x001E93EE File Offset: 0x001E75EE
		[DataMember(EmitDefaultValue = false)]
		public string SendAsUserSmtp { get; set; }

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06002505 RID: 9477 RVA: 0x001E93F7 File Offset: 0x001E75F7
		// (set) Token: 0x06002506 RID: 9478 RVA: 0x001E93FF File Offset: 0x001E75FF
		[DataMember(EmitDefaultValue = false)]
		public Guid? SendAsUserMailboxGuid { get; set; }

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06002507 RID: 9479 RVA: 0x001E9408 File Offset: 0x001E7608
		// (set) Token: 0x06002508 RID: 9480 RVA: 0x001E9410 File Offset: 0x001E7610
		[DataMember(EmitDefaultValue = false)]
		public string SendOnBehalfOfUserSmtp { get; set; }

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06002509 RID: 9481 RVA: 0x001E9419 File Offset: 0x001E7619
		// (set) Token: 0x0600250A RID: 9482 RVA: 0x001E9421 File Offset: 0x001E7621
		[DataMember(EmitDefaultValue = false)]
		public Guid? SendOnBehalfOfUserMailboxGuid { get; set; }

		// Token: 0x0600250B RID: 9483 RVA: 0x001E942A File Offset: 0x001E762A
		public override void Initialize()
		{
			base.Initialize();
			if (this.Item != null)
			{
				this.Item.Initialize();
			}
			if (this.MbxLoginLocalQueueADLookupInfo != null)
			{
				this.MbxLoginLocalQueueADLookupInfo.Initialize();
			}
		}

		// Token: 0x0600250C RID: 9484 RVA: 0x001E9458 File Offset: 0x001E7658
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x0600250D RID: 9485 RVA: 0x001E9460 File Offset: 0x001E7660
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x0600250E RID: 9486 RVA: 0x001E9469 File Offset: 0x001E7669
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
