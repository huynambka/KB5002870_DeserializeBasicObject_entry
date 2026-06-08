using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.MicrosoftStream
{
	// Token: 0x0200034C RID: 844
	[DataContract]
	public class MicrosoftStreamAuditRecord : AuditRecord
	{
		// Token: 0x0600281A RID: 10266 RVA: 0x001EB0F9 File Offset: 0x001E92F9
		public MicrosoftStreamAuditRecord()
		{
			base.RecordType = AuditLogRecordType.MicrosoftStream;
			base.Workload = WorkloadType.MicrosoftStream.ToString();
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x0600281B RID: 10267 RVA: 0x001EB11B File Offset: 0x001E931B
		// (set) Token: 0x0600281C RID: 10268 RVA: 0x001EB123 File Offset: 0x001E9323
		[DataMember(EmitDefaultValue = false)]
		public string ResourceUrl { get; set; }

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x0600281D RID: 10269 RVA: 0x001EB12C File Offset: 0x001E932C
		// (set) Token: 0x0600281E RID: 10270 RVA: 0x001EB134 File Offset: 0x001E9334
		[DataMember(EmitDefaultValue = false)]
		public string ResourceTitle { get; set; }

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x0600281F RID: 10271 RVA: 0x001EB13D File Offset: 0x001E933D
		// (set) Token: 0x06002820 RID: 10272 RVA: 0x001EB145 File Offset: 0x001E9345
		[DataMember(EmitDefaultValue = false)]
		public string EntityPath { get; set; }

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06002821 RID: 10273 RVA: 0x001EB14E File Offset: 0x001E934E
		// (set) Token: 0x06002822 RID: 10274 RVA: 0x001EB156 File Offset: 0x001E9356
		[DataMember(EmitDefaultValue = false)]
		public string OperationDetails { get; set; }

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06002823 RID: 10275 RVA: 0x001EB15F File Offset: 0x001E935F
		// (set) Token: 0x06002824 RID: 10276 RVA: 0x001EB167 File Offset: 0x001E9367
		[DataMember(EmitDefaultValue = false)]
		public string ClientApplicationId { get; set; }

		// Token: 0x06002825 RID: 10277 RVA: 0x001EB170 File Offset: 0x001E9370
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002826 RID: 10278 RVA: 0x001EB178 File Offset: 0x001E9378
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002827 RID: 10279 RVA: 0x001EB180 File Offset: 0x001E9380
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x06002828 RID: 10280 RVA: 0x001EB189 File Offset: 0x001E9389
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
