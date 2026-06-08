using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SharePoint
{
	// Token: 0x0200031C RID: 796
	[DataContract]
	public class SharePointListOperationAuditRecord : SharePointBaseAuditRecord
	{
		// Token: 0x06002625 RID: 9765 RVA: 0x001E9F95 File Offset: 0x001E8195
		public SharePointListOperationAuditRecord()
		{
			base.RecordType = AuditLogRecordType.SharePointListOperation;
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06002626 RID: 9766 RVA: 0x001E9FA5 File Offset: 0x001E81A5
		// (set) Token: 0x06002627 RID: 9767 RVA: 0x001E9FAD File Offset: 0x001E81AD
		[DataMember(EmitDefaultValue = false)]
		public string ListTitle { get; set; }

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06002628 RID: 9768 RVA: 0x001E9FB6 File Offset: 0x001E81B6
		// (set) Token: 0x06002629 RID: 9769 RVA: 0x001E9FBE File Offset: 0x001E81BE
		[DataMember(EmitDefaultValue = false)]
		public string ListBaseType { get; set; }

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x0600262A RID: 9770 RVA: 0x001E9FC7 File Offset: 0x001E81C7
		// (set) Token: 0x0600262B RID: 9771 RVA: 0x001E9FCF File Offset: 0x001E81CF
		[DataMember(EmitDefaultValue = false)]
		public string ListBaseTemplateType { get; set; }

		// Token: 0x0600262C RID: 9772 RVA: 0x001E9FD8 File Offset: 0x001E81D8
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x0600262D RID: 9773 RVA: 0x001E9FE0 File Offset: 0x001E81E0
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x0600262E RID: 9774 RVA: 0x001E9FE8 File Offset: 0x001E81E8
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x001E9FF1 File Offset: 0x001E81F1
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
