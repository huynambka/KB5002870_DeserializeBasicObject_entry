using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x02000378 RID: 888
	[DataContract]
	public class SharePointListOperationAuditRecord : SharePointBaseAuditRecord
	{
		// Token: 0x06002A64 RID: 10852 RVA: 0x001EC6FB File Offset: 0x001EA8FB
		public SharePointListOperationAuditRecord()
		{
			base.RecordType = AuditLogRecordType.SharePointListOperation;
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x06002A65 RID: 10853 RVA: 0x001EC70B File Offset: 0x001EA90B
		// (set) Token: 0x06002A66 RID: 10854 RVA: 0x001EC713 File Offset: 0x001EA913
		[DataMember(EmitDefaultValue = false, Name = "<ListTitle>")]
		public string ListTitle { get; set; }

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x06002A67 RID: 10855 RVA: 0x001EC71C File Offset: 0x001EA91C
		// (set) Token: 0x06002A68 RID: 10856 RVA: 0x001EC724 File Offset: 0x001EA924
		[DataMember(EmitDefaultValue = false)]
		public string ListBaseType { get; set; }

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x06002A69 RID: 10857 RVA: 0x001EC72D File Offset: 0x001EA92D
		// (set) Token: 0x06002A6A RID: 10858 RVA: 0x001EC735 File Offset: 0x001EA935
		[DataMember(EmitDefaultValue = false)]
		public string ListBaseTemplateType { get; set; }

		// Token: 0x06002A6B RID: 10859 RVA: 0x001EC73E File Offset: 0x001EA93E
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002A6C RID: 10860 RVA: 0x001EC746 File Offset: 0x001EA946
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002A6D RID: 10861 RVA: 0x001EC74E File Offset: 0x001EA94E
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
