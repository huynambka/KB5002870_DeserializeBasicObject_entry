using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000D0C RID: 3340
	[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
	public class User
	{
		// Token: 0x17002ABD RID: 10941
		// (get) Token: 0x06008EB1 RID: 36529 RVA: 0x003E22A7 File Offset: 0x003E04A7
		// (set) Token: 0x06008EB2 RID: 36530 RVA: 0x003E22AF File Offset: 0x003E04AF
		[DataMember(IsRequired = false)]
		public string Name { get; set; }

		// Token: 0x17002ABE RID: 10942
		// (get) Token: 0x06008EB3 RID: 36531 RVA: 0x003E22B8 File Offset: 0x003E04B8
		// (set) Token: 0x06008EB4 RID: 36532 RVA: 0x003E22C0 File Offset: 0x003E04C0
		[DataMember(IsRequired = false)]
		public string PublishingUserName { get; set; }

		// Token: 0x17002ABF RID: 10943
		// (get) Token: 0x06008EB5 RID: 36533 RVA: 0x003E22C9 File Offset: 0x003E04C9
		// (set) Token: 0x06008EB6 RID: 36534 RVA: 0x003E22D1 File Offset: 0x003E04D1
		[DataMember(IsRequired = false)]
		public string PublishingPassword { get; set; }
	}
}
