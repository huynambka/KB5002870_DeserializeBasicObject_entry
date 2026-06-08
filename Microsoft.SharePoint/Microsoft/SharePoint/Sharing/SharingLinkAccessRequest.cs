using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E44 RID: 7748
	[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "52F77AAE-0FED-4F77-B13D-1C039129F39D", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal class SharingLinkAccessRequest
	{
		// Token: 0x17005C52 RID: 23634
		// (get) Token: 0x060131F4 RID: 78324 RVA: 0x0075D2CA File Offset: 0x0075B4CA
		// (set) Token: 0x060131F5 RID: 78325 RVA: 0x0075D2D2 File Offset: 0x0075B4D2
		[ClientCallableProperty(Name = "ensureAccess")]
		public bool EnsureAccess { get; set; }

		// Token: 0x17005C53 RID: 23635
		// (get) Token: 0x060131F6 RID: 78326 RVA: 0x0075D2DB File Offset: 0x0075B4DB
		// (set) Token: 0x060131F7 RID: 78327 RVA: 0x0075D2E3 File Offset: 0x0075B4E3
		[ClientCallableProperty(Name = "password")]
		public string Password { get; set; }
	}
}
