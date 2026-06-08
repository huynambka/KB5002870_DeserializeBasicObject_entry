using System;
using System.ComponentModel;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D06 RID: 3334
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class Subscription
	{
		// Token: 0x17002AAF RID: 10927
		// (get) Token: 0x06008E8C RID: 36492 RVA: 0x003E216E File Offset: 0x003E036E
		// (set) Token: 0x06008E8D RID: 36493 RVA: 0x003E2176 File Offset: 0x003E0376
		[DataMember]
		[Description("Subscription Name")]
		public string Name { get; set; }

		// Token: 0x17002AB0 RID: 10928
		// (get) Token: 0x06008E8E RID: 36494 RVA: 0x003E217F File Offset: 0x003E037F
		// (set) Token: 0x06008E8F RID: 36495 RVA: 0x003E2187 File Offset: 0x003E0387
		[DataMember]
		[Description("Subscription Description")]
		public string Description { get; set; }

		// Token: 0x17002AB1 RID: 10929
		// (get) Token: 0x06008E90 RID: 36496 RVA: 0x003E2190 File Offset: 0x003E0390
		// (set) Token: 0x06008E91 RID: 36497 RVA: 0x003E2198 File Offset: 0x003E0398
		[DataMember]
		public bool Suspended { get; set; }

		// Token: 0x17002AB2 RID: 10930
		// (get) Token: 0x06008E92 RID: 36498 RVA: 0x003E21A1 File Offset: 0x003E03A1
		// (set) Token: 0x06008E93 RID: 36499 RVA: 0x003E21A9 File Offset: 0x003E03A9
		[DataMember]
		public string OwnerUserName { get; set; }
	}
}
