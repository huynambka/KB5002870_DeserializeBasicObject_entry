using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CFD RID: 3325
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class PublishingCredential
	{
		// Token: 0x17002A95 RID: 10901
		// (get) Token: 0x06008E4C RID: 36428 RVA: 0x003E1F51 File Offset: 0x003E0151
		// (set) Token: 0x06008E4D RID: 36429 RVA: 0x003E1F59 File Offset: 0x003E0159
		[DataMember(IsRequired = true)]
		public string UserName { get; set; }

		// Token: 0x17002A96 RID: 10902
		// (get) Token: 0x06008E4E RID: 36430 RVA: 0x003E1F62 File Offset: 0x003E0162
		// (set) Token: 0x06008E4F RID: 36431 RVA: 0x003E1F6A File Offset: 0x003E016A
		[DataMember(IsRequired = true)]
		public string Password { get; set; }
	}
}
