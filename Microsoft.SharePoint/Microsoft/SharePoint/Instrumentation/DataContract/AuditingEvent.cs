using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Instrumentation.DataContract
{
	// Token: 0x02001BAB RID: 7083
	[DataContract(Name = "Auditing", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
	internal class AuditingEvent : ServerEvent
	{
		// Token: 0x060119A0 RID: 72096 RVA: 0x006D2FFA File Offset: 0x006D11FA
		public AuditingEvent()
		{
			this.Name = "SPUnifiedAuditEntry";
		}

		// Token: 0x1700561B RID: 22043
		// (get) Token: 0x060119A1 RID: 72097 RVA: 0x006D300D File Offset: 0x006D120D
		// (set) Token: 0x060119A2 RID: 72098 RVA: 0x006D3015 File Offset: 0x006D1215
		public string OrgId { get; set; }

		// Token: 0x1700561C RID: 22044
		// (get) Token: 0x060119A3 RID: 72099 RVA: 0x006D301E File Offset: 0x006D121E
		// (set) Token: 0x060119A4 RID: 72100 RVA: 0x006D3026 File Offset: 0x006D1226
		public string UserKey { get; set; }

		// Token: 0x1700561D RID: 22045
		// (get) Token: 0x060119A5 RID: 72101 RVA: 0x006D302F File Offset: 0x006D122F
		// (set) Token: 0x060119A6 RID: 72102 RVA: 0x006D3037 File Offset: 0x006D1237
		public string Workload { get; set; }

		// Token: 0x1700561E RID: 22046
		// (get) Token: 0x060119A7 RID: 72103 RVA: 0x006D3040 File Offset: 0x006D1240
		// (set) Token: 0x060119A8 RID: 72104 RVA: 0x006D3048 File Offset: 0x006D1248
		public string Operation { get; set; }

		// Token: 0x1700561F RID: 22047
		// (get) Token: 0x060119A9 RID: 72105 RVA: 0x006D3051 File Offset: 0x006D1251
		// (set) Token: 0x060119AA RID: 72106 RVA: 0x006D3059 File Offset: 0x006D1259
		public string SerializedAuditingRecord { get; set; }

		// Token: 0x17005620 RID: 22048
		// (get) Token: 0x060119AB RID: 72107 RVA: 0x006D3064 File Offset: 0x006D1264
		internal override Dictionary<string, object> Schema
		{
			get
			{
				Dictionary<string, object> schema = base.Schema;
				schema.Add("OrgId", this.OrgId);
				schema.Add("UserKey", this.UserKey);
				schema.Add("Workload", this.Workload);
				schema.Add("Operation", this.Operation);
				schema.Add("SerializedData", this.SerializedAuditingRecord);
				return schema;
			}
		}
	}
}
