using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SkypeForBusiness
{
	// Token: 0x02000311 RID: 785
	[DataContract]
	public class SkypeForBusinessUsersBlockedAuditRecord : SkypeForBusinessBaseAuditRecord
	{
		// Token: 0x060025F4 RID: 9716 RVA: 0x001E9DA0 File Offset: 0x001E7FA0
		public SkypeForBusinessUsersBlockedAuditRecord()
		{
			base.RecordType = AuditLogRecordType.SkypeForBusinessUsersBlocked;
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x060025F5 RID: 9717 RVA: 0x001E9DB0 File Offset: 0x001E7FB0
		// (set) Token: 0x060025F6 RID: 9718 RVA: 0x001E9DB8 File Offset: 0x001E7FB8
		[DataMember(EmitDefaultValue = false)]
		public string TelephoneNumber { get; set; }

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x060025F7 RID: 9719 RVA: 0x001E9DC1 File Offset: 0x001E7FC1
		// (set) Token: 0x060025F8 RID: 9720 RVA: 0x001E9DC9 File Offset: 0x001E7FC9
		[DataMember(EmitDefaultValue = false)]
		public string Reason { get; set; }

		// Token: 0x060025F9 RID: 9721 RVA: 0x001E9DD2 File Offset: 0x001E7FD2
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060025FA RID: 9722 RVA: 0x001E9DDA File Offset: 0x001E7FDA
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060025FB RID: 9723 RVA: 0x001E9DE2 File Offset: 0x001E7FE2
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x060025FC RID: 9724 RVA: 0x001E9DEB File Offset: 0x001E7FEB
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
