using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ExchangeAdmin
{
	// Token: 0x020002F4 RID: 756
	[DataContract]
	public class ExchangeAdminAuditRecord : AuditRecord
	{
		// Token: 0x060024C8 RID: 9416 RVA: 0x001E91C4 File Offset: 0x001E73C4
		public ExchangeAdminAuditRecord()
		{
			base.RecordType = AuditLogRecordType.ExchangeAdmin;
			base.Workload = WorkloadType.Exchange.ToString();
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x060024C9 RID: 9417 RVA: 0x001E91E4 File Offset: 0x001E73E4
		// (set) Token: 0x060024CA RID: 9418 RVA: 0x001E91EC File Offset: 0x001E73EC
		[DataMember(EmitDefaultValue = false)]
		public string ModifiedObjectResolvedName { get; set; }

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x060024CB RID: 9419 RVA: 0x001E91F5 File Offset: 0x001E73F5
		// (set) Token: 0x060024CC RID: 9420 RVA: 0x001E91FD File Offset: 0x001E73FD
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> Parameters { get; set; }

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x060024CD RID: 9421 RVA: 0x001E9206 File Offset: 0x001E7406
		// (set) Token: 0x060024CE RID: 9422 RVA: 0x001E920E File Offset: 0x001E740E
		[DataMember(EmitDefaultValue = false)]
		public List<ModifiedProperty> ModifiedProperties { get; set; }

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x060024CF RID: 9423 RVA: 0x001E9217 File Offset: 0x001E7417
		// (set) Token: 0x060024D0 RID: 9424 RVA: 0x001E921F File Offset: 0x001E741F
		[DataMember(IsRequired = true)]
		public bool ExternalAccess { get; set; }

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x060024D1 RID: 9425 RVA: 0x001E9228 File Offset: 0x001E7428
		// (set) Token: 0x060024D2 RID: 9426 RVA: 0x001E9230 File Offset: 0x001E7430
		[DataMember(EmitDefaultValue = false)]
		public string OriginatingServer { get; set; }

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x060024D3 RID: 9427 RVA: 0x001E9239 File Offset: 0x001E7439
		// (set) Token: 0x060024D4 RID: 9428 RVA: 0x001E9241 File Offset: 0x001E7441
		[DataMember(EmitDefaultValue = false)]
		public string OrganizationName { get; set; }

		// Token: 0x060024D5 RID: 9429 RVA: 0x001E924A File Offset: 0x001E744A
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060024D6 RID: 9430 RVA: 0x001E9252 File Offset: 0x001E7452
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060024D7 RID: 9431 RVA: 0x001E925A File Offset: 0x001E745A
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x060024D8 RID: 9432 RVA: 0x001E9263 File Offset: 0x001E7463
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
