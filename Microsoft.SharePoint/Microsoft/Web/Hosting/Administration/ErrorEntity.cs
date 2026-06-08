using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CEE RID: 3310
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class ErrorEntity
	{
		// Token: 0x17002A79 RID: 10873
		// (get) Token: 0x06008DFB RID: 36347 RVA: 0x003E1C30 File Offset: 0x003DFE30
		// (set) Token: 0x06008DFC RID: 36348 RVA: 0x003E1C38 File Offset: 0x003DFE38
		[DataMember]
		public string Code { get; set; }

		// Token: 0x17002A7A RID: 10874
		// (get) Token: 0x06008DFD RID: 36349 RVA: 0x003E1C41 File Offset: 0x003DFE41
		// (set) Token: 0x06008DFE RID: 36350 RVA: 0x003E1C49 File Offset: 0x003DFE49
		[DataMember]
		public string Message { get; set; }
	}
}
