using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CFE RID: 3326
	[DataContract]
	public class QuotaUsage
	{
		// Token: 0x17002A97 RID: 10903
		// (get) Token: 0x06008E51 RID: 36433 RVA: 0x003E1F7B File Offset: 0x003E017B
		// (set) Token: 0x06008E52 RID: 36434 RVA: 0x003E1F83 File Offset: 0x003E0183
		[DataMember]
		public string Name { get; set; }

		// Token: 0x17002A98 RID: 10904
		// (get) Token: 0x06008E53 RID: 36435 RVA: 0x003E1F8C File Offset: 0x003E018C
		// (set) Token: 0x06008E54 RID: 36436 RVA: 0x003E1F94 File Offset: 0x003E0194
		[DataMember]
		public string Units { get; set; }

		// Token: 0x17002A99 RID: 10905
		// (get) Token: 0x06008E55 RID: 36437 RVA: 0x003E1F9D File Offset: 0x003E019D
		// (set) Token: 0x06008E56 RID: 36438 RVA: 0x003E1FA5 File Offset: 0x003E01A5
		[DataMember]
		public long CurrentValue { get; set; }

		// Token: 0x17002A9A RID: 10906
		// (get) Token: 0x06008E57 RID: 36439 RVA: 0x003E1FAE File Offset: 0x003E01AE
		// (set) Token: 0x06008E58 RID: 36440 RVA: 0x003E1FB6 File Offset: 0x003E01B6
		[DataMember]
		public long Limit { get; set; }

		// Token: 0x17002A9B RID: 10907
		// (get) Token: 0x06008E59 RID: 36441 RVA: 0x003E1FBF File Offset: 0x003E01BF
		// (set) Token: 0x06008E5A RID: 36442 RVA: 0x003E1FC7 File Offset: 0x003E01C7
		[DataMember]
		public DateTime NextResetTime { get; set; }
	}
}
