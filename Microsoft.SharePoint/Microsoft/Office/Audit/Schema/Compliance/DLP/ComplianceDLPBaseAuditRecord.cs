using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance.DLP
{
	// Token: 0x020002E0 RID: 736
	[DataContract]
	public abstract class ComplianceDLPBaseAuditRecord : ComplianceBaseAuditRecord
	{
		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x060023CA RID: 9162 RVA: 0x001E8995 File Offset: 0x001E6B95
		// (set) Token: 0x060023CB RID: 9163 RVA: 0x001E899D File Offset: 0x001E6B9D
		[DataMember(EmitDefaultValue = false)]
		public bool? SensitiveInfoDetectionIsIncluded { get; set; }

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x060023CC RID: 9164 RVA: 0x001E89A6 File Offset: 0x001E6BA6
		// (set) Token: 0x060023CD RID: 9165 RVA: 0x001E89AE File Offset: 0x001E6BAE
		[DataMember(EmitDefaultValue = false)]
		public List<PolicyMatchInfo> PolicyDetails { get; set; }

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x060023CE RID: 9166 RVA: 0x001E89B7 File Offset: 0x001E6BB7
		// (set) Token: 0x060023CF RID: 9167 RVA: 0x001E89BF File Offset: 0x001E6BBF
		[DataMember(EmitDefaultValue = false)]
		public ExceptionInfo ExceptionInfo { get; set; }

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x060023D0 RID: 9168 RVA: 0x001E89C8 File Offset: 0x001E6BC8
		// (set) Token: 0x060023D1 RID: 9169 RVA: 0x001E89D0 File Offset: 0x001E6BD0
		[DataMember(EmitDefaultValue = false)]
		public Guid? IncidentId { get; set; }

		// Token: 0x060023D2 RID: 9170 RVA: 0x001E89D9 File Offset: 0x001E6BD9
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x001E89E1 File Offset: 0x001E6BE1
		public override void Validate()
		{
			base.Validate();
		}
	}
}
