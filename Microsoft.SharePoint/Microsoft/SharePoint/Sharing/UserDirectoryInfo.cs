using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E3F RID: 7743
	[DataContract]
	[Guid("c9ed538a-ab88-48c5-b8c5-c15ea8668281")]
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "7FF155A1-B124-4E27-A0BE-F96AAF7AB861", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal sealed class UserDirectoryInfo
	{
		// Token: 0x17005C2A RID: 23594
		// (get) Token: 0x060131A3 RID: 78243 RVA: 0x0075C7FA File Offset: 0x0075A9FA
		// (set) Token: 0x060131A4 RID: 78244 RVA: 0x0075C802 File Offset: 0x0075AA02
		[DataMember(Name = "NetId")]
		[ClientCallableProperty(Name = "NetId")]
		public string NetId { get; set; }

		// Token: 0x17005C2B RID: 23595
		// (get) Token: 0x060131A5 RID: 78245 RVA: 0x0075C80B File Offset: 0x0075AA0B
		// (set) Token: 0x060131A6 RID: 78246 RVA: 0x0075C813 File Offset: 0x0075AA13
		[DataMember(Name = "Name")]
		[ClientCallableProperty(Name = "Name")]
		public string Name { get; set; }

		// Token: 0x17005C2C RID: 23596
		// (get) Token: 0x060131A7 RID: 78247 RVA: 0x0075C81C File Offset: 0x0075AA1C
		// (set) Token: 0x060131A8 RID: 78248 RVA: 0x0075C824 File Offset: 0x0075AA24
		[ClientCallableProperty(Name = "PrincipalName")]
		[DataMember(Name = "PrincipalName")]
		public string PrincipalName { get; set; }

		// Token: 0x17005C2D RID: 23597
		// (get) Token: 0x060131A9 RID: 78249 RVA: 0x0075C82D File Offset: 0x0075AA2D
		// (set) Token: 0x060131AA RID: 78250 RVA: 0x0075C835 File Offset: 0x0075AA35
		[DataMember(Name = "PrimaryEmail")]
		[ClientCallableProperty(Name = "PrimaryEmail")]
		public string PrimaryEmail { get; set; }
	}
}
