using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.MicrosoftStream
{
	// Token: 0x0200034D RID: 845
	[DataContract]
	public class MicrosoftStreamAuditRecord : AuditRecord
	{
		// Token: 0x06002829 RID: 10281 RVA: 0x001EB191 File Offset: 0x001E9391
		public MicrosoftStreamAuditRecord()
		{
			base.RecordType = AuditLogRecordType.MicrosoftStream;
			base.Workload = WorkloadType.MicrosoftStream.ToString();
		}

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x0600282A RID: 10282 RVA: 0x001EB1B3 File Offset: 0x001E93B3
		// (set) Token: 0x0600282B RID: 10283 RVA: 0x001EB1BB File Offset: 0x001E93BB
		[DataMember(EmitDefaultValue = false)]
		public string ResourceUrl { get; set; }

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x0600282C RID: 10284 RVA: 0x001EB1C4 File Offset: 0x001E93C4
		// (set) Token: 0x0600282D RID: 10285 RVA: 0x001EB1CC File Offset: 0x001E93CC
		[DataMember(EmitDefaultValue = false)]
		public string ResourceTitle { get; set; }

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x0600282E RID: 10286 RVA: 0x001EB1D5 File Offset: 0x001E93D5
		// (set) Token: 0x0600282F RID: 10287 RVA: 0x001EB1DD File Offset: 0x001E93DD
		[DataMember(EmitDefaultValue = false)]
		public string EntityPath { get; set; }

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06002830 RID: 10288 RVA: 0x001EB1E6 File Offset: 0x001E93E6
		// (set) Token: 0x06002831 RID: 10289 RVA: 0x001EB1EE File Offset: 0x001E93EE
		[DataMember(EmitDefaultValue = false)]
		public string OperationDetails { get; set; }

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06002832 RID: 10290 RVA: 0x001EB1F7 File Offset: 0x001E93F7
		// (set) Token: 0x06002833 RID: 10291 RVA: 0x001EB1FF File Offset: 0x001E93FF
		[DataMember(EmitDefaultValue = false)]
		public string ClientApplicationId { get; set; }

		// Token: 0x06002834 RID: 10292 RVA: 0x001EB208 File Offset: 0x001E9408
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002835 RID: 10293 RVA: 0x001EB210 File Offset: 0x001E9410
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002836 RID: 10294 RVA: 0x001EB218 File Offset: 0x001E9418
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
