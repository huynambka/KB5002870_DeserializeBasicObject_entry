using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.MicrosoftTeams
{
	// Token: 0x02000352 RID: 850
	[DataContract]
	public class MicrosoftTeamsAddOnsAuditRecord : MicrosoftTeamsAuditRecord
	{
		// Token: 0x0600286F RID: 10351 RVA: 0x001EB5D9 File Offset: 0x001E97D9
		public MicrosoftTeamsAddOnsAuditRecord()
		{
			base.RecordType = AuditLogRecordType.MicrosoftTeamsAddOns;
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06002870 RID: 10352 RVA: 0x001EB5E9 File Offset: 0x001E97E9
		// (set) Token: 0x06002871 RID: 10353 RVA: 0x001EB5F1 File Offset: 0x001E97F1
		[DataMember(EmitDefaultValue = false)]
		public AddOnType AddOnType { get; set; }

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06002872 RID: 10354 RVA: 0x001EB5FA File Offset: 0x001E97FA
		// (set) Token: 0x06002873 RID: 10355 RVA: 0x001EB602 File Offset: 0x001E9802
		[DataMember(EmitDefaultValue = false, Name = "<AddOnName>")]
		public string AddOnName { get; set; }

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06002874 RID: 10356 RVA: 0x001EB60B File Offset: 0x001E980B
		// (set) Token: 0x06002875 RID: 10357 RVA: 0x001EB613 File Offset: 0x001E9813
		[DataMember(EmitDefaultValue = false)]
		public string AddOnGuid { get; set; }

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06002876 RID: 10358 RVA: 0x001EB61C File Offset: 0x001E981C
		// (set) Token: 0x06002877 RID: 10359 RVA: 0x001EB624 File Offset: 0x001E9824
		[DataMember(EmitDefaultValue = false)]
		public string TabType { get; set; }

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06002878 RID: 10360 RVA: 0x001EB62D File Offset: 0x001E982D
		// (set) Token: 0x06002879 RID: 10361 RVA: 0x001EB635 File Offset: 0x001E9835
		[DataMember(EmitDefaultValue = false)]
		public string AddOnTypeString { get; set; }

		// Token: 0x0600287A RID: 10362 RVA: 0x001EB63E File Offset: 0x001E983E
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x0600287B RID: 10363 RVA: 0x001EB646 File Offset: 0x001E9846
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x0600287C RID: 10364 RVA: 0x001EB64E File Offset: 0x001E984E
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
