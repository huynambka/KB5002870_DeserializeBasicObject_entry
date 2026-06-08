using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E2B RID: 7723
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "C4704EBB-5C92-4716-A5E2-06CD122B9162", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal class EmailData
	{
		// Token: 0x17005BD6 RID: 23510
		// (get) Token: 0x060130EA RID: 78058 RVA: 0x0075BB69 File Offset: 0x00759D69
		// (set) Token: 0x060130EB RID: 78059 RVA: 0x0075BB71 File Offset: 0x00759D71
		[ClientCallableProperty(Name = "subject")]
		public string Subject { get; set; }

		// Token: 0x17005BD7 RID: 23511
		// (get) Token: 0x060130EC RID: 78060 RVA: 0x0075BB7A File Offset: 0x00759D7A
		// (set) Token: 0x060130ED RID: 78061 RVA: 0x0075BB82 File Offset: 0x00759D82
		[ClientCallableProperty(Name = "body")]
		public string Body { get; set; }
	}
}
