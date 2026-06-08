using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP
{
	// Token: 0x020002AD RID: 685
	[DataContract]
	public class ComplianceDLPSharePointAuditRecord : ComplianceDLPBaseAuditRecord
	{
		// Token: 0x06002204 RID: 8708 RVA: 0x001E127B File Offset: 0x001DF47B
		public void UpdateProperties()
		{
			base.UserId = "DLPAgent";
			base.UserKey = "DLPAgent";
			base.UserType = UserType.System;
		}

		// Token: 0x06002205 RID: 8709 RVA: 0x001E129A File Offset: 0x001DF49A
		public ComplianceDLPSharePointAuditRecord()
		{
			base.RecordType = AuditLogRecordType.ComplianceDLPSharePoint;
			base.Workload = WorkloadType.SharePoint.ToString();
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06002206 RID: 8710 RVA: 0x001E12BB File Offset: 0x001DF4BB
		// (set) Token: 0x06002207 RID: 8711 RVA: 0x001E12C3 File Offset: 0x001DF4C3
		[DataMember(EmitDefaultValue = false)]
		public SharePointMetaDataInfo SharePointMetaData { get; set; }

		// Token: 0x06002208 RID: 8712 RVA: 0x001E12CC File Offset: 0x001DF4CC
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002209 RID: 8713 RVA: 0x001E12D4 File Offset: 0x001DF4D4
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x0600220A RID: 8714 RVA: 0x001E12DC File Offset: 0x001DF4DC
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}

		// Token: 0x040016F9 RID: 5881
		private const string DlpUserId = "DLPAgent";

		// Token: 0x040016FA RID: 5882
		private const string DlpUserKey = "DLPAgent";
	}
}
