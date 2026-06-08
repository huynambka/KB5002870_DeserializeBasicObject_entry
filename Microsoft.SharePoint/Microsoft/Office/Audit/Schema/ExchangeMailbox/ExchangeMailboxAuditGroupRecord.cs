using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ExchangeMailbox
{
	// Token: 0x020002F7 RID: 759
	[DataContract]
	public class ExchangeMailboxAuditGroupRecord : ExchangeMailboxAuditBaseRecord
	{
		// Token: 0x0600250F RID: 9487 RVA: 0x001E9471 File Offset: 0x001E7671
		public ExchangeMailboxAuditGroupRecord()
		{
			base.RecordType = AuditLogRecordType.ExchangeItemGroup;
		}

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06002510 RID: 9488 RVA: 0x001E9480 File Offset: 0x001E7680
		// (set) Token: 0x06002511 RID: 9489 RVA: 0x001E9488 File Offset: 0x001E7688
		[DataMember(EmitDefaultValue = false)]
		public ExchangeFolder Folder { get; set; }

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x06002512 RID: 9490 RVA: 0x001E9491 File Offset: 0x001E7691
		// (set) Token: 0x06002513 RID: 9491 RVA: 0x001E9499 File Offset: 0x001E7699
		[DataMember(EmitDefaultValue = false)]
		public bool? CrossMailboxOperation { get; set; }

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x06002514 RID: 9492 RVA: 0x001E94A2 File Offset: 0x001E76A2
		// (set) Token: 0x06002515 RID: 9493 RVA: 0x001E94AA File Offset: 0x001E76AA
		[DataMember(EmitDefaultValue = false)]
		public Guid? DestMailboxId { get; set; }

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06002516 RID: 9494 RVA: 0x001E94B3 File Offset: 0x001E76B3
		// (set) Token: 0x06002517 RID: 9495 RVA: 0x001E94BB File Offset: 0x001E76BB
		[DataMember(EmitDefaultValue = false)]
		public string DestMailboxOwnerUPN { get; set; }

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06002518 RID: 9496 RVA: 0x001E94C4 File Offset: 0x001E76C4
		// (set) Token: 0x06002519 RID: 9497 RVA: 0x001E94CC File Offset: 0x001E76CC
		[DataMember(EmitDefaultValue = false)]
		public string DestMailboxOwnerSid { get; set; }

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x0600251A RID: 9498 RVA: 0x001E94D5 File Offset: 0x001E76D5
		// (set) Token: 0x0600251B RID: 9499 RVA: 0x001E94DD File Offset: 0x001E76DD
		[DataMember(EmitDefaultValue = false)]
		public string DestMailboxOwnerMasterAccountSid { get; set; }

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x0600251C RID: 9500 RVA: 0x001E94E6 File Offset: 0x001E76E6
		// (set) Token: 0x0600251D RID: 9501 RVA: 0x001E94EE File Offset: 0x001E76EE
		[DataMember(EmitDefaultValue = false)]
		public ExchangeFolder DestFolder { get; set; }

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x0600251E RID: 9502 RVA: 0x001E94F7 File Offset: 0x001E76F7
		// (set) Token: 0x0600251F RID: 9503 RVA: 0x001E94FF File Offset: 0x001E76FF
		[DataMember(EmitDefaultValue = false)]
		public List<ExchangeFolder> Folders { get; set; }

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06002520 RID: 9504 RVA: 0x001E9508 File Offset: 0x001E7708
		// (set) Token: 0x06002521 RID: 9505 RVA: 0x001E9510 File Offset: 0x001E7710
		[DataMember(EmitDefaultValue = false)]
		public List<ExchangeItem> AffectedItems { get; set; }

		// Token: 0x06002522 RID: 9506 RVA: 0x001E951C File Offset: 0x001E771C
		public override void Initialize()
		{
			base.Initialize();
			if (this.Folder != null)
			{
				this.Folder.Initialize();
			}
			if (this.DestFolder != null)
			{
				this.DestFolder.Initialize();
			}
			if (this.Folders != null)
			{
				foreach (ExchangeFolder exchangeFolder in this.Folders)
				{
					exchangeFolder.Initialize();
				}
			}
			if (this.AffectedItems != null)
			{
				foreach (ExchangeItem exchangeItem in this.AffectedItems)
				{
					exchangeItem.Initialize();
				}
			}
		}

		// Token: 0x06002523 RID: 9507 RVA: 0x001E95EC File Offset: 0x001E77EC
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002524 RID: 9508 RVA: 0x001E95F4 File Offset: 0x001E77F4
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x06002525 RID: 9509 RVA: 0x001E95FD File Offset: 0x001E77FD
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
