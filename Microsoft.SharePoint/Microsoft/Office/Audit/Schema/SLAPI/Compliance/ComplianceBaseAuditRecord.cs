using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance
{
	// Token: 0x020002AB RID: 683
	[DataContract]
	public abstract class ComplianceBaseAuditRecord : AuditRecord
	{
		// Token: 0x060021F7 RID: 8695 RVA: 0x001E120F File Offset: 0x001DF40F
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x001E1217 File Offset: 0x001DF417
		public override void Validate()
		{
			base.Validate();
		}
	}
}
