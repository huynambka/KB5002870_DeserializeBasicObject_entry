using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SharePoint
{
	// Token: 0x02000309 RID: 777
	[DataContract]
	public class SharePointAuditRecord : SharePointBaseAuditRecord
	{
		// Token: 0x060025B7 RID: 9655 RVA: 0x001E9B68 File Offset: 0x001E7D68
		public SharePointAuditRecord()
		{
			base.RecordType = AuditLogRecordType.SharePoint;
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x060025B8 RID: 9656 RVA: 0x001E9B77 File Offset: 0x001E7D77
		// (set) Token: 0x060025B9 RID: 9657 RVA: 0x001E9B7F File Offset: 0x001E7D7F
		[DataMember(EmitDefaultValue = false)]
		public string CustomEvent { get; set; }

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x060025BA RID: 9658 RVA: 0x001E9B88 File Offset: 0x001E7D88
		// (set) Token: 0x060025BB RID: 9659 RVA: 0x001E9B90 File Offset: 0x001E7D90
		[DataMember(EmitDefaultValue = false)]
		public string EventData { get; set; }

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x060025BC RID: 9660 RVA: 0x001E9B99 File Offset: 0x001E7D99
		// (set) Token: 0x060025BD RID: 9661 RVA: 0x001E9BA1 File Offset: 0x001E7DA1
		[DataMember(EmitDefaultValue = false)]
		public List<ModifiedProperty> ModifiedProperties { get; set; }

		// Token: 0x060025BE RID: 9662 RVA: 0x001E9BAA File Offset: 0x001E7DAA
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060025BF RID: 9663 RVA: 0x001E9BB2 File Offset: 0x001E7DB2
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060025C0 RID: 9664 RVA: 0x001E9BBA File Offset: 0x001E7DBA
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x060025C1 RID: 9665 RVA: 0x001E9BC3 File Offset: 0x001E7DC3
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
