using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Compliance
{
	// Token: 0x020002DF RID: 735
	[DataContract]
	public abstract class ComplianceBaseAuditRecord : AuditRecord
	{
		// Token: 0x060023C7 RID: 9159 RVA: 0x001E897D File Offset: 0x001E6B7D
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060023C8 RID: 9160 RVA: 0x001E8985 File Offset: 0x001E6B85
		public override void Validate()
		{
			base.Validate();
		}
	}
}
