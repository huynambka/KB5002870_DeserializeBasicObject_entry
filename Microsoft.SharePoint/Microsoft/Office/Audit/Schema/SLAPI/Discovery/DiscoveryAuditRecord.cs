using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Discovery
{
	// Token: 0x02000339 RID: 825
	[DataContract]
	public class DiscoveryAuditRecord : AuditRecord
	{
		// Token: 0x0600279C RID: 10140 RVA: 0x001EABF3 File Offset: 0x001E8DF3
		public DiscoveryAuditRecord()
		{
			base.RecordType = AuditLogRecordType.Discovery;
			base.Workload = WorkloadType.SecurityComplianceCenter.ToString();
		}

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x0600279D RID: 10141 RVA: 0x001EAC15 File Offset: 0x001E8E15
		// (set) Token: 0x0600279E RID: 10142 RVA: 0x001EAC1D File Offset: 0x001E8E1D
		[DataMember(EmitDefaultValue = false)]
		public string ObjectType { get; set; }

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x0600279F RID: 10143 RVA: 0x001EAC26 File Offset: 0x001E8E26
		// (set) Token: 0x060027A0 RID: 10144 RVA: 0x001EAC2E File Offset: 0x001E8E2E
		[DataMember(EmitDefaultValue = false)]
		public string Case { get; set; }

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x060027A1 RID: 10145 RVA: 0x001EAC37 File Offset: 0x001E8E37
		// (set) Token: 0x060027A2 RID: 10146 RVA: 0x001EAC3F File Offset: 0x001E8E3F
		[DataMember(EmitDefaultValue = false, Name = "<Query>")]
		public string Query { get; set; }

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x060027A3 RID: 10147 RVA: 0x001EAC48 File Offset: 0x001E8E48
		// (set) Token: 0x060027A4 RID: 10148 RVA: 0x001EAC50 File Offset: 0x001E8E50
		[DataMember(EmitDefaultValue = false, Name = "<ExchangeLocations>")]
		public string ExchangeLocations { get; set; }

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x060027A5 RID: 10149 RVA: 0x001EAC59 File Offset: 0x001E8E59
		// (set) Token: 0x060027A6 RID: 10150 RVA: 0x001EAC61 File Offset: 0x001E8E61
		[DataMember(EmitDefaultValue = false, Name = "<SharepointLocations>")]
		public string SharepointLocations { get; set; }

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x060027A7 RID: 10151 RVA: 0x001EAC6A File Offset: 0x001E8E6A
		// (set) Token: 0x060027A8 RID: 10152 RVA: 0x001EAC72 File Offset: 0x001E8E72
		[DataMember(EmitDefaultValue = false, Name = "<OneDriveLocations>")]
		public string OneDriveLocations { get; set; }

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x060027A9 RID: 10153 RVA: 0x001EAC7B File Offset: 0x001E8E7B
		// (set) Token: 0x060027AA RID: 10154 RVA: 0x001EAC83 File Offset: 0x001E8E83
		[DataMember(EmitDefaultValue = false, Name = "<PublicFolderLocations>")]
		public string PublicFolderLocations { get; set; }

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x060027AB RID: 10155 RVA: 0x001EAC8C File Offset: 0x001E8E8C
		// (set) Token: 0x060027AC RID: 10156 RVA: 0x001EAC94 File Offset: 0x001E8E94
		[DataMember(EmitDefaultValue = false, Name = "<Exclusions>")]
		public List<NameValuePair> Exclusions { get; set; }

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x060027AD RID: 10157 RVA: 0x001EAC9D File Offset: 0x001E8E9D
		// (set) Token: 0x060027AE RID: 10158 RVA: 0x001EACA5 File Offset: 0x001E8EA5
		[DataMember(EmitDefaultValue = false, Name = "<ExtendedProperties>")]
		public List<NameValuePair> ExtendedProperties { get; set; }

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x060027AF RID: 10159 RVA: 0x001EACAE File Offset: 0x001E8EAE
		// (set) Token: 0x060027B0 RID: 10160 RVA: 0x001EACB6 File Offset: 0x001E8EB6
		[DataMember(EmitDefaultValue = false, Name = "<Parameters>")]
		public List<NameValuePair> Parameters { get; set; }

		// Token: 0x060027B1 RID: 10161 RVA: 0x001EACBF File Offset: 0x001E8EBF
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060027B2 RID: 10162 RVA: 0x001EACC7 File Offset: 0x001E8EC7
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060027B3 RID: 10163 RVA: 0x001EACCF File Offset: 0x001E8ECF
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
