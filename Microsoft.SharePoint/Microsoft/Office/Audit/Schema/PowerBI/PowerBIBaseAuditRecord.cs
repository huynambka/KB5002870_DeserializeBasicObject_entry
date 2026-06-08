using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.PowerBI
{
	// Token: 0x0200035E RID: 862
	[DataContract]
	public abstract class PowerBIBaseAuditRecord : AuditRecord
	{
		// Token: 0x060028CE RID: 10446 RVA: 0x001EB8DB File Offset: 0x001E9ADB
		protected PowerBIBaseAuditRecord()
		{
			base.Workload = WorkloadType.PowerBI.ToString();
		}

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x060028CF RID: 10447 RVA: 0x001EB8F5 File Offset: 0x001E9AF5
		// (set) Token: 0x060028D0 RID: 10448 RVA: 0x001EB8FD File Offset: 0x001E9AFD
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string Activity { get; set; }

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x060028D1 RID: 10449 RVA: 0x001EB906 File Offset: 0x001E9B06
		// (set) Token: 0x060028D2 RID: 10450 RVA: 0x001EB90E File Offset: 0x001E9B0E
		[DataMember(EmitDefaultValue = false)]
		public string UserAgent { get; set; }

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x060028D3 RID: 10451 RVA: 0x001EB917 File Offset: 0x001E9B17
		// (set) Token: 0x060028D4 RID: 10452 RVA: 0x001EB91F File Offset: 0x001E9B1F
		[DataMember(EmitDefaultValue = false)]
		public string Environment { get; set; }

		// Token: 0x060028D5 RID: 10453 RVA: 0x001EB928 File Offset: 0x001E9B28
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060028D6 RID: 10454 RVA: 0x001EB930 File Offset: 0x001E9B30
		public override void Validate()
		{
			base.Validate();
		}
	}
}
