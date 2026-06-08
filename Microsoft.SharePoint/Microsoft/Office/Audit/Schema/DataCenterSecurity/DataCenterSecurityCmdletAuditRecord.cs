using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.DataCenterSecurity
{
	// Token: 0x020002F2 RID: 754
	[DataContract]
	public class DataCenterSecurityCmdletAuditRecord : DataCenterSecurityBaseAuditRecord
	{
		// Token: 0x060024B1 RID: 9393 RVA: 0x001E90FA File Offset: 0x001E72FA
		public DataCenterSecurityCmdletAuditRecord()
		{
			base.RecordType = AuditLogRecordType.DataCenterSecurityCmdlet;
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x060024B2 RID: 9394 RVA: 0x001E910A File Offset: 0x001E730A
		// (set) Token: 0x060024B3 RID: 9395 RVA: 0x001E9112 File Offset: 0x001E7312
		[DataMember(EmitDefaultValue = false)]
		public DateTime? StartTime { get; set; }

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x060024B4 RID: 9396 RVA: 0x001E911B File Offset: 0x001E731B
		// (set) Token: 0x060024B5 RID: 9397 RVA: 0x001E9123 File Offset: 0x001E7323
		[DataMember(EmitDefaultValue = false)]
		public string EffectiveOrganization { get; set; }

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x060024B6 RID: 9398 RVA: 0x001E912C File Offset: 0x001E732C
		// (set) Token: 0x060024B7 RID: 9399 RVA: 0x001E9134 File Offset: 0x001E7334
		[DataMember(EmitDefaultValue = false)]
		public DateTime? ElevationTime { get; set; }

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x060024B8 RID: 9400 RVA: 0x001E913D File Offset: 0x001E733D
		// (set) Token: 0x060024B9 RID: 9401 RVA: 0x001E9145 File Offset: 0x001E7345
		[DataMember(EmitDefaultValue = false)]
		public string ElevationApprover { get; set; }

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x060024BA RID: 9402 RVA: 0x001E914E File Offset: 0x001E734E
		// (set) Token: 0x060024BB RID: 9403 RVA: 0x001E9156 File Offset: 0x001E7356
		[DataMember(EmitDefaultValue = false)]
		public DateTime? ElevationApprovedTime { get; set; }

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x060024BC RID: 9404 RVA: 0x001E915F File Offset: 0x001E735F
		// (set) Token: 0x060024BD RID: 9405 RVA: 0x001E9167 File Offset: 0x001E7367
		[DataMember(EmitDefaultValue = false)]
		public Guid? ElevationRequestId { get; set; }

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x060024BE RID: 9406 RVA: 0x001E9170 File Offset: 0x001E7370
		// (set) Token: 0x060024BF RID: 9407 RVA: 0x001E9178 File Offset: 0x001E7378
		[DataMember(EmitDefaultValue = false)]
		public string ElevationRole { get; set; }

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x060024C0 RID: 9408 RVA: 0x001E9181 File Offset: 0x001E7381
		// (set) Token: 0x060024C1 RID: 9409 RVA: 0x001E9189 File Offset: 0x001E7389
		[DataMember(EmitDefaultValue = false)]
		public int? ElevationDuration { get; set; }

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x060024C2 RID: 9410 RVA: 0x001E9192 File Offset: 0x001E7392
		// (set) Token: 0x060024C3 RID: 9411 RVA: 0x001E919A File Offset: 0x001E739A
		[DataMember(EmitDefaultValue = false)]
		public string GenericInfo { get; set; }

		// Token: 0x060024C4 RID: 9412 RVA: 0x001E91A3 File Offset: 0x001E73A3
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060024C5 RID: 9413 RVA: 0x001E91AB File Offset: 0x001E73AB
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x001E91B3 File Offset: 0x001E73B3
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x060024C7 RID: 9415 RVA: 0x001E91BC File Offset: 0x001E73BC
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
