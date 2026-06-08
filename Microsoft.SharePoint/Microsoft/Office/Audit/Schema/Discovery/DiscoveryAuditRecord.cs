using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Discovery
{
	// Token: 0x02000338 RID: 824
	[DataContract]
	public class DiscoveryAuditRecord : AuditRecord
	{
		// Token: 0x06002783 RID: 10115 RVA: 0x001EAB06 File Offset: 0x001E8D06
		public DiscoveryAuditRecord()
		{
			base.RecordType = AuditLogRecordType.Discovery;
			base.Workload = WorkloadType.SecurityComplianceCenter.ToString();
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06002784 RID: 10116 RVA: 0x001EAB28 File Offset: 0x001E8D28
		// (set) Token: 0x06002785 RID: 10117 RVA: 0x001EAB30 File Offset: 0x001E8D30
		[DataMember(EmitDefaultValue = false)]
		public string ObjectType { get; set; }

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06002786 RID: 10118 RVA: 0x001EAB39 File Offset: 0x001E8D39
		// (set) Token: 0x06002787 RID: 10119 RVA: 0x001EAB41 File Offset: 0x001E8D41
		[DataMember(EmitDefaultValue = false)]
		public string Case { get; set; }

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06002788 RID: 10120 RVA: 0x001EAB4A File Offset: 0x001E8D4A
		// (set) Token: 0x06002789 RID: 10121 RVA: 0x001EAB52 File Offset: 0x001E8D52
		[DataMember(EmitDefaultValue = false)]
		public string Query { get; set; }

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x0600278A RID: 10122 RVA: 0x001EAB5B File Offset: 0x001E8D5B
		// (set) Token: 0x0600278B RID: 10123 RVA: 0x001EAB63 File Offset: 0x001E8D63
		[DataMember(EmitDefaultValue = false)]
		public string ExchangeLocations { get; set; }

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x0600278C RID: 10124 RVA: 0x001EAB6C File Offset: 0x001E8D6C
		// (set) Token: 0x0600278D RID: 10125 RVA: 0x001EAB74 File Offset: 0x001E8D74
		[DataMember(EmitDefaultValue = false)]
		public string SharepointLocations { get; set; }

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x0600278E RID: 10126 RVA: 0x001EAB7D File Offset: 0x001E8D7D
		// (set) Token: 0x0600278F RID: 10127 RVA: 0x001EAB85 File Offset: 0x001E8D85
		[DataMember(EmitDefaultValue = false)]
		public string OneDriveLocations { get; set; }

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06002790 RID: 10128 RVA: 0x001EAB8E File Offset: 0x001E8D8E
		// (set) Token: 0x06002791 RID: 10129 RVA: 0x001EAB96 File Offset: 0x001E8D96
		[DataMember(EmitDefaultValue = false)]
		public string PublicFolderLocations { get; set; }

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06002792 RID: 10130 RVA: 0x001EAB9F File Offset: 0x001E8D9F
		// (set) Token: 0x06002793 RID: 10131 RVA: 0x001EABA7 File Offset: 0x001E8DA7
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> Exclusions { get; set; }

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06002794 RID: 10132 RVA: 0x001EABB0 File Offset: 0x001E8DB0
		// (set) Token: 0x06002795 RID: 10133 RVA: 0x001EABB8 File Offset: 0x001E8DB8
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> ExtendedProperties { get; set; }

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06002796 RID: 10134 RVA: 0x001EABC1 File Offset: 0x001E8DC1
		// (set) Token: 0x06002797 RID: 10135 RVA: 0x001EABC9 File Offset: 0x001E8DC9
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> Parameters { get; set; }

		// Token: 0x06002798 RID: 10136 RVA: 0x001EABD2 File Offset: 0x001E8DD2
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x001EABDA File Offset: 0x001E8DDA
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x0600279A RID: 10138 RVA: 0x001EABE2 File Offset: 0x001E8DE2
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x0600279B RID: 10139 RVA: 0x001EABEB File Offset: 0x001E8DEB
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
