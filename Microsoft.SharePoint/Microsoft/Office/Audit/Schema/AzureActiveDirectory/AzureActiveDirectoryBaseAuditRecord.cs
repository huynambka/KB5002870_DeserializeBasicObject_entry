using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory
{
	// Token: 0x020002D3 RID: 723
	[DataContract]
	public abstract class AzureActiveDirectoryBaseAuditRecord : AuditRecord
	{
		// Token: 0x06002386 RID: 9094 RVA: 0x001E869A File Offset: 0x001E689A
		protected AzureActiveDirectoryBaseAuditRecord()
		{
			base.Workload = WorkloadType.AzureActiveDirectory.ToString();
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06002387 RID: 9095 RVA: 0x001E86B3 File Offset: 0x001E68B3
		// (set) Token: 0x06002388 RID: 9096 RVA: 0x001E86BB File Offset: 0x001E68BB
		[DataMember(IsRequired = true)]
		public AzureActiveDirectoryEventType AzureActiveDirectoryEventType { get; set; }

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06002389 RID: 9097 RVA: 0x001E86C4 File Offset: 0x001E68C4
		// (set) Token: 0x0600238A RID: 9098 RVA: 0x001E86CC File Offset: 0x001E68CC
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> ExtendedProperties { get; set; }

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x0600238B RID: 9099 RVA: 0x001E86D5 File Offset: 0x001E68D5
		// (set) Token: 0x0600238C RID: 9100 RVA: 0x001E86DD File Offset: 0x001E68DD
		[DataMember(EmitDefaultValue = false)]
		public List<ModifiedProperty> ModifiedProperties { get; set; }

		// Token: 0x0600238D RID: 9101 RVA: 0x001E86E6 File Offset: 0x001E68E6
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x0600238E RID: 9102 RVA: 0x001E86EE File Offset: 0x001E68EE
		public override void Validate()
		{
			base.Validate();
		}
	}
}
