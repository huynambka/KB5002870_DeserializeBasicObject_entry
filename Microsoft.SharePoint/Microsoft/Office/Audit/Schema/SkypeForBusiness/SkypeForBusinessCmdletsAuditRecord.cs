using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SkypeForBusiness
{
	// Token: 0x0200036E RID: 878
	[DataContract]
	public class SkypeForBusinessCmdletsAuditRecord : SkypeForBusinessBaseAuditRecord
	{
		// Token: 0x06002970 RID: 10608 RVA: 0x001EBE5F File Offset: 0x001EA05F
		public SkypeForBusinessCmdletsAuditRecord()
		{
			base.RecordType = AuditLogRecordType.SkypeForBusinessCmdlets;
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06002971 RID: 10609 RVA: 0x001EBE6F File Offset: 0x001EA06F
		// (set) Token: 0x06002972 RID: 10610 RVA: 0x001EBE77 File Offset: 0x001EA077
		[DataMember(EmitDefaultValue = false)]
		public string CmdletVersion { get; set; }

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06002973 RID: 10611 RVA: 0x001EBE80 File Offset: 0x001EA080
		// (set) Token: 0x06002974 RID: 10612 RVA: 0x001EBE88 File Offset: 0x001EA088
		[DataMember(EmitDefaultValue = false)]
		public string ClientApplicationName { get; set; }

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x06002975 RID: 10613 RVA: 0x001EBE91 File Offset: 0x001EA091
		// (set) Token: 0x06002976 RID: 10614 RVA: 0x001EBE99 File Offset: 0x001EA099
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> Parameters { get; set; }

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06002977 RID: 10615 RVA: 0x001EBEA2 File Offset: 0x001EA0A2
		// (set) Token: 0x06002978 RID: 10616 RVA: 0x001EBEAA File Offset: 0x001EA0AA
		[DataMember(EmitDefaultValue = false)]
		public List<ModifiedProperty> ModifiedProperties { get; set; }

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06002979 RID: 10617 RVA: 0x001EBEB3 File Offset: 0x001EA0B3
		// (set) Token: 0x0600297A RID: 10618 RVA: 0x001EBEBB File Offset: 0x001EA0BB
		[DataMember(EmitDefaultValue = false)]
		public string OriginatingServer { get; set; }

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x0600297B RID: 10619 RVA: 0x001EBEC4 File Offset: 0x001EA0C4
		// (set) Token: 0x0600297C RID: 10620 RVA: 0x001EBECC File Offset: 0x001EA0CC
		[DataMember(EmitDefaultValue = false)]
		public bool? ExternalAccess { get; set; }

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x0600297D RID: 10621 RVA: 0x001EBED5 File Offset: 0x001EA0D5
		// (set) Token: 0x0600297E RID: 10622 RVA: 0x001EBEDD File Offset: 0x001EA0DD
		[DataMember(EmitDefaultValue = false)]
		public string ObjectName { get; set; }

		// Token: 0x0600297F RID: 10623 RVA: 0x001EBEE6 File Offset: 0x001EA0E6
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002980 RID: 10624 RVA: 0x001EBEEE File Offset: 0x001EA0EE
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002981 RID: 10625 RVA: 0x001EBEF6 File Offset: 0x001EA0F6
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x06002982 RID: 10626 RVA: 0x001EBEFF File Offset: 0x001EA0FF
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
