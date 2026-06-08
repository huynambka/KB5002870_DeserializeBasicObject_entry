using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory
{
	// Token: 0x020002DC RID: 732
	[DataContract]
	public class AzureActiveDirectoryStsLogonAuditRecord : AzureActiveDirectoryAuditRecord
	{
		// Token: 0x060023BB RID: 9147 RVA: 0x001E8911 File Offset: 0x001E6B11
		public AzureActiveDirectoryStsLogonAuditRecord()
		{
			base.RecordType = AuditLogRecordType.AzureActiveDirectoryStsLogon;
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x060023BC RID: 9148 RVA: 0x001E8921 File Offset: 0x001E6B21
		// (set) Token: 0x060023BD RID: 9149 RVA: 0x001E8929 File Offset: 0x001E6B29
		[DataMember(EmitDefaultValue = false)]
		public string ApplicationId { get; set; }

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x060023BE RID: 9150 RVA: 0x001E8932 File Offset: 0x001E6B32
		// (set) Token: 0x060023BF RID: 9151 RVA: 0x001E893A File Offset: 0x001E6B3A
		[DataMember(EmitDefaultValue = false)]
		public string Client { get; set; }

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x060023C0 RID: 9152 RVA: 0x001E8943 File Offset: 0x001E6B43
		// (set) Token: 0x060023C1 RID: 9153 RVA: 0x001E894B File Offset: 0x001E6B4B
		[DataMember(EmitDefaultValue = false)]
		public string LogonError { get; set; }

		// Token: 0x060023C2 RID: 9154 RVA: 0x001E8954 File Offset: 0x001E6B54
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x001E895C File Offset: 0x001E6B5C
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060023C4 RID: 9156 RVA: 0x001E8964 File Offset: 0x001E6B64
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x060023C5 RID: 9157 RVA: 0x001E896D File Offset: 0x001E6B6D
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
