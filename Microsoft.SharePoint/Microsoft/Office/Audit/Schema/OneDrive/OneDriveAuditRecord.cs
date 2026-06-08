using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.OneDrive
{
	// Token: 0x020002FE RID: 766
	[DataContract]
	public class OneDriveAuditRecord : AuditRecord
	{
		// Token: 0x0600255F RID: 9567 RVA: 0x001E97D9 File Offset: 0x001E79D9
		public OneDriveAuditRecord()
		{
			base.RecordType = AuditLogRecordType.OneDrive;
			base.Workload = WorkloadType.OneDrive.ToString();
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06002560 RID: 9568 RVA: 0x001E97F9 File Offset: 0x001E79F9
		// (set) Token: 0x06002561 RID: 9569 RVA: 0x001E9801 File Offset: 0x001E7A01
		[DataMember(EmitDefaultValue = false)]
		public ObjectType ObjectType { get; set; }

		// Token: 0x06002562 RID: 9570 RVA: 0x001E980A File Offset: 0x001E7A0A
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x001E9814 File Offset: 0x001E7A14
		public override void Validate()
		{
			base.Validate();
			OneDriveAuditOperation oneDriveAuditOperation;
			if (!Enum.TryParse<OneDriveAuditOperation>(base.Operation, false, out oneDriveAuditOperation))
			{
				throw new InvalidAuditOperationException(base.RecordType, base.Operation);
			}
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x001E9849 File Offset: 0x001E7A49
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x001E9852 File Offset: 0x001E7A52
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
