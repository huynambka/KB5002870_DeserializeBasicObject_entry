using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x0200272C RID: 10028
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ULSLogEntry
	{
		// Token: 0x17007488 RID: 29832
		// (get) Token: 0x060182DE RID: 99038 RVA: 0x009206CE File Offset: 0x0091E8CE
		// (set) Token: 0x060182DF RID: 99039 RVA: 0x009206D6 File Offset: 0x0091E8D6
		[DataMember]
		public DateTime Timestamp { get; set; }

		// Token: 0x17007489 RID: 29833
		// (get) Token: 0x060182E0 RID: 99040 RVA: 0x009206DF File Offset: 0x0091E8DF
		// (set) Token: 0x060182E1 RID: 99041 RVA: 0x009206E7 File Offset: 0x0091E8E7
		[DataMember]
		public string Process { get; set; }

		// Token: 0x1700748A RID: 29834
		// (get) Token: 0x060182E2 RID: 99042 RVA: 0x009206F0 File Offset: 0x0091E8F0
		// (set) Token: 0x060182E3 RID: 99043 RVA: 0x009206F8 File Offset: 0x0091E8F8
		[DataMember]
		public uint ThreadID { get; set; }

		// Token: 0x1700748B RID: 29835
		// (get) Token: 0x060182E4 RID: 99044 RVA: 0x00920701 File Offset: 0x0091E901
		// (set) Token: 0x060182E5 RID: 99045 RVA: 0x00920709 File Offset: 0x0091E909
		[DataMember]
		public string Area { get; set; }

		// Token: 0x1700748C RID: 29836
		// (get) Token: 0x060182E6 RID: 99046 RVA: 0x00920712 File Offset: 0x0091E912
		// (set) Token: 0x060182E7 RID: 99047 RVA: 0x0092071A File Offset: 0x0091E91A
		[DataMember]
		public string Category { get; set; }

		// Token: 0x1700748D RID: 29837
		// (get) Token: 0x060182E8 RID: 99048 RVA: 0x00920723 File Offset: 0x0091E923
		// (set) Token: 0x060182E9 RID: 99049 RVA: 0x0092072B File Offset: 0x0091E92B
		[DataMember]
		public string EventID { get; set; }

		// Token: 0x1700748E RID: 29838
		// (get) Token: 0x060182EA RID: 99050 RVA: 0x00920734 File Offset: 0x0091E934
		// (set) Token: 0x060182EB RID: 99051 RVA: 0x0092073C File Offset: 0x0091E93C
		[DataMember]
		public string Level { get; set; }

		// Token: 0x1700748F RID: 29839
		// (get) Token: 0x060182EC RID: 99052 RVA: 0x00920745 File Offset: 0x0091E945
		// (set) Token: 0x060182ED RID: 99053 RVA: 0x0092074D File Offset: 0x0091E94D
		[DataMember]
		public string Message { get; set; }

		// Token: 0x17007490 RID: 29840
		// (get) Token: 0x060182EE RID: 99054 RVA: 0x00920756 File Offset: 0x0091E956
		// (set) Token: 0x060182EF RID: 99055 RVA: 0x0092075E File Offset: 0x0091E95E
		[DataMember]
		public Guid Correlation { get; set; }
	}
}
