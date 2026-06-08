using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.MicrosoftTeams
{
	// Token: 0x0200034F RID: 847
	[DataContract]
	public class MicrosoftTeamsAddOnsAuditRecord : MicrosoftTeamsAuditRecord
	{
		// Token: 0x0600284C RID: 10316 RVA: 0x001EB3BE File Offset: 0x001E95BE
		public MicrosoftTeamsAddOnsAuditRecord()
		{
			base.RecordType = AuditLogRecordType.MicrosoftTeamsAddOns;
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x0600284D RID: 10317 RVA: 0x001EB3CE File Offset: 0x001E95CE
		// (set) Token: 0x0600284E RID: 10318 RVA: 0x001EB3D6 File Offset: 0x001E95D6
		[DataMember(EmitDefaultValue = false)]
		public AddOnType AddOnType { get; set; }

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x0600284F RID: 10319 RVA: 0x001EB3DF File Offset: 0x001E95DF
		// (set) Token: 0x06002850 RID: 10320 RVA: 0x001EB3E7 File Offset: 0x001E95E7
		[DataMember(EmitDefaultValue = false)]
		public string AddOnName { get; set; }

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06002851 RID: 10321 RVA: 0x001EB3F0 File Offset: 0x001E95F0
		// (set) Token: 0x06002852 RID: 10322 RVA: 0x001EB3F8 File Offset: 0x001E95F8
		[DataMember(EmitDefaultValue = false)]
		public string AddOnGuid { get; set; }

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06002853 RID: 10323 RVA: 0x001EB401 File Offset: 0x001E9601
		// (set) Token: 0x06002854 RID: 10324 RVA: 0x001EB409 File Offset: 0x001E9609
		[DataMember(EmitDefaultValue = false)]
		public string TabType { get; set; }

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06002855 RID: 10325 RVA: 0x001EB412 File Offset: 0x001E9612
		// (set) Token: 0x06002856 RID: 10326 RVA: 0x001EB41A File Offset: 0x001E961A
		[DataMember(EmitDefaultValue = false)]
		public string AddOnTypeString { get; set; }

		// Token: 0x06002857 RID: 10327 RVA: 0x001EB423 File Offset: 0x001E9623
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002858 RID: 10328 RVA: 0x001EB42B File Offset: 0x001E962B
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002859 RID: 10329 RVA: 0x001EB433 File Offset: 0x001E9633
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x0600285A RID: 10330 RVA: 0x001EB43C File Offset: 0x001E963C
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
