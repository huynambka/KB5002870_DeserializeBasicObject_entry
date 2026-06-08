using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP
{
	// Token: 0x02000324 RID: 804
	[DataContract]
	public abstract class ComplianceDLPClassificationBaseAuditRecord : ComplianceBaseAuditRecord
	{
		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x060026A3 RID: 9891 RVA: 0x001EA368 File Offset: 0x001E8568
		// (set) Token: 0x060026A4 RID: 9892 RVA: 0x001EA370 File Offset: 0x001E8570
		[DataMember(EmitDefaultValue = false)]
		public ClassificationInfo ClassificationInfo { get; set; }

		// Token: 0x060026A5 RID: 9893 RVA: 0x001EA379 File Offset: 0x001E8579
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x001EA381 File Offset: 0x001E8581
		public override void Validate()
		{
			base.Validate();
		}
	}
}
