using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D0F RID: 3343
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class WebSpace
	{
		// Token: 0x17002AC1 RID: 10945
		// (get) Token: 0x06008EBD RID: 36541 RVA: 0x003E230C File Offset: 0x003E050C
		// (set) Token: 0x06008EBE RID: 36542 RVA: 0x003E2314 File Offset: 0x003E0514
		[DataMember(IsRequired = false)]
		public string Name { get; set; }

		// Token: 0x17002AC2 RID: 10946
		// (get) Token: 0x06008EBF RID: 36543 RVA: 0x003E231D File Offset: 0x003E051D
		// (set) Token: 0x06008EC0 RID: 36544 RVA: 0x003E2325 File Offset: 0x003E0525
		[DataMember(IsRequired = false)]
		public string Plan { get; set; }

		// Token: 0x17002AC3 RID: 10947
		// (get) Token: 0x06008EC1 RID: 36545 RVA: 0x003E232E File Offset: 0x003E052E
		// (set) Token: 0x06008EC2 RID: 36546 RVA: 0x003E2336 File Offset: 0x003E0536
		[DataMember(IsRequired = false)]
		public string Subscription { get; set; }

		// Token: 0x17002AC4 RID: 10948
		// (get) Token: 0x06008EC3 RID: 36547 RVA: 0x003E233F File Offset: 0x003E053F
		// (set) Token: 0x06008EC4 RID: 36548 RVA: 0x003E2347 File Offset: 0x003E0547
		[DataMember(IsRequired = false)]
		public string GeoLocation { get; set; }
	}
}
