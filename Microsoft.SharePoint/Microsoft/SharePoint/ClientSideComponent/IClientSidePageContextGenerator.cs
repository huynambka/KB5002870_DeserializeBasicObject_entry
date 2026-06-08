using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200104B RID: 4171
	internal interface IClientSidePageContextGenerator
	{
		// Token: 0x0600A936 RID: 43318
		string GeneratePageContextJson(SPClientSideApplicationManifest applicationManifest, SPClientSideComponentQueryResultCollection manifests, bool noRedirectionFlag = false, CultureInfo culture = null, string listItemSerializationOption = null, bool useDebugScript = false, SPClientSideComponentQueryResultCollection additionalManifests = null);

		// Token: 0x0600A937 RID: 43319
		void Initialize(SPList list, SPListItem listItem);

		// Token: 0x0600A938 RID: 43320
		void Initialize(SPList list, SPListItem listItem, IDictionary<string, SPClientSideComponentManifest> webPartsManifests);
	}
}
