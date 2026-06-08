using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D0A RID: 3338
	[DataContract]
	public class UsageMetric
	{
		// Token: 0x17002AB8 RID: 10936
		// (get) Token: 0x06008EA4 RID: 36516 RVA: 0x003E2239 File Offset: 0x003E0439
		// (set) Token: 0x06008EA5 RID: 36517 RVA: 0x003E2241 File Offset: 0x003E0441
		[DataMember]
		public DateTime Timestamp { get; set; }

		// Token: 0x17002AB9 RID: 10937
		// (get) Token: 0x06008EA6 RID: 36518 RVA: 0x003E224A File Offset: 0x003E044A
		// (set) Token: 0x06008EA7 RID: 36519 RVA: 0x003E2252 File Offset: 0x003E0452
		[DataMember]
		public long Requests { get; set; }

		// Token: 0x17002ABA RID: 10938
		// (get) Token: 0x06008EA8 RID: 36520 RVA: 0x003E225B File Offset: 0x003E045B
		// (set) Token: 0x06008EA9 RID: 36521 RVA: 0x003E2263 File Offset: 0x003E0463
		[DataMember]
		public long OutboundBandwidth { get; set; }

		// Token: 0x17002ABB RID: 10939
		// (get) Token: 0x06008EAA RID: 36522 RVA: 0x003E226C File Offset: 0x003E046C
		// (set) Token: 0x06008EAB RID: 36523 RVA: 0x003E2274 File Offset: 0x003E0474
		[DataMember]
		public long InboundBandwidth { get; set; }

		// Token: 0x17002ABC RID: 10940
		// (get) Token: 0x06008EAC RID: 36524 RVA: 0x003E227D File Offset: 0x003E047D
		// (set) Token: 0x06008EAD RID: 36525 RVA: 0x003E2285 File Offset: 0x003E0485
		[DataMember]
		public long CpuTime { get; set; }
	}
}
