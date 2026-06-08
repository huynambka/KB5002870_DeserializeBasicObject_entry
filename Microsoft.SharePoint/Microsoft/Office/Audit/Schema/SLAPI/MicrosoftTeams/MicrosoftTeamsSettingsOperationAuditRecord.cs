using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.MicrosoftTeams
{
	// Token: 0x0200035D RID: 861
	[DataContract]
	public class MicrosoftTeamsSettingsOperationAuditRecord : MicrosoftTeamsAuditRecord
	{
		// Token: 0x060028C0 RID: 10432 RVA: 0x001EB85E File Offset: 0x001E9A5E
		public MicrosoftTeamsSettingsOperationAuditRecord()
		{
			base.RecordType = AuditLogRecordType.MicrosoftTeamsSettingsOperation;
		}

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x060028C1 RID: 10433 RVA: 0x001EB86E File Offset: 0x001E9A6E
		// (set) Token: 0x060028C2 RID: 10434 RVA: 0x001EB876 File Offset: 0x001E9A76
		[DataMember(EmitDefaultValue = false)]
		public ModifiedProperty ModifiedProperty { get; set; }

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x060028C3 RID: 10435 RVA: 0x001EB87F File Offset: 0x001E9A7F
		// (set) Token: 0x060028C4 RID: 10436 RVA: 0x001EB887 File Offset: 0x001E9A87
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> ExtendedProperties { get; set; }

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x060028C5 RID: 10437 RVA: 0x001EB890 File Offset: 0x001E9A90
		// (set) Token: 0x060028C6 RID: 10438 RVA: 0x001EB898 File Offset: 0x001E9A98
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string Name { get; set; }

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x060028C7 RID: 10439 RVA: 0x001EB8A1 File Offset: 0x001E9AA1
		// (set) Token: 0x060028C8 RID: 10440 RVA: 0x001EB8A9 File Offset: 0x001E9AA9
		[DataMember(EmitDefaultValue = false, Name = "<OldValue>")]
		public string OldValue { get; set; }

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x060028C9 RID: 10441 RVA: 0x001EB8B2 File Offset: 0x001E9AB2
		// (set) Token: 0x060028CA RID: 10442 RVA: 0x001EB8BA File Offset: 0x001E9ABA
		[DataMember(EmitDefaultValue = false, Name = "<NewValue>")]
		public string NewValue { get; set; }

		// Token: 0x060028CB RID: 10443 RVA: 0x001EB8C3 File Offset: 0x001E9AC3
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060028CC RID: 10444 RVA: 0x001EB8CB File Offset: 0x001E9ACB
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060028CD RID: 10445 RVA: 0x001EB8D3 File Offset: 0x001E9AD3
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
