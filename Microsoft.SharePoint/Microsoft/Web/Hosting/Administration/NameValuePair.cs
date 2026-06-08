using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CF5 RID: 3317
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class NameValuePair
	{
		// Token: 0x17002A8B RID: 10891
		// (get) Token: 0x06008E2C RID: 36396 RVA: 0x003E1E43 File Offset: 0x003E0043
		// (set) Token: 0x06008E2D RID: 36397 RVA: 0x003E1E4B File Offset: 0x003E004B
		[DataMember(IsRequired = true)]
		public string Name { get; set; }

		// Token: 0x17002A8C RID: 10892
		// (get) Token: 0x06008E2E RID: 36398 RVA: 0x003E1E54 File Offset: 0x003E0054
		// (set) Token: 0x06008E2F RID: 36399 RVA: 0x003E1E5C File Offset: 0x003E005C
		[DataMember(IsRequired = true)]
		public string Value { get; set; }
	}
}
