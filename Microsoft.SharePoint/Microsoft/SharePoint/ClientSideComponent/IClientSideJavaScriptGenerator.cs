using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010A1 RID: 4257
	internal interface IClientSideJavaScriptGenerator
	{
		// Token: 0x1700340C RID: 13324
		// (get) Token: 0x0600ABE4 RID: 44004
		// (set) Token: 0x0600ABE5 RID: 44005
		IDictionary<string, SPClientSideComponentManifest> WebPartsManifests { get; set; }

		// Token: 0x0600ABE6 RID: 44006
		string GenerateInlineScriptContent(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, bool noRedirectionFlag, CultureInfo culture, string listItemSerializationOption, bool useDebugScript, SPClientSideComponentQueryResultCollection additionalManifests = null);
	}
}
