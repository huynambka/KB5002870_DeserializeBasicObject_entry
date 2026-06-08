using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.AeD
{
	// Token: 0x02000330 RID: 816
	[DataContract]
	public class AeDAuditRecord : AuditRecord
	{
		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x060026F0 RID: 9968 RVA: 0x001EA5FA File Offset: 0x001E87FA
		// (set) Token: 0x060026F1 RID: 9969 RVA: 0x001EA602 File Offset: 0x001E8802
		[DataMember(EmitDefaultValue = false)]
		public DateTime? StartTime { get; set; }

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x060026F2 RID: 9970 RVA: 0x001EA60B File Offset: 0x001E880B
		// (set) Token: 0x060026F3 RID: 9971 RVA: 0x001EA613 File Offset: 0x001E8813
		[DataMember(EmitDefaultValue = false)]
		public DateTime? EndTime { get; set; }

		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x060026F4 RID: 9972 RVA: 0x001EA61C File Offset: 0x001E881C
		// (set) Token: 0x060026F5 RID: 9973 RVA: 0x001EA624 File Offset: 0x001E8824
		[DataMember(EmitDefaultValue = false)]
		public Guid? CaseID { get; set; }

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x060026F6 RID: 9974 RVA: 0x001EA62D File Offset: 0x001E882D
		// (set) Token: 0x060026F7 RID: 9975 RVA: 0x001EA635 File Offset: 0x001E8835
		[DataMember(EmitDefaultValue = false)]
		public string CaseName { get; set; }

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x060026F8 RID: 9976 RVA: 0x001EA63E File Offset: 0x001E883E
		// (set) Token: 0x060026F9 RID: 9977 RVA: 0x001EA646 File Offset: 0x001E8846
		[DataMember(EmitDefaultValue = false)]
		public AeDObjectType AeDObjectType { get; set; }

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x060026FA RID: 9978 RVA: 0x001EA64F File Offset: 0x001E884F
		// (set) Token: 0x060026FB RID: 9979 RVA: 0x001EA657 File Offset: 0x001E8857
		[DataMember(EmitDefaultValue = false)]
		public string ProcessBatchNumber { get; set; }

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x060026FC RID: 9980 RVA: 0x001EA660 File Offset: 0x001E8860
		// (set) Token: 0x060026FD RID: 9981 RVA: 0x001EA668 File Offset: 0x001E8868
		[DataMember(EmitDefaultValue = false)]
		public bool? IsCalcNDOrET { get; set; }

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x060026FE RID: 9982 RVA: 0x001EA671 File Offset: 0x001E8871
		// (set) Token: 0x060026FF RID: 9983 RVA: 0x001EA679 File Offset: 0x001E8879
		[DataMember(EmitDefaultValue = false)]
		public bool? IsCalcThemes { get; set; }

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06002700 RID: 9984 RVA: 0x001EA682 File Offset: 0x001E8882
		// (set) Token: 0x06002701 RID: 9985 RVA: 0x001EA68A File Offset: 0x001E888A
		[DataMember(EmitDefaultValue = false)]
		public string RevelanceIssue { get; set; }

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06002702 RID: 9986 RVA: 0x001EA693 File Offset: 0x001E8893
		// (set) Token: 0x06002703 RID: 9987 RVA: 0x001EA69B File Offset: 0x001E889B
		[DataMember(EmitDefaultValue = false)]
		public string AeDExportBatch { get; set; }

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06002704 RID: 9988 RVA: 0x001EA6A4 File Offset: 0x001E88A4
		// (set) Token: 0x06002705 RID: 9989 RVA: 0x001EA6AC File Offset: 0x001E88AC
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> ExtendedProperties { get; set; }

		// Token: 0x06002706 RID: 9990 RVA: 0x001EA6B5 File Offset: 0x001E88B5
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002707 RID: 9991 RVA: 0x001EA6BD File Offset: 0x001E88BD
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x001EA6C5 File Offset: 0x001E88C5
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x06002709 RID: 9993 RVA: 0x001EA6CE File Offset: 0x001E88CE
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
