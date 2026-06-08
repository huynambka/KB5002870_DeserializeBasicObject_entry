using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D08 RID: 3336
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class Usage
	{
		// Token: 0x17002AB3 RID: 10931
		// (get) Token: 0x06008E97 RID: 36503 RVA: 0x003E21CB File Offset: 0x003E03CB
		// (set) Token: 0x06008E98 RID: 36504 RVA: 0x003E21D3 File Offset: 0x003E03D3
		[DataMember]
		public string Name { get; set; }

		// Token: 0x17002AB4 RID: 10932
		// (get) Token: 0x06008E99 RID: 36505 RVA: 0x003E21DC File Offset: 0x003E03DC
		// (set) Token: 0x06008E9A RID: 36506 RVA: 0x003E21E4 File Offset: 0x003E03E4
		[DataMember]
		public string Unit { get; set; }

		// Token: 0x17002AB5 RID: 10933
		// (get) Token: 0x06008E9B RID: 36507 RVA: 0x003E21ED File Offset: 0x003E03ED
		// (set) Token: 0x06008E9C RID: 36508 RVA: 0x003E21F5 File Offset: 0x003E03F5
		[DataMember]
		public long CurrentValue { get; set; }

		// Token: 0x17002AB6 RID: 10934
		// (get) Token: 0x06008E9D RID: 36509 RVA: 0x003E21FE File Offset: 0x003E03FE
		// (set) Token: 0x06008E9E RID: 36510 RVA: 0x003E2206 File Offset: 0x003E0406
		[DataMember]
		public long Limit { get; set; }

		// Token: 0x17002AB7 RID: 10935
		// (get) Token: 0x06008E9F RID: 36511 RVA: 0x003E220F File Offset: 0x003E040F
		// (set) Token: 0x06008EA0 RID: 36512 RVA: 0x003E2217 File Offset: 0x003E0417
		[DataMember]
		public DateTime NextResetTime { get; set; }
	}
}
