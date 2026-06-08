using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory
{
	// Token: 0x020002D8 RID: 728
	[DataContract]
	public class AzureActiveDirectoryAccountLogonAuditRecord : AzureActiveDirectoryBaseAuditRecord
	{
		// Token: 0x060023AE RID: 9134 RVA: 0x001E889C File Offset: 0x001E6A9C
		public AzureActiveDirectoryAccountLogonAuditRecord()
		{
			base.RecordType = AuditLogRecordType.AzureActiveDirectoryAccountLogon;
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x060023AF RID: 9135 RVA: 0x001E88AC File Offset: 0x001E6AAC
		// (set) Token: 0x060023B0 RID: 9136 RVA: 0x001E88B4 File Offset: 0x001E6AB4
		[DataMember(EmitDefaultValue = false)]
		public string Application { get; set; }

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x060023B1 RID: 9137 RVA: 0x001E88BD File Offset: 0x001E6ABD
		// (set) Token: 0x060023B2 RID: 9138 RVA: 0x001E88C5 File Offset: 0x001E6AC5
		[DataMember(EmitDefaultValue = false)]
		public string Client { get; set; }

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x060023B3 RID: 9139 RVA: 0x001E88CE File Offset: 0x001E6ACE
		// (set) Token: 0x060023B4 RID: 9140 RVA: 0x001E88D6 File Offset: 0x001E6AD6
		[DataMember(IsRequired = true)]
		public int LoginStatus { get; set; }

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x060023B5 RID: 9141 RVA: 0x001E88DF File Offset: 0x001E6ADF
		// (set) Token: 0x060023B6 RID: 9142 RVA: 0x001E88E7 File Offset: 0x001E6AE7
		[DataMember(EmitDefaultValue = false, IsRequired = true)]
		public string UserDomain { get; set; }

		// Token: 0x060023B7 RID: 9143 RVA: 0x001E88F0 File Offset: 0x001E6AF0
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060023B8 RID: 9144 RVA: 0x001E88F8 File Offset: 0x001E6AF8
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060023B9 RID: 9145 RVA: 0x001E8900 File Offset: 0x001E6B00
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x060023BA RID: 9146 RVA: 0x001E8909 File Offset: 0x001E6B09
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
