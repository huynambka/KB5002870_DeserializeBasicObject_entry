using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.MicrosoftTeams
{
	// Token: 0x0200035C RID: 860
	[DataContract]
	public class MicrosoftTeamsSettingsOperationAuditRecord : MicrosoftTeamsAuditRecord
	{
		// Token: 0x060028B1 RID: 10417 RVA: 0x001EB7D8 File Offset: 0x001E99D8
		public MicrosoftTeamsSettingsOperationAuditRecord()
		{
			base.RecordType = AuditLogRecordType.MicrosoftTeamsSettingsOperation;
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x060028B2 RID: 10418 RVA: 0x001EB7E8 File Offset: 0x001E99E8
		// (set) Token: 0x060028B3 RID: 10419 RVA: 0x001EB7F0 File Offset: 0x001E99F0
		[DataMember(EmitDefaultValue = false)]
		public ModifiedProperty ModifiedProperty { get; set; }

		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x060028B4 RID: 10420 RVA: 0x001EB7F9 File Offset: 0x001E99F9
		// (set) Token: 0x060028B5 RID: 10421 RVA: 0x001EB801 File Offset: 0x001E9A01
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> ExtendedProperties { get; set; }

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x060028B6 RID: 10422 RVA: 0x001EB80A File Offset: 0x001E9A0A
		// (set) Token: 0x060028B7 RID: 10423 RVA: 0x001EB812 File Offset: 0x001E9A12
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string Name { get; set; }

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x060028B8 RID: 10424 RVA: 0x001EB81B File Offset: 0x001E9A1B
		// (set) Token: 0x060028B9 RID: 10425 RVA: 0x001EB823 File Offset: 0x001E9A23
		[DataMember(EmitDefaultValue = false)]
		public string OldValue { get; set; }

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x060028BA RID: 10426 RVA: 0x001EB82C File Offset: 0x001E9A2C
		// (set) Token: 0x060028BB RID: 10427 RVA: 0x001EB834 File Offset: 0x001E9A34
		[DataMember(EmitDefaultValue = false)]
		public string NewValue { get; set; }

		// Token: 0x060028BC RID: 10428 RVA: 0x001EB83D File Offset: 0x001E9A3D
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060028BD RID: 10429 RVA: 0x001EB845 File Offset: 0x001E9A45
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060028BE RID: 10430 RVA: 0x001EB84D File Offset: 0x001E9A4D
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x060028BF RID: 10431 RVA: 0x001EB856 File Offset: 0x001E9A56
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
