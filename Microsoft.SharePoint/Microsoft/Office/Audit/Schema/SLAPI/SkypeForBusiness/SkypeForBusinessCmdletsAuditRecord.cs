using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.SkypeForBusiness
{
	// Token: 0x0200036F RID: 879
	[DataContract]
	public class SkypeForBusinessCmdletsAuditRecord : SkypeForBusinessBaseAuditRecord
	{
		// Token: 0x06002983 RID: 10627 RVA: 0x001EBF07 File Offset: 0x001EA107
		public SkypeForBusinessCmdletsAuditRecord()
		{
			base.RecordType = AuditLogRecordType.SkypeForBusinessCmdlets;
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06002984 RID: 10628 RVA: 0x001EBF17 File Offset: 0x001EA117
		// (set) Token: 0x06002985 RID: 10629 RVA: 0x001EBF1F File Offset: 0x001EA11F
		[DataMember(EmitDefaultValue = false)]
		public string CmdletVersion { get; set; }

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06002986 RID: 10630 RVA: 0x001EBF28 File Offset: 0x001EA128
		// (set) Token: 0x06002987 RID: 10631 RVA: 0x001EBF30 File Offset: 0x001EA130
		[DataMember(EmitDefaultValue = false)]
		public string ClientApplicationName { get; set; }

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06002988 RID: 10632 RVA: 0x001EBF39 File Offset: 0x001EA139
		// (set) Token: 0x06002989 RID: 10633 RVA: 0x001EBF41 File Offset: 0x001EA141
		[DataMember(EmitDefaultValue = false, Name = "<Parameters>")]
		public List<NameValuePair> Parameters { get; set; }

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x0600298A RID: 10634 RVA: 0x001EBF4A File Offset: 0x001EA14A
		// (set) Token: 0x0600298B RID: 10635 RVA: 0x001EBF52 File Offset: 0x001EA152
		[DataMember(EmitDefaultValue = false, Name = "<ModifiedProperties>")]
		public List<ModifiedProperty> ModifiedProperties { get; set; }

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x0600298C RID: 10636 RVA: 0x001EBF5B File Offset: 0x001EA15B
		// (set) Token: 0x0600298D RID: 10637 RVA: 0x001EBF63 File Offset: 0x001EA163
		[DataMember(EmitDefaultValue = false)]
		public string OriginatingServer { get; set; }

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x0600298E RID: 10638 RVA: 0x001EBF6C File Offset: 0x001EA16C
		// (set) Token: 0x0600298F RID: 10639 RVA: 0x001EBF74 File Offset: 0x001EA174
		[DataMember(EmitDefaultValue = false)]
		public bool? ExternalAccess { get; set; }

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06002990 RID: 10640 RVA: 0x001EBF7D File Offset: 0x001EA17D
		// (set) Token: 0x06002991 RID: 10641 RVA: 0x001EBF85 File Offset: 0x001EA185
		[DataMember(EmitDefaultValue = false, Name = "<ObjectName>")]
		public string ObjectName { get; set; }

		// Token: 0x06002992 RID: 10642 RVA: 0x001EBF8E File Offset: 0x001EA18E
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x001EBF96 File Offset: 0x001EA196
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002994 RID: 10644 RVA: 0x001EBF9E File Offset: 0x001EA19E
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
