using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001050 RID: 4176
	public interface IClientSideComponentManifestReader
	{
		// Token: 0x0600A94E RID: 43342
		IList<SPClientSideComponentQueryResult> GetClientSideWebParts(SPWeb web, bool includeErrors, bool excludeAppParts = false, bool loadFirstPartyWebParts = true);

		// Token: 0x0600A94F RID: 43343
		[Obsolete("Use GetClientSideComponentQueryResultCollection directly instead")]
		IEnumerable<SPClientSideComponentQueryResult> GetClientSideComponentQueryResultCollectionItems(Guid[] componentIds, SPWeb web);

		// Token: 0x0600A950 RID: 43344
		SPClientSideComponentQueryResultCollection GetClientSideComponentQueryResultCollection(Guid[] componentIds, SPWeb web, IClientSideDevCookie devCookie = null);

		// Token: 0x0600A951 RID: 43345
		SPClientSideComponentQueryResult GetClientSideComponentQueryResult(Guid componentId, IClientSideDevCookie devCookie = null);
	}
}
