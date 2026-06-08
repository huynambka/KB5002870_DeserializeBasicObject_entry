using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.DataCenterSecurity
{
	// Token: 0x020002F0 RID: 752
	[DataContract]
	public abstract class DataCenterSecurityBaseAuditRecord : AuditRecord
	{
		// Token: 0x060024AC RID: 9388 RVA: 0x001E90C0 File Offset: 0x001E72C0
		protected DataCenterSecurityBaseAuditRecord()
		{
			base.Workload = WorkloadType.DataCenterSecurity.ToString();
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x060024AD RID: 9389 RVA: 0x001E90D9 File Offset: 0x001E72D9
		// (set) Token: 0x060024AE RID: 9390 RVA: 0x001E90E1 File Offset: 0x001E72E1
		[DataMember(IsRequired = true)]
		public DataCenterSecurityEventType DataCenterSecurityEventType { get; set; }

		// Token: 0x060024AF RID: 9391 RVA: 0x001E90EA File Offset: 0x001E72EA
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x001E90F2 File Offset: 0x001E72F2
		public override void Validate()
		{
			base.Validate();
		}
	}
}
