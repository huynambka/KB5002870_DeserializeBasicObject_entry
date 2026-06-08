using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP
{
	// Token: 0x020002AC RID: 684
	[DataContract]
	public abstract class ComplianceDLPBaseAuditRecord : ComplianceBaseAuditRecord
	{
		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x060021FA RID: 8698 RVA: 0x001E1227 File Offset: 0x001DF427
		// (set) Token: 0x060021FB RID: 8699 RVA: 0x001E122F File Offset: 0x001DF42F
		[DataMember(EmitDefaultValue = false)]
		public bool? SensitiveInfoDetectionIsIncluded { get; set; }

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x060021FC RID: 8700 RVA: 0x001E1238 File Offset: 0x001DF438
		// (set) Token: 0x060021FD RID: 8701 RVA: 0x001E1240 File Offset: 0x001DF440
		[DataMember(EmitDefaultValue = false)]
		public List<PolicyMatchInfo> PolicyDetails { get; set; }

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x060021FE RID: 8702 RVA: 0x001E1249 File Offset: 0x001DF449
		// (set) Token: 0x060021FF RID: 8703 RVA: 0x001E1251 File Offset: 0x001DF451
		[DataMember(EmitDefaultValue = false)]
		public ExceptionInfo ExceptionInfo { get; set; }

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06002200 RID: 8704 RVA: 0x001E125A File Offset: 0x001DF45A
		// (set) Token: 0x06002201 RID: 8705 RVA: 0x001E1262 File Offset: 0x001DF462
		[DataMember(EmitDefaultValue = false)]
		public Guid? IncidentId { get; set; }

		// Token: 0x06002202 RID: 8706 RVA: 0x001E126B File Offset: 0x001DF46B
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002203 RID: 8707 RVA: 0x001E1273 File Offset: 0x001DF473
		public override void Validate()
		{
			base.Validate();
		}
	}
}
