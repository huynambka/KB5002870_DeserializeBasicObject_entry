using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D0E RID: 3342
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class WebPlan
	{
		// Token: 0x17002AC0 RID: 10944
		// (get) Token: 0x06008EBA RID: 36538 RVA: 0x003E22F3 File Offset: 0x003E04F3
		// (set) Token: 0x06008EBB RID: 36539 RVA: 0x003E22FB File Offset: 0x003E04FB
		[DataMember]
		public string WebSystem { get; set; }
	}
}
