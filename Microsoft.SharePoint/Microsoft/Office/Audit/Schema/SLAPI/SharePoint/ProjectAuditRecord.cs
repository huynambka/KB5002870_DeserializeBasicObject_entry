using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x02000329 RID: 809
	[DataContract]
	public class ProjectAuditRecord : SharePointBaseAuditRecord
	{
		// Token: 0x060026E3 RID: 9955 RVA: 0x001EA574 File Offset: 0x001E8774
		public ProjectAuditRecord()
		{
			base.RecordType = AuditLogRecordType.Project;
			base.Workload = WorkloadType.Project.ToString();
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x060026E4 RID: 9956 RVA: 0x001EA596 File Offset: 0x001E8796
		// (set) Token: 0x060026E5 RID: 9957 RVA: 0x001EA59E File Offset: 0x001E879E
		[DataMember(EmitDefaultValue = false)]
		public string Entity { get; set; }

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x060026E6 RID: 9958 RVA: 0x001EA5A7 File Offset: 0x001E87A7
		// (set) Token: 0x060026E7 RID: 9959 RVA: 0x001EA5AF File Offset: 0x001E87AF
		[DataMember(EmitDefaultValue = false)]
		public string Action { get; set; }

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x060026E8 RID: 9960 RVA: 0x001EA5B8 File Offset: 0x001E87B8
		// (set) Token: 0x060026E9 RID: 9961 RVA: 0x001EA5C0 File Offset: 0x001E87C0
		[DataMember(EmitDefaultValue = false)]
		public Guid? OnBehalfOfResId { get; set; }

		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x060026EA RID: 9962 RVA: 0x001EA5C9 File Offset: 0x001E87C9
		// (set) Token: 0x060026EB RID: 9963 RVA: 0x001EA5D1 File Offset: 0x001E87D1
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> ExtendedProperties { get; set; }

		// Token: 0x060026EC RID: 9964 RVA: 0x001EA5DA File Offset: 0x001E87DA
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x001EA5E2 File Offset: 0x001E87E2
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060026EE RID: 9966 RVA: 0x001EA5EA File Offset: 0x001E87EA
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
