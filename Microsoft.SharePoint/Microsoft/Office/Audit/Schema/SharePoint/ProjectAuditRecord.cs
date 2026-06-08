using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SharePoint
{
	// Token: 0x02000302 RID: 770
	[DataContract]
	public class ProjectAuditRecord : SharePointBaseAuditRecord
	{
		// Token: 0x06002585 RID: 9605 RVA: 0x001E99A1 File Offset: 0x001E7BA1
		public ProjectAuditRecord()
		{
			base.RecordType = AuditLogRecordType.Project;
			base.Workload = WorkloadType.Project.ToString();
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06002586 RID: 9606 RVA: 0x001E99C3 File Offset: 0x001E7BC3
		// (set) Token: 0x06002587 RID: 9607 RVA: 0x001E99CB File Offset: 0x001E7BCB
		[DataMember(EmitDefaultValue = false)]
		public string Entity { get; set; }

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06002588 RID: 9608 RVA: 0x001E99D4 File Offset: 0x001E7BD4
		// (set) Token: 0x06002589 RID: 9609 RVA: 0x001E99DC File Offset: 0x001E7BDC
		[DataMember(EmitDefaultValue = false)]
		public string Action { get; set; }

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x0600258A RID: 9610 RVA: 0x001E99E5 File Offset: 0x001E7BE5
		// (set) Token: 0x0600258B RID: 9611 RVA: 0x001E99ED File Offset: 0x001E7BED
		[DataMember(EmitDefaultValue = false)]
		public Guid? OnBehalfOfResId { get; set; }

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x0600258C RID: 9612 RVA: 0x001E99F6 File Offset: 0x001E7BF6
		// (set) Token: 0x0600258D RID: 9613 RVA: 0x001E99FE File Offset: 0x001E7BFE
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> ExtendedProperties { get; set; }

		// Token: 0x0600258E RID: 9614 RVA: 0x001E9A07 File Offset: 0x001E7C07
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x0600258F RID: 9615 RVA: 0x001E9A0F File Offset: 0x001E7C0F
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002590 RID: 9616 RVA: 0x001E9A17 File Offset: 0x001E7C17
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x06002591 RID: 9617 RVA: 0x001E9A20 File Offset: 0x001E7C20
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
