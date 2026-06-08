using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E2D RID: 7725
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "077C1FD2-6569-452B-862E-405EE70AC93F", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal sealed class Recipient
	{
		// Token: 0x17005BE1 RID: 23521
		// (get) Token: 0x06013102 RID: 78082 RVA: 0x0075BC34 File Offset: 0x00759E34
		// (set) Token: 0x06013103 RID: 78083 RVA: 0x0075BC3C File Offset: 0x00759E3C
		[ClientCallableProperty(Name = "email")]
		public string Email { get; set; }

		// Token: 0x17005BE2 RID: 23522
		// (get) Token: 0x06013104 RID: 78084 RVA: 0x0075BC45 File Offset: 0x00759E45
		// (set) Token: 0x06013105 RID: 78085 RVA: 0x0075BC4D File Offset: 0x00759E4D
		[ClientCallableProperty(Name = "alias")]
		public string Alias { get; set; }

		// Token: 0x17005BE3 RID: 23523
		// (get) Token: 0x06013106 RID: 78086 RVA: 0x0075BC56 File Offset: 0x00759E56
		// (set) Token: 0x06013107 RID: 78087 RVA: 0x0075BC5E File Offset: 0x00759E5E
		[ClientCallableProperty(Name = "objectId")]
		public string ObjectId { get; set; }
	}
}
