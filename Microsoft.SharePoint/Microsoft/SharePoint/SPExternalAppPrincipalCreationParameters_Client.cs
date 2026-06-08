using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001273 RID: 4723
	[ClientCallableType(Name = "ExternalAppPrincipalCreationParameters", ClientLibraryTargets = ClientLibraryTargets.DotNetFramework, ServerTypeId = "{5d3a2eae-4870-414e-b9ae-8f1904b28408}", ValueObject = true)]
	internal sealed class SPExternalAppPrincipalCreationParameters_Client
	{
		// Token: 0x170037E4 RID: 14308
		// (get) Token: 0x0600BB17 RID: 47895 RVA: 0x004BED0C File Offset: 0x004BCF0C
		// (set) Token: 0x0600BB18 RID: 47896 RVA: 0x004BED14 File Offset: 0x004BCF14
		[ClientCallable]
		internal string AppIdentifier { get; set; }

		// Token: 0x170037E5 RID: 14309
		// (get) Token: 0x0600BB19 RID: 47897 RVA: 0x004BED1D File Offset: 0x004BCF1D
		// (set) Token: 0x0600BB1A RID: 47898 RVA: 0x004BED25 File Offset: 0x004BCF25
		[ClientCallable]
		internal string DisplayName { get; set; }

		// Token: 0x170037E6 RID: 14310
		// (get) Token: 0x0600BB1B RID: 47899 RVA: 0x004BED2E File Offset: 0x004BCF2E
		// (set) Token: 0x0600BB1C RID: 47900 RVA: 0x004BED36 File Offset: 0x004BCF36
		[ClientCallable]
		internal List<string> ApplicationEndpointAuthorities { get; set; }

		// Token: 0x170037E7 RID: 14311
		// (get) Token: 0x0600BB1D RID: 47901 RVA: 0x004BED3F File Offset: 0x004BCF3F
		// (set) Token: 0x0600BB1E RID: 47902 RVA: 0x004BED47 File Offset: 0x004BCF47
		[ClientCallable]
		internal SPAppPrincipalCredential Credential { get; set; }

		// Token: 0x170037E8 RID: 14312
		// (get) Token: 0x0600BB1F RID: 47903 RVA: 0x004BED50 File Offset: 0x004BCF50
		// (set) Token: 0x0600BB20 RID: 47904 RVA: 0x004BED58 File Offset: 0x004BCF58
		[ClientCallable]
		public List<Uri> RedirectAddresses { get; set; }

		// Token: 0x170037E9 RID: 14313
		// (get) Token: 0x0600BB21 RID: 47905 RVA: 0x004BED61 File Offset: 0x004BCF61
		// (set) Token: 0x0600BB22 RID: 47906 RVA: 0x004BED69 File Offset: 0x004BCF69
		[ClientCallable]
		public bool TrustedForDelegation { get; set; }
	}
}
