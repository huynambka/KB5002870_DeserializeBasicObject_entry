using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Monitoring
{
	// Token: 0x02000318 RID: 792
	[DataContract]
	public class SyntheticProbeAuditRecord : AuditRecord
	{
		// Token: 0x06002610 RID: 9744 RVA: 0x001E9EDA File Offset: 0x001E80DA
		public SyntheticProbeAuditRecord()
		{
			base.RecordType = AuditLogRecordType.SyntheticProbe;
			base.Workload = WorkloadType.SyntheticProbe.ToString();
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06002611 RID: 9745 RVA: 0x001E9EFA File Offset: 0x001E80FA
		// (set) Token: 0x06002612 RID: 9746 RVA: 0x001E9F02 File Offset: 0x001E8102
		[DataMember(EmitDefaultValue = false)]
		public SyntheticProbeKind Kind { get; set; }

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06002613 RID: 9747 RVA: 0x001E9F0B File Offset: 0x001E810B
		// (set) Token: 0x06002614 RID: 9748 RVA: 0x001E9F13 File Offset: 0x001E8113
		[DataMember(EmitDefaultValue = false)]
		public string Comment { get; set; }

		// Token: 0x06002615 RID: 9749 RVA: 0x001E9F1C File Offset: 0x001E811C
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x001E9F24 File Offset: 0x001E8124
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x001E9F2C File Offset: 0x001E812C
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x001E9F35 File Offset: 0x001E8135
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
