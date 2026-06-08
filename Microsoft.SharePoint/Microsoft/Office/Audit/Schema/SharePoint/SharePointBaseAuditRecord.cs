using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SharePoint
{
	// Token: 0x02000301 RID: 769
	[DataContract]
	public abstract class SharePointBaseAuditRecord : AuditRecord
	{
		// Token: 0x06002566 RID: 9574 RVA: 0x001E985A File Offset: 0x001E7A5A
		protected SharePointBaseAuditRecord()
		{
			base.Workload = WorkloadType.SharePoint.ToString();
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06002567 RID: 9575 RVA: 0x001E9873 File Offset: 0x001E7A73
		// (set) Token: 0x06002568 RID: 9576 RVA: 0x001E987B File Offset: 0x001E7A7B
		[DataMember(EmitDefaultValue = false)]
		public Guid? Site { get; set; }

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06002569 RID: 9577 RVA: 0x001E9884 File Offset: 0x001E7A84
		// (set) Token: 0x0600256A RID: 9578 RVA: 0x001E988C File Offset: 0x001E7A8C
		[DataMember(EmitDefaultValue = false)]
		public string ItemType { get; set; }

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x0600256B RID: 9579 RVA: 0x001E9895 File Offset: 0x001E7A95
		// (set) Token: 0x0600256C RID: 9580 RVA: 0x001E989D File Offset: 0x001E7A9D
		[DataMember(EmitDefaultValue = false)]
		public string EventSource { get; set; }

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x0600256D RID: 9581 RVA: 0x001E98A6 File Offset: 0x001E7AA6
		// (set) Token: 0x0600256E RID: 9582 RVA: 0x001E98AE File Offset: 0x001E7AAE
		[DataMember(EmitDefaultValue = false)]
		public string SourceName { get; set; }

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x0600256F RID: 9583 RVA: 0x001E98B7 File Offset: 0x001E7AB7
		// (set) Token: 0x06002570 RID: 9584 RVA: 0x001E98BF File Offset: 0x001E7ABF
		[DataMember(EmitDefaultValue = false)]
		public string UserAgent { get; set; }

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06002571 RID: 9585 RVA: 0x001E98C8 File Offset: 0x001E7AC8
		// (set) Token: 0x06002572 RID: 9586 RVA: 0x001E98D0 File Offset: 0x001E7AD0
		[DataMember(EmitDefaultValue = false)]
		public string MachineDomainInfo { get; set; }

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06002573 RID: 9587 RVA: 0x001E98D9 File Offset: 0x001E7AD9
		// (set) Token: 0x06002574 RID: 9588 RVA: 0x001E98E1 File Offset: 0x001E7AE1
		[DataMember(EmitDefaultValue = false)]
		public string MachineId { get; set; }

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06002575 RID: 9589 RVA: 0x001E98EA File Offset: 0x001E7AEA
		// (set) Token: 0x06002576 RID: 9590 RVA: 0x001E98F2 File Offset: 0x001E7AF2
		[DataMember(EmitDefaultValue = false)]
		public Guid? WebId { get; set; }

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06002577 RID: 9591 RVA: 0x001E98FB File Offset: 0x001E7AFB
		// (set) Token: 0x06002578 RID: 9592 RVA: 0x001E9903 File Offset: 0x001E7B03
		[DataMember(EmitDefaultValue = false)]
		public Guid? ListItemUniqueId { get; set; }

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06002579 RID: 9593 RVA: 0x001E990C File Offset: 0x001E7B0C
		// (set) Token: 0x0600257A RID: 9594 RVA: 0x001E9914 File Offset: 0x001E7B14
		[DataMember(EmitDefaultValue = false)]
		public bool? CustomUniqueId { get; set; }

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x0600257B RID: 9595 RVA: 0x001E991D File Offset: 0x001E7B1D
		// (set) Token: 0x0600257C RID: 9596 RVA: 0x001E9925 File Offset: 0x001E7B25
		[DataMember(EmitDefaultValue = false)]
		public Guid? ListId { get; set; }

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x0600257D RID: 9597 RVA: 0x001E992E File Offset: 0x001E7B2E
		// (set) Token: 0x0600257E RID: 9598 RVA: 0x001E9936 File Offset: 0x001E7B36
		[DataMember(EmitDefaultValue = false)]
		public Guid? CorrelationId { get; set; }

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x0600257F RID: 9599 RVA: 0x001E993F File Offset: 0x001E7B3F
		// (set) Token: 0x06002580 RID: 9600 RVA: 0x001E9947 File Offset: 0x001E7B47
		[DataMember(EmitDefaultValue = false)]
		public string ApplicationId { get; set; }

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06002581 RID: 9601 RVA: 0x001E9950 File Offset: 0x001E7B50
		// (set) Token: 0x06002582 RID: 9602 RVA: 0x001E9958 File Offset: 0x001E7B58
		[DataMember(EmitDefaultValue = false)]
		public string ApplicationDisplayName { get; set; }

		// Token: 0x06002583 RID: 9603 RVA: 0x001E9961 File Offset: 0x001E7B61
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002584 RID: 9604 RVA: 0x001E996C File Offset: 0x001E7B6C
		public override void Validate()
		{
			base.Validate();
			SharePointAuditOperation sharePointAuditOperation;
			if (!Enum.TryParse<SharePointAuditOperation>(base.Operation, false, out sharePointAuditOperation))
			{
				throw new InvalidAuditOperationException(base.RecordType, base.Operation);
			}
		}
	}
}
