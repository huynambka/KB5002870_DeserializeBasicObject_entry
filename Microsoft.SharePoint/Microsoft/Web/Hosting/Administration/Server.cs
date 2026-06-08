using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D00 RID: 3328
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class Server
	{
		// Token: 0x17002A9C RID: 10908
		// (get) Token: 0x06008E5E RID: 36446 RVA: 0x003E1FE9 File Offset: 0x003E01E9
		// (set) Token: 0x06008E5F RID: 36447 RVA: 0x003E1FF1 File Offset: 0x003E01F1
		[DataMember]
		public string Name { get; set; }

		// Token: 0x17002A9D RID: 10909
		// (get) Token: 0x06008E60 RID: 36448 RVA: 0x003E1FFA File Offset: 0x003E01FA
		// (set) Token: 0x06008E61 RID: 36449 RVA: 0x003E2002 File Offset: 0x003E0202
		[DataMember]
		public string Status { get; set; }
	}
}
