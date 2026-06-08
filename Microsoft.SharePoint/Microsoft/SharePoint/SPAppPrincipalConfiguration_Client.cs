using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001274 RID: 4724
	[ClientCallableType(Name = "AppPrincipalConfiguration", ClientLibraryTargets = ClientLibraryTargets.DotNetFramework, ValueObject = true, ServerTypeId = "{358f59ee-7e98-4cc0-9f40-a160ccf3879f}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPAppPrincipalConfiguration_Client
	{
		// Token: 0x170037EA RID: 14314
		// (get) Token: 0x0600BB24 RID: 47908 RVA: 0x004BED7A File Offset: 0x004BCF7A
		// (set) Token: 0x0600BB25 RID: 47909 RVA: 0x004BED82 File Offset: 0x004BCF82
		[ClientCallable]
		public string NameIdentifier { get; set; }

		// Token: 0x170037EB RID: 14315
		// (get) Token: 0x0600BB26 RID: 47910 RVA: 0x004BED8B File Offset: 0x004BCF8B
		// (set) Token: 0x0600BB27 RID: 47911 RVA: 0x004BED93 File Offset: 0x004BCF93
		[ClientCallable]
		public List<string> ApplicationEndpointAuthorities { get; set; }

		// Token: 0x170037EC RID: 14316
		// (get) Token: 0x0600BB28 RID: 47912 RVA: 0x004BED9C File Offset: 0x004BCF9C
		// (set) Token: 0x0600BB29 RID: 47913 RVA: 0x004BEDA4 File Offset: 0x004BCFA4
		[ClientCallable]
		internal List<string> ApplicationPrincipalNames { get; set; }

		// Token: 0x170037ED RID: 14317
		// (get) Token: 0x0600BB2A RID: 47914 RVA: 0x004BEDAD File Offset: 0x004BCFAD
		// (set) Token: 0x0600BB2B RID: 47915 RVA: 0x004BEDB5 File Offset: 0x004BCFB5
		[ClientCallable]
		public List<Uri> RedirectAddresses { get; set; }
	}
}
